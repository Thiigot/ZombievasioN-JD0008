
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private HealthSystem playerHealth;
    [SerializeField] private PlayerAnimator playerAnimator;

    [Header("Timer")]
    [SerializeField] private float matchDuration = 900f;
    [SerializeField] private TMP_Text timerText;

    private float remainingTime;
    private bool timerFinished;
    private bool playerDead;

    [Header("Pause")]
    [SerializeField] private GameObject pausePanel;
    public bool IsPaused { get; private set; }

    [Header("Game Over")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private Image gameOverBackground;
    [SerializeField] private TMP_Text gameOverReasonText;
    [SerializeField] private TMP_Text wintext;
    [SerializeField] private TMP_Text pointsText;
    [SerializeField] private GameObject restartButton;
    [SerializeField] private GameObject winRestartButton;

    [SerializeField] private float gameOverDelay = 1f;
    [SerializeField] private float fadeDuration = 3f;

    public bool gameOverStarted = false;
    public bool hasWon = false;
    private bool defeatedByTime = false;
    public int kills = 0;
    public int points = 0;

    private void Awake()
    {
        Time.timeScale = 1f;

        remainingTime = matchDuration;

        pausePanel.SetActive(false);

        gameOverPanel.SetActive(false);
        gameOverReasonText.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(false);
        winRestartButton.gameObject.SetActive(false);
        pointsText.gameObject.SetActive(false);
        wintext.gameObject.SetActive(false);
    }
    private void Start()
    {
        if (playerHealth == null)
            playerHealth = FindFirstObjectByType<HealthSystem>();

        if (playerAnimator == null)
            playerAnimator = FindFirstObjectByType<PlayerAnimator>();
    }

    private void OnEnable()
    {
        if (playerHealth != null)
            playerHealth.OnDeath += HandlePlayerDeath;

        if (playerAnimator != null)
            playerAnimator.OnDeathAnimationFinished += ShowGameOver;
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.OnDeath -= HandlePlayerDeath;

        if (playerAnimator != null)
            playerAnimator.OnDeathAnimationFinished -= ShowGameOver;
    }

    private void Update()
    {
        HandlePauseInput();

        if (IsPaused || timerFinished || playerDead)
            return;

        UpdateTimer();
    }

    #region TIMER
    private void UpdateTimer()
    {
        remainingTime -= Time.deltaTime;
        remainingTime = Mathf.Max(0f, remainingTime);

        UpdateTimerUI();

        if (remainingTime <= 0f)
            HandleTimeOut();
    }

    private void UpdateTimerUI()
    {
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(remainingTime / 60f);
        int seconds = Mathf.FloorToInt(remainingTime % 60f);

        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    private void HandleTimeOut()
    {
        if (timerFinished || playerDead) return;

        timerFinished = true;
        defeatedByTime = true;

        Debug.Log("Tempo esgotado! O jogador recebeu 1000 de dano.");

        if (playerHealth != null)
            playerHealth.TakeDamage(1000f);
    }
    #endregion

    #region PAUSE
    private void HandlePauseInput()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (playerDead || gameOverStarted)
                return;

            if (IsPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        if (IsPaused || playerDead || gameOverStarted)
            return;

        IsPaused = true;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        if (!IsPaused) return;

        
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);
        IsPaused = false;
    }
    #endregion

    #region PLAYERDEATH
    private void HandlePlayerDeath()
    {
        playerDead = true;
    }

    // Chamado após o fim da animação de morte.
    public void ShowGameOver()
    {
        if (gameOverStarted) return;

        gameOverStarted = true;
        StartCoroutine(ShowGameOverAfterDelay());
    }

    private IEnumerator ShowGameOverAfterDelay()
    {
        yield return new WaitForSecondsRealtime(gameOverDelay);

            pausePanel.SetActive(false);

            gameOverPanel.SetActive(true);

        if (gameOverReasonText != null)
        {
            gameOverReasonText.text = defeatedByTime
                ? "TEMPO ESGOTADO"
                : "DERROTA";
        }
        // Define o Alpha inicial do fundo.
        Color backgroundColor = gameOverPanel.GetComponent<Image>().color;
        backgroundColor.a = 0f;
        gameOverPanel.GetComponent<Image>().color = backgroundColor;
        // Executa o Fade In.
        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float alpha = Mathf.Clamp01(elapsedTime / fadeDuration);

            backgroundColor.a = alpha;
            gameOverPanel.GetComponent<Image>().color = backgroundColor;

            yield return null;
        }

        // Garante Alpha máximo.
        backgroundColor.a = 1f;
        gameOverPanel.GetComponent<Image>().color = backgroundColor;

        yield return new WaitForSeconds(gameOverDelay);

        // Ativa os demais elementos após o Fade.
        gameOverReasonText.gameObject.SetActive(true);
        restartButton.SetActive(true);

        // Congela o jogo após a animação e a transição.
        Time.timeScale = 0f;
    }
    #endregion

    #region RESTART
    public void RestartGame()
    {
        Time.timeScale = 1f;

        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }
    #endregion

    #region WINGAME
    public void GameWon()
    {
        if (hasWon)
            return;
        hasWon = true;
        StartCoroutine(ShowGameWinAfterDelay());
    }
    private IEnumerator ShowGameWinAfterDelay()
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(gameOverDelay);
        pausePanel.SetActive(false);

        winPanel.SetActive(true);

        if (pointsText != null)
        {
            pointsText.text = $" PONTUAÇÃO FINAL: {points} \n ABATES: {kills}";
        }

        // Define o Alpha inicial do fundo.
        Color backgroundColor = winPanel.GetComponent<Image>().color;
        backgroundColor.a = 0f;
        winPanel.GetComponent<Image>().color = backgroundColor;
        // Executa o Fade In.
        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float alpha = Mathf.Clamp01(elapsedTime / fadeDuration);

            backgroundColor.a = alpha;
            winPanel.GetComponent<Image>().color = backgroundColor;

            yield return null;
        }

        // Garante Alpha máximo.
        backgroundColor.a = 1f;
        winPanel.GetComponent<Image>().color = backgroundColor;


        Time.timeScale = 0f;
        yield return new WaitForSeconds(gameOverDelay);

        // Ativa os demais elementos após o Fade.
        wintext.gameObject.SetActive(true);
        pointsText.gameObject.SetActive(true);
        winRestartButton.SetActive(true);
    }

    #endregion
}
