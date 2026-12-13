
using UnityEngine;
using System.Collections.Generic;

public class pickorder : MonoBehaviour
{
    public List<GameObject> orderComponents;

    public int componentnumer = 3;
    public GameObject player;
    public int ordersmax = 12;
    public bool allowcustomerorder = false; 
    public GameObject[] selectedorder;

    public int ordernumber = 0;

    public void Update()
    {
        if (allowcustomerorder == true)
        {
            assignorder();
        }
    }

    private void Assignorder()
    {
        if (player != null && ordernumber < ordersmax)
        {
            GameObject[] selectedOrder = GenerateOrder();


            if (selectedOrder.Length == 0)
            {
                Debug.Log("Not enough components available.");
                return;
            }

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

    private GameObject[] GenerateOrder()
    {
        List<GameObject> availableComponents =
            new List<GameObject>(orderComponents);

        if (availableComponents.Count < componentnumer)
        {
            return new GameObject[0];
        }

        GameObject[] order = new GameObject[componentnumer];

        for (int i = 0; i < componentnumer; i++)
        {
            int randomIndex = Random.Range(0, availableComponents.Count);

            order[i] = availableComponents[randomIndex];

            availableComponents.RemoveAt(randomIndex);
        }

        return order;
    }
}
