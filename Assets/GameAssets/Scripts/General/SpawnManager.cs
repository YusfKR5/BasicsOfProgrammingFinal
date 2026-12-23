using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject SpawnGameObject(GameObject prefab)
    {
        GameObject spawnedProjectile = Instantiate(prefab, new Vector3(15f, 15f, 1f), Quaternion.identity);
        return spawnedProjectile;
    }
}
