
using UnityEngine;
using System.Collections;
using System.IO;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyController : MonoBehaviour
{
    /*     
     ESTE PROGRAMA TEM COMO FUNÇÃO DEFINIR O COMPORTAMENTO DO INIMIGO
     */


    [Header("Referências")]
    private Transform player;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private EnemyAnimator enemyAnimator;
    [SerializeField] private EnemyWakeUp enemyWakeUp;
    [SerializeField] private EnemyAttack enemyAttack;
    [SerializeField] private EnemyHealth enemyHealth;

    [Header("Movimentação")]
    [SerializeField] private float movementSpeed = 1.2f;

    [Header("Ataque")]
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private float attackAnimationDuration = 1.2f;

    private bool attackDamageApplied;

    [Header("Morte")]
    [SerializeField] private float deathAnimationDuration = 1.5f;
    [SerializeField] private float destroyDelay = 2f;

    private Vector2 movementDirection;
    private Vector2 lastDirection = Vector2.down;

    private bool isMoving;
    private bool isAttacking;
    private bool isDead;

    private float nextAttackTime;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (enemyAnimator == null)
            enemyAnimator = GetComponentInChildren<EnemyAnimator>();

        if (enemyWakeUp == null)
            enemyWakeUp = GetComponent<EnemyWakeUp>();

        if (enemyAttack == null)
            enemyAttack = GetComponent<EnemyAttack>();

        if (enemyHealth == null)
            enemyHealth = GetComponent<EnemyHealth>();
    }

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        player = playerObject.transform;

        enemyAnimator.SetMoving(false);
        enemyAnimator.SetAttacking(false);
        enemyAnimator.SetDirection(lastDirection);

        enemyAnimator.OnAttackHit += HandleAttackHit;
        enemyAnimator.OnAttackFinished += HandleAttackFinished;

        enemyHealth.OnDeath += HandleDeath;
    }

    private void Update()
    {
        if (isDead || player == null)
            return;

        if (!enemyWakeUp.IsAwake)
            return;

        if (isAttacking)
            return;

        UpdateMovementAndAttack();
    }

    private void UpdateMovementAndAttack()
    {
        Vector2 direction = (Vector2)(player.position - transform.position);

        // Mantém direção que estava caso pare
        if (direction.sqrMagnitude > 0.001f)
        {
            lastDirection = direction.normalized;

            enemyAnimator.SetDirection(lastDirection);

            enemyAttack.SetAttackDirection(lastDirection);
        }

        // Jogador dentro do alcance de ataque.
        if (enemyAttack.IsPlayerInAttackRange())
        {
            StopMovement();

            if (Time.time >= nextAttackTime)
                StartAttack();

            return;
        }

        // Jogador fora do alcance
        movementDirection = direction.normalized;
        SetMoving(true);
    }

    private void FixedUpdate()
    {
        if (isDead || !isMoving || isAttacking)
            return;

        // Movimentação do inimigo
        Vector2 newPosition = rb.position + movementDirection * movementSpeed * Time.fixedDeltaTime;
        rb.MovePosition(newPosition);
    }

    private void StartAttack()
    {
        if (isAttacking || isDead)
            return;

        isAttacking = true;
        attackDamageApplied = false;

        StopMovement();

        nextAttackTime = Time.time + attackCooldown;

        enemyAnimator.SetDirection(lastDirection);

        enemyAttack.SetAttackDirection(lastDirection);

        enemyAnimator.SetAttacking(true);
    }

    private void HandleAttackHit()
    {
        if (isDead || !isAttacking || attackDamageApplied)
            return;

        attackDamageApplied = true;

        enemyAttack.ApplyDamage();
    }

    private void HandleAttackFinished()
    {
        if (!isAttacking || isDead)
            return;

        isAttacking = false;

        enemyAnimator.SetAttacking(false);
    }

    private void HandleDeath()
    {
        if (isDead)
            return;

        isDead = true;

        StopAllCoroutines();

        movementDirection = Vector2.zero;
        isMoving = false;
        isAttacking = false;

        if (rb != null)
            rb.simulated = false;

        enemyAnimator.SetDead();

        StartCoroutine(DestroyAfterDeath());
    }

    private IEnumerator DestroyAfterDeath()
    {
        yield return new WaitForSeconds(deathAnimationDuration);

        yield return new WaitForSeconds(destroyDelay);

        Destroy(gameObject);
    }


    private void SetMoving(bool moving)
    {
        isMoving = moving;
        enemyAnimator.SetMoving(moving);
    }

    private void StopMovement()
    {
        movementDirection = Vector2.zero;
        SetMoving(false);
    }

    private void OnDestroy()
    {
        if (enemyAnimator != null)
        {
            enemyAnimator.OnAttackHit -= HandleAttackHit;
            enemyAnimator.OnAttackFinished -= HandleAttackFinished;
        }

        if (enemyHealth != null)
            enemyHealth.OnDeath -= HandleDeath;
    }
}
