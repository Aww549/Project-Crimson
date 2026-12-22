/// <summary>
/// Every rule about whether a stranded Specialist appears, and the pity that makes one likelier.
/// Changes data only; the caller saves. Pass a null config to use the default tuning.
/// </summary>
public static class RescueRules
{
    /// <summary>
    /// Decides one spot from a 0-1 roll. Pity adds to the chance and can take it past 1.
    /// An empty roster always gets a rescue, so permadeath can never end the game.
    /// The caller allows at most one per run.
    /// </summary>
    public static bool Appears(GameData data, bool isEndless, float roll, RunConfig config)
    {
        RunConfig tuning = RunConfig.OrDefault(config);
        float baseChance = isEndless ? tuning.EndlessRescueChance : tuning.StageRescueChance;
        return data.specialistRoster.Count == 0 || roll < baseChance + data.survivorPityChance;
    }

    /// <summary>Applies one finished run. Only bringing someone home resets pity, not merely seeing them.</summary>
    public static void RecordRun(GameData data, bool wasRescued, RunConfig config)
    {
        data.survivorPityChance = wasRescued ? 0f : data.survivorPityChance + RunConfig.OrDefault(config).PityIncrease;
    }
}
