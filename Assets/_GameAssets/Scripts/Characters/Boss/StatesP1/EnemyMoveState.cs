using UnityEngine;

public class EnemyMoveState : IState<EnemyController>
{
    public void EnterState(EnemyController context)
    {
        context.PlayAnim("Move");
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
