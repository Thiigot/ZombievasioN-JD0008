
using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 1.0f;

    private Rigidbody2D rb;
    private Vector2 movementDirection;
    private Vector2 lastDirection = Vector2.down;

    [Header("References")]
    [SerializeField] private PlayerAnimator playerAnimator;
    [SerializeField] private HealthSystem healthSystem;
    [SerializeField] private GameManager gameManager;

    private bool isDead;
    public Vector2 MovementDirection => movementDirection;
    public bool IsDead => isDead;

    private void Awake()
    {
    rb = GetComponent<Rigidbody2D>();

    if (playerAnimator == null)
        playerAnimator = GetComponent<PlayerAnimator>();

    if (healthSystem == null)
        healthSystem = GetComponent<HealthSystem>();

    if (gameManager == null)
        gameManager = FindFirstObjectByType<GameManager>();
    }

    #region DEATH MANAGEMENT
    private void OnEnable()
    {
        healthSystem.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        healthSystem.OnDeath -= HandleDeath;
    }
    private void HandleDeath()
    {
        if (isDead)
            return;

        isDead = true;

        //Interrompe qualquer movimenta��o
        movementDirection = Vector2.zero;

        //Interrompe completamente a f�sica do jogador
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.simulated = false;

        //Inicia a anima��o de morte
        playerAnimator.PlayDeath();
    }
    #endregion

    #region MOVEMENT
    private void Update()
    {
        if (isDead)
            return;
        if (gameManager.IsPaused)
            return;

        HandleMovement();
    }
    private void FixedUpdate()
    {
        if (isDead)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = movementDirection * speed;
    }

    private void HandleMovement()
    {
        if (playerAnimator.IsShooting ||
            playerAnimator.IsShootAnimationPlaying)
        {
            movementDirection = Vector2.zero;
            return;
        }

        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
            vertical = 1f;

        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
            vertical = -1f;

        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            horizontal = 1f;

        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            horizontal = -1f;

        movementDirection = new Vector2(horizontal, vertical).normalized;

        if (movementDirection != Vector2.zero)
            lastDirection = movementDirection;
    }
    #endregion
}
