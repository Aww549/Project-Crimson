using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Builds the main menu's views. MainMenu decides which one is showing. The look behind and above them, the backdrop in
/// the scene and the title prefab, lives in Assets/MenuBackdrop and knows nothing about this.
/// </summary>
public class MainMenuStyler : MonoBehaviour
{
    // Everything is measured up from the bottom edge, so the buttons stay under the thumb on tall phones.
    private const float HOME_STRIP_HEIGHT = 700f;
    private const float MARK_ALPHA = 0.55f;
    private static readonly Color DIVIDER_COLOR = new Color(1f, 1f, 1f, 0.18f);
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
        AddMode(factory, strip, "CAMPAIGN", NextStageText(), ClearedText(), 235f, ButtonLook.Main, mainMenuLogic.ShowCampaign);
        AddMode(factory, strip, "ENDLESS", BestRunText(), ">>>", 40f, ButtonLook.Endless, mainMenuLogic.ShowEndless);

        // Smaller and past a line, because these are not ways to play.
        MenuFactory.Card(strip, new Vector2(0f, -78f), new Vector2(860f, 3f)).color = DIVIDER_COLOR;
        Button sanctuaryButton = factory.Button(strip, "SANCTUARY", new Vector2(-220f, -155f), new Vector2(420f, 105f), mainMenuLogic.GoToSanctuary);
        ShowAlert(sanctuaryButton.transform);
        factory.Button(strip, "SETTINGS", new Vector2(220f, -155f), new Vector2(420f, 105f), settings.Open);

        // Phones close apps themselves.
        if (Application.isMobilePlatform) return;
        var exit = (RectTransform)factory.Button(parent, "EXIT", Vector2.zero, new Vector2(180f, 80f), mainMenuLogic.ExitGame).transform;
        exit.anchorMin = exit.anchorMax = exit.pivot = Vector2.zero;
        exit.anchoredPosition = new Vector2(40f, 40f);
    }

    // Both ways to play share one shape: the name and what is next on the left, and the mode's own mark on the right.
    private static void AddMode(MenuFactory factory, Transform strip, string title, string note, string mark, float y, ButtonLook look, UnityAction onClick)
    {
        Button button = factory.Button(strip, title, new Vector2(0f, y), new Vector2(860f, 180f), onClick);
        MenuFactory.SetMainButton(button, $"<size=135%>{title}</size>\n<size=62%>{note}</size>", true, look);
        var label = button.GetComponentInChildren<TextMeshProUGUI>(true);
        label.alignment = TextAlignmentOptions.Left;
        label.margin = new Vector4(48f, 0f, 220f, 0f);

        TextMeshProUGUI markText = factory.Label(button.transform, "Mark", new Vector2(310f, 0f), new Vector2(190f, 140f), 110f);
        markText.font = label.font;
        markText.color = new Color(label.color.r, label.color.g, label.color.b, MARK_ALPHA);
        markText.text = mark;
    }

    private string ClearedText()
    {
        if (GameDataManager.Instance == null) return "";
        int cleared = Mathf.Clamp(GameDataManager.Instance.gameData.currentStage - 1, 0, campaign.StageCount);
        return $"{cleared}<size=60%>/{campaign.StageCount}</size>";
    }

    private static string BestRunText()
    {
        int best = GameDataManager.Instance != null ? GameDataManager.Instance.gameData.bestEndlessDistanceMeters : 0;
        return best > 0 ? $"NO FINISH LINE \u2014 BEST {best} M" : "NO FINISH LINE. HOW FAR CAN YOU GO?";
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
        ((RectTransform)badge.transform).anchoredPosition = new Vector2(196f - badge.Width, 62f);
    }
}