using UnityEngine;

internal interface IDamageable
{
    public void TakeDamage(float damage, float postureDamage, GameObject damageGiver);
    public void Death();
}