using UnityEngine;

internal interface IDamageable
{
    public void TakeDamage(GameObject damageGiver, AttackData attackData);
}