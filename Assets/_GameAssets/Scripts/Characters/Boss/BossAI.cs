using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Rendering;

public class BossAI : MonoBehaviour
{
    [Header("Components")]
    public BossController _controller;
    public BossCombat _combat;

    public Coroutine AIState;
    public Coroutine AILoop;

    public List<IState<EnemyController>> States = new List<IState<EnemyController>>();

    public IState<EnemyController> _nextState;

    private void OnEnable()
    {
        _combat._player.PlayerDeath += StopAI;
    }
    private void OnDisable()
    {
        //When i stop the game it was throwing an unneccesary error, so i made a nullcheck. 
        if (_controller._player != null)
        {
            _controller._player.GetComponent<PlayerCombat>().PlayerDeath -= StopAI;
        }
    }
    private void Start()
    {
        States.Add(_controller._idleState);

        States.Add(_controller._moveState);

        States.Add(_controller._hurtState);

        States.Add(_controller._deathState);

        States.Add(_controller._attackState);

        States.Add(_controller._projectileState);

        StartAI();
    }

    public IEnumerator EnemyAIRoutine()
    {
        yield return new WaitForSeconds(0.3f);
        while (true)
        {
            if (_controller._isDead)
            {
                break;
            }
            if (_controller._player._isDead)
            {
                _controller.ChangeState(_controller._idleState);
                break;
            }
            float coolDown = Random.Range(0.3f, 0.6f);
            #region DecideAttackType
            int attackTypeDice = Random.Range(1, 3);
            if (_controller._isStunning)
            {
                //I dont wanna it to change projectile state while it stunned.
                attackTypeDice = 2;
            }
            _nextState = attackTypeDice == 1 ? _controller._projectileState : _controller._attackState;

            if (_nextState == _controller._stateMachine._previousState && _controller._stateMachine._previousState == _controller._projectileState)
            {
                //I dont wanna let it loop the projectile state. But it can loop attack state.
                yield return null;
                continue;
            }

            if (attackTypeDice == 1)
            {
                yield return AIState = StartCoroutine(_controller.GoProjectileState());
                _nextState = _controller._projectileState;
                AIState = null;
                yield return null;
            }
            else if (attackTypeDice == 2)
            {
                yield return AIState = StartCoroutine(_controller.GoAttackState());
                _nextState = _controller._attackState;
                AIState = null;
                yield return null;
            }
            #endregion
            yield return new WaitForSeconds(coolDown);

            if (_controller._stateMachine._currentState != _controller._idleState)
            {
                yield return new WaitUntil(() => _controller._stateMachine._currentState == _controller._idleState);
            }
        }
    }
    public void StartAI()
    {
        StopAI();
        AILoop = StartCoroutine(EnemyAIRoutine());
    }

    public void StopAI()
    {
        AILoop = null;
        StopAllCoroutines();
        _controller.StopAllCoroutines();

        if (_controller._isDead) return;

        _controller.ChangeState(_controller._idleState);
        _controller.StartCoroutine(_controller.CheckFlip());
    }
}
