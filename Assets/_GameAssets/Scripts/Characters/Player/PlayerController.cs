using DG.Tweening;
using System;
using System.Collections;
using TMPro;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("Props")]
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _jumpForce = 5f;
    [SerializeField] private float _dashSpeed = 10f;
    [SerializeField] private float _groundCheckRadius = 0.15f;
    [SerializeField] private float _coyoteTime = 0.1f;
    private float _coyoteTimer;
    public int _healthPotCount = 1;
    [SerializeField] private float _wallJumpForceX;
    public float _edgeGrabLockTime = 0.2f;
    public float _edgeGrabLockTimer;

    [Header("Checks")]
    public bool _isMoving;
    public bool _facingRight = true;
    public bool _isGrounded;
    public bool _canJump = true;
    public bool _isCrouching = false;
    public bool _isStunning = false;
    public bool _isDead = false;
    public bool _onWall;
    public bool _edgeGrabLock;
    public bool _isClimbing;
    public bool _isWallJumpLocked;
    private bool _touchingToWall;

    [Header("SFX")]
    public AudioClip _estusSFX;
    public AudioClip _cantUseSFX;

    [Header("Transforms")]
    public Transform _groundCheckTransform;
    public Transform _frontOfPlayer;
    public Transform _behindOfPlayer;
    public Transform _hpPotUI;
    public Transform _grabbedEdge;
    public Transform _hand;
    public CinemachineCamera _camera;

    public TMP_Text _potText;
    public Image _hpPotBGImage;
    public Image _hpPotImage;

    [Header("Components")]
    public Rigidbody2D _rigidbody;
    public Animator _animator;
    public BoxCollider2D _collider;
    public HealthComponent _healthComponent;
    public PlayerCombat _playerCombat;
    public AudioSource _audioSource;
    public AnimationManager _animManager;
    private AudioSource _footAudioSource;

    [Header("StateMachine")]
    public StateMachine<PlayerController> _stateMachine { get; private set; }
    public IdleState _idleState;
    public MoveState _moveState;
    public JumpState _jumpState;
    public DashState _dashState;
    public AttackState _attackState;
    public CrouchState _crouchState;
    public HurtState _hurtState;
    public BlockState _blockState;
    public DeathState _deathState;
    public OnWallState _onWallState;
    public WallJumpState _wallJumpState;
    public FallState _fallState;

    [Header("LayerMask")]
    public LayerMask _groundLayer;

    [Header("Others")]
    public PhysicsMaterial2D _physicsMaterial;
    public PhysicsMaterial2D _physicsMaterialOnWall;

    [Header("NotVisibleInInspector")]
    public PlayerInput _playerInput { get; private set; }
    [HideInInspector] public float _standardColliderOffsetY = -0.3334965f;
    [HideInInspector] public float _standardColliderSizeY = 2.553758f;
    [HideInInspector] public float _colliderOffsetYWhileCrouching = -0.85f;
    [HideInInspector] public float _colliderSizeYWhileCrouching = 1.4f;
    [HideInInspector] public Vector2 moveVector;
    private Coroutine _stateSfxRoutine;
    private void Awake()
    {
        _rigidbody.sharedMaterial = _physicsMaterial;

        _playerInput = new PlayerInput();

        _stateMachine = new StateMachine<PlayerController>();

        _moveState = new MoveState();
        _idleState = new IdleState();
        _jumpState = new JumpState();
        _dashState = new DashState();
        _attackState = new AttackState();
        _crouchState = new CrouchState();
        _hurtState = new HurtState();
        _blockState = new BlockState();
        _deathState = new DeathState();
        _onWallState = new OnWallState();
        _wallJumpState = new WallJumpState();
        _fallState = new FallState();

        _stateMachine.Initialize(this, _idleState);

        _footAudioSource = _groundCheckTransform.GetComponent<AudioSource>();
    }
    private void OnEnable()
    {
        SetInputHandler(true);
        _playerCombat.PlayerDeath += OnPlayerDeath;
    }
    private void OnDisable()
    {
        SetInputHandler(false);
        _playerCombat.PlayerDeath -= OnPlayerDeath;
    }
    private void Update()
    {
        _isCrouching = _playerInput.Player.Crouch.IsPressed();
        _stateMachine.Update(this);
        MoveInputHandler();
        UsePot();
        UpdatePotUI();
        _edgeGrabLockTimer -= Time.deltaTime;
        _edgeGrabLockTimer = Mathf.Clamp(_edgeGrabLockTimer, 0f, _edgeGrabLockTime);

        _edgeGrabLock = _edgeGrabLockTimer != 0f;
    }
    private void FixedUpdate()
    {
        _stateMachine.FixedUpdate(this);
        GroundCheck();
        if (_stateMachine._currentState.allowsMovement)
        {
            Move(moveVector);
            _frontOfPlayer.position = new Vector3(transform.position.x + 2.35f, transform.position.y, transform.position.z);
            _behindOfPlayer.position = new Vector3(transform.position.x - 2.35f, transform.position.y, transform.position.z);
        }
    }
    public void UsePot()
    {
        if (!_playerInput.Player.UsePot.WasPressedThisFrame()) return;

        bool canUse = _isGrounded && _healthPotCount > 0 && _healthComponent.targetHealth < _healthComponent.maxHealth;

        if (canUse)
        {
            SFXManager.instance.PlaySFX(_estusSFX, _audioSource);
            _healthComponent.RecoverHealth(50f);
            _healthPotCount--;
        }
        else
        {
            SFXManager.instance.PlaySFX(_cantUseSFX, _audioSource);
            _hpPotUI.DOComplete();
            _hpPotUI.DOShakePosition(0.2f, 40f, 120, 90f, false, true);
        }
    }
    public void UpdatePotUI()
    {
        _potText.text = _healthPotCount.ToString();
        if (_healthPotCount == 0)
        {
            _hpPotBGImage.color = UIManager.instace.ChangeColor(135, 135, 135, 225);
            _hpPotImage.color = UIManager.instace.ChangeColor(135, 135, 135, 225);
            _potText.color = UIManager.instace.ChangeColor(135, 135, 135, 225);
        }
        else
        {
            _hpPotImage.color = Color.white;
            _hpPotBGImage.color = Color.white;
            _potText.color = Color.white;
        }
    }
    public void ReturnToIdle()
    {
        //Called on animation event.
        ChangeState(_idleState);
    }
    public void CrouchLoop()
    {
        //Called on animation event.
        if (_playerInput.Player.Crouch.IsPressed())
        {
            _animManager.PlayAnim("CrouchLoop", 0.1f);
        }
    }
    public void BlockLoop()
    {
        //Called on animation event
        if (_stateMachine._currentState != _blockState) return;

        if (_playerInput.Player.Block.IsPressed())
        {
            _animManager.PlayAnim("BlockLoop", 0.1f);
        }
    }
    public void MoveInputHandler()
    {
        moveVector = _playerInput.Player.Move.ReadValue<Vector2>();
        _isMoving = moveVector.x != 0f;
        CheckFacing();
    }
    public void Jump()
    {
        _rigidbody.AddForce(Vector2.up * _jumpForce, ForceMode2D.Impulse);
        float timer = _coyoteTime;
    }
    public void WallJump()
    {
        ResetClimb();

        float direction = _facingRight ? -1f : 1f;
        Flip();

        _rigidbody.position += new Vector2(direction * 0.15f, 0f); // duvardan ayýr
        _rigidbody.linearVelocity = Vector2.zero;
        _rigidbody.AddForce(new Vector2(direction * _wallJumpForceX, _jumpForce * 1.2f), ForceMode2D.Impulse);

        _edgeGrabLockTimer = _edgeGrabLockTime;

        Bounds b = _collider.bounds;
        RaycastHit2D ceiling = Physics2D.BoxCast(b.center, b.size * 0.9f, 0f, Vector2.up, 0.5f, _groundLayer);

        if (ceiling.collider != null)
            StartCoroutine(IgnoreWall(ceiling.collider));

        LeaveWall();
    }
    private IEnumerator IgnoreWall(Collider2D wall)
    {
        Physics2D.IgnoreCollision(_collider, wall, true);
        yield return new WaitForSeconds(0.2f);
        Physics2D.IgnoreCollision(_collider, wall, false);
    }

    public void ClimbWall()
    {
        if (_isClimbing || _grabbedEdge == null || _onWallState.onWallTimer <= 0.25f) return;
        if (!_grabbedEdge.GetComponent<ClimpableCheck>().isClimpable) return;
        _isClimbing = true;

        _rigidbody.DOKill();
        _rigidbody.linearVelocity = Vector2.zero;
        _rigidbody.bodyType = RigidbodyType2D.Kinematic;

        _animManager.PlayAnim("Climb");
    }
    public void ClimbStep(int frame)
    {

        //Called on animation event.
        if (!_isClimbing) return;

        Vector2 step;
        switch (frame)
        {
            case 2 or 3:
                step = new Vector2(0f, 1.3f / 3f + 0.1f);
                break;
            case 4:
                step = new Vector2(0f, 1.3f / 3f + 0.5f);
                break;
            case 5:
                step = new Vector2(0.65f, 0.15f);
                break;
            case 7:
                step = new Vector2(0f, 0.81f);
                break;
            default:
                step = Vector2.zero;
                break;
        }
        step.x *= _facingRight ? 1f : -1f;
        transform.position += (Vector3)step;
    }

    // Animation event
    public void EndClimb()
    {
        if (!_isClimbing) return;
        _isClimbing = false;

        _rigidbody.bodyType = RigidbodyType2D.Dynamic;
        _edgeGrabLockTimer = _edgeGrabLockTime;
        LeaveWall();
        ChangeState(_idleState);
    }
    public void ResetClimb()
{
    if (!_isClimbing) return;
    _isClimbing = false;

    _rigidbody.bodyType = RigidbodyType2D.Dynamic;
}
    public void Dash()
    {
        //Called on animation event.
        if (_touchingToWall)
        {
            float direction = _facingRight ? -1f : 1f;
            _rigidbody.position -= new Vector2(0.25f * direction, 0f);
        }
        float dashDirection = _facingRight ? 1f : -1f;
        _rigidbody.linearVelocity = new Vector2(dashDirection * _dashSpeed, _rigidbody.linearVelocity.y);
    }
    public void EndDash()
    {
        //Called on animation event.
        _rigidbody.linearVelocity = new Vector2(0f, _rigidbody.linearVelocity.y);
        _dashState.Finish();
    }
    public void EndAttack()
    {
        //Called on animation event.
        _attackState.Finish();
    }
    public bool IsJumpTriggered()
    {
        if (CanCoyoteJump() && _playerInput.Player.Jump.WasPressedThisFrame())
        {
            _coyoteTimer = 0f;
            return true;
        }
        return false;
    }
    public bool IsDashTriggered()
    {
        if (_playerInput.Player.Dash.WasPressedThisFrame())
        {
            return true;
        }
        return false;
    }
    public bool IsAttackTriggered()
    {
        if (_playerInput.Player.Attack.WasPressedThisFrame())
        {
            return true;
        }
        return false;
    }
    public void GroundCheck()
    {
        _isGrounded = Physics2D.OverlapCircle(_groundCheckTransform.position, _groundCheckRadius, _groundLayer);

        if (_isGrounded)
        {
            _coyoteTimer = _coyoteTime;
        }
        else
        {
            _coyoteTimer -= Time.fixedDeltaTime;
        }
    }
    public bool CanCoyoteJump()
    {
        return _coyoteTimer > 0f;
    }
    public void Move(Vector2 moveVector)
    {
        _rigidbody.linearVelocity = new Vector2(moveVector.x * _moveSpeed, _rigidbody.linearVelocity.y);
    }
    public void ChangeState(IState<PlayerController> newState)
    {
        _stateMachine.ChangeState(this, newState);
    }
    public void CheckFacing()
    {
        if (moveVector.x > 0f && !_facingRight)
        {
            Flip();
        }
        else if (moveVector.x < 0f && _facingRight)
        {
            Flip();
        }
    }
    public void Flip()
    {
        if (_stateMachine._currentState != _attackState && _stateMachine._currentState != _dashState && _stateMachine._currentState != _onWallState)
        {
            float scaleX = transform.localScale.x;
            scaleX *= -1f;
            _facingRight = !_facingRight;
            transform.localScale = new Vector3(scaleX, transform.localScale.y, transform.localScale.z);
        }
    }
    public void OnPlayerDeath()
    {
        _playerInput.Disable();
        _isDead = true;
        _animManager.PlayAnim("Death", 0.1f);
    }
    public void SetInputHandler(bool enabled)
    {
        if (enabled) _playerInput.Enable();
        else _playerInput.Disable();
    }
    public IEnumerator PlayStateSFX(AudioClip audio)
    {
        IState<PlayerController> current = _stateMachine._currentState;
        _footAudioSource.volume = 1f;
        SFXManager.instance.PlaySFX(audio, _footAudioSource);
        yield return new WaitUntil(() => _stateMachine._currentState != current);
        _footAudioSource.Stop();
    }
    public void PlaySFXOnState(AudioClip audio)
    {
        if (_stateSfxRoutine != null) StopCoroutine(_stateSfxRoutine);
        _stateSfxRoutine = StartCoroutine(PlayStateSFX(audio));
    }
    public void MoveHandToEdge()
    {
        if (_grabbedEdge == null) return;

        Vector3 distance = _grabbedEdge.position - _hand.position;
        _rigidbody.DOMove(_rigidbody.position + (Vector2)distance, 0.2f).SetUpdate(UpdateType.Fixed).WaitForCompletion();
    }
    public void PlayEdgeIdleAnim()
    {
        //Called on animation event.
        if (_stateMachine._currentState != _onWallState || _isClimbing) return;
        _animManager.PlayAnim("Edge-Idle");
    }
    public void LeaveWall()
    {
        _grabbedEdge = null;
        _rigidbody.sharedMaterial = _physicsMaterial;
        _collider.sharedMaterial = _physicsMaterial;
        _onWall = false;
        _touchingToWall = false;
    }
    private void OnCollisionEnter2D(Collision2D c)
    {
        Debug.Log($"çarptý: {c.collider.name} normal={c.GetContact(0).normal}");
    }
    private void OnCollisionStay2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Wall"))
        {
            _touchingToWall = true;
            if (_isClimbing || _stateMachine._currentState == _onWallState) return;

            Transform edge1 = collision.transform.Find("Edge");
            Transform edge2 = collision.transform.Find("Edge1");

            float d1 = edge1 != null ? Vector2.Distance(transform.position, edge1.position) : float.MaxValue;
            float d2 = edge2 != null ? Vector2.Distance(transform.position, edge2.position) : float.MaxValue;

            Transform edge = d1 < d2 ? edge1 : edge2;

            if (Mathf.Min(d1, d2) <= 1.3f && _edgeGrabLockTimer <= 0f)
            {
                float edgeDirection = edge.position.x - transform.position.x;

                if (_facingRight ? edgeDirection > 0f : edgeDirection < 0f)
                {
                    _grabbedEdge = edge;
                    ChangeState(_onWallState);
                    return;
                }
            }

            _rigidbody.sharedMaterial = _physicsMaterialOnWall;
            _collider.sharedMaterial = _physicsMaterialOnWall;
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            _touchingToWall = false;
            _rigidbody.sharedMaterial = _physicsMaterial;
            _collider.sharedMaterial = _physicsMaterial;
        }
    }
}
