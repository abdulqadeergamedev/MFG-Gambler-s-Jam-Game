using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class KABOOMMM : MonoBehaviour
{
    public static KABOOMMM Instance { get; private set; }

    [Header("Ultimate Potion Config")]
    [SerializeField] private ItemSO ultimatePotion;

    [Header("Player & Scene Config")]
    [SerializeField] private MonoBehaviour playerMovementScript; 
    [SerializeField] private string mainMenuSceneName = "menu"; 

    [Header("UI References")]
    [SerializeField] private TMP_Text countdownText;
    [SerializeField] private Image explosionFlashImage;
    [SerializeField] private GameObject boomEndPanel;

    [Header("Explosion Targets")]
    [SerializeField] private Transform[] objectsToBlowUp; 
    [SerializeField] private GameObject explosionParticlePrefab; // kaboom particles !!!!

    [Header("Audio")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip endMusicClip;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip beepClip;
    [SerializeField] private AudioClip explosionClip;

    private bool _triggered = false;

    private void Awake()
    {
        Instance = this;
    }

    public void CheckPickedUpItem(ItemSO pickedUpItem)
    {
        if (_triggered || pickedUpItem == null) return;

        if (pickedUpItem == ultimatePotion)
        {
            _triggered = true;

            if (musicSource != null)
                musicSource.Stop();

            // ahahah no more movement
            if (playerMovementScript != null)
            {
                playerMovementScript.enabled = false;
                Rigidbody2D playerRb = playerMovementScript.GetComponent<Rigidbody2D>();
                if (playerRb != null) playerRb.linearVelocity = Vector2.zero;
            }

            StartCoroutine(CountdownAndExplodeRoutine());
        }
    }

    private IEnumerator CountdownAndExplodeRoutine()
    {
        if (countdownText != null)
            countdownText.gameObject.SetActive(true);

        // 3... 2... 1... kaboom kablow rest in peace my granny
        for (int i = 3; i >= 1; i--)
        {
            if (countdownText != null)
            {
                countdownText.text = i.ToString();
                countdownText.transform.localScale = Vector3.one * 1.4f;
            }

            if (sfxSource != null && beepClip != null)
                sfxSource.PlayOneShot(beepClip);

            float elapsed = 0f;
            while (elapsed < 1f)
            {
                elapsed += Time.deltaTime;
                if (countdownText != null)
                    countdownText.transform.localScale = Vector3.Lerp(Vector3.one * 1.4f, Vector3.one, elapsed);

                ShakeCamera(0.08f * (4 - i));
                yield return null;
            }
        }

        if (countdownText != null)
            countdownText.gameObject.SetActive(false);

        TriggerExplosion();
    }

    private void TriggerExplosion()
    {
        if (sfxSource != null && explosionClip != null)
            sfxSource.PlayOneShot(explosionClip);

        if (musicSource != null && endMusicClip != null)
        {
            musicSource.clip = endMusicClip;
            musicSource.loop = true;
            musicSource.Play();
        }

        if (explosionParticlePrefab != null)
            Instantiate(explosionParticlePrefab, Vector3.zero, Quaternion.identity);

        foreach (Transform obj in objectsToBlowUp)
        {
            if (obj == null) continue;

            Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
            if (rb == null) rb = obj.gameObject.AddComponent<Rigidbody2D>();

            rb.gravityScale = 1.5f;
            Vector2 randomDir = (Random.insideUnitCircle + Vector2.up).normalized;
            rb.AddForce(randomDir * Random.Range(12f, 22f), ForceMode2D.Impulse);
            rb.AddTorque(Random.Range(-360f, 360f));
        }

        StartCoroutine(FlashAndShowEndRoutine());
    }

    private IEnumerator FlashAndShowEndRoutine()
    {
        if (explosionFlashImage != null)
        {
            Color c = explosionFlashImage.color;
            c.a = 1f;
            explosionFlashImage.color = c;

            float t = 0f;
            while (t < 1.2f)
            {
                t += Time.deltaTime;
                ShakeCamera(0.35f * (1f - t / 1.2f));
                c.a = Mathf.Lerp(1f, 0f, t / 1.2f);
                explosionFlashImage.color = c;
                yield return null;
            }
        }

        yield return new WaitForSeconds(0.5f);

        if (boomEndPanel != null)
            boomEndPanel.SetActive(true);
    }

    private void ShakeCamera(float intensity)
    {
        if (Camera.main == null) return;
        Vector3 offset = (Vector3)Random.insideUnitCircle * intensity;
        Camera.main.transform.localPosition = new Vector3(offset.x, offset.y, Camera.main.transform.localPosition.z);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}