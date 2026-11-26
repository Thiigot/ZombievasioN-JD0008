
using UnityEngine;
using System;

public class EnemyAnimator : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private Animator animator;

    // Eventos recebidos pelo EnemyController

    public event Action OnWakeUpFinished;
    public event Action OnAttackHit;
    public event Action OnAttackFinished;
    public event Action OnDeathFinished;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    public void SetDirection(Vector2 direction)
    {
        if (direction.sqrMagnitude < 0.001f)
            return;

        // Converte a direção para uma das 8 direções.
        Vector2 normalized = direction.normalized;

        float angle = Mathf.Atan2(normalized.y, normalized.x) * Mathf.Rad2Deg;
        float snappedAngle = Mathf.Round(angle / 45f) * 45f;

        float radians = snappedAngle * Mathf.Deg2Rad;

        float x = Mathf.Cos(radians);
        float y = Mathf.Sin(radians);

        animator.SetFloat("MoveX", x);
        animator.SetFloat("MoveY", y);
    }

    public void SetAwake(bool value)
    {
        animator.SetBool("IsAwake", value);
    }

    public void SetMoving(bool value)
    {
        animator.SetBool("IsMoving", value);
    }

    public void SetAttacking(bool value)
    {
        animator.SetBool("IsAttacking", value);
    }

    public void SetDead()
    {
        animator.SetBool("IsDead", true);
    }

    // Animation Events
    public void AnimationWakeUpFinished()
    {
        OnWakeUpFinished?.Invoke();
    }

    public void AnimationAttackHit()
    {
        OnAttackHit?.Invoke();
    }

    public void AnimationAttackFinished()
    {
        OnAttackFinished?.Invoke();
    }

    public void AnimationDeathFinished()
    {
        OnDeathFinished?.Invoke();
    }
}
