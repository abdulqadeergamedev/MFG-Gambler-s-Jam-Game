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
    [SerializeField] private AudioClip bubblesClip;

    [Header("Feedback")]
    public UnityEvent<string> OnInvalidAction;

    public ItemSO CurrentItem { get; private set; }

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

        if (CurrentItem != null)
        {
            ItemSO pickedUp = CurrentItem;
            if (player.Pickup(pickedUp))
            {
                ClearDisplayedItem();

                if (KABOOMMM.Instance != null)
                    KABOOMMM.Instance.CheckPickedUpItem(pickedUp);
            }
            return;
        }

        if (player.HoldingItem == null)
        {
            // removing ingredients to throw into trash can
            if (Type == WorkStationType.Cauldron && _timer <= 0f && _cauldronIngredients.Count > 0)
            {
                int lastIndex = _cauldronIngredients.Count - 1;
                IngredientSO lastIngredient = _cauldronIngredients[lastIndex];

                if (player.Pickup(lastIngredient))
                {
                    _cauldronIngredients.RemoveAt(lastIndex);
                    if (_cauldronIngredients.Count == 0)
                        StopAudio();

                    if (cauldronDisplay != null)
                        cauldronDisplay.RefreshDisplay();
                }
            }
            return;
        }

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
        // bubbling soundsss
        StartBubblingAudio();

        if (cauldronDisplay != null)
            cauldronDisplay.RefreshDisplay();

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
        StopAudio();

        if (Type == WorkStationType.Cauldron)
        {
            if (_activeRecipe != null && _activeRecipe.ResultPotion != null)
            {
                _cauldronIngredients.Clear();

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

    public string GetInteractPrompt(Player player)
    {
        if (Type == WorkStationType.Cauldron)
            return GetCauldronIngredientsText();

        if (CurrentItem == null && (player == null || player.HoldingItem == null))
            return "Get an ingredient first!";

        return "Press E to interact";
    }

    private void StartChoppingAudio()
    {
        if (Type != WorkStationType.ChoppingBoard || sfxSource == null || chopClip == null) return;

        sfxSource.clip = chopClip;
        sfxSource.loop = true;
        sfxSource.Play();
    }

    private void StartBubblingAudio()
    {
        if (Type != WorkStationType.Cauldron || sfxSource == null || bubblesClip == null) return;
        if (sfxSource.isPlaying && sfxSource.clip == bubblesClip) return;

        sfxSource.clip = bubblesClip;
        sfxSource.loop = true;
        sfxSource.Play();
    }

    private void StopAudio()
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