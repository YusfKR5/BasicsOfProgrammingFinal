using UnityEngine;

public abstract class DeathDifferantier : MonoBehaviour, IKillable
{
    public EnemyCombat _combat;
    public abstract void Death();
}
