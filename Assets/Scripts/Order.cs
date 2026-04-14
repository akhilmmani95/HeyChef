using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Order
{
    public List<IngredientType> requiredIngredients = new List<IngredientType>();
    public List<IngredientType> deliveredIngredients = new List<IngredientType>();
    public float timeStarted;

    public bool IsComplete => deliveredIngredients.Count >= requiredIngredients.Count;

    public int CalculateScore()
    {
        int baseScore = 0;

        // Sum score for every required ingredient (all were delivered to reach IsComplete)
        foreach (var type in requiredIngredients)
        {
            var data = GameManager.Instance.GetIngredientData(type);
            if (data != null)
                baseScore += data.scoreValue;
            else
                Debug.LogWarning($"[Order] No IngredientData found for {type}!");
        }

        int secondsElapsed = Mathf.FloorToInt(Time.time - timeStarted);
        int total = baseScore - secondsElapsed;
        Debug.Log($"[Order] base={baseScore} elapsed={secondsElapsed}s total={total}");
        return total;
    }

    public bool NeedsIngredient(IngredientType type)
    {
        // Count how many of this type are required vs already delivered
        int required = 0, delivered = 0;
        foreach (var t in requiredIngredients)  if (t == type) required++;
        foreach (var t in deliveredIngredients) if (t == type) delivered++;
        return delivered < required;
    }
}
