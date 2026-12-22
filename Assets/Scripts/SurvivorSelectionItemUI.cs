using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// A selectable Specialist row. Kept for the Phase 3 Squad Loadout picker.
/// </summary>
public class SurvivorSelectionItemUI : MonoBehaviour
{
    [Header("UI References")]
    public Toggle selectionToggle;
    public TextMeshProUGUI survivorNameText;
    public TextMeshProUGUI survivorTraitsText;

    private Survivor assignedSurvivor;
    private Action<Survivor, bool> onSelectionChanged;

    /// <summary>
    /// Populates the row and reports toggle changes to the owning screen.
    /// </summary>
    public void Setup(Survivor survivor, Action<Survivor, bool> selectionChanged)
    {
        assignedSurvivor = survivor;
        onSelectionChanged = selectionChanged;

        if (survivorNameText != null) survivorNameText.text = survivor.survivorName;
        if (survivorTraitsText != null) survivorTraitsText.text = BuildTraitsText(survivor);
        if (selectionToggle != null) selectionToggle.onValueChanged.AddListener(OnToggleChanged);
    }

    private static string BuildTraitsText(Survivor survivor)
    {
        var names = new List<string>();
        foreach (string traitId in survivor.traitIds)
        {
            Trait trait = SanctuaryManager.Instance != null ? SanctuaryManager.Instance.GetTrait(traitId) : null;
            if (trait != null) names.Add(trait.traitName);
        }
        return names.Count > 0 ? string.Join(", ", names) : "<i>No Traits</i>";
    }

    private void OnToggleChanged(bool isOn)
    {
        onSelectionChanged?.Invoke(assignedSurvivor, isOn);
    }

    void OnDestroy()
    {
        if (selectionToggle != null) selectionToggle.onValueChanged.RemoveListener(OnToggleChanged);
    }
}
