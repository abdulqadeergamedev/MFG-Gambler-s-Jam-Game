using UnityEngine;

public class Ysort : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }
    void LateUpdate()
    {
        if (spriteRenderer == null) return;
        spriteRenderer.sortingOrder = -(int)(transform.position.y * 100);
    }
}
