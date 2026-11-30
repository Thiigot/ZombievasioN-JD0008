
using UnityEngine;
using System;
using System.Collections;

public class EnemyWakeUp : MonoBehaviour
{
    [Header("References")]
    private Transform player;
    [SerializeField] private EnemyAnimator enemyAnimator;
    [SerializeField] private GameObject attackpoint;

    [Header("Settings")]
    [SerializeField] private float wakeUpDistance = 6f;
    [SerializeField] private float idleAfterWakeUp = 0.5f;

    public bool IsAwake { get; private set; }
    public bool IsWakingUp { get; private set; }
    public event Action OnWakeUpCompleted;

    private void Awake()
    {
        attackpoint.SetActive(false);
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

    IsAwake = false;
    IsWakingUp = false;

    enemyAnimator.SetAwake(false);
    enemyAnimator.SetMoving(false);
    enemyAnimator.OnWakeUpFinished += HandleWakeUpFinished;
    }

    private void Update()
    {
        if (IsAwake)
            return;

        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject == null)
                return;

            player = playerObject.transform;
        }

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance <= wakeUpDistance)
            StartWakeUp();
    }

    #region WAKEUP START/FINISH
    public void ForceWakeUp()
    {
        StartWakeUp();
    }
    private void StartWakeUp()
    {
        if (IsAwake || IsWakingUp)
            return;

        IsWakingUp = true;

        //Vector2 direction = (Vector2)(player.position - transform.position);
        //enemyAnimator.SetDirection(direction);

        enemyAnimator.SetDirection(Vector2.down);
        enemyAnimator.SetAwake(true);
    }

    //Trigga no animator quando finaliza anima��o de wake up
    private void HandleWakeUpFinished()
    {
        if (!IsWakingUp)
            return;
        StartCoroutine(FinishWakeUp());
    }

    //Inicializa inimigo de fato ap�s wake up
    private IEnumerator FinishWakeUp()
    {
        yield return new WaitForSeconds(idleAfterWakeUp);

        attackpoint.SetActive(true);
        IsWakingUp = false;
        IsAwake = true;
        OnWakeUpCompleted?.Invoke();
    }
    #endregion

    private void OnDestroy()
    {
        enemyAnimator.OnWakeUpFinished -= HandleWakeUpFinished;
    }
}
