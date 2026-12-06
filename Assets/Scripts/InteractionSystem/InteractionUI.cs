using System.Collections;
using TMPro;
using UnityEngine;

public class InteractionUI : MonoBehaviour
{
    [SerializeField] private PlayerInteraction player;
    [SerializeField] private TextMeshProUGUI promptText;

    private IInteractable current;
    private bool isWarmingUp = true;

    private void Awake()
    {
        if (player == null)
        {
            player = FindFirstObjectByType<PlayerInteraction>();
        }

        if (promptText == null)
        {
            promptText = GetComponentInChildren<TextMeshProUGUI>(true);
        }

        if (promptText != null)
        {
            promptText.raycastTarget = false;
            promptText.text = string.Empty;
            promptText.enabled = false;
        }
    }

    // Render the prompt once with an invisible color so TextMeshPro compiles its
    // material/shader before gameplay. Without this, the first prompt causes a
    // frame hitch that Cinemachine turns into a one-frame camera snap.
    private IEnumerator Start()
    {
        if (promptText == null)
        {
            isWarmingUp = false;
            yield break;
        }

        Color originalColor = promptText.color;
        promptText.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);
        promptText.text = "Gunakan Keypad [E]";
        promptText.enabled = true;
        promptText.ForceMeshUpdate();

        yield return null;

        promptText.text = string.Empty;
        promptText.enabled = false;
        promptText.color = originalColor;
        isWarmingUp = false;
    }

    private void Update()
    {
        if (isWarmingUp || player == null || promptText == null)
        {
            return;
        }

        IInteractable target = player.Current;

        if (ReferenceEquals(target, current))
        {
            return;
        }

        current = target;

        if (target != null)
        {
            promptText.text = target.GetPrompt();
            promptText.enabled = true;
        }
        else
        {
            promptText.text = string.Empty;
            promptText.enabled = false;
        }
    }
}
