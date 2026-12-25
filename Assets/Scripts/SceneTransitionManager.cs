using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionManager : MonoBehaviour
{
    private static SceneTransitionManager _instance;
    public static SceneTransitionManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<SceneTransitionManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("SceneTransitionManager");
                    _instance = go.AddComponent<SceneTransitionManager>();
                    DontDestroyOnLoad(go);
                }
            }
            return _instance;
        }
    }

    public const string MENU_SCENE = "MainMenu";
    public const string CAMP_SCENE = "SurvivorCamp";
    public const string OVERLAY_SCENE = "SanctuaryOverlay";
    public const string HIGHWAY_SCENE = "SampleScene";

    /// <summary>The stage number that stands for an Endless run.</summary>
    public const int ENDLESS = 0;

    /// <summary>The view the main menu opens on.</summary>
    public MenuView LastMenuView { get; set; }

    /// <summary>The Sanctuary building that is open, or opens next.</summary>
    public SanctuaryBuilding SelectedBuilding { get; set; }

    /// <summary>The campaign stage chosen in the main menu, or ENDLESS. Null means nothing was chosen.</summary>
    public int? SelectedStage { get; private set; }

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
#if !SWARM_SIM
        if (!Application.isBatchMode) gameObject.AddComponent<ScreenFade>();
#endif
    }

    /// <summary>Opens a building on top of Sanctuary, which stays loaded underneath. False if one is still open or closing.</summary>
    public bool OpenSanctuaryOverlay(SanctuaryBuilding building)
    {
        // Valid as soon as loading starts, so a double click cannot open it twice.
        if (SceneManager.GetSceneByName(OVERLAY_SCENE).IsValid()) return false;
        SelectedBuilding = building;
        SceneManager.LoadSceneAsync(OVERLAY_SCENE, LoadSceneMode.Additive);
        return true;
    }

    public void CloseSanctuaryOverlay()
    {
        if (!SceneManager.GetSceneByName(OVERLAY_SCENE).isLoaded) return;
        SceneManager.UnloadSceneAsync(OVERLAY_SCENE);
    }

    /// <summary>
    /// Starts a run on a campaign stage, or in ENDLESS. Does nothing while the roster is over its cap.
    /// Any Specialist whose final chance was not used is lost here.
    /// </summary>
    public void LoadHighwayScene(int stageNumber)
    {
        GameDataManager manager = GameDataManager.Instance;
        if (RosterRules.IsOverCap(manager.gameData)) return;
        if (RosterRules.LoseUntreated(manager.gameData)) manager.SaveGame();

        LastMenuView = stageNumber == ENDLESS ? MenuView.Endless : MenuView.Campaign;
        SelectedStage = stageNumber;
        SceneManager.LoadScene(HIGHWAY_SCENE);
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene(MENU_SCENE);
    }

    public void LoadCampScene()
    {
        SceneManager.LoadScene(CAMP_SCENE);
    }
}