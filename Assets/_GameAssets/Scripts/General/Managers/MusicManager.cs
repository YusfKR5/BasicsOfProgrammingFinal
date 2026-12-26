using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class MusicManager : MonoBehaviour
{
    public AudioSource source1;
    public AudioSource source2;

    public AudioClip phase1Music;
    public AudioClip phase2Music;

    public static MusicManager instance;
    private void Awake()
    {
        source1.enabled = true;
        source2.enabled = false;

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
    public void StartFadeOut()
    {
        StartCoroutine(FadeOut());
    }
    public void ChangeMusic()
    {
        source2.volume = 1f;
        source2.enabled = true;
    }
    public IEnumerator FadeOut()
    {
        while (source1.volume > 0f || source2.volume > 0f)
        {
            source1.volume -= Time.deltaTime * 1.5f;
            source2.volume -= Time.deltaTime * 1.5f;
            yield return null;
            yield return null;
        }
        source1.enabled = false;
        yield return null;
    }
}
