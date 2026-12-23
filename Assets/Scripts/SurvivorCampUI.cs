using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The Campfire: the squad's slots, what the squad adds up to, and the whole roster.
/// One of the building tabs in SanctuaryOverlayUI.
/// </summary>
public class SurvivorCampUI : MonoBehaviour
{
    private const float SLOT_BADGE_HEIGHT = 36f;
    private const float SLOT_BADGE_SPACE = 56f;

    [SerializeField] private Transform SurvivorRoster_Content;
    [SerializeField] private GameObject survivorListItemPrefab;
    [SerializeField] private GameObject emptyRosterMessage;
    [Tooltip("Also warns when the roster is too full to start a run.")]
    [SerializeField] private TextMeshProUGUI rosterCountText;

    private readonly List<SurvivorListItemUI> cards = new List<SurvivorListItemUI>();
    private readonly Button[] slotButtons = new Button[RosterRules.MAX_SLOTS];
    private readonly StatusBadge[] slotBadges = new StatusBadge[RosterRules.MAX_SLOTS];
    private readonly GameObject[] slotCrosses = new GameObject[RosterRules.MAX_SLOTS];
    private Button dismissModeButton;
    private bool isDismissing;
    private SanctuaryOverlayUI overlay;
    private TextMeshProUGUI modifiersText;
    private TextMeshProUGUI riskText;

    /// <summary>Called once, while the panel is still inactive.</summary>
    public void Build(MenuFactory factory, SanctuaryOverlayUI sanctuaryOverlay)
    {
        overlay = sanctuaryOverlay;

        RectTransform slots = MenuFactory.TopStrip(transform, "Slots", 0f, 200f);
        for (int i = 0; i < slotButtons.Length; i++)
        {
            int slot = i;
            slotButtons[i] = factory.Button(slots, "Slot " + (i + 1), new Vector2((i - 1) * 305f, 0f), new Vector2(290f, 180f), () => OnSlotTapped(slot));
            slotBadges[i] = StatusBadge.Create(slotButtons[i].transform, SLOT_BADGE_HEIGHT);
            TextMeshProUGUI cross = factory.Label(slotButtons[i].transform, "Remove", new Vector2(120f, 64f), new Vector2(36f, 36f), 30f);
            cross.text = "X";
            cross.color = MenuFactory.MUTED_COLOR;
            slotCrosses[i] = cross.gameObject;
        }

        RectTransform summary = MenuFactory.TopStrip(transform, "Summary", 205f, 120f);
        modifiersText = factory.Label(summary, "Modifiers", new Vector2(0f, 28f), new Vector2(900f, 54f), 38f);
        riskText = factory.Label(summary, "Risk", new Vector2(0f, -28f), new Vector2(900f, 54f), 38f);

        RectTransform heading = MenuFactory.TopStrip(transform, "Roster Tools", 325f, 80f);
        dismissModeButton = factory.Button(heading, "DISMISS", new Vector2(345f, 0f), new Vector2(210f, 70f), ToggleDismissing);
    }

    // Sending someone away is rare and final, so its buttons stay hidden until they are asked for.
    private void ToggleDismissing()
    {
        isDismissing = !isDismissing;
        Refresh();
    }

    // Someone can join while this is open: a late ad reward brings back a Specialist who was lost.
    private void AddMissingCards(GameData data)
    {
        foreach (Survivor survivor in data.specialistRoster)
        {
            if (cards.Exists(existing => existing.Survivor == survivor)) continue;
            var card = Instantiate(survivorListItemPrefab, SurvivorRoster_Content).GetComponent<SurvivorListItemUI>();
            card.Setup(survivor, OnCardAction, OnDismiss);
            cards.Add(card);
        }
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

    private void OnCardAction(Survivor survivor)
    {
        if (survivor.status == SurvivorStatus.Downed)
        {
            overlay.Show(SanctuaryBuilding.Hospital);
            return;
        }

        GameData data = GameDataManager.Instance.gameData;
        if (RosterRules.IsDeployed(data, survivor)) RosterRules.Undeploy(data, survivor);
        else RosterRules.Deploy(data, survivor);
        GameDataManager.Instance.SaveGame();
    }

    private void OnDismiss(SurvivorListItemUI card)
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
        AddMissingCards(data);
        ShowSlots(data);
        modifiersText.text = SquadText.DescribeModifiers(data);
        riskText.text = SquadText.DescribeRisk(data);

        int count = data.specialistRoster.Count;
        rosterCountText.text = RosterRules.IsOverCap(data)
            ? $"<color=#F87171>ROSTER {count}/{RosterRules.ROSTER_CAP}: dismiss {count - RosterRules.ROSTER_CAP} to start a run</color>"
            : $"ROSTER {count}/{RosterRules.ROSTER_CAP}";
        emptyRosterMessage.SetActive(count == 0);

        // A roster that is too full has to lose someone before the next run, so then the buttons show by themselves.
        bool isOverCap = RosterRules.IsOverCap(data);
        dismissModeButton.gameObject.SetActive(count > 0 && !isOverCap);
        dismissModeButton.GetComponentInChildren<TextMeshProUGUI>(true).text = isDismissing ? "DONE" : "DISMISS";

        // Ready, then Recovering, then Downed, each in the order they joined.
        int position = 0;
        foreach (SurvivorListItemUI card in cards) card.Refresh(isDismissing || isOverCap);
        for (SurvivorStatus status = SurvivorStatus.Ready; status <= SurvivorStatus.Downed; status++)
        {
            foreach (SurvivorListItemUI card in cards)
            {
                if (card.Status == status) card.transform.SetSiblingIndex(position++);
            }
        }
    }

    private void ShowSlots(GameData data)
    {
        List<Survivor> deployed = RosterRules.GetDeployed(data);
        int unlocked = RosterRules.SquadSlots(data);
        for (int i = 0; i < slotButtons.Length; i++)
        {
            bool isScarred = i < deployed.Count && deployed[i].isScarred;
            ShowScar(slotBadges[i], isScarred);
            slotCrosses[i].SetActive(i < deployed.Count);
            slotButtons[i].GetComponentInChildren<TextMeshProUGUI>(true).margin = new Vector4(12f, 14f, 12f, isScarred ? SLOT_BADGE_SPACE : 14f);

            if (i < deployed.Count) MenuFactory.SetButton(slotButtons[i], DescribeSlot(deployed[i]), true);
            else if (i < unlocked) MenuFactory.SetButton(slotButtons[i], "EMPTY SLOT", false);
            else MenuFactory.SetButton(slotButtons[i], $"SLOT {i + 1} LOCKED\n<color=#67E8F9>GO TO WORKSHOP</color>", true);
        }
    }

    // The only state someone in a slot can be in that changes what a defeat means.
    private static void ShowScar(StatusBadge badge, bool isScarred)
    {
        if (!isScarred)
        {
            badge.Hide();
            return;
        }
        badge.Show(BadgeKind.Scarred);
        ((RectTransform)badge.transform).anchoredPosition = new Vector2(-badge.Width * 0.5f, -58f);
    }

    private static string DescribeSlot(Survivor specialist)
    {
        return $"<b>{specialist.survivorName}</b>\n<size=85%>T{specialist.tier} {specialist.archetypeName}</size>";
    }
}
