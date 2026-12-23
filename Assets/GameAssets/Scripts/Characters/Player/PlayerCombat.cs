using System;
using System.Collections;
using UnityEngine;

public class PlayerCombat : MonoBehaviour, IDamageable
{
    [Header("GameObjects")]
    public GameObject enemy;

    [Header("Components")]
    public HealthComponent _healthComponent;
    public PlayerController _playerController;

    [Header("Datas")]
    public WeaponData _weaponData;
    public BlockData _blockData;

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
            Debug.Log("Parried");
            parry -= parryAble.GetParried;
            return;
        }
        if (IsBlockSuccesful())
        {
            //Play Block SFX
            damage *= ((100 - _blockData._blockDirections[blockDirectionIndex]._damageAbsorption) / 100);
        }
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
            enemy.GetComponent<IDamageable>().TakeDamage(data.damage, data.postureDamage, gameObject);
            float knockbackDirection = Mathf.Sign(enemy.transform.position.x - transform.position.x);
            enemy.GetComponent<EnemyCombat>()._knockbackCoroutine = StartCoroutine(enemy.GetComponent<EnemyCombat>().ApplyKnockback(knockbackDirection, data.knockbackForce, data.knockbackDuration));
        }
        StartCoroutine(HitStop(data.hitStop));
    }
    public IEnumerator HitStop(float duration)
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = 1f;
    }
}
