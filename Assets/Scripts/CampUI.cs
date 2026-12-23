using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The Sanctuary hub: what needs attention, and a button for each building. The buildings themselves
/// open in the SanctuaryOverlay scene on top. Runs start from the main menu, not from here.
/// </summary>
public class CampUI : MonoBehaviour
{
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private TMP_FontAsset titleFont;

    private const string SCRAP_FORMAT = "SCRAP <color=#FACC15>{0}</color>";
    private const float SCRAP_SECONDS = 0.8f;
    // What this screen last showed, so coming home from a raid counts up what it earned.
    private static int? seenScrap;

    private CountUpText scrapCounter;
    private TextMeshProUGUI tierText;
    private TextMeshProUGUI squadText;
    private Button armoryButton;
    private Button hospitalButton;
    private Button workshopButton;
    private Button campfireButton;

    void Start()
    {
        if (GameDataManager.Instance == null) return;

        Build(new MenuFactory(buttonPrefab, titleFont));
        scrapCounter.Snap(SCRAP_FORMAT, seenScrap ?? GameDataManager.Instance.gameData.totalScrap);
        // The buildings change the save while this screen stays open underneath.
        GameDataManager.Instance.Saved += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        if (GameDataManager.Instance != null) GameDataManager.Instance.Saved -= Refresh;
    }

    private void Build(MenuFactory factory)
    {
        RectTransform safeArea = MenuFactory.FullScreen(transform, "SafeArea");
        safeArea.gameObject.AddComponent<SafeAreaFitter>();

        factory.Title(safeArea, "SANCTUARY", 620f);
        scrapCounter = CountUpText.On(factory.Label(safeArea, "Scrap", new Vector2(0f, 500f), new Vector2(860f, 80f), 60f));
        MenuFactory.Card(safeArea, new Vector2(0f, 350f), new Vector2(900f, 190f));
        tierText = factory.Label(safeArea, "Tier", new Vector2(0f, 390f), new Vector2(860f, 70f), 44f);
        squadText = factory.Label(safeArea, "Squad", new Vector2(0f, 310f), new Vector2(860f, 80f), 42f);

        armoryButton = AddBuilding(factory, safeArea, SanctuaryBuilding.Armory, new Vector2(-228f, 90f));
        hospitalButton = AddBuilding(factory, safeArea, SanctuaryBuilding.Hospital, new Vector2(228f, 90f));
        workshopButton = AddBuilding(factory, safeArea, SanctuaryBuilding.Workshop, new Vector2(-228f, -190f));
        campfireButton = AddBuilding(factory, safeArea, SanctuaryBuilding.Campfire, new Vector2(228f, -190f));

        SettingsPanel settings = SettingsPanel.Create(factory, safeArea);
        BuildExits(factory, safeArea, settings);
        settings.transform.SetAsLastSibling(); // Over everything else.
    }

    // Someone who came from a run or a launch view goes back to that view, and the button says so. The front of the
    // main menu is one tap away too, but never in the main button's place.
    private static void BuildExits(MenuFactory factory, Transform parent, SettingsPanel settings)
    {
        MenuView origin = SceneTransitionManager.Instance.LastMenuView;
        if (origin == MenuView.Home)
        {
            factory.Button(parent, "MAIN MENU", new Vector2(0f, -470f), new Vector2(892f, 140f), GoToMainMenu);
            factory.Button(parent, "SETTINGS", new Vector2(0f, -620f), new Vector2(892f, 110f), settings.Open);
            return;
        }

        bool isEndless = origin == MenuView.Endless;
        Button back = factory.Button(parent, "Back", new Vector2(0f, -470f), new Vector2(892f, 140f), SceneTransitionManager.Instance.LoadMainMenu);
        MenuFactory.SetMainButton(back, isEndless ? "BACK TO ENDLESS" : "BACK TO CAMPAIGN", true, isEndless ? ButtonLook.Endless : ButtonLook.Main);
        factory.Button(parent, "MAIN MENU", new Vector2(-228f, -620f), new Vector2(436f, 110f), GoToMainMenu);
        factory.Button(parent, "SETTINGS", new Vector2(228f, -620f), new Vector2(436f, 110f), settings.Open);
    }

    private static void GoToMainMenu()
    {
        SceneTransitionManager.Instance.LastMenuView = MenuView.Home;
        SceneTransitionManager.Instance.LoadMainMenu();
    }

    private static Button AddBuilding(MenuFactory factory, Transform parent, SanctuaryBuilding building, Vector2 position)
    {
        return factory.Button(parent, building.ToString(), position, new Vector2(436f, 260f),
            () => SceneTransitionManager.Instance.OpenSanctuaryOverlay(building));
    }

    private void Refresh()
    {
        GameData data = GameDataManager.Instance.gameData;
        SanctuaryConfig config = GameDataManager.Instance.SanctuaryConfig;
        int nextStage = SanctuaryRules.NextTierStage(data, config);

        seenScrap = data.totalScrap;
        scrapCounter.Roll(SCRAP_FORMAT, SCRAP_SECONDS, data.totalScrap);
        tierText.text = $"<b>TIER {SanctuaryRules.Tier(data, config)}</b>" + (nextStage > 0 ? $"   Clear Stage {nextStage} for the next tier" : "");
        squadText.text = SquadText.Describe(data);

        ShowBuilding(armoryButton, "ARMORY", "Firepower");
        ShowBuilding(hospitalButton, "HOSPITAL", HospitalNote(data));
        ShowBuilding(workshopButton, "WORKSHOP", "Scrap and Squad Slots");
        ShowBuilding(campfireButton, "CAMPFIRE", RosterRules.IsOverCap(data)
            ? $"<color=#F87171><b>DISMISS {data.specialistRoster.Count - RosterRules.ROSTER_CAP}</b></color>"
            : "Squad and roster");
    }

    private static void ShowBuilding(Button button, string title, string note)
    {
        MenuFactory.SetButton(button, $"{title}\n<size=60%>{note}</size>", true);
    }

    private static string HospitalNote(GameData data)
    {
        int finalChance = 0, downed = 0, recovering = 0;
        foreach (Survivor specialist in data.specialistRoster)
        {
            if (specialist.status == SurvivorStatus.Recovering) recovering++;
            else if (specialist.status == SurvivorStatus.Downed && specialist.isFinalChance) finalChance++;
            else if (specialist.status == SurvivorStatus.Downed) downed++;
        }
        if (finalChance > 0) return $"<color=#F87171><b>{finalChance} FINAL CHANCE</b></color>";
        if (downed > 0) return $"<color=#FB923C><b>{downed} DOWNED</b></color>";
        return recovering > 0 ? $"<color=#5EEAD4>{recovering} recovering</color>" : "Survival";
    }
}
