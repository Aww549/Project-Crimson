using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The Campaign view: pick a stage and start it. Opens on the first uncleared stage.</summary>
public class CampaignPanel : MonoBehaviour
{
    private static readonly Color NEXT_COLOR = new Color(0.98f, 0.8f, 0.08f);
    private static readonly Color CLEARED_COLOR = new Color(0.29f, 0.87f, 0.5f);
    private static readonly Color LOCKED_COLOR = new Color(0.63f, 0.63f, 0.67f);

    private CampaignData campaign;
    private LaunchFooter footer;
    private Button previousButton;
    private Button nextButton;
    private TextMeshProUGUI stageText;
    private TextMeshProUGUI locationText;
    private TextMeshProUGUI statusText;
    private RectTransform progressFill;

    private int selected = 1;

    public void Build(MenuFactory factory, MainMenu menu, CampaignData campaignData)
    {
        campaign = campaignData;
        factory.Title(transform, "CAMPAIGN", 620f);
        MenuFactory.Card(transform, new Vector2(0f, 330f), new Vector2(860f, 340f));
        previousButton = factory.Button(transform, "<", new Vector2(-340f, 330f), new Vector2(140f, 220f), () => Select(selected - 1));
        nextButton = factory.Button(transform, ">", new Vector2(340f, 330f), new Vector2(140f, 220f), () => Select(selected + 1));
        stageText = factory.Label(transform, "Stage", new Vector2(0f, 400f), new Vector2(500f, 120f), 96f);
        locationText = factory.Label(transform, "Location", new Vector2(0f, 305f), new Vector2(500f, 60f), 42f);
        statusText = factory.Label(transform, "Status", new Vector2(0f, 235f), new Vector2(500f, 60f), 42f);
        progressFill = MenuFactory.Bar(transform, new Vector2(0f, 185f), new Vector2(780f, 12f), CLEARED_COLOR);

        footer = gameObject.AddComponent<LaunchFooter>();
        footer.Build(factory, menu, StartRun);
    }

    void OnEnable()
    {
        if (campaign == null || GameDataManager.Instance == null) return;
        GameDataManager.Instance.Saved += Refresh;
        Select(GameDataManager.Instance.gameData.currentStage);
    }

    void OnDisable()
    {
        if (GameDataManager.Instance != null) GameDataManager.Instance.Saved -= Refresh;
    }

    private void StartRun()
    {
        if (!CampaignRules.IsUnlocked(GameDataManager.Instance.gameData, selected)) return;
        SceneTransitionManager.Instance.LoadHighwayScene(selected);
    }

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
        statusText.text = stage.boss != null ? "BOSS - " + status : status;
        statusText.color = isCleared ? CLEARED_COLOR : isUnlocked ? NEXT_COLOR : LOCKED_COLOR;

        MenuFactory.SetBar(progressFill, (data.currentStage - 1f) / campaign.StageCount);

        previousButton.interactable = selected > 1;
        nextButton.interactable = selected < campaign.StageCount;
        footer.Refresh(data, isUnlocked);
    }
}