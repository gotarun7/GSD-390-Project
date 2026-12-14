using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    private static bool skipStartScreen = false;

    [Header("UI References")]
    public TextMeshProUGUI statusText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI highScoreText;
    public TextMeshProUGUI gameOverText;
    public GameObject startScreenUI;
    public GameObject pauseMenuUI;
    public GameObject pauseHintUI;
    public GameObject restartTextUI;

    [Header("Game Settings")]
    public int startingLives = 3;

    public bool hasStarted = false;
    public bool isGameOver = false;
    private bool isPaused = false;
    private int score = 0;
    private int highScore = 0;
    private int lives = 3;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        isGameOver = false;
        isPaused = false;
        score = 0;
        lives = startingLives;
        highScore = PlayerPrefs.GetInt("HighScore", 0);

        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        if (gameOverText != null) gameOverText.gameObject.SetActive(false);
        if (restartTextUI != null) restartTextUI.SetActive(false);
        if (highScoreText != null) highScoreText.text = "Best " + highScore;

        if (skipStartScreen)
        {
            skipStartScreen = false;
            StartGame();
        }
        else
        {
            Time.timeScale = 0f;
            hasStarted = false;
            if (statusText != null) statusText.text = "";
            if (livesText != null) livesText.text = "";
            if (startScreenUI != null) startScreenUI.SetActive(true);
            if (pauseHintUI != null) pauseHintUI.SetActive(false);
        }
    }

    void Update()
    {
        if (!hasStarted)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                StartGame();
            }
            return;
        }

        if (isGameOver)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                RestartGame();
            }
            return;
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            TogglePause();
        }
    }

    void StartGame()
    {
        hasStarted = true;
        Time.timeScale = 1f;

        if (startScreenUI != null) startScreenUI.SetActive(false);
        if (pauseHintUI != null) pauseHintUI.SetActive(true);
        UpdateHUD();
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            Time.timeScale = 0f;
            if (pauseMenuUI != null) pauseMenuUI.SetActive(true);
            if (pauseHintUI != null) pauseHintUI.SetActive(false);
        }
        else
        {
            Time.timeScale = 1f;
            if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
            if (pauseHintUI != null) pauseHintUI.SetActive(true);
        }
    }

    public void AddScore(int points)
    {
        if (isGameOver) return;

        score += points;

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }

        UpdateHUD();
    }

    public void LoseLife()
    {
        if (isGameOver) return;

        lives--;
        UpdateHUD();

        if (lives <= 0)
        {
            EndGame("Game Over");
        }
    }

    public float GetDifficultyMultiplier()
    {
        return 1f + (score / 5) * 0.1f;
    }

    void UpdateHUD()
    {
        if (statusText != null) statusText.text = "Score " + score;
        if (livesText != null) livesText.text = "Lives " + lives;
        if (highScoreText != null) highScoreText.text = "Best " + highScore;
    }

    void EndGame(string message)
    {
        isGameOver = true;
        Time.timeScale = 0f;

        if (pauseHintUI != null) pauseHintUI.SetActive(false);
        if (gameOverText != null)
        {
            gameOverText.text = message;
            gameOverText.gameObject.SetActive(true);
        }
        if (restartTextUI != null) restartTextUI.SetActive(true);
    }

    void RestartGame()
    {
        skipStartScreen = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}