using UnityEngine;

/// <summary>Rules about one run's clock and payout. Changes data only; the caller saves.</summary>
public static class RunRules
{
    /// <summary>The breather left on the stage clock once the road ahead is empty.</summary>
    public const float CLEAR_ROAD_SECONDS = 3f;

    /// <summary>Seconds left in a stage. An empty road cuts a longer wait short.</summary>
    public static float TimeLeft(float duration, float elapsed, bool isRoadClear)
    {
        float timeLeft = Mathf.Max(0f, duration - elapsed);
        return isRoadClear ? Mathf.Min(timeLeft, CLEAR_ROAD_SECONDS) : timeLeft;
    }

    /// <summary>Scrap paid per kill, before traits. Rises in steps up to a cap, which is lower in the campaign. Pass a null config for the default tuning.</summary>
    public static float KillBonus(int kills, bool isEndless, RunConfig config)
    {
        RunConfig tuning = RunConfig.OrDefault(config);
        float cap = isEndless ? tuning.MaxKillBonus : tuning.MaxCampaignKillBonus;
        return Mathf.Min(1f + (kills / tuning.KillsPerBonusStep) * tuning.BonusPerStep, cap);
    }

    /// <summary>
    /// Scrap paid for a run's kills. The squad's multiplier is 1 plus its scrapBonus. It multiplies with Scrap Scavenging's,
    /// as it does for Vaults.
    /// </summary>
    public static int KillScrap(int kills, bool isEndless, float squadMultiplier, float scavengingMultiplier, RunConfig config)
    {
        return Mathf.RoundToInt(kills * KillBonus(kills, isEndless, config) * squadMultiplier * scavengingMultiplier);
    }

    /// <summary>Works out what a run pays, without changing anything. Null data means there is no save to check for a replay or upgrades.</summary>
    public static RunResult Tally(GameData data, RunReport report, SanctuaryConfig sanctuaryConfig, RunConfig config)
    {
        bool isReplay = data != null && CampaignRules.IsCleared(data, report.stageNumber);
        bool isEndless = report.stage == null;
        float scavenging = data != null ? SanctuaryRules.KillScrapMultiplier(data.scrapScavengingLevel, sanctuaryConfig) : 1f;
        int killScrap = KillScrap(report.kills, isEndless, report.scrapMultiplier, scavenging, config);
        return new RunResult
        {
            victory = report.victory,
            isEndless = isEndless,
            distanceMeters = report.distanceMeters,
            seconds = report.seconds,
            kills = report.kills,
            collectedScrap = report.collectedScrap,
            killScrap = killScrap,
            stageReward = report.victory && !isEndless ? CampaignRules.StageReward(report.stage, report.stageNumber, isReplay) : 0,
            extractionBonus = report.victory && isEndless ? EndlessRules.ExtractionBonus(report.collectedScrap + killScrap, config) : 0,
            stageNumber = report.stageNumber,
            isReplay = isReplay,
            roster = new RosterOutcome()
        };
    }

    /// <summary>Applies a finished run to the save: payout, roster, pity, bests and campaign progress. Call once per run.</summary>
    public static RunResult Bank(GameData data, RunReport report, CampaignData campaign, SanctuaryConfig sanctuaryConfig,
        RunConfig config, bool isMedevacAdReady, bool isDoubleScrapAdReady)
    {
        // First, because clearing the stage below would make every clear look like a replay.
        RunResult result = Tally(data, report, sanctuaryConfig, config);
        int tierBefore = SanctuaryRules.Tier(data, sanctuaryConfig);

        result.roster = RosterRules.ResolveRun(data, result.victory, report.rescue);
        RescueRules.RecordRun(data, result.roster.rescued != null, config);
        data.totalScrap += result.Total;
        result.bestBefore = data.bestEndlessDistanceMeters;
        if (result.isEndless) result.records = EndlessRules.RecordBests(data, result.distanceMeters, result.seconds, result.kills);
        // After the payout, which may cover a Medevac.
        LoseUnsavable(data, result, isMedevacAdReady, isDoubleScrapAdReady);

        if (!result.victory || result.stageNumber == 0) return result;
        result.unlockedNextStage = CampaignRules.RecordClear(data, campaign, result.stageNumber);
        int tier = SanctuaryRules.Tier(data, sanctuaryConfig);
        if (tier > tierBefore) result.unlockedTier = tier;
        result.nextStage = CampaignRules.NextStage(data, campaign, result.stageNumber);
        return result;
    }

    public static bool CanDoubleScrap(RunResult result) => !result.isDoubled && result.Lootable > 0;

    /// <summary>Pays the collected and kill Scrap a second time, but no stage reward or extraction bonus. Once per run.</summary>
    public static bool DoubleScrap(GameData data, ref RunResult result)
    {
        if (!CanDoubleScrap(result)) return false;

        data.totalScrap += result.Lootable;
        result.isDoubled = true;
        return true;
    }

    /// <summary>
    /// Loses everyone on their final chance whom nothing on the run-end screen can still save:
    /// not the Scrap in hand, not a free Medevac, and not the Scrap that doubling would add.
    /// </summary>
    public static void LoseUnsavable(GameData data, RunResult result, bool isMedevacAdReady, bool isDoubleScrapAdReady)
    {
        if (isMedevacAdReady) return;
        int extraScrap = isDoubleScrapAdReady && CanDoubleScrap(result) ? result.Lootable : 0;
        RosterRules.LoseUnaffordable(data, result.roster, extraScrap);
    }
}
