using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds the main menu's views. MainMenu decides which one is showing. The look behind and above them, the backdrop in
/// the scene and the title prefab, lives in Assets/MenuBackdrop and knows nothing about this.
/// </summary>
public class MainMenuStyler : MonoBehaviour
{
    // Everything is measured up from the bottom edge, so the buttons stay under the thumb on tall phones.
    private const float HOME_STRIP_HEIGHT = 700f;
    private static readonly Vector2 VIEW_SLIDE = new Vector2(0f, -60f);

    [Header("--- Core References ---")]
    [Tooltip("The main canvas to build the UI under.")]
    public Canvas parentCanvas;
    [Tooltip("A prefab for the menu buttons. Must have MenuButtonAnimator attached.")]
    public GameObject buttonPrefab;
    [Tooltip("The font for the view titles (e.g., Bebas Neue SDF).")]
    public TMP_FontAsset titleFont;
    [Tooltip("The game's title, placed in the upper part of the Home view. Purely visual.")]
    [SerializeField] private GameObject titlePrefab;

    [Tooltip("The stages offered in the Campaign view.")]
    [SerializeField] private CampaignData campaign;

    private MainMenu mainMenuLogic;

    void Start()
    {
        mainMenuLogic = GetComponent<MainMenu>();
        if (mainMenuLogic == null)
        {
            Debug.LogError("MainMenuStyler requires the MainMenu script on the same GameObject!");
            return;
        }

        CreateViews();
    }

    void CreateViews()
    {
        var factory = new MenuFactory(buttonPrefab, titleFont);
        RectTransform safeArea = MenuFactory.FullScreen(parentCanvas.transform, "SafeArea");
        safeArea.gameObject.AddComponent<SafeAreaFitter>();

        RectTransform home = MenuFactory.FullScreen(safeArea, "HomeView");
        Instantiate(titlePrefab, home);
        SettingsPanel settings = SettingsPanel.Create(factory, safeArea);
        CreateButtons(home, factory, settings);

        // Built inactive, so each view first refreshes when it is shown.
        RectTransform campaignView = MenuFactory.FullScreen(safeArea, "CampaignView");
        campaignView.gameObject.SetActive(false);
        campaignView.gameObject.AddComponent<CampaignPanel>().Build(factory, mainMenuLogic, campaign);

        RectTransform endlessView = MenuFactory.FullScreen(safeArea, "EndlessView");
        endlessView.gameObject.SetActive(false);
        endlessView.gameObject.AddComponent<EndlessPanel>().Build(factory, mainMenuLogic);

        foreach (RectTransform view in new[] { home, campaignView, endlessView }) PanelTransition.Add(view.gameObject, VIEW_SLIDE);
        settings.transform.SetAsLastSibling(); // Over every view.
        mainMenuLogic.SetViews(home.gameObject, campaignView.gameObject, endlessView.gameObject);
    }

    void CreateButtons(Transform parent, MenuFactory factory, SettingsPanel settings)
    {
        RectTransform strip = MenuFactory.BottomStrip(parent, "Buttons", HOME_STRIP_HEIGHT);
        Button campaignButton = factory.Button(strip, "CAMPAIGN", new Vector2(0f, 220f), new Vector2(860f, 190f), mainMenuLogic.ShowCampaign);
        MenuFactory.SetMainButton(campaignButton, $"CAMPAIGN\n<size=55%>{NextStageText()}</size>", true);
        factory.Button(strip, "ENDLESS", new Vector2(-220f, 30f), new Vector2(420f, 150f), mainMenuLogic.ShowEndless);
        Button sanctuaryButton = factory.Button(strip, "SANCTUARY", new Vector2(220f, 30f), new Vector2(420f, 150f), mainMenuLogic.GoToSanctuary);
        ShowAlert(sanctuaryButton.transform);
        factory.Button(strip, "SETTINGS", new Vector2(0f, -122f), new Vector2(860f, 110f), settings.Open);

        // Phones close apps themselves.
        if (Application.isMobilePlatform) return;
        var exit = (RectTransform)factory.Button(parent, "EXIT", Vector2.zero, new Vector2(180f, 80f), mainMenuLogic.ExitGame).transform;
        exit.anchorMin = exit.anchorMax = exit.pivot = Vector2.zero;
        exit.anchoredPosition = new Vector2(40f, 40f);
    }

    private string NextStageText()
    {
        if (GameDataManager.Instance == null) return "";
        int number = GameDataManager.Instance.gameData.currentStage;
        StageData stage = campaign.GetStage(number);
        if (stage == null) return "ALL STAGES CLEARED";
        return $"STAGE {number}" + (stage.biome != null ? $" \u2014 {stage.biome.locationName.ToUpperInvariant()}" : "");
    }

    // The most urgent patient, so nobody is lost for want of a look into the Hospital.
    private static void ShowAlert(Transform button)
    {
        if (GameDataManager.Instance == null) return;
        int downed = 0, finalChance = 0;
        foreach (Survivor specialist in GameDataManager.Instance.gameData.specialistRoster)
        {
            if (specialist.status != SurvivorStatus.Downed) continue;
            if (specialist.isFinalChance) finalChance++;
            else downed++;
        }
        if (finalChance + downed == 0) return;

        StatusBadge badge = StatusBadge.Create(button, 44f);
        badge.Show(finalChance > 0 ? BadgeKind.FinalChance : BadgeKind.Downed, finalChance > 0 ? $"{finalChance} FINAL CHANCE" : $"{downed} DOWNED");
        ((RectTransform)badge.transform).anchoredPosition = new Vector2(196f - badge.Width, 75f);
    }
}