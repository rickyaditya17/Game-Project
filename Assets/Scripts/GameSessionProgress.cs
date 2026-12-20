using UnityEngine;

/// <summary>
/// In-memory progress for the current play session only. It survives scene loads
/// (Main Menu <-> Gameplay) but is cleared when the application / Play Mode restarts
/// or when the player exits from the Main Menu.
/// </summary>
public static class GameSessionProgress
{
    public static bool HasProgress { get; private set; }
    public static string PuzzleCode { get; private set; } = string.Empty;
    public static bool HasKey { get; private set; }
    public static bool HasUsedKey { get; private set; }
    public static bool PasswordCorrect { get; private set; }
    public static bool DoorOpen { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlayStart()
    {
        Clear();
    }

    public static void Save(
        string puzzleCode,
        bool hasKey,
        bool hasUsedKey,
        bool passwordCorrect,
        bool doorOpen)
    {
        PuzzleCode = puzzleCode ?? string.Empty;
        HasKey = hasKey;
        HasUsedKey = hasUsedKey;
        PasswordCorrect = passwordCorrect;
        DoorOpen = doorOpen;
        HasProgress = true;
    }

    public static void Clear()
    {
        HasProgress = false;
        PuzzleCode = string.Empty;
        HasKey = false;
        HasUsedKey = false;
        PasswordCorrect = false;
        DoorOpen = false;
    }
}
