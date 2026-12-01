using UnityEngine;

public class BushSpawner : MonoBehaviour
{
    public GameObject[] bushPrefabs;

    public float spawnInterval = 3f;

    public float spawnX = 10f;
    public float spawnY = -3.65f;

    private float spawnTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnTimer = spawnInterval;
    }

    // Update is called once per frame
    void Update()
    {
        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            SpawnBush();

            spawnTimer = spawnInterval;

        }
    }

    void SpawnBush()
    {
        if (bushPrefabs == null || bushPrefabs.Length == 0)
        {
            Debug.LogWarning("No Bush Prefabs assigned!");
            return;

        }

        int randomIndex = Random.Range(0, bushPrefabs.Length);

        GameObject selectedBush = bushPrefabs[randomIndex];

        Vector3 spawnPosition = new Vector3(spawnX, spawnY, 0f);

        Instantiate(selectedBush, spawnPosition, Quaternion.identity);

        Debug.Log("Bush spawned: " + selectedBush.name);

    }
}
