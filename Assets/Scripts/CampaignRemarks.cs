using System;
using UnityEngine;

/// <summary>
/// What the squad says after some of the stages. It is written on the map beside the stage and stays there, and somebody says it
/// in the main menu after the win. Edit the texts in Assets/Resources/CampaignRemarks, then run Generate Road Map, which
/// writes them by hand and finds a free place for each.
/// </summary>
[CreateAssetMenu(menuName = "The Last Mile/Campaign Remarks")]
public class CampaignRemarks : ScriptableObject
{
    private const string PATH = "CampaignRemarks";

    [Serializable]
    public struct Remark
    {
        [Min(1)] public int stage;
        [Tooltip("As somebody says it. A line break starts a new line on the map.")]
        [TextArea(1, 2)] public string text;
        [Tooltip("Filled in by Generate Road Map: the middle of the note on the map, and its picture.")]
        public Vector2 at;
        public Sprite note;
    }

    public Remark[] remarks = new Remark[0];

    private static CampaignRemarks loaded;

    public static CampaignRemarks Loaded => loaded != null ? loaded : loaded = Resources.Load<CampaignRemarks>(PATH);

    /// <summary>The stage whose remark somebody still has to say in the main menu. Only as long as the game is open.</summary>
    public static int? Waiting { get; set; }

    /// <summary>After every run. Nobody talks about a win once the next run went wrong.</summary>
    public static void Note(RunResult result)
    {
        if (!result.victory) Waiting = null;
        else if (!result.isEndless && !result.isReplay && TryGet(result.stageNumber, out _)) Waiting = result.stageNumber;
    }

    /// <summary>The remark about this stage, if there is one.</summary>
    public static bool TryGet(int stage, out Remark found)
    {
        found = default;
        if (Loaded == null) return false;
        foreach (Remark remark in Loaded.remarks)
        {
            if (remark.stage != stage) continue;
            found = remark;
            return true;
        }
        return false;
    }
}
