using UnityEngine;

public class EnemyAttackState : IState<EnemyController>
{
    public bool IsFinished { get; set; }
    public void Finish() => IsFinished = true;
    public bool allowsMovement => false;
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
