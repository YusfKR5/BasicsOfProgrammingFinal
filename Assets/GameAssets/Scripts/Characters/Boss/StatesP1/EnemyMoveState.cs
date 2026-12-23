using UnityEngine;

public class EnemyMoveState : IState<EnemyController>
{
    public void EnterState(EnemyController context)
    {
        context.PlayAnim("Move");
    }
    public void UpdateState(EnemyController context)
    {
        // Implement movement logic here
        // For example, you can move the enemy towards the player or along a predefined path
    }
    public void FixedUpdateState(EnemyController context)
    {
        // Implement physics-related movement logic here if needed
    }
    public void ExitState(EnemyController context)
    {
        // Clean up or reset any variables if necessary when exiting the state
    }
}
