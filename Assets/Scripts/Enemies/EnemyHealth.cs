
using UnityEngine;
using System;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] private float maxHealth = 50f;

    [Header("Efeito de dano")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float blinkDuration = 0.1f;
    [SerializeField] private int blinkCount = 3;

    private Collider2D[] colliders;
    private Coroutine blinkCoroutine;

    public float CurrentHealth { get; private set; }
    public float MaxHealth => maxHealth;
    public bool IsDead { get; private set; }

    public event Action OnDeath;

    private void Awake()
    {
        CurrentHealth = maxHealth;

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        colliders = GetComponentsInChildren<Collider2D>();
    }

    public void TakeDamage(float damage)
    {
        if (IsDead || damage <= 0f)
            return;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - damage);

        Debug.Log($"{name} recebeu {damage} de dano. Vida: {CurrentHealth}/{maxHealth}");

        if (CurrentHealth <= 0f)
        {
            Die();
            return;
        }

        if (blinkCoroutine != null)
            StopCoroutine(blinkCoroutine);

        if (spriteRenderer != null)
            blinkCoroutine = StartCoroutine(BlinkEffect());
    }

    private IEnumerator BlinkEffect()
    {
        for (int i = 0; i < blinkCount; i++)
        {
            spriteRenderer.enabled = false;
            yield return new WaitForSeconds(blinkDuration);

            spriteRenderer.enabled = true;
            yield return new WaitForSeconds(blinkDuration);
        }

        spriteRenderer.enabled = true;
        blinkCoroutine = null;
    }

    private void Die()
    {
        if (IsDead)
            return;

        IsDead = true;

        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;
        }

        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        // Desativa imediatamente todas as colisões do zumbi.
        foreach (Collider2D col in colliders)
        {
            col.enabled = false;
        }

        Debug.Log($"{name}: morreu! Colisões desativadas.");

        OnDeath?.Invoke();
    }
}
