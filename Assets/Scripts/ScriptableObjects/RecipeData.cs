using UnityEngine;

[CreateAssetMenu(fileName = "NewRecipeData", menuName = "BreakfastBuilder/RecipeData")]
public class RecipeData : ScriptableObject
{
    [Header("Ingredients")]
    [Tooltip("First ingredient required for this recipe")]
    public FoodData ingredient1;

    [Tooltip("Second ingredient required for this recipe")]
    public FoodData ingredient2;

    [Header("Result")]
    [Tooltip("The dish created when both ingredients combine")]
    public FoodData result;

    [Header("Score")]
    [Tooltip("Bonus score awarded when this combination is made")]
    public int bonusScore = 80;

    // Check if the given ingredients match this recipe (order doesn't matter)
    public bool Matches(FoodData food1, FoodData food2)
    {
        if (food1 == null || food2 == null) return false;
        if (ingredient1 == null || ingredient2 == null) return false;

        // Match in either order
        bool matchOrderA = (food1 == ingredient1 && food2 == ingredient2);
        bool matchOrderB = (food1 == ingredient2 && food2 == ingredient1);

        return matchOrderA || matchOrderB;
    }
}