using System;
using UnityEngine;

/// <summary>Every vibration in the game, from least to most important. A weaker one never cuts off a stronger one.</summary>
public enum HapticCue { Tap, VaultPayout, GateClaimed, VaultBanked, BossSlam, ShieldBreak, SquadHit, SecondWind, Victory, Defeat }

/// <summary>
/// Short vibrations through Android's own VibrationEffect. Every effect is built once at startup, so playing one
/// allocates nothing. Does nothing on other platforms, in headless runs, or when the player has turned vibration off.
/// </summary>
public static class HapticsManager
{
    private struct Pattern
    {
        /// <summary>Milliseconds, starting with a vibration and then alternating with pauses.</summary>
        public long[] timings;
        /// <summary>0 to 255 for each timing. 0 is a pause.</summary>
        public int[] amplitudes;
        public float seconds;
        public float minInterval;
    }

    private static readonly Pattern[] patterns = new Pattern[Enum.GetValues(typeof(HapticCue)).Length];
    private static readonly float[] nextPlayTime = new float[patterns.Length];
    private static bool isOn;
    private static HapticCue playing;
    private static float playingUntil;

#if !SWARM_SIM
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Install()
    {
        isOn = false;
        if (Application.isBatchMode) return;

        Array.Clear(nextPlayTime, 0, nextPlayTime.Length);
        playingUntil = 0f;
        Define(HapticCue.Tap, 0.04f, new long[] { 12 }, new[] { 70 });
        Define(HapticCue.VaultPayout, 0.16f, new long[] { 14 }, new[] { 90 });
        Define(HapticCue.GateClaimed, 0.08f, new long[] { 28 }, new[] { 170 });
        Define(HapticCue.VaultBanked, 0.2f, new long[] { 22, 50, 22, 50, 45 }, new[] { 120, 0, 160, 0, 220 }); // Coins, then the lid.
        Define(HapticCue.BossSlam, 0.2f, new long[] { 60, 90, 90 }, new[] { 200, 110, 45 }); // A thud that rolls away.
        Define(HapticCue.ShieldBreak, 0.1f, new long[] { 18, 28, 18, 28, 18 }, new[] { 220, 0, 150, 0, 90 }); // Glass.
        Define(HapticCue.SquadHit, 0.1f, new long[] { 80 }, new[] { 255 });
        Define(HapticCue.SecondWind, 0.5f, new long[] { 45, 90, 65, 170, 45, 90, 110 }, new[] { 120, 0, 190, 0, 160, 0, 255 }); // Two heartbeats.
        Define(HapticCue.Victory, 0.5f, new long[] { 35, 70, 35, 70, 140 }, new[] { 140, 0, 180, 0, 255 });
        Define(HapticCue.Defeat, 0.5f, new long[] { 140, 60, 150, 170 }, new[] { 230, 0, 140, 60 }); // Sinks away.
        ConnectVibrator();

        ReadSettings();
        GameSettings.Changed += ReadSettings;
    }

    private static void Define(HapticCue cue, float minInterval, long[] timings, int[] amplitudes)
    {
        long total = 0;
        foreach (long timing in timings) total += timing;
        patterns[(int)cue] = new Pattern { timings = timings, amplitudes = amplitudes, seconds = total / 1000f, minInterval = minInterval };
    }

    private static void ReadSettings() => isOn = GameSettings.IsVibrationOn;
#endif

    /// <summary>Safe from anywhere, as often as you like.</summary>
    public static void Play(HapticCue cue)
    {
        if (!isOn) return;

        // Real time, because the run-end screen stops the game clock.
        float now = Time.unscaledTime;
        if (now < nextPlayTime[(int)cue] || (now < playingUntil && cue < playing)) return;

        nextPlayTime[(int)cue] = now + patterns[(int)cue].minInterval;
        playingUntil = now + patterns[(int)cue].seconds;
        playing = cue;
        Vibrate(cue);
    }

    // The phone
    #region
#if UNITY_ANDROID && !UNITY_EDITOR && !SWARM_SIM
    private const int ANDROID_12 = 31; // Where VibratorManager took over from the old vibrator service.

    private static readonly AndroidJavaObject[] effects = new AndroidJavaObject[patterns.Length];
    private static readonly jvalue[] arguments = new jvalue[1];
    private static AndroidJavaObject vibrator;
    private static IntPtr vibrateMethod;

    private static void ConnectVibrator()
    {
        try
        {
            using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            using (var effect = new AndroidJavaClass("android.os.VibrationEffect"))
            {
                AndroidJavaObject found = FindVibrator(activity, version.GetStatic<int>("SDK_INT"));
                if (found == null || !found.Call<bool>("hasVibrator")) return;

                for (int i = 0; i < patterns.Length; i++) effects[i] = CreateEffect(effect, patterns[i]);
                vibrateMethod = AndroidJNIHelper.GetMethodID(found.GetRawClass(), "vibrate", "(Landroid/os/VibrationEffect;)V");
                vibrator = found;
            }
        }
        catch (Exception error)
        {
            Debug.LogWarning("No vibration on this phone: " + error.Message);
        }
    }

    private static AndroidJavaObject FindVibrator(AndroidJavaObject activity, int apiLevel)
    {
        if (apiLevel < ANDROID_12) return activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
        using (var manager = activity.Call<AndroidJavaObject>("getSystemService", "vibrator_manager"))
        {
            return manager?.Call<AndroidJavaObject>("getDefaultVibrator");
        }
    }

    private static AndroidJavaObject CreateEffect(AndroidJavaClass effect, Pattern pattern)
    {
        return pattern.timings.Length == 1
            ? effect.CallStatic<AndroidJavaObject>("createOneShot", pattern.timings[0], pattern.amplitudes[0])
            : effect.CallStatic<AndroidJavaObject>("createWaveform", pattern.timings, pattern.amplitudes, -1);
    }

    // Straight through JNI: AndroidJavaObject.Call would allocate its argument list every time.
    private static void Vibrate(HapticCue cue)
    {
        if (vibrator == null) return;
        arguments[0].l = effects[(int)cue].GetRawObject();
        AndroidJNI.CallVoidMethod(vibrator.GetRawObject(), vibrateMethod, arguments);
        if (AndroidJNI.ExceptionOccurred() == IntPtr.Zero) return;

        // Such as a missing permission. It would fail every time, so give up on it.
        AndroidJNI.ExceptionDescribe();
        AndroidJNI.ExceptionClear();
        vibrator = null;
    }
#else
    private static void ConnectVibrator() { }
    private static void Vibrate(HapticCue cue) { }
#endif
    #endregion
}