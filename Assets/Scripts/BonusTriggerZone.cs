using UnityEngine;

public class BonusTriggerZone : MonoBehaviour
{
    public string playerTag = "Player";
    public int healPerSecond = 10;
    public string parameterName = "PlayerNear";

    private Animator animator;
    private PlayerController playerInZone;
    private float healTimer = 0;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInZone = other.GetComponent<PlayerController>();
            if (animator != null)
                animator.SetBool(parameterName, true);
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag(playerTag) && playerInZone != null)
        {
            healTimer += Time.deltaTime;
            if (healTimer >= 1f)
            {
                playerInZone.currentHP = Mathf.Min(playerInZone.currentHP + healPerSecond, playerInZone.maxHP);
                healTimer = 0;
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInZone = null;
            if (animator != null)
                animator.SetBool(parameterName, false);
            healTimer = 0;
        }
    }
}