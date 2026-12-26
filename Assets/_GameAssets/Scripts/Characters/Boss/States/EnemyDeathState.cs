using UnityEditor;
using UnityEngine;

public class EnemyDeathState : IState<EnemyController>
{
    public void EnterState(EnemyController context)
    {
        context.GetComponent<IDamageable>().Death();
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
