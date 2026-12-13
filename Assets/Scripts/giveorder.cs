
using UnityEngine;
using UnityEngine.UI;
using System.Text;

public class giveorder : MonoBehaviour
{
    public Text orderText;

    public GameObject player;
    public pickorder pickorder;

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
        if (pickorder.selectedorder != null)
        {
            StringBuilder orderDisplay = new StringBuilder();

            orderDisplay.AppendLine("Customer Order:");

            for (int i = 0; i < pickorder.selectedorder.Length; i++)
            {
                GameObject ingredient = pickorder.selectedorder[i];

                orderDisplay.AppendLine(
                    (i + 1) + ". " + ingredient.name
                );
            }

            orderText.text = orderDisplay.ToString();

            shouldgiveorder = false;
        }
    }
}
