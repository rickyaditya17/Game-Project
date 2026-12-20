using UnityEngine;

/// <summary>
/// Centralized gameplay settings. Values are persisted immediately with PlayerPrefs
/// so other systems (camera look, audio) can read them from anywhere.
/// </summary>
public static class GameSettings
{
    private const string MasterVolumeKey = "MasterVolume";
    private const string MouseSensitivityKey = "MouseSensitivity";
    private const string LegacyMasterVolumeKey = "settings.masterVolume";
    private const string LegacyMouseSensitivityKey = "settings.mouseSensitivity";

    public const float DefaultMasterVolume = 1f;
    public const float DefaultMouseSensitivity = 1f;
    public const float MinMouseSensitivity = 0.1f;
    public const float MaxMouseSensitivity = 5f;

    private static bool migrationChecked;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplySavedVolumeOnBoot()
    {
        MigrateLegacyKeys();
        ApplyMasterVolume(MasterVolume);
    }

    /// <summary>0..1, applied directly to AudioListener.volume and saved on every change.</summary>
    public static float MasterVolume
    {
        get
        {
            MigrateLegacyKeys();
            return Mathf.Clamp01(PlayerPrefs.GetFloat(MasterVolumeKey, DefaultMasterVolume));
        }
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
            MigrateLegacyKeys();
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

    /// <summary>Re-applies persisted runtime state (called when menus start).</summary>
    public static void Load()
    {
        MigrateLegacyKeys();
        ApplyMasterVolume(MasterVolume);
    }

    /// <summary>Flushes all pending PlayerPrefs writes to disk.</summary>
    public static void Save()
    {
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Moves values saved by older builds (settings.* keys) to the shared keys
    /// used by both the Main Menu settings and the in-game Pause Menu.
    /// </summary>
    private static void MigrateLegacyKeys()
    {
        if (migrationChecked)
        {
            return;
        }

        migrationChecked = true;

        bool changed = false;

        if (!PlayerPrefs.HasKey(MasterVolumeKey) && PlayerPrefs.HasKey(LegacyMasterVolumeKey))
        {
            float legacyVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(LegacyMasterVolumeKey, DefaultMasterVolume));
            PlayerPrefs.SetFloat(MasterVolumeKey, legacyVolume);
            changed = true;
        }

        if (!PlayerPrefs.HasKey(MouseSensitivityKey) && PlayerPrefs.HasKey(LegacyMouseSensitivityKey))
        {
            float legacySensitivity = Mathf.Clamp(
                PlayerPrefs.GetFloat(LegacyMouseSensitivityKey, DefaultMouseSensitivity),
                MinMouseSensitivity,
                MaxMouseSensitivity);
            PlayerPrefs.SetFloat(MouseSensitivityKey, legacySensitivity);
            changed = true;
        }

        if (changed)
        {
            PlayerPrefs.Save();
        }
    }

    private static void ApplyMasterVolume(float value)
    {
        AudioListener.volume = Mathf.Clamp01(value);
    }
}
