using UnityEngine;

/// <summary>Which personal bests a run broke.</summary>
public struct BrokenRecords
{
    public bool distance;
    public bool time;
    public bool kills;
}

/// <summary>
/// Every rule about Endless: when the squad can extract, what that pays, and its personal bests.
/// Changes data only; the caller saves.
/// </summary>
public static class EndlessRules
{
    public const float EXTRACTION_INTERVAL = 90f;
    public const float EXTRACTION_WINDOW = 12f;

    /// <summary>Seconds left to extract, or 0 while extraction is closed.</summary>
    public static float ExtractionTimeLeft(float elapsed)
    {
        if (elapsed < EXTRACTION_INTERVAL) return 0f;
        float timeLeft = EXTRACTION_WINDOW - elapsed % EXTRACTION_INTERVAL;
        return timeLeft > 0f ? timeLeft : 0f;
    }

    /// <summary>Runs from 0 to 1 as the next extraction gets closer, and stays full while it is open.</summary>
    public static float ExtractionProgress(float elapsed)
    {
        return ExtractionTimeLeft(elapsed) > 0f ? 1f : elapsed % EXTRACTION_INTERVAL / EXTRACTION_INTERVAL;
    }

    /// <summary>Extra Scrap for extracting with this much. Pass a null config for the default tuning.</summary>
    public static int ExtractionBonus(int scrap, RunConfig config)
    {
        return Mathf.RoundToInt(scrap * RunConfig.OrDefault(config).ExtractionBonus);
    }

    /// <summary>Each best stands alone,so one run can break any mix of them.</summary>
    public static BrokenRecords RecordBests(GameData data, int distanceMeters, int seconds, int kills)
    {
        return new BrokenRecords
        {
            distance = RaiseTo(ref data.bestEndlessDistanceMeters, distanceMeters),
            time = RaiseTo(ref data.bestEndlessSeconds, seconds),
            kills = RaiseTo(ref data.bestEndlessKills, kills)
        };
    }

    private static bool RaiseTo(ref int best, int value)
    {
        if (value <= best) return false;
        best = value;
        return true;
    }
}