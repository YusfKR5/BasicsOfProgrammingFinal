using TMPro;
using UnityEngine;

public class DamagePopupGenerator : MonoBehaviour
{
    public GameObject prefab;
    public void CreatePupUp(Vector3 position, string text)
    {
        var popup = Instantiate(prefab, position, Quaternion.identity);
        var temp = popup.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        temp.text = text;

        Destroy(popup, 1f);
    }
}
