using UnityEngine;

public class Ingredient : MonoBehaviour
{
    public IngredientData data;
    public IngredientState State { get; private set; } = IngredientState.Raw;

    private Renderer rend;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        ApplyVisual();
    }

    public void SetPrepared()
    {
        State = IngredientState.Prepared;
        ApplyVisual();
    }

    public void SetHeld(bool held)
    {
        // Optionally scale down when held
        transform.localScale = held ? Vector3.one * 0.5f : Vector3.one;
    }

    private void ApplyVisual()
    {
        if (rend == null || data == null) return;
        rend.material.color = State == IngredientState.Raw ? data.rawColor : data.preparedColor;
    }

    public bool IsReady =>
        !data.requiresPreparation || State == IngredientState.Prepared;
}
