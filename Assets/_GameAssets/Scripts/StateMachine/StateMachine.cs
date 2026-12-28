using UnityEngine;

public class StateMachine<TContext>
{
    public IState<TContext> _currentState { get; private set; }
    public IState<TContext> _previousState;

    public void Initialize(TContext context, IState<TContext> startingState)
    {
        _currentState = startingState;
        _currentState.EnterState(context);
        _previousState = null;
    }
    public void ChangeState(TContext context, IState<TContext> newState)
    {
        Debug.Log($"[{Time.frameCount}] {_currentState.GetType().Name} -> {newState.GetType().Name}");
        _currentState.ExitState(context);
        _previousState = _currentState;
        _currentState = newState;
        _currentState?.EnterState(context);
    }
    public void Update(TContext context)
    {
        _currentState.UpdateState(context);
    }
    public void FixedUpdate(TContext context)
    {
        _currentState.FixedUpdateState(context);
    }
}
