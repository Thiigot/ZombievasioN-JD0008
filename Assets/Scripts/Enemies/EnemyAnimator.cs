
using UnityEngine;
using System;

public class EnemyAnimator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;

    public event Action OnWakeUpFinished;

    #region DIRECTION
    public void SetDirection(Vector2 direction)
    {
        if (direction.sqrMagnitude < 0.001f)
            return;

        direction.Normalize();

        direction.x = Mathf.Round(direction.x * Mathf.Sqrt(2f)) / Mathf.Sqrt(2f);
        direction.y = Mathf.Round(direction.y * Mathf.Sqrt(2f)) / Mathf.Sqrt(2f);

        animator.SetFloat("MoveX", direction.x);
        animator.SetFloat("MoveY", direction.y);
    }
    #endregion

    #region ANIMATIONS
    public void SetAwake(bool value)
    {
        animator.SetBool("IsAwake", value);
    }

    public void SetMoving(bool value)
    {
        animator.SetBool("IsMoving", value);
    }

    public void SetDead()
    {
        animator.SetBool("IsDead", true);
    }

    //Chamado pelo Animation Event do último frame do WakeUp
    public void AnimationWakeUpFinished()
    {
        OnWakeUpFinished?.Invoke();
    }
    #endregion
}
