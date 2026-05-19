using UnityEngine;

public class RecipeDatabase : MonoBehaviour
{
    // Singleton instance for global access
    public static RecipeDatabase Instance { get; private set; }

    [Header("All Available Recipes")]
    [Tooltip("List of all combination recipes (e.g., miso + water = miso soup)")]
    public RecipeData[] recipes;

    void Awake()
    {
        // Set up singleton instance
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // Find a recipe that matches the given two ingredients
    // Returns null if no matching recipe is found
    public RecipeData FindMatchingRecipe(FoodData food1, FoodData food2)
    {
        if (recipes == null || recipes.Length == 0) return null;

        foreach (RecipeData recipe in recipes)
        {
            if (recipe.Matches(food1, food2))
            {
                return recipe;
            }
        }

        return null;
    }
}