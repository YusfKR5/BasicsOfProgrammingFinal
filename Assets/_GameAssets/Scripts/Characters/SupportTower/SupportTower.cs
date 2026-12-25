using System.Collections;
using UnityEngine;

public class SupportTower : MonoBehaviour, IDamageable
{
    public HealthComponent _healthComponent;
    public Animator _animator;
    public bool _isDead;
    public AudioSource _audioSource;
    public AudioClip _damageSFX;

    public void Death()
    {
        _isDead = true;
        _animator.Play("Death");
        Destroy(gameObject, 1.5f);
    }

    public void TakeDamage(float damagefloat,float postureDamage, GameObject damageGiver)
    {
        PlaySFX(_damageSFX);
        StartCoroutine(DamageEffect());
        _healthComponent.health -= damagefloat;
        if (_healthComponent.health <= 0)
        {
            _healthComponent.health = 0f;
            Death();
        }
    }
    public IEnumerator DamageEffect()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.3f);
        spriteRenderer.color = Color.white;
        yield return null;
    }
    public void PlaySFX(AudioClip audio)
    {
        _audioSource.PlayOneShot(audio);
    }
}
