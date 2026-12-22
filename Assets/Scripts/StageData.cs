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
    Scrap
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
    [Min(1f)] public float duration = 60f;
    [Tooltip("Paid on Victory only.")]
    [Min(0)] public int scrapReward = 20;
    [Tooltip("Must be in order of arrival time.")]
    public List<StageWave> waves = new List<StageWave>();

    void OnValidate()
    {
        for (int i = 1; i < waves.Count; i++)
        {
            if (waves[i].arrivalTime < waves[i - 1].arrivalTime)
            {
                Debug.LogWarning($"{name}: wave {i} arrives before wave {i - 1}. Waves must be in time order.", this);
            }
        }
    }
}
