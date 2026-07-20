using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    [Header("Движение")]
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;

    [Header("Урон")]
    public int damagePerHit = 20;
    public float damageCooldown = 1f;

    private Transform target;
    private float cooldownTimer = 0f;

    void Start()
    {
        if (pointA == null || pointB == null)
        {
            enabled = false;
            return;
        }

        target = pointB;
    }

    void Update()
    {
        if (pointA == null || pointB == null) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target.position) < 0.05f)
            target = (target == pointA) ? pointB : pointA;

        if (cooldownTimer > 0)
            cooldownTimer -= Time.deltaTime;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        DamagePlayer(other.gameObject);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        DamagePlayer(collision.gameObject);
    }

    void DamagePlayer(GameObject obj)
    {
        if (cooldownTimer > 0) return;
        if (!obj.CompareTag("Player")) return;

        PlayerController player = obj.GetComponent<PlayerController>();
        if (player == null) return;

        player.TakeDamage(damagePerHit);
        cooldownTimer = damageCooldown;
    }
}
