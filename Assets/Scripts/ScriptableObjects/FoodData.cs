using UnityEngine;

[CreateAssetMenu(fileName = "NewFoodData", menuName = "BreakfastBuilder/Food Data")]
public class FoodData : ScriptableObject
{
    [Header("Basic Info")]
    [Tooltip("Name of the ingredient or dish.")]
    public string foodName;

    [Tooltip("Evolution level (1 is the base ingredient; higher values are evolved forms).")]
    public int level;

    [Header("Appearance")]
    [Tooltip("Icon shown in the Inspector and in-game.")]
    public Sprite icon;

    [Tooltip("Prefab spawned in the game.")]
    public GameObject prefab;

    [Header("Physics")]
    [Tooltip("Object size (applied to scale).")]
    public float size = 1.0f;

    [Header("Score")]
    [Tooltip("Score awarded when this ingredient or dish is completed.")]
    public int score = 50;

    [Header("Category")]
    [Tooltip("True if cooked (e.g. rice bowl, omelet); false if raw (e.g. rice, egg).")]
    public bool isCookedFood = false;

    [Header("Evolution")]
    [Tooltip("The next evolution level of this ingredient or dish.")]
    public FoodData nextEvolution;
}
