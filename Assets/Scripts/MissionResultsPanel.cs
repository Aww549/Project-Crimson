using System;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MissionResultsPanel : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private TextMeshProUGUI rewardText;
    [SerializeField] private TextMeshProUGUI survivorsLostText;
    [SerializeField] private Button primaryButton;
    [SerializeField] private TextMeshProUGUI primaryButtonLabel;

    private bool hasClaimed = false;
    private Func<MissionResult> onClaim; // returns result; may be null if already processed
    private Action onClosed;

    public void SetupPreview(string missionName,
                             string predictedRewardLine,
                             Func<MissionResult> onClaimCallback,
                             Action onClosedCallback)
    {
        onClaim = onClaimCallback;
        onClosed = onClosedCallback;
        hasClaimed = false;

        if (titleText != null) titleText.text = missionName;
        if (statusText != null) statusText.text = "Ready to Claim";
        if (rewardText != null) rewardText.text = $"Rewards: {predictedRewardLine}";
        if (survivorsLostText != null) survivorsLostText.text = "";

        if (primaryButton != null)
        {
            primaryButton.onClick.RemoveAllListeners();
            primaryButton.onClick.AddListener(OnPrimaryPressed);
            primaryButton.interactable = true;
        }
        if (primaryButtonLabel != null) primaryButtonLabel.text = "Claim";

        gameObject.SetActive(true);
    }

    public void SetupResult(MissionResult result, Action onClosedCallback)
    {
        onClaim = null;
        onClosed = onClosedCallback;
        hasClaimed = true;

        // Null-safe rendering (handles "already claimed" fall-through)
        string safeTitle = result?.missionName ?? "Mission";
        bool success = result != null && result.success;

        if (titleText != null) titleText.text = safeTitle;
        if (statusText != null) statusText.text = success ? "Success" : "Failed";

        if (rewardText != null)
        {
            string rewardLine = success
                ? $"+{result.rewardAmount} {result.rewardType}"
                : "No rewards";
            rewardText.text = $"Rewards: {rewardLine}";
        }

        if (survivorsLostText != null)
        {
            if (result != null && result.survivorsLostNames != null && result.survivorsLostNames.Count > 0)
            {
                var sb = new StringBuilder();
                sb.AppendLine("Survivors lost:");
                foreach (var name in result.survivorsLostNames)
                    sb.AppendLine($"- {name}");
                survivorsLostText.text = sb.ToString().TrimEnd();
            }
            else
            {
                survivorsLostText.text = "No casualties";
            }
        }

        if (primaryButton != null)
        {
            primaryButton.onClick.RemoveAllListeners();
            primaryButton.onClick.AddListener(ClosePanel);
            primaryButton.interactable = true;
        }
        if (primaryButtonLabel != null) primaryButtonLabel.text = "Close";

        gameObject.SetActive(true);
    }

    private void OnPrimaryPressed()
    {
        // First press: run claim inside the panel
        if (!hasClaimed && onClaim != null)
        {
            if (primaryButton != null) primaryButton.interactable = false;

            MissionResult result = null;
            try
            {
                result = onClaim.Invoke();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"MissionResultsPanel: Exception while claiming: {ex.Message}");
            }

            if (result == null)
            {
                // Mission already processed (or not found). Show a safe summary and switch to Close.
                if (statusText != null) statusText.text = "Processed";
                if (rewardText != null) rewardText.text = "Rewards: Already claimed";
                if (survivorsLostText != null) survivorsLostText.text = "";

                hasClaimed = true;
                if (primaryButton != null)
                {
                    primaryButton.onClick.RemoveAllListeners();
                    primaryButton.onClick.AddListener(ClosePanel);
                    primaryButton.interactable = true; // re-enable so user can close
                }
                if (primaryButtonLabel != null) primaryButtonLabel.text = "Close";
                return;
            }

            // Normal success/fail flow
            SetupResult(result, onClosed);
            return;
        }

        // Second press: Close
        ClosePanel();
    }

    private void ClosePanel()
    {
        onClosed?.Invoke();
        Destroy(gameObject);
    }
}

public class MissionResult
{
    public string missionName;
    public bool success;
    public MissionRewardType rewardType;
    public int rewardAmount;
    public System.Collections.Generic.List<string> survivorsLostNames = new System.Collections.Generic.List<string>();
}