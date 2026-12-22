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

    /// <summary>Scrap paid per kill, before traits. Rises in steps up to a cap. Pass a null config for the default tuning.</summary>
    public static float KillBonus(int kills, RunConfig config)
    {
        RunConfig tuning = RunConfig.OrDefault(config);
        return Mathf.Min(1f + (kills / tuning.KillsPerBonusStep) * tuning.BonusPerStep, tuning.MaxKillBonus);
    }

    /// <summary>Scrap paid for a run's kills. The multiplier is 1 plus the squad's scrapBonus.</summary>
    public static int KillScrap(int kills, float scrapMultiplier, RunConfig config)
    {
        return Mathf.RoundToInt(kills * KillBonus(kills, config) * scrapMultiplier);
    }

    public static bool CanDoubleScrap(RunResult result) => !result.isDoubled && result.Total > 0;

    /// <summary>Pays the run's Scrap a second time. Once per run.</summary>
    public static bool DoubleScrap(GameData data, ref RunResult result)
    {
        if (!CanDoubleScrap(result)) return false;

        data.totalScrap += result.Total;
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
        int extraScrap = isDoubleScrapAdReady && CanDoubleScrap(result) ? result.Total : 0;
        RosterRules.LoseUnaffordable(data, result.roster, extraScrap);
    }
}
