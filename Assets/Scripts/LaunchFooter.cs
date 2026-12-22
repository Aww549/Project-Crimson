using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// The lower half of both launch views: who is deployed, who is at risk, and Start Run.
/// Shared, so Campaign and Endless always follow the same launch rules.
/// </summary>
public class LaunchFooter : MonoBehaviour
{
    private static readonly Color DISABLED_COLOR = new Color(0.45f, 0.47f, 0.52f);

    private TextMeshProUGUI squadText;
    private TextMeshProUGUI warningText;
    private Button startButton;
    private TextMeshProUGUI startText;

    public void Build(MenuFactory factory, MainMenu menu, UnityAction onStart)
    {
        MenuFactory.Card(transform, new Vector2(0f, -22f), new Vector2(860f, 200f));
        squadText = factory.Label(transform, "Squad", new Vector2(0f, 40f), new Vector2(860f, 70f), 46f);
        warningText = factory.Label(transform, "Warning", new Vector2(0f, -60f), new Vector2(860f, 120f), 38f);
        startButton = factory.Button(transform, "START RUN", new Vector2(0f, -220f), new Vector2(640f, 160f), onStart);
        startText = startButton.GetComponentInChildren<TextMeshProUGUI>();
        factory.Button(transform, "SANCTUARY", new Vector2(0f, -385f), new Vector2(640f, 120f), menu.GoToSanctuary);
        factory.Button(transform, "BACK", new Vector2(0f, -525f), new Vector2(640f, 100f), menu.ShowHome);
    }

    /// <summary>Pass false when the chosen stage itself cannot be played.</summary>
    public void Refresh(GameData data, bool isStageAvailable)
    {
        bool isOverCap = RosterRules.IsOverCap(data);
        squadText.text = SquadText.Describe(data);
        warningText.text = isOverCap ? OverCapText(data) : AtRiskText(data);

        startButton.interactable = isStageAvailable && !isOverCap;
        startText.text = isOverCap ? "ROSTER FULL" : isStageAvailable ? "START RUN" : "LOCKED";
        startText.color = startButton.interactable ? MenuFactory.TEXT_COLOR : DISABLED_COLOR;
    }

    private static string OverCapText(GameData data)
    {
        int count = data.specialistRoster.Count;
        return $"<color=#F87171><b>Roster {count}/{RosterRules.ROSTER_CAP}</b>\n"
            + $"Dismiss {count - RosterRules.ROSTER_CAP} in Sanctuary to start.</color>";
    }

    private static string AtRiskText(GameData data)
    {
        var builder = new StringBuilder();
        foreach (Survivor specialist in data.specialistRoster)
        {
            if (specialist.status != SurvivorStatus.Downed) continue;
            builder.AppendLine(specialist.isFinalChance
                ? $"<color=#F87171>{specialist.survivorName} is lost if you start. Medevac in Sanctuary.</color>"
                : $"<color=#FB923C>{specialist.survivorName} is Downed: 1 run left to Medevac.</color>");
        }
        return builder.ToString();
    }
}