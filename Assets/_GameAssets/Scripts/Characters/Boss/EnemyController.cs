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

    [Header("Managers")]
    public SpawnManager _spawnManager;

    [Header("Animation")]
    public float _defaultFadeTime = 0.1f;
    private string _currentAnim;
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

    [Header("Transforms")]
    public Transform _projectileSpawnPoint;

    [Header("Projectile")]
    public List<GameObject> _spawnedProjectiles = new List<GameObject>();
    public float _projectileLimit = 5f;
    public GameObject _projectilePrefab;

    [Header("Player")]
    public PlayerController _player;

    [Header("Cutscene")]
    public PlayableDirector _cutscene;

    [Header("StateMachine")]
    public StateMachine<EnemyController> _stateMachine { get; private set; }
    public EnemyIdleState _idleState;
    public EnemyMoveState _moveState;
    public EnemyHurtState _hurtState;
    public EnemyDeathState _deathState;
    public EnemyAttackState _attackState;
    public EnemyProjectileState _projectileState;

    public List<IState<EnemyController>> States = new List<IState<EnemyController>>();

    public IState<EnemyController> _currentState;
    public IState<EnemyController> _nextState;

    public Coroutine AIState;
    public Coroutine AILoop;

    public Transform _randomPoint;
    private void Awake()
    {
        _randomPoint = new GameObject().transform;
        _randomPoint.AddComponent<BorderCheck>();

        _animator.runtimeAnimatorController = _firstPhaseAnimationController;

        _stateMachine = new StateMachine<EnemyController>();

        _idleState = new EnemyIdleState();
        States.Add(_idleState);

        _moveState = new EnemyMoveState();
        States.Add(_moveState);

        _hurtState = new EnemyHurtState();
        States.Add(_hurtState);

        _deathState = new EnemyDeathState();
        States.Add(_deathState);

        _attackState = new EnemyAttackState();
        States.Add(_attackState);

        _projectileState = new EnemyProjectileState();
        States.Add(_projectileState);

        _stateMachine.Initialize(this, _idleState);
        _currentState = _idleState;
    }
    private void OnEnable()
    {
        _player.GetComponent<PlayerCombat>().PlayerDeath += StopAI;
    }
    private void OnDisable()
    {
        //When i stop the game it was throwing an unneccesary error, so i made a nullcheck. 
        if (_player != null)
        {
            _player.GetComponent<PlayerCombat>().PlayerDeath -= StopAI;
        }
    }
    private void Start()
    {
        AILoop = StartCoroutine(EnemyAIRoutine());
        StartCoroutine(CheckFlip());
    }
    private void Update()
    {
    }
    public IEnumerator EnemyAIRoutine()
    {
        yield return new WaitForSeconds(0.3f);
        while (true)
        {
            if (_isDead)
            {
                break;
            }
            if (_player._isDead)
            {
                ChangeState(_idleState);
                break;
            }
            float coolDown = Random.Range(0.3f, 0.6f);
            #region DecideAttackType
            int attackTypeDice = Random.Range(1, 3);
            if (_isStunning)
            {
                //I dont wanna it to change projectile state while it stunned.
                attackTypeDice = 2;
            }
            _nextState = attackTypeDice == 1 ? _projectileState : _attackState;

            if (_nextState == _stateMachine._previousState && _stateMachine._previousState == _projectileState)
            {
                //I dont wanna let it loop the projectile state. But it can loop attack state.
                yield return null;
                continue;
            }

            if (attackTypeDice == 1)
            {
                yield return AIState = StartCoroutine(GoProjectileState());
                _nextState = _projectileState;
                AIState = null;
                yield return null;
            }
            else if (attackTypeDice == 2)
            {
                yield return AIState = StartCoroutine(GoAttackState());
                _nextState = _attackState;
                AIState = null;
                yield return null;
            }
            #endregion
            yield return new WaitForSeconds(coolDown);

            if (_currentState != _idleState)
            {
                yield return new WaitUntil(() => _currentState == _idleState);
            }
        }
    }
    #region Projectile Scope
    public IEnumerator GoProjectileState()
    {
        //Gonna change it a random upper position instead of midscreen.
        yield return StartCoroutine(GoMoveState(ChooseRandomTransform()));
        FaceToPlayer();
        ChangeState(_projectileState);
        yield return new WaitUntil(() => _currentState == _idleState);
    }
    public void SpawnProjectile()
    {
        //Called on animation event.
        if (_spawnedProjectiles.Count < _projectileLimit)
        {
            _spawnedProjectiles.Add(_spawnManager.SpawnGameObject(_projectilePrefab, _projectileSpawnPoint));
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
            PlayAnim("Idle");
            PlayAnim("SpawnProjectile");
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
            if (_nextState == _attackState)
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
        yield return new WaitUntil(() => _currentState == _idleState);
    }
    public IEnumerator AttackTestCoroutine()
    {
        while (!_player._isDead)
        {
            ChangeState(_attackState);
            if (_currentState != _idleState)
            {
                yield return new WaitUntil(() => _currentState == _idleState);
            }
            yield return new WaitForSeconds(1f);
        }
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
    public void StopAI()
    {
        StopCoroutine(AILoop);
    }
    #region Others
    public void ChangeState(IState<EnemyController> newState)
    {
        if (_isDead)
        {
            return;
        }

        _stateMachine.ChangeState(this, newState);
        _currentState = newState;
    }
    public void PlayAnim(string stateName, float fade = -1f)
    {
        //This function has written by ai, just to add fade time to the animations which called by code.

        if (_currentAnim == stateName) return;
        _currentAnim = stateName;

        float f = fade < 0f ? _defaultFadeTime : fade;
        if (f <= 0f) _animator.Play(stateName, 0);
        else _animator.CrossFadeInFixedTime(stateName, f, 0);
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
            if (_currentState == _moveState)
            {
                yield return new WaitUntil(() => _currentState == _idleState);
                continue;
            }
            if (_currentState != _attackState && _currentState != _hurtState)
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
        }
        else
        {
            _animator.runtimeAnimatorController = _secondPhaseAnimationController;
            StartCoroutine(_enemyCombat.TranslateToPhase2());
            _isPhase2 = true;
        }
    }
    public void OnCutsceneEnd()
    {
        _player._playerInput.Enable();
        AILoop = StartCoroutine(EnemyAIRoutine());
    }
#endregion
}
