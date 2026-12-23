using UnityEngine;

public class HurtState : IState<PlayerController>
{
    public void EnterState(PlayerController context)
    {
        context._isAttacking = false;
        context._isDashing = false;
        context._isJumping = false;
        context.moveVector = Vector2.zero;
        context.PlayAnim("Hurt");
    }

    public void ExitState(PlayerController context)
    {
    }

    public void FixedUpdateState(PlayerController context)
    {
    }

    public void UpdateState(PlayerController context)
    {
    }
}
