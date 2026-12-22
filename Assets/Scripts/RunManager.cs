using UnityEngine;

public enum RunState { Running, Victory, Defeat }

/// <summary>What a finished run paid out.</summary>
public struct RunResult
{
    public bool victory;
    public int collectedScrap;
    public int killScrap;
    public int stageReward;
    public int Total => collectedScrap + killScrap + stageReward;
}

/// <summary>
/// Owns the state of one highway run. EndRun is the only place a run pays out,
/// so leaving the scene mid-run pays nothing.
/// </summary>
[DefaultExecutionOrder(-50)]
public class RunManager : MonoBehaviour
{
    private const float PITY_INCREASE = 0.05f;

    public static RunManager Instance { get; private set; }

    [Tooltip("The stage to play. Leave empty for the procedural endless road.")]
    public StageData stage;
    public UIManager uiManager;

    public RunState State { get; private set; } = RunState.Running;

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void EndRun(bool victory)
    {
        if (State != RunState.Running) return;
        State = victory ? RunState.Victory : RunState.Defeat;

        RunResult result = BuildResult(victory);
        BankResult(result);

        Time.timeScale = 0f;
        if (uiManager != null) uiManager.ShowRunEnd(result);
    }

    private RunResult BuildResult(bool victory)
    {
        PlayerManager player = PlayerManager.Instance;
        int kills = player.zombiesKilled;
        float killMultiplier = 1f + (kills / 10) * 0.1f;

        return new RunResult
        {
            victory = victory,
            collectedScrap = player.scrapCount,
            killScrap = Mathf.RoundToInt(kills * killMultiplier),
            stageReward = victory && stage != null ? stage.scrapReward : 0
        };
    }

    private static void BankResult(RunResult result)
    {
        GameDataManager data = GameDataManager.Instance;
        if (data == null)
        {
            Debug.LogWarning("Run not saved: the game did not boot through Initialization.");
            return;
        }

        if (!result.victory || !TryBankRescue(data))
        {
            data.gameData.survivorPityChance += PITY_INCREASE;
        }

        data.gameData.survivorsRescuedThisRun = 0;
        data.gameData.rescuedSurvivorArchetypeName = null;
        data.AddScrap(result.Total); // Also saves.
    }

    private static bool TryBankRescue(GameDataManager data)
    {
        string archetypeName = data.gameData.rescuedSurvivorArchetypeName;
        if (string.IsNullOrEmpty(archetypeName)) return false;

        var archetype = Resources.Load<SurvivorArchetype>("SurvivorArchetypes/" + archetypeName);
        if (archetype == null || SanctuaryManager.Instance == null)
        {
            Debug.LogError($"Could not bank rescued survivor '{archetypeName}'.");
            return false;
        }

        SanctuaryManager.Instance.CreateAndAddSurvivor(archetype);
        return true;
    }
}
