using UnityEngine;
using UnityEngine.SceneManagement;

public enum MenuView { Home, Campaign, Endless }

/// <summary>
/// Switches between the main menu's views, which MainMenuStyler builds. Reopens the last one used,
/// so coming back from a run or from Sanctuary is one tap away from the next run.
/// </summary>
public class MainMenu : MonoBehaviour
{
    private GameObject home;
    private GameObject campaign;
    private GameObject endless;

    public void SetViews(GameObject homeView, GameObject campaignView, GameObject endlessView)
    {
        home = homeView;
        campaign = campaignView;
        endless = endlessView;
        Show(SceneTransitionManager.Instance.LastMenuView);
    }

    public void ShowHome() => Show(MenuView.Home);
    public void ShowCampaign() => Show(MenuView.Campaign);
    public void ShowEndless() => Show(MenuView.Endless);
    public void GoToSanctuary() => SceneTransitionManager.Instance.LoadCampScene();
    public void ExitGame() => Application.Quit();

    /// <summary>Back on the front page: Android puts the game away, and it is still there when the player returns.</summary>
    public void PutAway()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
        activity.Call<bool>("moveTaskToBack", true);
#endif
    }

    private void Show(MenuView view)
    {
        SceneTransitionManager.Instance.LastMenuView = view;
        home.SetActive(view == MenuView.Home);
        campaign.SetActive(view == MenuView.Campaign);
        endless.SetActive(view == MenuView.Endless);
    }
}