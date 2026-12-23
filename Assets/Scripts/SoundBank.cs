using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Every sound effect in the game. Append only: SoundBank stores these as numbers.</summary>
public enum SoundId
{
    Gunfire,
    SniperShot,
    EngineerShot,
    GrenadeBlast,
    GateHit,
    GateBreak,
    VaultPayout,
    ZombieHit,
    ZombieDeath,
    HeavyThud,
    RescueChime,
    ShieldBreak,
    BossAlarm,
    BossSlam,
    Victory,
    Defeat,
    UIClick,
    UpgradeChime,
    SquadHurt,
    ScrapPickup,
    SkillReady,
    RadioCall,
    VaultBanked,
    ScreamCharge,
    Scream,
    ShieldSwap,
    Spit
}

/// <summary>Append only: SoundBank stores these as numbers.</summary>
public enum MusicTrack { Menu, Sanctuary, Highway, Boss }

[Serializable]
public class SoundEntry
{
    public SoundId id;
    [Tooltip("One is picked at random for each play.")]
    public AudioClip[] clips = new AudioClip[0];
    [Range(0f, 1f)] public float volume = 1f;
    [Tooltip("0.1 plays between 10% lower and 10% higher.")]
    [Range(0f, 0.5f)] public float pitchVariance = 0.05f;
    [Tooltip("Seconds before it can play again. Stops one grenade from playing ten hits at once.")]
    [Min(0f)] public float minInterval = 0.03f;
    [Tooltip("Most copies heard at once. One more replaces the oldest.")]
    [Range(1, 8)] public int maxVoices = 2;
    [Tooltip("When every voice is busy, the lowest number gives way.")]
    [Range(0, 10)] public int priority = 5;
}

[Serializable]
public class MusicEntry
{
    public MusicTrack track;
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 1f;

    [Header("Seconds into the clip. All 0 plays and loops the whole clip.")]
    [Tooltip("Where the track starts when it is chosen. Use it to skip a slow intro.")]
    [Min(0f)] public float startTime;
    [Tooltip("Where each repeat continues from.")]
    [Min(0f)] public float loopStart;
    [Tooltip("Where the track jumps back to loopStart. 0 is the end of the clip. Use it to cut off a fade-out.")]
    [Min(0f)] public float loopEnd;
}

/// <summary>
/// All audio clips and how they play. Drag real files over the placeholders here: no code changes needed.
/// Must stay at Resources/Audio/SoundBank, where AudioManager loads it.
/// </summary>
[CreateAssetMenu(fileName = "SoundBank", menuName = "The Last Mile/Sound Bank")]
public class SoundBank : ScriptableObject
{
    public const string RESOURCE_PATH = "Audio/SoundBank";

    public List<SoundEntry> sounds = new List<SoundEntry>();
    public List<MusicEntry> music = new List<MusicEntry>();
}
