using UnityEngine;

public class FoodSpawner : MonoBehaviour
{
    public GameObject foodPrefab;
    public float spawnHeight = 3.5f;

    public float minX = -3.5f;
    public float maxX = 3.5f;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            SpawnFood();
        }
    }

    void SpawnFood()
    {
        Vector3 mouseScreenPos = Input.mousePosition;
        mouseScreenPos.z = 100;
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
        float spawnX = Mathf.Clamp(mouseWorldPos.x, minX, maxX);
        Vector3 spawnPosition = new Vector3(spawnX, spawnHeight, 0);
        Instantiate(foodPrefab, spawnPosition, Quaternion.identity);
    }
}
