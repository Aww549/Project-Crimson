using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SurvivorCampUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject SanctuaryMainPanel;
    [SerializeField] private GameObject MissionDetailsPanel;
    [SerializeField] private GameObject SurvivorSelectionPanel;

    [Header("Main Navigation Buttons")]
    [SerializeField] private Button BackToUpgradesButton;

    [Header("Mission Detail Buttons")]
    [SerializeField] private Button SelectSurvivors_Button;
    [SerializeField] private Button Close_Button;

    [Header("Survivor Selection Buttons")]
    [SerializeField] private Button StartMission_Button;
    [SerializeField] private Button Cancel_Button;

    [Header("List Content Transforms")]
    [SerializeField] private Transform MissionList_Content;
    [SerializeField] private Transform SurvivorRoster_Content;
    [SerializeField] private Transform Selection_Content;

    [Header("Prefabs")]
    [SerializeField] private GameObject missionListItemPrefab;
    [SerializeField] private GameObject survivorListItemPrefab;
    [SerializeField] private GameObject survivorSelectionItemPrefab;

    [Header("Mission Details UI")]
    [SerializeField] private TextMeshProUGUI missionNameText;
    [SerializeField] private TextMeshProUGUI missionDescriptionText;
    [SerializeField] private TextMeshProUGUI missionDurationText;
    [SerializeField] private TextMeshProUGUI missionRewardText;
    [SerializeField] private TextMeshProUGUI missionSuccessChanceText;

    [Header("Results Panel")]
    [SerializeField] private MissionResultsPanel missionResultsPanelPrefab;
    [SerializeField] private Transform overlayRoot; // Optional: assign to a top-level overlay canvas

    private List<GameObject> spawnedMissionItems = new List<GameObject>();
    private List<GameObject> spawnedSanctuarySurvivorItems = new List<GameObject>();
    private List<GameObject> spawnedSelectionItems = new List<GameObject>();
    private List<Survivor> selectedSurvivors = new List<Survivor>();
    private MissionData currentMission;

    // Prevent stacking multiple results panels / handle click-through
    private MissionResultsPanel currentResultsPanel;

    void Start()
    {
        SetupButtonListeners();
        ShowSanctuaryPanel();
        RefreshAllLists();
    }

    private void SetupButtonListeners()
    {
        // Navigation
        if (BackToUpgradesButton != null) BackToUpgradesButton.onClick.AddListener(OnBackToCamp);
        if (Close_Button != null) Close_Button.onClick.AddListener(ShowSanctuaryPanel);
        if (Cancel_Button != null) Cancel_Button.onClick.AddListener(ShowMissionDetailsPanel);

        // Actions
        if (SelectSurvivors_Button != null) SelectSurvivors_Button.onClick.AddListener(OnSelectSurvivors);
        if (StartMission_Button != null) StartMission_Button.onClick.AddListener(OnStartMission);
    }

    // Allow child items to request a full refresh
    public void RefreshAllListsPublic() => RefreshAllLists();

    private void RefreshAllLists()
    {
        RefreshMissionList();
        RefreshSanctuarySurvivorList();
    }

    // --- Panel Navigation ---

    private void ShowSanctuaryPanel()
    {
        if (SanctuaryMainPanel != null) SanctuaryMainPanel.SetActive(true);
        if (MissionDetailsPanel != null) MissionDetailsPanel.SetActive(false);
        if (SurvivorSelectionPanel != null) SurvivorSelectionPanel.SetActive(false);
    }

    private void ShowMissionDetailsPanel()
    {
        if (SanctuaryMainPanel != null) SanctuaryMainPanel.SetActive(false);
        if (MissionDetailsPanel != null) MissionDetailsPanel.SetActive(true);
        if (SurvivorSelectionPanel != null) SurvivorSelectionPanel.SetActive(false);
    }

    private void ShowSurvivorSelectionPanel()
    {
        if (SanctuaryMainPanel != null) SanctuaryMainPanel.SetActive(false);
        if (MissionDetailsPanel != null) MissionDetailsPanel.SetActive(false);
        if (SurvivorSelectionPanel != null) SurvivorSelectionPanel.SetActive(true);
    }

    // --- Public Methods (Called by other UI elements) ---

    public void ShowMissionDetails(MissionData missionData)
    {
        currentMission = missionData;
        if (missionNameText != null) missionNameText.text = missionData.missionName;
        if (missionDescriptionText != null) missionDescriptionText.text = missionData.description;
        if (missionRewardText != null) missionRewardText.text = $"Reward: {missionData.baseRewardAmount} {missionData.rewardType}";
        if (missionDurationText != null) missionDurationText.text = $"Duration: {missionData.durationHours} Hours";
        if (missionSuccessChanceText != null) missionSuccessChanceText.text = GetFormattedSuccessChance(missionData.baseSuccessChance);

        ShowMissionDetailsPanel();
    }

    public void OnSurvivorToggleChanged(Survivor survivor, bool isSelected)
    {
        if (isSelected)
        {
            if (!selectedSurvivors.Contains(survivor)) selectedSurvivors.Add(survivor);
        }
        else
        {
            if (selectedSurvivors.Contains(survivor)) selectedSurvivors.Remove(survivor);
        }
    }

    // Called by MissionListItemUI when a mission is ready; opens popup with Claim inside panel
    public void ShowResultsPanelForReadyMission(string missionId)
    {
        if (MissionController.Instance == null || GameDataManager.Instance == null || missionResultsPanelPrefab == null)
            return;

        // Guard: single instance of results panel
        if (currentResultsPanel != null)
        {
            Debug.Log("Results panel already open; ignoring extra open request.");
            return;
        }

        var game = GameDataManager.Instance.gameData;
        var active = game.activeMissions.FirstOrDefault(m => m.missionId == missionId);
        if (active == null)
        {
            RefreshAllLists();
            return;
        }

        var missionData = MissionController.Instance.allPossibleMissions.FirstOrDefault(m => m.name == active.missionDataName);
        if (missionData == null)
        {
            RefreshAllLists();
            return;
        }

        // Predicted reward preview (base + trait reward modifiers)
        int predicted = missionData.baseRewardAmount;
        foreach (var sid in active.assignedSurvivorIds)
        {
            var s = game.sanctuarySurvivors.FirstOrDefault(x => x.survivorId == sid);
            if (s?.traits == null) continue;
            foreach (var t in s.traits.Where(t => t != null))
                predicted = Mathf.RoundToInt(predicted * (1f + t.rewardModifier));
        }
        string predictedLine = $"{predicted} {missionData.rewardType}";

        Transform parent = overlayRoot != null ? overlayRoot : this.transform;
        currentResultsPanel = Instantiate(missionResultsPanelPrefab, parent);

        currentResultsPanel.SetupPreview(
            missionName: missionData.missionName,
            predictedRewardLine: predictedLine,
            onClaimCallback: () =>
            {
                // Process claim (awards resources, handles casualties, removes mission, saves)
                var result = MissionController.Instance.ClaimMissionAndGetResult(active.missionId);
                return result; // may be null if already claimed; panel handles gracefully
            },
            onClosedCallback: () =>
            {
                // After closing, clear handle and rebuild lists (roster may have changed due to casualties)
                currentResultsPanel = null;
                ShowSanctuaryPanel();
                RefreshAllLists();
            }
        );
    }

    // --- Private UI Logic ---

    private void OnBackToCamp()
    {
        gameObject.SetActive(false);
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.LoadCampScene();
        }
        else
        {
            // Fallback: just hide this UI
            Debug.LogWarning("SceneTransitionManager not found. Hiding SurvivorCampUI only.");
        }
    }

    private void OnSelectSurvivors()
    {
        selectedSurvivors.Clear(); // start fresh each time
        ShowSurvivorSelectionPanel();
        RefreshSurvivorSelectionList();
    }

    private void OnStartMission()
    {
        if (currentMission == null)
        {
            Debug.LogWarning("OnStartMission: currentMission is null. Open a mission's details before starting.");
            return;
        }

        Debug.Log($"OnStartMission: Selected survivors count = {selectedSurvivors.Count} for mission '{currentMission.missionName}'");
        if (selectedSurvivors.Count > 0)
        {
            if (MissionController.Instance == null)
            {
                Debug.LogError("OnStartMission: MissionController.Instance is null.");
                return;
            }

            MissionController.Instance.StartMission(currentMission, selectedSurvivors);

            selectedSurvivors.Clear();
            ShowSanctuaryPanel();
            RefreshAllLists();
        }
        else
        {
            Debug.LogWarning("OnStartMission: No survivors selected. Aborting.");
        }
    }

    private void RefreshMissionList()
    {
        ClearSpawnedItems(spawnedMissionItems);
        if (GameDataManager.Instance != null && missionListItemPrefab != null && MissionList_Content != null && MissionController.Instance != null)
        {
            foreach (var mission in MissionController.Instance.allPossibleMissions)
            {
                GameObject itemGO = Instantiate(missionListItemPrefab, MissionList_Content);
                var itemUI = itemGO.GetComponent<MissionListItemUI>();
                if (itemUI != null)
                {
                    itemUI.Setup(mission, this);
                    spawnedMissionItems.Add(itemGO);
                }
            }

            var layoutGroup = MissionList_Content.GetComponent<LayoutGroup>();
            if (layoutGroup != null)
            {
                layoutGroup.enabled = false;
                layoutGroup.enabled = true;
            }
        }
    }

    private void RefreshSanctuarySurvivorList()
    {
        ClearSpawnedItems(spawnedSanctuarySurvivorItems);
        Debug.Log("Refreshing Sanctuary Survivor List...");
        if (GameDataManager.Instance != null && survivorListItemPrefab != null && SurvivorRoster_Content != null)
        {
            Debug.Log($"Found {GameDataManager.Instance.gameData.sanctuarySurvivors.Count} survivors in GameData.");
            foreach (var survivor in GameDataManager.Instance.gameData.sanctuarySurvivors)
            {
                Debug.Log($"  - Instantiating item for survivor: {survivor.survivorName}");
                GameObject itemGO = Instantiate(survivorListItemPrefab, SurvivorRoster_Content);
                var itemUI = itemGO.GetComponent<SurvivorListItemUI>();
                if (itemUI != null)
                {
                    itemUI.Setup(survivor);
                    spawnedSanctuarySurvivorItems.Add(itemGO);
                }
            }
            var layoutGroup = SurvivorRoster_Content.GetComponent<LayoutGroup>();
            if (layoutGroup != null)
            {
                layoutGroup.enabled = false;
                layoutGroup.enabled = true;
            }
        }
        else
        {
            Debug.LogWarning("Could not refresh sanctuary survivor list. References might be missing.");
        }
    }

    private void RefreshSurvivorSelectionList()
    {
        ClearSpawnedItems(spawnedSelectionItems);
        Debug.Log("Refreshing Survivor Selection List...");
        if (GameDataManager.Instance != null && survivorSelectionItemPrefab != null && Selection_Content != null)
        {
            Debug.Log($"Found {GameDataManager.Instance.gameData.sanctuarySurvivors.Count} survivors in GameData for selection.");
            foreach (var survivor in GameDataManager.Instance.gameData.sanctuarySurvivors)
            {
                if (survivor.status == SurvivorStatus.OnMission) continue;

                Debug.Log($"  - Instantiating selection item for survivor: {survivor.survivorName}");
                GameObject itemGO = Instantiate(survivorSelectionItemPrefab, Selection_Content);
                var itemUI = itemGO.GetComponent<SurvivorSelectionItemUI>();
                if (itemUI != null)
                {
                    itemUI.Setup(survivor, this);
                    spawnedSelectionItems.Add(itemGO);
                }
            }
            var layoutGroup = Selection_Content.GetComponent<LayoutGroup>();
            if (layoutGroup != null)
            {
                layoutGroup.enabled = false;
                layoutGroup.enabled = true;
            }
        }
        else
        {
            Debug.LogWarning("Could not refresh survivor selection list. References might be missing.");
        }
    }

    private void ClearSpawnedItems(List<GameObject> items)
    {
        foreach (var item in items)
        {
            if (item != null) Destroy(item);
        }
        items.Clear();
    }

    private string GetFormattedSuccessChance(float chance)
    {
        string colorHex = (chance > 0.75f) ? "#00FF00" : (chance > 0.4f) ? "#FFFF00" : "#FF0000";
        return $"Base Success: <color={colorHex}>{chance * 100}%</color>";
    }

    private void OnDestroy()
    {
        if (BackToUpgradesButton != null) BackToUpgradesButton.onClick.RemoveAllListeners();
        if (Close_Button != null) Close_Button.onClick.RemoveAllListeners();
        if (Cancel_Button != null) Cancel_Button.onClick.RemoveAllListeners();
        if (SelectSurvivors_Button != null) SelectSurvivors_Button.onClick.RemoveAllListeners();
        if (StartMission_Button != null) StartMission_Button.onClick.RemoveAllListeners();
    }
}