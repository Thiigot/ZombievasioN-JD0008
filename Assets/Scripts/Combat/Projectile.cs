
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    private Rigidbody2D rb;

    private Vector2 direction;
    private float speed;
    private float damage;
    [SerializeField] private float lifeTime = 3f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(Vector2 shootDirection, float projectileSpeed, float projectileDamage)
    {
        direction = shootDirection.normalized;
        speed = projectileSpeed;
        damage = projectileDamage;

        rb.linearVelocity = direction * speed;

        // Rotaciona o projétil para acompanhar a direção
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Futuramente verificaremos se atingiu um inimigo
        // e aplicaremos o dano.

        if (collision.CompareTag("Enemy"))
        {
            //Detecta inimigo e causa dano
            EnemyHealth enemyHealth = collision.GetComponentInParent<EnemyHealth>();
            enemyHealth.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
