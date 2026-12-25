using TMPro;
using UnityEngine;

/// <summary>The Endless view: personal bests on a sheet from the same map, and the panel that starts the run.</summary>
public class EndlessPanel : MonoBehaviour
{
    private static readonly Color INK = new Color32(58, 41, 30, 255);
    private static readonly Vector2 SHEET = new Vector2(900f, 1000f); // As MapArt draws it.

    private TextMeshProUGUI[] bests;
    private LaunchFooter footer;
    private RectTransform upper, sheet;
    private UnityEngine.UI.Image picture;
    private Vector2 shapedFor;

    public void Build(MenuFactory factory, MainMenu menu)
    {
        var view = (RectTransform)transform;
        upper = LaunchFooter.Upper(view);
        sheet = MenuFactory.FullScreen(upper, "Sheet");
        sheet.anchorMin = sheet.anchorMax = new Vector2(0.5f, 0.5f);
        sheet.sizeDelta = SHEET;
        sheet.localRotation = Quaternion.Euler(0f, 0f, -1.4f);
        picture = MenuFactory.Plate(sheet, null, Color.white);
        bests = new TextMeshProUGUI[3];
        string[] names = { "BEST DISTANCE", "BEST TIME", "BEST KILLS" };
        for (int i = 0; i < bests.Length; i++)
        {
            float top = 560f + i * 118f;
            TextMeshProUGUI name = factory.Line(MenuFactory.FromTop(sheet, names[i], top, 90f, 90f), 46f, TextAlignmentOptions.Left);
            bests[i] = factory.Line(MenuFactory.FromTop(sheet, names[i] + " Value", top, 90f, 90f), 76f, TextAlignmentOptions.Right);
            name.text = names[i];
            name.font = bests[i].font = factory.TitleFont;
            name.color = new Color(INK.r, INK.g, INK.b, 0.75f);
            bests[i].color = INK;
        }
        footer = LaunchFooter.Create(factory, menu, view, "ENDLESS", StartRun, ButtonLook.Endless);
        factory.BackButton(transform, menu.ShowHome);
    }

    void OnEnable()
    {
        if (footer == null || GameDataManager.Instance == null) return;
        if (picture.sprite == null) picture.sprite = Resources.Load<Sprite>("UI/Map/Endless");
        GameDataManager.Instance.Saved += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        if (GameDataManager.Instance != null) GameDataManager.Instance.Saved -= Refresh;
    }

    // As large as fits.
    void LateUpdate()
    {
        Vector2 room = upper.rect.size;
        if (room == shapedFor) return;
        shapedFor = room;
        sheet.localScale = Vector3.one * Mathf.Min((room.x - 60f) / SHEET.x, (room.y - 90f) / SHEET.y);
    }

    private static void StartRun() => SceneTransitionManager.Instance.LoadHighwayScene(SceneTransitionManager.ENDLESS);

    private void Refresh()
    {
        GameData data = GameDataManager.Instance.gameData;
        int seconds = data.bestEndlessSeconds;
        bests[0].text = data.bestEndlessDistanceMeters > 0 ? $"{data.bestEndlessDistanceMeters} m" : "-";
        bests[1].text = seconds > 0 ? $"{seconds / 60:00}:{seconds % 60:00}" : "-";
        bests[2].text = data.bestEndlessKills > 0 ? data.bestEndlessKills.ToString() : "-";
        // The own record is the next goal. A wide screen has the name of the mode above it.
        string goal = data.bestEndlessDistanceMeters > 0 ? $"BEAT {data.bestEndlessDistanceMeters} M" : "";
        footer.Describe(ScreenShape.IsWide && goal != "" ? goal : "ENDLESS", "NO FINISH LINE. HOW FAR CAN YOU GO?", MenuFactory.TEXT_COLOR, ScreenShape.IsWide ? "" : goal);
        footer.Refresh(data, true);
    }
}
