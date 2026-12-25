using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// The panel that starts a run: what is chosen and what it pays, who goes, who is at risk, and the two ways on. Campaign and
/// Endless share it, so both always follow the same launch rules. It lies at the bottom of an upright screen, and on the left
/// of a wide one, where the menu was.
/// </summary>
public class LaunchFooter : MonoBehaviour
{
    /// <summary>How much of an upright screen it takes.</summary>
    public const float HEIGHT = 648f;

    private const float SIDE = 60f, EDGE = 34f, BELOW = 300f; // The shutter goes on below the safe area.
    private const float TITLE_TOP = 40f, NOTE_TOP = 122f, SQUAD_TOP = 184f, SQUAD = 136f, WARNING_TOP = 334f, WARNING = 84f, BUTTONS_TOP = 432f, BUTTONS = 160f;
    private const float PORTRAIT = 126f, SANCTUARY = 300f, GAP = 20f;
    private const int MOST_WARNINGS = 2;
    private static readonly Color SCARRED_COLOR = new Color32(248, 113, 113, 255);

    private struct Seat
    {
        public Portrait portrait;
        public TextMeshProUGUI name, role;
        public GameObject empty;
    }

    private readonly Seat[] seats = new Seat[RosterRules.MAX_SLOTS];
    private TextMeshProUGUI titleText, noteText, payText, warningText;
    private Button startButton;
    private ButtonLook startLook;

    /// <summary>Where the rest of the view goes: above it, or beside it.</summary>
    public static RectTransform Upper(RectTransform view)
    {
        RectTransform upper = MenuFactory.FullScreen(view, "Upper");
        upper.offsetMin = ScreenShape.IsWide ? new Vector2(MenuBackdrop.WIDE_MENU, 0f) : new Vector2(0f, HEIGHT - EDGE * 0.5f);
        return upper;
    }

    public static LaunchFooter Create(MenuFactory factory, MainMenu menu, RectTransform view, string heading, UnityAction onStart, ButtonLook look = ButtonLook.Main)
    {
        bool isWide = ScreenShape.IsWide;
        RectTransform panel = MenuFactory.FullScreen(view, "Launch");
        if (isWide)
        {
            panel.anchorMax = new Vector2(0f, 1f);
            panel.offsetMin = new Vector2(-BELOW, -BELOW);
            panel.offsetMax = new Vector2(MenuBackdrop.WIDE_MENU, BELOW);
        }
        else
        {
            panel.anchorMax = new Vector2(1f, 0f);
            panel.offsetMin = new Vector2(0f, -BELOW);
            panel.offsetMax = new Vector2(0f, HEIGHT);
        }
        BuildingPanel.Shutter(MenuFactory.FullScreen(panel, "Shutter"));
        if (!isWide)
        {
            RectTransform edge = MenuFactory.FullScreen(panel, "Edge");
            edge.anchorMin = new Vector2(0f, 1f);
            edge.offsetMin = new Vector2(0f, -EDGE * 0.75f);
            edge.offsetMax = new Vector2(0f, EDGE * 0.25f);
            BuildingPanel.FootBar(edge);
        }

        // On a wide screen the same block hangs in the middle, under a heading of its own.
        RectTransform block = MenuFactory.FullScreen(panel, "Block");
        block.anchorMin = isWide ? new Vector2(0f, 0.5f) : new Vector2(0f, 1f);
        block.anchorMax = isWide ? new Vector2(1f, 0.5f) : Vector2.one;
        block.pivot = new Vector2(0.5f, 1f);
        block.offsetMin = new Vector2(isWide ? BELOW : 0f, 0f);
        block.offsetMax = Vector2.zero;
        block.sizeDelta = new Vector2(block.sizeDelta.x, HEIGHT);
        block.anchoredPosition = new Vector2(block.anchoredPosition.x, isWide ? HEIGHT * 0.5f - 60f : 0f);
        if (isWide)
        {
            TextMeshProUGUI name = factory.Title(block, heading, 0f);
            MenuFactory.PlaceFromTop(name.rectTransform, -150f, SIDE, 140f);
            name.alignment = TextAlignmentOptions.Left;
        }
        var footer = panel.gameObject.AddComponent<LaunchFooter>();
        footer.startLook = look;
        footer.Build(factory, menu, block, onStart);
        return footer;
    }

    private void Build(MenuFactory factory, MainMenu menu, RectTransform block, UnityAction onStart)
    {
        titleText = factory.Line(MenuFactory.FromTop(block, "Title", TITLE_TOP, SIDE, 84f), 84f, TextAlignmentOptions.Left);
        titleText.font = factory.TitleFont;
        payText = factory.Line(MenuFactory.FromTop(block, "Pay", TITLE_TOP + 6f, SIDE, 76f), 66f, TextAlignmentOptions.Right);
        payText.font = factory.TitleFont;
        payText.color = MenuFactory.GOLD_COLOR;
        noteText = factory.Line(MenuFactory.FromTop(block, "Note", NOTE_TOP, SIDE, 44f), 36f, TextAlignmentOptions.Left);
        noteText.font = factory.TitleFont;
        noteText.characterSpacing = 3f;

        // The whole row leads to Sanctuary, where the squad is put together.
        RectTransform row = MenuFactory.FromTop(block, "Squad", SQUAD_TOP, SIDE - 12f, SQUAD);
        Button squad = factory.Button(row, "Squad", Vector2.zero, Vector2.zero, menu.GoToSanctuary);
        MenuFactory.Fill((RectTransform)squad.transform, 0f, 1f);
        squad.GetComponentInChildren<TextMeshProUGUI>(true).text = "";
        for (int i = 0; i < seats.Length; i++)
        {
            RectTransform seat = MenuFactory.FullScreen(squad.transform, "Seat " + (i + 1));
            MenuFactory.Fill(seat, i / (float)seats.Length, (i + 1f) / seats.Length);
            var middle = new Vector2(12f + PORTRAIT * 0.5f, 0f);
            RectTransform hole = MenuFactory.FullScreen(seat, "Empty");
            hole.anchorMin = hole.anchorMax = new Vector2(0f, 0.5f);
            hole.anchoredPosition = middle;
            hole.sizeDelta = Vector2.one * PORTRAIT;
            MenuFactory.Icon(hole, "UI/Frame", new Color(1f, 1f, 1f, 0.14f), 0f);
            MenuFactory.Icon(hole, "UI/Icon_CombatTraining", new Color(1f, 1f, 1f, 0.16f), 34f);
            seats[i] = new Seat
            {
                portrait = Portrait.Create(seat, new Vector2(0f, 0.5f), middle, PORTRAIT), empty = hole.gameObject,
                name = Beside(factory, seat, "Name", 34f, 46f, 40f), role = Beside(factory, seat, "Role", 76f, 34f, 28f)
            };
            seats[i].name.font = seats[i].role.font = factory.TitleFont;
            seats[i].role.characterSpacing = 2f;
        }
        warningText = factory.Line(MenuFactory.FromTop(block, "Warning", WARNING_TOP, SIDE, WARNING), 32f, TextAlignmentOptions.Center);

        RectTransform ways = MenuFactory.FromTop(block, "Ways", BUTTONS_TOP, SIDE, BUTTONS);
        var camp = (RectTransform)factory.Button(ways, "SANCTUARY", Vector2.zero, Vector2.zero, menu.GoToSanctuary).transform;
        MenuFactory.Fill(camp, 0f, 0f);
        camp.offsetMax = new Vector2(SANCTUARY, 0f);
        startButton = factory.Button(ways, "START RUN", Vector2.zero, Vector2.zero, onStart);
        MenuFactory.Fill((RectTransform)startButton.transform, 0f, 1f);
        ((RectTransform)startButton.transform).offsetMin = new Vector2(SANCTUARY + GAP, 0f);
    }

    private static TextMeshProUGUI Beside(MenuFactory factory, RectTransform seat, string name, float top, float height, float size)
    {
        return factory.Line(MenuFactory.FromTop(seat, name, top, 4f, height, PORTRAIT + 34f), size, TextAlignmentOptions.Left);
    }

    /// <summary>What was chosen, in the words of the view above.</summary>
    public void Describe(string title, string note, Color noteColor, string pay)
    {
        titleText.text = title;
        noteText.text = note;
        noteText.color = noteColor;
        payText.text = pay;
    }

    /// <summary>Pass false when the chosen stage itself cannot be played.</summary>
    public void Refresh(GameData data, bool isStageAvailable)
    {
        List<Survivor> squad = RosterRules.GetDeployed(data);
        for (int i = 0; i < seats.Length; i++) ShowSeat(seats[i], i < squad.Count ? squad[i] : null, i < data.squadSlots);

        bool isOverCap = RosterRules.IsOverCap(data);
        warningText.text = isOverCap ? OverCapText(data) : AtRiskText(data);
        string label = isOverCap ? "ROSTER FULL" : isStageAvailable ? "START RUN" : "LOCKED";
        MenuFactory.SetMainButton(startButton, label, isStageAvailable && !isOverCap, startLook);
    }

    // Slots that are still locked stay out of it: they belong to the Workshop.
    private static void ShowSeat(Seat seat, Survivor specialist, bool isOpen)
    {
        seat.empty.SetActive(specialist == null && isOpen);
        seat.name.text = specialist != null ? specialist.survivorName.ToUpperInvariant() : isOpen ? "EMPTY" : "";
        seat.name.color = specialist != null ? MenuFactory.TEXT_COLOR : MenuFactory.DISABLED_COLOR;
        seat.role.text = "";
        seat.portrait.Hide();
        if (specialist == null) return;
        seat.portrait.Show(specialist); // Its sign says the class.
        seat.role.text = specialist.isScarred ? "SCARRED" : $"TIER {specialist.tier}";
        seat.role.color = specialist.isScarred ? SCARRED_COLOR : Portrait.TierColor(specialist.tier);
    }

    private static string OverCapText(GameData data)
    {
        int count = data.specialistRoster.Count;
        return $"<color=#F87171><b>Roster {count}/{RosterRules.ROSTER_CAP}</b>\nDismiss {count - RosterRules.ROSTER_CAP} in Sanctuary to start.</color>";
    }

    // Whoever is on their final chance comes first.
    private static string AtRiskText(GameData data)
    {
        var lines = new List<string>();
        foreach (Survivor specialist in data.specialistRoster)
        {
            if (specialist.status == SurvivorStatus.Downed && specialist.isFinalChance) lines.Add($"<color=#F87171>{specialist.survivorName} is lost if you start. Medevac in Sanctuary.</color>");
        }
        foreach (Survivor specialist in data.specialistRoster)
        {
            if (specialist.status == SurvivorStatus.Downed && !specialist.isFinalChance) lines.Add($"<color=#FB923C>{specialist.survivorName} is Downed: 1 run left to Medevac.</color>");
        }
        if (lines.Count > MOST_WARNINGS)
        {
            int more = lines.Count - MOST_WARNINGS + 1;
            lines.RemoveRange(MOST_WARNINGS - 1, more);
            lines.Add($"<color=#FB923C>{more} more need help in Sanctuary.</color>");
        }
        return string.Join("\n", lines);
    }
}
