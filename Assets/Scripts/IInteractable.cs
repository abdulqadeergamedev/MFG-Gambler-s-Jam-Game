public interface IInteractable
{
    void Interact(Player player);
    string GetInteractPrompt(Player player);
}