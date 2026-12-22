using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MissionController : MonoBehaviour
{
    public static MissionController Instance { get; private set; }

    public List<MissionData> allPossibleMissions;

    [Header("Debug")]
    [SerializeField] private bool debugForceShortMissions = true;
    [SerializeField] private int debugMissionSeconds = 30;

    [Header("Polling")]
    [SerializeField] private float missionPollIntervalSeconds = 0.5f;
    private Coroutine missionPollRoutine;

    // Prevent duplicate claims from rapid clicks
    private readonly HashSet<string> processingClaims = new HashSet<string>();

    [Header("Failure/Death Rules")]
    [Tooltip("Enable death rolls on mission failure.")]
    [SerializeField] private bool enableDeathMechanic = true;

    [Tooltip("If true, perform per-survivor death rolls. If false, use group wipe chance.")]
    [SerializeField] private bool perSurvivorDeathRoll = true;

    [Tooltip("Base per-survivor death chance on mission failure (before trait modifiers).")]
    [Range(0f, 1f)][SerializeField] private float baseDeathChance = 0.15f;

    [Tooltip("Chance to wipe all assigned survivors on failure (used when perSurvivorDeathRoll = false).")]
    [Range(0f, 1f)][SerializeField] private float groupWipeChance = 0.10f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadAllMissions();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnEnable()
    {
        if (missionPollRoutine == null)
        {
            missionPollRoutine = StartCoroutine(MissionReadyPoller());
        }
    }

    void OnDisable()
    {
        if (missionPollRoutine != null)
        {
            StopCoroutine(missionPollRoutine);
            missionPollRoutine = null;
        }
    }

    void Start()
    {
        CheckForCompletedMissions(); // set ready-to-claim if finished while app was closed
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus) CheckForCompletedMissions();
    }

    private void LoadAllMissions()
    {
        allPossibleMissions = Resources.LoadAll<MissionData>("Missions").ToList();
        Debug.Log($"Loaded {allPossibleMissions.Count} missions from Resources.");
    }

    public void StartMission(MissionData missionData, List<Survivor> assignedSurvivors)
    {
        if (missionData == null || assignedSurvivors == null || assignedSurvivors.Count == 0)
        {
            Debug.LogWarning("StartMission: missionData null or no survivors.");
            return;
        }
        if (GameDataManager.Instance == null || GameDataManager.Instance.gameData == null)
        {
            Debug.LogError("StartMission: GameData not available.");
            return;
        }

        // Success chance with trait modifiers (null-safe)
        float finalSuccessChance = missionData.baseSuccessChance;
        if (assignedSurvivors.Count > 1)
            finalSuccessChance += (assignedSurvivors.Count - 1) * missionData.bonusSuccessChancePerSurvivor;

        foreach (var s in assignedSurvivors)
        {
            if (s?.traits == null) continue;
            foreach (var t in s.traits.Where(t => t != null))
                finalSuccessChance += t.successChanceModifier;
        }
        finalSuccessChance = Mathf.Clamp01(finalSuccessChance);

        var newMission = new ActiveMission
        {
            missionId = Guid.NewGuid().ToString(),
            missionDataName = missionData.name,
            assignedSurvivorIds = assignedSurvivors.Where(s => s != null).Select(s => s.survivorId).ToList(),
            finalSuccessChance = finalSuccessChance,
            isReadyToClaim = false
        };

        double seconds = debugForceShortMissions ? debugMissionSeconds : missionData.durationHours * 3600.0;
        DateTime end = DateTime.UtcNow.AddSeconds(seconds);
        newMission.missionEndTimeTicks = end.Ticks;

        foreach (var s in assignedSurvivors.Where(x => x != null))
        {
            s.status = SurvivorStatus.OnMission;
            s.assignedMissionId = newMission.missionId;
        }

        GameDataManager.Instance.gameData.activeMissions.Add(newMission);
        GameDataManager.Instance.SaveGame();

        Debug.Log($"Started mission '{missionData.missionName}' with {assignedSurvivors.Count} survivors. Success chance: {finalSuccessChance * 100}%. Ends at: {end}");
    }

    private IEnumerator MissionReadyPoller()
    {
        var wait = new WaitForSecondsRealtime(missionPollIntervalSeconds);
        while (true)
        {
            CheckForCompletedMissions();
            yield return wait;
        }
    }

    private void CheckForCompletedMissions()
    {
        if (GameDataManager.Instance == null || GameDataManager.Instance.gameData == null) return;

        bool anyChanged = false;
        long now = DateTime.UtcNow.Ticks;

        foreach (var mission in GameDataManager.Instance.gameData.activeMissions)
        {
            if (!mission.isReadyToClaim && now >= mission.missionEndTimeTicks)
            {
                mission.isReadyToClaim = true;
                anyChanged = true;
            }
        }

        if (anyChanged) GameDataManager.Instance.SaveGame();
    }

    // New: one-shot claim that returns a MissionResult for the results panel to display
    public MissionResult ClaimMissionAndGetResult(string missionId)
    {
        if (GameDataManager.Instance == null || GameDataManager.Instance.gameData == null)
        {
            Debug.LogError("ClaimMissionAndGetResult: GameData not available.");
            return null;
        }

        var mission = GameDataManager.Instance.gameData.activeMissions.FirstOrDefault(m => m.missionId == missionId);
        if (mission == null)
        {
            Debug.LogWarning($"ClaimMissionAndGetResult: missionId {missionId} not found.");
            return null;
        }

        if (!processingClaims.Add(missionId))
        {
            Debug.Log($"ClaimMissionAndGetResult: Already processing {missionId}");
            return null;
        }

        try
        {
            if (!mission.isReadyToClaim && DateTime.UtcNow.Ticks >= mission.missionEndTimeTicks)
                mission.isReadyToClaim = true;

            if (!mission.isReadyToClaim)
            {
                Debug.Log("ClaimMissionAndGetResult: Mission not ready yet.");
                return null;
            }

            var result = ProcessMissionResult(mission);
            return result;
        }
        finally
        {
            processingClaims.Remove(missionId);
        }
    }

    // Process, mutate GameData, and build a MissionResult summary
    private MissionResult ProcessMissionResult(ActiveMission mission)
    {
        MissionData missionData = allPossibleMissions.FirstOrDefault(m => m.name == mission.missionDataName);
        if (missionData == null)
        {
            Debug.LogError($"Could not find MissionData for completed mission: {mission.missionDataName}");
            return null;
        }

        var result = new MissionResult
        {
            missionName = missionData.missionName,
            rewardType = missionData.rewardType,
            rewardAmount = 0,
            success = UnityEngine.Random.value < mission.finalSuccessChance
        };

        if (result.success)
        {
            int rewardAmount = missionData.baseRewardAmount;
            // Apply simple reward modifiers from assigned survivors (optional hook)
            foreach (var sid in mission.assignedSurvivorIds)
            {
                var s = GameDataManager.Instance.gameData.sanctuarySurvivors.FirstOrDefault(x => x.survivorId == sid);
                if (s?.traits == null) continue;
                foreach (var t in s.traits.Where(t => t != null))
                    rewardAmount = Mathf.RoundToInt(rewardAmount * (1f + t.rewardModifier));
            }

            result.rewardAmount = rewardAmount;

            if (missionData.rewardType == MissionRewardType.Materials)
            {
                GameDataManager.Instance.gameData.materials += rewardAmount;
                Debug.Log($"Mission '{missionData.missionName}' SUCCEEDED! +{rewardAmount} Materials. Total Materials: {GameDataManager.Instance.gameData.materials}");
            }
            else
            {
                GameDataManager.Instance.AddScrap(rewardAmount);
                Debug.Log($"Mission '{missionData.missionName}' SUCCEEDED! +{rewardAmount} Scrap. Total Scrap: {GameDataManager.Instance.gameData.totalScrap}");
            }
        }
        else
        {
            Debug.Log($"Mission '{missionData.missionName}' FAILED...");

            if (enableDeathMechanic)
            {
                var lostIds = new List<string>();

                if (perSurvivorDeathRoll)
                {
                    foreach (var sid in mission.assignedSurvivorIds)
                    {
                        var survivor = GameDataManager.Instance.gameData.sanctuarySurvivors.FirstOrDefault(s => s.survivorId == sid);
                        if (survivor == null) continue;

                        float chance = baseDeathChance;
                        if (survivor.traits != null)
                        {
                            foreach (var t in survivor.traits.Where(t => t != null))
                                chance += t.deathRiskModifier;
                        }
                        chance = Mathf.Clamp01(chance);

                        if (UnityEngine.Random.value < chance)
                            lostIds.Add(sid);
                    }
                }
                else
                {
                    bool wipe = UnityEngine.Random.value < groupWipeChance;
                    if (wipe) lostIds.AddRange(mission.assignedSurvivorIds);
                }

                // Remove lost survivors and record names
                foreach (var sid in lostIds.Distinct())
                {
                    var survivor = GameDataManager.Instance.gameData.sanctuarySurvivors.FirstOrDefault(s => s.survivorId == sid);
                    if (survivor != null)
                    {
                        result.survivorsLostNames.Add(survivor.survivorName);
                    }
                }

                if (result.survivorsLostNames.Count > 0)
                {
                    GameDataManager.Instance.gameData.sanctuarySurvivors.RemoveAll(s => result.survivorsLostNames.Contains(s.survivorName));
                    Debug.Log($"Casualties: {string.Join(", ", result.survivorsLostNames)}");
                }
            }
        }

        // Cleanup survivors still alive: set back to Idle
        foreach (var sid in mission.assignedSurvivorIds)
        {
            var survivor = GameDataManager.Instance.gameData.sanctuarySurvivors.FirstOrDefault(s => s.survivorId == sid);
            if (survivor != null)
            {
                survivor.status = SurvivorStatus.Idle;
                survivor.assignedMissionId = string.Empty;
            }
        }

        // Remove mission and save
        GameDataManager.Instance.gameData.activeMissions.Remove(mission);
        GameDataManager.Instance.SaveGame();

        return result;
    }
}