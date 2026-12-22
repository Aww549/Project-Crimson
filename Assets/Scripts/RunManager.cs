using UnityEngine;

public enum RunState { Running, Victory, Defeat }

/// <summary>What a finished run paid out and did to the roster.</summary>
public struct RunResult
{
    public bool victory;
    public int collectedScrap;
    public int killScrap;
    public int stageReward;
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

    public static RunManager Instance { get; private set; }

    [Tooltip("The stage to play. Leave empty for the procedural endless road.")]
    public StageData stage;
    public UIManager uiManager;

    public RunState State { get; private set; } = RunState.Running;

    // Joins the roster on Victory only.
    private Survivor pendingRescue;

    void Awake()
    {
        Instance = this;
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
        result.roster = Bank(result);

        Time.timeScale = 0f;
        if (uiManager != null) uiManager.ShowRunEnd(result);
    }

    private RunResult BuildResult(bool victory)
    {
        PlayerManager player = PlayerManager.Instance;
        int kills = player.zombiesKilled;
        float killMultiplier = (1f + (kills / 10) * 0.1f) * SpecialistSquad.Instance.ScrapMultiplier;

        return new RunResult
        {
            victory = victory,
            collectedScrap = player.scrapCount,
            killScrap = Mathf.RoundToInt(kills * killMultiplier),
            stageReward = victory && stage != null ? stage.scrapReward : 0
        };
    }

    // Everything changes in memory first and is saved once, so a crash cannot keep half of it.
    private RosterOutcome Bank(RunResult result)
    {
        GameDataManager manager = GameDataManager.Instance;
        if (manager == null)
        {
            Debug.LogWarning("Run not saved: the game did not boot through Initialization.");
            return new RosterOutcome();
        }

        GameData data = manager.gameData;
        RosterOutcome outcome = RosterRules.ResolveRun(data, result.victory, pendingRescue);
        data.survivorPityChance = outcome.rescued != null ? 0f : data.survivorPityChance + PITY_INCREASE;
        data.totalScrap += result.Total;
        manager.SaveGame();
        return outcome;
    }
}
