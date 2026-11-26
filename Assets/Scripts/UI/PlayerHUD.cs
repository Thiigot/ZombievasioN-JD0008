
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor.ShaderGraph;

public class PlayerHUD : MonoBehaviour
{
    [Header("Referências do jogador")]
    [SerializeField] private HealthSystem healthSystem;
    [SerializeField] private PlayerAmmo playerAmmo;

    [Header("Retrato")]
    [SerializeField] private Image portraitImage;
    [SerializeField] private Sprite portraitSprite;

    [Header("Interface de vida")]
    [SerializeField] private Slider healthBar;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private Image fill;
    public Gradient healthColor;

    [Header("Interface de munição")]
    [SerializeField] private TMP_Text ammoText;

    void OnEnable()
    {
        if (healthSystem != null)
            healthSystem.OnHealthChanged += UpdateHealthUI;

        if (playerAmmo != null)
            playerAmmo.OnAmmoChanged += UpdateAmmoUI;
    }

    void Start()
    {
        // Configura o retrato
        if (portraitImage != null)
            portraitImage.sprite = portraitSprite;

        // Atualiza a interface com os valores iniciais
        if (healthSystem != null)
        {
            UpdateHealthUI(
                healthSystem.CurrentHealth,
                healthSystem.MaxHealth
            );
        }

        if (playerAmmo != null)
        {
            UpdateAmmoUI(
                playerAmmo.CurrentAmmo,
                playerAmmo.ReserveAmmo
            );
        }
    }

    void OnDisable()
    {
        if (healthSystem != null)
            healthSystem.OnHealthChanged -= UpdateHealthUI;

        if (playerAmmo != null)
            playerAmmo.OnAmmoChanged -= UpdateAmmoUI;
    }

    // Atualiza a barra e o texto de vida
    void UpdateHealthUI(float currentHealth, float maxHealth)
    {
        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.SetValueWithoutNotify(currentHealth);
            fill.color = healthColor.Evaluate(healthBar.normalizedValue);
            healthText.color = healthColor.Evaluate(healthBar.normalizedValue);
        }

        //if (healthText != null)
        //{
        //    healthText.text =
        //        Mathf.CeilToInt(currentHealth) + " / " +
        //        Mathf.CeilToInt(maxHealth);
        //}
        
    }

    // Atualiza o texto de munição
    void UpdateAmmoUI(int currentAmmo, int reserveAmmo)
    {
        if (ammoText == null)
            return;
        string currentColor = currentAmmo <= 3 ? "#FF3333" : "#A3E635";
        string reserveColor = reserveAmmo <= 3 ? "#FF3333" : "#A1A1AA";

        ammoText.text =
            "Ammo: " +
            "<color=" + currentColor + ">" + currentAmmo + "</color>" +
            "/" +
            "<color=" + reserveColor + ">" + reserveAmmo + "</color>";


    }
}
