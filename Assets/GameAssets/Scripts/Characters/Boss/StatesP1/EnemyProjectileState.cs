using UnityEngine;

public class EnemyProjectileState : IState<EnemyController>
{
    public void EnterState(EnemyController context)
    {
        context.PlayAnim("SpawnProjectile", 0.1f);
    }
    public void UpdateState(EnemyController context)
    {
    }
    public void FixedUpdateState(EnemyController context)
    {
    }
    public void ExitState(EnemyController context)
    {
    }
}
