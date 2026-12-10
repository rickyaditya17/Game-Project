using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Menampilkan pesan singkat di layar, di tengah agak ke bawah
/// (masih di atas bar stamina). Dipakai sebagai pengganti Debug.Log
/// untuk feedback interaksi yang harus dilihat player.
/// </summary>
public class ScreenMessageUI : MonoBehaviour
{
    private const float DefaultFontSize = 26f;
    private const float DefaultVerticalAnchor = 0.3f; // 0 = bawah, 1 = atas
    private const float DefaultDisplayDuration = 3f;

    [SerializeField] private float fontSize = DefaultFontSize;
    [SerializeField] private float displayDuration = DefaultDisplayDuration;
    [SerializeField, Range(0f, 1f)] private float verticalAnchor = DefaultVerticalAnchor;
    [SerializeField] private float maxWidth = 1200f;
    [SerializeField] private Color textColor = Color.white;
    [SerializeField] private CanvasScaler.ScaleMode scaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;

    private static ScreenMessageUI instance;

    private TextMeshProUGUI messageText;
    private Coroutine hideCoroutine;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        instance = null;
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        BuildUI();
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    /// <summary>
    /// Menampilkan pesan di layar. UI dibuat otomatis saat pertama kali dipakai.
    /// </summary>
    public static void Show(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return;
        }

        if (instance == null)
        {
            GameObject host = new GameObject("ScreenMessageUI");
            instance = host.AddComponent<ScreenMessageUI>();
        }

        instance.Display(message);
    }

    private void Display(string message)
    {
        if (messageText == null)
        {
            BuildUI();
        }

        messageText.text = message;
        messageText.gameObject.SetActive(true);

        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
        }

        hideCoroutine = StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(displayDuration);

        if (messageText != null)
        {
            messageText.text = string.Empty;
            messageText.gameObject.SetActive(false);
        }

        hideCoroutine = null;
    }

    private void BuildUI()
    {
        if (messageText != null)
        {
            return;
        }

        GameObject canvasObject = new GameObject(
            "ScreenMessageCanvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));

        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = scaleMode;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject textObject = new GameObject("MessageText", typeof(RectTransform));
        textObject.transform.SetParent(canvasObject.transform, false);

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, verticalAnchor);
        rect.anchorMax = new Vector2(0.5f, verticalAnchor);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(maxWidth, 60f);

        messageText = textObject.AddComponent<TextMeshProUGUI>();

        if (TMP_Settings.defaultFontAsset != null)
        {
            messageText.font = TMP_Settings.defaultFontAsset;
        }

        messageText.fontSize = fontSize;
        messageText.fontStyle = FontStyles.Bold;
        messageText.alignment = TextAlignmentOptions.Center;
        messageText.color = textColor;
        messageText.raycastTarget = false;

        textObject.SetActive(false);
    }
}
