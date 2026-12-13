using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CurrencyManager: MonoBehaviour
{
    public UnityEvent OnCurrencyChanged;

    public int Currency { get; private set; }

    public void AddCurrency(int amount)
    {
        Currency += amount;
        OnCurrencyChanged.Invoke();
    }
}
