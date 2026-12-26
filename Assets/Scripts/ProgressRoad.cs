#if !SWARM_SIM
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// How far the stage is, as a piece of the road map: the vehicle of the stage drives along the road to its stop, and the way behind
/// it is drawn in red pencil. On a canvas of its own, because it moves in every frame.
/// </summary>
public class ProgressRoad : MonoBehaviour
{
    private const string FOLDER = "UI/Map/";
    private const float ROAD = 24f, LINE = 4f, PENCIL = 7f, VEHICLE = 104f, PIN = 62f, GOAL = 62f, TILT = -31f, DASH = 15f, DASH_EVERY = 34f;
    private const float RUMBLE = 0.9f, START = 38f;
    private static readonly Color INK = new Color32(50, 36, 27, 255), PAPER = new Color32(226, 209, 172, 255), RED = new Color32(190, 44, 30, 255), LIGHT = new Color32(247, 238, 214, 255);

    private RectTransform moving, pencil, goal;
    private float length, along;

    public static ProgressRoad Create(RectTransform place, int stage, TMP_FontAsset font, float length)
    {
        var road = place.gameObject.AddComponent<ProgressRoad>();
        road.length = length;
        road.Build(place, stage, font);
        return road;
    }

    private void Build(RectTransform place, int stage, TMP_FontAsset font)
    {
        RectTransform still = MenuFactory.FullScreen(place, "Road");
        Bar(still, "Edge", 0f, length - GOAL * 0.5f, ROAD + 2f * LINE, INK);
        Bar(still, "Paper", LINE, length - GOAL * 0.5f - 2f * LINE, ROAD, PAPER);
        for (float x = 20f; x < length - GOAL; x += DASH_EVERY) Bar(still, "Dash", x, DASH, 3f, INK * 1.9f);

        RectTransform live = MenuFactory.FullScreen(place, "Live");
        live.gameObject.AddComponent<Canvas>(); // No raycaster: nothing here is touched.
        pencil = Bar(live, "Behind", 9f, 1f, PENCIL, RED);
        pencil.GetComponent<Image>().sprite = null; // Stretched, and a round end would stretch with it.
        goal = MenuFactory.FullScreen(live, "Goal");
        goal.anchorMin = goal.anchorMax = new Vector2(1f, 0.5f);
        goal.anchoredPosition = new Vector2(-GOAL * 0.5f, 0f);
        goal.sizeDelta = Vector2.one * GOAL;
        MenuFactory.Plate(goal, FOLDER + (CampaignRules.IsBossStage(stage) ? "Boss" : "Stop"), LIGHT);
        var number = MenuFactory.FullScreen(goal, "Number").gameObject.AddComponent<TextMeshProUGUI>();
        number.font = font;
        number.fontSize = 34f;
        number.color = INK;
        number.alignment = TextAlignmentOptions.Center;
        number.raycastTarget = false;
        number.SetText("{0}", stage);

        string name = Convoy.NameOf(stage);
        moving = MenuFactory.FullScreen(live, "Vehicle");
        moving.anchorMin = moving.anchorMax = new Vector2(0f, 0.5f);
        moving.sizeDelta = Vector2.one * (name != null ? VEHICLE : PIN);
        if (name != null) moving.localRotation = Quaternion.Euler(0f, 0f, TILT); // Drawn driving up the map. Here it goes to the right.
        else moving.pivot = new Vector2(0.5f, 0.1f);
        MenuFactory.Plate(moving, FOLDER + (name != null ? "Vehicle_" + name : "Pin"), Color.white);
        Show(0f);
    }

    private static RectTransform Bar(RectTransform parent, string name, float x, float wide, float high, Color color)
    {
        RectTransform rect = MenuFactory.FullScreen(parent, name);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 0.5f);
        rect.anchoredPosition = new Vector2(x, 0f);
        rect.sizeDelta = new Vector2(wide, high);
        color.a = 1f;
        MenuFactory.Plate(rect, "UI/Rounded", color).pixelsPerUnitMultiplier = 64f / high;
        return rect;
    }

    /// <summary>From 0 at the start to 1 at the stop.</summary>
    public void Show(float share)
    {
        along = Mathf.Lerp(START, length - GOAL * 1.05f, share);
        pencil.localScale = new Vector3(along - 9f, 1f, 1f); // Stretched, so nothing has to be drawn again.
        moving.anchoredPosition = new Vector2(along, 3f + Mathf.Sin(Time.time * 39f) * RUMBLE);
    }
}
#endif
