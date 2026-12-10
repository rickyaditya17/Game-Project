using UnityEngine;

/// <summary>
/// Memutar napas berat secara loop saat stamina habis (<= 0),
/// lalu berhenti saat stamina kembali ke setengah (>= 50%).
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class StaminaBreathingAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController player;
    [SerializeField] private AudioClip breathingClip;

    [Header("Thresholds (0-1)")]
    [SerializeField, Range(0f, 1f)] private float startThreshold = 0f;
    [SerializeField, Range(0f, 1f)] private float stopThreshold = 0.5f;

    private AudioSource audioSource;
    private bool isBreathing;

    private void Awake()
    {
        if (player == null)
        {
            player = GetComponentInParent<PlayerController>();
        }

        if (player == null)
        {
            player = FindFirstObjectByType<PlayerController>();
        }

        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = true;
        audioSource.spatialBlend = 0f;
        audioSource.clip = breathingClip;
    }

    private void OnDisable()
    {
        isBreathing = false;

        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }

    private void Update()
    {
        if (player == null || audioSource == null || breathingClip == null)
        {
            return;
        }

        float stamina01 = player.Stamina01;

        if (!isBreathing)
        {
            if (stamina01 <= startThreshold)
            {
                isBreathing = true;

                if (!audioSource.isPlaying)
                {
                    audioSource.clip = breathingClip;
                    audioSource.Play();
                }
            }

            return;
        }

        if (stamina01 >= stopThreshold)
        {
            isBreathing = false;

            if (audioSource.isPlaying)
            {
                audioSource.Stop();
            }
        }
    }
}
