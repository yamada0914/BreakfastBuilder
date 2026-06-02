using UnityEngine;
using System.Collections.Generic;

public class OrderManager : MonoBehaviour
{
    public static OrderManager Instance { get; private set; }

    public class Order
    {
        public BreakfastSetData setData;
        public float remainingTime;
    }

    [Header("Available Sets")]
    public BreakfastSetData[] availableSets;

    private List<Order> activeOrders = new List<Order>();
    private int failedCount;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        SpawnOrder();
    }

    void Update()
    {
        if (GameOverManager.Instance != null && GameOverManager.Instance.IsGameOver)
        {
            return;
        }

        for (int i = activeOrders.Count - 1; i >= 0; i--)
        {
            activeOrders[i].remainingTime -= Time.deltaTime;
            if (activeOrders[i].remainingTime <= 0)
            {
                Debug.Log($"Order Failed: {activeOrders[i].setData.setName} (Failures: {failedCount + 1}/3)");
                failedCount += 1;
                activeOrders.RemoveAt(i);
                if (failedCount >= 3)
                {
                    if (GameOverManager.Instance != null)
                    {
                        GameOverManager.Instance.TriggerGameOver();
                    }
                }
            }
        }

        if (activeOrders.Count < 3)
        {
            SpawnOrder();
        }
    }

    public void TryFulfillOrder(BreakfastSetData completedSet)
    {
        for (int i = 0; i < activeOrders.Count; i++)
        {
            if (activeOrders[i].setData == completedSet)
            {
                Debug.Log($"Order Fulfilled: {completedSet.setName}");
                activeOrders.RemoveAt(i);
                return;
            }
        }
    }

    private void SpawnOrder()
    {
        int index = Random.Range(0, availableSets.Length);
        BreakfastSetData setData = availableSets[index];

        Order newOrder = new Order();
        newOrder.setData = setData;
        newOrder.remainingTime = setData.timeLimit;

        activeOrders.Add(newOrder);
        Debug.Log($"New Order: {setData.setName} ({setData.timeLimit}s)");
    }

    public bool HasOrderFor(BreakfastSetData set)
    {
        foreach (Order order in activeOrders)
        {
            if (order.setData == set) return true;
        }
        return false;
    }

    public IReadOnlyList<Order> ActiveOrders => activeOrders;
    public int FailedCount => failedCount;
}
