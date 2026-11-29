using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public GameObject ballPrefab;
    public GameObject bombPrefab;
    public float spawnInterval = 1.2f;
    public float spawnRangeX = 7.5f;
    [Range(0f, 1f)] public float bombChance = 0.3f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnObject), 1f, spawnInterval);
    }

    void SpawnObject()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        Vector3 spawnPos = new Vector3(randomX, transform.position.y, 0f);

        GameObject prefabToSpawn = Random.value < bombChance ? bombPrefab : ballPrefab;
        Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
    }
}
