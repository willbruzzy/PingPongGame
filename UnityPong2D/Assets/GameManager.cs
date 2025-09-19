using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public int maxScore = 5;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI winText;
    public Ball ball;

    int scoreLeft = 0;
    int scoreRight = 0;
    bool gameOver = false;

    void Start()
    {
        UpdateScoreUI();
        if (winText != null)
        {
            winText.gameObject.SetActive(false); // hide win text at start
            var c = winText.color;               // ensure it’s fully opaque
            c.a = 1f;
            winText.color = c;
        }
        if (ball != null) ball.LaunchRandom();
    }

    public void OnGoalScored(bool scoredByRightPlayer)
    {
        if (gameOver) return;

        if (scoredByRightPlayer) scoreRight++;
        else scoreLeft++;

        UpdateScoreUI();

        if (scoreLeft >= maxScore || scoreRight >= maxScore)
        {
            gameOver = true;

            if (winText != null)
            {
                winText.text = scoreLeft > scoreRight ? "Player 1 Wins!" : "Player 2 Wins!";
                winText.gameObject.SetActive(true);
            }

            Time.timeScale = 0f; // pause AFTER showing text
        }
        else
        {
            if (ball != null) ball.ResetAndServe(scoredByRightPlayer ? -1 : 1);
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null) scoreText.text = $"{scoreLeft} : {scoreRight}";
    }
}
