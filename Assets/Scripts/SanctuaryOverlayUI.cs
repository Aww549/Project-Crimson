using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Append only: used as an index into the tabs.</summary>
public enum SanctuaryBuilding { Armory, Hospital, Workshop, Campfire }

/// <summary>
/// The four building tabs. Lives in the SanctuaryOverlay scene, which is loaded additively on top of
/// SurvivorCamp, and opens on the building tapped there. A building that CampView can enter keeps the camp in view and gets a
/// BuildingPanel beside it. The others still cover the screen, until they open up too.
/// </summary>
public class SanctuaryOverlayUI : MonoBehaviour
{
    private const float HEADER_HEIGHT = 260f;
    private const float TAB_BAR_HEIGHT = 180f, WIDE_TAB_BAR_HEIGHT = 140f;
    private const float TAB_FONT_SIZE = 34f;
    private const float WIDEST_TABS = 1200f;
    private const float OVERHANG = 400f; // Past the safe area, down to the edge of the screen.
    private const string SCRAP_FORMAT = "SCRAP <color=#FACC15>{0}</color>";
    private const float SCRAP_SECONDS = 0.4f;
    private const float TAB_SLIDE = 90f;
    private const float MAX_STEP = 1f / 30f;
    private static readonly Vector2 OPEN_SLIDE = new Vector2(0f, -70f);
    private static readonly Color SELECTED_COLOR = new Color(0.98f, 0.8f, 0.08f);
    private static readonly Color BAR_COLOR = new Color32(13, 18, 32, 255), BAR_EDGE_COLOR = new Color32(58, 68, 90, 255), HOVER_COLOR = new Color32(30, 41, 59, 255);
    private static readonly string[] NAMES = { "ARMORY", "HOSPITAL", "WORKSHOP", "CAMPFIRE" };

    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private TMP_FontAsset titleFont;
    [SerializeField] private RectTransform safeArea;
    [Tooltip("Must start inactive.")]
    [SerializeField] private SurvivorCampUI campfire;

    private readonly GameObject[] panels = new GameObject[NAMES.Length];
    private readonly TextMeshProUGUI[] tabLabels = new TextMeshProUGUI[NAMES.Length];
    private readonly Image[] tabIcons = new Image[NAMES.Length], tabMarks = new Image[NAMES.Length];
    private readonly GameObject[] headers = new GameObject[2];
    private readonly BuildingPanel[] shops = new BuildingPanel[NAMES.Length]; // Null for a building that has not opened up yet.
    private RectTransform tabBar, tabRow;
    private Image backdrop;
    private Color backdropColor;
    private Vector2 arrangedFor;
    private float closingFor = -1f; // Seconds until this is gone, or below 0 while it stays.
    private TextMeshProUGUI titleText;
    private readonly PanelTransition[] transitions = new PanelTransition[NAMES.Length];
    private CountUpText scrapCounter;
    private int shownTab = -1;
    private Button backButton;

    void Start()
    {
        if (GameDataManager.Instance == null) return;

        var factory = new MenuFactory(buttonPrefab, titleFont);
        backdrop = safeArea.parent.Find("Backdrop").GetComponent<Image>();
        backdropColor = backdrop.color;
        BuildHeader(factory);
        BuildPanels(factory);
        BuildTabs(factory);

        scrapCounter.Snap(SCRAP_FORMAT, GameDataManager.Instance.gameData.totalScrap);
        GameDataManager.Instance.Saved += RefreshScrap;
        Show(SceneTransitionManager.Instance.SelectedBuilding);
        PanelTransition.Add(safeArea.gameObject, OPEN_SLIDE);
    }

    void OnDestroy()
    {
        if (GameDataManager.Instance != null) GameDataManager.Instance.Saved -= RefreshScrap;
    }

    // Taps that hit neither a button nor a tab always end on the backdrop, also when nothing of it shows.
    private void ShowBackdrop(bool isOpen)
    {
        CampView camp = CampView.Current;
        backdrop.color = isOpen ? Color.clear : backdropColor;
        foreach (GameObject header in headers) header.SetActive(!isOpen);
        if (camp == null) return;
        if (isOpen) camp.Enter(SceneTransitionManager.Instance.SelectedBuilding);
        else camp.Hide();
    }

    public void Show(SanctuaryBuilding building)
    {
        if (closingFor >= 0f) return;
        SceneTransitionManager.Instance.SelectedBuilding = building;
        ShowBackdrop(shops[(int)building] != null);
        titleText.text = NAMES[(int)building];
        // Tabs come from the side they are on. The first one arrives with the whole screen instead.
        float slide = shownTab < 0 ? 0f : TAB_SLIDE * Mathf.Sign((int)building - shownTab);
        if (transitions[(int)building] != null) transitions[(int)building].Offset = new Vector2(slide, 0f);
        shownTab = (int)building;
        for (int i = 0; i < panels.Length; i++)
        {
            bool isSelected = i == (int)building;
            panels[i].SetActive(isSelected);
            tabLabels[i].color = tabIcons[i].color = isSelected ? SELECTED_COLOR : MenuFactory.MUTED_COLOR;
            tabMarks[i].enabled = isSelected;
        }
    }

    private void BuildHeader(MenuFactory factory)
    {
        RectTransform bar = MenuFactory.TopStrip(safeArea, "Header", 30f, 110f);
        scrapCounter = CountUpText.On(factory.LeftLabel(bar, "Scrap", new Vector2(-200f, 0f), new Vector2(480f, 90f), 60f));
        backButton = factory.Button(bar, "BACK", new Vector2(340f, 0f), new Vector2(210f, 96f), Close);
        RectTransform title = MenuFactory.TopStrip(safeArea, "Title", 140f, 110f);
        titleText = factory.Title(title, "", 0f);
        headers[0] = bar.gameObject;
        headers[1] = title.gameObject;
    }

    // Built inactive, so each panel first refreshes when it is shown.
    private void BuildPanels(MenuFactory factory)
    {
        RectTransform content = MenuFactory.FullScreen(safeArea, "Content");
        content.offsetMax = new Vector2(0f, -HEADER_HEIGHT);
        content.offsetMin = new Vector2(0f, TAB_BAR_HEIGHT);

        AddShop(factory, SanctuaryBuilding.Armory, SanctuaryUpgrade.FortifyAmmo, SanctuaryUpgrade.CombatTraining);

        AddPanel(content, SanctuaryBuilding.Hospital).gameObject.AddComponent<HospitalPanel>().Build(factory);

        Transform workshop = AddPanel(content, SanctuaryBuilding.Workshop);
        UpgradeRowUI.Create(factory, workshop, SanctuaryUpgrade.ScrapScavenging, 0f);
        UpgradeRowUI.Create(factory, workshop, null, UpgradeRowUI.HEIGHT);

        campfire.transform.SetParent(content, false);
        campfire.Build(factory, this);
        Register(campfire.gameObject, SanctuaryBuilding.Campfire);
    }

    private void AddShop(MenuFactory factory, SanctuaryBuilding building, params SanctuaryUpgrade[] sold)
    {
        BuildingPanel shop = BuildingPanel.Create(factory, safeArea, NAMES[(int)building], Close, sold);
        shops[(int)building] = shop;
        panels[(int)building] = shop.gameObject;
    }

    private Transform AddPanel(Transform content, SanctuaryBuilding building)
    {
        GameObject panel = MenuFactory.FullScreen(content, building + "Panel").gameObject;
        panel.SetActive(false);
        Register(panel, building);
        return panel.transform;
    }

    private void Register(GameObject panel, SanctuaryBuilding building)
    {
        panels[(int)building] = panel;
        transitions[(int)building] = PanelTransition.Add(panel, Vector2.zero);
    }

    // One solid bar along the lower edge, down past the safe area, with four equal tabs.
    private void BuildTabs(MenuFactory factory)
    {
        tabBar = MenuFactory.BottomStrip(safeArea, "Tabs", TAB_BAR_HEIGHT);
        RectTransform ground = MenuFactory.FullScreen(tabBar, "Ground");
        ground.offsetMin = new Vector2(-OVERHANG, -OVERHANG);
        ground.offsetMax = new Vector2(OVERHANG, 0f);
        MenuFactory.Plate(ground, null, BAR_COLOR).raycastTarget = true;
        RectTransform edge = MenuFactory.TopStrip(ground, "Edge", 0f, 4f);
        MenuFactory.Plate(edge, null, BAR_EDGE_COLOR);

        tabRow = MenuFactory.FullScreen(tabBar, "Row");
        for (int i = 0; i < NAMES.Length; i++)
        {
            var building = (SanctuaryBuilding)i;
            Button tab = factory.Button(tabRow, NAMES[i], Vector2.zero, Vector2.zero, () => Show(building));
            Fill((RectTransform)tab.transform, i / (float)NAMES.Length, (i + 1f) / NAMES.Length, 0f, 1f);
            tab.GetComponent<MenuButtonAnimator>().SetFlat(HOVER_COLOR);

            tabIcons[i] = MenuFactory.Icon(tab.transform, "UI/Tab_" + building, MenuFactory.MUTED_COLOR, 0f);
            Fill(tabIcons[i].rectTransform, 0f, 1f, 0.42f, 0.88f);
            tabLabels[i] = tab.GetComponentInChildren<TextMeshProUGUI>();
            Fill(tabLabels[i].rectTransform, 0f, 1f, 0.06f, 0.4f);
            tabLabels[i].fontSizeMax = TAB_FONT_SIZE; // The size that fits the longest name, so all four match.
            RectTransform mark = MenuFactory.TopStrip(tab.transform, "Mark", 0f, 8f);
            tabMarks[i] = MenuFactory.Plate(mark, null, SELECTED_COLOR);
        }
        ArrangeTabs();
    }

    private static void Fill(RectTransform rect, float left, float right, float low, float high)
    {
        rect.anchorMin = new Vector2(left, low);
        rect.anchorMax = new Vector2(right, high);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private void ArrangeTabs()
    {
        tabBar.offsetMax = new Vector2(0f, ScreenShape.IsWide ? WIDE_TAB_BAR_HEIGHT : TAB_BAR_HEIGHT);
        float spare = Mathf.Max(0f, safeArea.rect.width - WIDEST_TABS) * 0.5f;
        tabRow.offsetMin = new Vector2(spare, 0f);
        tabRow.offsetMax = new Vector2(-spare, 0f);
        arrangedFor = safeArea.rect.size;
    }

    void LateUpdate()
    {
        if (tabRow == null) return;
        if (safeArea.rect.size != arrangedFor) ArrangeTabs();
        if (closingFor < 0f) return;
        closingFor -= Mathf.Min(Time.unscaledDeltaTime, MAX_STEP);
        if (closingFor > 0f) return;
        Unload();
    }

    private void Unload()
    {
        closingFor = float.PositiveInfinity; // Only once.
        SceneTransitionManager.Instance.CloseSanctuaryOverlay();
    }

    private void RefreshScrap() => scrapCounter.Roll(SCRAP_FORMAT, SCRAP_SECONDS, GameDataManager.Instance.gameData.totalScrap);

    // The camera sets off for the camp at once, while the shutter goes up.
    private void Close()
    {
        if (closingFor >= 0f) return;
        backButton.interactable = false;
        BuildingPanel shop = shops[shownTab];
        closingFor = shop != null ? shop.Leave() : 0f;
        if (CampView.Current != null) CampView.Current.Leave();
        if (shop == null) Unload();
    }
}
