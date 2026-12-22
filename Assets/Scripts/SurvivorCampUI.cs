using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The Specialist roster screen.
/// </summary>
public class SurvivorCampUI : MonoBehaviour
{
    [Header("Navigation")]
    [SerializeField] private Button BackToUpgradesButton;

    [Header("Roster")]
    [SerializeField] private Transform SurvivorRoster_Content;
    [SerializeField] private GameObject survivorListItemPrefab;

    private readonly List<GameObject> spawnedRosterItems = new List<GameObject>();

    void Start()
    {
        if (BackToUpgradesButton != null) BackToUpgradesButton.onClick.AddListener(OnBackToCamp);
        RefreshRoster();
    }

    private void OnBackToCamp()
    {
        gameObject.SetActive(false);
        SceneTransitionManager.Instance.LoadCampScene();
    }

    private void RefreshRoster()
    {
        foreach (var item in spawnedRosterItems)
        {
            if (item != null) Destroy(item);
        }
        spawnedRosterItems.Clear();

        if (GameDataManager.Instance == null) return;

        foreach (var survivor in GameDataManager.Instance.gameData.specialistRoster)
        {
            GameObject itemGO = Instantiate(survivorListItemPrefab, SurvivorRoster_Content);
            itemGO.GetComponent<SurvivorListItemUI>().Setup(survivor);
            spawnedRosterItems.Add(itemGO);
        }
    }

    private void OnDestroy()
    {
        if (BackToUpgradesButton != null) BackToUpgradesButton.onClick.RemoveListener(OnBackToCamp);
    }
}
