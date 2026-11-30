
using UnityEngine;
using System;

public class HealthSystem : MonoBehaviour
{
    [Header("Configurações de vida")]
    [SerializeField] private float maxHealth = 100f;

    [SerializeField] GameManager gameManager;
    public float CurrentHealth { get; private set; }
    public float MaxHealth => maxHealth;

    public bool IsDead => CurrentHealth <= 0f;

    //Eventos para comunicar alterações à interface
    public event Action<float, float> OnHealthChanged;
    public event Action OnDeath;

    void Awake()
    {
        CurrentHealth = maxHealth;
    }

    #region HP
    //Receber dano
    public void TakeDamage(float damage)
    {
        if (IsDead || damage <= 0f || gameManager.hasWon)
            return;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - damage);

        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

        if (IsDead)
        {
            OnDeath?.Invoke();
        }
    }

    //Recuperar vida
    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f || gameManager.hasWon)
            return;

        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);

        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    //Definir vida máxima
    public void SetMaxHealth(float newMaxHealth, bool refillHealth = true)
    {
        maxHealth = Mathf.Max(1f, newMaxHealth);

        if (refillHealth)
            CurrentHealth = maxHealth;
        else
            CurrentHealth = Mathf.Min(CurrentHealth, maxHealth);

        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }
    #endregion
}
