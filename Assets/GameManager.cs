using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject gameOverPanel;

    public TMP_Text scoreText;
    public TMP_Text highScoreText;

    float score = 0f;
    bool isGameOver = false;
    int highScore = 0;

    void Start()
    {
        // Load saved high score
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "Your highest score is: " + highScore;
    }

    void Update()
    {
        if (!isGameOver)
        {
            score += Time.deltaTime * 10;
            scoreText.text = "Score: " + Mathf.FloorToInt(score);
        }
    }

    public void GameOver()
    {
        isGameOver = true;

        int finalScore = Mathf.FloorToInt(score);

        // Check and save new high score
        if (finalScore > highScore)
        {
            highScore = finalScore;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }

        highScoreText.text = "Your highest score is: " + highScore;

        gameOverPanel.SetActive(true);
    }
}