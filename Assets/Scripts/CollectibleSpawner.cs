using UnityEngine;

public class CollectibleSpawner : MonoBehaviour
{
    public GameObject[] collectiblePrefabs;

    public float spawnInterval = 4.5f;

    public float spawnX = 10f;
    public float groundY = -2.5f;
    public float airY = -0.5f;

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
            SpawnCollectible();

            spawnTimer = spawnInterval;
            
        }
    }

    void SpawnCollectible()
    {
        if (collectiblePrefabs == null || collectiblePrefabs.Length == 0)
        {
            Debug.LogWarning("No collectible Prefabs assigned!");

            return;
        }

        int randomIndex = Random.Range(0, collectiblePrefabs.Length);

        GameObject selectedCollectible = collectiblePrefabs[randomIndex];

        float selectedY = Random.Range(0, 2) == 0 ? groundY : airY;

        Vector3 spawnPosition = new Vector3(spawnX, selectedY, 0f);

        Instantiate(selectedCollectible, spawnPosition, Quaternion.identity);

        Debug.Log("Collectible spawned: " + selectedCollectible.name);

    }
}
