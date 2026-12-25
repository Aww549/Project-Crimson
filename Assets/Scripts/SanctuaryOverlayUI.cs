using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Append only: used as an index into the tabs.</summary>
public enum SanctuaryBuilding { Armory, Hospital, Workshop, Campfire }

/// <summary>
/// What stands beside an open building: its panel, and the four tabs along the lower edge. Lives in the SanctuaryOverlay
/// scene, which is loaded additively on top of SurvivorCamp, and opens on the building tapped there. The building itself is
/// CampView's.
/// </summary>
public class SanctuaryOverlayUI : MonoBehaviour
{
    private const float TALL_TAB_BAR = 180f, WIDE_TAB_BAR = 140f;
    private const float TAB_FONT_SIZE = 34f;
    private const float WIDEST_TABS = 1200f;
    private const float OVERHANG = 400f; // Past the safe area, down to the edge of the screen.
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

    private readonly DropPanel[] panels = new DropPanel[NAMES.Length];
    private readonly TextMeshProUGUI[] tabLabels = new TextMeshProUGUI[NAMES.Length];
    private readonly Image[] tabIcons = new Image[NAMES.Length], tabMarks = new Image[NAMES.Length];
    private RectTransform tabBar, tabRow;
    private Vector2 arrangedFor;
    private int shownTab = -1;
    private float closingFor = -1f; // Seconds until this is gone, or below 0 while it stays.

    public static float TabBarHeight => ScreenShape.IsWide ? WIDE_TAB_BAR : TALL_TAB_BAR;

    void Start()
    {
        if (GameDataManager.Instance == null) return;

        // The camp is the backdrop. This only keeps taps away from it.
        safeArea.parent.Find("Backdrop").GetComponent<Image>().color = Color.clear;
        var factory = new MenuFactory(buttonPrefab, titleFont);
        BuildPanels(factory);
        BuildTabs(factory);
        Show(SceneTransitionManager.Instance.SelectedBuilding);
        PanelTransition.Add(tabBar.gameObject, OPEN_SLIDE);
    }

    public void Show(SanctuaryBuilding building)
    {
        if (closingFor >= 0f) return;
        SceneTransitionManager.Instance.SelectedBuilding = building;
        CampView.Current.Enter(building);
        shownTab = (int)building;
        for (int i = 0; i < panels.Length; i++)
        {
            bool isSelected = i == shownTab;
            panels[i].gameObject.SetActive(isSelected);
            tabLabels[i].color = tabIcons[i].color = isSelected ? SELECTED_COLOR : MenuFactory.MUTED_COLOR;
            tabMarks[i].enabled = isSelected;
        }
    }

    // Built inactive, so everything on them first refreshes when it is shown.
    private void BuildPanels(MenuFactory factory)
    {
        BuildingPanel armory = AddPanel(factory, SanctuaryBuilding.Armory);
        armory.Fill(UpgradeCardUI.Create(factory, armory.Content, SanctuaryUpgrade.FortifyAmmo), UpgradeCardUI.Create(factory, armory.Content, SanctuaryUpgrade.CombatTraining));
        BuildingPanel hospital = AddPanel(factory, SanctuaryBuilding.Hospital);
        hospital.Fill(UpgradeCardUI.Create(factory, hospital.Content, SanctuaryUpgrade.FirstAidKit), PatientListUI.Create(factory, hospital.Content));
        BuildingPanel workshop = AddPanel(factory, SanctuaryBuilding.Workshop);
        workshop.Fill(UpgradeCardUI.Create(factory, workshop.Content, SanctuaryUpgrade.ScrapScavenging), UpgradeCardUI.Create(factory, workshop.Content, null));

        campfire.Build(factory, this);
        const int CAMPFIRE = (int)SanctuaryBuilding.Campfire;
        panels[CAMPFIRE] = RosterSheet.Create(factory, safeArea, NAMES[CAMPFIRE], (RectTransform)campfire.transform, Close);
    }

    private BuildingPanel AddPanel(MenuFactory factory, SanctuaryBuilding building)
    {
        BuildingPanel panel = BuildingPanel.Create(factory, safeArea, NAMES[(int)building], Close);
        panels[(int)building] = panel;
        return panel;
    }

    // One solid bar along the lower edge, down past the safe area, with four equal tabs.
    private void BuildTabs(MenuFactory factory)
    {
        tabBar = MenuFactory.BottomStrip(safeArea, "Tabs", TabBarHeight);
        tabBar.pivot = new Vector2(0.5f, 0f);
        tabBar.anchoredPosition = Vector2.zero;
        RectTransform ground = MenuFactory.FullScreen(tabBar, "Ground");
        ground.offsetMin = new Vector2(-OVERHANG, -OVERHANG);
        ground.offsetMax = new Vector2(OVERHANG, 0f);
        MenuFactory.Plate(ground, null, BAR_COLOR).raycastTarget = true;
        MenuFactory.Plate(MenuFactory.TopStrip(ground, "Edge", 0f, 4f), null, BAR_EDGE_COLOR);

        tabRow = MenuFactory.FullScreen(tabBar, "Row");
        for (int i = 0; i < NAMES.Length; i++)
        {
            var building = (SanctuaryBuilding)i;
            Button tab = factory.Button(tabRow, NAMES[i], Vector2.zero, Vector2.zero, () => Show(building));
            MenuFactory.Fill((RectTransform)tab.transform, i / (float)NAMES.Length, (i + 1f) / NAMES.Length);
            tab.GetComponent<MenuButtonAnimator>().SetFlat(HOVER_COLOR);

            tabIcons[i] = MenuFactory.Icon(tab.transform, "UI/Tab_" + building, MenuFactory.MUTED_COLOR, 0f);
            MenuFactory.Fill(tabIcons[i].rectTransform, 0f, 1f, 0.42f, 0.88f);
            tabLabels[i] = tab.GetComponentInChildren<TextMeshProUGUI>();
            MenuFactory.Fill(tabLabels[i].rectTransform, 0f, 1f, 0.06f, 0.4f);
            tabLabels[i].fontSizeMax = TAB_FONT_SIZE; // The size that fits the longest name, so all four match.
            tabMarks[i] = MenuFactory.Plate(MenuFactory.TopStrip(tab.transform, "Mark", 0f, 8f), null, SELECTED_COLOR);
        }
        ArrangeTabs();
    }

    private void ArrangeTabs()
    {
        arrangedFor = safeArea.rect.size;
        tabBar.sizeDelta = new Vector2(0f, TabBarHeight);
        float spare = Mathf.Max(0f, arrangedFor.x - WIDEST_TABS) * 0.5f;
        tabRow.offsetMin = new Vector2(spare, 0f);
        tabRow.offsetMax = new Vector2(-spare, 0f);
    }

    void LateUpdate()
    {
        if (tabRow == null) return;
        if (safeArea.rect.size != arrangedFor) ArrangeTabs();
        if (closingFor < 0f) return;
        closingFor -= Mathf.Min(Time.unscaledDeltaTime, MAX_STEP);
        if (closingFor > 0f) return;
        closingFor = float.PositiveInfinity; // Only once.
        SceneTransitionManager.Instance.CloseSanctuaryOverlay();
    }

    // The camera sets off for the camp at once, while the panel leaves.
    private void Close()
    {
        if (closingFor >= 0f) return;
        closingFor = panels[shownTab].Leave();
        CampView.Current.Leave();
    }
}
