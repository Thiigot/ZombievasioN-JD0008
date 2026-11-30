
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private EnemyAnimator enemyAnimator;
    [SerializeField] private EnemyWakeUp enemyWakeUp;
    [SerializeField] private EnemyHealth enemyHealth;
    [SerializeField] private EnemyDropper enemyDropper;
    [SerializeField] private EnemyContactDamage enemyContactDamage;
    private GameManager gameManager;

    [Header("Movimentation")]
    [SerializeField] private float movementSpeed = 1.2f;
    [SerializeField] private float stopDistance = 1.2f;
    [SerializeField] private int points;

    [Header("Death")]
    [SerializeField] private float deathAnimationDuration = 1.5f;
    [SerializeField] private float destroyDelay = 2f;

    private Transform player;
    private Vector2 movementDirection;
    private Vector2 lastDirection = Vector2.down;
    private bool isMoving;
    private bool isDead;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (enemyAnimator == null)
            enemyAnimator = GetComponentInChildren<EnemyAnimator>();

        if (enemyWakeUp == null)
            enemyWakeUp = GetComponent<EnemyWakeUp>();

        if (enemyHealth == null)
            enemyHealth = GetComponent<EnemyHealth>();

        if (enemyDropper == null)
            enemyDropper = GetComponent<EnemyDropper>();

        if (enemyContactDamage == null)
            enemyContactDamage = GetComponent<EnemyContactDamage>();

        gameManager = FindFirstObjectByType<GameManager>();
    }

    private void Start()
    {
    GameObject playerObject =
        GameObject.FindGameObjectWithTag("Player");

    if (playerObject != null)
        player = playerObject.transform;

    enemyHealth.OnDeath += HandleDeath;
    enemyAnimator.SetMoving(false);
    }

    private void Update()
    {
    if (isDead)
        return;

    if (player == null)
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject == null)
            return;

        player = playerObject.transform;
    }

    if (!enemyWakeUp.IsAwake)
    {
        StopMovement();
        return;
    }

    UpdateMovement();
    }
    private void FixedUpdate()
    {
        if (isDead || !isMoving)
            return;

        Vector2 newPosition =
            rb.position +
            movementDirection * movementSpeed * Time.fixedDeltaTime;

        rb.MovePosition(newPosition);
    }

    #region MOVEMENT
    private void UpdateMovement()
    {
        Vector2 direction = (Vector2)(player.position - transform.position);

        float distanceToPlayer = direction.magnitude;

        //Atualiza a dire��o mesmo quando estiver parado
        if (direction.sqrMagnitude > 0.001f)
        {
            lastDirection = direction.normalized;

            enemyAnimator.SetDirection(lastDirection);
            enemyContactDamage.SetAttackDirection(lastDirection);
        }

        //Se estiver dentro da dist�ncia para de mover
        if (distanceToPlayer <= stopDistance)
        {
            StopMovement();
            return;
        }

        //Se estiver fora da dist�ncia volta a se mover
        movementDirection = direction.normalized;

        SetMoving(true);
    }

    //Inicia movimento
    private void SetMoving(bool value)
    {
        if (isMoving == value)
            return;

        isMoving = value;
        enemyAnimator.SetMoving(isMoving);
    }

    //Para movimento
    private void StopMovement()
    {
        movementDirection = Vector2.zero;
        SetMoving(false);
    }
    #endregion

    #region DEATH
    private void HandleDeath()
    {
        if (isDead)
            return;

        isDead = true;

        StopMovement();

        if (enemyDropper != null)
            enemyDropper.TryDrop();

        gameManager.kills++;
        gameManager.points += points;

        enemyContactDamage.SetDead();

        rb.simulated = false;

        enemyAnimator.SetDead();

        Debug.Log($"{name}: morreu!");

        StartCoroutine(DestroyAfterDeath());
    }

    private IEnumerator DestroyAfterDeath()
    {
        yield return new WaitForSeconds(deathAnimationDuration);

        yield return new WaitForSeconds(destroyDelay);

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (enemyHealth != null)
            enemyHealth.OnDeath -= HandleDeath;
    }
    #endregion
}
