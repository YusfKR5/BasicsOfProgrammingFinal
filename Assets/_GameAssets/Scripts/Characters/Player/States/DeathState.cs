using UnityEngine;

public class DeathState : IState<PlayerController>
{
    public bool IsFinished { get; set; }
    public void Finish() => IsFinished = true;
    public bool allowsMovement => false;
    public void EnterState(PlayerController context)
    {
        context.GetComponent<IDamageable>().Death();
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
