
using UnityEngine;

public class DropPickup : MonoBehaviour
{
    public enum DropType
    {
        Ammo,
        Health
    }

    [Header("Drop Type")]
    [SerializeField] private DropType dropType;

    [Header("Amount")]
    [SerializeField] private int amount = 25;

    private bool collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
            return;

        HealthSystem health = other.GetComponentInParent<HealthSystem>();

        PlayerAmmo ammo = other.GetComponentInParent<PlayerAmmo>();

        if (health == null || ammo == null)
            return;

        switch (dropType)
        {
            case DropType.Ammo:
                ammo.AddReserveAmmo(amount);
                break;

            case DropType.Health:
                if (health.CurrentHealth < health.MaxHealth)
                {
                    health.Heal(amount);
                }
                break;
        }

        collected = true;

        Destroy(gameObject);
    }
}
