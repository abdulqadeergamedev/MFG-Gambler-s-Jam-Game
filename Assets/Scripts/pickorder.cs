
using UnityEngine;
using System.Collections.Generic;
public class pickorder : MonoBehaviour
{
    public List<GameObject> orderComponents;


    public int componentnumer = 1;
    public GameObject player;
    public int ordersmax = 5;
    public bool allowcustomerorder = false; 
    public PotionRecipeSO selectedorder;
public PotionRecipeSO[] availableRecipes;
public PotionRecipeSO currentRecipe;

    public int ordernumber = 0;

    public void Update()
    {
        if (allowcustomerorder == true)
        {
            Assignorder();
        }
    }

    private void Assignorder()
    {
        if (player != null && ordernumber < ordersmax)
        {
            PotionRecipeSO selectedOrder = GenerateOrder();

            // player.GetComponent<Player>().currentOrder = selectedOrder;

            ordernumber++;

            Debug.Log("Assigned order: " + ordernumber);

            selectedorder = selectedOrder;

            allowcustomerorder = false;
        }
        else
        {
            Debug.Log("No more orders available.");
        }
    }

    private PotionRecipeSO GenerateOrder()
    {

        if (availableRecipes == null || availableRecipes.Length == 0)
        {
            return null;
        }

        int randomIndex = Random.Range(0, availableRecipes.Length);

        return availableRecipes[randomIndex];
    }
}
