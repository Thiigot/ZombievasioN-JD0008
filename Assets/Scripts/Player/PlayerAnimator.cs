
using System;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private AimController aimController;
    [SerializeField] private GameManager gameManager;
    public event Action OnDeathAnimationFinished;

    public bool IsShooting { get; private set; }
    public bool IsShootAnimationPlaying { get; private set; }
    public bool IsDeathAnimationPlaying { get; private set; }

    private Animator animator;

    void Awake()
    {
    animator = GetComponent<Animator>();

    if (playerController == null)
        playerController = GetComponent<PlayerController>();

    if (aimController == null)
        aimController = GetComponent<AimController>();

    if (gameManager == null)
        gameManager = FindFirstObjectByType<GameManager>();
    }

    void Update()
    {
        if (IsDeathAnimationPlaying)
            return;
        if (gameManager.IsPaused)
            return;
        UpdateMovementParameters();
        UpdateAimParameters();
    }

    #region MOVEMENT
    void UpdateMovementParameters()
    {
        if (playerController == null)
            return;

        Vector2 movement = playerController.MovementDirection;

        animator.SetFloat("MoveX", movement.x);
        animator.SetFloat("MoveY", movement.y);

        animator.SetBool("IsMoving", movement != Vector2.zero);
    }
    #endregion

    #region DIRECTION/SHOOT
    void UpdateAimParameters()
    {
        if (aimController == null)
            return;

        Vector2 aim = aimController.AimDirection;

        animator.SetFloat("AimX", aim.x);
        animator.SetFloat("AimY", aim.y);
    }

    public void SetShooting(bool shooting)
    {
        if (IsDeathAnimationPlaying)
            return;

        IsShooting = shooting;
        IsShootAnimationPlaying = shooting;

        animator.SetBool("IsShooting", shooting);
    }
    
    public void OnShootAnimationFinished()
    {
        IsShootAnimationPlaying = false;
    }
    #endregion

    #region DEATH
    public void PlayDeath()
    {
        if (IsDeathAnimationPlaying)
            return;

        IsDeathAnimationPlaying = true;

        IsShooting = false;
        IsShootAnimationPlaying = false;

        animator.SetBool("IsMoving", false);
        animator.SetBool("IsShooting", false);

        // Ativa o estado de morte.
        animator.SetBool("IsDead", true);
    }
    //Toca no final da anima��o de morte
    public void AnimationDeathFinished()
    {
        OnDeathAnimationFinished?.Invoke();
    }
    #endregion
}
