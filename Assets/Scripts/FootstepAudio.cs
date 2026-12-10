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
    [SerializeField, Min(0f)] private float minMoveSpeed = 0.1f;

    [Header("Sound")]
    [SerializeField, Range(0f, 1f)] private float walkVolume = 0.22f;
    [SerializeField, Range(0f, 1f)] private float sprintVolume = 0.32f;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.95f, 1.05f);

    [Header("Gema / Echo")]
    [SerializeField] private bool useEcho = true;
    [SerializeField, Range(0f, 1f)] private float echoWet = 0.42f;
    [SerializeField, Range(0.05f, 0.4f)] private float echoDelay = 0.11f;
    [SerializeField, Range(0f, 0.95f)] private float echoDecay = 0.35f;

    [Header("Gema / Reverb")]
    [SerializeField] private bool useReverb = true;
    [SerializeField, Range(0f, 1f)] private float reverbWet = 0.5f;
    [SerializeField, Range(0.3f, 3f)] private float reverbDecay = 1.2f;

    private AudioSource audioSource;
    private AudioEchoFilter echoFilter;
    private AudioReverbFilter reverbFilter;
    private float stepTimer;
    private bool wasMoving;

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

        ConfigureEcho();
        ConfigureReverb();
    }

    private void ConfigureEcho()
    {
        echoFilter = GetComponent<AudioEchoFilter>();

        if (echoFilter == null)
        {
            echoFilter = gameObject.AddComponent<AudioEchoFilter>();
        }

        echoFilter.enabled = useEcho;
        echoFilter.delay = echoDelay * 1000f;
        echoFilter.decayRatio = echoDecay;
        echoFilter.dryMix = 1f;
        echoFilter.wetMix = useEcho ? echoWet : 0f;
    }

    private void ConfigureReverb()
    {
        reverbFilter = GetComponent<AudioReverbFilter>();

        if (reverbFilter == null)
        {
            reverbFilter = gameObject.AddComponent<AudioReverbFilter>();
        }

        reverbFilter.enabled = useReverb;
        reverbFilter.reverbPreset = AudioReverbPreset.User;
        reverbFilter.dryLevel = 0;
        reverbFilter.room = -1000;
        reverbFilter.roomHF = -400;
        reverbFilter.roomLF = 0;
        reverbFilter.decayTime = reverbDecay;
        reverbFilter.decayHFRatio = 0.7f;
        reverbFilter.reflectionsLevel = -600;
        reverbFilter.reflectionsDelay = 0.02f;
        reverbFilter.reverbDelay = 0.03f;
        reverbFilter.diffusion = 100f;
        reverbFilter.density = 100f;
        reverbFilter.hfReference = 5000f;
        reverbFilter.lfReference = 250f;
        reverbFilter.reverbLevel = Mathf.RoundToInt(Mathf.Lerp(-1600f, 0f, useReverb ? reverbWet : 0f));
    }

    private void Update()
    {
        if (player == null || !player.isActiveAndEnabled)
        {
            stepTimer = 0f;
            wasMoving = false;
            return;
        }

        bool moving = player.IsMoving && player.IsGrounded && player.PlanarSpeed > minMoveSpeed;

        if (!moving)
        {
            wasMoving = false;
            stepTimer = player.IsSprinting ? sprintInterval : walkInterval;
            return;
        }

        if (!wasMoving)
        {
            wasMoving = true;
            stepTimer = player.IsSprinting ? sprintInterval : walkInterval;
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
        if (footstepClips == null || footstepClips.Length == 0)
        {
            return null;
        }

        if (footstepClips.Length == 1)
        {
            return footstepClips[0];
        }

        int startIndex = Random.Range(0, footstepClips.Length);

        for (int i = 0; i < footstepClips.Length; i++)
        {
            AudioClip clip = footstepClips[(startIndex + i) % footstepClips.Length];

            if (clip != null)
            {
                return clip;
            }
        }

        return null;
    }
}
