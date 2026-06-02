using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    // Singleton instance for global access
    public static ScoreManager Instance { get; private set; }

    [Header("Current Score")]
    [SerializeField]
    private int currentScore = 0;

    // Public getter for the current score
    public int CurrentScore => currentScore;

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

    // Add points to the current score
    public void AddScore(int points)
    {
        currentScore += points;
    }

    // Reset score (used when retrying)
    public void ResetScore()
    {
        currentScore = 0;
    }
}