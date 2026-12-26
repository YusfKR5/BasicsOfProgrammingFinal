using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Playables;

public class EnemyController : MonoBehaviour
{
    [Header("Checks")]
    public bool _isFacingRight = false;
    public bool _isStunning = false;
    public bool _isPhase2;
    public bool _isDead;

    [Header("Props")]
    public float _speed;

    [Header("Animation")]
    [SerializeField] private RuntimeAnimatorController _secondPhaseAnimationController;
    [SerializeField] private RuntimeAnimatorController _firstPhaseAnimationController;

    [Header("Components")]
    public SpriteRenderer _spriteRenderer;
    public Rigidbody2D _rigidbody;
    public Animator _animator;
    public EnemyCombat _enemyCombat;
    public HealthComponent _healthComponent;
    public PostureComponent _postureComponent;
    public EnemyMoveControl _enemyMoveControl;
    public AnimationManager _animManager;
    public PhaseTransition _phaseTransition;
    public EnemyAI _enemyAI;

    [Header("Transforms")]
    public Transform _projectileSpawnPoint;
    public Transform _randomPoint;

    [Header("Projectile")]
    public List<GameObject> _spawnedProjectiles = new List<GameObject>();
    public float _projectileLimit = 5f;
    public GameObject _projectilePrefab;

    [Header("Player")]
    public PlayerController _player;

    [Header("StateMachine")]
    public StateMachine<EnemyController> _stateMachine { get; private set; }
    public EnemyIdleState _idleState;
    public EnemyMoveState _moveState;
    public EnemyHurtState _hurtState;
    public EnemyDeathState _deathState;
    public EnemyAttackState _attackState;
    public EnemyProjectileState _projectileState;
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
    public IEnumerator GoMoveState(Transform targetTransform)
    {
        if (targetTransform.GetComponent<BorderCheck>() == null)
        {
            targetTransform.AddComponent<BorderCheck>();
        }
        if (targetTransform.GetComponent<BorderCheck>().isInBorder)
        {
            if (_enemyAI._nextState == _attackState)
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
    public IEnumerator MoveRoutine(Transform targetTransform)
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
    public Transform DecideMoveTransform()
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
    public IEnumerator GoAttackState()
    {
        yield return StartCoroutine(GoMoveState(DecideMoveTransform()));
        FaceToPlayer();
        ChangeState(_attackState);
        yield return new WaitUntil(() => _stateMachine._currentState == _idleState);
    }
    public Transform ChooseRandomTransform()
    {
        for (int i = 0; i < 25; i++)
        {
            _randomPoint.position = new Vector3(Random.Range(-17f, 17f), Random.Range(1.5f, 2.25f), 0f);
            if (IsInCameraView(_randomPoint) && !_randomPoint.GetComponent<BorderCheck>().isInBorder) return _randomPoint;
        }

        _randomPoint.position = _enemyCombat._midScreen.position;
        return _randomPoint;
    }
    public bool IsInCameraView(Transform target, float margin = 0.03f)
    {
        Vector3 point = Camera.main.WorldToViewportPoint(target.position);

        return point.x >= margin && point.x <= 1f - margin && point.y >= margin && point.y <= 1f - margin;
    }
    public void ReturnToIdle()
    {
        //Called on animation event.
        ChangeState(_idleState);
    }
    #region Others
    public void ChangeState(IState<EnemyController> newState)
    {
        if (_isDead)
        {
            return;
        }

        _stateMachine.ChangeState(this, newState);
    }
    public void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        _isFacingRight = !_isFacingRight;
        transform.localScale = scale;
    }
    public IEnumerator CheckFlip()
    {
        while (true)
        {
            if (_stateMachine._currentState == _moveState)
            {
                yield return new WaitUntil(() => _stateMachine._currentState == _idleState);
                continue;
            }
            if (_stateMachine._currentState != _attackState && _stateMachine._currentState != _hurtState)
            {
                float neededFacingDirection = _player.transform.position.x - transform.position.x;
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
            }
            yield return null;
        }
    }
    public void FaceToPlayer()
    {
        float neededFacingDirection = _player.transform.position.x - transform.position.x;
        if (neededFacingDirection > 0 && !_isFacingRight)
        {
            Flip();
        }
        else if (neededFacingDirection < 0 && _isFacingRight)
        {
            Flip();
        }
    }
    public void OnDeathAnim()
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
    public void OnCutsceneEnd()
    {
        _player.SetInputHandler(true);
        _enemyAI.StartAI();
    }
#endregion
}
