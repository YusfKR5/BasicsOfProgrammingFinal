using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager instance;
    private void Awake()
    {
        #region Singleton
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        #endregion
    }

    public void PlaySFX(AudioClip audio, AudioSource source)
    {
        float pitch = Random.Range(0.8f, 1.25f);
        source.pitch = pitch;
        source.PlayOneShot(audio);
    }
}
