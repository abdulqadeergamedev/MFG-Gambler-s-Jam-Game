using UnityEngine;

[CreateAssetMenu(fileName = "Vanilla", menuName = "Ingredient")]
public class IngredientSO : ItemSO
{
    public IngredientSO NextState;
    public WorkStationType ProcessType;
}