using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Main Menu controller: cursor state, Start/Settings/Exit buttons and the
/// black fade transition into the gameplay scene.
/// </summary>
[DisallowMultipleComponent]
public class MainMenuUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private SettingsPanel settingsPanel;
    [SerializeField] private ScreenFader screenFader;

    [Header("Scene Transition")]
    [SerializeField] private string gameplaySceneName = "LevelTst";
    [SerializeField] private float fadeOutDuration = 0.8f;
    [SerializeField] private float gameplayFadeInDuration = 1.0f;
    [SerializeField] private float menuFadeInDuration = 0.6f;

    private bool wired;
    private bool transitioning;

    private void Start()
    {
        GameSettings.Load();
        SetCursorForMenu();
        WireButtons();

        if (screenFader != null)
        {
            // Open the menu from black so the transition matches entering gameplay.
            screenFader.SetOpaque();
            screenFader.FadeIn(menuFadeInDuration);
        }
    }

    /// <summary>Used by the scene builder to wire the generated hierarchy.</summary>
    public void Bind(
        Button start,
        Button settings,
        Button exit,
        SettingsPanel panel,
        ScreenFader fader,
        string gameplayScene)
    {
        startButton = start;
        settingsButton = settings;
        exitButton = exit;
        settingsPanel = panel;
        screenFader = fader;

        if (!string.IsNullOrEmpty(gameplayScene))
        {
            gameplaySceneName = gameplayScene;
        }

        WireButtons();
    }

    private void WireButtons()
    {
        if (wired)
        {
            return;
        }

        wired = true;

        if (startButton != null)
        {
            startButton.onClick.AddListener(OnStartClicked);
        }

        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(OnSettingsClicked);
        }

        if (exitButton != null)
        {
            exitButton.onClick.AddListener(OnExitClicked);
        }
    }

    private void OnStartClicked()
    {
        if (transitioning)
        {
            return;
        }

        transitioning = true;
        SetMenuButtonsInteractable(false);

        if (screenFader != null)
        {
            screenFader.FadeOut(fadeOutDuration, EnterGameplay);
        }
        else
        {
            EnterGameplay();
        }
    }

    private void EnterGameplay()
    {
        if (!Application.CanStreamedLevelBeLoaded(gameplaySceneName))
        {
            Debug.LogError(
                "[MainMenuUI] Gameplay scene '" + gameplaySceneName +
                "' is not in Build Settings. Add it via File > Build Profiles > Scene List.", this);

            SetMenuButtonsInteractable(true);
            transitioning = false;

            if (screenFader != null)
            {
                screenFader.FadeIn(menuFadeInDuration);
            }

            return;
        }

        SetCursorForGameplay();
        SceneManager.LoadScene(gameplaySceneName);

        if (screenFader != null)
        {
            screenFader.FadeIn(gameplayFadeInDuration);
        }
    }

    private void OnSettingsClicked()
    {
        if (settingsPanel != null)
        {
            settingsPanel.Open();
        }
    }

    private void OnExitClicked()
    {
        SetCursorForMenu();
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void SetMenuButtonsInteractable(bool interactable)
    {
        if (startButton != null)
        {
            startButton.interactable = interactable;
        }

        if (settingsButton != null)
        {
            settingsButton.interactable = interactable;
        }

        if (exitButton != null)
        {
            exitButton.interactable = interactable;
        }
    }

    private static void SetCursorForMenu()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private static void SetCursorForGameplay()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
