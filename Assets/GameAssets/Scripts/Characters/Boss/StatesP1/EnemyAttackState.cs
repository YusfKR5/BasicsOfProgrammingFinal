using UnityEngine;

public class EnemyAttackState : IState<EnemyController>
{
    public void EnterState(EnemyController context)
    {
        context.PlayAnim("Attack");
    }
    public void UpdateState(EnemyController context)
    {
        // Implement attack logic here
        // For example, you can check if the attack animation has finished and transition to another state
    }
    public void FixedUpdateState(EnemyController context)
    {
        // Implement any physics-related logic for the attack state if needed
    }
    public void ExitState(EnemyController context)
    {
        // Clean up or reset any variables if necessary when exiting the attack state
    }
}
