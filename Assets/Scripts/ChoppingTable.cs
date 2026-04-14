using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class ChoppingTable : MonoBehaviour, IInteractable
{
    [Header("UI")]
    public GameObject progressUI;     // World-space canvas above table
    public Image progressBar;
    public TextMeshProUGUI timerLabel;

    private Ingredient occupiedIngredient;
    private bool isChopping = false;

    void Start()
    {
        progressUI.SetActive(false);
    }

    public void Interact(PlayerController player)
    {
        if (isChopping)
        {
            // Nothing to do while chopping
            return;
        }

        if (occupiedIngredient == null)
        {
            // Try to place a vegetable
            if (!player.IsHolding) return;
            var ing = player.HeldIngredient;
            if (ing.data.ingredientType != IngredientType.Vegetable)
            {
                Debug.Log("Only vegetables can be chopped!");
                return;
            }
            if (ing.State == IngredientState.Prepared)
            {
                Debug.Log("Already chopped!");
                return;
            }

            player.TakeIngredient();
            occupiedIngredient = ing;
            ing.transform.position = transform.position + Vector3.up * 0.6f;
            ing.transform.SetParent(transform);
            StartCoroutine(ChopRoutine(ing));
        }
        else
        {
            // Pick up finished ingredient
            if (player.IsHolding) return;
            if (!occupiedIngredient.IsReady) return;
            occupiedIngredient.transform.SetParent(null);
            player.TryPickup(occupiedIngredient);
            occupiedIngredient = null;
        }
    }

    private IEnumerator ChopRoutine(Ingredient ing)
    {
        isChopping = true;
        progressUI.SetActive(true);
        float duration = ing.data.preparationTime;  // 2 seconds
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            if (progressBar) progressBar.fillAmount = t;
            if (timerLabel) timerLabel.text = $"{Mathf.CeilToInt(duration - elapsed)}s";
            yield return null;
        }

        ing.SetPrepared();
        isChopping = false;
        progressUI.SetActive(false);
        if (progressBar) progressBar.fillAmount = 0f;
    }
}
