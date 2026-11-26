
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private AimController aimController;
    public bool IsShooting { get; private set; }
    public bool IsShootAnimationPlaying { get; private set; }

    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        UpdateMovementParameters();
        UpdateAimParameters();
    }

    void UpdateMovementParameters()
    {
        //ATUALIZA PARAMETROS DE ANIMAÇÃO DE MOVIMENTO
        if (playerController == null)
            return;

        Vector2 movement =
            playerController.MovementDirection;

        animator.SetFloat("MoveX", movement.x);
        animator.SetFloat("MoveY", movement.y);

        animator.SetBool(
            "IsMoving",
            movement != Vector2.zero
        );
    }

    void UpdateAimParameters()
    {
        //ATUALIZA PARAMETROS DE ANIMAÇÃO DE MIRA
        if (aimController == null)
            return;

        Vector2 aim =
            aimController.AimDirection;

        animator.SetFloat("AimX", aim.x);
        animator.SetFloat("AimY", aim.y);
    }

    // Chamado pelo sistema de armas
    public void SetShooting(bool shooting)
    {
        IsShooting = shooting;
        IsShootAnimationPlaying = shooting;
        animator.SetBool("IsShooting", shooting);
    }

    public void OnShootAnimationFinished()
    {
        IsShootAnimationPlaying = false;
    }
}
