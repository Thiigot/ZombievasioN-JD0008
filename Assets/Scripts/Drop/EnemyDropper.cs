
using UnityEngine;

public class EnemyDropper : MonoBehaviour
{
    [Header("Drop Rate")]
    [Range(0f, 100f)]
    [SerializeField] private float dropChancePercent = 20f;

    [Header("Drop Prefabs")]
    [SerializeField] private GameObject ammoDropPrefab;
    [SerializeField] private GameObject healthDropPrefab;

    public void TryDrop()
    {
        //Verifica se os prefabs foram configurados
        if (ammoDropPrefab == null || healthDropPrefab == null)
        {
            return;
        }

        //Chance de Dropar
        if (dropChancePercent < 100f && Random.value >= dropChancePercent / 100f)
        {
            return;
        }

        //Escolhe aleatoriamente entre munição e vida
        GameObject selectedDrop = Random.value < 0.5f ? ammoDropPrefab : healthDropPrefab;

        Instantiate(
            selectedDrop,
            transform.position,
            Quaternion.identity
        );

    }
}
