using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The read-only Specialist roster. Lives in the SanctuaryOverlay scene, which is
/// loaded additively on top of SurvivorCamp.
/// </summary>
public class SurvivorCampUI : MonoBehaviour
{
    [Header("Navigation")]
    [SerializeField] private Button BackToUpgradesButton;

    [Header("Roster")]
    [SerializeField] private Transform SurvivorRoster_Content;
    [SerializeField] private GameObject survivorListItemPrefab;
    [SerializeField] private GameObject emptyRosterMessage;

    void Start()
    {
        BackToUpgradesButton.onClick.AddListener(OnClose);
        BuildRoster();
    }

    private void OnClose()
    {
        BackToUpgradesButton.interactable = false;
        SceneTransitionManager.Instance.CloseSanctuaryOverlay();
    }

    // Built once: the overlay is reloaded each time it opens.
    private void BuildRoster()
    {
        if (GameDataManager.Instance == null) return;

        var roster = GameDataManager.Instance.gameData.specialistRoster;
        emptyRosterMessage.SetActive(roster.Count == 0);

        foreach (var survivor in roster)
        {
            GameObject itemGO = Instantiate(survivorListItemPrefab, SurvivorRoster_Content);
            itemGO.GetComponent<SurvivorListItemUI>().Setup(survivor);
        }
    }

    private void OnDestroy()
    {
        if (BackToUpgradesButton != null) BackToUpgradesButton.onClick.RemoveListener(OnClose);
    }
}
