using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyCombat : DeathDifferantier, IDamageable, IParryable
{
    [Header("Components")]
    [SerializeField] private EnemyController _enemyController;
    public HealthComponent _healthComponent;
    public PostureComponent _postureComponent;
    public MusicManager _musicManager;
    public SpawnManager _spawnManager;
    public AudioSource _audioSource;
    public DamagePopupGenerator _damagePopupGenerator;

    [Header("GameObjects")]
    public PlayerCombat _player;

    [Header("Transforms")]
    public Transform _midScreen;
    public Transform _frontOfPlayer;
    public Transform _behindOfPlayer;

    [Header("VFX")]
    public GameObject _bloodVFX;

    [Header("Datas")]
    public AttackData[] _attackDatas;
    public int _currentAttackIndex;

    public Coroutine _knockbackCoroutine;

    public Transform _attackTransform;
    public Vector2 _attackSize;

    public bool _isParryable = false;

    protected Color originalColor;

    public event Action EnemyDeath;

    public enum IsParryableState
    {
        NotParryable,
        Parryable
    }
    private void OnEnable()
    {
        originalColor = GetComponent<SpriteRenderer>().color;
    }
    private void OnDisable()
    {
    }
    public void Attack(int index)
    {
        //Called on animation event.
        _currentAttackIndex = index;
        Collider2D player = Physics2D.OverlapBox(_attackTransform.position, _attackSize, 0f, LayerMask.GetMask("Player"));
        AttackData currentAttackData = _attackDatas[index];
        if (player != null)
        {
            player.GetComponent<IDamageable>().TakeDamage(gameObject, currentAttackData);
            SFXManager.instance.PlaySFX(currentAttackData.AttackSFX, _audioSource);
        }
    }
    public void TakeDamage(GameObject damageGiver, AttackData attackData)
    {
        if (_enemyController._isDead) return;

        SpawnVFX(_player._weaponData.attackDatas[_player._attackIndex].AttackVFX, _player._attackOrigin);
        SpawnVFX(_bloodVFX, transform);
        _damagePopupGenerator.CreatePupUp(transform.position, attackData.damage.ToString());

        float knockbackDirection = Mathf.Sign(transform.position.x - _player.transform.position.x);
        _knockbackCoroutine = StartCoroutine(ApplyKnockback(knockbackDirection, _player.currentAttackData.knockbackForce, _player.currentAttackData.knockbackDuration));

        _enemyController._postureComponent.AddToPosture(attackData.postureDamage);
        _healthComponent.targetHealth = _healthComponent.health - attackData.damage;
        _healthComponent.targetHealth = Mathf.Clamp(_healthComponent.targetHealth, 0, _healthComponent.maxHealth);

        StartCoroutine(_healthComponent.SetHealth());

        if (_healthComponent.targetHealth < 1f)
        {
            _enemyController.ChangeState(_enemyController._deathState);
            return;
        }
        if (_enemyController._isStunning)
        {
            _enemyController.ChangeState(_enemyController._hurtState);
        }
    }
    public void GetParried(float postureDamage)
    {
        _enemyController._postureComponent.AddToPosture(postureDamage);
    }
    public IEnumerator ApplyKnockback(float direction, float force, float duration)
    {
        _enemyController._rigidbody.linearVelocityX = direction * force;
        GetComponent<SpriteRenderer>().color = Color.red;
        float timer = duration;
        while (timer > 0)
        {
            timer -= Time.deltaTime;
            yield return null;
        }
        GetComponent<SpriteRenderer>().color = originalColor;

        _knockbackCoroutine = null;
    }
    public override void Death()
    {
        _musicManager.StartFadeOut();
        _enemyController._isDead = true;
        _enemyController._animManager.PlayAnim("Death");
        EnemyDeath?.Invoke();
        Destroy(gameObject, 1f);
    }
    public void SpawnVFX(GameObject VFX, Transform transform)
    {
        if (VFX == null || transform == null) return;
        SpawnManager.instance.SpawnGameObject(VFX, transform);
    }
    public void PlaySFXOnAnimation(AudioClip audio)
    {
        //Called on animation event.
        SFXManager.instance.PlaySFX(audio, _audioSource);
    }

    public void SetParryable(IsParryableState isParryable)
    {
        //Called on animation event.
        _isParryable = (isParryable == IsParryableState.Parryable);
    }
}
