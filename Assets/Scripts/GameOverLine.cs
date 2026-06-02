using System.Collections.Generic;
using UnityEngine;

public class GameOverLine : MonoBehaviour
{
    private Collider2D lineCollider;
    private ContactFilter2D contactFilter;
    private List<Collider2D> overlapResults = new List<Collider2D>();

    void Awake()
    {
        lineCollider = GetComponent<Collider2D>();

        // Set up contact filter to detect overlaps including triggers
        contactFilter = new ContactFilter2D();
        contactFilter.useTriggers = true;
        contactFilter.SetLayerMask(Physics2D.AllLayers);
        contactFilter.useLayerMask = true;
    }

    void Update()
    {
        // Skip check if game is already over
        if (GameOverManager.Instance != null && GameOverManager.Instance.IsGameOver)
        {
            return;
        }

        bool foodOnLine = CheckFoodOnLine();

        if (foodOnLine)
        {
            if (CountdownManager.Instance != null && !CountdownManager.Instance.IsCountingDown)
            {
                CountdownManager.Instance.StartCountdown();
            }
        }
        else
        {
            if (CountdownManager.Instance != null && CountdownManager.Instance.IsCountingDown)
            {
                CountdownManager.Instance.StopCountdown();
            }
        }
    }

    bool CheckFoodOnLine()
    {
        // Clear the list and check for overlapping colliders
        overlapResults.Clear();
        int count = lineCollider.Overlap(contactFilter, overlapResults);

        for (int i = 0; i < count; i++)
        {
            FoodItem food = overlapResults[i].GetComponent<FoodItem>();
            if (food != null && food.HasLanded)
            {
                return true;
            }
        }
        return false;
    }
}
