using DG.Tweening;
using UnityEngine;

public class OnWallState : IState<PlayerController>
{
    public bool IsFinished { get; set; }

    public void Finish() => IsFinished = true;

    public bool allowsMovement => false;

    public void EnterState(PlayerController context)
    {
        context._onWall = true;
        context._rigidbody.gravityScale = 0f;
        context._rigidbody.linearVelocity = Vector2.zero;
        context._animManager.PlayAnim("Edge-Grab");
        context.MoveHandToEdge();
    }

    public void ExitState(PlayerController context)
    {
        context._rigidbody.DOKill();
        context._rigidbody.gravityScale = 1.7f;
        Finish();
    }

    public void UpdateState(PlayerController context)
    {
        if (context._playerInput.Player.Jump.WasPressedThisFrame())
            context.ChangeState(context._jumpState);
    }

    public void FixedUpdateState(PlayerController context)
    {
    }
}
