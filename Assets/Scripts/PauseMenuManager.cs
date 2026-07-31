using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject pauseMenuPanel;
    public GameObject pauseButton;      // Small pause button on screen

    private bool isPaused = false;

    void Start()
    {
        // Initially hide pause menu
        if (pauseMenuPanel) pauseMenuPanel.SetActive(false);
        if (pauseButton) pauseButton.SetActive(true);
    }

    void Update()
    {
        // ESC key to pause (for testing in editor)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f; // Freeze game

        if (pauseMenuPanel) pauseMenuPanel.SetActive(true);
        if (pauseButton) pauseButton.SetActive(false);

        // ADD THIS:
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PauseMusic();
        }
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f; // Resume game

        if (pauseMenuPanel) pauseMenuPanel.SetActive(false);
        if (pauseButton) pauseButton.SetActive(true);
        // ADD THIS:
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ResumeMusic();
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        // Set flag to auto-start game
        PlayerPrefs.SetInt("AutoStart", 1);
        PlayerPrefs.Save();

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;

        // Set flag to show main menu
        PlayerPrefs.SetInt("AutoStart", 0);
        PlayerPrefs.Save();

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}