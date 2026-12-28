using DG.Tweening;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public class OnWallState : IState<PlayerController>
{
    public bool IsFinished { get; set; }

    public void Finish() => IsFinished = true;

    public bool allowsMovement => false;

    public float onWallTimer;
    public void EnterState(PlayerController context)
    {
        context._onWall = true;
        context._rigidbody.gravityScale = 0f;
        context._rigidbody.linearVelocity = Vector2.zero;
        context._animManager.PlayAnim("Edge-Grab");
        context.MoveHandToEdge();
        onWallTimer = 0f;
    }

    public void ExitState(PlayerController context)
    {
        context._rigidbody.DOKill();
        context.ResetClimb();
        context._rigidbody.gravityScale = 1.7f;
        context._edgeGrabLockTimer = context._edgeGrabLockTime;
        context.LeaveWall();
        Finish();
        onWallTimer = 0f;
    }

    public void UpdateState(PlayerController context)
    {
        if (context._isClimbing) return;

        onWallTimer += Time.deltaTime;

        if (context._playerInput.Player.LeaveWall.WasPressedThisFrame())
        {
            context.ChangeState(context._idleState);
            return;
        }

        if (context._playerInput.Player.Jump.WasPressedThisFrame())
        {
            if (context._facingRight && context.moveVector.x < 0f || !context._facingRight && context.moveVector.x > 0f)
            {
                context.ChangeState(context._wallJumpState);
                return;
            }
        }

        if (context._playerInput.Player.Jump.IsPressed() && (context._facingRight && context.moveVector.x > 0f || !context._facingRight && context.moveVector.x < 0f))
        {
            context.ClimbWall();
        }
    }

    public void FixedUpdateState(PlayerController context)
    {
    }
}
