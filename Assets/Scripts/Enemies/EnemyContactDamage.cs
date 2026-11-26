
using UnityEngine;

public class EnemyContactDamage : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float damage = 10f;
    [SerializeField] private float damageCooldown = 1.5f;

    [Header("Attack Area")]
    [SerializeField] private PolygonCollider2D attackPoint;

    private float nextDamageTime;
    private bool isDead;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (isDead)
            return;

        if (!other.transform.root.CompareTag("Player"))
            return;

        if (Time.time < nextDamageTime)
            return;

        HealthSystem playerHealth = other.GetComponentInParent<HealthSystem>();

        if (playerHealth == null || playerHealth.IsDead)
            return;
        //Causa dano no inimigo
        playerHealth.TakeDamage(damage);
        nextDamageTime = Time.time + damageCooldown;
    }

    public void SetAttackDirection(Vector2 direction)
    {
        if (attackPoint == null || direction.sqrMagnitude < 0.001f)
            return;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        float snappedAngle = Mathf.Round(angle / 45f) * 45f;

        attackPoint.transform.localRotation = Quaternion.Euler(0f, 0f, snappedAngle);
    }

    public void SetDead()
    {
        isDead = true;
    }
}
