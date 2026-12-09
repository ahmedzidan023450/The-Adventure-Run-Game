using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public static float difficultyMultiplier = 1f;

    [Header("Game Settings")]
    public int targetCoins = 50;
    public int score = 0;
    public int lives = 3;
    public bool useTimer = true;
    public float timeRemaining = 300f; // 5 دقائق = 300 ثانية

    [Header("How To Play Settings")]
    public GameObject howToPlayPanel;
    public float howToPlayDuration = 10f;
    public TextMeshProUGUI howToPlayCountdownText; // اختياري

    [Header("Wave Difficulty Settings")]
    public float speedIncreasePerWave = 0.5f;
    public float timerSpeedIncreasePerWave = 0.5f;
    public GameObject[] wave2Traps; // يظهر عند 10 عملات
    public GameObject[] wave3Traps; // يظهر عند 20 عملة
    public GameObject[] wave4Traps; // يظهر عند 30 عملة
    public GameObject[] wave5Traps; // يظهر عند 40 عملة

    [Header("Audio Settings")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioClip gameMusicClip;
    public AudioClip coinClip;
    public AudioClip winClip;
    public AudioClip loseClip;

    [Header("UI References")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI livesText;
    public GameObject pauseScreen;
    public GameObject winScreen;
    public GameObject gameOverScreen;

    private int coinsCollected = 0;
    private int currentWave = 1;
    private float timerSpeedMultiplier = 1f;
    private bool isGameActive = true;
    private bool isPaused = false;
    private bool isShowingHowToPlay = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        difficultyMultiplier = 1f;
        timerSpeedMultiplier = 1f;
    }

    void Start()
    {
        if (pauseScreen != null) pauseScreen.SetActive(false);
        if (winScreen != null) winScreen.SetActive(false);
        if (gameOverScreen != null) gameOverScreen.SetActive(false);

        SetTrapsActive(wave2Traps, false);
        SetTrapsActive(wave3Traps, false);
        SetTrapsActive(wave4Traps, false);
        SetTrapsActive(wave5Traps, false);

        if (musicSource != null && gameMusicClip != null)
        {
            musicSource.clip = gameMusicClip;
            musicSource.loop = true;
            musicSource.Play();
        }

        UpdateUI();

        if (howToPlayPanel != null)
        {
            StartCoroutine(HowToPlayRoutine());
        }
        else
        {
            Time.timeScale = 1f;
            SetCursorState(false);
        }
    }

    private IEnumerator HowToPlayRoutine()
    {
        isShowingHowToPlay = true;
        howToPlayPanel.SetActive(true);
        Time.timeScale = 0f;
        SetCursorState(false);

        float timer = howToPlayDuration;
        while (timer > 0f)
        {
            if (howToPlayCountdownText != null)
            {
                howToPlayCountdownText.text = "Starting in " + Mathf.CeilToInt(timer) + "...";
            }
            yield return null;
            timer -= Time.unscaledDeltaTime;
        }

        howToPlayPanel.SetActive(false);
        Time.timeScale = 1f;
        SetCursorState(false);
        isShowingHowToPlay = false;
    }

    void Update()
    {
        if (!isGameActive || isShowingHowToPlay) return;

        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }

        if (!isPaused && useTimer)
        {
            if (timeRemaining > 0f)
            {
                timeRemaining -= Time.deltaTime * timerSpeedMultiplier;
                if (timeRemaining <= 0f)
                {
                    timeRemaining = 0f;
                    UpdateTimerUI();
                    GameOver();
                }
                else
                {
                    UpdateTimerUI();
                }
            }
        }
    }

    public void AddScore(int amount)
    {
        if (!isGameActive) return;

        if (sfxSource != null && coinClip != null)
        {
            sfxSource.PlayOneShot(coinClip);
        }

        score += amount;
        coinsCollected++;
        CheckWaveProgression();
        UpdateUI();

        if (coinsCollected >= targetCoins)
        {
            WinGame();
        }
    }

    private void CheckWaveProgression()
    {
        int newWave = (coinsCollected / 10) + 1;
        if (newWave > currentWave)
        {
            currentWave = newWave;
            difficultyMultiplier = 1f + (currentWave - 1) * speedIncreasePerWave;
            timerSpeedMultiplier = 1f + (currentWave - 1) * timerSpeedIncreasePerWave;

            if (currentWave >= 2) SetTrapsActive(wave2Traps, true);
            if (currentWave >= 3) SetTrapsActive(wave3Traps, true);
            if (currentWave >= 4) SetTrapsActive(wave4Traps, true);
            if (currentWave >= 5) SetTrapsActive(wave5Traps, true);
        }
    }

    private void SetTrapsActive(GameObject[] traps, bool state)
    {
        if (traps == null) return;
        foreach (GameObject trap in traps)
        {
            if (trap != null) trap.SetActive(state);
        }
    }

    public void LoseLife()
    {
        if (!isGameActive) return;

        lives--;
        UpdateUI();

        if (lives <= 0)
        {
            GameOver();
        }
        else
        {
            PlayerController player = FindFirstObjectByType<PlayerController>();
            if (player != null)
            {
                player.Respawn();
            }
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        SetCursorState(true);
        if (musicSource != null) musicSource.Pause();
        if (pauseScreen != null) pauseScreen.SetActive(true);
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        SetCursorState(false);
        if (musicSource != null) musicSource.UnPause();
        if (pauseScreen != null) pauseScreen.SetActive(false);
    }

    public void WinGame()
    {
        if (!isGameActive) return;

        isGameActive = false;
        Time.timeScale = 0f;
        SetCursorState(true);

        if (musicSource != null) musicSource.Stop();
        if (sfxSource != null && winClip != null) sfxSource.PlayOneShot(winClip);

        if (winScreen != null) winScreen.SetActive(true);
    }

    public void GameOver()
    {
        if (!isGameActive) return;

        isGameActive = false;
        Time.timeScale = 0f;
        SetCursorState(true);

        if (musicSource != null) musicSource.Stop();
        if (sfxSource != null && loseClip != null) sfxSource.PlayOneShot(loseClip);

        if (gameOverScreen != null) gameOverScreen.SetActive(true);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadLevel(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    private void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "COINS: " + coinsCollected + " / " + targetCoins;
        if (livesText != null) livesText.text = "LIVES: " + lives;
        UpdateTimerUI();
    }

    private void UpdateTimerUI()
    {
        if (timerText == null) return;

        if (!useTimer)
        {
            timerText.gameObject.SetActive(false);
            return;
        }

        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);
        timerText.text = string.Format("TIME: {0:00}:{1:00}", minutes, seconds);
    }

    private void SetCursorState(bool visible)
    {
        Cursor.lockState = visible ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = visible;
    }
}