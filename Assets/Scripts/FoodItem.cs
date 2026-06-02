using UnityEngine;

public class FoodItem : MonoBehaviour
{
    [Header("Food Data")]
    [Tooltip("ScriptableObject containing this food's data")]
    public FoodData foodData;

    // Flag to prevent double merging
    private bool isMerging = false;

    // Whether thie food has touched something at least once
    private bool hasLanded= false;

    // PUblic getter for the landed state;
    public bool HasLanded => hasLanded;


    void Start()
    {
        if (foodData != null)
        {
            gameObject.name = foodData.foodName;
            transform.localScale = new Vector3(foodData.size, foodData.size, 1);
        }
        else
        {
            Debug.LogWarning($"FoodItem {gameObject.name} has no FoodData assigned");
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Mark this food as landed on its first collision
        hasLanded = true;

        // Skip if already merging
        if (isMerging) return;

        // Get the other object's FoodItem component
        FoodItem otherFood = collision.gameObject.GetComponent<FoodItem>();

        // Skip if the other object is not a food
        if (otherFood == null) return;

        // Skip if the other food is already merging
        if (otherFood.isMerging) return;

        // Prevent double processing: only the food with smaller InstanceID handles the merge
        if (this.GetInstanceID() > otherFood.GetInstanceID()) return;

        // Check for same-type merge first (e.g., egg + egg = fried egg)
        if (otherFood.foodData == this.foodData)
        {
            TrySameTypeMerge(otherFood);
            return;
        }

        // Check for combination recipe (e.g., miso + water = miso soup)
        TryCombinationMerge(otherFood);
    }

    void TrySameTypeMerge(FoodItem otherFood)
    {
        // Skip if there's no evolution defined
        if (foodData.nextEvolution == null) return;

        // Mark both foods as merging
        isMerging = true;
        otherFood.isMerging = true;

        // Perform the merge
        ExecuteMerge(otherFood, foodData.nextEvolution);
    }

    void TryCombinationMerge(FoodItem otherFood)
    {
        // Skip if RecipeDatabase is not available
        if (RecipeDatabase.Instance == null) return;

        // Find a matching recipe
        RecipeData matchingRecipe = RecipeDatabase.Instance.FindMatchingRecipe(this.foodData, otherFood.foodData);

        // Skip if no matching recipe found
        if (matchingRecipe == null) return;

        // Mark both foods as merging
        isMerging = true;
        otherFood.isMerging = true;

        // Perform the merge using the recipe's result
        ExecuteMerge(otherFood, matchingRecipe.result);
    }

    void ExecuteMerge(FoodItem otherFood, FoodData resultFood)
    {
        // Calculate the midpoint between the two foods
        Vector3 mergePosition = (transform.position + otherFood.transform.position) / 2f;

        // Spawn the result food at the midpoint
        Instantiate(resultFood.prefab, mergePosition, Quaternion.identity);

        // Award merge score
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(resultFood.score);
        }

        // Request breakfast set check if the result is a cooked food
        if (resultFood.isCookedFood && BreakfastSetChecker.Instance != null)
        {
            BreakfastSetChecker.Instance.RequestCheck();
        }

        // Destroy both original foods
        Destroy(otherFood.gameObject);
        Destroy(this.gameObject);
    }
}