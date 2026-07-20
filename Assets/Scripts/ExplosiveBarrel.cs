using UnityEngine;

public class ExplosiveBarrel : MonoBehaviour
{
    public float minImpactForce = 5f;
    public float explosionRadius = 3f;
    public int explosionDamage = 9999;
    public AudioClip explosionSound;
    public LayerMask damageLayer;

    private bool exploded;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (exploded) return;
        if (collision.relativeVelocity.magnitude >= minImpactForce)
            Explode();
    }

    void Explode()
    {
        exploded = true;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius, damageLayer);
        foreach (Collider2D hit in hits)
        {
            PlayerController player = hit.GetComponent<PlayerController>();
            if (player != null)
                player.TakeDamage(explosionDamage);
        }

        if (explosionSound != null)
            AudioSource.PlayClipAtPoint(explosionSound, transform.position);

        Destroy(gameObject, 0.1f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.3f, 0f, 0.4f);
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}