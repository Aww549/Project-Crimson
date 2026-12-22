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
            musicSources[i].loop = true;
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
        if (musicPlaying[activeMusic] == entry) return;

        activeMusic = 1 - activeMusic;
        // Still fading out from a moment ago: bring it back instead of restarting it.
        if (musicPlaying[activeMusic] == entry) return;

        musicPlaying[activeMusic] = entry;
        musicFade[activeMusic] = 0f;
        AudioSource source = musicSources[activeMusic];
        source.Stop();
        source.clip = entry?.clip;
        source.volume = 0f;
        if (entry != null) source.Play();
    }

    // Real time, so music keeps fading while the run-end screen stops the game clock.
    void Update()
    {
        float step = Time.unscaledDeltaTime / MUSIC_FADE_SECONDS;
        for (int i = 0; i < musicSources.Length; i++)
        {
            if (musicPlaying[i] == null) continue;

            float target = i != activeMusic ? 0f : isDucked ? DUCKED_MUSIC : 1f;
            musicFade[i] = Mathf.MoveTowards(musicFade[i], target, step);
            musicSources[i].volume = musicFade[i] * musicPlaying[i].volume * musicVolume;

            if (i == activeMusic || musicFade[i] > 0f) continue;
            musicSources[i].Stop();
            musicSources[i].clip = null;
            musicPlaying[i] = null;
        }
    }
    #endregion
}
