public class DashState : IState<PlayerController>
{
    private bool isAttacked;
    public void EnterState(PlayerController context)
    {
        context.PlayAnim("Dash", 0.1f);
        context.Dash();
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
        if (context.IsAttackTriggered() && context._isDashing)
        {
            isAttacked = true;
        }
        if (isAttacked && !context._isDashing)
        {
            context.GetComponent<PlayerCombat>()._attackIndex = 1;
            context.ChangeState(context._attackState);
            return;
        }
        if (!context._isDashing && !context._isMoving)
        {
            context.ChangeState(context._idleState);
            return;
        }
        else if (!context._isDashing && context._isMoving)
        {
            context.ChangeState(context._moveState);
            return;
        }
    }
}
