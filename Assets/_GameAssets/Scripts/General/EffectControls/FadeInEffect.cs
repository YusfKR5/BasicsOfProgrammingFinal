using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FadeInEffect : MonoBehaviour
{
    public AnimationCurve fadeInCurve;
    public AnimationCurve fadeOutCurve;
    public bool fadeInAfterStart;
    [SerializeField] private EnemyCombat enemy;
    private void OnEnable()
    {
        if (enemy != null)
        {
            enemy.EnemyDeath += FadeOut;
            enemy.GetComponent<PhaseTransition>().PhaseStart += FadeIn;
        }
        if (fadeInAfterStart)
        {
            UIManager.instace.SetAlpthaToValue(0);
        }
    }
    private void OnDisable()
    {
        if (enemy != null)
        {
            enemy.EnemyDeath -= FadeOut;
            enemy.GetComponent<PhaseTransition>().PhaseStart -= FadeIn;
        }
    }
    void Update()
    {
        if (fadeInAfterStart)
        {
            FadeIn();
        }
    }
    public void FadeIn()
    {
        StartCoroutine(UIManager.instace.FadeInOut(gameObject, fadeInCurve));
    }
    public void FadeOut()
    {
        StartCoroutine(UIManager.instace.FadeInOut(gameObject, fadeOutCurve));
    }
}
