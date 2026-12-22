using UnityEngine;

public enum RunState { Running, Victory, Defeat }

/// <summary>What a finished run paid out and did to the roster.</summary>
public struct RunResult
{
    public bool victory;
    public int collectedScrap;
    public int killScrap;
    public int stageReward;
    /// <summary>0 outside the campaign.</summary>
    public int stageNumber;
    public bool isReplay;
    public bool unlockedNextStage;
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
    private const float PITY_INCREASE = 0.15f;
    // Uncapped, the bonus would grow with the square of kills.
    private const float MAX_KILL_BONUS = 2f;

    public static RunManager Instance { get; private set; }

    [Tooltip("Replaced by the stage chosen in Sanctuary. Only used when the highway is loaded without a choice.")]
    public StageData stage;
    [SerializeField] private CampaignData campaign;
    [SerializeField] private BiomeData endlessBiome;
    public UIManager uiManager;

    public RunState State { get; private set; } = RunState.Running;

    /// <summary>The campaign stage being played, or 0 outside the campaign.</summary>
    public int StageNumber { get; private set; }

    public BiomeData Biome => stage != null && stage.biome != null ? stage.biome : endlessBiome;

    // Joins the roster on Victory only.
    private Survivor pendingRescue;

    void Awake()
    {
        Instance = this;

        int? selected = SceneTransitionManager.Instance.SelectedStage;
        if (selected == null) return;
        StageNumber = selected.Value;
        stage = campaign.GetStage(StageNumber);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void SetRescue(Survivor specialist)
    {
        pendingRescue = specialist;
    }

    public void EndRun(bool victory)
    {
        if (State != RunState.Running) return;
        State = victory ? RunState.Victory : RunState.Defeat;

        RunResult result = BuildResult(victory);
        Bank(ref result);

        Time.timeScale = 0f;
        if (uiManager != null) uiManager.ShowRunEnd(result);
    }

    private RunResult BuildResult(bool victory)
    {
        PlayerManager player = PlayerManager.Instance;
        int kills = player.zombiesKilled;
        float killBonus = Mathf.Min(1f + (kills / 10) * 0.1f, MAX_KILL_BONUS);
        bool isReplay = GameDataManager.Instance != null
            && CampaignRules.IsCleared(GameDataManager.Instance.gameData, StageNumber);

        return new RunResult
        {
            victory = victory,
            collectedScrap = player.scrapCount,
            killScrap = Mathf.RoundToInt(kills * killBonus * SpecialistSquad.Instance.ScrapMultiplier),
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
        RosterOutcome outcome = RosterRules.ResolveRun(data, result.victory, pendingRescue);
        data.survivorPityChance = outcome.rescued != null ? 0f : data.survivorPityChance + PITY_INCREASE;
        data.totalScrap += result.Total;
        result.roster = outcome;
        result.unlockedNextStage = result.victory && StageNumber > 0 && CampaignRules.RecordClear(data, campaign, StageNumber);
        manager.SaveGame();
    }
}
