using UnityEngine;

/// <summary>
/// The graphics choices on a phone. Each is a quality level with its own render pipeline asset, in Project Settings.
/// PC has a single level, so there the choice is hidden.
/// </summary>
public static class GraphicsPresets
{
    // The names of the quality levels. Medium is the one every phone starts with.
    private static readonly string[] LEVELS = { "Mobile Low", "Mobile", "Mobile High", "Mobile Ultra" };
    private static readonly string[] NAMES = { "LOW", "MEDIUM", "HIGH", "ULTRA" };
    public const int COUNT = 4;
    public const int DEFAULT = 1;

    /// <summary>Also in the Editor, so the Settings page can be tested there.</summary>
    public static bool AreAvailable => Application.isMobilePlatform || Application.isEditor;

    public static string Name(int preset) => NAMES[preset];

    /// <summary>Switches to the saved choice. Takes a moment, so only call it from a menu or at startup.</summary>
    public static void Apply()
    {
        if (!AreAvailable) return;
        int level = System.Array.IndexOf(QualitySettings.names, LEVELS[GameSettings.Graphics]);
        if (level >= 0 && level != QualitySettings.GetQualityLevel()) QualitySettings.SetQualityLevel(level, true);
    }
}
