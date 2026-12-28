using System.Collections;
using UnityEngine;

public class PhaseTransition : MonoBehaviour
{
    [Header("Components")]
    public EnemyController _enemyController;
    public EnemyCombat _enemyCombat;
    public HealthComponent _healthComponent;
    public PostureComponent _postureComponent;

    [Header("Props")]
    public float _secondPhaseMaxHealth;
    public float _secondPhasePostureLimit;

    [Header("Transforms")]
    public Transform _secondPhaseStart;
    public Transform _midScreen;

    [Header("Datas")]
    public AttackData _phase2AttackData;

    [Header("Timings")]
    public float _durationBefore2ndPhase;
    public IEnumerator TranslateToPhase2()
    {
        _enemyController._isDead = false;
        _enemyController._spriteRenderer.enabled = false;
        transform.position = _secondPhaseStart.position;
        _enemyController._spriteRenderer.enabled = true;
        _enemyController._stateMachine.Initialize(_enemyController, _enemyController._idleState);

        yield return new WaitForSeconds(_durationBefore2ndPhase);

        _enemyController._player.SetInputHandler(false);
        SetPropsTo2ndPhase();
        yield return new WaitForSeconds(0.4f);
        _healthComponent.RecoverHealth(_healthComponent.maxHealth);
        _postureComponent.SetPosture(0f);
        StartCoroutine(_postureComponent.RecoverPosture());
        StartCoroutine(_enemyController.GoMoveState(_midScreen));

        yield return new WaitForSeconds(0.1f);

        LightningGenerator[] supports = FindObjectsByType<LightningGenerator>(FindObjectsSortMode.None);

        foreach (LightningGenerator generator in supports)
        {
            generator._line.enabled = true;
        }

        CutsceneManager.instance._phase2TransitionCutscene.Play();

        yield return null;
    }
    public void SetPropsTo2ndPhase()
    {
        _healthComponent.maxHealth = _secondPhaseMaxHealth;
        _postureComponent._postureLimit = _secondPhasePostureLimit;
        _enemyCombat._attackData = _phase2AttackData;
    }
}
