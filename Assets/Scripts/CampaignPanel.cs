using UnityEngine;

/// <summary>The Campaign view: the road map, and the panel that starts the chosen stage. Opens at the first uncleared one.</summary>
public class CampaignPanel : MonoBehaviour
{
    private static readonly Color NEXT_COLOR = new Color(0.98f, 0.8f, 0.08f);
    private static readonly Color CLEARED_COLOR = new Color(0.29f, 0.87f, 0.5f);
    private static readonly Color LOCKED_COLOR = new Color(0.63f, 0.63f, 0.67f);

    private CampaignData campaign;
    private RoadMap map;
    private LaunchFooter footer;
    private int selected = 1;

    public void Build(MenuFactory factory, MainMenu menu, CampaignData campaignData)
    {
        campaign = campaignData;
        var view = (RectTransform)transform;
        map = RoadMap.Create(factory, LaunchFooter.Upper(view), Select, menu.ShowEndless);
        footer = LaunchFooter.Create(factory, menu, view, "CAMPAIGN", StartRun);
        factory.BackButton(transform, menu.ShowHome);
    }

    void OnEnable()
    {
        if (campaign == null || GameDataManager.Instance == null) return;
        GameDataManager.Instance.Saved += Refresh;
        selected = Mathf.Clamp(GameDataManager.Instance.gameData.currentStage, 1, campaign.StageCount);
        Refresh();
        map.Show(GameDataManager.Instance.gameData, selected, true);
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
        bool isUnlocked = CampaignRules.IsUnlocked(data, selected), isCleared = CampaignRules.IsCleared(data, selected);

        string status = isCleared ? "CLEARED" : !isUnlocked ? "LOCKED" : selected == data.currentStage ? "NEXT" : "TEST UNLOCK";
        string place = stage.biome != null ? stage.biome.locationName.ToUpperInvariant() + "  " : "";
        string words = $"<color=#{ColorUtility.ToHtmlStringRGB(MenuFactory.TEXT_COLOR)}>{place}</color>{(stage.boss != null ? "BOSS, " : "")}{status}";
        int reward = CampaignRules.StageReward(stage, selected, isCleared);
        footer.Describe($"STAGE {selected}", words, isCleared ? CLEARED_COLOR : isUnlocked ? NEXT_COLOR : LOCKED_COLOR, reward > 0 ? $"{MenuFactory.SCRAP} {reward}" : "");
        footer.Refresh(data, isUnlocked);
        map.Show(data, selected, false);
    }
}
