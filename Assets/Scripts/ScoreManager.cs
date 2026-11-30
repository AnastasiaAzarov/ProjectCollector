using UnityEngine;
using TMPro;
using System.IO;
using System;
using Unity.VisualScripting;

public class ScoreManager : MonoBehaviour
{
    public float pointsPerSecond = 1f;

    public TMP_Text scoreText;
    public TMP_Text highScoreText;

    private float scoreTimer;
    private int currentScore;
    private int highScore;

    public int CurrentScore => currentScore;
    public int HighScore => highScore;

    private PlayerHealth playerHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerHealth = FindFirstObjectByType<PlayerHealth>();

        highScore = PlayerPrefs.GetInt("HighScore", 0);

        UpdateScoreUI();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerHealth == null || playerHealth.IsDefeated)
        {
            return;

        }

        scoreTimer += Time.deltaTime;

        if (scoreTimer >= 1f)
        {
            currentScore += Mathf.FloorToInt(scoreTimer * pointsPerSecond);
            scoreTimer %= 1f;

            if (currentScore > highScore)
            {
                highScore = currentScore;

                PlayerPrefs.SetInt("HighScore", highScore);
                PlayerPrefs.Save();
            }

            UpdateScoreUI();
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "SCORE: " + currentScore.ToString("D6");

        }

        if (highScoreText != null)
        {
            highScoreText.text = "HI: " + highScore.ToString("D6");
            
        }
    } 

    public void AddPoints(int points)
    {
        currentScore += points;

        if (currentScore > highScore)
        {
            highScore = currentScore;

            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }

        UpdateScoreUI();

        Debug.Log("Bouns points added: " + points);
    }
}
