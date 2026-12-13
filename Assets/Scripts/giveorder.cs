
using UnityEngine;
using UnityEngine.UI;
using System.Text;

public class giveorder : MonoBehaviour
{
    public Text orderText;

    public GameObject player;
   public pickorder orderPicker;

    public bool shouldgiveorder = false;

    public void Update()
    {
        if (shouldgiveorder == true)
        {
            GiveOrder();
        }
    }

    public void GiveOrder()
    {
        if (orderPicker.selectedorder != null)
        {
            StringBuilder orderDisplay = new StringBuilder();

            orderDisplay.AppendLine("Customer Order:");
            int i = 0;
            foreach (IngredientSO ingredient in orderPicker.currentRecipe.RequiredIngredients)
            {
                
                orderDisplay.AppendLine(
                    (i + 1) + ". " + ingredient.name
                );

                i++;
            }

            orderText.text = orderDisplay.ToString();

            shouldgiveorder = false;
        }
    }
}
