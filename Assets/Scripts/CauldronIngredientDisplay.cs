using TMPro;
using UnityEngine;

public class CauldronIngredientDisplay : MonoBehaviour
{
    [SerializeField] private Workstation workstation;
    [SerializeField] private GameObject display;
    [SerializeField] private TMP_Text ingredientText;

    private Animator cauldronAnimator;

    private void Start()
    {
        display.SetActive(false);
        cauldronAnimator = GetComponentInChildren<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<Player>() != null)
        {
            display.SetActive(true);
            RefreshDisplay();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<Player>() != null)
        {
            display.SetActive(false);
        }
    }

    public void RefreshDisplay()
    {
        if (ingredientText == null || workstation == null) return;

        ingredientText.text = workstation.GetCauldronIngredientsText();
    }

    private void Update()
    {
        if (display != null && display.activeSelf)
        {
            RefreshDisplay();
        }

        // keeps the bubbling animation synced even after you walk away :))
        if (workstation != null && cauldronAnimator != null)
        {
            string currentText = workstation.GetCauldronIngredientsText();
            bool hasIngredients = !string.IsNullOrEmpty(currentText) && !currentText.ToLower().Contains("cauldron is empty");
            cauldronAnimator.SetBool("isBubbling", hasIngredients);
        }
    }
}