using DG.Tweening;
using System.Collections;
using System.Data.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class HealthComponent : MonoBehaviour
{
    public float maxHealth;
    public float health;
    public float targetHealth;
    public float delayedHealth;
    public float hpDecreasingDuration;

    public GameObject healthBarUI;
    public Image HPBar;
    public Image DelayedHPBar;
    public TMP_Text HPText;

    private void Start()
    {
        health = maxHealth;
        targetHealth = maxHealth;
        delayedHealth = maxHealth;
    }
    private void Update()
    {
        UpdateHealthUI();
    }
    public IEnumerator SetHealth()
    {
        healthBarUI.transform.DOShakePosition(0.2f, 40f, 120, 150, false, true);
        yield return DOTween.To(() => health, x => health = x, targetHealth, hpDecreasingDuration).WaitForCompletion();
        health = Mathf.Clamp(health, 0, maxHealth);
        yield return new WaitForSeconds(0.3f);
        yield return DOTween.To(() => delayedHealth, x => delayedHealth = x, targetHealth, hpDecreasingDuration).WaitForCompletion();
        delayedHealth = Mathf.Clamp(delayedHealth, 0, maxHealth);
    }
    public void UpdateHealthUI()
    {
        if (healthBarUI == null) return; 
        HPBar.fillAmount = health / maxHealth;
        DelayedHPBar.fillAmount = delayedHealth / maxHealth;
        HPText.text = ((int)targetHealth).ToString();
    }
    public void RecoverHealth(float add)
    {
        targetHealth += add;
        targetHealth = Mathf.Clamp(targetHealth, 0, maxHealth);
        StartCoroutine(SetHealth());
    }
    public void Regenerate(float amount)
    {
        float next = Mathf.Min(targetHealth + amount, maxHealth);

        targetHealth = next;
        health = next;
        delayedHealth = next;
    }
}
