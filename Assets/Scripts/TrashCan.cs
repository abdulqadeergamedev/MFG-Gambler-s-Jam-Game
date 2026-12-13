using UnityEngine;

public class TrashCan : MonoBehaviour, IInteractable
{
    public void Interact(Player player)
    {
        if (player == null || player.HoldingItem == null) return;

        // discard and don't store item
        if (player.Drop(out ItemSO discardedItem))
        {
            // maybe add sound later?
            Debug.Log($"Threw away {discardedItem.name}");
        }
    }

    public string GetInteractPrompt(Player player)
    {
        return "Press E to throw away item";
    }
}