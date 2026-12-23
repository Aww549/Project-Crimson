using TMPro;
using UnityEngine;

/// <summary>The Endless view: personal bests and Start Run.</summary>
public class EndlessPanel : MonoBehaviour
{
    private TextMeshProUGUI bestsText;
    private LaunchFooter footer;

    public void Build(MenuFactory factory, MainMenu menu)
    {
        factory.Title(transform, "ENDLESS", 620f);
        MenuFactory.Card(transform, new Vector2(0f, 330f), new Vector2(860f, 340f));
        bestsText = factory.Label(transform, "Bests", new Vector2(0f, 330f), new Vector2(740f, 290f), 58f);
        bestsText.alignment = TextAlignmentOptions.Left;

        footer = gameObject.AddComponent<LaunchFooter>();
        footer.Build(factory, menu, StartRun, ButtonLook.Endless);
    }

    void OnEnable()
    {
        if (footer == null || GameDataManager.Instance == null) return;
        GameDataManager.Instance.Saved += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        if (GameDataManager.Instance != null) GameDataManager.Instance.Saved -= Refresh;
    }

    private static void StartRun() => SceneTransitionManager.Instance.LoadHighwayScene(SceneTransitionManager.ENDLESS);

    private void Refresh()
    {
        GameData data = GameDataManager.Instance.gameData;
        int seconds = data.bestEndlessSeconds;
        string distance = data.bestEndlessDistanceMeters > 0 ? $"{data.bestEndlessDistanceMeters} m" : "-";
        string time = seconds > 0 ? $"{seconds / 60:00}:{seconds % 60:00}" : "-";
        string kills = data.bestEndlessKills > 0 ? data.bestEndlessKills.ToString() : "-";

        bestsText.text = $"Best Distance<pos=68%>{distance}\nBest Time<pos=68%>{time}\nBest Kills<pos=68%>{kills}";
        footer.Refresh(data, true);
    }
}