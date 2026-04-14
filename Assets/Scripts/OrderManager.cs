using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class OrderManager : MonoBehaviour
{
    [Header("References")]
    public CustomerWindow[] customerWindows;  // assign 4 in Inspector

    private bool gameActive = false;

    public void StartGame()
    {
        gameActive = true;
        foreach (var window in customerWindows)
            window.SpawnOrder();
    }

    public void StopGame()
    {
        gameActive = false;
        foreach (var window in customerWindows)
            window.CancelRespawn();
    }

    public void ResetGame()
    {
        gameActive = false;
        foreach (var window in customerWindows)
            window.ClearOrder();
    }

    // Called by CustomerWindow when an order completes
    public void OnOrderCompleted(CustomerWindow window, int score)
    {
        GameManager.Instance.AddScore(score);
        if (gameActive)
            window.StartRespawnTimer();
    }

    public Order GenerateOrder()
    {
        Order order = new Order();
        // 50/50 chance for 2 or 3 ingredients
        int count = Random.value < 0.5f ? 2 : 3;
        var types = System.Enum.GetValues(typeof(IngredientType));
        for (int i = 0; i < count; i++)
            order.requiredIngredients.Add((IngredientType)types.GetValue(Random.Range(0, types.Length)));
        order.timeStarted = Time.time;
        return order;
    }
}
