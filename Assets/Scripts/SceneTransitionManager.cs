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

    public const string CAMP_SCENE = "SurvivorCamp";
    public const string OVERLAY_SCENE = "SanctuaryOverlay";
    public const string HIGHWAY_SCENE = "SampleScene";

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>Opens the roster on top of Sanctuary, which stays loaded underneath.</summary>
    public void OpenSanctuaryOverlay()
    {
        // Valid as soon as loading starts, so a double click cannot open it twice.
        if (SceneManager.GetSceneByName(OVERLAY_SCENE).IsValid()) return;
        SceneManager.LoadSceneAsync(OVERLAY_SCENE, LoadSceneMode.Additive);
    }

    public void CloseSanctuaryOverlay()
    {
        if (!SceneManager.GetSceneByName(OVERLAY_SCENE).isLoaded) return;
        SceneManager.UnloadSceneAsync(OVERLAY_SCENE);
    }

    public void LoadHighwayScene()
    {
        SceneManager.LoadScene(HIGHWAY_SCENE);
    }

    public void LoadCampScene()
    {
        SceneManager.LoadScene(CAMP_SCENE);
    }
}