using UnityEditor;
using UnityEngine;

public class EnemyDeathState : IState<EnemyController>
{
    public bool allowsMovement => false;
    public bool IsFinished { get; set; }
    public void Finish() => IsFinished = true;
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
