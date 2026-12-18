using UnityEngine;

/// <summary>
/// Centralized gameplay settings. Values are persisted immediately with PlayerPrefs
/// so other systems (camera look, audio) can read them from anywhere.
/// </summary>
public static class GameSettings
{
    private const string MasterVolumeKey = "settings.masterVolume";
    private const string MouseSensitivityKey = "settings.mouseSensitivity";

    public const float DefaultMasterVolume = 1f;
    public const float DefaultMouseSensitivity = 1f;
    public const float MinMouseSensitivity = 0.1f;
    public const float MaxMouseSensitivity = 5f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplySavedVolumeOnBoot()
    {
        ApplyMasterVolume(PlayerPrefs.GetFloat(MasterVolumeKey, DefaultMasterVolume));
    }

    /// <summary>0..1, applied directly to AudioListener.volume and saved on every change.</summary>
    public static float MasterVolume
    {
        get { return Mathf.Clamp01(PlayerPrefs.GetFloat(MasterVolumeKey, DefaultMasterVolume)); }
        set
        {
            float clamped = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(MasterVolumeKey, clamped);
            PlayerPrefs.Save();
            ApplyMasterVolume(clamped);
        }
    }

    /// <summary>0.1..5 look multiplier. Read this from the player camera rotation script.</summary>
    public static float MouseSensitivity
    {
        get
        {
            return Mathf.Clamp(
                PlayerPrefs.GetFloat(MouseSensitivityKey, DefaultMouseSensitivity),
                MinMouseSensitivity,
                MaxMouseSensitivity);
        }
        set
        {
            float clamped = Mathf.Clamp(value, MinMouseSensitivity, MaxMouseSensitivity);
            PlayerPrefs.SetFloat(MouseSensitivityKey, clamped);
            PlayerPrefs.Save();
        }
    }

    /// <summary>Convenience alias intended to be multiplied with look input.</summary>
    public static float SensitivityMultiplier
    {
        get { return MouseSensitivity; }
    }

    /// <summary>Re-applies persisted runtime state (called when the main menu starts).</summary>
    public static void Load()
    {
        ApplyMasterVolume(MasterVolume);
    }

    private static void ApplyMasterVolume(float value)
    {
        AudioListener.volume = Mathf.Clamp01(value);
    }
}
