using System;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Plays every sound and the music, and lives outside every scene. All calls are safe from anywhere: with no
/// manager they do nothing. There is never one in a swarm build or a headless run.
/// </summary>
public class AudioManager : MonoBehaviour
{
    private const int VOICES = 16;
    private const float MUSIC_FADE_SECONDS = 1f;
    private const float DUCKED_MUSIC = 0.35f;
    private const float LOOP_FADE_SECONDS = 0.5f;
    // How early a repeat is lined up. Long enough for the file to be read, and to survive a slow frame.
    private const float LOOP_PREPARE_SECONDS = 2f;

    // Shots per second of a lone leader, and of a full squad in Overdrive.
    private const float CALM_FIRE_RATE = 2.3f;
    private const float INTENSE_FIRE_RATE = 10.7f;
    // Faster fire is quieter per shot, so the total stays about as loud.
    private const float INTENSE_GUN_VOLUME = 0.55f;
    private const float INTENSE_GUN_PITCH = 1.12f;

    private struct Voice
    {
        public AudioSource source;
        public SoundEntry sound;
        public float startTime;
    }

    private static AudioManager instance;

    private readonly Voice[] voices = new Voice[VOICES];
    private readonly SoundEntry[] sounds = new SoundEntry[Enum.GetValues(typeof(SoundId)).Length];
    private readonly MusicEntry[] tracks = new MusicEntry[Enum.GetValues(typeof(MusicTrack)).Length];
    private readonly float[] nextPlayTime = new float[Enum.GetValues(typeof(SoundId)).Length];

    // The two sources take turns, so one can fade out while the other fades in.
    private readonly AudioSource[] musicSources = new AudioSource[2];
    private readonly MusicEntry[] musicPlaying = new MusicEntry[2];
    private readonly float[] musicFade = new float[2];
    private int activeMusic;
    // While a track repeats, both sources play it: the idle one takes over at loopStart.
    private bool isRepeating;
    private double repeatTime;
    private AudioListener bootListener;
    private bool isDucked;

    // Never UnityEngine.Random: spawns share that, so a sound would change which game a swarm seed plays.
    private readonly System.Random random = new System.Random();

    private float sfxVolume;
    private float musicVolume;

    // Setup
    #region
#if !SWARM_SIM
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Install()
    {
        if (Application.isBatchMode) return;
        var bank = Resources.Load<SoundBank>(SoundBank.RESOURCE_PATH);
        if (bank == null)
        {
            Debug.LogWarning($"No sound: there is no SoundBank at Resources/{SoundBank.RESOURCE_PATH}.");
            return;
        }

        instance = new GameObject("AudioManager").AddComponent<AudioManager>();
        DontDestroyOnLoad(instance.gameObject);
        instance.Load(bank);
    }
#endif

    private void Load(SoundBank bank)
    {
        foreach (SoundEntry sound in bank.sounds) sounds[(int)sound.id] = sound;
        foreach (MusicEntry entry in bank.music) tracks[(int)entry.track] = entry;

        for (int i = 0; i < VOICES; i++) voices[i].source = AddSource();
        for (int i = 0; i < musicSources.Length; i++)
        {
            musicSources[i] = AddSource();
            musicSources[i].priority = 0; // Unity's highest: a phone short on voices must not drop the music.
        }

        // The Initialization scene has no camera, so nothing there listens.
        bootListener = gameObject.AddComponent<AudioListener>();

        ReadSettings();
        GameSettings.Changed += ReadSettings;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // Everything is 2D, so nothing depends on where the camera is.
    private AudioSource AddSource()
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        return source;
    }

    void OnDestroy()
    {
        GameSettings.Changed -= ReadSettings;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (instance == this) instance = null;
    }

    private void ReadSettings()
    {
        sfxVolume = GameSettings.IsSfxMuted ? 0f : GameSettings.SfxVolume;
        musicVolume = GameSettings.IsMusicMuted ? 0f : GameSettings.MusicVolume;
        if (sfxVolume > 0f) return;
        foreach (Voice voice in voices) voice.source.Stop();
    }

    // The Sanctuary overlay is additive and keeps the music of the scene below it.
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Additive) return;
        isDucked = false;
        // Every camera has its own listener, and there must never be two.
        bootListener.enabled = Camera.allCamerasCount == 0;
        if (scene.name == SceneTransitionManager.MENU_SCENE) StartMusic(MusicTrack.Menu);
        else if (scene.name == SceneTransitionManager.CAMP_SCENE) StartMusic(MusicTrack.Sanctuary);
        else if (scene.name == SceneTransitionManager.HIGHWAY_SCENE) StartMusic(MusicTrack.Highway);
    }
    #endregion

    // For the rest of the game
    #region
    public static void Play(SoundId id)
    {
        if (instance != null) instance.PlaySound(id, 1f, 1f);
    }

    /// <summary>One rifle shot. Sounds more urgent, but not louder, the faster the squad fires.</summary>
    public static void PlayGunfire(float shotsPerSecond)
    {
        if (instance == null) return;
        float intensity = Mathf.InverseLerp(CALM_FIRE_RATE, INTENSE_FIRE_RATE, shotsPerSecond);
        instance.PlaySound(SoundId.Gunfire, Mathf.Lerp(1f, INTENSE_GUN_VOLUME, intensity), Mathf.Lerp(1f, INTENSE_GUN_PITCH, intensity));
    }

    /// <summary>Crossfades to a track. Does nothing if it is already playing. Scenes choose their own when they load.</summary>
    public static void PlayMusic(MusicTrack track)
    {
        if (instance != null) instance.StartMusic(track);
    }

    /// <summary>Plays the end-of-run sting, and holds the music back until the next scene.</summary>
    public static void PlayRunEnd(bool victory)
    {
        if (instance == null) return;
        instance.isDucked = true;
        instance.PlaySound(victory ? SoundId.Victory : SoundId.Defeat, 1f, 1f);
    }
    #endregion

    // Sound effects
    #region
    private void PlaySound(SoundId id, float volume, float pitch)
    {
        SoundEntry sound = sounds[(int)id];
        if (sfxVolume <= 0f || sound == null || sound.clips.Length == 0) return;

        // Real time, because the run-end screen stops the game clock.
        float now = Time.unscaledTime;
        if (now < nextPlayTime[(int)id]) return;

        AudioClip clip = sound.clips[random.Next(sound.clips.Length)];
        if (clip == null) return;
        int index = FindVoice(sound);
        if (index < 0) return;

        nextPlayTime[(int)id] = now + sound.minInterval;
        voices[index].sound = sound;
        voices[index].startTime = now;

        AudioSource source = voices[index].source;
        source.clip = clip;
        source.volume = sound.volume * volume * sfxVolume;
        source.pitch = pitch * (1f + sound.pitchVariance * ((float)random.NextDouble() * 2f - 1f));
        source.Play();
    }

    // At its own limit, a sound replaces its oldest copy, which has mostly faded. Otherwise it takes a free voice,
    // or the oldest of the least important ones. Returns -1 if everything playing matters more.
    private int FindVoice(SoundEntry sound)
    {
        int copies = 0, oldestCopy = -1, free = -1, weakest = -1;
        for (int i = 0; i < VOICES; i++)
        {
            if (!voices[i].source.isPlaying)
            {
                free = i;
                continue;
            }

            if (voices[i].sound == sound)
            {
                copies++;
                if (oldestCopy < 0 || voices[i].startTime < voices[oldestCopy].startTime) oldestCopy = i;
            }
            if (voices[i].sound.priority <= sound.priority && (weakest < 0 || IsWeaker(voices[i], voices[weakest]))) weakest = i;
        }

        if (copies >= sound.maxVoices) return oldestCopy;
        return free >= 0 ? free : weakest;
    }

    private static bool IsWeaker(Voice a, Voice b)
    {
        return a.sound.priority != b.sound.priority ? a.sound.priority < b.sound.priority : a.startTime < b.startTime;
    }
    #endregion

    // Music
    #region
    private void StartMusic(MusicTrack track)
    {
        MusicEntry entry = tracks[(int)track];
        if (entry != null && entry.clip == null) entry = null;
        // Tracks that share a clip carry on without a break, even in the middle of a repeat.
        if (IsPlayingClipOf(activeMusic, entry))
        {
            musicPlaying[activeMusic] = entry;
            return;
        }
        if (isRepeating) CutRepeatShort();

        activeMusic = 1 - activeMusic;
        // Still fading out from a moment ago: bring it back instead of restarting it.
        if (IsPlayingClipOf(activeMusic, entry))
        {
            musicPlaying[activeMusic] = entry;
            return;
        }

        StopMusic(activeMusic);
        if (entry == null) return;
        musicPlaying[activeMusic] = entry;
        PrepareSource(musicSources[activeMusic], entry, entry.startTime);
        musicSources[activeMusic].Play();
    }

    private bool IsPlayingClipOf(int index, MusicEntry entry)
    {
        MusicEntry playing = musicPlaying[index];
        return playing == entry || (playing != null && entry != null && playing.clip == entry.clip);
    }

    private static void PrepareSource(AudioSource source, MusicEntry entry, float seconds)
    {
        source.clip = entry.clip;
        source.volume = 0f;
        source.loop = !HasLoopPoints(entry);
        source.timeSamples = Mathf.Clamp((int)(seconds * entry.clip.frequency), 0, entry.clip.samples - 1);
    }

    private void StopMusic(int index)
    {
        musicSources[index].Stop();
        musicSources[index].clip = null;
        musicPlaying[index] = null;
        musicFade[index] = 0f;
    }

    // Real time, so music keeps fading while the run-end screen stops the game clock.
    void Update()
    {
        float step = Time.unscaledDeltaTime / MUSIC_FADE_SECONDS;
        int other = 1 - activeMusic;

        if (musicPlaying[other] != null)
        {
            musicFade[other] = Mathf.MoveTowards(musicFade[other], 0f, step);
            if (musicFade[other] > 0f) SetMusicVolume(other, musicPlaying[other], musicFade[other]);
            else StopMusic(other);
        }

        MusicEntry entry = musicPlaying[activeMusic];
        if (entry == null) return;
        musicFade[activeMusic] = Mathf.MoveTowards(musicFade[activeMusic], isDucked ? DUCKED_MUSIC : 1f, step);

        if (!isRepeating && musicPlaying[other] == null && HasLoopPoints(entry)) PrepareRepeat(entry);
        if (isRepeating) FadeRepeat(entry);
        else SetMusicVolume(activeMusic, entry, musicFade[activeMusic]);
    }

    private void SetMusicVolume(int index, MusicEntry entry, float fade)
    {
        musicSources[index].volume = fade * entry.volume * musicVolume;
    }
    #endregion

    // Music loop points
    #region
    // Without usable loop points the source repeats the whole clip by itself, which has no seam at all.
    private static bool HasLoopPoints(MusicEntry entry)
    {
        return (entry.loopStart > 0f || entry.loopEnd > 0f) && LoopEnd(entry) - entry.loopStart > LOOP_PREPARE_SECONDS;
    }

    private static float LoopEnd(MusicEntry entry)
    {
        float length = entry.clip.length;
        return entry.loopEnd > 0f && entry.loopEnd < length ? entry.loopEnd : length;
    }

    // The fade ends exactly at loopEnd. Both copies run the same distance ahead of their loop point meanwhile, so
    // their beats line up. The audio clock starts the second one, because a frame is far too coarse for that.
    private void PrepareRepeat(MusicEntry entry)
    {
        AudioSource source = musicSources[activeMusic];
        float position = (float)source.timeSamples / entry.clip.frequency;
        float wait = source.isPlaying ? LoopEnd(entry) - LOOP_FADE_SECONDS - position : 0f;
        if (wait > LOOP_PREPARE_SECONDS) return;

        repeatTime = AudioSettings.dspTime + Mathf.Max(0f, wait);
        isRepeating = true;
        AudioSource next = musicSources[1 - activeMusic];
        PrepareSource(next, entry, entry.loopStart - LOOP_FADE_SECONDS);
        next.PlayScheduled(repeatTime);
    }

    private float RepeatProgress => Mathf.Clamp01((float)(AudioSettings.dspTime - repeatTime) / LOOP_FADE_SECONDS);

    // Sine and cosine keep the loudness level through the fade.
    private void FadeRepeat(MusicEntry entry)
    {
        float progress = RepeatProgress;
        float angle = progress * Mathf.PI * 0.5f;
        SetMusicVolume(activeMusic, entry, musicFade[activeMusic] * Mathf.Cos(angle));
        SetMusicVolume(1 - activeMusic, entry, musicFade[activeMusic] * Mathf.Sin(angle));
        if (progress >= 1f) FinishRepeat(1f);
    }

    private void FinishRepeat(float volume)
    {
        int next = 1 - activeMusic;
        musicPlaying[next] = musicPlaying[activeMusic];
        musicFade[next] = musicFade[activeMusic] * volume;
        StopMusic(activeMusic);
        activeMusic = next;
        isRepeating = false;
    }

    // A new track needs one of the sources, so only the louder copy stays to fade out.
    private void CutRepeatShort()
    {
        float angle = RepeatProgress * Mathf.PI * 0.5f;
        if (Mathf.Sin(angle) > Mathf.Cos(angle))
        {
            FinishRepeat(Mathf.Sin(angle));
            return;
        }
        musicFade[activeMusic] *= Mathf.Cos(angle);
        StopMusic(1 - activeMusic);
        isRepeating = false;
    }

    /// <summary>For tuning by ear in Play Mode: right-click the component to hear the loop without waiting for it.</summary>
    [ContextMenu("Skip To 5 Seconds Before The Loop")]
    private void SkipToLoop()
    {
        MusicEntry entry = musicPlaying[activeMusic];
        if (entry == null || isRepeating) return;
        musicSources[activeMusic].timeSamples = (int)(Mathf.Max(0f, LoopEnd(entry) - 5f) * entry.clip.frequency);
    }
    #endregion
}
