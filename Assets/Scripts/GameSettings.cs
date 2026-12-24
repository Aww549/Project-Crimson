using System;
using UnityEngine;

/// <summary>The player's own preferences. Kept in PlayerPrefs, so they are never part of the save file.</summary>
public static class GameSettings
{
    private const string SFX_VOLUME = "TheLastMile.SfxVolume";
    private const string MUSIC_VOLUME = "TheLastMile.MusicVolume";
    private const string SFX_MUTED = "TheLastMile.SfxMuted";
    private const string MUSIC_MUTED = "TheLastMile.MusicMuted";
    private const string SHAKE_REDUCED = "TheLastMile.ShakeReduced";
    private const string FLASH_REDUCED = "TheLastMile.FlashReduced";
    private const string VIBRATION_OFF = "TheLastMile.VibrationOff";
    private const string GRAPHICS = "TheLastMile.Graphics";

    private const float DEFAULT_SFX_VOLUME = 0.8f;
    private const float DEFAULT_MUSIC_VOLUME = 0.6f;

    /// <summary>Raised after any setting changes.</summary>
    public static event Action Changed;

    // Read on every hit, and PlayerPrefs is slow.
    private static bool? isFlashReduced;

    public static float SfxVolume
    {
        get => PlayerPrefs.GetFloat(SFX_VOLUME, DEFAULT_SFX_VOLUME);
        set => SetVolume(SFX_VOLUME, value);
    }

    public static float MusicVolume
    {
        get => PlayerPrefs.GetFloat(MUSIC_VOLUME, DEFAULT_MUSIC_VOLUME);
        set => SetVolume(MUSIC_VOLUME, value);
    }

    public static bool IsSfxMuted
    {
        get => PlayerPrefs.GetInt(SFX_MUTED, 0) == 1;
        set => SetFlag(SFX_MUTED, value);
    }

    public static bool IsMusicMuted
    {
        get => PlayerPrefs.GetInt(MUSIC_MUTED, 0) == 1;
        set => SetFlag(MUSIC_MUTED, value);
    }

    /// <summary>For players who get motion sick.</summary>
    public static bool IsShakeReduced
    {
        get => PlayerPrefs.GetInt(SHAKE_REDUCED, 0) == 1;
        set => SetFlag(SHAKE_REDUCED, value);
    }

    /// <summary>For players who are sensitive to flashing. Softer colors, and fewer flashes in a row.</summary>
    public static bool IsFlashReduced
    {
        get
        {
            if (!isFlashReduced.HasValue) isFlashReduced = PlayerPrefs.GetInt(FLASH_REDUCED, 0) == 1;
            return isFlashReduced.Value;
        }
        set
        {
            isFlashReduced = value;
            SetFlag(FLASH_REDUCED, value);
        }
    }

    /// <summary>One of GraphicsPresets. Only phones use it.</summary>
    public static int Graphics
    {
        get => Mathf.Clamp(PlayerPrefs.GetInt(GRAPHICS, GraphicsPresets.DEFAULT), 0, GraphicsPresets.COUNT - 1);
        set
        {
            PlayerPrefs.SetInt(GRAPHICS, value);
            Save();
        }
    }

    public static bool IsVibrationOn
    {
        get => PlayerPrefs.GetInt(VIBRATION_OFF, 0) == 0;
        set => SetFlag(VIBRATION_OFF, !value);
    }

    // Statics outlive Play Mode when the Editor skips its domain reload.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset()
    {
        Changed = null;
        isFlashReduced = null;
    }

    private static void SetVolume(string key, float value)
    {
        PlayerPrefs.SetFloat(key, Mathf.Clamp01(value));
        Save();
    }

    private static void SetFlag(string key, bool value)
    {
        PlayerPrefs.SetInt(key, value ? 1 : 0);
        Save();
    }

    // At once, because phones close apps without warning.
    private static void Save()
    {
        PlayerPrefs.Save();
        Changed?.Invoke();
    }
}
