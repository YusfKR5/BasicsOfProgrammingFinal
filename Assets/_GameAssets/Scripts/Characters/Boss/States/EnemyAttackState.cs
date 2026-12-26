using UnityEngine;

public class EnemyAttackState : IState<EnemyController>
{
    public void EnterState(EnemyController context)
    {
        context._animManager.PlayAnim("Attack");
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
