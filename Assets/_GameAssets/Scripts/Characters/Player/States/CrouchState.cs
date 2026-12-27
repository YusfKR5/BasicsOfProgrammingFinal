using UnityEngine;

public class CrouchState : IState<PlayerController>
{
    public bool IsFinished { get; set; }
    public void Finish() => IsFinished = true;
    public bool allowsMovement => false;
    public void EnterState(PlayerController context)
    {
        context._collider.offset = new Vector2(context._collider.offset.x, context._colliderOffsetYWhileCrouching);
        context._collider.size = new Vector2(context._collider.size.x, context._colliderSizeYWhileCrouching);
        context._animManager.PlayAnim("Crouch", 0.1f);
    }
    public void ExitState(PlayerController context)
    {
        context._collider.offset = new Vector2(context._collider.offset.x, context._standardColliderOffsetY);
        context._collider.size = new Vector2(context._collider.size.x, context._standardColliderSizeY);
    }
    public void UpdateState(PlayerController context)
    {
        if (!context._playerInput.Player.Crouch.IsPressed() && !context._isMoving)
        {
            context.ChangeState(context._idleState);
        }
        else if (!context._playerInput.Player.Crouch.IsPressed() && context._isMoving)
        {
            context.ChangeState(context._moveState);
        }
    }
    public void FixedUpdateState(PlayerController context)
    {
    }
}
