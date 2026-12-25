using DG.Tweening;
using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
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

    [Header("Managers")]
    public SpawnManager _spawnManager;

    [Header("Checks")]
    public bool _isMoving;
    public bool _facingRight = true;
    public bool _isGrounded;
    public bool _isJumping;
    public bool _isDashing;
    public bool _isAttacking;
    public bool _canJump = true;
    public bool _isCrouching = false;
    public bool _isStunning = false;
    public bool _isDead = false;
    public bool _onWall;

    [Header("SFX")]
    public AudioClip _estusSFX;
    public AudioClip _cantUseSFX;

    [Header("Transforms")]
    public Transform _groundCheckTransform;
    public Transform _frontOfPlayer;
    public Transform _behindOfPlayer;
    public Transform _hpPotUI;
    public TMP_Text _potText;
    public Image _hpPotBGImage;
    public Image _hpPotImage;

    [Header("Animation")]
    public float _defaultFadeTime = 0.1f;
    private string _currentAnim;

    [Header("Components")]
    public Rigidbody2D _rigidbody;
    public Animator _animator;
    public BoxCollider2D _collider;
    public HealthComponent _healthComponent;
    public PlayerCombat _playerCombat;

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

    [Header("Others")]
    public PhysicsMaterial2D _physicsMaterial;
    public PhysicsMaterial2D _physicsMaterialOnWall;

    [Header("NotVisibleInInspector")]
    public PlayerInput _playerInput;
    [HideInInspector] public float _standardColliderOffsetY = -0.3334965f;
    [HideInInspector] public float _standardColliderSizeY = 2.553758f;
    [HideInInspector] public float _colliderOffsetYWhileCrouching = -0.85f;
    [HideInInspector] public float _colliderSizeYWhileCrouching = 1.4f;
    [HideInInspector] public Vector2 moveVector;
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

        _stateMachine.Initialize(this, _idleState);
    }
    private void OnEnable()
    {
        _playerInput.Enable();
    }
    private void OnDisable()
    {
        _playerInput.Disable();
    }
    private void Update()
    {
        _isCrouching = _playerInput.Player.Crouch.IsPressed();
        _stateMachine.Update(this);
        MoveInputHandler();
        UsePot();
        if (_healthPotCount == 0)
        {
            _hpPotBGImage.color = new Color32(135, 135, 135, 255);
            _hpPotImage.color = new Color32(135, 135, 135, 255);
            _potText.color = new Color32(135, 135, 135, 255);
        }
        else
        {
            _hpPotImage.color = Color.white;
            _hpPotBGImage.color = Color.white;
            _potText.color = Color.white;
        }
    }
    private void FixedUpdate()
    {
        _stateMachine.FixedUpdate(this);
        GroundCheck();
        if (!_isDashing && !_isAttacking && !_isCrouching && !_playerCombat._isBlocking && !_isStunning)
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
            _playerCombat.PlaySFX(_estusSFX);
            _healthComponent.RecoverHealth(50f);
            _healthPotCount--;
            _potText.text = _healthPotCount.ToString();
        }
        else
        {
            _playerCombat.PlaySFX(_cantUseSFX);
            _hpPotUI.DOComplete();
            _hpPotUI.DOShakePosition(0.2f, 40f, 120, 90f, false, true);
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
            PlayAnim("CrouchLoop", 0.1f);
        }
    }
    public void BlockLoop()
    {
        //Called on animation event
        if (_stateMachine._currentState != _blockState) return;

        if (_playerInput.Player.Block.IsPressed())
        {
            PlayAnim("BlockLoop" ,0.1f);
        }
    }
    public void PlayAnim(string stateName, float fade = -1f)
    {
        if (_currentAnim == stateName) return;
        _currentAnim = stateName;

        float f = fade < 0f ? _defaultFadeTime : fade;
        if (f <= 0f) _animator.Play(stateName, 0);
        else _animator.CrossFadeInFixedTime(stateName, f, 0);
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
    public void Dash()
    {
        Vector2 dashDirection = _facingRight ? Vector2.right : Vector2.left;
        _rigidbody.linearVelocity = dashDirection * _dashSpeed;
    }
    public IEnumerator EndJump()
    {
        //Called on animation event.
        while (_isJumping)
        {
            if (_isJumping && _isGrounded)
            {
                _isJumping = false;
            }
            yield return null;
        }
    }
    public void EndDash()
    {
        //Called on animation event.
        _rigidbody.linearVelocity = new Vector2(0f, _rigidbody.linearVelocity.y);
        _isDashing = false;
    }
    public void EndAttack()
    {
        //Called on animation event.
        _isAttacking = false;
    }
    public bool IsJumpTriggered()
    {
        if (CanCoyoteJump() && _isGrounded && _playerInput.Player.Jump.WasPressedThisFrame())
        {
            _isJumping = true;
            _coyoteTimer = 0f;
            return true;
        }
        return false;
    }
    public bool IsDashTriggered()
    {
        if (_playerInput.Player.Dash.WasPressedThisFrame())
        {
            _isDashing = true;
            return true;
        }
        return false;
    }
    public bool IsAttackTriggered()
    {
        if (_playerInput.Player.Attack.WasPressedThisFrame())
        {
            _isAttacking = true;
            return true;
        }
        return false;
    }
    public void GroundCheck()
    {
        _isGrounded = Physics2D.OverlapCircle(_groundCheckTransform.position, _groundCheckRadius, LayerMask.GetMask("Ground"));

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
        if (!_isAttacking && !_isDashing)
        {
            float scaleX = transform.localScale.x;
            scaleX *= -1f;
            _facingRight = !_facingRight;
            transform.localScale = new Vector3(scaleX, transform.localScale.y, transform.localScale.z);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            _onWall = true;
            _rigidbody.sharedMaterial = _physicsMaterialOnWall;
            _collider.sharedMaterial = _physicsMaterialOnWall;
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            _onWall = false;
            _rigidbody.sharedMaterial = _physicsMaterial;
            _collider.sharedMaterial = _physicsMaterial;
        }
    }
}
