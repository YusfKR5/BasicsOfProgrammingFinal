using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyCombat : MonoBehaviour, IDamageable, IParryable
{
    [Header("Components")]
    public EnemyController _enemyController;
    public HealthComponent _healthComponent;
    public PostureComponent _postureComponent;
    public MusicManager _musicManager;
    public SpawnManager _spawnManager;
    public AudioSource _audioSource;
    public DamagePopupGenerator _damagePopupGenerator;

    [Header("GameObjects")]
    public PlayerCombat _player;
    public GameObject _victoryPanel;

    [Header("Transforms")]
    public Transform _secondPhaseStart;
    public Transform _midScreen;
    public Transform _frontOfPlayer;
    public Transform _behindOfPlayer;

    [Header("Timings")]
    public float _durationBefore2ndPhase;

    [Header("VFX")]
    public GameObject _bloodVFX;

    [Header("Props")]
    public float _secondPhaseMaxHealth;
    public float _secondPhasePostureLimit;

    [Header("Datas")]
    public AttackData _attackData;
    public AttackData _phase1AttackData;
    public AttackData _phase2AttackData;

    public Coroutine _knockbackCoroutine;

    public Transform _attackTransform;
    public Vector2 _attackSize;

    public bool _isParryable = false;

    private Color originalColor;

    public enum IsParryableState
    {
        NotParryable,
        Parryable
    }
    private void OnEnable()
    {
        _victoryPanel.SetActive(false);
        originalColor = GetComponent<SpriteRenderer>().color;
        _attackData = _phase1AttackData;
    }
    private void OnDisable()
    {
    }
    public void Attack()
    {
        //Called on animation event.
        Collider2D player = Physics2D.OverlapBox(_attackTransform.position, _attackSize, 0f, LayerMask.GetMask("Player"));
        if (player != null)
        {
            player.GetComponent<IDamageable>().TakeDamage(_attackData.damage, _attackData.postureDamage, gameObject);
            float knockbackDirection = Mathf.Sign(player.transform.position.x - transform.position.x);
            player.GetComponent<PlayerCombat>()._knockbackCoroutine = StartCoroutine(player.GetComponent<PlayerCombat>().ApplyKnockback(knockbackDirection, _attackData.knockbackForce, _attackData.knockbackDuration));
        }
    }
    public void TakeDamage(float damage, float postureDamage, GameObject damageGiver)
    {
        if (_enemyController._isDead) return;

        PlaySFX(_player._weaponData.attackDatas[_player._attackIndex].AttackSFX);
        SpawnVFX(_player._weaponData.attackDatas[_player._attackIndex].AttackVFX, _player._attackOrigin);
        SpawnVFX(_bloodVFX, transform);
        _damagePopupGenerator.CreatePupUp(transform.position, damage.ToString());

        _enemyController._postureComponent.AddToPosture(postureDamage);
        _healthComponent.targetHealth = _healthComponent.health - damage;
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
    public IEnumerator TranslateToPhase2()
    {
        _enemyController._isDead = false;
        _enemyController._spriteRenderer.enabled = false;
        transform.position = _secondPhaseStart.position;
        _enemyController._spriteRenderer.enabled = true;
        _enemyController._stateMachine.Initialize(_enemyController, _enemyController._idleState);
        _enemyController._currentState = _enemyController._idleState;

        yield return new WaitForSeconds(_durationBefore2ndPhase);

        _enemyController._player._playerInput.Disable();
        SetPropsTo2ndPhase();
        yield return new WaitForSeconds(0.4f);
        _healthComponent.RecoverHealth(_healthComponent.maxHealth);
        _postureComponent.RecoverPosture(0f);
        StartCoroutine(_enemyController.GoMoveState(_midScreen));

        yield return new WaitForSeconds(0.1f);

        LightningGenerator[] supports = FindObjectsByType<LightningGenerator>(FindObjectsSortMode.None);

        foreach (LightningGenerator generator in supports)
        {
            generator._line.enabled = true;
        }

        _enemyController._cutscene.Play();

        yield return null;
    }
    public void SetPropsTo2ndPhase()
    {
        _healthComponent.maxHealth = _secondPhaseMaxHealth;
        _postureComponent._postureLimit = _secondPhasePostureLimit;
        _attackData = _phase2AttackData;
    }
    public void Death()
    {
        _musicManager.StartFadeOut();
        _enemyController._isDead = true;
        _enemyController.PlayAnim("Death");
        _enemyController.StopAllCoroutines();
        if (_enemyController._isPhase2)
        {
            OnDeath();
        }
    }
    public void OnDeath()
    {
        LightningGenerator[] supports = FindObjectsByType<LightningGenerator>(FindObjectsSortMode.None);

        foreach (LightningGenerator generator in supports)
        {
            generator._line.enabled = false;
        }
        _victoryPanel.SetActive(true);
        Destroy(gameObject, 1f);
    }
    public void PlaySFX(AudioClip audio)
    {
        float pitch = Random.Range(0.8f, 1.25f);
        _audioSource.pitch = pitch;
        _audioSource.PlayOneShot(audio);
    }
    public void SpawnVFX(GameObject VFX, Transform transform)
    {
        if(VFX == null || transform == null) return;
        _spawnManager.SpawnGameObject(VFX, transform);
    }

    public void SetParryable(IsParryableState isParryable)
    {
        //Called on animation event.
        _isParryable = (isParryable == IsParryableState.Parryable);
    }
}
