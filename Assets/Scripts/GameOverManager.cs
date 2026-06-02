using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    // Singleton instance
    public static GameOverManager Instance { get; private set; }

    [Header("Game Over Settings")]
    [Tooltip("Time the food must be above the line before game over")]
    public float gameOverDelay = 2f;

    private bool isGameOver = false;

    void Awake()
    {
        // Set up singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // Trigger game over
    public void TriggerGameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        Debug.Log($"GAME OVER! Final Score: {ScoreManager.Instance?.CurrentScore}");

        // Pause the game
        Time.timeScale = 0f;

        // TODO: Show game over UI in later days
    }

    // Restart the game
    public void RestartGame()
    {
        Time.timeScale = 1f;
        isGameOver = false;

        // Reset score
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ResetScore();
        }

        // Reload the current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public bool IsGameOver => isGameOver;
}