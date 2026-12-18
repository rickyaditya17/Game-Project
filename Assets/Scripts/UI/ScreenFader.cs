using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Full-screen black fade overlay that survives scene loads (DontDestroyOnLoad).
/// Used for the Main Menu -> Gameplay transition.
/// </summary>
[DisallowMultipleComponent]
public class ScreenFader : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Image overlayImage;

    private static ScreenFader instance;
    private Coroutine fadeRoutine;

    public static ScreenFader Instance { get { return instance; } }
    public bool IsFading { get; private set; }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        ResolveReferences();
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    /// <summary>Used by the scene builder to wire the generated hierarchy.</summary>
    public void Bind(CanvasGroup group, Image overlay)
    {
        canvasGroup = group;
        overlayImage = overlay;
        ResolveReferences();
    }

    private void ResolveReferences()
    {
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }

        if (overlayImage == null)
        {
            overlayImage = GetComponentInChildren<Image>(true);
        }
    }

    /// <summary>Instantly makes the screen black without animation.</summary>
    public void SetOpaque()
    {
        StopFade();
        ApplyAlpha(1f);
    }

    /// <summary>Fades from the current alpha to transparent. onComplete is optional.</summary>
    public void FadeIn(float duration)
    {
        StartFade(0f, duration, null);
    }

    public void FadeIn(float duration, Action onComplete)
    {
        StartFade(0f, duration, onComplete);
    }

    /// <summary>Fades from the current alpha to solid black, then invokes onComplete.</summary>
    public void FadeOut(float duration, Action onComplete)
    {
        StartFade(1f, duration, onComplete);
    }

    private void StartFade(float targetAlpha, float duration, Action onComplete)
    {
        ResolveReferences();

        if (canvasGroup == null || overlayImage == null)
        {
            Debug.LogWarning("[ScreenFader] Missing CanvasGroup or overlay Image; fading skipped.", this);
            if (onComplete != null)
            {
                onComplete();
            }
            return;
        }

        StopFade();
        fadeRoutine = StartCoroutine(FadeRoutine(targetAlpha, Mathf.Max(0.01f, duration), onComplete));
    }

    private IEnumerator FadeRoutine(float targetAlpha, float duration, Action onComplete)
    {
        IsFading = true;
        overlayImage.raycastTarget = true;
        canvasGroup.blocksRaycasts = true;

        float startAlpha = canvasGroup.alpha;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, t);
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
        bool stillVisible = targetAlpha > 0.001f;
        overlayImage.raycastTarget = stillVisible;
        canvasGroup.blocksRaycasts = stillVisible;

        fadeRoutine = null;
        IsFading = false;

        if (onComplete != null)
        {
            onComplete();
        }
    }

    private void StopFade()
    {
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
            fadeRoutine = null;
        }

        IsFading = false;
    }

    private void ApplyAlpha(float alpha)
    {
        if (canvasGroup == null)
        {
            return;
        }

        canvasGroup.alpha = alpha;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = alpha > 0.001f;

        if (overlayImage != null)
        {
            overlayImage.raycastTarget = alpha > 0.001f;
        }
    }
}
