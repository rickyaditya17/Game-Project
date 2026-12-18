using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Animates a dark-neumorphic button on hover / press. Intended for menu buttons
/// that already have a UnityEngine.UI.Button on the same GameObject.
/// Only scale and colors are animated so the button stays compatible with LayoutGroups.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Button))]
public class NeumorphicButton : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("References")]
    [SerializeField] private RectTransform animatedRoot;
    [SerializeField] private Image faceImage;
    [SerializeField] private Image glowImage;
    [SerializeField] private TMP_Text label;
    [SerializeField] private Button button;

    [Header("Motion")]
    [SerializeField] private float hoverScale = 1.03f;
    [SerializeField] private float pressedScale = 0.97f;
    [SerializeField] private float transitionDuration = 0.16f;

    [Header("Colors")]
    [SerializeField] private Color glowIdleColor = new Color(0.20f, 0.20f, 0.17f, 0.45f);
    [SerializeField] private Color glowHoverColor = new Color(0.898f, 0.847f, 0.561f, 0.80f);

    private Vector3 scaleFrom;
    private Vector3 scaleTo;
    private Color faceFrom;
    private Color faceTo;
    private Color glowFrom;
    private Color glowTo;
    private Color labelFrom;
    private Color labelTo;

    private Color faceIdle;
    private Color labelIdle;
    private float progress = 1f;
    private bool animating;
    private bool hovered;
    private bool pressed;

    private void Awake()
    {
        ResolveReferences();
        CaptureIdleState();
        ApplyIdleImmediate();
    }

    /// <summary>Used by the scene builder to wire the generated hierarchy.</summary>
    public void Bind(RectTransform root, Image face, TMP_Text labelText, Image glow, Button targetButton)
    {
        animatedRoot = root;
        faceImage = face;
        label = labelText;
        glowImage = glow;
        button = targetButton;
        CaptureIdleState();
        ApplyIdleImmediate();
    }

    private void ResolveReferences()
    {
        if (button == null)
        {
            button = GetComponent<Button>();
        }

        if (animatedRoot == null)
        {
            animatedRoot = transform as RectTransform;
        }
    }

    private void CaptureIdleState()
    {
        if (faceImage != null)
        {
            faceIdle = faceImage.color;
        }

        if (label != null)
        {
            labelIdle = label.color;
        }
    }

    private void ApplyIdleImmediate()
    {
        if (animatedRoot != null)
        {
            animatedRoot.localScale = Vector3.one;
        }

        if (faceImage != null)
        {
            faceImage.color = faceIdle;
        }

        if (glowImage != null)
        {
            glowImage.color = glowIdleColor;
        }

        if (label != null)
        {
            label.color = labelIdle;
        }

        animating = false;
        progress = 1f;
    }

    private void Update()
    {
        if (!animating || animatedRoot == null || faceImage == null || label == null)
        {
            return;
        }

        progress = Mathf.Min(1f, progress + Time.unscaledDeltaTime / Mathf.Max(0.0001f, transitionDuration));
        float t = Mathf.SmoothStep(0f, 1f, progress);

        animatedRoot.localScale = Vector3.LerpUnclamped(scaleFrom, scaleTo, t);
        faceImage.color = Color.Lerp(faceFrom, faceTo, t);
        label.color = Color.Lerp(labelFrom, labelTo, t);

        if (glowImage != null)
        {
            glowImage.color = Color.Lerp(glowFrom, glowTo, t);
        }

        if (progress >= 1f)
        {
            animating = false;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hovered = true;
        RefreshTargets();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovered = false;
        pressed = false;
        RefreshTargets();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        pressed = true;
        RefreshTargets();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        pressed = false;
        RefreshTargets();
    }

    private void OnDisable()
    {
        hovered = false;
        pressed = false;
        ApplyIdleImmediate();
    }

    private void RefreshTargets()
    {
        bool interactable = button == null || button.interactable;

        if (!interactable)
        {
            SetTargets(1f, faceIdle, labelIdle, glowIdleColor);
            return;
        }

        if (pressed)
        {
            Color pressedFace = Color.Lerp(faceIdle, Color.black, 0.28f);
            Color pressedLabel = Color.Lerp(labelIdle, Color.black, 0.15f);
            SetTargets(pressedScale, pressedFace, pressedLabel, glowIdleColor);
            return;
        }

        if (hovered)
        {
            Color hoverFace = Color.Lerp(faceIdle, Color.white, 0.08f);
            Color hoverLabel = Color.Lerp(labelIdle, Color.white, 0.85f);
            SetTargets(hoverScale, hoverFace, hoverLabel, glowHoverColor);
            return;
        }

        SetTargets(1f, faceIdle, labelIdle, glowIdleColor);
    }

    private void SetTargets(float targetScale, Color targetFace, Color targetLabel, Color targetGlow)
    {
        if (animatedRoot != null)
        {
            scaleFrom = animatedRoot.localScale;
            scaleTo = new Vector3(targetScale, targetScale, 1f);
        }

        if (faceImage != null)
        {
            faceFrom = faceImage.color;
            faceTo = targetFace;
        }

        if (label != null)
        {
            labelFrom = label.color;
            labelTo = targetLabel;
        }

        if (glowImage != null)
        {
            glowFrom = glowImage.color;
            glowTo = targetGlow;
        }

        progress = 0f;
        animating = true;
    }
}
