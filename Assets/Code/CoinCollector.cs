using TMPro;
using UnityEngine;

public class CoinCollector : MonoBehaviour
{
    [SerializeField] private TMP_Text coinText;
    [SerializeField]  private AudioClip pickupSound;

    private AudioSource audioSource;
    private int coins;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        coinText = FindAnyObjectByType<TMP_Text>();
        UpdateDisplay();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Coin"))
            return;

        other.gameObject.SetActive(false);
        Destroy(other.gameObject);

        coins++;
        UpdateDisplay();

        if (pickupSound != null)
            audioSource.PlayOneShot(pickupSound);
    }

    private void UpdateDisplay()
    {
        coinText.text = $"Coins: {coins}";
    }
}