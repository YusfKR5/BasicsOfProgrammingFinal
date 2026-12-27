using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class PlayerCombat : MonoBehaviour, IDamageable
{
    [Header("GameObjects")]
    public EnemyCombat enemy;
    public GameObject _defeatPanel;

    [Header("Components")]
    public AudioSource _audioSource;
    public HealthComponent _healthComponent;
    public PlayerController _playerController;
    public CinemachineImpulseSource _impulseSource;
    public CinemachineImpulseDefinition.ImpulseShapes _impulseShape;

    [Header("Datas")]
    public AttackData currentAttackData;
    public WeaponData _weaponData;
    public BlockData _blockData;

    [Header("SFX")]
    public AudioClip _takeDamageSFX;

    [Header("VFX")]
    public GameObject _bloodVFX;


    [Header("Parry")]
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

        if (IsParrySuccesful(damageGiver))
        {
            if (damageGiver.TryGetComponent<IParryable>(out IParryable parryAble))
            {
                parry += parryAble.GetParried;
            }
            parry?.Invoke(_blockData._parryStaminaReduce);
            _impulseShape = CinemachineImpulseDefinition.ImpulseShapes.Recoil;
            ApplyImpactEffects(_weaponData.attackDatas[_attackIndex].hitStop, _blockData._parryCameraShakeForce, 0.2f, _impulseSource, _impulseShape);
            SFXManager.instance.PlaySFX(_blockData._parrySFXPrefab, _audioSource);
            SpawnVFX(_blockData._blockVFXPrefab, _attackOrigin);
            DamagePopupGenerator.instance.CreatePupUp(_attackOrigin.position, "DEFLECT");

            if (parryAble != null)
            {
                parry -= parryAble.GetParried;
            }
            return;
        }
        if (IsBlockSuccesful(damageGiver.transform))
        {
            _impulseShape = CinemachineImpulseDefinition.ImpulseShapes.Bump;
            damage *= ((100 - _blockData._blockDirections[blockDirectionIndex]._damageAbsorption) / 100);
            SFXManager.instance.PlaySFX(_blockData._blockSFXPrefab, _audioSource);
            SpawnVFX(_blockData._blockVFXPrefab, _attackOrigin);
        }
        else
        {
            _impulseShape = CinemachineImpulseDefinition.ImpulseShapes.Rumble;
            SFXManager.instance.PlaySFX(_takeDamageSFX, _audioSource);
            SpawnVFX(_bloodVFX, transform);

            float knockbackDirection = Mathf.Sign(transform.position.x - enemy.transform.position.x);
            _knockbackCoroutine = StartCoroutine(ApplyKnockback(knockbackDirection, enemy._attackData.knockbackForce, enemy._attackData.knockbackDuration, damageGiver));
        }
        ApplyCameraShake(0.2f, 0.2f, _impulseSource, _impulseShape);
        _healthComponent.targetHealth = _healthComponent.health - damage;
        _healthComponent.targetHealth = Mathf.Clamp(_healthComponent.targetHealth, 0, _healthComponent.maxHealth);
        StartCoroutine(_healthComponent.SetHealth());
        if (IsBlockSuccesful(damageGiver.transform) && _blockData._blockDirections[blockDirectionIndex]._damageAbsorption == 100)
        {
            return;
        }
        if (_healthComponent.targetHealth <= 0f)
        {
            _playerController.ChangeState(_playerController._deathState);
            return;
        }
        _playerController.ChangeState(_playerController._hurtState);
    }
    public void Death()
    {
        PlayerDeath.Invoke();

        _defeatPanel.SetActive(true);
    }
    public IEnumerator ApplyKnockback(float direction, float force, float duration, GameObject damageGiver)
    {
        if (IsParrySuccesful(damageGiver))
        {
            yield break;
        }
        if (IsBlockSuccesful(damageGiver.transform))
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
    public float GetTheAngleBetweenPlayerAndTranfom(Transform target)
    {
        bool facingRight = GetComponent<PlayerController>()._facingRight;
        if (facingRight)
        {
            return Vector2.SignedAngle(transform.right, target.transform.position - transform.position);
        }
        else
        {
            return - Vector2.SignedAngle(-transform.right, target.transform.position - transform.position);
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
    public bool IsParrySuccesful(GameObject damageGiver)
    {
        _isParried = false;

        _isParried = IsBlockSuccesful(damageGiver.transform) &&_isBlocking && _parryTimer < _blockData._parryWindowEnd;

        return _isParried;
    }
    public void StartParryWindow()
    {
        if (_parryCoroutine != null) StopCoroutine(_parryCoroutine);
        _parryCoroutine = StartCoroutine(ParryWindow(_blockData._parryWindowStart));
    }
    public bool IsBlockSuccesful(Transform blockTarget)
    {
        bool isBlocked = false;
        blockDirectionIndex = 0;
        foreach (var blockDirection in _blockData._blockDirections)
        {
            float minAngle = blockDirection._minBlockAngle;
            float maxAngle = blockDirection._maxBlockAngle;
            if (GetTheAngleBetweenPlayerAndTranfom(blockTarget) >= minAngle && GetTheAngleBetweenPlayerAndTranfom(blockTarget) <= maxAngle && _isBlocking)
            {
                isBlocked = true; break;
            }
            blockDirectionIndex++;
        }

        return isBlocked;
    }
    public void Attack(int attackDataIndexInWeaponData)
    {
        currentAttackData = _weaponData.attackDatas[attackDataIndexInWeaponData]; // 0 is standard, 1 is dashattack.
        Collider2D[] affectedEnemies = Physics2D.OverlapCircleAll(_attackOrigin.position, _attackRadius, _enemyLayer);
        foreach (Collider2D enemy in affectedEnemies)
        {
            _impulseShape = CinemachineImpulseDefinition.ImpulseShapes.Explosion;
            enemy.TryGetComponent<CinemachineImpulseSource>(out CinemachineImpulseSource source);
            ApplyCameraShake(0.25f, 0.15f, source, _impulseShape);
            enemy.GetComponent<IDamageable>().TakeDamage(currentAttackData.damage, currentAttackData.postureDamage, gameObject);
            SFXManager.instance.PlaySFX(_weaponData.attackDatas[_attackIndex].AttackSFX, _audioSource); 
        }
        StartHitStop(_weaponData.attackDatas[attackDataIndexInWeaponData].hitStop);
    }
    public void PlaySFXOnAnimation(AudioClip audio)
    {
        //Called on animation event.
        SFXManager.instance.PlaySFX(audio, _audioSource);
    }
    public void SpawnVFX(GameObject VFX, Transform transform)
    {
        if (VFX == null || transform == null) return;
        SpawnManager.instance.SpawnGameObject(VFX, transform);
    }
    public void ApplyCameraShake(float force, float duration, CinemachineImpulseSource source, CinemachineImpulseDefinition.ImpulseShapes shakeType)
    {
        CameraEffectsManager.instance.ShakeCamera(force, duration, source, shakeType);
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
