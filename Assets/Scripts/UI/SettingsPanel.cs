using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Settings modal: animated open/close, two live sliders and PlayerPrefs auto-save.
/// All UI elements are children of this panel's root GameObject.
/// </summary>
[DisallowMultipleComponent]
public class SettingsPanel : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform modalPanel;
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider mouseSensitivitySlider;
    [SerializeField] private TMP_Text masterVolumeValueText;
    [SerializeField] private TMP_Text mouseSensitivityValueText;
    [SerializeField] private Button backButton;

    [Header("Animation")]
    [SerializeField] private float animationDuration = 0.25f;
    [SerializeField] private float hiddenScale = 0.95f;

    private bool isOpen;
    private bool wired;
    private Coroutine animationRoutine;

    public bool IsOpen { get { return isOpen; } }
    public float MasterVolume { get { return masterVolumeSlider != null ? masterVolumeSlider.value : GameSettings.MasterVolume; } }
    public float MouseSensitivity { get { return mouseSensitivitySlider != null ? mouseSensitivitySlider.value : GameSettings.MouseSensitivity; } }

    private void Awake()
    {
        Initialize();
        // Start fully hidden so the panel never blocks anything before it is opened.
        gameObject.SetActive(false);
    }

    /// <summary>Used by the scene builder to wire the generated hierarchy.</summary>
    public void Bind(
        CanvasGroup group,
        RectTransform modal,
        Slider masterSlider,
        Slider sensitivitySlider,
        TMP_Text masterValue,
        TMP_Text sensitivityValue,
        Button back)
    {
        canvasGroup = group;
        modalPanel = modal;
        masterVolumeSlider = masterSlider;
        mouseSensitivitySlider = sensitivitySlider;
        masterVolumeValueText = masterValue;
        mouseSensitivityValueText = sensitivityValue;
        backButton = back;
        Initialize();
    }

    private void Initialize()
    {
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }

        WireEvents();
        ApplySavedValues();
        ApplyHiddenState(false);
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

        if (backButton != null)
        {
            backButton.onClick.AddListener(Close);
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

    private void HandleMasterVolumeChanged(float value)
    {
        GameSettings.MasterVolume = value;
        UpdateValueLabels();
    }

    private void HandleMouseSensitivityChanged(float value)
    {
        GameSettings.MouseSensitivity = value;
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

    public void Open()
    {
        if (isOpen)
        {
            return;
        }

        isOpen = true;
        gameObject.SetActive(true);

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
        if (!isOpen)
        {
            return;
        }

        isOpen = false;

        if (canvasGroup != null)
        {
            canvasGroup.interactable = false;
        }

        if (animationRoutine != null)
        {
            StopCoroutine(animationRoutine);
        }

        if (!gameObject.activeInHierarchy)
        {
            ApplyHiddenState(true);
            return;
        }

        animationRoutine = StartCoroutine(AnimateClose());
    }

    public void CloseImmediate()
    {
        isOpen = false;

        if (animationRoutine != null)
        {
            StopCoroutine(animationRoutine);
            animationRoutine = null;
        }

        ApplyHiddenState(true);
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
        ApplyHiddenState(true);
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
            float finalScale = targetScale;
            modalPanel.localScale = new Vector3(finalScale, finalScale, 1f);
        }
    }

    private void ApplyHiddenState(bool deactivate)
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

        isOpen = false;

        if (deactivate)
        {
            gameObject.SetActive(false);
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
}
