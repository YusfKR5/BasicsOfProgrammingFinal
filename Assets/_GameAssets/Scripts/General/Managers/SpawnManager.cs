using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager instance;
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
    public GameObject SpawnGameObject(GameObject prefab, Transform transform)
    {
        GameObject spawnedProjectile = Instantiate(prefab, transform.position, Quaternion.identity);
        return spawnedProjectile;
    }
}
