using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// A roster card. Clicking it flips between the Specialist's name and their traits.
/// </summary>
public class SurvivorListItemUI : MonoBehaviour, IPointerClickHandler
{
    [Header("Panels")]
    [SerializeField] private GameObject frontPanel;
    [SerializeField] private GameObject backPanel;

    [Header("Front Panel")]
    [SerializeField] private TextMeshProUGUI survivorNameText;
    [SerializeField] private TextMeshProUGUI statusBadgeText;

    [Header("Back Panel")]
    [SerializeField] private TextMeshProUGUI back_survivorNameText;
    [SerializeField] private TextMeshProUGUI back_traitsText;

    private bool isFlipped = false;

    public void Setup(Survivor survivor)
    {
        survivorNameText.text = survivor.survivorName;
        statusBadgeText.text = BuildStatusText(survivor);
        back_survivorNameText.text = survivor.survivorName;
        back_traitsText.text = BuildTraitsText(survivor);
        ShowCurrentSide();
    }

    private static string BuildStatusText(Survivor survivor)
    {
        string color;
        switch (survivor.status)
        {
            case SurvivorStatus.Recovering: color = "#FACC15"; break;
            case SurvivorStatus.Downed: color = "#F87171"; break;
            default: color = "#4ADE80"; break;
        }

        string text = $"<color={color}>{survivor.status.ToString().ToUpperInvariant()}</color>";
        return survivor.isScarred ? text + "\n<color=#FB923C>SCARRED</color>" : text;
    }

    private static string BuildTraitsText(Survivor survivor)
    {
        var builder = new StringBuilder();
        foreach (string traitId in survivor.traitIds)
        {
            Trait trait = SanctuaryManager.Instance != null ? SanctuaryManager.Instance.GetTrait(traitId) : null;
            if (trait != null) builder.AppendLine($"<b>{trait.traitName}</b>: {trait.description}");
        }
        return builder.Length > 0 ? builder.ToString() : "<i>No Traits</i>";
    }

    private void ShowCurrentSide()
    {
        frontPanel.SetActive(!isFlipped);
        backPanel.SetActive(isFlipped);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        isFlipped = !isFlipped;
        ShowCurrentSide();
    }
}
