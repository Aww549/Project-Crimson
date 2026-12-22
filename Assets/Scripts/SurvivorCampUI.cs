using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The Specialist roster, including Hospital Trauma Care. Lives in the SanctuaryOverlay scene,
/// which is loaded additively on top of SurvivorCamp.
/// </summary>
public class SurvivorCampUI : MonoBehaviour
{
    [Header("Navigation")]
    [SerializeField] private Button BackToUpgradesButton;

    [Header("Roster")]
    [SerializeField] private Transform SurvivorRoster_Content;
    [SerializeField] private GameObject survivorListItemPrefab;
    [SerializeField] private GameObject emptyRosterMessage;
    [SerializeField] private TextMeshProUGUI scrapText;

    private readonly List<SurvivorListItemUI> cards = new List<SurvivorListItemUI>();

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
            var card = itemGO.GetComponent<SurvivorListItemUI>();
            card.Setup(survivor, OnCardAction);
            cards.Add(card);
        }
        Refresh();
    }

    private void OnCardAction(Survivor survivor)
    {
        GameData data = GameDataManager.Instance.gameData;
        if (survivor.status == SurvivorStatus.Downed) RosterRules.Medevac(data, survivor);
        else if (RosterRules.IsDeployed(data, survivor)) RosterRules.Undeploy(data, survivor);
        else RosterRules.Deploy(data, survivor);
        GameDataManager.Instance.SaveGame();
        Refresh();
    }

    // One action can change several cards: deploying can replace someone, and a Medevac spends Scrap.
    private void Refresh()
    {
        scrapText.text = $"Scrap: {GameDataManager.Instance.gameData.totalScrap}";
        foreach (SurvivorListItemUI card in cards) card.Refresh();

        // Ready, then Recovering, then Downed, each in the order they joined.
        int position = 0;
        for (SurvivorStatus status = SurvivorStatus.Ready; status <= SurvivorStatus.Downed; status++)
        {
            foreach (SurvivorListItemUI card in cards)
            {
                if (card.Status == status) card.transform.SetSiblingIndex(position++);
            }
        }
    }

    private void OnDestroy()
    {
        if (BackToUpgradesButton != null) BackToUpgradesButton.onClick.RemoveListener(OnClose);
    }
}
