using UnityEngine;

public class EnemyIdleState : IState<EnemyController>
{
    public bool allowsMovement => true;
    public bool IsFinished { get; set; }
    public void Finish() => IsFinished = true;

    public void EnterState(EnemyController context)
    {
        context._rigidbody.linearVelocity = Vector2.zero;
        context._animManager.PlayAnim("Idle", 0.1f);
    }
    public void ExitState(EnemyController context)
    {
    }
    public void UpdateState(EnemyController context)
    {
    }
    public void FixedUpdateState(EnemyController context)
    {
    }
}
