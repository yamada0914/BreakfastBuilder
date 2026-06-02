using UnityEngine;

[CreateAssetMenu(fileName = "NewBreakfastSetData", menuName = "BreakfastBuilder/BreakfastSetData")]
public class BreakfastSetData : ScriptableObject
{
    [Header("Set Info")]
    [Tooltip("Name of the breakfast set (e.g., Japanese Breakfast)")]
    public string setName;

    [Header("Required Foods")]
    [Tooltip("Foods required to complete this breakfast set")]
    public FoodData[] requiredFoods;

    [Header("Score")]
    [Tooltip("Bonus score awarded when this set is completed")]
    public int bonusScore = 500;

    [Header("Order Settings")]
    [Tooltip("Time limit in seconds when this set is ordered")]
    public float timeLimit = 30f;

    // Check if the given list of foods contains all required foods for this set
    public bool IsCompleted(System.Collections.Generic.List<FoodData> foodsInScene)
    {
        if (requiredFoods == null || requiredFoods.Length == 0) return false;
        if (foodsInScene == null || foodsInScene.Count < requiredFoods.Length) return false;

        // Create a working copy to track which foods have been "consumed" for matching
        var availableFoods = new System.Collections.Generic.List<FoodData>(foodsInScene);

        // Check each required food
        foreach (FoodData required in requiredFoods)
        {
            // Try to find this required food in the available foods
            int foundIndex = availableFoods.IndexOf(required);

            // If not found, the set is not complete
            if (foundIndex == -1) return false;

            // Mark this food as consumed
            availableFoods.RemoveAt(foundIndex);
        }

        return true;
    }
}