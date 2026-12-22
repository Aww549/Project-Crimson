using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MissionListItemUI : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI missionNameText;
    public TextMeshProUGUI missionDurationText;
    public TextMeshProUGUI missionRewardText;

    [Header("State UI")]
    public Button selectButton;
    public GameObject inProgressGroup;
    public TextMeshProUGUI stateText;
    public TextMeshProUGUI inProgressTimerText;

    private MissionData assignedMission;
    private SurvivorCampUI survivorCampUI;
    private float nextRefreshAt = 0f;

    public void Setup(MissionData missionData, SurvivorCampUI owningUI)
    {
        assignedMission = missionData;
        survivorCampUI = owningUI;

        if (missionNameText != null) missionNameText.text = missionData.missionName;
        if (missionDurationText != null) missionDurationText.text = $"{missionData.durationHours} Hours";
        if (missionRewardText != null) missionRewardText.text = $"Reward: {missionData.baseRewardAmount} {missionData.rewardType}";

        if (selectButton != null)
        {
            selectButton.onClick.RemoveAllListeners();
            selectButton.onClick.AddListener(OnMissionClicked);
        }

        if (inProgressGroup != null) inProgressGroup.SetActive(false);
        RefreshState();
    }

    void OnEnable() => RefreshState();

    void Update()
    {
        if (Time.unscaledTime >= nextRefreshAt)
        {
            nextRefreshAt = Time.unscaledTime + 0.5f;
            RefreshState();
        }
    }

    public void OnMissionClicked()
    {
        if (survivorCampUI == null || assignedMission == null) return;

        var game = GameDataManager.Instance?.gameData;
        if (game == null) return;

        var active = game.activeMissions.FirstOrDefault(m => m.missionDataName == assignedMission.name);

        if (active != null && active.isReadyToClaim)
        {
            // New flow: open popup in preview mode; claim happens inside the panel
            survivorCampUI.ShowResultsPanelForReadyMission(active.missionId);
        }
        else
        {
            survivorCampUI.ShowMissionDetails(assignedMission);
        }
    }

    private void RefreshState()
    {
        var game = GameDataManager.Instance?.gameData;
        if (assignedMission == null || game == null)
        {
            SetAvailableState();
            return;
        }

        var active = game.activeMissions.FirstOrDefault(m => m.missionDataName == assignedMission.name);
        if (active == null)
        {
            SetAvailableState();
            return;
        }

        if (active.isReadyToClaim)
        {
            SetReadyToClaimState();
        }
        else
        {
            SetInProgressState(active);
        }
    }

    private void SetAvailableState()
    {
        if (inProgressGroup != null) inProgressGroup.SetActive(false);
        if (stateText != null) stateText.text = string.Empty;
        if (inProgressTimerText != null) inProgressTimerText.text = string.Empty;
        if (selectButton != null) selectButton.interactable = true;
    }

    private void SetInProgressState(ActiveMission active)
    {
        if (inProgressGroup != null) inProgressGroup.SetActive(true);
        if (stateText != null) stateText.text = "In Progress";
        if (selectButton != null) selectButton.interactable = false;

        if (inProgressTimerText != null)
        {
            long remainingTicks = active.missionEndTimeTicks - DateTime.UtcNow.Ticks;
            if (remainingTicks < 0) remainingTicks = 0;
            var ts = TimeSpan.FromTicks(remainingTicks);
            inProgressTimerText.text = $"{(int)ts.TotalMinutes:00}:{ts.Seconds:00}";
        }
    }

    private void SetReadyToClaimState()
    {
        if (inProgressGroup != null) inProgressGroup.SetActive(true);
        if (stateText != null) stateText.text = "Ready to Claim";
        if (inProgressTimerText != null) inProgressTimerText.text = "00:00";
        if (selectButton != null) selectButton.interactable = true; // Opens popup to claim
    }
}