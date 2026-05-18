using UnityEngine;

public class FoodItem : MonoBehaviour
{
    [Header("Food Data")]
    [Tooltip("The data for the food item")]
    public FoodData foodData;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (foodData != null)
        {
            gameObject.name = foodData.foodName;

            transform.localScale = new Vector3(foodData.size, foodData.size, 1);
        }
        else
        {
            Debug.LogError("FoodData is not set for " + gameObject.name);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
