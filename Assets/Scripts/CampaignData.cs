using System.Collections.Generic;
using UnityEngine;

/// <summary>The campaign's stages in play order. Stage numbers start at 1.</summary>
[CreateAssetMenu(fileName = "Campaign", menuName = "The Last Mile/Campaign")]
public class CampaignData : ScriptableObject
{
    [SerializeField] private List<StageData> stages = new List<StageData>();

    public int StageCount => stages.Count;

    /// <summary>Returns the stage with this number, or null if there is none.</summary>
    public StageData GetStage(int number)
    {
        return number >= 1 && number <= stages.Count ? stages[number - 1] : null;
    }
}