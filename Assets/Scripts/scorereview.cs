using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class scorereview : MonoBehaviour

{
    public Text scoreText;
    public GameObject player;
    public pickorder orderIssuer;
    public GameObject orderManager; 

    public giveorder giveorder;
    public cookedorder cookedorder;

    public bool startcomparing = false;

    public void Update()
    {
        if (startcomparing)
        {
            RecieveOrder();
        }
    }
    
public void RecieveOrder()
{
    if (cookedorder != null && orderIssuer != null && orderIssuer.selectedorder != null && orderIssuer.selectedorder.RequiredIngredients != null)
    {
        var required = orderIssuer.selectedorder.RequiredIngredients;

        if (cookedorder.OrderComponents.Length == required.Count)
        {
            int i = 0;
            while (i < cookedorder.OrderComponents.Length)
            {
                Ingredient cookedIngredient = cookedorder.OrderComponents[i].GetComponent<Ingredient>();
                
                // compare the cooked ingredient against the required IngredientSO - alyah, quinnzi your code had compilation issues
                if (cookedIngredient != null && cookedIngredient.ingredientID == required[i].itemID)
                {
                    Debug.Log("Order matches the expected criteria.");
                    ReviewScore(1);
                }
                else
                {
                    Debug.Log("Order does not match the expected criteria.");
                    ReviewScore(0);
                    break;
                }
                i++;
            }
        }
        else
        {
            Debug.Log("Order does not match the expected criteria.");
            ReviewScore(0);
        }
    }
}
    public void ReviewScore(int score)
    {
        Debug.Log("Score: " + score);
        scoreText.text = "Score: " + score;
    }
}