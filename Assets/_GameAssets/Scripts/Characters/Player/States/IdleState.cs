using UnityEngine;

public class IdleState : IState<PlayerController>
{
    public bool allowsMovement => true;
    public bool IsFinished { get; set; }
    public void Finish() => IsFinished = true;
    public void EnterState(PlayerController context)
    {
        context._rigidbody.linearVelocity = Vector2.zero;
        context._animManager.PlayAnim("Idle", 0.1f);
    }

    public void ExitState(PlayerController context)
    {
        
    }

    public void FixedUpdateState(PlayerController context)
    {
        
    }

    public void UpdateState(PlayerController context)
    {
        if (!context._playerInput.Player.Jump.WasPressedThisFrame() && !context._isGrounded && !context._onWall)
        {
            context.ChangeState(context._fallState);
            return;
        }
        if (context._playerInput.Player.Block.WasPressedThisFrame())
        {
            context.ChangeState(context._blockState);
        }
        if (context.IsAttackTriggered())
        {
            context.GetComponent<PlayerCombat>()._attackIndex = 0;
            context.ChangeState(context._attackState);
            return;
        }
        if (context._playerInput.Player.Crouch.WasPressedThisFrame())
        {
            context.ChangeState(context._crouchState);
            return;
        }
        if (context.IsDashTriggered())
        {
            context.ChangeState(context._dashState);
            return;
        }
        if (context._isMoving)
        {
            context.ChangeState(context._moveState);
            return;
        }
        if (context.IsJumpTriggered())
        {
            context.ChangeState(context._jumpState);
            return;
        }
    }
}
