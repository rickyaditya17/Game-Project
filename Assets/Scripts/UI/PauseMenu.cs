using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// In-game pause / settings modal. Toggles with Escape, freezes gameplay while open,
/// mirrors the Main Menu settings (volume + mouse sensitivity) and can return to Main Menu.
/// </summary>
[DisallowMultipleComponent]
[DefaultExecutionOrder(-100)]
public class PauseMenu : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform modalPanel;
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider mouseSensitivitySlider;
    [SerializeField] private TMP_Text masterVolumeValueText;
    [SerializeField] private TMP_Text mouseSensitivityValueText;
    [SerializeField] private Button exitToMainMenuButton;

    [Header("Player Control")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private Behaviour cameraInput;
    [SerializeField] private Behaviour cameraLook;
    [SerializeField] private PlayerInteraction playerInteraction;
    [SerializeField] private PlayerCameraSensitivity cameraSensitivity;

    [Header("Other Modals")]
    [SerializeField] private NoteUI noteUI;
    [SerializeField] private KeypadUI keypadUI;

    [Header("Scene Transition")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private float fadeOutDuration = 0.8f;

    [Header("Animation")]
    [SerializeField] private float animationDuration = 0.25f;
    [SerializeField] private float hiddenScale = 0.95f;

    private bool isOpen;
    private bool isClosing;
    private bool gameplayFrozen;
    private bool wired;
    private bool transitioning;
    private Coroutine animationRoutine;

    private bool savedPlayerControllerEnabled;
    private bool savedCameraInputEnabled;
    private bool savedCameraLookEnabled;

    public bool IsOpen { get { return isOpen; } }

    private void Awake()
    {
        ResolveReferences();
        Initialize();
        ApplyHiddenState();
    }

    /// <summary>Used by the scene builder to wire the generated hierarchy.</summary>
    public void Bind(
        CanvasGroup group,
        RectTransform modal,
        Slider masterSlider,
        Slider sensitivitySlider,
        TMP_Text masterValue,
        TMP_Text sensitivityValue,
        Button exitButton,
        PlayerController controller,
        Behaviour cameraBehaviour,
        Behaviour cameraLookBehaviour,
        PlayerInteraction interaction,
        PlayerCameraSensitivity sensitivity,
        NoteUI notes,
        KeypadUI keypad)
    {
        canvasGroup = group;
        modalPanel = modal;
        masterVolumeSlider = masterSlider;
        mouseSensitivitySlider = sensitivitySlider;
        masterVolumeValueText = masterValue;
        mouseSensitivityValueText = sensitivityValue;
        exitToMainMenuButton = exitButton;
        playerController = controller;
        cameraInput = cameraBehaviour;
        cameraLook = cameraLookBehaviour;
        playerInteraction = interaction;
        cameraSensitivity = sensitivity;
        noteUI = notes;
        keypadUI = keypad;
        Initialize();
        ApplyHiddenState();
    }

    private void ResolveReferences()
    {
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }

        if (cameraSensitivity == null)
        {
            cameraSensitivity = FindFirstObjectByType<PlayerCameraSensitivity>();
        }
    }

    private void Initialize()
    {
        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.minValue = 0f;
            masterVolumeSlider.maxValue = 1f;
        }

        if (mouseSensitivitySlider != null)
        {
            mouseSensitivitySlider.minValue = GameSettings.MinMouseSensitivity;
            mouseSensitivitySlider.maxValue = GameSettings.MaxMouseSensitivity;
        }

        WireEvents();
        ApplySavedValues();
    }

    private void WireEvents()
    {
        if (wired)
        {
            return;
        }

        wired = true;

        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.onValueChanged.AddListener(HandleMasterVolumeChanged);
        }

        if (mouseSensitivitySlider != null)
        {
            mouseSensitivitySlider.onValueChanged.AddListener(HandleMouseSensitivityChanged);
        }

        if (exitToMainMenuButton != null)
        {
            exitToMainMenuButton.onClick.AddListener(OnExitToMainMenuClicked);
        }
    }

    private void ApplySavedValues()
    {
        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
        }

        if (mouseSensitivitySlider != null)
        {
            mouseSensitivitySlider.SetValueWithoutNotify(GameSettings.MouseSensitivity);
        }

        UpdateValueLabels();
    }

    private void Update()
    {
        if (transitioning)
        {
            return;
        }

        // PauseMenu runs before NoteUI / KeypadUI (DefaultExecutionOrder -100),
        // so Escape first closes those modals instead of opening the pause menu.
        if (noteUI != null && noteUI.IsReading)
        {
            return;
        }

        if (keypadUI != null && keypadUI.IsOpen)
        {
            return;
        }

        if (EscapePressedThisFrame())
        {
            if (isClosing)
            {
                return;
            }

            if (isOpen)
            {
                Close();
            }
            else
            {
                Open();
            }
        }
    }

    private static bool EscapePressedThisFrame()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        // KeyCode.Escape fallback for projects using only the legacy Input Manager.
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    public void Open()
    {
        if (isOpen || transitioning)
        {
            return;
        }

        isOpen = true;
        isClosing = false;
        ApplySavedValues();
        FreezeGameplay();

        if (canvasGroup == null)
        {
            return;
        }

        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;

        if (animationRoutine != null)
        {
            StopCoroutine(animationRoutine);
        }

        animationRoutine = StartCoroutine(AnimateOpen());
    }

    public void Close()
    {
        if (!isOpen || transitioning)
        {
            return;
        }

        isOpen = false;
        isClosing = true;

        if (canvasGroup != null)
        {
            canvasGroup.interactable = false;
        }

        if (animationRoutine != null)
        {
            StopCoroutine(animationRoutine);
        }

        animationRoutine = StartCoroutine(AnimateClose());
    }

    private void FreezeGameplay()
    {
        if (playerController != null)
        {
            savedPlayerControllerEnabled = playerController.enabled;
            playerController.enabled = false;
        }

        if (cameraInput != null)
        {
            savedCameraInputEnabled = cameraInput.enabled;
            cameraInput.enabled = false;
        }

        if (cameraLook != null)
        {
            savedCameraLookEnabled = cameraLook.enabled;
            cameraLook.enabled = false;
        }

        if (playerInteraction != null)
        {
            playerInteraction.setInteractionEnabled(false);
        }

        gameplayFrozen = true;
        Time.timeScale = 0f;
        SetCursorForMenu();
    }

    private void ResumeGameplay()
    {
        gameplayFrozen = false;
        Time.timeScale = 1f;

        if (playerController != null)
        {
            playerController.enabled = savedPlayerControllerEnabled;
        }

        if (cameraInput != null)
        {
            cameraInput.enabled = savedCameraInputEnabled;
        }

        if (cameraLook != null)
        {
            cameraLook.enabled = savedCameraLookEnabled;
        }

        if (playerInteraction != null)
        {
            playerInteraction.setInteractionEnabled(true);
        }

        SetCursorForGameplay();
    }

    private IEnumerator AnimateOpen()
    {
        SetRaycastState(true);
        yield return AnimateTo(1f, 1f);
        animationRoutine = null;
    }

    private IEnumerator AnimateClose()
    {
        yield return AnimateTo(0f, hiddenScale);
        ApplyHiddenState();
        isClosing = false;
        ResumeGameplay();
        animationRoutine = null;
    }

    private IEnumerator AnimateTo(float targetAlpha, float targetScale)
    {
        float startAlpha = canvasGroup != null ? canvasGroup.alpha : 0f;
        float startScale = modalPanel != null ? modalPanel.localScale.x : 1f;
        float duration = Mathf.Max(0.01f, animationDuration);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));

            if (canvasGroup != null)
            {
                canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, t);
            }

            if (modalPanel != null)
            {
                float scale = Mathf.Lerp(startScale, targetScale, t);
                modalPanel.localScale = new Vector3(scale, scale, 1f);
            }

            yield return null;
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = targetAlpha;
        }

        if (modalPanel != null)
        {
            modalPanel.localScale = new Vector3(targetScale, targetScale, 1f);
        }
    }

    private void ApplyHiddenState()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        if (modalPanel != null)
        {
            modalPanel.localScale = new Vector3(hiddenScale, hiddenScale, 1f);
        }
    }

    private void SetRaycastState(bool enabled)
    {
        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = enabled;
            canvasGroup.interactable = enabled;
        }
    }

    private void HandleMasterVolumeChanged(float value)
    {
        GameSettings.MasterVolume = value;
        UpdateValueLabels();
    }

    private void HandleMouseSensitivityChanged(float value)
    {
        GameSettings.MouseSensitivity = value;

        if (cameraSensitivity != null)
        {
            cameraSensitivity.ApplySensitivity(value);
        }

        UpdateValueLabels();
    }

    private void UpdateValueLabels()
    {
        if (masterVolumeValueText != null && masterVolumeSlider != null)
        {
            int percent = Mathf.RoundToInt(masterVolumeSlider.value * 100f);
            masterVolumeValueText.text = percent + "%";
        }

        if (mouseSensitivityValueText != null && mouseSensitivitySlider != null)
        {
            mouseSensitivityValueText.text = mouseSensitivitySlider.value.ToString("0.0");
        }
    }

    private void OnExitToMainMenuClicked()
    {
        if (transitioning)
        {
            return;
        }

        transitioning = true;
        isOpen = false;
        isClosing = false;
        gameplayFrozen = false;

        if (exitToMainMenuButton != null)
        {
            exitToMainMenuButton.interactable = false;
        }

        if (animationRoutine != null)
        {
            StopCoroutine(animationRoutine);
            animationRoutine = null;
        }

        // Snapshot gameplay progress so Start can resume this session later.
        SaveCurrentProgress();

        // Make sure the latest volume / sensitivity values are flushed.
        GameSettings.Save();
        PlayerPrefs.Save();

        // Restore normal time before the fade/load so the Main Menu animates correctly.
        Time.timeScale = 1f;
        SetCursorForMenu();

        ScreenFader fader = ScreenFader.Instance;

        if (fader != null)
        {
            fader.FadeOut(fadeOutDuration, LoadMainMenu);
        }
        else
        {
            LoadMainMenu();
        }
    }

    private void SaveCurrentProgress()
    {
        PlayerInventory inventory = FindFirstObjectByType<PlayerInventory>();
        PuzzleCodeManager puzzle = FindFirstObjectByType<PuzzleCodeManager>();
        Door door = FindFirstObjectByType<Door>();

        GameSessionProgress.Save(
            puzzle != null ? puzzle.CurrentCode : string.Empty,
            inventory != null && inventory.HasKey,
            inventory != null && inventory.HasUsedKey,
            inventory != null && inventory.PasswordCorrect,
            door != null && door.IsOpen);
    }

    private void LoadMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void OnDestroy()
    {
        if (gameplayFrozen)
        {
            Time.timeScale = 1f;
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
