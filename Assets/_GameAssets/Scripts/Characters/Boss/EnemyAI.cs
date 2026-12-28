using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Rendering;

public class EnemyAI : MonoBehaviour
{
    [Header("Components")]
    public EnemyController _enemyController;
    public EnemyCombat _enemyCombat;

    public Coroutine AIState;
    public Coroutine AILoop;

    public List<IState<EnemyController>> States = new List<IState<EnemyController>>();

    public IState<EnemyController> _nextState;

    private void OnEnable()
    {
        _enemyCombat._player.PlayerDeath += StopAI;
    }
    private void OnDisable()
    {
        //When i stop the game it was throwing an unneccesary error, so i made a nullcheck. 
        if (_enemyController._player != null)
        {
            _enemyController._player.GetComponent<PlayerCombat>().PlayerDeath -= StopAI;
        }
    }
    private void Start()
    {
        States.Add(_enemyController._idleState);

        States.Add(_enemyController._moveState);

        States.Add(_enemyController._hurtState);

        States.Add(_enemyController._deathState);

        States.Add(_enemyController._attackState);

        States.Add(_enemyController._projectileState);

        StartAI();
    }

    public IEnumerator EnemyAIRoutine()
    {
        yield return new WaitForSeconds(0.3f);
        while (true)
        {
            if (_enemyController._isDead)
            {
                break;
            }
            if (_enemyController._player._isDead)
            {
                _enemyController.ChangeState(_enemyController._idleState);
                break;
            }
            float coolDown = Random.Range(0.3f, 0.6f);
            #region DecideAttackType
            int attackTypeDice = Random.Range(1, 3);
            if (_enemyController._isStunning)
            {
                //I dont wanna it to change projectile state while it stunned.
                attackTypeDice = 2;
            }
            _nextState = attackTypeDice == 1 ? _enemyController._projectileState : _enemyController._attackState;

            if (_nextState == _enemyController._stateMachine._previousState && _enemyController._stateMachine._previousState == _enemyController._projectileState)
            {
                //I dont wanna let it loop the projectile state. But it can loop attack state.
                yield return null;
                continue;
            }

            if (attackTypeDice == 1)
            {
                yield return AIState = StartCoroutine(_enemyController.GoProjectileState());
                _nextState = _enemyController._projectileState;
                AIState = null;
                yield return null;
            }
            else if (attackTypeDice == 2)
            {
                yield return AIState = StartCoroutine(_enemyController.GoAttackState());
                _nextState = _enemyController._attackState;
                AIState = null;
                yield return null;
            }
            #endregion
            yield return new WaitForSeconds(coolDown);

            if (_enemyController._stateMachine._currentState != _enemyController._idleState)
            {
                yield return new WaitUntil(() => _enemyController._stateMachine._currentState == _enemyController._idleState);
            }
        }
    }
    public void StartAI()
    {
        StopAI();
        AILoop = StartCoroutine(EnemyAIRoutine());
        _enemyController._postureComponent._postureRecoverRoutine = StartCoroutine(_enemyController._postureComponent.RecoverPosture());
    }

    public void StopAI()
    {
        AILoop = null;
        StopAllCoroutines();
        _enemyController._postureComponent.StopAllCoroutines();
        _enemyController.StopAllCoroutines();

        if (_enemyController._isDead) return;

        _enemyController.ChangeState(_enemyController._idleState);
        _enemyController.StartCoroutine(_enemyController.CheckFlip());
    }
}
