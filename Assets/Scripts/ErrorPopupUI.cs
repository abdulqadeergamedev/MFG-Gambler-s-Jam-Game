using System.Collections;
using TMPro;
using UnityEngine;

public class ErrorPopupUI : MonoBehaviour
{
    [SerializeField] private TMP_Text errorText;
    [SerializeField] private float displayDuration = 1.5f;

    private Coroutine _hideRoutine;

    public void ShowMessage(string message)
    {
        if (errorText == null) return;

        errorText.text = message;
        errorText.gameObject.SetActive(true);

        if (_hideRoutine != null) StopCoroutine(_hideRoutine);
        _hideRoutine = StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(displayDuration);
        errorText.gameObject.SetActive(false);
    }
}