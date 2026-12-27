using UnityEngine;

public interface IState<TContext>
{
    public bool IsFinished { get; set; }
    public void Finish() => IsFinished = true;
    public bool allowsMovement { get;}
    public void EnterState(TContext context);
    public void ExitState(TContext context);
    public void UpdateState(TContext context);
    public void FixedUpdateState(TContext context);
}
