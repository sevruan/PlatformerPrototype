using UnityEngine;

public class Coin : MonoBehaviour
{
    public int value = 1;
    public ParticleSystem collectEffect;
    public AudioClip collectSound;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        Wallet wallet = other.GetComponent<Wallet>();

        if (wallet != null)
            wallet.AddCoins(value);

        if (collectEffect != null)
            Instantiate(collectEffect, transform.position, Quaternion.identity);

        if (collectSound != null)
            AudioSource.PlayClipAtPoint(collectSound, transform.position);

        Destroy(gameObject);
    }
}
