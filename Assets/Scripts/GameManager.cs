using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game State")]
    public bool isGameOver = false;
    public bool isGameStarted = false;

    [Header("Scoring")]
    public float score = 0f;
    public int bonusPoints = 0;
    public float distanceMultiplier = 1f;
    public int switchBonus = 5;
    public int perfectObstacleBonus = 10;

    [Header("Coins System")]
    public int coinsThisRun = 0;
    public int totalCoinsAllTime = 0;
    public int coinValue = 10;

    [Header("High Score System")]
    public int highScore = 0;

    [Header("Speed Settings")]
    public float baseSpeed = 5f;
    public float currentSpeed;
    public float maxSpeed = 15f;
    public float speedIncreaseRate = 0.5f;
    public float speedIncreaseInterval = 10f;
    private float speedTimer = 0f;

    [Header("UI References - In Game")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI distanceText;
    public TextMeshProUGUI bonusText;
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI currentCharacterText;

    [Header("UI References - Panels")]
    public GameObject gameOverPanel;
    public GameObject startPanel;
    public GameObject mainMenuUI;
    public GameObject gameplayUI;

    [Header("UI References - Game Over Panel")]
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI finalCoinsText;
    public TextMeshProUGUI highScoreText;

    [Header("UI References - Main Menu")]
    public TextMeshProUGUI menuHighScoreText;
    public TextMeshProUGUI menuTotalCoinsText;

    [Header("Game Buttons")]
    public GameObject pauseButton;
    public GameObject switchButton;

    [Header("Theme Zones")]
    public string currentTheme = "City";
    public float themeChangeDistance = 500f;
    private int currentThemeIndex = 0;
    private string[] themes = { "City", "Desert", "Cyberworld", "Temple" };

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        Screen.orientation = ScreenOrientation.LandscapeLeft;
        Application.targetFrameRate = 60;

        LoadGameData();
    }

    void Start()
    {
        currentSpeed = baseSpeed;
        coinsThisRun = 0;

        UpdateMenuUI();

        int autoStart = PlayerPrefs.GetInt("AutoStart", 0);

        if (autoStart == 1)
        {
            PlayerPrefs.SetInt("AutoStart", 0);
            StartGame(); // Directly call StartGame for restart
        }
        else
        {
            // Game start hone se pehle time ko 0 rakhen agar aap chahte hain game ruki rahe
            Time.timeScale = 0f;
            isGameStarted = false;

            if (startPanel) startPanel.SetActive(true);
            if (gameOverPanel) gameOverPanel.SetActive(false);
            ShowMenuUI();
        }

        if (bonusText) bonusText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!isGameStarted || isGameOver) return;

        score += currentSpeed * distanceMultiplier * Time.deltaTime;
        UpdateUI();

        speedTimer += Time.deltaTime;
        if (speedTimer >= speedIncreaseInterval)
        {
            speedTimer = 0f;
            IncreaseSpeed();
        }

        CheckThemeChange();
    }

    public void StartGame()
    {
        Debug.Log("START GAME FUNCTION CALLED");

        isGameStarted = true;
        isGameOver = false;
        Time.timeScale = 1f; // Game ki movement shuru karein

        if (startPanel != null)
        {
            startPanel.SetActive(false);
        }
        else
        {
            Debug.LogError("Start Panel is missing from GameManager Inspector!");
        }

        if (gameOverPanel) gameOverPanel.SetActive(false);

        ShowGameUI();
        Debug.Log("Game Started Successfully");
    }

    // Is function ko Button ke OnClick pe lagayen debug ke liye
    public void TestButtonClick()
    {
        Debug.Log("!!! BUTTON PHYSICALLY CLICKED !!!");
        StartGame();
    }

    public void CollectCoin()
    {
        coinsThisRun++;
        totalCoinsAllTime++;
        score += coinValue;

        UpdateUI();
        SaveGameData();

        if (bonusText)
        {
            bonusText.text = "+1 Coin!";
            bonusText.gameObject.SetActive(true);
            CancelInvoke("HideBonusText");
            Invoke("HideBonusText", 0.5f);
        }

        // ADD THIS:
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayCoinCollectSound();
        }
    }

    void IncreaseSpeed()
    {
        if (currentSpeed < maxSpeed)
        {
            currentSpeed += speedIncreaseRate;
            currentSpeed = Mathf.Min(currentSpeed, maxSpeed);
        }
    }

    void CheckThemeChange()
    {
        int newThemeIndex = Mathf.FloorToInt(score / themeChangeDistance);
        if (newThemeIndex > currentThemeIndex && newThemeIndex < themes.Length)
        {
            currentThemeIndex = newThemeIndex;
            currentTheme = themes[currentThemeIndex];
        }
    }

    public void AddBonusPoints(int points, string reason)
    {
        bonusPoints += points;
        score += points;

        if (bonusText)
        {
            bonusText.text = "+" + points + " " + reason;
            bonusText.gameObject.SetActive(true);
            CancelInvoke("HideBonusText");
            Invoke("HideBonusText", 1f);
        }
    }

    void HideBonusText()
    {
        if (bonusText) bonusText.gameObject.SetActive(false);
    }

    void UpdateUI()
    {
        if (scoreText) scoreText.text = "Score: " + Mathf.FloorToInt(score);
        if (distanceText) distanceText.text = Mathf.FloorToInt(score) + "m";
        if (coinsText) coinsText.text = "Coins: " + coinsThisRun;
    }

    void UpdateMenuUI()
    {
        if (menuHighScoreText) menuHighScoreText.text = "High Score: " + highScore;
        if (menuTotalCoinsText) menuTotalCoinsText.text = "Total Coins: " + totalCoinsAllTime;
    }

    public void UpdateCharacterDisplay(string characterName)
    {
        if (currentCharacterText) currentCharacterText.text = "Playing: " + characterName;
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        Time.timeScale = 0f;

        int finalScore = Mathf.FloorToInt(score);
        if (finalScore > highScore)
        {
            highScore = finalScore;
            SaveGameData();
        }

        if (gameOverPanel)
        {
            gameOverPanel.SetActive(true);
            if (finalScoreText) finalScoreText.text = "Score: " + finalScore;
            if (finalCoinsText) finalCoinsText.text = "Coins: " + coinsThisRun;
            if (highScoreText) highScoreText.text = (finalScore >= highScore) ? "NEW HIGH SCORE!" : "High Score: " + highScore;
        }
        // ADD THIS:
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGameOverSound();
        }
        HideGameUI();
    }

    public void RestartGame()
    {
        PlayerPrefs.SetInt("AutoStart", 1);
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        PlayerPrefs.SetInt("AutoStart", 0);
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    void SaveGameData()
    {
        PlayerPrefs.SetInt("HighScore", highScore);
        PlayerPrefs.SetInt("TotalCoins", totalCoinsAllTime);
        PlayerPrefs.Save();
    }

    void LoadGameData()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        totalCoinsAllTime = PlayerPrefs.GetInt("TotalCoins", 0);
    }

    void ShowGameUI()
    {
        if (mainMenuUI) mainMenuUI.SetActive(false);
        if (gameplayUI) gameplayUI.SetActive(true);
        if (pauseButton) pauseButton.SetActive(true);
        if (switchButton) switchButton.SetActive(true);
    }

    void HideGameUI()
    {
        if (gameplayUI) gameplayUI.SetActive(false);
        if (pauseButton) pauseButton.SetActive(false);
        if (switchButton) switchButton.SetActive(false);
    }

    void ShowMenuUI()
    {
        if (mainMenuUI) mainMenuUI.SetActive(true);
        if (gameplayUI) gameplayUI.SetActive(false);
        if (pauseButton) pauseButton.SetActive(false);
        if (switchButton) switchButton.SetActive(false);
    }
}