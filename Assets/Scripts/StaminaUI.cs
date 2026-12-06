using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StaminaUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController player;

    [Header("Layout")]
    [SerializeField] private Vector2 barSize = new Vector2(340f, 16f);
    [SerializeField] private float bottomOffset = 34f;

    [Header("Colors")]
    [SerializeField] private Color fullColor = new Color(0.32f, 0.9f, 0.45f, 1f);
    [SerializeField] private Color lowColor = new Color(0.95f, 0.3f, 0.2f, 1f);
    [SerializeField] private Color backgroundColor = new Color(0f, 0f, 0f, 0.55f);

    private RectTransform fillRect;
    private Image fillImage;

    private void Awake()
    {
        if (player == null)
        {
            player = FindFirstObjectByType<PlayerController>();
        }

        BuildBar();
    }

    private void Update()
    {
        if (player == null || fillRect == null || fillImage == null)
        {
            return;
        }

        float value = Mathf.Clamp01(player.Stamina01);
        fillRect.anchorMax = new Vector2(value, 1f);
        fillRect.offsetMax = new Vector2(-2f, -2f);

        float colorT = Mathf.InverseLerp(0f, 0.3f, value);
        fillImage.color = Color.Lerp(lowColor, fullColor, colorT);
    }

    private void BuildBar()
    {
        Canvas canvas = GetComponent<Canvas>();

        if (canvas == null)
        {
            canvas = FindFirstObjectByType<Canvas>();
        }

        if (canvas == null)
        {
            GameObject canvasObject = new GameObject(
                "StaminaCanvas",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));

            canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
        }

        RectTransform barRoot = CreateRect("StaminaBar", canvas.transform);
        barRoot.anchorMin = new Vector2(0.5f, 0f);
        barRoot.anchorMax = new Vector2(0.5f, 0f);
        barRoot.pivot = new Vector2(0.5f, 0f);
        barRoot.anchoredPosition = new Vector2(0f, bottomOffset);
        barRoot.sizeDelta = barSize;

        Image background = barRoot.gameObject.AddComponent<Image>();
        background.color = backgroundColor;
        background.raycastTarget = false;

        fillRect = CreateRect("Fill", barRoot);
        fillRect.anchorMin = new Vector2(0f, 0f);
        fillRect.anchorMax = new Vector2(1f, 1f);
        fillRect.offsetMin = new Vector2(2f, 2f);
        fillRect.offsetMax = new Vector2(-2f, -2f);

        fillImage = fillRect.gameObject.AddComponent<Image>();
        fillImage.color = fullColor;
        fillImage.raycastTarget = false;

        RectTransform labelRect = CreateRect("Label", canvas.transform);
        labelRect.anchorMin = new Vector2(0.5f, 0f);
        labelRect.anchorMax = new Vector2(0.5f, 0f);
        labelRect.pivot = new Vector2(0.5f, 0f);
        labelRect.anchoredPosition = new Vector2(0f, bottomOffset + barSize.y + 4f);
        labelRect.sizeDelta = new Vector2(barSize.x, 18f);

        TextMeshProUGUI label = labelRect.gameObject.AddComponent<TextMeshProUGUI>();
        if (TMP_Settings.defaultFontAsset != null)
        {
            label.font = TMP_Settings.defaultFontAsset;
        }

        label.text = "STAMINA";
        label.fontSize = 14f;
        label.alignment = TextAlignmentOptions.Center;
        label.color = new Color(1f, 1f, 1f, 0.8f);
        label.raycastTarget = false;
    }

    private static RectTransform CreateRect(string name, Transform parent)
    {
        GameObject gameObject = new GameObject(name, typeof(RectTransform));
        gameObject.layer = parent.gameObject.layer;
        gameObject.transform.SetParent(parent, false);
        return gameObject.GetComponent<RectTransform>();
    }
}
