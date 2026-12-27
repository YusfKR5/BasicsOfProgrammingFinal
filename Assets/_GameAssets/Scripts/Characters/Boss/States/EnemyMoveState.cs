using UnityEngine;

public class EnemyMoveState : IState<EnemyController>
{
    public bool IsFinished { get; set; }
    public void Finish() => IsFinished = true;
    public bool allowsMovement => true;
    public void EnterState(EnemyController context)
    {
        context._animManager.PlayAnim("Move");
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
