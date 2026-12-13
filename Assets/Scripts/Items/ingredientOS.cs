using UnityEngine;

[CreateAssetMenu(fileName = "Vanilla", menuName = "Ingredient")]
public class IngredientSO : ItemSO
{
    [Header("Next State")]
    public WorkStationType NextStateProcess; // giving this ing to the set station type will output the next state of ts ing (apple => sliced apple)
    public IngredientSO NextState;
}