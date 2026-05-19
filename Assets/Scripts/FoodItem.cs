using UnityEngine;

public class FoodItem : MonoBehaviour
{
    [Header("Food Data")]
    [Tooltip("The data for the food item")]
    public FoodData foodData;

    private bool isMerging = false;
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
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Skip if already merging
        if (isMerging) return;

        FoodItem otherFood = collision.gameObject.GetComponent<FoodItem>();

        // Skip if the other object is not a food
        if (otherFood == null) return;

        // Skip if the other food is already merging
        if (otherFood.isMerging) return;

        // Skip if the foods are different types
        if (otherFood.foodData != this.foodData) return;

        //Skip if there's no evolution defined (e.g.. miso, water alone)
        if (foodData.nextEvolution == null) return;

        // Prevent double processing: only the food with smaller InstanceID handles the merge
        if (this.GetInstanceID() > otherFood.GetInstanceID()) return;

        //  Mark both foods as merging
        isMerging = true;
        otherFood.isMerging = true;

        // Trigger the merge
        Merge(otherFood);
    }

    void Merge(FoodItem otherFood)
    {
        // Calculate the midpoint between the two foods
        Vector3 mergePosition = (transform.position +  otherFood.transform.position) / 2f;

        // Spawn the evolved food at the midpoint 
        Instantiate(foodData.nextEvolution.prefab, mergePosition, Quaternion.identity);

        //Destroy both original foods
        Destroy(this.gameObject);
        Destroy(otherFood.gameObject);
    }
}
