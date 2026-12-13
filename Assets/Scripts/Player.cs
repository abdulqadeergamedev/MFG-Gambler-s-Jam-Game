using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private float moveSpeed = 6;
    [SerializeField] private float maxHealth = 100;

    [Header("Visuals")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite leftSprite;
    [SerializeField] private Sprite rightSprite;
    [SerializeField] private Sprite backSprite;

    [Header("Item")]
    [SerializeField] private Transform itemHolder;
    public ItemSO HoldingItem;
    
    public UnityEvent OnDeath;
    
    private float _currentHealth;
    private bool _isDead;
    
    private Rigidbody2D _rigidbody;
    private Vector2 _moveInput;
    private IInteractable nearbyInteractable;
    
    private void Awake()
    {
        _currentHealth = maxHealth;
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        _moveInput = ReadInput();
        UpdateSpriteDirection();

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame && nearbyInteractable != null)
        {
            nearbyInteractable.Interact(this);
        }
    }

    private void FixedUpdate()
    {
        if (_isDead || _rigidbody == null) return;

        _rigidbody.MovePosition(_rigidbody.position + _moveInput * (moveSpeed * Time.fixedDeltaTime));
    }

    private void UpdateSpriteDirection()
    {
        if (spriteRenderer == null || _moveInput == Vector2.zero) return;

        if (_moveInput.x < 0 && leftSprite != null)
        {
            spriteRenderer.sprite = leftSprite;
            if (itemHolder != null) itemHolder.gameObject.SetActive(true);
        }
        else if (_moveInput.x > 0 && rightSprite != null)
        {
            spriteRenderer.sprite = rightSprite;
            if (itemHolder != null) itemHolder.gameObject.SetActive(true);
        }
        else if (_moveInput.y > 0 && backSprite != null)
        {
            spriteRenderer.sprite = backSprite;
            if (itemHolder != null) itemHolder.gameObject.SetActive(false);
        }    
        else if (_moveInput.y < 0 && leftSprite != null)
        {
            spriteRenderer.sprite = leftSprite;
            if (itemHolder != null) itemHolder.gameObject.SetActive(true);
        }
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out IInteractable interactable))
        {
            nearbyInteractable = interactable;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out IInteractable interactable))
        {
            if (nearbyInteractable == interactable)
            {
                nearbyInteractable = null;
            }
        }
    }

    public bool Pickup(ItemSO item)
    {
        if (HoldingItem != null || item == null) return false;

        HoldingItem = item;

        GameObject spawnedItem = Instantiate(item.Prefab, itemHolder, false);
        spawnedItem.transform.localPosition = Vector3.zero;

        return true;
    }

    public bool Drop(Workstation station, out ItemSO item)
    {
        item = null;

        if (station.CurrentItem != null || HoldingItem == null) return false;

        item = HoldingItem;
        if (itemHolder.childCount > 0) Destroy(itemHolder.GetChild(0).gameObject);
        HoldingItem = null;
        
        return true;
    }

    public bool Drop(out ItemSO item)
    {
        item = null;

        if (HoldingItem == null) return false;

        item = HoldingItem;
        if (itemHolder.childCount > 0) Destroy(itemHolder.GetChild(0).gameObject);
        HoldingItem = null;

        return true;
    }

    private Vector2 ReadInput()
    {
        if (_isDead) return Vector2.zero;

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)  return Vector2.zero;

        // player controls (wasd or arrow keys)
        float x = 
            (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? -1f : 0f) +
            (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f :0f);
        float y = 
            (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? -1f : 0f) + 
            (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1f : 0f);
        
        return new Vector2(x, y).normalized;
    }
    
    public void TakeDamage(float damage)
    {
        _currentHealth -= damage;

        if (_currentHealth <= 0)
        {
            OnDeath?.Invoke();
            _isDead = true;
        }
    }
}