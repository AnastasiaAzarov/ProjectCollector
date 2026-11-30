using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;

    public float spawnInterval = 4f;

    public float spawnX = 10;
    public float spawnY = -3.234f;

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
            SpawnEnemy();

            spawnTimer = spawnInterval;
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogWarning("No enemy Prefabs assigned to EnemySpawner.");

            return;
        }

        int randomIndex = Random.Range(0, enemyPrefabs.Length);

        GameObject selectedEnemy = enemyPrefabs[randomIndex];

        Vector3 spawnPosition = new Vector3(spawnX, spawnY, 0f);

        Instantiate(selectedEnemy, spawnPosition, Quaternion.identity);

        Debug.Log("Enemy spawn: " + selectedEnemy.name);
        
    }
}
