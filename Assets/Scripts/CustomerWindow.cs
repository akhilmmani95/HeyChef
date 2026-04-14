using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class CustomerWindow : MonoBehaviour, IInteractable
{
    [Header("UI References")]
    public GameObject orderUI;                // Panel showing this window's order
    public TextMeshProUGUI orderTimerText;     // How long order has been open
    public TextMeshProUGUI ingredientListText; // Required ingredients
    public GameObject emptyLabel;             // "Waiting..." when no order

    private Order currentOrder;
    private bool hasOrder = false;
    private Coroutine respawnCoroutine;
    private float respawnDelay = 5f;

    void Start()
    {
        SetOrderUI(false);
    }

    void Update()
    {
        if (!hasOrder) return;
        if (GameManager.Instance.State != GameState.Playing) return;

        float elapsed = Time.time - currentOrder.timeStarted;
        if (orderTimerText) orderTimerText.text = $"{Mathf.FloorToInt(elapsed)}s";
    }

    public void SpawnOrder()
    {
        currentOrder = GameManager.Instance.orderManager.GenerateOrder();
        hasOrder = true;
        SetOrderUI(true);
        RefreshIngredientDisplay();
    }

    public void Interact(PlayerController player)
    {
        if (!hasOrder || currentOrder == null) return;
        if (!player.IsHolding) return;

        var ing = player.HeldIngredient;

        // Must be prepared (or not require preparation)
        if (!ing.IsReady)
        {
            Debug.Log($"{ing.data.displayName} is not prepared yet!");
            return;
        }

        // Check if this order needs this ingredient
        if (!currentOrder.NeedsIngredient(ing.data.ingredientType))
        {
            Debug.Log($"Order doesn't need {ing.data.displayName}!");
            return;
        }

        // Accept the ingredient
        currentOrder.deliveredIngredients.Add(ing.data.ingredientType);
        player.TakeIngredient();
        Destroy(ing.gameObject);

        RefreshIngredientDisplay();

        if (currentOrder.IsComplete)
            CompleteOrder();
    }

    private void CompleteOrder()
    {
        int score = currentOrder.CalculateScore();
        GameManager.Instance.uiManager.ShowScorePopup(score, transform.position + Vector3.up * 2f);
        GameManager.Instance.orderManager.OnOrderCompleted(this, score);

        currentOrder = null;
        hasOrder = false;
        SetOrderUI(false);
    }

    public void StartRespawnTimer()
    {
        if (respawnCoroutine != null) StopCoroutine(respawnCoroutine);
        respawnCoroutine = StartCoroutine(RespawnAfterDelay());
    }

    public void CancelRespawn()
    {
        if (respawnCoroutine != null)
        {
            StopCoroutine(respawnCoroutine);
            respawnCoroutine = null;
        }
    }

    public void ClearOrder()
    {
        CancelRespawn();
        currentOrder = null;
        hasOrder = false;
        SetOrderUI(false);
    }

    private IEnumerator RespawnAfterDelay()
    {
        yield return new WaitForSeconds(respawnDelay);
        if (GameManager.Instance.State == GameState.Playing)
            SpawnOrder();
    }

    private void SetOrderUI(bool active)
    {
        if (orderUI) orderUI.SetActive(active);
        if (emptyLabel) emptyLabel.SetActive(!active);
    }

    private void RefreshIngredientDisplay()
    {
        if (ingredientListText == null || currentOrder == null) return;

        // Build display string: strikethrough delivered ingredients
        var lines = new System.Text.StringBuilder();
        var remaining = new List<IngredientType>(currentOrder.requiredIngredients);

        foreach (var delivered in currentOrder.deliveredIngredients)
            remaining.Remove(delivered);

        // Show delivered (grey) then remaining (white)
        foreach (var ing in currentOrder.deliveredIngredients)
            lines.AppendLine($"<color=grey><s>{GetDisplayName(ing)}</s></color>");
        foreach (var ing in remaining)
            lines.AppendLine(GetDisplayName(ing));

        ingredientListText.text = lines.ToString().TrimEnd();
    }

    private string GetDisplayName(IngredientType type)
    {
        var data = GameManager.Instance.GetIngredientData(type);
        return data != null ? data.displayName : type.ToString();
    }
}
