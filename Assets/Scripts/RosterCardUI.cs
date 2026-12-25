using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One Specialist who is not in the squad. The whole card is the button: it deploys whoever is Ready, and leads to the
/// Hospital for whoever is Downed. A word at the right says what a tap does.
/// </summary>
public class RosterCardUI : MonoBehaviour
{
    private const float WIDTH = 880f, PAD = 24f, PORTRAIT = 134f, SIDE = 232f;
    private const float HEAD = 104f, LINE = 36f, LEAST_HEIGHT = 178f;
    private const float TOP = 14f, WORD_HEIGHT = 52f, BADGE_HEIGHT = 46f; // Everything at the right ends above the details.
    private const float DISMISS_CONFIRM_SECONDS = 3f;
    private static readonly Color DEPLOY_COLOR = new Color32(22, 118, 62, 255), TREAT_COLOR = new Color32(194, 65, 12, 255), HOVER_COLOR = new Color32(84, 101, 135, 255), PRESSED_COLOR = new Color32(108, 128, 168, 255);

    private Button card, dismissButton;
    private Portrait portrait;
    private TextMeshProUGUI nameText, classText, detailText, wordText, noteText;
    private Image word;
    private StatusBadge badge;
    private Action<RosterCardUI> dismissed;
    private Coroutine dismissConfirm;

    public Survivor Survivor { get; private set; }

    public static RosterCardUI Create(MenuFactory factory, Transform parent, Survivor specialist, Action<Survivor> tapped, Action<RosterCardUI> dismissed)
    {
        Button button = factory.Button(parent, specialist.survivorName, Vector2.zero, new Vector2(WIDTH, LEAST_HEIGHT), () => tapped(specialist));
        var card = button.gameObject.AddComponent<RosterCardUI>();
        card.card = button;
        card.Survivor = specialist;
        card.dismissed = dismissed;
        card.Build(factory);
        return card;
    }

    private void Build(MenuFactory factory)
    {
        card.GetComponentInChildren<TextMeshProUGUI>(true).text = "";
        card.GetComponent<MenuButtonAnimator>().SetPlate("UI/Plate", MenuFactory.PLATE_COLOR, HOVER_COLOR, PRESSED_COLOR);

        portrait = Portrait.Create(transform, new Vector2(0f, 1f), new Vector2(PAD + PORTRAIT * 0.5f, -PAD - PORTRAIT * 0.5f + 2f), PORTRAIT);
        float beside = PAD + PORTRAIT + 26f;
        nameText = factory.Line(MenuFactory.FromTop(transform, "Name", 16f, SIDE + PAD, 52f, beside), 46f, TextAlignmentOptions.Left);
        classText = factory.Line(MenuFactory.FromTop(transform, "Class", 66f, SIDE + PAD, 36f, beside), 30f, TextAlignmentOptions.Left);
        classText.font = factory.TitleFont;
        classText.characterSpacing = 3f;
        detailText = factory.Line(MenuFactory.FromTop(transform, "Details", HEAD, PAD, LINE, beside), 29f, TextAlignmentOptions.TopLeft);

        // Not a button of its own: the tap belongs to the card.
        RectTransform place = MenuFactory.FullScreen(transform, "Word");
        place.anchorMin = place.anchorMax = Vector2.one;
        place.pivot = Vector2.one;
        place.sizeDelta = new Vector2(SIDE - 20f, WORD_HEIGHT);
        place.anchoredPosition = new Vector2(-PAD, -TOP - 2f);
        word = MenuFactory.Plate(place, "UI/Rounded", DEPLOY_COLOR);
        wordText = factory.Line(MenuFactory.FullScreen(place, "Text"), 36f, TextAlignmentOptions.Center);
        wordText.font = factory.TitleFont;
        wordText.characterSpacing = 3f;
        noteText = factory.Line(MenuFactory.FullScreen(transform, "Note"), 28f, TextAlignmentOptions.Center);
        var note = (RectTransform)noteText.transform.parent;
        note.anchorMin = note.anchorMax = note.pivot = Vector2.one;
        note.sizeDelta = new Vector2(SIDE + 20f, 32f);
        note.anchoredPosition = new Vector2(-PAD + 20f, -TOP - WORD_HEIGHT - 2f);
        noteText.color = MenuFactory.MUTED_COLOR;

        badge = StatusBadge.Create(transform, BADGE_HEIGHT);
        var pill = (RectTransform)badge.transform;
        pill.anchorMin = pill.anchorMax = Vector2.one;
        pill.pivot = Vector2.one;

        dismissButton = factory.Button(transform, "Dismiss " + Survivor.survivorName, Vector2.zero, Vector2.zero, OnDismissTapped);
        var away = (RectTransform)dismissButton.transform;
        away.anchorMin = away.anchorMax = away.pivot = Vector2.one;
        away.sizeDelta = new Vector2(SIDE - 10f, 82f);
        away.anchoredPosition = new Vector2(-PAD, -TOP - 2f);
    }

    /// <summary>Everything that can change while the roster is open. Dismissing puts its own button in the word's place.</summary>
    public void Refresh(GameData data, bool isDismissing)
    {
        portrait.Show(Survivor);
        SurvivorArchetype archetype = SanctuaryManager.Instance.GetArchetype(Survivor.archetypeName);
        nameText.text = Survivor.survivorName;
        nameText.color = Survivor.status == SurvivorStatus.Ready ? MenuFactory.TEXT_COLOR : MenuFactory.MUTED_COLOR;
        classText.text = $"<color=#{ColorUtility.ToHtmlStringRGB(Portrait.TierColor(Survivor.tier))}>TIER {Survivor.tier}</color>  {Survivor.archetypeName.ToUpperInvariant()}";

        string details = Details(archetype, out int lines);
        detailText.text = details;
        ((RectTransform)detailText.transform.parent).offsetMin = new Vector2(PAD + PORTRAIT + 26f, -HEAD - lines * LINE);
        var rect = (RectTransform)transform;
        rect.sizeDelta = new Vector2(WIDTH, Mathf.Max(LEAST_HEIGHT, HEAD + lines * LINE + 20f));

        ShowWord(data, isDismissing);
        dismissButton.gameObject.SetActive(isDismissing);
        if (isDismissing && dismissConfirm == null) ShowDismiss("DISMISS");
    }

    private void ShowWord(GameData data, bool isDismissing)
    {
        bool isReady = Survivor.status == SurvivorStatus.Ready, isDowned = Survivor.status == SurvivorStatus.Downed;
        Survivor replaced = isReady ? RosterRules.WouldReplace(data, Survivor) : null;
        card.interactable = !isDismissing && (isReady || isDowned);
        word.gameObject.SetActive(!isDismissing && (isReady || isDowned));
        word.color = isReady ? DEPLOY_COLOR : TREAT_COLOR;
        wordText.text = isDowned ? "TREAT" : replaced != null ? "SWAP" : "DEPLOY";
        // Names whoever would be sent back, so a swap is never a surprise.
        noteText.text = !isDismissing && replaced != null ? "FOR " + replaced.survivorName.ToUpperInvariant() : "";

        if (isReady || isDismissing) badge.Hide();
        else
        {
            badge.Show(StatusBadge.Condition(Survivor));
            ((RectTransform)badge.transform).anchoredPosition = new Vector2(-PAD, isDowned ? -TOP - WORD_HEIGHT - 8f : -TOP - 4f);
        }
    }

    private string Details(SurvivorArchetype archetype, out int lines)
    {
        var text = new StringBuilder();
        lines = 0;
        void Add(string line)
        {
            text.Append(text.Length > 0 ? "\n" : "").Append(line);
        }
        switch (StatusBadge.Condition(Survivor))
        {
            case BadgeKind.FinalChance: Add("<color=#F87171><b>Lost if you start a run</b></color>"); break;
            case BadgeKind.Downed: Add("<color=#FB923C>1 run left to Medevac</color>"); break;
            case BadgeKind.Recovering: Add("Ready after 1 run"); break;
            default:
                if (Survivor.isScarred) Add("<color=#F87171><b>Scarred: the next defeat is permanent</b></color>");
                break;
        }
        // One sentence to a line, so nothing has to shrink.
        if (archetype != null) Add($"<color=#94A3B8>{archetype.description.Replace(". ", ".\n")}</color>");
        foreach (string id in Survivor.traitIds)
        {
            Trait trait = SanctuaryManager.Instance.GetTrait(id);
            if (trait != null) Add($"<color={(trait.isFlaw ? "#FB923C" : "#86EFAC")}><b>{trait.traitName}</b></color>  {trait.description}");
        }
        string details = text.ToString();
        foreach (char letter in details) if (letter == '\n') lines++;
        lines++;
        return details;
    }

    // Sending someone away is final, so it takes two taps.
    private void OnDismissTapped()
    {
        if (dismissConfirm != null)
        {
            dismissed(this);
            return;
        }
        dismissConfirm = StartCoroutine(ConfirmDismiss());
    }

    private IEnumerator ConfirmDismiss()
    {
        ShowDismiss("<color=#F87171>TAP AGAIN</color>");
        yield return new WaitForSecondsRealtime(DISMISS_CONFIRM_SECONDS);
        ShowDismiss("DISMISS");
        dismissConfirm = null;
    }

    private void ShowDismiss(string text) => MenuFactory.SetMainButton(dismissButton, text, true, ButtonLook.Alert);

    void OnDisable() => dismissConfirm = null;
}
