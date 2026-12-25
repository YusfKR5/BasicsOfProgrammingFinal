using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FadeInEffect : MonoBehaviour
{
    public AnimationCurve alphaCurve;
    private float time = 0f;
    private void OnEnable()
    {
        if (TryGetComponent<Image>(out Image image))
        {
            Color color = GetComponent<Image>().color;
            GetComponent<Image>().color = new Color(color.r, color.g, color.b, 0f);
        }
        else if (TryGetComponent<TextMeshProUGUI>(out TextMeshProUGUI tmp))
        {
            Color color = GetComponent<TextMeshProUGUI>().color;
            GetComponent<TextMeshProUGUI>().color = new Color(color.r, color.g, color.b, 0f);
        }
    }
    void Update()
    {
        if (TryGetComponent<Image>(out Image image))
        {
            Color color = GetComponent<Image>().color;
            GetComponent<Image>().color = new Color(color.r, color.g, color.b, alphaCurve.Evaluate(time));
            time += Time.deltaTime;
        }
        else if (TryGetComponent<TextMeshProUGUI>(out TextMeshProUGUI tmp))
        {
            Color color = GetComponent<TextMeshProUGUI>().color;
            GetComponent<TextMeshProUGUI>().color = new Color(color.r, color.g, color.b, alphaCurve.Evaluate(time));
            time += Time.deltaTime;
        }
    }
}
