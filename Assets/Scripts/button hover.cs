using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    public float hoverScale = 1.15f;
    public float speed = 12f;
    private Vector3 targetScale;

    void Start()
    {
        targetScale = Vector3.one;
    }

    void Update()
    {
        // animate to target size
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * speed);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = Vector3.one * hoverScale; // Zoom in on hover
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = Vector3.one; // Return to normal
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        transform.localScale = Vector3.one * 0.9f; // squish when clicked !!
    }
}