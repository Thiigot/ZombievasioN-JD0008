
using UnityEngine;
using TMPro;
using System.Collections;

public class FinalEventTrigger : MonoBehaviour
{
    [Header("Timer")]
    [SerializeField] private float timerDuration = 120f;
    [SerializeField] private TMP_Text timerText;
    [Header("Settings")]
    [SerializeField] private float triggerDistance = 6f;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Transform player;
    private float remainingTime;
    private bool eventStarted;
    private bool timerFinished;

    private void Start()
    {
        //if (player == null)
        //{
        //    GameObject playerObject =
        //        GameObject.FindGameObjectWithTag("Player");

        //    if (playerObject != null)
        //        player = playerObject.transform;
        //}
        timerText.gameObject.SetActive(false);
    }

    private IEnumerator StartEvent()
    {
        yield return new WaitForSeconds(1f);
        eventStarted = true;
        timerText.gameObject.SetActive(true);
        // Inicia o segundo temporizador.
        remainingTime = timerDuration;

        UpdateTimerUI();

        // Desperta todos os zumbis da cena imediatamente.
        EnemyWakeUp[] zombies =
            FindObjectsByType<EnemyWakeUp>(FindObjectsSortMode.None);
        yield return new WaitForSeconds(2f);

        foreach (EnemyWakeUp zombie in zombies)
        {
            zombie.ForceWakeUp();
        }
    }

    private void Update()
    {
        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance <= triggerDistance && !eventStarted)
        {
            StartCoroutine(StartEvent());
        }
            


        if (eventStarted || !timerFinished)
        {
            remainingTime -= Time.deltaTime;
            remainingTime = Mathf.Max(0f, remainingTime);

            UpdateTimerUI();

            if (eventStarted && remainingTime <= 0f)
            {
                timerFinished = true;
                gameManager.GameWon();
            }
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText == null)
            return;

        int minutes = Mathf.FloorToInt(remainingTime / 60f);
        int seconds = Mathf.FloorToInt(remainingTime % 60f);

        timerText.text = $"Sobreviva e entre no Helicóptero!\n{minutes:00}:{seconds:00}";
    }
}
