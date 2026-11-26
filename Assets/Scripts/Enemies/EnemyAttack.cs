
using UnityEngine;
using System.Collections.Generic;

public class EnemyAttack : MonoBehaviour
{
    [Header("Configurações")]
    [SerializeField] private float damage = 10f;

    [Header("Hitbox")]
    [SerializeField] private PolygonCollider2D attackHitbox;

    [Header("Detecção")]
    [SerializeField] private LayerMask playerLayer;

    private Transform player;
    private Vector2 currentDirection = Vector2.down;

    private readonly List<Collider2D> hitResults = new();

    private ContactFilter2D contactFilter;

    private void Awake()
    {
        if (attackHitbox == null)
            attackHitbox = GetComponentInChildren<PolygonCollider2D>();

        contactFilter = new ContactFilter2D();
        contactFilter.SetLayerMask(playerLayer);
        contactFilter.useTriggers = true;
    }

    private void Start()
    {
        FindPlayer();
    }

    private void FindPlayer()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject == null)
        {
            Debug.LogError($"{name}: Player não encontrado!");
            return;
        }

        player = playerObject.transform;
    }

    public void SetAttackDirection(Vector2 direction)
    {
        if (direction.sqrMagnitude < 0.001f)
            return;

        currentDirection = direction.normalized;

        float angle = Mathf.Atan2(
            currentDirection.y,
            currentDirection.x
        ) * Mathf.Rad2Deg;

        float snappedAngle = Mathf.Round(angle / 45f) * 45f;

        attackHitbox.transform.localRotation =
            Quaternion.Euler(0f, 0f, snappedAngle);
    }

    public bool IsPlayerInAttackRange()
    {
        if (attackHitbox == null || player == null)
            return false;

        hitResults.Clear();

        Physics2D.SyncTransforms();

        Physics2D.OverlapCollider(
            attackHitbox,
            contactFilter,
            hitResults
        );

        foreach (Collider2D hit in hitResults)
        {
            if (hit.CompareTag("Player") ||
                hit.transform.root.CompareTag("Player"))
            {
                return true;
            }
        }

        return false;
    }

    public void ApplyDamage()
    {
        if (player == null)
            return;

        if (!IsPlayerInAttackRange())
        {
            Debug.Log($"{name}: Player escapou do ataque!");
            return;
        }

        HealthSystem playerHealth =
            player.GetComponent<HealthSystem>();

        if (playerHealth == null || playerHealth.IsDead)
            return;

        playerHealth.TakeDamage(damage);

        Debug.Log($"{name}: acertou o Player! Dano: {damage}");
    }
}
