using UnityEngine;

/// <summary>Downed is the pause while a Second Wind is on offer. It leads back to Running, or to an end.</summary>
public enum RunState { Running, Downed, Victory, Defeat }

/// <summary>What happened on the highway, before anything is paid out.</summary>
public struct RunReport
{
    public bool victory;
    /// <summary>Null in Endless.</summary>
    public StageData stage;
    /// <summary>0 outside the campaign.</summary>
    public int stageNumber;
    public int distanceMeters;
    public int seconds;
    public int kills;
    public int collectedScrap;
    /// <summary>1 plus the squad's scrapBonus.</summary>
    public float scrapMultiplier;
    /// <summary>The Specialist the squad reached, or null.</summary>
    public Survivor rescue;
}

/// <summary>What a finished run paid out and did to the roster.</summary>
public struct RunResult
{
    public bool victory;
    public bool isEndless;
    public int distanceMeters;
    public int seconds;
    public int kills;
    public BrokenRecords records;
    /// <summary>The longest Endless run before this one, in meters.</summary>
    public int bestBefore;
    public int collectedScrap;
    public int killScrap;
    public int stageReward;
    /// <summary>Only for extracting from Endless.</summary>
    public int extractionBonus;
    /// <summary>0 outside the campaign.</summary>
    public int stageNumber;
    public bool isReplay;
    public bool unlockedNextStage;
    /// <summary>The Sanctuary Tier this run unlocked, or 0.</summary>
    public int unlockedTier;
    /// <summary>The campaign stage the player can go straight on to, or 0.</summary>
    public int nextStage;
    /// <summary>True once an ad has paid Lootable a second time.</summary>
    public bool isDoubled;
    public RosterOutcome roster;
    /// <summary>What the squad earned on the road. The only part a 2x ad doubles.</summary>
    public int Lootable => collectedScrap + killScrap;
    /// <summary>Everything the run has paid, including a 2x ad.</summary>
    public int Total => Lootable * (isDoubled ? 2 : 1) + stageReward + extractionBonus;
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
    [SerializeField] private SecondWindPanel secondWindPanel;

    public RunState State { get; private set; } = RunState.Running;
    public bool IsBossFight { get; private set; }

    /// <summary>What the run paid out. Empty until it ends.</summary>
    public RunResult Result { get; private set; }

    /// <summary>The campaign stage being played, or 0 outside the campaign.</summary>
    public int StageNumber { get; private set; }

    public bool IsEndless => stage == null;

    /// <summary>True once a stage has nothing left to fight, shoot or pick up.</summary>
    public bool IsRoadClear => spawner.IsRoadClear();

    /// <summary>One world unit is one meter.</summary>
    public int DistanceMeters => Mathf.FloorToInt(PlayerManager.Instance.transform.position.z - startZ);

    public BiomeData Biome => stage != null && stage.biome != null ? stage.biome : endlessBiome;

    /// <summary>How the highway looks in this run. Null if no biome is set.</summary>
    public BiomeLook Look => Biome != null ? Biome.Look(StageNumber) : null;

#if !SWARM_SIM
    /// <summary>The bodies of the zombies in this run. Goes with the scene, so only one horde stays in memory.</summary>
    public HordeData Horde { get; private set; }
#endif

    // Joins the roster on Victory only.
    private Survivor pendingRescue;
    private BossController boss;
#if !SWARM_SIM
    private Convoy convoy;
#endif
    private float startZ;
    private bool hasUsedSecondWind;

    void Awake()
    {
        Instance = this;

        int? selected = SceneTransitionManager.Instance.SelectedStage;
        if (selected != null)
        {
            StageNumber = selected.Value;
            stage = campaign.GetStage(StageNumber);
        }
#if !SWARM_SIM
        if (Biome != null) Horde = HordeData.Load(Biome.horde);
#endif
    }

    // Built up front and hidden, so its arrival never causes a hitch.
    void Start()
    {
        startZ = PlayerManager.Instance.transform.position.z;
#if !SWARM_SIM
        convoy = Convoy.Create(PlayerManager.Instance, StageNumber, stage != null && stage.boss != null);
#endif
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
        AudioManager.PlayMusic(MusicTrack.Boss);
        boss.gameObject.SetActive(true);
        float zombieHealth = stage.waves.Count > 0 ? stage.waves[stage.waves.Count - 1].healthMultiplier : 1f;
        boss.BeginFight(spawner, uiManager, zombieHealth);
    }

    /// <summary>The squad is out of health. On a boss stage, one revive is on offer if an ad is ready for it.</summary>
    public void OnSquadDown()
    {
        if (State != RunState.Running) return;
        if (boss == null || hasUsedSecondWind || !RewardedAds.IsReady(AdPlacement.SecondWind))
        {
            EndRun(false);
            return;
        }

        State = RunState.Downed;
        Time.timeScale = 0f;
        secondWindPanel.Open(this);
    }

    /// <summary>Carries on with the fight exactly where it stopped.</summary>
    public void Revive()
    {
        if (State != RunState.Downed) return;
        hasUsedSecondWind = true;
        secondWindPanel.Close();
        State = RunState.Running;
        Time.timeScale = 1f;
        PlayerManager.Instance.Revive();
    }

    // Also ends a Downed run. A boss killed in the same physics step as the squad is still a victory:
    // there would be nothing left to revive for.
    public void EndRun(bool victory)
    {
        if (State != RunState.Running && State != RunState.Downed) return;
        if (State == RunState.Downed) secondWindPanel.Close();
        State = victory ? RunState.Victory : RunState.Defeat;
        if (boss != null) boss.StopFight();
        AudioManager.PlayRunEnd(victory);
        HapticsManager.Play(victory ? HapticCue.Victory : HapticCue.Defeat);

        Result = Settle(new RunReport
        {
            victory = victory,
            stage = stage,
            stageNumber = StageNumber,
            distanceMeters = DistanceMeters,
            seconds = timer.ElapsedSeconds,
            kills = PlayerManager.Instance.zombiesKilled,
            collectedScrap = PlayerManager.Instance.scrapCount,
            scrapMultiplier = SpecialistSquad.Instance.ScrapMultiplier,
            rescue = pendingRescue
        });

#if !SWARM_SIM
        CampaignRemarks.Note(Result);
        if (victory)
        {
            // Everything is paid and saved by now. Only the results wait.
            Time.timeScale = 1f;
            isRoadToClear = true;
            if (uiManager != null) uiManager.HideHud();
            Departure.Begin(PlayerManager.Instance, convoy, IsEndless || boss != null, ShowResults);
            return;
        }
#endif
        ShowResults();
    }

    private void ShowResults()
    {
#if !SWARM_SIM
        if (State == RunState.Defeat) // After a win the last of them are still on their way.
#endif
        Time.timeScale = 0f;
        if (uiManager != null) uiManager.ShowRunEnd(Result);
    }

#if !SWARM_SIM
    private bool isRoadToClear;

    // Not inside EndRun: the shot that won the run may still be going through the list of enemies.
    void Update()
    {
        if (!isRoadToClear) return;
        isRoadToClear = false;
        spawner.enabled = false;
        PlayerManager.Instance.StandDown();
        LaneHazard.ReleaseAll();
        for (int i = EnemyTarget.Active.Count - 1; i >= 0; i--)
        {
            if (i < EnemyTarget.Active.Count && EnemyTarget.Active[i] is ZombieLogic zombie) zombie.Collapse();
        }
        foreach (Gate gate in FindObjectsByType<Gate>()) gate.Clear();
        foreach (ScrapPickup pickup in FindObjectsByType<ScrapPickup>()) PoolManager.Release(pickup.gameObject);
        foreach (HelplessSurvivorPickup rescue in FindObjectsByType<HelplessSurvivorPickup>()) PoolManager.Release(rescue.gameObject);
    }
#endif

    // Everything changes in memory first and is saved once, so a crash cannot keep half of it.
    private RunResult Settle(RunReport report)
    {
        GameDataManager manager = GameDataManager.Instance;
        if (manager == null)
        {
            Debug.LogWarning("Run not saved: the game did not boot through Initialization.");
            return RunRules.Tally(null, report, null, null);
        }

        RunResult result = RunRules.Bank(manager.gameData, report, campaign, manager.SanctuaryConfig, manager.RunConfig,
            RewardedAds.IsReady(AdPlacement.EmergencyMedevac), RewardedAds.IsReady(AdPlacement.DoubleScrap));
        manager.SaveGame();
        return result;
    }
}
