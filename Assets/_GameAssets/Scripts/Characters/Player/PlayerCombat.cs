using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class PlayerCombat : MonoBehaviour, IDamageable
{
    [Header("GameObjects")]
    public GameObject enemy;
    public GameObject _defeatPanel;

    [Header("Components")]
    public AudioSource _audioSource;
    public HealthComponent _healthComponent;
    public PlayerController _playerController;
    public CinemachineImpulseSource _impulseSource;
    public CinemachineImpulseDefinition.ImpulseShapes _impulseShape;

    [Header("Managers")]
    public SpawnManager _spawnManager;
    public CameraEffectsManager _cameraEffectsManager;
    public DamagePopupGenerator _damagePopupGenerator;

    [Header("Datas")]
    public WeaponData _weaponData;
    public BlockData _blockData;

    [Header("SFX")]
    public AudioClip _takeDamageSFX;

    [Header("VFX")]
    public GameObject _bloodVFX;

    public bool _isParried;
    public float _parryTimer;

    public Coroutine _knockbackCoroutine;
    private Coroutine _parryCoroutine;

    public int blockDirectionIndex;

    public Transform _attackOrigin;
    public LayerMask _enemyLayer;
    public float _attackRadius;

    public bool _isBlocking = false;

    public int _attackIndex = 0;

    public event Action<float> parry;

    private Color originalColor;

    public event Action PlayerDeath;

    private void Awake()
    {
        _defeatPanel.SetActive(false);
        _blockData = _weaponData.GetData<BlockData>();
        originalColor = GetComponent<SpriteRenderer>().color;
    }
    private void Update()
    {
        if (_blockData != null)
        {
            _isBlocking = GetComponent<PlayerController>()._playerInput.Player.Block.IsPressed();
        }
    }
    public void ApplyImpactEffects(float hitStop, float shakeForce, float shakeDuration, CinemachineImpulseSource source , CinemachineImpulseDefinition.ImpulseShapes shakeType)
    {
        StartHitStop(hitStop);
        ApplyCameraShake(shakeForce, shakeDuration, source, shakeType);
    }
    public void TakeDamage(float damage, float postureDamage, GameObject damageGiver)
    {
        if (_playerController._isDead) return;

        if (IsParrySuccesful())
        {
            if (damageGiver.TryGetComponent<IParryable>(out IParryable parryAble))
            {
                parry += parryAble.GetParried;
            }
            parry?.Invoke(_blockData._parryStaminaReduce);
            _impulseShape = CinemachineImpulseDefinition.ImpulseShapes.Recoil;
            ApplyImpactEffects(_weaponData.attackDatas[_attackIndex].hitStop, _blockData._parryCameraShakeForce, 0.2f, _impulseSource, _impulseShape);
            PlaySFX(_blockData._parrySFXPrefab);
            SpawnVFX(_blockData._blockVFXPrefab, _attackOrigin);
            _damagePopupGenerator.CreatePupUp(_attackOrigin.position, "DEFLECT");

            Debug.Log("Parried");
            parry -= parryAble.GetParried;
            return;
        }
        if (IsBlockSuccesful())
        {
            _impulseShape = CinemachineImpulseDefinition.ImpulseShapes.Bump;
            damage *= ((100 - _blockData._blockDirections[blockDirectionIndex]._damageAbsorption) / 100);
            PlaySFX(_blockData._blockSFXPrefab);
            SpawnVFX(_blockData._blockVFXPrefab, _attackOrigin);
        }
        else
        {
            _impulseShape = CinemachineImpulseDefinition.ImpulseShapes.Rumble;
            PlaySFX(enemy.GetComponent<EnemyCombat>()._attackData.AttackSFX);
            PlaySFX(_takeDamageSFX);
            SpawnVFX(_bloodVFX, transform);
        }
        ApplyCameraShake(0.2f, 0.2f, _impulseSource, _impulseShape);
        _healthComponent.targetHealth = _healthComponent.health - damage;
        _healthComponent.targetHealth = Mathf.Clamp(_healthComponent.targetHealth, 0, _healthComponent.maxHealth);
        StartCoroutine(_healthComponent.SetHealth());
        if (_healthComponent.targetHealth <= 0f)
        {
            _playerController.ChangeState(_playerController._deathState);
            return;
        }
        _playerController.ChangeState(_playerController._hurtState);
    }
    public void Death()
    {
        _playerController._playerInput.Disable();
        _playerController._isDead = true;
        _playerController.PlayAnim("Death", 0.1f);

        PlayerDeath.Invoke();

        _defeatPanel.SetActive(true);
    }
    public IEnumerator ApplyKnockback(float direction, float force, float duration)
    {
        if (IsParrySuccesful())
        {
            yield break;
        }
        if (IsBlockSuccesful())
        {
            force *= ((100 - _blockData._blockDirections[blockDirectionIndex]._knockbackAbsorption) / 100);
        }
        _playerController._isStunning = true;
        _playerController._rigidbody.linearVelocityX = direction * force;
        GetComponent<SpriteRenderer>().color = Color.red;
        float timer = duration;
        while (timer > 0)
        {
            timer -= Time.deltaTime;
            yield return null;
        }
        GetComponent<SpriteRenderer>().color = originalColor;
        yield return null;
        _playerController._isStunning = false;
        yield return null;

        _knockbackCoroutine = null;
    }
    public float GetTheAngleBetweenPlayerAndEnemy()
    {
        bool facingRight = GetComponent<PlayerController>()._facingRight;
        if (facingRight)
        {
            return Vector2.SignedAngle(transform.right, enemy.transform.position - transform.position);
        }
        else
        {
            return - Vector2.SignedAngle(-transform.right, enemy.transform.position - transform.position);
        }
    }
    public IEnumerator ParryWindow(float parryWindowStart)
    {
        _parryTimer = _blockData._parryWindowEnd;
        yield return new WaitForSeconds(parryWindowStart);

        _parryTimer = _blockData._parryWindowStart;
        while (_isBlocking)
        {
            _parryTimer += Time.deltaTime;
            yield return null;
        }
    }
    public bool IsParrySuccesful()
    {
        _isParried = false;

        _isParried = IsBlockSuccesful() &&_isBlocking && _parryTimer < _blockData._parryWindowEnd;

        return _isParried;
    }
    public void StartParryWindow()
    {
        if (_parryCoroutine != null) StopCoroutine(_parryCoroutine);
        _parryCoroutine = StartCoroutine(ParryWindow(_blockData._parryWindowStart));
    }
    public bool IsBlockSuccesful()
    {
        bool isBlocked = false;
        blockDirectionIndex = 0;
        foreach (var blockDirection in _blockData._blockDirections)
        {
            float minAngle = blockDirection._minBlockAngle;
            float maxAngle = blockDirection._maxBlockAngle;
            if (GetTheAngleBetweenPlayerAndEnemy() >= minAngle && GetTheAngleBetweenPlayerAndEnemy() <= maxAngle && _isBlocking)
            {
                isBlocked = true; break;
            }
            blockDirectionIndex++;
        }

        return isBlocked;
    }
    public void Attack(int attackDataIndexInWeaponData)
    {
        AttackData data = _weaponData.attackDatas[attackDataIndexInWeaponData]; // 0 is standard, 1 is dashattack.
        Collider2D[] affectedEnemies = Physics2D.OverlapCircleAll(_attackOrigin.position, _attackRadius, _enemyLayer);
        foreach (Collider2D enemy in affectedEnemies)
        {
            _impulseShape = CinemachineImpulseDefinition.ImpulseShapes.Explosion;
            enemy.TryGetComponent<CinemachineImpulseSource>(out CinemachineImpulseSource source);
            ApplyCameraShake(0.25f, 0.15f, source, _impulseShape);
            enemy.GetComponent<IDamageable>().TakeDamage(data.damage, data.postureDamage, gameObject);
            float knockbackDirection = Mathf.Sign(enemy.transform.position.x - transform.position.x);
            if (enemy.TryGetComponent<EnemyCombat>(out EnemyCombat combat))
            {
                enemy.GetComponent<EnemyCombat>()._knockbackCoroutine = StartCoroutine(enemy.GetComponent<EnemyCombat>().ApplyKnockback(knockbackDirection, data.knockbackForce, data.knockbackDuration));
            }
        }
        StartHitStop(_weaponData.attackDatas[attackDataIndexInWeaponData].hitStop);
    }
    public IEnumerator PlaySFXOnState(AudioClip audio)
    {
        IState<PlayerController> current = _playerController._stateMachine._currentState;
        _audioSource.volume = 0.7f;
        _audioSource.PlayOneShot(audio);
        yield return new WaitUntil(() => _playerController._stateMachine._currentState != current);
        _audioSource.Stop();
    }
    public void PlaySFX(AudioClip audio)
    {
        float pitch = UnityEngine.Random.Range(0.8f, 1.25f);
        _audioSource.pitch = pitch;
        _audioSource.PlayOneShot(audio);
    }
    public void SpawnVFX(GameObject VFX, Transform transform)
    {
        if (VFX == null || transform == null) return;
        _spawnManager.SpawnGameObject(VFX, transform);
    }
    public void ApplyCameraShake(float force, float duration, CinemachineImpulseSource source, CinemachineImpulseDefinition.ImpulseShapes shakeType)
    {
        _cameraEffectsManager.ShakeCamera(force, duration, source, shakeType);
    }
    public void StartHitStop(float duration)
    {
        StartCoroutine(HitStop(duration));
    }
    public IEnumerator HitStop(float duration)
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = 1f;
    }
}
