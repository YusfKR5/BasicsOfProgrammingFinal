using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Playables;

public class BossController : EnemyController
{
    [Header("Animation")]
    [SerializeField] private RuntimeAnimatorController _secondPhaseAnimationController;
    [SerializeField] private RuntimeAnimatorController _firstPhaseAnimationController;

    [Header("Components")]
    public BossAI _bossAI;

    [Header("Checks")]
    public bool _isPhase2;
    private void Awake()
    {
        _randomPoint = new GameObject().transform;
        _randomPoint.AddComponent<BorderCheck>();

        _animator.runtimeAnimatorController = _firstPhaseAnimationController;

        _stateMachine = new StateMachine<EnemyController>();

        _idleState = new EnemyIdleState();

        _moveState = new EnemyMoveState();

        _hurtState = new EnemyHurtState();

        _deathState = new EnemyDeathState();

        _attackState = new EnemyAttackState();

        _projectileState = new EnemyProjectileState();

        _stateMachine.Initialize(this, _idleState);
    }
    private void Update()
    {
    }
    #region Projectile Scope
    public IEnumerator GoProjectileState()
    {
        yield return StartCoroutine(GoMoveState(ChooseRandomTransform()));
        FaceToPlayer();
        ChangeState(_projectileState);
        yield return new WaitUntil(() => _stateMachine._currentState == _idleState);
    }
    public void SpawnProjectile()
    {
        //Called on animation event.
        if (_spawnedProjectiles.Count < _projectileLimit)
        {
            _spawnedProjectiles.Add(SpawnManager.instance.SpawnGameObject(_projectilePrefab, _projectileSpawnPoint));
        }
        else
        {
            foreach (var projectile in _spawnedProjectiles)
            {
                if (!projectile.activeSelf)
                {
                    projectile.transform.position = new Vector3(15f, 15f, 1f);
                    projectile.SetActive(true);
                    break;
                }
            }
        }
    }
    public void DecideLeaveProjectile()
    {
        int dice = Random.Range(0, 2);
        if (!_isPhase2)
        {
            //I wanna limit it with only one projectile in phase 1.
            dice = 1;
        }
        if (dice == 0)
        {
            _animManager.PlayAnim("Idle");
            _animManager.PlayAnim("SpawnProjectile");
            return;
        }
        ReturnToIdle();
    }
    #endregion
    #region Move Scope
    public override IEnumerator GoMoveState(Transform targetTransform)
    {
        if (targetTransform.GetComponent<BorderCheck>() == null)
        {
            targetTransform.AddComponent<BorderCheck>();
        }
        if (targetTransform.GetComponent<BorderCheck>().isInBorder)
        {
            if (_bossAI._nextState == _attackState)
            {
                targetTransform = DecideMoveTransform();
            }
            else
            {
                targetTransform = ChooseRandomTransform();
            }
        }
        yield return StartCoroutine(MoveRoutine(targetTransform));
    }
    public override IEnumerator MoveRoutine(Transform targetTransform)
    {
        if (targetTransform != null)
        {
            _enemyMoveControl._moveTransform = targetTransform;
        }
        Transform target = _enemyMoveControl._moveTransform;
        #region CheckFacing
        float neededFacingDirection = target.position.x - transform.position.x;
        if (neededFacingDirection > 0 && !_isFacingRight)
        {
            yield return new WaitForSeconds(0.1f);
            Flip();
        }
        else if (neededFacingDirection < 0 && _isFacingRight)
        {
            yield return new WaitForSeconds(0.1f);
            Flip();
        }
        #endregion
        ChangeState(_moveState);
        while (Vector2.Distance(_rigidbody.position, target.position) > 0.6f)
        {
            if (target.TryGetComponent<BorderCheck>(out BorderCheck check))
            {
                if (target == _enemyCombat._frontOfPlayer && check.isInBorder)
                {
                    target = _enemyCombat._behindOfPlayer;
                }
                else if (target == _enemyCombat._behindOfPlayer && check.isInBorder)
                {
                    target = _enemyCombat._frontOfPlayer;
                }
            }

            Vector2 nextPosition = Vector2.MoveTowards(transform.position, target.position, _speed);
            _rigidbody.MovePosition(nextPosition);
            yield return new WaitForFixedUpdate();
        }

        ChangeState(_idleState);
    }
    public override Transform DecideMoveTransform()
    {
        List<Transform> options = new List<Transform>();

        Transform front = _enemyCombat._frontOfPlayer;
        Transform behind = _enemyCombat._behindOfPlayer;

        if (!front.GetComponent<BorderCheck>().isInBorder) options.Add(front);
        if (!behind.GetComponent<BorderCheck>().isInBorder) options.Add(behind);

        if (options.Count == 0) return ChooseRandomTransform();

        return options[Random.Range(0, options.Count)];
    }
    #endregion
    public override Transform ChooseRandomTransform()
    {
        for (int i = 0; i < 25; i++)
        {
            _randomPoint.position = new Vector3(Random.Range(-17f, 17f), Random.Range(_player.transform.position.y + 3.65f, _player.transform.position.y + 4.40f), 0f);
            if (IsInCameraView(_randomPoint) && !_randomPoint.GetComponent<BorderCheck>().isInBorder) return _randomPoint;
        }

        _randomPoint.position = _enemyCombat._midScreen.position;
        return _randomPoint;
    }
    public void OnCutsceneEnd()
    {
        _player.SetInputHandler(true);
        _bossAI.StartAI();
    }
    public override void OnDeathAnim()
    {
        //Called on animation event.
        ChangeState(null);

        if (_isPhase2)
        {
            Object.Destroy(gameObject, 0.1f);
            return;
        }
        _animator.runtimeAnimatorController = _secondPhaseAnimationController;
        StartCoroutine(_phaseTransition.TranslateToPhase2());
        _isPhase2 = true;
    }
}
