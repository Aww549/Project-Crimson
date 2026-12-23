using UnityEditor;
using UnityEngine;

/// <summary>Playtest shortcuts for the tutorial. The About page has the same ones in development builds.</summary>
public static class TutorialDebugMenu
{
    [MenuItem("The Last Mile/Tutorial/Reset Tutorial (Play Mode)")]
    private static void ResetTutorial()
    {
        if (!Application.isPlaying || GameDataManager.Instance == null)
        {
            Debug.LogWarning("Enter Play Mode first: this changes the loaded save.");
            return;
        }
        GameDataManager.Instance.ReplayTutorial();
        Debug.Log("Tutorial reset. Every beat can show again, whatever the stage, until Play Mode ends.");
    }

    [MenuItem("The Last Mile/Tutorial/Select Tutorial Config")]
    private static void SelectConfig() => Selection.activeObject = Resources.Load<TutorialConfig>("TutorialConfig");
}
