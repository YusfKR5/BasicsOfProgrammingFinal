using JetBrains.Annotations;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager instace;

    private void Awake()
    {
        #region Singleton
        if (instace == null)
        {
            instace = this;
            DontDestroyOnLoad(gameObject);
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
}
