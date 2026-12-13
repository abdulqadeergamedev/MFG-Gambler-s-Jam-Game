using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Workstation : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private Transform itemHolder;
    [SerializeField] private List<PotionRecipeSO> availableRecipes = new List<PotionRecipeSO>();
    [SerializeField] private CauldronIngredientDisplay cauldronDisplay;

    [Header("Station Config")]
    public WorkStationType Type;
    public float ProcessDuration = 2f;

    [Header("Audio")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip chopClip;

    [Header("Feedback")]
    public UnityEvent<string> OnInvalidAction;

    // Holds a single item on normal stations, OR the finished brewed potion on a Cauldron
    public ItemSO CurrentItem { get; private set; }

    // Used only when Type == WorkStationType.Cauldron to collect ingredients before brewing
    private readonly List<IngredientSO> _cauldronIngredients = new List<IngredientSO>();
    private PotionRecipeSO _activeRecipe;
    private float _timer;

    public bool CanProcessSingleItem =>
        Type != WorkStationType.Cauldron &&
        CurrentItem is IngredientSO ingredient &&
        ingredient.NextState != null &&
        ingredient.NextStateProcess == Type;

    public void Interact(Player player)
    {
        if (player == null) return;

        // If a finished item/ingredient is sitting ready to be picked up, give it to the player
        if (CurrentItem != null)
        {
            if (player.Pickup(CurrentItem))
            {
                ClearDisplayedItem();
            }
            return;
        }

        // Make sure the player is actually holding something
        if (player.HoldingItem == null) return;

        // Block non-choppable items from being placed on a ChoppingBoard
        if (Type == WorkStationType.ChoppingBoard)
        {
            if (player.HoldingItem is not IngredientSO ingredient ||
                ingredient.NextStateProcess != WorkStationType.ChoppingBoard ||
                ingredient.NextState == null)
            {
                ShowError("This ingredient can't be chopped!");
                return;
            }
        }

        // Otherwise, try to take an item from the player
        if (!player.Drop(this, out ItemSO droppedItem) || droppedItem == null) return;

        if (Type == WorkStationType.Cauldron)
        {
            HandleCauldronInput(droppedItem, player);
        }
        else
        {
            HandleSingleSlotInput(droppedItem, player);
        }
    }

    private void ShowError(string message)
    {
        Debug.LogWarning(message);
        OnInvalidAction?.Invoke(message);
    }

    private void HandleSingleSlotInput(ItemSO item, Player player)
    {
        if (item is not IngredientSO ingredient) return;

        SetDisplayedItem(ingredient);

        if (CanProcessSingleItem)
        {
            _timer = ProcessDuration;
            StartChoppingAudio();
        }
    }

    private void HandleCauldronInput(ItemSO item, Player player)
    {
        // Don't accept new ingredients while a brew timer is already running
        if (_timer > 0f)
        {
            player.Pickup(item);
            return;
        }

        if (item is not IngredientSO ingredient)
        {
            player.Pickup(item);
            return;
        }

        _cauldronIngredients.Add(ingredient);

        // Update the ingredient display
        if (cauldronDisplay != null)
            cauldronDisplay.RefreshDisplay();

        // Check if current ingredients match a recipe
        PotionRecipeSO matchedRecipe = FindMatchingRecipe(_cauldronIngredients);
        if (matchedRecipe != null)
        {
            _activeRecipe = matchedRecipe;
            _timer = ProcessDuration;
        }
    }

    public string GetCauldronIngredientsText()
    {
        if (_cauldronIngredients.Count == 0)
            return "Cauldron is empty";

        string result = "Ingredients:\n";

        foreach (IngredientSO ingredient in _cauldronIngredients)
        {
            result += "• " + ingredient.name + "\n";
        }

        return result;
    }

    private PotionRecipeSO FindMatchingRecipe(List<IngredientSO> currentIngredients)
    {
        foreach (PotionRecipeSO recipe in availableRecipes)
        {
            if (recipe == null || recipe.RequiredIngredients == null) continue;
            if (recipe.RequiredIngredients.Count != currentIngredients.Count) continue;

            // Copy list so we can match ingredients regardless of drop order
            List<IngredientSO> remaining = new List<IngredientSO>(recipe.RequiredIngredients);
            bool allMatched = true;

            foreach (IngredientSO ing in currentIngredients)
            {
                if (!remaining.Remove(ing))
                {
                    allMatched = false;
                    break;
                }
            }

            if (allMatched) return recipe;
        }

        return null;
    }

    private void Update()
    {
        if (_timer <= 0f) return;

        _timer -= Time.deltaTime;

        if (_timer <= 0f)
        {
            _timer = 0f;
            CompleteProcess();
        }
    }

    private void CompleteProcess()
    {
        StopChoppingAudio();

        if (Type == WorkStationType.Cauldron)
        {
            if (_activeRecipe != null && _activeRecipe.ResultPotion != null)
            {
                _cauldronIngredients.Clear();

                // Refresh display after brewing
                if (cauldronDisplay != null)
                    cauldronDisplay.RefreshDisplay();

                SetDisplayedItem(_activeRecipe.ResultPotion);
                _activeRecipe = null;
            }
            return;
        }

        if (CurrentItem is IngredientSO ingredient && ingredient.NextState != null)
        {
            SetDisplayedItem(ingredient.NextState);
        }
    }

    private void StartChoppingAudio()
    {
        if (Type != WorkStationType.ChoppingBoard || sfxSource == null || chopClip == null) return;

        sfxSource.clip = chopClip;
        sfxSource.loop = true;
        sfxSource.Play();
    }

    private void StopChoppingAudio()
    {
        if (sfxSource != null && sfxSource.isPlaying)
        {
            sfxSource.Stop();
        }
    }

    private void SetDisplayedItem(ItemSO item)
    {
        ClearVisualsOnly();
        CurrentItem = item;

        if (item != null && item.Prefab != null && itemHolder != null)
        {
            GameObject spawnedItem = Instantiate(item.Prefab, itemHolder, false);
            spawnedItem.transform.localPosition = Vector3.zero;
        }
    }

    private void ClearDisplayedItem()
    {
        ClearVisualsOnly();
        CurrentItem = null;
    }

    private void ClearVisualsOnly()
    {
        if (itemHolder == null) return;

        for (int i = itemHolder.childCount - 1; i >= 0; i--)
        {
            Destroy(itemHolder.GetChild(i).gameObject);
        }
    }
}

public enum WorkStationType
{
    Cauldron,
    ChoppingBoard
}