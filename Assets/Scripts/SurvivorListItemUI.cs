using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A roster card. Everything that matters to a deployment choice is on its face, and never more than one button:
/// the one thing that can be done with this Specialist right now.
/// </summary>
public class SurvivorListItemUI : MonoBehaviour
{
    private static readonly Color DEPLOY_COLOR = new Color(0.16f, 0.5f, 0.25f);
    private static readonly Color REMOVE_COLOR = new Color(0.4f, 0.4f, 0.43f);
    private static readonly Color MEDEVAC_COLOR = new Color(0.75f, 0.35f, 0.08f);

    [SerializeField] private Image classSwatch;
    [SerializeField] private TextMeshProUGUI survivorNameText;
    [SerializeField] private TextMeshProUGUI classText;
    [SerializeField] private TextMeshProUGUI traitsText;
    [Tooltip("The strip along the bottom that says what a badge means for the next run. In the badge's color.")]
    [SerializeField] private Image notice;
    [SerializeField] private TextMeshProUGUI noticeText;
    [SerializeField] private Button actionButton;
    [SerializeField] private Image actionButtonImage;
    [SerializeField] private TextMeshProUGUI actionButtonText;
    [SerializeField] private Button dismissButton;
    [SerializeField] private TextMeshProUGUI dismissButtonText;

    private const float DISMISS_CONFIRM_SECONDS = 3f;
    private const float BADGE_HEIGHT = 42f;
    private static readonly Vector2 BADGE_POSITION = new Vector2(-24f, -40f);
    private const float HEIGHT = 250f;
    private const float NOTICE_HEIGHT = 62f;
    private const string GOLD = "#FACC15";

    private Survivor survivor;
    private Action<SurvivorListItemUI> dismissed;
    private Coroutine dismissConfirm;
    private StatusBadge deployedBadge;

    public Survivor Survivor => survivor;

    public SurvivorStatus Status => survivor.status;

    public void Setup(Survivor specialist, Action<Survivor> onAction, Action<SurvivorListItemUI> onDismiss)
    {
        survivor = specialist;
        dismissed = onDismiss;
        dismissButton.onClick.AddListener(OnDismissTapped);
        actionButton.onClick.AddListener(() => onAction(survivor));
        dismissButton.onClick.AddListener(PlayClick);
        actionButton.onClick.AddListener(PlayClick);

        deployedBadge = StatusBadge.Create(transform, BADGE_HEIGHT);
        var badge = (RectTransform)deployedBadge.transform;
        badge.anchorMin = badge.anchorMax = Vector2.one;
        badge.pivot = new Vector2(1f, 0.5f);
        badge.anchoredPosition = BADGE_POSITION;
        SurvivorArchetype archetype = SanctuaryManager.Instance.GetArchetype(survivor.archetypeName);
        survivorNameText.text = survivor.survivorName;
        if (archetype != null)
        {
            classSwatch.color = archetype.cardColor;
            string tier = survivor.tier >= SpecialistRules.TOP_TIER ? $"<color={GOLD}><b>TIER {survivor.tier}</b></color>" : $"TIER {survivor.tier}";
            classText.text = $"{tier} {archetype.archetypeName.ToUpperInvariant()}\n<size=75%>{archetype.description}</size>";
        }
        traitsText.text = BuildTraitsText(survivor);
    }

    /// <summary>Updates everything that can change while the roster is open. Dismissing puts Dismiss in the button's place on every card.</summary>
    public void Refresh(bool isDismissing)
    {
        GameData data = GameDataManager.Instance.gameData;
        bool isDeployed = RosterRules.IsDeployed(data, survivor);

        if (isDeployed) deployedBadge.Show(BadgeKind.Deployed);
        else deployedBadge.Hide();
        ShowNotice(StatusBadge.Condition(survivor));
        dismissButton.gameObject.SetActive(isDismissing);
        // There is nothing to do for someone who is recovering but wait, and the strip says so.
        actionButton.gameObject.SetActive(!isDismissing && survivor.status != SurvivorStatus.Recovering);

        switch (survivor.status)
        {
            case SurvivorStatus.Recovering:
                break;
            case SurvivorStatus.Downed:
                ShowAction("TREAT", MEDEVAC_COLOR);
                break;
            default:
                if (isDeployed) ShowAction("REMOVE", REMOVE_COLOR);
                else ShowAction(DeployText(data), DEPLOY_COLOR);
                break;
        }
    }

    private void ShowNotice(BadgeKind condition)
    {
        // Nobody is Scarred and Downed at once: a Scarred Specialist who goes down is gone.
        BadgeKind reason = condition == BadgeKind.Ready && survivor.isScarred ? BadgeKind.Scarred : condition;
        string text = NoticeText(reason);
        notice.gameObject.SetActive(text != null);
        var card = (RectTransform)transform;
        card.sizeDelta = new Vector2(card.sizeDelta.x, text != null ? HEIGHT + NOTICE_HEIGHT : HEIGHT);
        if (text == null) return;
        noticeText.text = text;
        notice.color = StatusBadge.Color(reason);
    }

    private static string NoticeText(BadgeKind reason)
    {
        switch (reason)
        {
            case BadgeKind.Scarred: return "SCARRED: NEXT DEFEAT IS PERMANENT";
            case BadgeKind.Downed: return "DOWNED: 1 RUN LEFT TO MEDEVAC";
            case BadgeKind.FinalChance: return "FINAL CHANCE: LOST NEXT RUN";
            case BadgeKind.Recovering: return "RECOVERING: READY AFTER 1 RUN";
            default: return null;
        }
    }

    // Names whoever would be sent back, so a swap is never a surprise.
    private string DeployText(GameData data)
    {
        Survivor replaced = RosterRules.WouldReplace(data, survivor);
        return replaced == null ? "DEPLOY" : $"SWAP\n<size=70%>FOR {replaced.survivorName.ToUpperInvariant()}</size>";
    }

    private static void PlayClick()
    {
        AudioManager.Play(SoundId.UIClick);
        HapticsManager.Play(HapticCue.Tap);
    }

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
        dismissButtonText.text = "TAP AGAIN";
        yield return new WaitForSecondsRealtime(DISMISS_CONFIRM_SECONDS);
        dismissButtonText.text = "DISMISS";
        dismissConfirm = null;
    }

    private void ShowAction(string text, Color color)
    {
        actionButtonText.text = text;
        actionButtonImage.color = color;
    }

    private static string BuildTraitsText(Survivor survivor)
    {
        var builder = new StringBuilder();
        foreach (string traitId in survivor.traitIds)
        {
            Trait trait = SanctuaryManager.Instance.GetTrait(traitId);
            if (trait == null) continue;
            string color = trait.isFlaw ? "#FB923C" : "#86EFAC";
            builder.AppendLine($"<color={color}><b>{trait.traitName}</b></color>: {trait.description}");
        }
        return builder.Length > 0 ? builder.ToString() : "<i>No traits</i>";
    }
}
