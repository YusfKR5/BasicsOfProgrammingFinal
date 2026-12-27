using UnityEngine;

public class EnemyHurtState : IState<EnemyController>
{
    public bool allowsMovement => false;
    public bool IsFinished { get; set; }
    public void Finish() => IsFinished = true;
    public void EnterState(EnemyController context)
    {
        context._animManager.PlayAnim("Hurt");
    }
    public void UpdateState(EnemyController context)
    { 
    }
    public void FixedUpdateState(EnemyController context)
    {
    }
    public void ExitState(EnemyController context)
    {
    }
}
