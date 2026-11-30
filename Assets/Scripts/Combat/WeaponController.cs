
using UnityEngine;
using System.Collections;

public class WeaponController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerAmmo playerAmmo;
    [SerializeField] private AimController aimController;
    [SerializeField] private PlayerAnimator playerAnimator;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private GameManager gameManager;

    [Header("Weapon Settings")]
    [SerializeField] private float damage = 25f;
    [SerializeField] private float projectileSpeed = 15f;
    [SerializeField] private float fireRate = 0.6f;

    [Header("FirePoint Setting")]
    [SerializeField] private float firePointDistance = 0.6f;

    [Header("Reload")]
    [SerializeField] private float reloadTime = 2f;

    private float nextFireTime;
    private bool isReloading;
    private bool isFiring;
    void Awake()
    {
    if (playerAmmo == null)
        playerAmmo = GetComponent<PlayerAmmo>();

    if (aimController == null)
        aimController = GetComponent<AimController>();

    if (playerAnimator == null)
        playerAnimator = GetComponent<PlayerAnimator>();

    if (gameManager == null)
        gameManager = FindFirstObjectByType<GameManager>();
    }
    void Update()
    {
        if (gameManager.IsPaused)
            return;
        UpdateFirePoint();
        HandleInput();
    }


    #region INPUT
    //Controla os comandos do jogador
    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            StartReload();
        }

        if (isReloading)
        {
            StopFiringAnimation();
            return;
        }

        //Disparo autom�tico enquanto o bot�o estiver pressionado
        if (Input.GetMouseButton(0))
        {
            TryShoot();
        }
        else
        {
            StopFiringAnimation();
        }
    }
    #endregion

    #region ANIMATION AND POSITION
    //Atualiza a posi��o do ponto de disparo
    void UpdateFirePoint()
    {
        if (aimController == null || firePoint == null)
            return;

        Vector2 direction = aimController.AimDirection.normalized;

        Vector3 offset = new Vector3(
            direction.x * firePointDistance,
            direction.y * firePointDistance,
            0f
        );

        firePoint.position = transform.position + offset;
    }
    //Finaliza o estado de disparo
    void StopFiringAnimation()
    {
        if (!isFiring)
            return;

        if (playerAnimator != null)
        {
            playerAnimator.SetShooting(false);
        }

        isFiring = false;
    }
    #endregion 

    #region SHOOT
    //Verifica se o disparo pode acontecer
    void TryShoot()
    {
        if (playerAmmo == null ||
            aimController == null ||
            firePoint == null ||
            projectilePrefab == null)
        {
            return;
        }

        if (!playerAmmo.HasAmmo())
        {
            StopFiringAnimation();
            return;
        }

        if (Time.time < nextFireTime)
            return;

        Shoot();
    }

    //Executa o disparo
    void Shoot()
    {
        if (!playerAmmo.UseAmmo())
            return;

        Vector2 direction = aimController.AimDirection.normalized;

        //Calcula a rota��o do proj�til
        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;
        Quaternion projectileRotation = Quaternion.Euler(0f, 0f, angle);

        //Cria o proj�til
        GameObject projectile = Instantiate(
            projectilePrefab,
            firePoint.position,
            projectileRotation
        );

        //Inicializa o movimento e o dano
        Projectile projectileScript =
            projectile.GetComponent<Projectile>();

        if (projectileScript != null)
        {
            projectileScript.Initialize(
                direction,
                projectileSpeed,
                damage
            );
        }

        //CoolDown do disparo
        nextFireTime = Time.time + fireRate;

        //Ativa a anima��o apenas no in�cio da sequ�ncia de disparos
        if (!isFiring && playerAnimator != null)
        {
            playerAnimator.SetShooting(true);
        }

        isFiring = true;
    }
    #endregion

    #region RELOAD
    //Inicia a recarga
    void StartReload()
    {
        if (isReloading || playerAmmo == null)
            return;

        if (!playerAmmo.CanReload())
            return;

        StartCoroutine(ReloadCoroutine());
    }

    IEnumerator ReloadCoroutine()
    {
        isReloading = true;

        StopFiringAnimation();

        yield return new WaitForSeconds(reloadTime);

        playerAmmo.Reload();

        isReloading = false;
    }
    #endregion
}
