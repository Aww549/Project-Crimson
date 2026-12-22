using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public enum WaveType { Gauntlet, Loot, EliteStandoff, RunnerWave }

/// <summary>
/// Fills the road ahead of the squad. Plays the RunManager's stage if it has one,
/// otherwise generates endless rows.
/// </summary>
public class Spawner : MonoBehaviour
{
    [Serializable]
    public struct SpawnPrefab
    {
        public SpawnKind kind;
        public GameObject prefab;
    }

    [Header("References")]
    [Tooltip("The prefab used for each kind of spawn.")]
    public SpawnPrefab[] prefabs;
    public Transform playerTransform;
    public GameObject helplessSurvivorPrefab;

    [Header("Survivor Archetypes")]
    [Tooltip("Drag all COMMON SurvivorArchetype assets here.")]
    public List<SurvivorArchetype> commonArchetypes;
    [Tooltip("Drag all UNCOMMON SurvivorArchetype assets here.")]
    public List<SurvivorArchetype> uncommonArchetypes;
    [Tooltip("Drag all LEGENDARY SurvivorArchetype assets here.")]
    public List<SurvivorArchetype> legendaryArchetypes;

    [Header("Spawner Settings")]
    [Tooltip("Must stay beyond the end of the fog, or spawns will pop into view.")]
    public float spawnDistance = 140f;
    public float laneDistance = 5f;

    [Header("Endless: Rows")]
    public float distanceBetweenRows = 15f;
    public float zombieSpacing = 2.5f;

    [Header("Endless: Wave Chances (the rest are Gauntlets)")]
    [Range(0, 1)] public float lootWaveChance = 0.25f;
    [Range(0, 1)] public float runnerWaveChance = 0.15f;
    [Range(0, 1)] public float eliteWaveChance = 0.33f;
    public int minWaveForRunners = 4;
    public int minWaveForElites = 10;
    [Range(0, 1)] public float baseSurvivorSpawnChance = 0.1f;

    [Header("Endless: Difficulty")]
    public int startZombies = 1;
    public int maxZombies = 5;
    [Tooltip("Added to the health multiplier every wave.")]
    public float healthGrowthPerWave = 0.04f;
    public float maxShamblerHealthMultiplier = 4f;

    private readonly Dictionary<SpawnKind, GameObject> prefabByKind = new Dictionary<SpawnKind, GameObject>();
    private StageData stage;
    private float playerSpeed;
    private float startZ;
    private int nextStageWave;

    private int waveNumber;
    private int consecutiveToughWaves;
    private float nextSpawnZ;
    private WaveType lastWaveType = WaveType.Gauntlet;
    private int lastThreatLane = -1;
    private bool survivorHasBeenSpawnedThisRun;

    void Start()
    {
        foreach (SpawnPrefab entry in prefabs) prefabByKind[entry.kind] = entry.prefab;

        stage = RunManager.Instance != null ? RunManager.Instance.stage : null;
        playerSpeed = playerTransform.GetComponent<PlayerMovement>().moveSpeed;
        startZ = playerTransform.position.z;
        nextSpawnZ = transform.position.z;
    }

    void Update()
    {
        float horizonZ = playerTransform.position.z + spawnDistance;

        if (stage != null)
        {
            while (nextStageWave < stage.waves.Count && ArrivalZ(stage.waves[nextStageWave].arrivalTime) < horizonZ)
            {
                SpawnStageWave(stage.waves[nextStageWave]);
                nextStageWave++;
            }
            return;
        }

        while (nextSpawnZ < horizonZ) SpawnEndlessRow();
    }

    // Shared helpers
    #region
    private float LaneX(int lane) => (lane - 0.5f) * laneDistance;

    // Where the squad will be at a given time in the stage.
    private float ArrivalZ(float time) => startZ + time * playerSpeed;

    private GameObject Spawn(SpawnKind kind, int lane, float z, float healthMultiplier = 1f)
    {
        if (!prefabByKind.TryGetValue(kind, out GameObject prefab) || prefab == null)
        {
            Debug.LogError($"Spawner has no prefab for {kind}.", this);
            return null;
        }

        // Gates, zombies and pickups each stand at their own prefab height.
        var position = new Vector3(LaneX(lane), prefab.transform.position.y, z);
        bool isZombie = prefab.TryGetComponent(out ZombieLogic _);
        if (isZombie) position.x += Random.Range(-0.5f, 0.5f);

        GameObject instance = PoolManager.Instance.Spawn(prefab, position, Quaternion.identity);
        if (isZombie) instance.GetComponent<ZombieLogic>().SetHealthMultiplier(healthMultiplier);
        return instance;
    }
    #endregion

    // Authored stages
    #region
    private void SpawnStageWave(StageWave wave)
    {
        Gate leftGate = SpawnLane(wave, wave.leftLane, 0);
        Gate rightGate = SpawnLane(wave, wave.rightLane, 1);

        // Two gates side by side are always a choice, never a double reward.
        if (leftGate != null && rightGate != null) Gate.LinkAsChoice(leftGate, rightGate);
    }

    // Returns the lane's gate, if it has one.
    private Gate SpawnLane(StageWave wave, List<LaneSpawn> spawns, int lane)
    {
        Gate laneGate = null;
        foreach (LaneSpawn spawn in spawns)
        {
            float z = ArrivalZ(wave.arrivalTime + spawn.delay) + WalkDistance(spawn.kind);
            for (int i = 0; i < spawn.count; i++)
            {
                GameObject instance = Spawn(spawn.kind, lane, z + i * spawn.spacing, wave.healthMultiplier);
                if (instance != null && instance.TryGetComponent(out Gate gate)) laneGate = gate;
            }
        }
        return laneGate;
    }

    // How far a zombie walks between waking up and meeting the squad. Starting it this
    // much farther away makes it arrive on time whatever its speed.
    private float WalkDistance(SpawnKind kind)
    {
        if (!prefabByKind.TryGetValue(kind, out GameObject prefab) || prefab == null) return 0f;
        if (!prefab.TryGetComponent(out ZombieLogic zombie)) return 0f;
        return zombie.activationDistance * zombie.moveSpeed / (playerSpeed + zombie.moveSpeed);
    }
    #endregion

    // Endless rows
    #region
    /// <summary>
    /// Picks a wave from a 0-1 roll. Each type owns its own slice of the range,
    /// so no type can hide another. Pass 0 for types that are not eligible.
    /// </summary>
    public static WaveType PickWaveType(float roll, float loot, float runner, float elite)
    {
        if (roll < loot) return WaveType.Loot;
        roll -= loot;
        if (roll < runner) return WaveType.RunnerWave;
        roll -= runner;
        if (roll < elite) return WaveType.EliteStandoff;
        return WaveType.Gauntlet;
    }

    private void SpawnEndlessRow()
    {
        waveNumber++;

        WaveType type = consecutiveToughWaves >= 3
            ? WaveType.Loot
            : PickWaveType(
                Random.value,
                lastWaveType != WaveType.Loot ? lootWaveChance : 0f,
                waveNumber >= minWaveForRunners ? runnerWaveChance : 0f,
                waveNumber >= minWaveForElites ? eliteWaveChance : 0f);

        switch (type)
        {
            case WaveType.Loot: SpawnLootWave(); break;
            case WaveType.RunnerWave: SpawnRunnerWave(); break;
            case WaveType.EliteStandoff: SpawnEliteStandoffWave(); break;
            default: SpawnGauntletWave(); break;
        }

        consecutiveToughWaves = type == WaveType.Loot ? 0 : consecutiveToughWaves + 1;
        lastWaveType = type;
        nextSpawnZ += distanceBetweenRows;
    }

    private void SpawnLootWave()
    {
        const int SLOTS = 3;
        int survivorSlot = RollForSurvivor() ? Random.Range(0, SLOTS) : -1;

        for (int i = 0; i < SLOTS; i++)
        {
            int lane = Random.Range(0, 2);
            float z = nextSpawnZ + i * zombieSpacing * 0.5f;

            if (i == survivorSlot)
            {
                var position = new Vector3(LaneX(lane), 0.5f, z);
                GameObject survivor = Instantiate(helplessSurvivorPrefab, position, Quaternion.identity);
                survivor.GetComponent<HelplessSurvivorPickup>().SetArchetype(SelectRandomArchetype());
            }
            else
            {
                Spawn(SpawnKind.Scrap, lane, z);
            }
        }
    }

    // At most one survivor per run.
    private bool RollForSurvivor()
    {
        if (survivorHasBeenSpawnedThisRun || GameDataManager.Instance == null) return false;

        GameData data = GameDataManager.Instance.gameData;
        if (Random.value >= baseSurvivorSpawnChance + data.survivorPityChance) return false;

        data.survivorPityChance = 0f;
        survivorHasBeenSpawnedThisRun = true;
        return true;
    }

    private SurvivorArchetype SelectRandomArchetype()
    {
        float rarityRoll = Random.value;
        if (rarityRoll < 0.05f && legendaryArchetypes.Count > 0)
        {
            return legendaryArchetypes[Random.Range(0, legendaryArchetypes.Count)];
        }
        if (rarityRoll < 0.30f && uncommonArchetypes.Count > 0)
        {
            return uncommonArchetypes[Random.Range(0, uncommonArchetypes.Count)];
        }
        return commonArchetypes[Random.Range(0, commonArchetypes.Count)];
    }

    private void SpawnGauntletWave()
    {
        int zombieCount = Mathf.Min(startZombies + waveNumber / 4, maxZombies);
        int gateLane = lastThreatLane != -1 && Random.value < 0.75f ? 1 - lastThreatLane : Random.Range(0, 2);
        lastThreatLane = gateLane;

        SpawnKind gate = Random.value < 0.5f ? SpawnKind.BurstDamageGate : SpawnKind.RiflemenGate;
        Spawn(gate, gateLane, nextSpawnZ + zombieCount * zombieSpacing);
        SpawnShamblers(1 - gateLane, zombieCount, waveNumber);
    }

    private void SpawnRunnerWave()
    {
        int count = waveNumber > 8 ? 2 : 1;
        for (int i = 0; i < count; i++)
        {
            Spawn(SpawnKind.Runner, Random.Range(0, 2), nextSpawnZ + i * zombieSpacing * 1.5f);
        }
    }

    private void SpawnEliteStandoffWave()
    {
        int eliteLane = Random.Range(0, 2);
        lastThreatLane = eliteLane;

        Spawn(SpawnKind.Heavy, eliteLane, nextSpawnZ + zombieSpacing, HealthMultiplier(waveNumber));
        SpawnShamblers(1 - eliteLane, 3, waveNumber / 2);
    }

    private void SpawnShamblers(int lane, int count, int difficultyWave)
    {
        float multiplier = Mathf.Min(HealthMultiplier(difficultyWave), maxShamblerHealthMultiplier);
        for (int i = 0; i < count; i++)
        {
            Spawn(SpawnKind.Shambler, lane, nextSpawnZ + i * zombieSpacing, multiplier);
        }
    }

    private float HealthMultiplier(int difficultyWave) => 1f + difficultyWave * healthGrowthPerWave;
    #endregion
}
