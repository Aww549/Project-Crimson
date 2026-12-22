using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>A roster card. Everything that matters to a deployment choice is on its face.</summary>
public class SurvivorListItemUI : MonoBehaviour
{
    private static readonly Color DEPLOY_COLOR = new Color(0.16f, 0.5f, 0.25f);
    private static readonly Color REMOVE_COLOR = new Color(0.4f, 0.4f, 0.43f);
    private static readonly Color MEDEVAC_COLOR = new Color(0.75f, 0.35f, 0.08f);

    [SerializeField] private Image classSwatch;
    [SerializeField] private TextMeshProUGUI survivorNameText;
    [SerializeField] private TextMeshProUGUI classText;
    [SerializeField] private TextMeshProUGUI traitsText;
    [SerializeField] private TextMeshProUGUI statusBadgeText;
    [Tooltip("The permadeath warning. Shown only on Scarred Specialists.")]
    [SerializeField] private GameObject scarredBadge;
    [Tooltip("The Medevac deadline. Shares its place with the Scarred badge, because nobody is Scarred and Downed at once.")]
    [SerializeField] private GameObject deadlineBadge;
    [SerializeField] private TextMeshProUGUI deadlineText;
    [SerializeField] private Button actionButton;
    [SerializeField] private Image actionButtonImage;
    [SerializeField] private TextMeshProUGUI actionButtonText;
    [SerializeField] private Button dismissButton;
    [SerializeField] private TextMeshProUGUI dismissButtonText;

    private const float DISMISS_CONFIRM_SECONDS = 3f;

    private Survivor survivor;
    private Action<SurvivorListItemUI> dismissed;
    private Coroutine dismissConfirm;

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

        SurvivorArchetype archetype = SanctuaryManager.Instance.GetArchetype(survivor.archetypeName);
        survivorNameText.text = survivor.survivorName;
        if (archetype != null)
        {
            classSwatch.color = archetype.cardColor;
            classText.text = $"TIER {survivor.tier} {archetype.archetypeName.ToUpperInvariant()}\n<size=75%>{archetype.description}</size>";
        }
        traitsText.text = BuildTraitsText(survivor);
        Refresh();
    }

    /// <summary>Updates everything that can change while the roster is open.</summary>
    public void Refresh()
    {
        GameData data = GameDataManager.Instance.gameData;
        bool isDeployed = RosterRules.IsDeployed(data, survivor);

        statusBadgeText.text = BuildStatusText(survivor, isDeployed);
        bool isDowned = survivor.status == SurvivorStatus.Downed;
        scarredBadge.SetActive(survivor.isScarred && !isDowned);
        deadlineBadge.SetActive(isDowned);
        deadlineText.text = survivor.isFinalChance ? "FINAL CHANCE: LOST IF YOU START A RUN" : "1 run left to Medevac";

        switch (survivor.status)
        {
            case SurvivorStatus.Recovering:
                ShowAction("READY IN\n1 RUN", REMOVE_COLOR, false);
                break;
            case SurvivorStatus.Downed:
                ShowAction("TREAT IN\nHOSPITAL", MEDEVAC_COLOR, true);
                break;
            default:
                if (isDeployed) ShowAction("REMOVE", REMOVE_COLOR, true);
                else ShowAction(DeployText(data), DEPLOY_COLOR, true);
                break;
        }
    }

    // Names whoever would be sent back, so a swap is never a surprise.
    private string DeployText(GameData data)
    {
        Survivor replaced = RosterRules.WouldReplace(data, survivor);
        return replaced == null ? "DEPLOY" : $"SWAP FOR\n{replaced.survivorName.ToUpperInvariant()}";
    }

    private static void PlayClick() => AudioManager.Play(SoundId.UIClick);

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
        dismissButtonText.text = "Tap again to dismiss";
        yield return new WaitForSecondsRealtime(DISMISS_CONFIRM_SECONDS);
        dismissButtonText.text = "DISMISS";
        dismissConfirm = null;
    }

    private void ShowAction(string text, Color color, bool isAvailable)
    {
        actionButtonText.text = text;
        actionButtonImage.color = color;
        actionButton.interactable = isAvailable;
    }

    private static string BuildStatusText(Survivor survivor, bool isDeployed)
    {
        if (isDeployed) return "<color=#60A5FA>DEPLOYED</color>";
        switch (survivor.status)
        {
            case SurvivorStatus.Recovering: return "<color=#FACC15>RECOVERING</color>";
            case SurvivorStatus.Downed: return "<color=#F87171>DOWNED</color>";
            default: return "<color=#4ADE80>READY</color>";
        }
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
