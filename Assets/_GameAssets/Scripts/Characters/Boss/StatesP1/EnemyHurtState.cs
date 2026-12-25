using UnityEngine;

public class EnemyHurtState : IState<EnemyController>
{
    public void EnterState(EnemyController context)
    {
        context.PlayAnim("Hurt");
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
