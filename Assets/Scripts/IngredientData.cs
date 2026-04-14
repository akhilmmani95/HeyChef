using UnityEngine;

public enum IngredientType { Vegetable, Cheese, Meat }
public enum IngredientState { Raw, Prepared }

[CreateAssetMenu(fileName = "IngredientData", menuName = "YesChef/IngredientData")]
public class IngredientData : ScriptableObject
{
    public IngredientType ingredientType;
    public string displayName;
    public int scoreValue;
    public bool requiresPreparation;
    public float preparationTime;  // 2s chop, 6s cook
    public Color rawColor;
    public Color preparedColor;
}
