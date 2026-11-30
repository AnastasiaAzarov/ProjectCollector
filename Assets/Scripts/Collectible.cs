using System.IO;
using UnityEngine;

public class Collectible : MonoBehaviour
{
    public int pointValue = 25;

    private bool hasBeenCollected = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
        {
            return;
        }

        if (playerHealth.IsDefeated || hasBeenCollected)
        {
            return;
        }

        ScoreManager scoreManager = FindObjectOfType<ScoreManager>();

        if (scoreManager == null)
        {
            Debug.LogWarning("ScoreManager was not found!");
            return;
        }

        hasBeenCollected = true;

        scoreManager.AddPoints(pointValue);

        Debug.Log("Collected item! Points earned: " + pointValue);

        Destroy(gameObject);
    }
}
