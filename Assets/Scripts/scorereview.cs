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
    if(cookedorder != null && orderIssuer != null && orderIssuer.selectedorder != null)
    {
        if(cookedorder.OrderComponents.Length == orderIssuer.selectedorder.Length)
        {
            int i = 0;
            while (i < cookedorder.OrderComponents.Length)
            {
                
             int cookedID = cookedorder.OrderComponents[i].GetComponent<Ingredient>().ingredientID;
             int orderID = orderIssuer.selectedorder[i].GetComponent<Ingredient>().ingredientID;
                   
                    if(cookedID == orderID)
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