
using UnityEngine;

public class AimController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private GameManager gameManager;

    public Vector2 AimDirection { get; private set; } = Vector2.down;
    void Awake()
    {
    if (mainCamera == null)
        mainCamera = Camera.main;

    if (gameManager == null)
        gameManager = FindFirstObjectByType<GameManager>();
    }
    void Update()
    {
        if (gameManager.IsPaused)
            return;
        UpdateAimDirection();
    }

    void UpdateAimDirection()
    {
        if (mainCamera == null)
            return;

        //Cria um raio a partir da posi��o do mouse
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        //Plano XY na altura do jogador
        Plane playerPlane = new Plane(
            Vector3.forward,
            new Vector3(0f, 0f, transform.position.z)
        );

        //Verifica a interse��o do raio com o plano
        if (playerPlane.Raycast(ray, out float distance))
        {
            Vector3 mouseWorldPosition = ray.GetPoint(distance);

            Vector2 direction =
                (Vector2)(mouseWorldPosition - transform.position);

            //Atualiza a mira apenas se houver uma dire��o v�lida
            if (direction.sqrMagnitude > 0.001f)
            {
                AimDirection = direction.normalized;
            }
        }
    }
}
