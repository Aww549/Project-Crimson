using UnityEngine;

/// <summary>
/// The part of the road map this run was about, on top of the results. After a win the stage is crossed off, somebody writes a
/// remark beside it, the vehicle drives on and the next stop lights up. After a defeat it waits where the squad fell. Endless
/// shows its loop. RoadMap draws all of it. On real time.
/// </summary>
public class MapStrip : MonoBehaviour
{
    private const float CROSS_AT = 0.5f, CROSS_SECONDS = 0.28f, WRITE_AFTER = 0.15f, WRITE_SECONDS = 0.7f, DRIVE_AFTER = 0.25f, DRIVE_SECONDS = 1.3f;
    private const float CLOSEST = 1.3f, STOP_ROOM = 88f, MAX_STEP = 1f / 30f;
    private static readonly Vector2 VEHICLE_ROOM = new Vector2(190f, 160f); // From its stop.
    private static readonly Color FRAME = new Color32(24, 18, 14, 255);

    private RoadMap map;
    private RectTransform window;
    private Rect part;
    private Vector2 shapedFor;
    private int stage;
    private bool isNewClear, hasRemark, isDone;
    private float elapsed, driveAt;

    public bool IsDone => isDone;

    public static MapStrip Create(MenuFactory factory, RectTransform place, RunResult result, GameData data)
    {
        MenuFactory.Plate(place, "UI/Rounded", FRAME).pixelsPerUnitMultiplier = 4f;
        var strip = place.gameObject.AddComponent<MapStrip>();
        strip.window = MenuFactory.FullScreen(place, "Window");
        strip.window.offsetMin = Vector2.one * 7f;
        strip.window.offsetMax = Vector2.one * -7f;
        strip.stage = result.isEndless ? CampaignRules.ENDLESS_STAGE : result.stageNumber;
        strip.isNewClear = result.victory && !result.isEndless && !result.isReplay;
        strip.map = RoadMap.CreatePart(factory, strip.window, strip.stage);
        strip.map.ShowPart(data, strip.stage, strip.isNewClear, !result.victory && !result.isEndless);
        strip.Frame(result);
        strip.isDone = !strip.isNewClear;
        return strip;
    }

    // Everything that has to be seen.
    private void Frame(RunResult result)
    {
        if (result.isEndless)
        {
            part = Around(RoadMap.EndlessAt, RoadMap.ENDLESS_SIZE * 0.5f);
            (Vector2 at, Vector2 size) = RoadMap.EndlessWay;
            Add(Around(at, size * 0.5f));
            return;
        }
        Vector2 stop = MapRoute.Stop(stage);
        part = Around(stop, Vector2.one * STOP_ROOM);
        if (!result.victory)
        {
            Add(Around(stop, VEHICLE_ROOM));
            return;
        }
        if (stage < MapRoute.STAGES) Add(Around(MapRoute.Stop(stage + 1), VEHICLE_ROOM));
        else Add(Around(MapRoute.Stop(stage + MapRoute.BEYOND), Vector2.one * STOP_ROOM)); // The road is out there.
        if (isNewClear && stage == CampaignRules.ENDLESS_STAGE) Add(Around(RoadMap.EndlessAt, RoadMap.ENDLESS_SIZE * 0.5f));
        hasRemark = CampaignRemarks.TryGet(stage, out CampaignRemarks.Remark remark) && remark.note != null;
        if (hasRemark) Add(Around(remark.at, remark.note.rect.size / RoadMap.NOTE_PIXELS * 0.5f));
        driveAt = CROSS_AT + CROSS_SECONDS + (hasRemark ? WRITE_AFTER + WRITE_SECONDS : 0f) + DRIVE_AFTER;
    }

    private static Rect Around(Vector2 at, Vector2 reach) => new Rect(at - reach, reach * 2f);

    private void Add(Rect more) => part = Rect.MinMaxRect(Mathf.Min(part.xMin, more.xMin), Mathf.Min(part.yMin, more.yMin), Mathf.Max(part.xMax, more.xMax), Mathf.Max(part.yMax, more.yMax));

    void LateUpdate()
    {
        if (window.rect.size != shapedFor)
        {
            shapedFor = window.rect.size;
            map.Frame(part, CLOSEST);
        }
        if (isDone) return;
        elapsed += Mathf.Min(Time.unscaledDeltaTime, MAX_STEP);
        map.Cross(stage, (elapsed - CROSS_AT) / CROSS_SECONDS);
        if (hasRemark) map.Write(stage, (elapsed - CROSS_AT - CROSS_SECONDS - WRITE_AFTER) / WRITE_SECONDS);
        if (stage < MapRoute.STAGES) map.DriveOn(stage, (elapsed - driveAt) / DRIVE_SECONDS);
        isDone = elapsed >= driveAt + DRIVE_SECONDS;
    }
}
