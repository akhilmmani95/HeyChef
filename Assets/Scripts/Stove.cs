using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class Stove : MonoBehaviour, IInteractable
{
    [System.Serializable]
    public class StoveSlot
    {
        public Transform slotTransform;     // Position on stove surface
        public GameObject progressUI;       // World-space canvas per slot
        public Image progressBar;
        public TextMeshProUGUI timerLabel;

        [HideInInspector] public Ingredient ingredient;
        [HideInInspector] public bool isCooking;
        [HideInInspector] public bool isReady;
    }

    public StoveSlot[] slots = new StoveSlot[2];

    void Start()
    {
        foreach (var slot in slots)
            if (slot.progressUI) slot.progressUI.SetActive(false);
    }

    public void Interact(PlayerController player)
    {
        // First: try to pick up a finished ingredient
        foreach (var slot in slots)
        {
            if (slot.isReady && slot.ingredient != null && !player.IsHolding)
            {
                slot.ingredient.transform.SetParent(null);
                player.TryPickup(slot.ingredient);
                slot.ingredient = null;
                slot.isReady = false;
                if (slot.progressUI) slot.progressUI.SetActive(false);
                return;
            }
        }

        // Then: try to place meat in an empty slot
        if (player.IsHolding)
        {
            var ing = player.HeldIngredient;
            if (ing.data.ingredientType != IngredientType.Meat)
            {
                Debug.Log("Stove only cooks meat!");
                return;
            }
            if (ing.State == IngredientState.Prepared)
            {
                Debug.Log("Already cooked!");
                return;
            }

            foreach (var slot in slots)
            {
                if (slot.ingredient == null && !slot.isCooking)
                {
                    player.TakeIngredient();
                    slot.ingredient = ing;
                    ing.transform.SetParent(slot.slotTransform);
                    ing.transform.localPosition = Vector3.zero;
                    StartCoroutine(CookRoutine(slot, ing));
                    return;
                }
            }
            Debug.Log("Stove is full!");
        }
    }

    private IEnumerator CookRoutine(StoveSlot slot, Ingredient ing)
    {
        slot.isCooking = true;
        slot.isReady = false;
        if (slot.progressUI) slot.progressUI.SetActive(true);

        float duration = ing.data.preparationTime;  // 6 seconds
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            if (slot.progressBar) slot.progressBar.fillAmount = t;
            if (slot.timerLabel) slot.timerLabel.text = $"{Mathf.CeilToInt(duration - elapsed)}s";
            yield return null;
        }

        ing.SetPrepared();
        slot.isCooking = false;
        slot.isReady = true;
        if (slot.timerLabel) slot.timerLabel.text = "Ready!";
        if (slot.progressBar) slot.progressBar.fillAmount = 1f;
    }
}
