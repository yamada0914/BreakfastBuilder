using UnityEngine;
using TMPro;

public class CountdownManager : MonoBehaviour
{
    // Singleton instance
    public static CountdownManager Instance { get; private set; }

    [Header("UI Reference")]
    [Tooltip("Text used to display the countdown number")]
    public TextMeshProUGUI countdownText;

    [Header("Countdown Settings")]
    [Tooltip("Countdown duration in seconds")]
    public float countdownDuration = 3f;

    // Is the countdown currently running
    private bool isCountingDown = false;

    // Remaining time of the countdown
    private float remainingTime = 0f;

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

    void Start()
    {
        // Hide the countdown text at the start
        if (countdownText != null)
        {
            countdownText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (isCountingDown)
        {
            remainingTime -= Time.deltaTime;

            // Update the displayed number (rounded up)
            int displayNumber = Mathf.CeilToInt(remainingTime);
            if (countdownText != null)
            {
                countdownText.text = displayNumber.ToString();
            }

            // Trigger game over when the countdown reaches zero
            if (remainingTime <= 0f)
            {
                StopCountdown();
                if (GameOverManager.Instance != null)
                {
                    GameOverManager.Instance.TriggerGameOver();
                }
            }
        }
    }

    // Start the countdown
    public void StartCountdown()
    {
        if (isCountingDown) return;

        isCountingDown = true;
        remainingTime = countdownDuration;

        if (countdownText != null)
        {
            countdownText.gameObject.SetActive(true);
        }
    }

    public void StopCountdown()
    {
        isCountingDown = false;
        remainingTime = 0f;

        if (countdownText != null)
        {
            countdownText.gameObject.SetActive(false);
        }
    }

    // Public getter for the countdown state
    public bool IsCountingDown => isCountingDown;
}