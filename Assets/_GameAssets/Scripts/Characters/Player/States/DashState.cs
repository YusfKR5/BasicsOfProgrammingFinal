public class DashState : IState<PlayerController>
{
    private bool isAttacked;
    public bool allowsMovement => false;
    public bool IsFinished { get; set; }
    public void Finish() => IsFinished = true;
    public void EnterState(PlayerController context)
    {
        IsFinished = false;
        context._animManager.PlayAnim("Dash", 0.1f);
    }

    public void ExitState(PlayerController context)
    {
        isAttacked = false;
    }

    public void FixedUpdateState(PlayerController context)
    {
    }

    public void UpdateState(PlayerController context)
    {
        if (context._onWall && !context._edgeGrabLock)
        {
            context.ChangeState(context._onWallState);
            Finish();
            return;
        }

        if (context.IsAttackTriggered() && !IsFinished)
        {
            isAttacked = true;
        }
        if (isAttacked && IsFinished)
        {
            context.GetComponent<PlayerCombat>()._attackIndex = 1;
            context.ChangeState(context._attackState);
            return;
        }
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
