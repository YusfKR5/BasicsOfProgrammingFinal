using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class BossCombat : EnemyCombat
{
    [SerializeField] private BossController _bossController;
    public BossAI _bossAI;
    public event Action BossDeath;
    public GameObject _victoryPanel;
    public PhaseTransition _phaseTransition;
    private void OnEnable()
    {
        _victoryPanel.SetActive(false);
        originalColor = GetComponent<SpriteRenderer>().color;
    }
    private void OnDisable()
    {
    }
    public override void Death()
    {
        #region Phase1Death
        _musicManager.StartFadeOut();
        _bossController._isDead = true;
        _bossController._animManager.PlayAnim("Death");
        _bossAI.StopAI();
        #endregion
        #region Phase2Death
        if (_bossController._isPhase2)
        {
            LightningGenerator[] supports = FindObjectsByType<LightningGenerator>(FindObjectsSortMode.None);

            foreach (LightningGenerator generator in supports)
            {
                generator._line.enabled = false;
            }
            _victoryPanel.SetActive(true);
            Destroy(gameObject, 1f);
        }
        #endregion
    }
}
