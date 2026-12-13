using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CurrencyUI : MonoBehaviour
{
    private TMP_Text currencyText;
    
    private void Awake()
    {
        currencyText = GetComponent<TMP_Text>();
    }
    
    public void UpdateCurrency(CurrencyManager currencyManager)
    {
        currencyText.text = $"Gold Coins: {currencyManager.Currency}";
    }
}
