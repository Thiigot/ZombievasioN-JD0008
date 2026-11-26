
using UnityEngine;
using System;
using System.Collections;

public class EnemyWakeUp : MonoBehaviour
{
    [Header("Referências")]
    private Transform player;
    [SerializeField] private EnemyAnimator enemyAnimator;

    [Header("Configurações")]
    [SerializeField] private float wakeUpDistance = 6f;
    [SerializeField] private float idleAfterWakeUp = 0.5f;

    public bool IsAwake { get; private set; }
    public bool IsWakingUp { get; private set; }

    public event Action OnWakeUpCompleted;

    private void Awake()
    {
        if (enemyAnimator == null)
            enemyAnimator = GetComponentInChildren<EnemyAnimator>();
    }

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        if (player == null)
        {
            Debug.LogError($"{name}: Player não encontrado!");
            enabled = false;
            return;
        }

        IsAwake = false;
        IsWakingUp = false;

        enemyAnimator.SetAwake(false);
        enemyAnimator.SetMoving(false);

        enemyAnimator.OnWakeUpFinished += HandleWakeUpFinished;
    }

    private void Update()
    {
        if (IsAwake || player == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance <= wakeUpDistance)
            StartWakeUp();
    }

    private void StartWakeUp()
    {
        if (IsAwake || IsWakingUp)
            return;

        IsWakingUp = true;

        Vector2 direction =
            (Vector2)(player.position - transform.position);

        enemyAnimator.SetDirection(direction);
        enemyAnimator.SetAwake(true);

        Debug.Log($"{name}: começou a acordar!");
    }

    private void HandleWakeUpFinished()
    {
        if (!IsWakingUp)
            return;

        Debug.Log($"{name}: animação WakeUp finalizada!");

        StartCoroutine(FinishWakeUp());
    }

    private IEnumerator FinishWakeUp()
    {
        yield return new WaitForSeconds(idleAfterWakeUp);

        IsWakingUp = false;
        IsAwake = true;

        Debug.Log($"{name}: está pronto para perseguir!");

        OnWakeUpCompleted?.Invoke();
    }

    private void OnDestroy()
    {
        if (enemyAnimator != null)
            enemyAnimator.OnWakeUpFinished -= HandleWakeUpFinished;
    }
}
