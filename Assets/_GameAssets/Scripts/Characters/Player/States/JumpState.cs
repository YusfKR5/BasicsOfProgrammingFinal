public class JumpState : IState<PlayerController>
{
    public bool allowsMovement => true;
    public bool IsFinished { get; set; }
    public void Finish() => IsFinished = true;
    public void EnterState(PlayerController context)
    {
        IsFinished = false;
        context._animManager.PlayAnim("Jump", 0.1f);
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
        bool landed = context._isGrounded && context._rigidbody.linearVelocityY <= 0.01f;
        if (!landed) return;

        IsFinished = true;

        if (IsFinished && !context._isMoving)
        {
            context.ChangeState(context._idleState);
            return;
        }
        else if (IsFinished && context._isMoving)
        {
            context.ChangeState(context._moveState);
            return;
        }
    }
}
