using UnityEngine;

public class EnemyIdleState : IState<EnemyController>
{
    public void EnterState(EnemyController context)
    {
        context._rigidbody.linearVelocity = Vector2.zero;
        context.PlayAnim("Idle", 0.1f);
    }
    public void ExitState(EnemyController context)
    {
        // Implement any logic needed when exiting the idle state
    }
    public void UpdateState(EnemyController context)
    {
        // Implement any logic needed while the enemy is in the idle state
    }
    public void FixedUpdateState(EnemyController context)
    {
        // Implement any physics-related logic for the idle state if needed
    }
}
