using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class FootstepAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController player;
    [SerializeField] private AudioClip[] footstepClips;

    [Header("Timing")]
    [SerializeField] private float walkInterval = 0.5f;
    [SerializeField] private float sprintInterval = 0.32f;

    [Header("Sound")]
    [SerializeField, Range(0f, 1f)] private float walkVolume = 0.22f;
    [SerializeField, Range(0f, 1f)] private float sprintVolume = 0.32f;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.92f, 1.08f);

    private AudioSource audioSource;
    private AudioClip[] generatedClips;
    private float stepTimer;

    private void Awake()
    {
        if (player == null)
        {
            player = GetComponent<PlayerController>();
        }

        if (player == null)
        {
            player = FindFirstObjectByType<PlayerController>();
        }

        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        if (footstepClips == null || footstepClips.Length == 0)
        {
            generatedClips = new AudioClip[]
            {
                CreateFootstepClip("Footstep_A", 17),
                CreateFootstepClip("Footstep_B", 43),
                CreateFootstepClip("Footstep_C", 91)
            };
        }
    }

    private void Update()
    {
        if (player == null || !player.isActiveAndEnabled || !player.IsMoving || !player.IsGrounded)
        {
            stepTimer = 0f;
            return;
        }

        stepTimer -= Time.deltaTime;

        if (stepTimer > 0f)
        {
            return;
        }

        PlayFootstep();
        stepTimer = player.IsSprinting ? sprintInterval : walkInterval;
    }

    private void PlayFootstep()
    {
        AudioClip clip = PickClip();

        if (clip == null)
        {
            return;
        }

        audioSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
        audioSource.PlayOneShot(clip, player.IsSprinting ? sprintVolume : walkVolume);
    }

    private AudioClip PickClip()
    {
        if (generatedClips != null && generatedClips.Length > 0)
        {
            return generatedClips[Random.Range(0, generatedClips.Length)];
        }

        if (footstepClips != null && footstepClips.Length > 0)
        {
            return footstepClips[Random.Range(0, footstepClips.Length)];
        }

        return null;
    }

    private static AudioClip CreateFootstepClip(string clipName, int seed)
    {
        const int sampleRate = 44100;
        const float duration = 0.18f;
        int sampleCount = Mathf.CeilToInt(sampleRate * duration);
        float[] samples = new float[sampleCount];
        System.Random random = new System.Random(seed);

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = Mathf.Exp(-t * 26f);
            float thump = Mathf.Sin(2f * Mathf.PI * 72f * t) * Mathf.Exp(-t * 16f);
            float noise = ((float)random.NextDouble() * 2f - 1f) * Mathf.Exp(-t * 45f);
            samples[i] = Mathf.Clamp((thump * 0.65f + noise * 0.35f) * envelope, -1f, 1f);
        }

        AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
