using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Synthesizes a stand-in for every sound, and for each music track without a clip, and puts them in the SoundBank.
/// Safe to run again: it always makes the same files, and never replaces a clip or a setting that someone chose.
/// </summary>
public static class PlaceholderAudioGenerator
{
    private const string MENU = "The Last Mile/Audio/";
    private const string SFX_FOLDER = "Assets/Audio/Placeholder/SFX/";
    private const string MUSIC_FOLDER = "Assets/Audio/Placeholder/Music/";
    private const string BANK_PATH = "Assets/Resources/" + SoundBank.RESOURCE_PATH + ".asset";

    // Menu items
    #region
    [MenuItem(MENU + "Generate Placeholder Audio")]
    public static void Generate()
    {
        Directory.CreateDirectory(SFX_FOLDER);
        Directory.CreateDirectory(Path.GetDirectoryName(BANK_PATH));

        foreach (SoundId id in Enum.GetValues(typeof(SoundId))) WriteWav(SfxPath(id), BuildSound(id));
        SoundBank bank = LoadOrCreateBank();
        foreach (MusicTrack track in Enum.GetValues(typeof(MusicTrack)))
        {
            if (HasMusic(bank, track)) continue;
            Directory.CreateDirectory(MUSIC_FOLDER);
            WriteWav(MusicPath(track), BuildMusic(track));
        }
        AssetDatabase.Refresh();

        foreach (SoundId id in Enum.GetValues(typeof(SoundId))) FillSound(bank, id);
        foreach (MusicTrack track in Enum.GetValues(typeof(MusicTrack))) FillMusic(bank, track);
        EditorUtility.SetDirty(bank);
        AssetDatabase.SaveAssetIfDirty(bank);
        Check();
    }

    [MenuItem(MENU + "Check Sound Bank")]
    public static void Check()
    {
        var bank = AssetDatabase.LoadAssetAtPath<SoundBank>(BANK_PATH);
        if (bank == null)
        {
            Debug.LogWarning($"There is no SoundBank at {BANK_PATH}. Run Generate Placeholder Audio.");
            return;
        }

        var missing = new List<string>();
        foreach (SoundId id in Enum.GetValues(typeof(SoundId)))
        {
            SoundEntry entry = bank.sounds.Find(sound => sound.id == id);
            if (entry == null || !HasClips(entry)) missing.Add(id.ToString());
        }
        foreach (MusicTrack track in Enum.GetValues(typeof(MusicTrack)))
        {
            if (!HasMusic(bank, track)) missing.Add(track + " music");
        }

        if (missing.Count > 0) Debug.LogWarning("SoundBank has no clip for: " + string.Join(", ", missing), bank);
        else Debug.Log($"SoundBank is complete: {bank.sounds.Count} sounds and {bank.music.Count} music tracks.", bank);
    }
    #endregion

    // The SoundBank
    #region
    private static string SfxPath(SoundId id) => SFX_FOLDER + "sfx_" + id + ".wav";
    private static string MusicPath(MusicTrack track) => MUSIC_FOLDER + "music_" + track + ".wav";
    private static bool HasClips(SoundEntry entry) => entry.clips.Length > 0 && Array.TrueForAll(entry.clips, clip => clip != null);
    private static bool HasMusic(SoundBank bank, MusicTrack track) => bank.music.Exists(entry => entry.track == track && entry.clip != null);

    private static SoundBank LoadOrCreateBank()
    {
        var bank = AssetDatabase.LoadAssetAtPath<SoundBank>(BANK_PATH);
        if (bank != null) return bank;
        bank = ScriptableObject.CreateInstance<SoundBank>();
        AssetDatabase.CreateAsset(bank, BANK_PATH);
        return bank;
    }

    private static void FillSound(SoundBank bank, SoundId id)
    {
        SoundEntry entry = bank.sounds.Find(sound => sound.id == id);
        if (entry == null)
        {
            entry = DefaultEntry(id);
            bank.sounds.Add(entry);
        }
        if (!HasClips(entry)) entry.clips = new[] { AssetDatabase.LoadAssetAtPath<AudioClip>(SfxPath(id)) };
    }

    private static void FillMusic(SoundBank bank, MusicTrack track)
    {
        MusicEntry entry = bank.music.Find(music => music.track == track);
        if (entry == null)
        {
            entry = new MusicEntry { track = track, volume = 0.7f };
            bank.music.Add(entry);
        }
        if (entry.clip == null) entry.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(MusicPath(track));
    }

    private static SoundEntry DefaultEntry(SoundId id)
    {
        switch (id)
        {
            case SoundId.Gunfire: return Entry(id, 0.4f, 0.06f, 0.045f, 3, 3);
            case SoundId.SniperShot: return Entry(id, 0.7f, 0.04f, 0.05f, 2, 6);
            case SoundId.EngineerShot: return Entry(id, 0.4f, 0.06f, 0.05f, 2, 4);
            case SoundId.GrenadeBlast: return Entry(id, 0.95f, 0.05f, 0.1f, 2, 8);
            case SoundId.GateHit: return Entry(id, 0.4f, 0.08f, 0.05f, 2, 3);
            case SoundId.GateBreak: return Entry(id, 0.7f, 0.05f, 0.05f, 2, 7);
            case SoundId.VaultPayout: return Entry(id, 0.45f, 0.04f, 0.08f, 2, 5);
            case SoundId.ZombieHit: return Entry(id, 0.3f, 0.12f, 0.05f, 2, 1);
            case SoundId.ZombieDeath: return Entry(id, 0.5f, 0.12f, 0.05f, 3, 4);
            case SoundId.HeavyThud: return Entry(id, 0.5f, 0.08f, 0.07f, 2, 3);
            case SoundId.RescueChime: return Entry(id, 0.8f, 0f, 0.1f, 1, 9);
            case SoundId.ShieldBreak: return Entry(id, 0.8f, 0.03f, 0.1f, 1, 8);
            case SoundId.BossAlarm: return Entry(id, 0.75f, 0f, 0.1f, 1, 9);
            case SoundId.BossSlam: return Entry(id, 1f, 0.03f, 0.1f, 1, 9);
            case SoundId.Victory: return Entry(id, 0.9f, 0f, 0.5f, 1, 10);
            case SoundId.Defeat: return Entry(id, 0.9f, 0f, 0.5f, 1, 10);
            case SoundId.UIClick: return Entry(id, 0.4f, 0.03f, 0.03f, 2, 6);
            case SoundId.UpgradeChime: return Entry(id, 0.7f, 0f, 0.05f, 2, 7);
            case SoundId.SquadHurt: return Entry(id, 0.8f, 0.05f, 0.1f, 1, 8);
            case SoundId.ScrapPickup: return Entry(id, 0.5f, 0.06f, 0.04f, 2, 5);
            case SoundId.SkillReady: return Entry(id, 0.6f, 0f, 0.2f, 1, 7);
            case SoundId.RadioCall: return Entry(id, 0.45f, 0.03f, 0.5f, 1, 6);
            case SoundId.VaultBanked: return Entry(id, 0.8f, 0f, 0.1f, 1, 8);
            case SoundId.ScreamCharge: return Entry(id, 0.8f, 0f, 0.1f, 1, 9);
            case SoundId.Scream: return Entry(id, 1f, 0f, 0.3f, 1, 9);
            case SoundId.ShieldSwap: return Entry(id, 0.8f, 0f, 0.1f, 1, 9);
            case SoundId.Spit: return Entry(id, 0.55f, 0.08f, 0.08f, 2, 6);
            default: return new SoundEntry { id = id };
        }
    }

    private static SoundEntry Entry(SoundId id, float volume, float pitchVariance, float minInterval, int maxVoices, int priority)
    {
        return new SoundEntry { id = id, volume = volume, pitchVariance = pitchVariance, minInterval = minInterval, maxVoices = maxVoices, priority = priority };
    }
    #endregion

    // Sound designs
    #region
    private static Synth BuildSound(SoundId id)
    {
        int seed = 1000 + (int)id;
        switch (id)
        {
            case SoundId.Gunfire:
                return new Synth(0.16f, seed).Noise(0f, 0.12f, 0.9f, 38f, 5200f).Tone(0f, 0.1f, 190f, 60f, 0.9f, 30f);
            case SoundId.SniperShot:
                return new Synth(0.6f, seed).Noise(0f, 0.08f, 1f, 45f, 9000f).Tone(0f, 0.2f, 320f, 45f, 0.9f, 16f).Noise(0.03f, 0.55f, 0.3f, 7f, 1800f);
            case SoundId.EngineerShot:
                return new Synth(0.16f, seed).Tone(0f, 0.14f, 1500f, 380f, 0.7f, 26f, Wave.Square).Noise(0f, 0.05f, 0.4f, 60f, 6000f);
            case SoundId.GrenadeBlast:
                return new Synth(1f, seed).Noise(0f, 0.95f, 1f, 5.5f, 900f).Noise(0f, 0.1f, 0.6f, 35f, 6000f).Tone(0f, 0.6f, 110f, 32f, 1.1f, 6f);
            case SoundId.GateHit:
                return new Synth(0.22f, seed).Metal(0f, 0.2f, 1250f, 0.7f, 28f).Noise(0f, 0.03f, 0.5f, 110f, 9000f);
            case SoundId.GateBreak:
                return new Synth(0.7f, seed).Metal(0f, 0.65f, 620f, 0.8f, 8f).Noise(0f, 0.35f, 0.8f, 14f, 4200f).Tone(0f, 0.2f, 160f, 50f, 0.7f, 18f);
            case SoundId.VaultPayout:
                return new Synth(0.3f, seed).Tone(0f, 0.12f, 1568f, 1568f, 0.6f, 22f).Tone(0.06f, 0.22f, 2093f, 2093f, 0.7f, 14f);
            case SoundId.ZombieHit:
                return new Synth(0.11f, seed).Noise(0f, 0.1f, 0.9f, 42f, 1300f).Tone(0f, 0.08f, 150f, 80f, 0.6f, 34f);
            case SoundId.ZombieDeath:
                return new Synth(0.35f, seed).Tone(0f, 0.32f, 165f, 62f, 0.7f, 9f, Wave.Saw).Noise(0f, 0.25f, 0.7f, 15f, 1500f);
            case SoundId.HeavyThud:
                return new Synth(0.24f, seed).Tone(0f, 0.22f, 105f, 42f, 1f, 17f).Noise(0f, 0.08f, 0.5f, 45f, 800f);
            case SoundId.RescueChime:
                return new Synth(0.9f, seed).Arpeggio(new[] { 659.3f, 830.6f, 987.8f, 1318.5f }, 0.09f, 0.55f, 6f);
            case SoundId.ShieldBreak:
                return new Synth(0.6f, seed).Metal(0f, 0.5f, 2300f, 0.6f, 10f).Noise(0f, 0.3f, 0.5f, 16f, 9000f).Tone(0f, 0.4f, 900f, 210f, 0.5f, 9f);
            case SoundId.BossAlarm: // Shorter than the shortest boss warning, so it never outlasts one.
                return new Synth(0.6f, seed).Tone(0f, 0.17f, 880f, 880f, 0.5f, 2f, Wave.Square).Tone(0.2f, 0.17f, 660f, 660f, 0.5f, 2f, Wave.Square).Tone(0.4f, 0.17f, 880f, 880f, 0.5f, 2f, Wave.Square);
            case SoundId.BossSlam:
                return new Synth(1f, seed).Tone(0f, 0.9f, 82f, 26f, 1.2f, 4.5f).Noise(0f, 0.6f, 0.9f, 8f, 620f).Metal(0f, 0.4f, 330f, 0.3f, 10f);
            case SoundId.Victory:
                return new Synth(2f, seed).Arpeggio(new[] { 523.3f, 659.3f, 784f, 1046.5f }, 0.14f, 0.5f, 3f).Tone(0.56f, 1.4f, 523.3f, 523.3f, 0.3f, 2.2f).Tone(0.56f, 1.4f, 784f, 784f, 0.3f, 2.2f);
            case SoundId.Defeat:
                return new Synth(2.2f, seed).Tone(0f, 0.6f, 392f, 385f, 0.5f, 3f, Wave.Triangle).Tone(0.4f, 0.6f, 311.1f, 305f, 0.5f, 3f, Wave.Triangle).Tone(0.8f, 1.4f, 196f, 180f, 0.7f, 2f, Wave.Triangle).Tone(0.8f, 1.4f, 98f, 88f, 0.6f, 1.8f);
            case SoundId.UIClick:
                return new Synth(0.06f, seed).Tone(0f, 0.055f, 1150f, 720f, 0.7f, 70f).Noise(0f, 0.01f, 0.3f, 250f, 8000f);
            case SoundId.UpgradeChime:
                return new Synth(0.8f, seed).Arpeggio(new[] { 587.3f, 880f, 1174.7f }, 0.08f, 0.6f, 6f);
            case SoundId.SquadHurt:
                return new Synth(0.35f, seed).Tone(0f, 0.3f, 240f, 70f, 0.8f, 11f, Wave.Saw).Noise(0f, 0.12f, 0.8f, 26f, 2200f);
            case SoundId.ScrapPickup:
                return new Synth(0.18f, seed).Tone(0f, 0.06f, 988f, 988f, 0.6f, 25f).Tone(0.05f, 0.12f, 1319f, 1319f, 0.7f, 24f);
            case SoundId.SkillReady:
                return new Synth(0.45f, seed).Tone(0f, 0.12f, 440f, 880f, 0.5f, 8f).Tone(0.12f, 0.32f, 880f, 880f, 0.6f, 9f);
            case SoundId.RadioCall:
                return new Synth(0.42f, seed).Noise(0f, 0.05f, 0.8f, 50f, 3200f).Noise(0.05f, 0.3f, 0.22f, 5f, 2400f).Tone(0.05f, 0.08f, 1180f, 1180f, 0.35f, 12f, Wave.Triangle).Tone(0.16f, 0.1f, 1480f, 1480f, 0.35f, 14f, Wave.Triangle).Noise(0.34f, 0.07f, 0.6f, 40f, 3200f);
            case SoundId.VaultBanked: // Coins pouring in, then the lid.
                return new Synth(0.85f, seed).Arpeggio(new[] { 1046.5f, 1318.5f, 1568f, 2093f }, 0.055f, 0.5f, 8f).Metal(0.26f, 0.5f, 880f, 0.45f, 9f).Tone(0.26f, 0.2f, 170f, 70f, 0.6f, 16f);
            case SoundId.ScreamCharge: // A rising wail. Two voices slightly apart, so it sounds wrong.
                return new Synth(0.9f, seed).Tone(0f, 0.88f, 420f, 1250f, 0.6f, 0.4f, Wave.Triangle).Tone(0f, 0.88f, 447f, 1330f, 0.5f, 0.4f, Wave.Saw).Noise(0.2f, 0.65f, 0.15f, 1f, 5000f);
            case SoundId.Scream:
                return new Synth(1.3f, seed).Tone(0f, 1.25f, 1500f, 480f, 0.7f, 1.8f, Wave.Saw).Tone(0f, 1.25f, 1610f, 455f, 0.6f, 1.8f, Wave.Saw).Noise(0f, 1.2f, 0.7f, 2.5f, 6500f).Tone(0f, 0.7f, 95f, 34f, 0.9f, 5f);
            case SoundId.ShieldSwap: // Two clangs: one shield down, the other up.
                return new Synth(0.6f, seed).Metal(0f, 0.25f, 430f, 0.8f, 14f).Metal(0.2f, 0.38f, 760f, 0.9f, 9f).Noise(0.2f, 0.04f, 0.5f, 90f, 7000f);
            case SoundId.Spit:
                return new Synth(0.28f, seed).Noise(0f, 0.09f, 0.9f, 30f, 2600f).Tone(0.02f, 0.24f, 620f, 170f, 0.6f, 13f, Wave.Triangle);
            default:
                throw new ArgumentOutOfRangeException(nameof(id), id, "Every sound needs a design.");
        }
    }

    // Every loop is 32 beats of four chords, eight beats each.
    private static Synth BuildMusic(MusicTrack track)
    {
        int seed = 2000 + (int)track;
        switch (track)
        {
            case MusicTrack.Menu: // A minor, slow and bare.
                return Pads(new Synth(32f * 60f / 100f, seed, Synth.MUSIC_RATE, true), 0.22f, 55f, 43.65f, 65.41f, 49f);
            case MusicTrack.Sanctuary: // C major, with a plucked melody.
            {
                var synth = Pads(new Synth(32f * 60f / 96f, seed, Synth.MUSIC_RATE, true), 0.2f, 65.41f, 55f, 43.65f, 49f);
                float beat = 60f / 96f;
                float[] melody = { 523.3f, 659.3f, 784f, 659.3f, 440f, 523.3f, 659.3f, 523.3f, 440f, 523.3f, 698.5f, 523.3f, 392f, 493.9f, 587.3f, 493.9f };
                for (int i = 0; i < melody.Length; i++) synth.Tone(i * 2 * beat, 1.4f, melody[i], melody[i], 0.16f, 3.2f, Wave.Triangle);
                return synth;
            }
            case MusicTrack.Highway: return Drive(new Synth(32f * 60f / 124f, seed, Synth.MUSIC_RATE, true), 124f, 2, 55f, 55f, 65.41f, 49f);
            case MusicTrack.Boss: return Drive(new Synth(32f * 60f / 148f, seed, Synth.MUSIC_RATE, true), 148f, 4, 41.2f, 43.65f, 41.2f, 38.89f);
            default: throw new ArgumentOutOfRangeException(nameof(track), track, "Every track needs a design.");
        }
    }

    private static Synth Pads(Synth synth, float volume, params float[] roots)
    {
        float length = synth.Seconds / roots.Length;
        for (int i = 0; i < roots.Length; i++)
        {
            foreach (float harmonic in new[] { 1f, 2f, 3f, 4f, 6f }) synth.Swell(i * length, length * 1.25f, roots[i] * harmonic, volume / Mathf.Sqrt(harmonic));
        }
        return synth;
    }

    // Drums and a pulsing bass. notesPerBeat sets how frantic it is.
    private static Synth Drive(Synth synth, float bpm, int notesPerBeat, params float[] roots)
    {
        float beat = 60f / bpm;
        for (int i = 0; i < 32; i++)
        {
            float start = i * beat;
            synth.Tone(start, 0.22f, 130f, 42f, 0.75f, 16f);
            if (i % 2 == 1) synth.Noise(start, 0.16f, 0.35f, 24f, 3800f);
            synth.Noise(start + beat * 0.5f, 0.05f, 0.14f, 70f, 9000f);

            float root = roots[i / 8 % roots.Length];
            for (int n = 0; n < notesPerBeat; n++)
            {
                float pitch = n % 2 == 1 ? root * 2f : root;
                synth.Tone(start + n * beat / notesPerBeat, beat / notesPerBeat, pitch, pitch, 0.3f, 7f, Wave.Saw);
            }
        }
        return Pads(synth, 0.07f, Array.ConvertAll(roots, root => root * 2f));
    }
    #endregion

    // Files
    #region
    private static void WriteWav(string path, Synth synth)
    {
        byte[] bytes = synth.ToWav();
        // Untouched when nothing changed, so running this again reimports nothing.
        if (File.Exists(path) && File.ReadAllBytes(path).AsSpan().SequenceEqual(bytes)) return;
        File.WriteAllBytes(path, bytes);
    }

    private enum Wave { Sine, Triangle, Square, Saw }

    /// <summary>Mixes simple layers into one mono clip. Layers run past the end of a loop into its start, so it has no seam.</summary>
    private class Synth
    {
        public const int MUSIC_RATE = 22050;
        private const int SFX_RATE = 44100;
        private const float PEAK = 0.85f;
        private const float ATTACK = 0.002f;
        private const float RELEASE = 0.008f;

        private readonly float[] samples;
        private readonly int rate;
        private readonly bool isLoop;
        private readonly System.Random random;

        public float Seconds => (float)samples.Length / rate;

        public Synth(float seconds, int seed, int rate = SFX_RATE, bool isLoop = false)
        {
            samples = new float[Mathf.RoundToInt(seconds * rate)];
            this.rate = rate;
            this.isLoop = isLoop;
            random = new System.Random(seed);
        }

        public Synth Tone(float start, float length, float fromHz, float toHz, float volume, float decay, Wave wave = Wave.Sine)
        {
            double phase = 0;
            return Add(start, length, (time, progress) =>
            {
                phase += fromHz * Math.Pow(toHz / fromHz, progress) / rate;
                return Shape(wave, phase - Math.Floor(phase)) * volume * Math.Exp(-decay * time);
            });
        }

        public Synth Noise(float start, float length, float volume, float decay, float cutoffHz)
        {
            double smoothing = 1 - Math.Exp(-2 * Math.PI * cutoffHz / rate);
            double value = 0;
            // Filtering takes away most of the energy, so low cutoffs are made up for.
            double gain = volume / Math.Sqrt(smoothing);
            return Add(start, length, (time, progress) =>
            {
                value += (random.NextDouble() * 2 - 1 - value) * smoothing;
                return value * gain * Math.Exp(-decay * time);
            });
        }

        /// <summary>Overtones that do not line up, which is what makes a sound ring like metal.</summary>
        public Synth Metal(float start, float length, float hz, float volume, float decay)
        {
            float[] ratios = { 1f, 1.48f, 2.09f, 2.56f, 3.39f };
            for (int i = 0; i < ratios.Length; i++) Tone(start, length, hz * ratios[i], hz * ratios[i], volume / (i + 1.5f), decay * (1f + i * 0.35f));
            return this;
        }

        public Synth Arpeggio(float[] notes, float interval, float volume, float decay)
        {
            for (int i = 0; i < notes.Length; i++)
            {
                float start = i * interval;
                Tone(start, Seconds - start, notes[i], notes[i], volume, decay);
                Tone(start, Seconds - start, notes[i] * 2f, notes[i] * 2f, volume * 0.3f, decay * 1.6f);
            }
            return this;
        }

        /// <summary>A note that slowly rises and falls.</summary>
        public Synth Swell(float start, float length, float hz, float volume)
        {
            return Add(start, length, (time, progress) => Math.Sin(2 * Math.PI * hz * time) * volume * Math.Pow(Math.Sin(Math.PI * progress), 0.7));
        }

        private static double Shape(Wave wave, double phase)
        {
            switch (wave)
            {
                case Wave.Triangle: return 4 * Math.Abs(phase - 0.5) - 1;
                case Wave.Square: return phase < 0.5 ? 0.7 : -0.7;
                case Wave.Saw: return (2 * phase - 1) * 0.8;
                default: return Math.Sin(2 * Math.PI * phase);
            }
        }

        private Synth Add(float start, float length, Func<double, double, double> sample)
        {
            int first = Mathf.RoundToInt(start * rate);
            int count = Mathf.RoundToInt(length * rate);
            for (int i = 0; i < count; i++)
            {
                int index = first + i;
                if (isLoop) index %= samples.Length;
                else if (index >= samples.Length) break;

                double time = (double)i / rate;
                // Soft ends, because a sudden jump is heard as a click.
                double edge = Math.Min(1, Math.Min(time / ATTACK, (double)(count - i) / rate / RELEASE));
                samples[index] += (float)(sample(time, (double)i / count) * edge);
            }
            return this;
        }

        /// <summary>16-bit mono, evened out to the same peak whatever went in.</summary>
        public byte[] ToWav()
        {
            float peak = 0.0001f;
            foreach (float value in samples) peak = Mathf.Max(peak, Mathf.Abs(value));

            using (var stream = new MemoryStream())
            using (var writer = new BinaryWriter(stream))
            {
                int dataSize = samples.Length * 2;
                writer.Write(new[] { 'R', 'I', 'F', 'F' });
                writer.Write(36 + dataSize);
                writer.Write(new[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' });
                writer.Write(16);
                writer.Write((short)1);
                writer.Write((short)1);
                writer.Write(rate);
                writer.Write(rate * 2);
                writer.Write((short)2);
                writer.Write((short)16);
                writer.Write(new[] { 'd', 'a', 't', 'a' });
                writer.Write(dataSize);
                foreach (float value in samples) writer.Write((short)Mathf.RoundToInt(value / peak * PEAK * short.MaxValue));
                writer.Flush();
                return stream.ToArray();
            }
        }
    }
    #endregion
}
