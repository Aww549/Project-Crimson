using UnityEngine;

public enum RunState { Running, Victory, Defeat }

/// <summary>What a finished run paid out and did to the roster.</summary>
public struct RunResult
{
    public bool victory;
    public bool isEndless;
    public int distanceMeters;
    public int seconds;
    public int kills;
    public BrokenRecords records;
    public int collectedScrap;
    public int killScrap;
    public int stageReward;
    /// <summary>0 outside the campaign.</summary>
    public int stageNumber;
    public bool isReplay;
    public bool unlockedNextStage;
    /// <summary>The Sanctuary Tier this run unlocked, or 0.</summary>
    public int unlockedTier;
    /// <summary>The campaign stage the player can go straight on to, or 0.</summary>
    public int nextStage;
    /// <summary>True once an ad has paid Total a second time.</summary>
    public bool isDoubled;
    public RosterOutcome roster;
    public int Total => collectedScrap + killScrap + stageReward;
}

/// <summary>
/// Owns the state of one highway run. EndRun is the only place a run pays out or
/// changes the roster, so leaving the scene mid-run does neither.
/// </summary>
[DefaultExecutionOrder(-50)]
public class RunManager : MonoBehaviour
{
    public static RunManager Instance { get; private set; }

    [Tooltip("Replaced by the stage chosen in the main menu. Only used when the highway is loaded without a choice.")]
    public StageData stage;
    [SerializeField] private CampaignData campaign;
    [SerializeField] private BiomeData endlessBiome;
    public UIManager uiManager;
    [SerializeField] private Spawner spawner;
    [SerializeField] private GameTimer timer;

    public RunState State { get; private set; } = RunState.Running;
    public bool IsBossFight { get; private set; }

    /// <summary>The campaign stage being played, or 0 outside the campaign.</summary>
    public int StageNumber { get; private set; }

    public bool IsEndless => stage == null;

    /// <summary>True once a stage has nothing left to fight, shoot or pick up.</summary>
    public bool IsRoadClear => spawner.IsRoadClear();

    /// <summary>One world unit is one meter.</summary>
    public int DistanceMeters => Mathf.FloorToInt(PlayerManager.Instance.transform.position.z - startZ);

    public BiomeData Biome => stage != null && stage.biome != null ? stage.biome : endlessBiome;

    // Joins the roster on Victory only.
    private Survivor pendingRescue;
    private BossController boss;
    private float startZ;

    void Awake()
    {
        Instance = this;

        int? selected = SceneTransitionManager.Instance.SelectedStage;
        if (selected == null) return;
        StageNumber = selected.Value;
        stage = campaign.GetStage(StageNumber);
    }

    // Built up front and hidden, so its arrival never causes a hitch.
    void Start()
    {
        startZ = PlayerManager.Instance.transform.position.z;
        if (stage == null || stage.boss == null) return;
        boss = Instantiate(stage.boss);
        boss.gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void SetRescue(Survivor specialist)
    {
        pendingRescue = specialist;
    }

    /// <summary>A normal stage is won here. On a boss stage the boss arrives, and only killing it wins.</summary>
    public void OnStageTimeUp()
    {
        if (boss == null)
        {
            EndRun(true);
            return;
        }

        IsBossFight = true;
        boss.gameObject.SetActive(true);
        float zombieHealth = stage.waves.Count > 0 ? stage.waves[stage.waves.Count - 1].healthMultiplier : 1f;
        boss.BeginFight(spawner, uiManager, zombieHealth);
    }

    public void EndRun(bool victory)
    {
        if (State != RunState.Running) return;
        State = victory ? RunState.Victory : RunState.Defeat;
        if (boss != null) boss.StopFight();

        RunResult result = BuildResult(victory);
        Bank(ref result);

        Time.timeScale = 0f;
        if (uiManager != null) uiManager.ShowRunEnd(result);
    }

    private RunResult BuildResult(bool victory)
    {
        PlayerManager player = PlayerManager.Instance;
        int kills = player.zombiesKilled;
        GameDataManager manager = GameDataManager.Instance;
        RunConfig config = manager != null ? manager.RunConfig : null;
        bool isReplay = manager != null && CampaignRules.IsCleared(manager.gameData, StageNumber);

        return new RunResult
        {
            victory = victory,
            isEndless = IsEndless,
            distanceMeters = DistanceMeters,
            seconds = timer.ElapsedSeconds,
            kills = kills,
            collectedScrap = player.scrapCount,
            killScrap = RunRules.KillScrap(kills, SpecialistSquad.Instance.ScrapMultiplier, config),
            stageReward = victory && stage != null ? CampaignRules.StageReward(stage, StageNumber, isReplay) : 0,
            stageNumber = StageNumber,
            isReplay = isReplay
        };
    }

    // Everything changes in memory first and is saved once, so a crash cannot keep half of it.
    private void Bank(ref RunResult result)
    {
        GameDataManager manager = GameDataManager.Instance;
        if (manager == null)
        {
            Debug.LogWarning("Run not saved: the game did not boot through Initialization.");
            result.roster = new RosterOutcome();
            return;
        }

        GameData data = manager.gameData;
        int tierBefore = SanctuaryRules.Tier(data, manager.SanctuaryConfig);
        RosterOutcome outcome = RosterRules.ResolveRun(data, result.victory, pendingRescue);
        RescueRules.RecordRun(data, outcome.rescued != null, manager.RunConfig);
        data.totalScrap += result.Total;
        if (result.isEndless) result.records = EndlessRules.RecordBests(data, result.distanceMeters, result.seconds, result.kills);
        result.roster = outcome;
        // After the payout, which may cover a Medevac.
        RunRules.LoseUnsavable(data, result,
            RewardedAds.IsReady(AdPlacement.EmergencyMedevac), RewardedAds.IsReady(AdPlacement.DoubleScrap));
        result.unlockedNextStage = result.victory && StageNumber > 0 && CampaignRules.RecordClear(data, campaign, StageNumber);
        int tier = SanctuaryRules.Tier(data, manager.SanctuaryConfig);
        if (tier > tierBefore) result.unlockedTier = tier;
        if (result.victory && StageNumber > 0) result.nextStage = CampaignRules.NextStage(data, campaign, StageNumber);
        manager.SaveGame();
    }
}
