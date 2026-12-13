using UnityEngine;

public class TrashCan : MonoBehaviour, IInteractable
{
    public void Interact(Player player)
    {
        if (player == null || player.HoldingItem == null) return;

        // Take the item from the player and discard it (don't store it anywhere)
        if (player.Drop(out ItemSO discardedItem))
        {
            // Optional: add a sound effect or particle burst here later
            Debug.Log($"Threw away {discardedItem.name}");
        }
    }
}