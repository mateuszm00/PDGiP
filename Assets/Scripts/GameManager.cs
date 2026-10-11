using UnityEngine;
using UnityEngine.SceneManagement;
using System.Diagnostics;
using System.Collections.Generic;
using TMPro;
using UnityEngine.InputSystem;
using Debug = UnityEngine.Debug;

public class GameManager : MonoBehaviour
{
    public enum GameState { Menu, Game, Settings }
    public GameState currentState = GameState.Menu;

    [SerializeField] private GameObject menuPanel, settingsPanel, gamePanel;
    [SerializeField] private TMP_Text scoreText;

    [Header("Settings UI")]
    [SerializeField] private UnityEngine.UI.Toggle vsyncToggle, fullscreenToggle;
    [SerializeField] private TMP_Dropdown qualityDropdown, resolutionDropdown;

    private static int score = 0;
    private bool isPaused = false;
    private Resolution[] resolutions;

    private void Start()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == "MainMenu")
        {
            currentState = GameState.Menu;
            SetupSettings();
            ShowMenu();
        }
        else if (sceneName == "Game")
        {
            currentState = GameState.Game;
            UpdateScoreText();
            gamePanel?.SetActive(true);
        }
        DiagnosticLog($"Started in Scene: {sceneName}");
    }

    private void Update()
    {
        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true && SceneManager.GetActiveScene().name == "Game")
            TogglePause();
    }

    private void SetupSettings()
    {
        if (resolutionDropdown != null)
        {
            resolutions = Screen.resolutions;
            resolutionDropdown.ClearOptions();
            List<string> options = new List<string>();
            int currentResIndex = 0;
            for (int i = 0; i < resolutions.Length; i++)
            {
                options.Add($"{resolutions[i].width} x {resolutions[i].height}");
                if (resolutions[i].width == Screen.currentResolution.width && resolutions[i].height == Screen.currentResolution.height)
                    currentResIndex = i;
            }
            resolutionDropdown.AddOptions(options);
            resolutionDropdown.value = currentResIndex;
        }

        if (qualityDropdown != null)
        {
            qualityDropdown.ClearOptions();
            qualityDropdown.AddOptions(new List<string>(QualitySettings.names));
            qualityDropdown.value = QualitySettings.GetQualityLevel();
        }
        UpdateSettingsUI();
    }

    public void SetResolution(int index) => Screen.SetResolution(resolutions[index].width, resolutions[index].height, Screen.fullScreen);
    public void SetQuality(int index) => QualitySettings.SetQualityLevel(index);
    public void SetFullscreen(bool isFullscreen) => Screen.fullScreen = isFullscreen;
    
    public void ToggleVSync(bool isOn)
    {
        QualitySettings.vSyncCount = isOn ? 1 : 0;
        Application.targetFrameRate = -1;
        DiagnosticLog($"VSync Toggled: {isOn}");
    }

    private void UpdateSettingsUI()
    {
        if (vsyncToggle != null) vsyncToggle.isOn = QualitySettings.vSyncCount > 0;
        if (fullscreenToggle != null) fullscreenToggle.isOn = Screen.fullScreen;
    }

    public void StartGame()
    {
        score = 0;
        SceneManager.LoadScene("Game");
        DiagnosticLog("Loading Game Scene");
    }

    public void AddPoint()
    {
        score++;
        UpdateScoreText();
        DiagnosticLog($"Point Scored: {score}");
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0 : 1;
        DiagnosticLog($"Game Pause Toggled: {isPaused}");
    }

    public void OpenSettings()
    {
        menuPanel?.SetActive(false);
        settingsPanel?.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel?.SetActive(false);
        menuPanel?.SetActive(true);
    }

    public void ShowMenu()
    {
        if (SceneManager.GetActiveScene().name != "MainMenu")
            SceneManager.LoadScene("MainMenu");
        else
        {
            menuPanel?.SetActive(true);
            settingsPanel?.SetActive(false);
            gamePanel?.SetActive(false);
            Time.timeScale = 1;
            isPaused = false;
        }
    }

    private void UpdateScoreText() { if (scoreText != null) scoreText.text = $"Punkty: {score}"; }

    public void QuitGame()
    {
        DiagnosticLog("Quit Requested");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    [Conditional("DEVELOPMENT_BUILD")]
    private void DiagnosticLog(string message) => Debug.Log($"[DEV] {message}");
}
