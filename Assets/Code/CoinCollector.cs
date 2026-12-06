using TMPro;
using UnityEngine;

public class CoinCollector : MonoBehaviour
{
    [SerializeField] private TMP_Text coinText;
    [SerializeField]  private AudioClip pickupSound;

    private AudioSource audioSource;
    private int coins;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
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