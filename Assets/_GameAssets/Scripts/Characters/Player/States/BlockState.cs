using UnityEngine;

public class BlockState : IState<PlayerController>
{
    public PlayerCombat playerCombat;
    public bool allowsMovement => false;
    public bool IsFinished { get; set; }
    public void Finish() => IsFinished = true;
    public void EnterState(PlayerController context)
    {
        playerCombat = context._playerCombat;
        playerCombat.StartParryWindow();
        context.moveVector = Vector3.zero;
        context._rigidbody.linearVelocityX = 0;
        context._animManager.PlayAnim("Block", 0.1f);
    }
    public void ExitState(PlayerController context)
    {
    }
    public void UpdateState(PlayerController context)
    {
        if (!context._playerInput.Player.Block.IsPressed() && !context._isMoving)
        {
            context.ChangeState(context._idleState);
        }
        else if (!context._playerInput.Player.Block.IsPressed() && context._isMoving)
        {
            context.ChangeState(context._moveState);
        }
    }
    public void FixedUpdateState(PlayerController context)
    {
    }
}
