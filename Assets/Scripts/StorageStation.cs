using UnityEngine;

/// Temporary Storage for player to take ingredients letter we can add manual resource gathering
public class StorageStation : MonoBehaviour, IInteractable
{
    public ItemSO[] StoredItems;
    
    public void Interact(Player player)
    {
        if (StoredItems == null || StoredItems.Length == 0) return;

        Debug.Log("interacted. items: " + StoredItems.Length);
        Debug.Log("pickuped: " + player.Pickup(StoredItems[Random.Range(0, StoredItems.Length)]));
    }
    
    public string GetInteractPrompt(Player player)
    {
        if (StoredItems == null || StoredItems.Length == 0)
            return "Empty";

        if (StoredItems.Length == 1 && StoredItems[0] != null)
            return "Press E to pick up " + StoredItems[0].name;

        return "Press E to pick up ingredient";
    }
}