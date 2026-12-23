using UnityEngine;

public class EnemyHurtState : IState<EnemyController>
{
    //Enemy Changes to Hurt State in the TakeDamage() method in EnemyController.cs which is implamented from IDamageable interface.
    public void EnterState(EnemyController context)
    {
        context.PlayAnim("Hurt");
    }
    public void UpdateState(EnemyController context)
    {
        // Implement logic for the hurt state, such as checking if the enemy should transition to another state
    }
    public void FixedUpdateState(EnemyController context)
    {
        // Implement any physics-related logic for the hurt state if needed
    }
    public void ExitState(EnemyController context)
    {
        // Clean up or reset any variables if necessary when exiting the hurt state
    }
}
