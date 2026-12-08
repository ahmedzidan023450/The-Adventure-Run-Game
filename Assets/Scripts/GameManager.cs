using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game Settings")]
    public int score = 0;
    public int lives = 3;
    public bool useTimer = true;
    public float timeRemaining = 60f;

    [Header("UI References (We will link these next)")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI livesText;
    public GameObject pauseScreen;
    public GameObject winScreen;
    public GameObject gameOverScreen;

    private bool isGameActive = true;
    private bool isPaused = false;

    void Awake()
    {
        // Singleton Pattern: allows any script to access GameManager.Instance easily
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        Time.timeScale = 1f;
        SetCursorState(false);

        if (pauseScreen != null) pauseScreen.SetActive(false);
        if (winScreen != null) winScreen.SetActive(false);
        if (gameOverScreen != null) gameOverScreen.SetActive(false);

        UpdateUI();
    }

    void Update()
    {
        if (!isGameActive) return;

        // Toggle Pause with P or Escape (P is easier while testing inside Unity Editor)
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }

        // Countdown Timer
        if (!isPaused && useTimer)
        {
            if (timeRemaining > 0f)
            {
                timeRemaining -= Time.deltaTime;
                UpdateTimerUI();
            }
            else
            {
                timeRemaining = 0f;
                UpdateTimerUI();
                GameOver();
            }
        }
    }

    public void AddScore(int amount)
    {
        if (!isGameActive) return;

        score += amount;
        UpdateUI();
        Debug.Log("Coin Collected! Score: " + score);
    }

    public void LoseLife()
    {
        if (!isGameActive) return;

        lives--;
        UpdateUI();
        Debug.Log("Lost a life! Remaining Lives: " + lives);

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
        if (pauseScreen != null) pauseScreen.SetActive(true);
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        SetCursorState(false);
        if (pauseScreen != null) pauseScreen.SetActive(false);
    }

    public void WinGame()
    {
        if (!isGameActive) return;

        isGameActive = false;
        Time.timeScale = 0f;
        SetCursorState(true);
        if (winScreen != null) winScreen.SetActive(true);
        Debug.Log("YOU WIN!");
    }

    public void GameOver()
    {
        if (!isGameActive) return;

        isGameActive = false;
        Time.timeScale = 0f;
        SetCursorState(true);
        if (gameOverScreen != null) gameOverScreen.SetActive(true);
        Debug.Log("GAME OVER!");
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
        Debug.Log("Game Quit!");
    }

    private void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "SCORE: " + score;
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