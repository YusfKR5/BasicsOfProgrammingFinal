public class JumpState : IState<PlayerController>
{
    public void EnterState(PlayerController context)
    {
        context.PlayAnim("Jump", 0.1f);
        context.Jump();
    }

    public void ExitState(PlayerController context)
    {
    }

    public void FixedUpdateState(PlayerController context)
    {
    }

    public void UpdateState(PlayerController context)
    {
        if (context.IsDashTriggered())
        {
            context.ChangeState(context._dashState);
            return;
        }
        if (!context._isJumping && !context._isMoving)
        {
            context.ChangeState(context._idleState);
            return;
        }
        else if (!context._isJumping && context._isMoving)
        {
            context.ChangeState(context._moveState);
            return;
        }
    }
}
