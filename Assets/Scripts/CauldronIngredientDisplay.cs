
using TMPro;
using UnityEngine;

public class CauldronIngredientDisplay : MonoBehaviour
{
    [SerializeField] private Workstation workstation;
    [SerializeField] private GameObject display;
    [SerializeField] private TMP_Text ingredientText;

    private void Start()
    {
        display.SetActive(false);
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
}
