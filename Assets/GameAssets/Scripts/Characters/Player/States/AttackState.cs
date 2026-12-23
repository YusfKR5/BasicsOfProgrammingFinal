using UnityEngine;

public class AttackState : IState<PlayerController>
{
    public void EnterState(PlayerController context)
    {
        context._rigidbody.linearVelocityX = 0f;
        context._isDashing = false;
        context._isAttacking = true;
        context.PlayAnim(context.GetComponent<PlayerCombat>()._weaponData.attackDatas[context.GetComponent<PlayerCombat>()._attackIndex].animation, 0.1f);
    }

    public void ExitState(PlayerController context)
    {

    }

    public void FixedUpdateState(PlayerController context)
    {

    }

    public void UpdateState(PlayerController context)
    {
        if (!context._isAttacking && !context._isMoving)
        {
            context.ChangeState(context._idleState);
            return;
        }
        else if (!context._isAttacking && context._isMoving)
        {
            context.ChangeState(context._moveState);
            return;
        }
    }
}
