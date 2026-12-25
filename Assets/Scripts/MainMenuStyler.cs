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
    private const float HOME_STRIP_HEIGHT = 900f;
    private const float WIDTH = 860f;
    private const float HERO_HEIGHT = 190f;
    private const float HEIGHT = 150f;
    private const float HERO_Y = 193f;
    private const float SECOND_Y = -1f;
    private const float THIRD_Y = -175f;
    private const float MARK_ALPHA = 0.55f;
    private const float WIDE_LOWER = -64f, WIDE_TITLE = 0.8f; // On a wide screen the menu takes the left, and the road the rest.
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

    // Nothing to see: it only answers the phone's Back button while no other screen is open.
    private void AddBackKey(Transform home)
    {
        if (!Application.isMobilePlatform) return;
        var key = new GameObject("Put Away", typeof(RectTransform), typeof(Button));
        key.transform.SetParent(home, false);
        key.GetComponent<Button>().onClick.AddListener(mainMenuLogic.PutAway);
        key.AddComponent<OnBackKey>();
    }

    void CreateViews()
    {
        var factory = new MenuFactory(buttonPrefab, titleFont);
        RectTransform safeArea = MenuFactory.FullScreen(parentCanvas.transform, "SafeArea");
        safeArea.gameObject.AddComponent<SafeAreaFitter>();

        RectTransform home = MenuFactory.FullScreen(safeArea, "HomeView");
        RectTransform column = MenuFactory.FullScreen(home, "Column");
        var title = (RectTransform)Instantiate(titlePrefab, column).transform;
        if (ScreenShape.IsWide)
        {
            column.anchorMax = new Vector2(0f, 1f);
            column.offsetMax = new Vector2(MenuBackdrop.WIDE_MENU, 0f);
            title.anchoredPosition = new Vector2(0f, -14f);
            title.localScale = Vector3.one * WIDE_TITLE;
        }
        AddBackKey(home);
        SettingsPanel settings = SettingsPanel.Create(factory, safeArea);
        CreateButtons(home, column, factory, settings);

        // Built inactive, so each view first refreshes when it is shown.
        RectTransform campaignView = MenuFactory.FullScreen(safeArea, "CampaignView");
        campaignView.gameObject.SetActive(false);
        campaignView.gameObject.AddComponent<CampaignPanel>().Build(factory, mainMenuLogic, campaign);

        RectTransform endlessView = MenuFactory.FullScreen(safeArea, "EndlessView");
        endlessView.gameObject.SetActive(false);
        endlessView.gameObject.AddComponent<EndlessPanel>().Build(factory, mainMenuLogic);

        foreach (RectTransform view in new[] { home, campaignView, endlessView }) PanelTransition.Add(view.gameObject, VIEW_SLIDE);
        settings.transform.SetAsLastSibling(); // Over every view.
        MenuRemark.Create(home.gameObject, parentCanvas, title);
        mainMenuLogic.SetViews(home.gameObject, campaignView.gameObject, endlessView.gameObject);
    }

    // One stack under the thumb, so nothing covers the backdrop. The way to play that has more to give goes on top.
    void CreateButtons(RectTransform parent, RectTransform column, MenuFactory factory, SettingsPanel settings)
    {
        RectTransform strip = MenuFactory.BottomStrip(column, "Buttons", HOME_STRIP_HEIGHT);
        if (ScreenShape.IsWide) strip.anchoredPosition += Vector2.up * WIDE_LOWER;
        if (IsCampaignCleared())
        {
            AddMode(factory, strip, "ENDLESS", BestRunText(), ">>>", HERO_Y, HERO_HEIGHT, ButtonLook.Endless, mainMenuLogic.ShowEndless);
            AddMode(factory, strip, "CAMPAIGN COMPLETE", "REPLAY ANY STAGE. MORE SECTORS TO COME.", ClearedText(), SECOND_Y, HEIGHT, ButtonLook.Prestige, mainMenuLogic.ShowCampaign);
        }
        else
        {
            AddMode(factory, strip, "CAMPAIGN", NextStageText(), ClearedText(), HERO_Y, HERO_HEIGHT, ButtonLook.Main, mainMenuLogic.ShowCampaign);
            Button endless = AddMode(factory, strip, "ENDLESS", BestRunText(), ">>>", SECOND_Y, HEIGHT, ButtonLook.Endless, mainMenuLogic.ShowEndless);
            if (GameDataManager.Instance != null && !CampaignRules.IsEndlessUnlocked(GameDataManager.Instance.gameData)) LockMode(endless, "ENDLESS", $"CLEAR STAGE {CampaignRules.ENDLESS_STAGE} TO UNLOCK");
        }
        SanctuaryButton.Create(factory, strip, new Vector2(0f, THIRD_Y), new Vector2(WIDTH, HEIGHT), mainMenuLogic.GoToSanctuary);
        settings.AddGear(factory, parent);

        // Phones close apps themselves.
        if (Application.isMobilePlatform) return;
        var exit = (RectTransform)factory.Button(parent, "EXIT", Vector2.zero, new Vector2(180f, 80f), mainMenuLogic.ExitGame).transform;
        exit.anchorMin = exit.anchorMax = exit.pivot = Vector2.zero;
        exit.anchoredPosition = new Vector2(40f, 40f);
    }
    // Both ways to play share one shape: the name and what is next on the left, and the mode's own mark on the right.
    private static Button AddMode(MenuFactory factory, Transform strip, string title, string note, string mark, float y, float height, ButtonLook look, UnityAction onClick)
    {
        Button button = factory.Button(strip, title, new Vector2(0f, y), new Vector2(WIDTH, height), onClick);
        MenuFactory.SetMainButton(button, $"<size=135%>{title}</size>\n<size=62%>{note}</size>", true, look);
        var label = button.GetComponentInChildren<TextMeshProUGUI>(true);
        label.alignment = TextAlignmentOptions.Left;
        label.margin = new Vector4(48f, 0f, 220f, 0f);

        TextMeshProUGUI markText = factory.Label(button.transform, "Mark", new Vector2(310f, 0f), new Vector2(190f, 140f), 110f);
        markText.font = label.font;
        markText.color = new Color(label.color.r, label.color.g, label.color.b, look == ButtonLook.Prestige ? 1f : MARK_ALPHA);
        markText.text = mark;
        return button;
    }

    // Stays in its place as something to play for, with a padlock where its mark was.
    private static void LockMode(Button button, string title, string condition)
    {
        MenuFactory.SetMainButton(button, $"<size=135%>{title}</size>\n<size=62%><color=#CBD5E1>{condition}</color></size>", false);
        Transform mark = button.transform.Find("Mark_Text");
        mark.GetComponent<TextMeshProUGUI>().text = "";

        var padlock = MenuFactory.FullScreen(mark, "Padlock").gameObject.AddComponent<Image>();
        padlock.sprite = Resources.Load<Sprite>("UI/Padlock");
        padlock.preserveAspect = true;
        padlock.raycastTarget = false;
        padlock.color = MenuFactory.MUTED_COLOR;
        padlock.rectTransform.sizeDelta = new Vector2(0f, -50f);
    }

    private bool IsCampaignCleared()
    {
        return GameDataManager.Instance != null && GameDataManager.Instance.gameData.currentStage > campaign.StageCount;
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
}
