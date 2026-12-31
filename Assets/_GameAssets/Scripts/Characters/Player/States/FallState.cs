using UnityEngine;

public class FallState : IState<PlayerController>
{
    public bool allowsMovement => true;
    public bool IsFinished { get; set; }
    public void Finish() => IsFinished = true;
    public void EnterState(PlayerController context)
    {
        IsFinished = false;
        context._animManager.PlayAnim("Fall", 0.1f);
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
            Finish();
            return;
        }
        if (context._onWall && !context._edgeGrabLock)
        {
            context.ChangeState(context._onWallState);
            Finish();
            return;
        }

        bool landed = context._isGrounded && context._rigidbody.linearVelocityY <= 0.01f;
        if (!landed && !context._onWall) return;

        if (landed && !context._isMoving)
        {
            context.ChangeState(context._idleState);
            Finish();
            return;
        }
        else if (landed && context._isMoving)
        {
            context.ChangeState(context._moveState);
            Finish();
            return;
        }
    }
}
