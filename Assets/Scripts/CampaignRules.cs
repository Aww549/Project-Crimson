using UnityEngine;

/// <summary>
/// Every rule about campaign progress. Changes data only; the caller saves.
/// GameData.currentStage is the first uncleared stage, so everything below it is cleared.
/// </summary>
public static class CampaignRules
{
    public const string UNLOCK_ALL_KEY = "TheLastMile.UnlockAllStages";
    private const int STAGES_PER_BOSS = 5;

    public static bool IsBossStage(int number) => number > 0 && number % STAGES_PER_BOSS == 0;

    /// <summary>0 if this stage is a boss stage itself.</summary>
    public static int StagesToBoss(int number) => (STAGES_PER_BOSS - number % STAGES_PER_BOSS) % STAGES_PER_BOSS;

    public static bool IsCleared(GameData data, int number) => number > 0 && number < data.currentStage;

    public static bool IsUnlocked(GameData data, int number)
    {
#if UNITY_EDITOR
        // Set from the debug menu. The save keeps the real progress.
        // Headless runs share these preferences, so they ignore it.
        if (!Application.isBatchMode && UnityEditor.EditorPrefs.GetBool(UNLOCK_ALL_KEY, false)) return number > 0;
#endif
#if (UNITY_EDITOR || DEVELOPMENT_BUILD) && !SWARM_SIM
        if (IsAllUnlockedForTest) return number > 0;
#endif
        return number > 0 && number <= data.currentStage;
    }

#if (UNITY_EDITOR || DEVELOPMENT_BUILD) && !SWARM_SIM
    /// <summary>The same for a phone, from a button in About. Forgotten when the game closes.</summary>
    public static bool IsAllUnlockedForTest;
#endif

    /// <summary>The first boss opens Endless. Best runs from before that are kept.</summary>
    public const int ENDLESS_STAGE = 5;

    public static bool IsEndlessUnlocked(GameData data) => IsUnlocked(data, ENDLESS_STAGE + 1);

    /// <summary>Full on the first clear. Replays pay half for a boss stage and nothing for the rest.</summary>
    public static int StageReward(StageData stage, int number, bool isReplay)
    {
        if (!isReplay) return stage.scrapReward;
        return IsBossStage(number) ? stage.scrapReward / 2 : 0;
    }

    /// <summary>The stage that follows this one, or 0 if there is none or it is still locked.</summary>
    public static int NextStage(GameData data, CampaignData campaign, int number)
    {
        return campaign.GetStage(number + 1) != null && IsUnlocked(data, number + 1) ? number + 1 : 0;
    }

    /// <summary>Unlocks the next stage if this was the first uncleared one. Returns true if it did.</summary>
    public static bool RecordClear(GameData data, CampaignData campaign, int number)
    {
        if (number != data.currentStage) return false;

        data.currentStage++;
        StageData next = campaign.GetStage(data.currentStage);
        if (next == null) return false; // That was the last one.

        if (next.biome != null) data.currentLocation = next.biome.locationNumber;
        return true;
    }
}