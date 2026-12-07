using UnityEngine;

public class RavenBirds : MonoBehaviour
{
    public float flyingHeight = 0.15f;
    public Transform player;
    public Transform enemy;
    public float flySpeed = 3f;
    public float stopDistance = 0.5f;

    [Header("Attack")]
    public float damage = 5f;
    public float attackRange = 0.8f;     
    public float attackCooldown = 1.5f; 

    private bool shouldFollow = false;
    private PlayerHealth playerHealth;
    private float nextAttackTime;

    public void StartFollowing(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player = other.transform;
            playerHealth = other.GetComponentInParent<PlayerHealth>();
            shouldFollow = true;

            nextAttackTime = Time.time + attackCooldown;
        }
    }

    private void TryAttack()
    {
        if (playerHealth == null || Spells.inPauseMenu) return;
        if (Time.time < nextAttackTime) return;

        Vector3 offset = player.position - transform.position;
        offset.y = 0f;

        if (offset.sqrMagnitude <= attackRange * attackRange)
        {
            playerHealth.TakeDamage(damage);
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    void Update()
    {
        if(enemy == null)
        {
            Destroy(gameObject);
            return;
        }
        if (!shouldFollow || player == null)
            return;

        TryAttack();

        Vector3 targetPosition = player.position;
        targetPosition.y = flyingHeight;

        Vector3 direction = targetPosition - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            direction.Normalize();

            Vector3 finalPosition =
                targetPosition - direction * stopDistance;

            transform.position = Vector3.MoveTowards(
                transform.position,
                finalPosition,
                flySpeed * Time.deltaTime
            );

            Quaternion targetRotation =
                Quaternion.LookRotation(direction) *
                Quaternion.Euler(0f, -90f, 0f);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                5f * Time.deltaTime
            );
        }
    }
}
