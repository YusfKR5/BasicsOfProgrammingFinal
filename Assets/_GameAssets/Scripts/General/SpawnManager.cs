using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject SpawnGameObject(GameObject prefab, Transform transform)
    {
        GameObject spawnedProjectile = Instantiate(prefab, transform.position, Quaternion.identity);
        return spawnedProjectile;
    }
}
