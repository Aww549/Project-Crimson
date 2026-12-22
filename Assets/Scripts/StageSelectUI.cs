using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The stage card on the Sanctuary screen. Decides which run Start Run begins.</summary>
public class StageSelectUI : MonoBehaviour
{
    private static readonly Color NEXT_COLOR = new Color(0.98f, 0.8f, 0.08f);
    private static readonly Color CLEARED_COLOR = new Color(0.29f, 0.87f, 0.5f);
    private static readonly Color LOCKED_COLOR = new Color(0.63f, 0.63f, 0.67f);

    [SerializeField] private CampaignData campaign;
    [SerializeField] private Button previousButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button startRunButton;
    [SerializeField] private TextMeshProUGUI stageText;
    [SerializeField] private TextMeshProUGUI locationText;
    [SerializeField] private TextMeshProUGUI statusText;

    private int selected = 1;

    void Start()
    {
        previousButton.onClick.AddListener(SelectPrevious);
        nextButton.onClick.AddListener(SelectNext);
        if (GameDataManager.Instance == null) return;

        selected = Mathf.Clamp(GameDataManager.Instance.gameData.currentStage, 1, campaign.StageCount);
        GameDataManager.Instance.Saved += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        if (GameDataManager.Instance != null) GameDataManager.Instance.Saved -= Refresh;
    }

    public void StartRun()
    {
        if (!CampaignRules.IsUnlocked(GameDataManager.Instance.gameData, selected)) return;
        SceneTransitionManager.Instance.LoadHighwayScene(selected);
    }

    private void SelectPrevious() => Select(selected - 1);
    private void SelectNext() => Select(selected + 1);

    private void Select(int number)
    {
        selected = Mathf.Clamp(number, 1, campaign.StageCount);
        Refresh();
    }

    private void Refresh()
    {
        GameData data = GameDataManager.Instance.gameData;
        StageData stage = campaign.GetStage(selected);
        bool isUnlocked = CampaignRules.IsUnlocked(data, selected);
        bool isCleared = CampaignRules.IsCleared(data, selected);

        stageText.text = $"STAGE {selected}";
        locationText.text = stage.biome != null ? stage.biome.locationName.ToUpperInvariant() : "";

        string status = isCleared ? "CLEARED" : !isUnlocked ? "LOCKED" : selected == data.currentStage ? "NEXT" : "TEST UNLOCK";
        statusText.text = CampaignRules.IsBossStage(selected) ? "BOSS - " + status : status;
        statusText.color = isCleared ? CLEARED_COLOR : isUnlocked ? NEXT_COLOR : LOCKED_COLOR;

        previousButton.interactable = selected > 1;
        nextButton.interactable = selected < campaign.StageCount;
        startRunButton.interactable = isUnlocked;
    }
}