using UnityEngine;
using UnityEngine.UI;             
using UnityEngine.SceneManagement; 
using System.Collections;
using TMPro;
using System.Collections.Generic;


public class PlayerController : MonoBehaviour
{
    

    public float speed = 1.0f;
    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 movementDirection;
    private Vector2 lastDirection = Vector2.down;

    [SerializeField] private PlayerAnimator playerAnimator;
    public Vector2 MovementDirection => movementDirection;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        HandleMovement();

        if (Input.GetKeyDown(KeyCode.K))
        {
            FindAnyObjectByType<HealthSystem>().TakeDamage(10f);
        }
    }

    void FixedUpdate()
    {
        if (movementDirection != Vector2.zero)
        {
            rb.MovePosition(rb.position + movementDirection * speed * Time.fixedDeltaTime);
        }
        else
        {
            // Impede que o jogador continue deslizando
            rb.linearVelocity = Vector2.zero;
        }
    }

    void HandleMovement()
    {
        //BLOQUEIA CASO ANIMAÇÃO DE ATIRAR NÃO TENHA FINALIZADO
        if (playerAnimator.IsShooting ||playerAnimator.IsShootAnimationPlaying)
        {
            movementDirection = Vector2.zero;
            return;
        }
        //MOVIMENTAÇÃO
        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.UpArrow) ||
            Input.GetKey(KeyCode.W))
        {
            vertical = 1f;
        }

        if (Input.GetKey(KeyCode.DownArrow) ||
            Input.GetKey(KeyCode.S))
        {
            vertical = -1f;
        }

        if (Input.GetKey(KeyCode.RightArrow) ||
            Input.GetKey(KeyCode.D))
        {
            horizontal = 1f;
        }

        if (Input.GetKey(KeyCode.LeftArrow) ||
            Input.GetKey(KeyCode.A))
        {
            horizontal = -1f;
        }

        movementDirection = new Vector2(horizontal, vertical).normalized;

        if (movementDirection != Vector2.zero)
        {
            lastDirection = movementDirection;
        }
    }
}