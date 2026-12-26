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

    [Header("Spawner Settings")]
    [Tooltip("Must stay beyond the end of the fog, or spawns will pop into view.")]
    public float spawnDistance = 140f;
    public float laneDistance = 5f;

    [Header("Endless: Rows")]
    [Tooltip("At 9.25 units a second, 50 is a row every 5.4 seconds.")]
    public float distanceBetweenRows = 50f;
    public float zombieSpacing = 2.5f;

    [Header("Endless: Wave Chances (the rest are Gauntlets)")]
    [Range(0, 1)] public float lootWaveChance = 0.25f;
    [Range(0, 1)] public float runnerWaveChance = 0.15f;
    [Range(0, 1)] public float eliteWaveChance = 0.33f;
    public int minWaveForRunners = 4;
    public int minWaveForElites = 10;

    [Header("Endless: Difficulty")]
    public int startZombies = 1;
    public int maxZombies = 5;
    [Tooltip("Added to the health multiplier every wave.")]
    public float healthGrowthPerWave = 0.06f;
    [Tooltip("Multiplied by the wave number squared, so health eventually outgrows any squad.")]
    public float healthGrowthSquared = 0.004f;

    // From where the last guard meets the squad: two seconds of travel.
    private const float RESCUE_GAP = 18.5f;
    // Nobody walks through a gate or through the survivor they guard: this much room stays in front of either.
    private const float CLEARANCE = 3f;
    // However little room there is, it has to be up before it can lunge.
    private const float LATEST_WAKE = 15f;
    // In Endless, where nobody knows the next row yet, a zombie starts in front of it.
    private const float ENDLESS_ROOM = 40f;
    // Makes up for the zombies in loot rows and for the second Runner.
    private const float ENDLESS_HEALTH = 0.9f;
    // Every loot row of Endless brings a few, so it is never only a walk.
    private const int LOOT_ZOMBIES = 2, WAVES_PER_LOOT_ZOMBIE = 10;
    private const int RUNNERS = 2, LATE_RUNNERS = 3, LATE_RUNNER_WAVE = 9;

    private readonly Dictionary<SpawnKind, GameObject> prefabByKind = new Dictionary<SpawnKind, GameObject>();
    private StageData stage;
    private float playerSpeed;
    private float startZ;
    private int nextStageWave;
    private float extraZombieCarry;

    private int waveNumber;
    private int consecutiveToughWaves;
    private float nextSpawnZ;
    private WaveType lastWaveType = WaveType.Gauntlet;
    private int lastThreatLane = -1;
    private bool rescueHasSpawned;
    private readonly List<ZombieLogic> laneZombies = new List<ZombieLogic>();
    // A stage's gates, Scrap and rescue. Not used in Endless, where the road never clears.
    private readonly List<GameObject> roadItems = new List<GameObject>();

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

    // Adds the Loud trait's extra zombies. Fractions carry over, so +25% is exactly every fourth zombie.
    private int WithExtraZombies(SpawnKind kind, int count)
    {
        if (kind != SpawnKind.Shambler && kind != SpawnKind.Runner) return count;

        extraZombieCarry += count * SpecialistSquad.Instance.ExtraZombies;
        int extra = Mathf.FloorToInt(extraZombieCarry);
        extraZombieCarry -= extra;
        return count + extra;
    }

    private GameObject Spawn(SpawnKind kind, int lane, float z, float healthMultiplier = 1f)
    {
        // A cooldown reset is a wasted choice with no skill to reset.
        if (kind == SpawnKind.CooldownResetGate && !SpecialistSquad.Instance.HasGrenadier) kind = SpawnKind.OverdriveGate;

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
        else if (stage != null) roadItems.Add(instance);
        return instance;
    }

    // At most one per run.
    private bool RollForRescue()
    {
        if (rescueHasSpawned || GameDataManager.Instance == null || SanctuaryManager.Instance == null) return false;

        GameDataManager manager = GameDataManager.Instance;
        rescueHasSpawned = RescueRules.Appears(manager.gameData, stage == null, Random.value, manager.RunConfig);
        return rescueHasSpawned;
    }

    // Guarded by whatever is in laneZombies.
    private void SpawnRescue(int lane, float z)
    {
        Survivor specialist = SanctuaryManager.Instance.CreateRescue();

        var rescue = Spawn(SpawnKind.Rescue, lane, z).GetComponent<HelplessSurvivorPickup>();
        rescue.Setup(specialist, laneZombies.Count);
        foreach (ZombieLogic zombie in laneZombies) zombie.Guard(rescue);
    }
    #endregion

    // Boss support
    #region
    /// <summary>Sends zombies down one lane, starting a set distance ahead. The last entry gets the extras.</summary>
    public void SpawnSupport(List<LaneSpawn> spawns, int extraOnLast, int lane, float distance, float healthMultiplier)
    {
        float z = playerTransform.position.z + distance;
        for (int i = 0; i < spawns.Count; i++)
        {
            LaneSpawn spawn = spawns[i];
            int count = WithExtraZombies(spawn.kind, spawn.count + (i == spawns.Count - 1 ? extraOnLast : 0));
            for (int n = 0; n < count; n++)
            {
                Spawn(spawn.kind, lane, z, healthMultiplier);
                z += spawn.spacing;
            }
        }
    }
    #endregion

    // Authored stages
    #region
    /// <summary>True once every wave has spawned, every enemy is gone, and nothing useful is still ahead.</summary>
    public bool IsRoadClear()
    {
        if (stage == null || nextStageWave < stage.waves.Count || EnemyTarget.Active.Count > 0) return false;

        for (int i = roadItems.Count - 1; i >= 0; i--)
        {
            if (IsWorthReaching(roadItems[i])) return false;
            roadItems.RemoveAt(i); // Spent or passed, so it never needs another look.
        }
        return true;
    }

    private bool IsWorthReaching(GameObject item)
    {
        if (!item.activeSelf || item.transform.position.z < playerTransform.position.z) return false;
        if (item.TryGetComponent(out Gate gate)) return gate.IsOpen;
        if (item.TryGetComponent(out HelplessSurvivorPickup rescue)) return rescue.CanBeRescued;
        return true;
    }

    private void SpawnStageWave(StageWave wave)
    {
        Gate leftGate = SpawnLane(wave, wave.leftLane, 0, NextGateZ(0));
        Gate rightGate = SpawnLane(wave, wave.rightLane, 1, NextGateZ(1));

        // Two gates side by side are always a choice, never a double reward.
        if (leftGate != null && rightGate != null) Gate.LinkAsChoice(leftGate, rightGate);
    }

    // Returns the lane's gate, if it has one.
    private Gate SpawnLane(StageWave wave, List<LaneSpawn> spawns, int lane, float nextGateZ)
    {
        Gate laneGate = null;
        bool hasRescue = false;
        float lastGuardZ = ArrivalZ(wave.arrivalTime);
        bool isGuarding = spawns.Exists(spawn => spawn.kind == SpawnKind.Rescue);
        laneZombies.Clear();

        foreach (LaneSpawn spawn in spawns)
        {
            if (spawn.kind == SpawnKind.Rescue)
            {
                hasRescue = true;
                continue;
            }

            int count = WithExtraZombies(spawn.kind, spawn.count);
            float meetsAt = ArrivalZ(wave.arrivalTime + spawn.delay), room = nextGateZ - meetsAt - (count - 1) * spawn.spacing - CLEARANCE;
            if (isGuarding) room = Mathf.Min(room, RESCUE_GAP - CLEARANCE);
            float walk = Walk(spawn.kind, room, (meetsAt - playerTransform.position.z) / playerSpeed, out float wakeAt), z = meetsAt + walk;
            for (int i = 0; i < count; i++)
            {
                GameObject instance = Spawn(spawn.kind, lane, z + i * spawn.spacing, wave.healthMultiplier);
                if (instance == null) continue;
                if (instance.TryGetComponent(out Gate gate)) laneGate = gate;
                if (instance.TryGetComponent(out ZombieLogic zombie))
                {
                    zombie.WakeAt(wakeAt);
                    laneZombies.Add(zombie);
                    lastGuardZ = Mathf.Max(lastGuardZ, instance.transform.position.z - walk);
                }
            }
        }

        // Last, once every guard is known, including the Loud trait's extras.
        if (hasRescue && RollForRescue()) SpawnRescue(lane, lastGuardZ + RESCUE_GAP);
        return laneGate;
    }

    // Where the next gate in this lane stands. The wave itself is still the next one here.
    private float NextGateZ(int lane)
    {
        for (int i = nextStageWave + 1; i < stage.waves.Count; i++)
        {
            foreach (LaneSpawn spawn in lane == 0 ? stage.waves[i].leftLane : stage.waves[i].rightLane)
            {
                if (StageData.IsGate(spawn.kind)) return ArrivalZ(stage.waves[i].arrivalTime + spawn.delay);
            }
        }
        return float.PositiveInfinity;
    }

    // How far a zombie walks between waking up and meeting the squad. Starting it this much farther away makes it
    // arrive on time whatever its speed. With little room it wakes later, and with little time it is on its way already.
    private float Walk(SpawnKind kind, float room, float timeLeft, out float wakeAt)
    {
        wakeAt = 0f;
        if (!prefabByKind.TryGetValue(kind, out GameObject prefab) || prefab == null) return 0f;
        if (!prefab.TryGetComponent(out ZombieLogic zombie)) return 0f;
        float closing = playerSpeed + zombie.moveSpeed;
        wakeAt = Mathf.Clamp(room * closing / zombie.moveSpeed, LATEST_WAKE, zombie.activationDistance);
        return zombie.moveSpeed * Mathf.Min(wakeAt / closing, timeLeft);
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
        int survivorSlot = RollForRescue() ? Random.Range(0, SLOTS) : -1;
        laneZombies.Clear(); // Nobody guards an endless rescue.

        for (int i = 0; i < SLOTS; i++)
        {
            int lane = Random.Range(0, 2);
            float z = nextSpawnZ + i * zombieSpacing * 0.5f;

            if (i == survivorSlot)
            {
                SpawnRescue(lane, z);
            }
            else
            {
                Spawn(SpawnKind.Scrap, lane, z);
            }
        }
        SpawnShamblers(Random.Range(0, 2), Mathf.Min(1 + waveNumber / WAVES_PER_LOOT_ZOMBIE, LOOT_ZOMBIES), waveNumber / 2, distanceBetweenRows * 0.5f);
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
        int count = WithExtraZombies(SpawnKind.Runner, waveNumber >= LATE_RUNNER_WAVE ? LATE_RUNNERS : RUNNERS);
        for (int i = 0; i < count; i++) SpawnWalking(SpawnKind.Runner, Random.Range(0, 2), i * zombieSpacing * 1.5f, 1f);
    }

    private void SpawnEliteStandoffWave()
    {
        int eliteLane = Random.Range(0, 2);
        lastThreatLane = eliteLane;

        SpawnWalking(SpawnKind.Heavy, eliteLane, zombieSpacing, HealthMultiplier(waveNumber));
        SpawnShamblers(1 - eliteLane, 3, waveNumber / 2);
    }

    private void SpawnShamblers(int lane, int count, int difficultyWave, float behind = 0f)
    {
        count = WithExtraZombies(SpawnKind.Shambler, count);
        float multiplier = HealthMultiplier(difficultyWave);
        for (int i = 0; i < count; i++) SpawnWalking(SpawnKind.Shambler, lane, behind + i * zombieSpacing, multiplier);
    }

    // Meets the squad this far behind the front of the row.
    private void SpawnWalking(SpawnKind kind, int lane, float behind, float multiplier)
    {
        float meetsAt = nextSpawnZ + behind;
        float walk = Walk(kind, ENDLESS_ROOM, (meetsAt - playerTransform.position.z) / playerSpeed, out float wakeAt);
        GameObject zombie = Spawn(kind, lane, meetsAt + walk, multiplier * ENDLESS_HEALTH);
        if (zombie != null) zombie.GetComponent<ZombieLogic>().WakeAt(wakeAt);
    }

    private float HealthMultiplier(int difficultyWave)
    {
        return 1f + difficultyWave * healthGrowthPerWave + difficultyWave * difficultyWave * healthGrowthSquared;
    }
    #endregion
}
