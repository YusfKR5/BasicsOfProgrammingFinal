using JetBrains.Annotations;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager instace;

    private void Awake()
    {
        #region Singleton
        if (instace == null)
        {
            instace = this;
        }
        else
        {
            Destroy(gameObject);
        }
        #endregion
    }
    public Color32 ChangeColor(byte r, byte g, byte b, byte a)
    {
        return new Color32(r, g, b, a);
    }
    public IEnumerator FadeInOut(GameObject targetObject, AnimationCurve curve)
    {
        if (!targetObject.TryGetComponent(out Graphic graphic)) yield break;

        float duration = curve[curve.length - 1].time; // curve'ün son anahtarý
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            Color c = graphic.color;
            c.a = curve.Evaluate(time);
            graphic.color = c;
            yield return null;
        }
    }
    public void SetAlpthaToValue(byte value) //0-255
    {
        if (TryGetComponent<Image>(out Image image))
        {
            Color32 color = GetComponent<Image>().color;
            GetComponent<Image>().color = new Color32(color.r, color.g, color.b, value);
        }
        else if (TryGetComponent<TextMeshProUGUI>(out TextMeshProUGUI tmp))
        {
            Color32 color = GetComponent<TextMeshProUGUI>().color;
            GetComponent<TextMeshProUGUI>().color = new Color32(color.r, color.g, color.b, value);
        }
    }
}
