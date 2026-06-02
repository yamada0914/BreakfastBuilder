using System.Collections.Generic;
using UnityEngine;

public class BreakfastSetChecker : MonoBehaviour
{
    // Singleton instance for global access
    public static BreakfastSetChecker Instance { get; private set; }

    [Header("Available Breakfast Sets")]
    [Tooltip("All breakfast sets that can be completed")]
    public BreakfastSetData[] breakfastSets;

    [Header("Check Settings")]
    [Tooltip("Time delay before checking (to allow physics to settle)")]
    public float checkDelay = 0.5f;

    private float checkTimer = 0f;
    private bool needsCheck = false;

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

    void Update()
    {
        // Wait for the delay before checking, to avoid checking too often
        if (needsCheck)
        {
            checkTimer += Time.deltaTime;
            if (checkTimer >= checkDelay)
            {
                checkTimer = 0f;
                needsCheck = false;
                CheckForCompletedSets();
            }
        }
    }

    // Called externally when a new dish is created (from FoodItem)
    public void RequestCheck()
    {
        needsCheck = true;
        checkTimer = 0f;
    }

    // Check if any breakfast set is completed
    void CheckForCompletedSets()
    {
        // Collect all cooked foods currently in the scene
        List<FoodItem> cookedFoodsInScene = GetAllCookedFoodsInScene();

        if (cookedFoodsInScene.Count == 0) return;

        // Extract FoodData from each FoodItem
        List<FoodData> foodDataList = new List<FoodData>();
        foreach (FoodItem item in cookedFoodsInScene)
        {
            foodDataList.Add(item.foodData);
        }

        // First, check for sets that have an active order (prioritize orders)
        if (OrderManager.Instance != null)
        {
            foreach (BreakfastSetData set in breakfastSets)
            {
                if (OrderManager.Instance.HasOrderFor(set) && set.IsCompleted(foodDataList))
                {
                    CompleteSet(set, cookedFoodsInScene);
                    return;
                }
            }
        }

        // If no ordered set can be completed, check all sets
        foreach (BreakfastSetData set in breakfastSets)
        {
            if (set.IsCompleted(foodDataList))
            {
                CompleteSet(set, cookedFoodsInScene);
                return;
            }
        }
    }

    // Get all cooked foods currently in the scene
    List<FoodItem> GetAllCookedFoodsInScene()
    {
        List<FoodItem> result = new List<FoodItem>();
        FoodItem[] allFoods = Object.FindObjectsByType<FoodItem>(FindObjectsSortMode.None);

        foreach (FoodItem food in allFoods)
        {
            if (food.foodData != null && food.foodData.isCookedFood)
            {
                result.Add(food);
            }
        }

        return result;
    }

    // Complete the set by removing required foods and adding bonus score
    void CompleteSet(BreakfastSetData set, List<FoodItem> cookedFoodsInScene)
    {
        Debug.Log($"Breakfast Set Completed: {set.setName} (+{set.bonusScore})");

        if (OrderManager.Instance != null)
        {
            OrderManager.Instance.TryFulfillOrder(set);
        }

        // Find and destroy one of each required food
        List<FoodItem> remainingFoods = new List<FoodItem>(cookedFoodsInScene);

        foreach (FoodData required in set.requiredFoods)
        {
            // Find the first matching food in the scene
            FoodItem matchingFood = null;
            foreach (FoodItem food in remainingFoods)
            {
                if (food.foodData == required)
                {
                    matchingFood = food;
                    break;
                }
            }

            // Destroy it and remove from the tracking list
            if (matchingFood != null)
            {
                remainingFoods.Remove(matchingFood);
                Destroy(matchingFood.gameObject);
            }
        }

        // Award bonus score
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(set.bonusScore);
        }
    }
}