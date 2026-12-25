using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// What the RosterSheet at the Campfire shows: the squad's slots, what the squad adds up to, and everyone who is not in it.
/// Whoever is deployed leaves the list and stands in a slot instead.
/// </summary>
public class SurvivorCampUI : MonoBehaviour
{
    private const float WIDTH = 880f, SLOT_GAP = 14f;
    private const float SUMMARY_TOP = 212f, SUMMARY = 96f, TOOLS_TOP = 312f, TOOLS = 76f;
    private const float GROUP_HEIGHT = 56f;

    [SerializeField] private Transform SurvivorRoster_Content;
    [SerializeField] private GameObject emptyRosterMessage;
    [Tooltip("Also warns when the roster is too full to start a run.")]
    [SerializeField] private TextMeshProUGUI rosterCountText;

    private readonly List<RosterCardUI> cards = new List<RosterCardUI>();
    private readonly SlotUI[] slots = new SlotUI[RosterRules.MAX_SLOTS];
    private MenuFactory factory;
    private SanctuaryOverlayUI overlay;
    private GameObject awayHeading;
    private Button dismissModeButton;
    private bool isDismissing;
    private TextMeshProUGUI modifiersText, riskText;

    /// <summary>Called once, while the panel is still inactive.</summary>
    public void Build(MenuFactory menuFactory, SanctuaryOverlayUI sanctuaryOverlay)
    {
        factory = menuFactory;
        overlay = sanctuaryOverlay;

        RectTransform row = Middle(MenuFactory.TopStrip(transform, "Slots", 0f, SlotUI.HEIGHT));
        for (int i = 0; i < slots.Length; i++)
        {
            int slot = i;
            slots[i] = SlotUI.Create(factory, row, "Slot " + (i + 1), () => OnSlotTapped(slot));
            var place = (RectTransform)slots[i].transform;
            MenuFactory.Fill(place, i / (float)slots.Length, (i + 1f) / slots.Length);
            place.offsetMin = new Vector2(i == 0 ? 0f : SLOT_GAP * 0.5f, 0f);
            place.offsetMax = new Vector2(i == slots.Length - 1 ? 0f : -SLOT_GAP * 0.5f, 0f);
        }

        RectTransform summary = Middle(MenuFactory.TopStrip(transform, "Summary", SUMMARY_TOP, SUMMARY));
        modifiersText = factory.Line(MenuFactory.FromTop(summary, "Modifiers", 2f, 0f, SUMMARY * 0.5f - 2f), 36f, TextAlignmentOptions.Center);
        riskText = factory.Line(MenuFactory.FromTop(summary, "Risk", SUMMARY * 0.5f, 0f, SUMMARY * 0.5f - 2f), 34f, TextAlignmentOptions.Center);

        RectTransform tools = Middle(MenuFactory.TopStrip(transform, "Roster Tools", TOOLS_TOP, TOOLS));
        dismissModeButton = factory.Button(tools, "DISMISS", Vector2.zero, Vector2.zero, ToggleDismissing);
        var dismiss = (RectTransform)dismissModeButton.transform;
        dismiss.anchorMin = dismiss.anchorMax = dismiss.pivot = new Vector2(1f, 0.5f);
        dismiss.sizeDelta = new Vector2(210f, 66f);
        RectTransform count = rosterCountText.rectTransform;
        count.SetParent(tools, false);
        MenuFactory.Fill(count, 0f, 0.74f);
        count.pivot = new Vector2(0.5f, 0.5f);
        rosterCountText.font = factory.TitleFont;
        rosterCountText.alignment = TextAlignmentOptions.Left;
        rosterCountText.enableAutoSizing = true;
        rosterCountText.fontSizeMin = 28f;
        rosterCountText.fontSizeMax = 46f;

        RectTransform heading = MenuFactory.FullScreen(SurvivorRoster_Content, "Away");
        heading.anchorMin = heading.anchorMax = new Vector2(0.5f, 1f);
        heading.sizeDelta = new Vector2(WIDTH, GROUP_HEIGHT);
        TextMeshProUGUI away = factory.Line(MenuFactory.FullScreen(heading, "Text"), 38f, TextAlignmentOptions.BottomLeft);
        away.font = factory.TitleFont;
        away.color = MenuFactory.MUTED_COLOR;
        away.text = "RECOVERING AND DOWNED";
        awayHeading = heading.gameObject;
    }

    // As wide as the cards below, on any screen.
    private static RectTransform Middle(RectTransform strip)
    {
        strip.anchorMin = new Vector2(0.5f, 1f);
        strip.anchorMax = new Vector2(0.5f, 1f);
        strip.sizeDelta = new Vector2(WIDTH, strip.sizeDelta.y);
        return strip;
    }

    // Sending someone away is rare and final, so its buttons stay hidden until they are asked for.
    private void ToggleDismissing()
    {
        isDismissing = !isDismissing;
        Refresh();
    }

    void OnEnable()
    {
        if (overlay == null) return;
        GameDataManager.Instance.Saved += Refresh;
        isDismissing = false;
        Refresh();
    }

    void OnDisable()
    {
        if (GameDataManager.Instance != null) GameDataManager.Instance.Saved -= Refresh;
    }

    private void OnSlotTapped(int slot)
    {
        GameData data = GameDataManager.Instance.gameData;
        if (slot >= RosterRules.SquadSlots(data))
        {
            overlay.Show(SanctuaryBuilding.Workshop);
            return;
        }
        List<Survivor> deployed = RosterRules.GetDeployed(data);
        if (slot >= deployed.Count) return;
        RosterRules.Undeploy(data, deployed[slot]);
        GameDataManager.Instance.SaveGame();
    }

    private void OnCardTapped(Survivor survivor)
    {
        if (survivor.status == SurvivorStatus.Downed)
        {
            overlay.Show(SanctuaryBuilding.Hospital);
            return;
        }
        if (RosterRules.Deploy(GameDataManager.Instance.gameData, survivor)) GameDataManager.Instance.SaveGame();
    }

    private void OnDismiss(RosterCardUI card)
    {
        cards.Remove(card);
        Destroy(card.gameObject);
        RosterRules.Dismiss(GameDataManager.Instance.gameData, card.Survivor);
        GameDataManager.Instance.SaveGame();
    }

    // Runs after every save. One action can change several cards, because deploying can replace someone.
    private void Refresh()
    {
        GameData data = GameDataManager.Instance.gameData;
        // Someone can join while this is open: a late ad reward brings back a Specialist who was lost.
        foreach (Survivor survivor in data.specialistRoster)
        {
            if (!cards.Exists(existing => existing.Survivor == survivor)) cards.Add(RosterCardUI.Create(factory, SurvivorRoster_Content, survivor, OnCardTapped, OnDismiss));
        }

        List<Survivor> deployed = RosterRules.GetDeployed(data);
        int unlocked = RosterRules.SquadSlots(data);
        for (int i = 0; i < slots.Length; i++)
        {
            if (i < deployed.Count) slots[i].ShowSpecialist(deployed[i]);
            else if (i < unlocked) slots[i].ShowEmpty();
            else slots[i].ShowLocked();
        }
        modifiersText.text = SquadText.DescribeModifiers(data);
        riskText.text = SquadText.DescribeRisk(data);

        // A roster that is too full has to lose someone before the next run, so then the buttons show by themselves.
        int count = data.specialistRoster.Count;
        bool isOverCap = RosterRules.IsOverCap(data), canDismiss = isDismissing || isOverCap;
        rosterCountText.text = isOverCap
            ? $"<color=#F87171>ROSTER {count}/{RosterRules.ROSTER_CAP}: DISMISS {count - RosterRules.ROSTER_CAP} TO START A RUN</color>"
            : $"ROSTER {count}/{RosterRules.ROSTER_CAP}";
        dismissModeButton.gameObject.SetActive(count > 0 && !isOverCap);
        dismissModeButton.GetComponentInChildren<TextMeshProUGUI>(true).text = isDismissing ? "DONE" : "DISMISS";
        ShowCards(data, deployed, canDismiss);
    }

    // The ones who can go come first. While someone has to be dismissed, those in the squad are listed too.
    private void ShowCards(GameData data, List<Survivor> deployed, bool canDismiss)
    {
        SanctuaryManager sanctuary = SanctuaryManager.Instance;
        cards.Sort((a, b) =>
        {
            int byState = a.Survivor.status.CompareTo(b.Survivor.status);
            return byState != 0 ? byState : RosterOrder.Compare(a.Survivor, b.Survivor, sanctuary.GetTrait, sanctuary.GetArchetype);
        });

        int position = 0, shown = 0;
        bool hasAway = false;
        foreach (RosterCardUI card in cards)
        {
            bool isListed = canDismiss || !deployed.Contains(card.Survivor);
            card.gameObject.SetActive(isListed);
            if (!isListed) continue;
            if (card.Survivor.status != SurvivorStatus.Ready && !hasAway)
            {
                hasAway = true;
                awayHeading.transform.SetSiblingIndex(position++);
            }
            card.Refresh(data, canDismiss);
            card.transform.SetSiblingIndex(position++);
            shown++;
        }
        awayHeading.SetActive(hasAway);
        emptyRosterMessage.SetActive(shown == 0);
        if (shown == 0) emptyRosterMessage.GetComponent<TextMeshProUGUI>().text = cards.Count > 0 ? "Everybody is in the squad." : "No Specialists yet. Rescue survivors on the highway.";
    }
}
