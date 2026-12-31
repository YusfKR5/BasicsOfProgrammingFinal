using UnityEngine;

public class WallJumpState : IState<PlayerController>
{
    private float _lockTimer;
    public bool allowsMovement => _lockTimer <= 0f;
    public bool IsFinished { get; set; }
    public void Finish() => IsFinished = true;
    public void EnterState(PlayerController context)
    {
        _lockTimer = 0.2f;
        IsFinished = false;
        context._animManager.PlayAnim("Jump", 0.1f);
        context.WallJump();
    }

    public void ExitState(PlayerController context)
    {
    }

    public void FixedUpdateState(PlayerController context)
    {
        Debug.Log($"vel={context._rigidbody.linearVelocity} pos={context._rigidbody.position} input={context.moveVector.x} facing={context._facingRight}");
        _lockTimer -= Time.fixedDeltaTime;
    }

    public void UpdateState(PlayerController context)
    {
        if (context.IsDashTriggered())
        {
            context.ChangeState(context._dashState);
            Finish();
            return;
        }
        if (context._onWall)
        {
            Finish();
            context.ChangeState(context._onWallState);
            return;
        }
        bool landed = context._isGrounded && context._rigidbody.linearVelocityY <= 0.01f;
        if (!landed && !context._onWall) return;
        else if (landed)
        {
            Finish();
            context.ChangeState(context._idleState);
            return;
        }
    }
}
