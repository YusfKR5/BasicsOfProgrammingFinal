using UnityEngine;

public class AttackState : IState<PlayerController>
{
    public bool allowsMovement => false;
    public bool IsFinished { get; set; }
    public void Finish() => IsFinished = true;
    public void EnterState(PlayerController context)
    {
        context._rigidbody.linearVelocityX = 0f;
        context._dashState.Finish();
        IsFinished = false;
        context._animManager.PlayAnim(context.GetComponent<PlayerCombat>()._weaponData.attackDatas[context.GetComponent<PlayerCombat>()._attackIndex].animation, 0.1f);
    }

    public void ExitState(PlayerController context)
    {

    }

    public void FixedUpdateState(PlayerController context)
    {

    }

    public void UpdateState(PlayerController context)
    {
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
