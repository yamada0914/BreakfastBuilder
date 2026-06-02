using UnityEngine;

public class FoodSpawner : MonoBehaviour
{
    [Header("Food Data List")]
    [Tooltip("The list of food data to spawn")]
    public FoodData[] availableFoods;

    [Header("Food Height")]
    [Tooltip("The height to spawn the food")]
    public float spawnHeight = 3.5f;

    [Tooltip("The minimum x position to spawn the food")]
    public float minX = -3.5f;

    [Tooltip("The maximum x position to spawn the food")]
    public float maxX = 3.5f;

    // Update is called once per frame
    void Update()
    {
        // Skip input if the game is over
        if(GameOverManager.Instance != null && GameOverManager.Instance.IsGameOver)
        {
            return;
        }

        // Detect left mouse click
        if (Input.GetMouseButtonDown(0))
        {
            SpawnFood();
        }
    }

    void SpawnFood()
    {
        if (availableFoods == null || availableFoods.Length == 0)
        {
            Debug.LogError("No food data set for food spawner");
            return;
        }

        FoodData selectedFood = availableFoods[Random.Range(0, availableFoods.Length)];
        
        if (selectedFood == null)
        {
            Debug.LogError("No food data set for food spawner");
            return;
        }

        Vector3 mouseScreenPos = Input.mousePosition;
        mouseScreenPos.z = 10;

        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
        float spawnX = Mathf.Clamp(mouseWorldPos.x, minX, maxX);
        Vector3 spawnPosition = new Vector3(spawnX, spawnHeight, 0);
        Instantiate(selectedFood.prefab, spawnPosition, Quaternion.identity);
    }
}
