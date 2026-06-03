using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class ScoreManager : MonoBehaviour
{
    public UnityEvent OnScoreChanged;

    public int Score { get; private set; }
    private int highScore;

    // UI element to display the score
    public Text scoreText;
    public Text highScoreText;

    // Key to store and retrieve high score in PlayerPrefs
    private string highScoreKey = "highscore";

    void Start()
    {
        // Load the high score from PlayerPrefs
        highScore = PlayerPrefs.GetInt(highScoreKey, 0);
        UpdateHighScoreText();
    }

    public void AddScore(int amount)
    {
        Score += amount;
        UpdateScoreText();

        // Check if current score beats the high score
        if (Score > highScore)
        {
            // Update high score
            highScore = Score;
            PlayerPrefs.SetInt(highScoreKey, highScore);
            UpdateHighScoreText();
        }

        OnScoreChanged.Invoke();
    }

    void UpdateScoreText()
    {
        // Update UI text to display current score
        if (scoreText != null)
        {
            scoreText.text = "Score: " + Score.ToString();
        }
    }

    void UpdateHighScoreText()
    {
        // Update UI text to display high score
        if (highScoreText != null)
        {
            highScoreText.text = "High Score: " + highScore.ToString();
        }
    }

    // Method to reset the score
    public void ResetScore()
    {
        Score = 0;
        UpdateScoreText();
    }
}
