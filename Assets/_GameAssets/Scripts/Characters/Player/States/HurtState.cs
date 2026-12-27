using UnityEngine;

public class HurtState : IState<PlayerController>
{
    public bool allowsMovement => false;
    public bool IsFinished { get; set; }
    public void Finish() => IsFinished = true;
    public void EnterState(PlayerController context)
    {
        context._attackState.Finish();
        context._dashState.Finish();
        context._jumpState.Finish();
        context.moveVector = Vector2.zero;
        context._animManager.PlayAnim("Hurt");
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
