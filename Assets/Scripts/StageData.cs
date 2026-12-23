using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Everything a stage can place on the road. Append only: stage assets store these as numbers.</summary>
public enum SpawnKind
{
    Shambler,
    Runner,
    Heavy,
    RiflemenGate,
    BurstDamageGate,
    ScrapVault,
    ShieldGate,
    OverdriveGate,
    Scrap,
    CooldownResetGate,
    /// <summary>A stranded Specialist, guarded by every zombie in the same wave and lane. Not in every run.</summary>
    Rescue,
    /// <summary>Keeps its distance and spits pools into the squad's lane.</summary>
    Spitter
}

[Serializable]
public class LaneSpawn
{
    public SpawnKind kind;
    [Min(1)] public int count = 1;
    [Tooltip("Distance between each one, in units.")]
    public float spacing = 2.5f;
    [Tooltip("Extra seconds after the wave's arrival time.")]
    public float delay;
}

[Serializable]
public class StageWave
{
    [Tooltip("Seconds into the stage when the front of this wave reaches the squad if nothing stops it.")]
    public float arrivalTime;
    [Tooltip("A deliberate rest. Label only: it does not change what spawns.")]
    public bool isBreather;
    [Min(0.1f)] public float healthMultiplier = 1f;
    public List<LaneSpawn> leftLane = new List<LaneSpawn>();
    public List<LaneSpawn> rightLane = new List<LaneSpawn>();
}

/// <summary>One finite, authored highway stage.</summary>
[CreateAssetMenu(fileName = "Stage_New", menuName = "The Last Mile/Stage")]
public class StageData : ScriptableObject
{
    public string stageName = "New Stage";
    public BiomeData biome;
    [Tooltip("Arrives when the timer reaches zero, and must be killed to win. Empty for a normal stage.")]
    public BossController boss;
    [Min(1f)] public float duration = 60f;
    [Tooltip("Paid on Victory only.")]
    [Min(0)] public int scrapReward = 20;

    [Header("Radio")]
    [Tooltip("Heard as the stage starts. One or two short lines. Empty for silence.")]
    [TextArea(1, 3)] public string radioLine;
    [Tooltip("Heard as the boss arrives.")]
    [TextArea(1, 3)] public string bossRadioLine;

    [Tooltip("Must be in order of arrival time.")]
    public List<StageWave> waves = new List<StageWave>();

    void OnValidate()
    {
        bool hasRescue = false;
        for (int i = 0; i < waves.Count; i++)
        {
            if (i > 0 && waves[i].arrivalTime < waves[i - 1].arrivalTime)
            {
                Debug.LogWarning($"{name}: wave {i} arrives before wave {i - 1}. Waves must be in time order.", this);
            }
            if (CountGates(waves[i].leftLane) > 1 || CountGates(waves[i].rightLane) > 1)
            {
                Debug.LogWarning($"{name}: wave {i} has more than one gate in a lane. Only one can be part of a choice.", this);
            }
            hasRescue |= HasRescue(waves[i].leftLane) || HasRescue(waves[i].rightLane);
        }

        // An empty roster is promised a rescue, which needs somewhere to appear.
        if (waves.Count > 0 && !hasRescue) Debug.LogWarning($"{name}: no wave has a Rescue.", this);
    }

    private static bool HasRescue(List<LaneSpawn> lane) => lane.Exists(spawn => spawn.kind == SpawnKind.Rescue);

    private static int CountGates(List<LaneSpawn> lane)
    {
        int gates = 0;
        foreach (LaneSpawn spawn in lane)
        {
            if (IsGate(spawn.kind)) gates += spawn.count;
        }
        return gates;
    }

    // Listed one by one, because new kinds are appended and gates are no longer next to each other.
    private static bool IsGate(SpawnKind kind)
    {
        switch (kind)
        {
            case SpawnKind.RiflemenGate:
            case SpawnKind.BurstDamageGate:
            case SpawnKind.ScrapVault:
            case SpawnKind.ShieldGate:
            case SpawnKind.OverdriveGate:
            case SpawnKind.CooldownResetGate:
                return true;
            default:
                return false;
        }
    }
}
