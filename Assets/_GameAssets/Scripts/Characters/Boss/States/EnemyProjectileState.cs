using UnityEngine;

public class EnemyProjectileState : IState<EnemyController>
{
    public bool allowsMovement => false;
    public bool IsFinished { get; set; }
    public void Finish() => IsFinished = true;
    public void EnterState(EnemyController context)
    {
        context._animManager.PlayAnim("SpawnProjectile", 0.1f);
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
