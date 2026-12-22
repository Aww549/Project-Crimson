using UnityEditor;
using UnityEngine;

/// <summary>Playtest shortcuts for campaign progress. These change the real save.</summary>
public static class CampaignDebugMenu
{
    private const string ROOT = "The Last Mile/Debug/Campaign Progress (Play Mode)/";

    [MenuItem(ROOT + "Stage 1 Is Next")] private static void Stage1() => SetCurrentStage(1);
    [MenuItem(ROOT + "Stage 5 Is Next")] private static void Stage5() => SetCurrentStage(5);
    [MenuItem(ROOT + "Stage 10 Is Next")] private static void Stage10() => SetCurrentStage(10);
    [MenuItem(ROOT + "Stage 15 Is Next")] private static void Stage15() => SetCurrentStage(15);
    [MenuItem(ROOT + "All 15 Cleared")] private static void AllCleared() => SetCurrentStage(16);

    private static void SetCurrentStage(int number)
    {
        if (!Application.isPlaying || GameDataManager.Instance == null)
        {
            Debug.LogWarning("Enter Play Mode first: this changes the loaded save.");
            return;
        }

        GameData data = GameDataManager.Instance.gameData;
        data.currentStage = number;
        data.currentLocation = number > 5 ? 2 : 1;
        GameDataManager.Instance.SaveGame();
    }
}