// guys im going crazy there are so many bugs and little user interaction things that need fixing help

using UnityEngine;
using TMPro;

public class interactionprompt : MonoBehaviour
{
    [SerializeField] private GameObject promptCanvas;
    [SerializeField] private TMP_Text promptText;

    private IInteractable _interactable;
    private Player _nearbyPlayer;

    private void Awake()
    {
        _interactable = GetComponent<IInteractable>();
        if (promptCanvas != null)
            promptCanvas.SetActive(false);
    }

    private void Update()
    {
        if (_nearbyPlayer != null && _interactable != null && promptText != null)
        {
            promptText.text = _interactable.GetInteractPrompt(_nearbyPlayer);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            _nearbyPlayer = player;
            if (promptCanvas != null)
                promptCanvas.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<Player>() != null)
        {
            _nearbyPlayer = null;
            if (promptCanvas != null)
                promptCanvas.SetActive(false);
        }
    }
}