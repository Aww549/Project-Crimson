using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Append only: used as an index into the tabs.</summary>
public enum SanctuaryBuilding { Armory, Hospital, Workshop, Campfire }

/// <summary>
/// The four building tabs. Lives in the SanctuaryOverlay scene, which is loaded additively on top of
/// SurvivorCamp, and opens on the building tapped there.
/// </summary>
public class SanctuaryOverlayUI : MonoBehaviour
{
    private const float HEADER_HEIGHT = 260f;
    private const float TAB_BAR_HEIGHT = 180f;
    private const float TAB_FONT_SIZE = 32f;
    private const string SCRAP_FORMAT = "SCRAP <color=#FACC15>{0}</color>";
    private const float SCRAP_SECONDS = 0.4f;
    private const float TAB_SLIDE = 90f;
    private static readonly Vector2 OPEN_SLIDE = new Vector2(0f, -70f);
    private static readonly Color SELECTED_COLOR = new Color(0.98f, 0.8f, 0.08f);
    private static readonly string[] NAMES = { "ARMORY", "HOSPITAL", "WORKSHOP", "CAMPFIRE" };

    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private TMP_FontAsset titleFont;
    [SerializeField] private RectTransform safeArea;
    [Tooltip("Must start inactive.")]
    [SerializeField] private SurvivorCampUI campfire;

    private readonly GameObject[] panels = new GameObject[NAMES.Length];
    private readonly TextMeshProUGUI[] tabLabels = new TextMeshProUGUI[NAMES.Length];
    private TextMeshProUGUI titleText;
    private readonly PanelTransition[] transitions = new PanelTransition[NAMES.Length];
    private CountUpText scrapCounter;
    private int shownTab = -1;
    private Button backButton;

    void Start()
    {
        if (GameDataManager.Instance == null) return;

        var factory = new MenuFactory(buttonPrefab, titleFont);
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

    public void Show(SanctuaryBuilding building)
    {
        SceneTransitionManager.Instance.SelectedBuilding = building;
        titleText.text = NAMES[(int)building];
        // Tabs come from the side they are on. The first one arrives with the whole screen instead.
        float slide = shownTab < 0 ? 0f : TAB_SLIDE * Mathf.Sign((int)building - shownTab);
        transitions[(int)building].Offset = new Vector2(slide, 0f);
        shownTab = (int)building;
        for (int i = 0; i < panels.Length; i++)
        {
            bool isSelected = i == (int)building;
            panels[i].SetActive(isSelected);
            tabLabels[i].color = isSelected ? SELECTED_COLOR : MenuFactory.TEXT_COLOR;
        }
    }

    private void BuildHeader(MenuFactory factory)
    {
        RectTransform bar = MenuFactory.TopStrip(safeArea, "Header", 30f, 110f);
        scrapCounter = CountUpText.On(factory.LeftLabel(bar, "Scrap", new Vector2(-200f, 0f), new Vector2(480f, 90f), 60f));
        backButton = factory.Button(bar, "BACK", new Vector2(340f, 0f), new Vector2(210f, 96f), Close);
        titleText = factory.Title(MenuFactory.TopStrip(safeArea, "Title", 140f, 110f), "", 0f);
    }

    // Built inactive, so each panel first refreshes when it is shown.
    private void BuildPanels(MenuFactory factory)
    {
        RectTransform content = MenuFactory.FullScreen(safeArea, "Content");
        content.offsetMax = new Vector2(0f, -HEADER_HEIGHT);
        content.offsetMin = new Vector2(0f, TAB_BAR_HEIGHT);

        Transform armory = AddPanel(content, SanctuaryBuilding.Armory);
        UpgradeRowUI.Create(factory, armory, SanctuaryUpgrade.FortifyAmmo, 0f);
        UpgradeRowUI.Create(factory, armory, SanctuaryUpgrade.CombatTraining, UpgradeRowUI.HEIGHT);

        AddPanel(content, SanctuaryBuilding.Hospital).gameObject.AddComponent<HospitalPanel>().Build(factory);

        Transform workshop = AddPanel(content, SanctuaryBuilding.Workshop);
        UpgradeRowUI.Create(factory, workshop, SanctuaryUpgrade.ScrapScavenging, 0f);
        UpgradeRowUI.Create(factory, workshop, null, UpgradeRowUI.HEIGHT);

        campfire.transform.SetParent(content, false);
        campfire.Build(factory, this);
        Register(campfire.gameObject, SanctuaryBuilding.Campfire);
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

    private void BuildTabs(MenuFactory factory)
    {
        RectTransform bar = MenuFactory.BottomStrip(safeArea, "Tabs", TAB_BAR_HEIGHT);
        for (int i = 0; i < NAMES.Length; i++)
        {
            var building = (SanctuaryBuilding)i;
            Button tab = factory.Button(bar, NAMES[i], new Vector2((i - 1.5f) * 225f, 0f), new Vector2(215f, 130f), () => Show(building));
            tabLabels[i] = tab.GetComponentInChildren<TextMeshProUGUI>();
            tabLabels[i].fontSizeMax = TAB_FONT_SIZE; // The size that fits the longest name, so all four match.
        }
    }

    private void RefreshScrap() => scrapCounter.Roll(SCRAP_FORMAT, SCRAP_SECONDS, GameDataManager.Instance.gameData.totalScrap);

    private void Close()
    {
        backButton.interactable = false;
        SceneTransitionManager.Instance.CloseSanctuaryOverlay();
    }
}
