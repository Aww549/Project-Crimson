using UnityEngine;

/// <summary>
/// The part of the road map this run was about, on top of the results. After a win the stage is crossed off, somebody writes a
/// remark beside it, the vehicle drives on and the next stop lights up. After a defeat it waits where the squad fell. Endless
/// shows its loop. RoadMap draws all of it. It has no frame: whoever makes it lays mist around it. On real time.
/// </summary>
public class MapStrip : MonoBehaviour
{
    private const float CROSS_AT = 1.15f, CROSS_SECONDS = 0.28f, WRITE_AFTER = 0.15f, WRITE_SECONDS = 0.7f, DRIVE_AFTER = 0.25f, DRIVE_SECONDS = 1.3f;
    private const float CLOSEST = 1.3f, STOP_ROOM = 88f, MAX_STEP = 1f / 30f;
    private static readonly Vector2 VEHICLE_ROOM = new Vector2(190f, 160f); // From its stop.

    private RoadMap map;
    private RectTransform window;
    private Rect part, goal; // What is looked at first, and once it has driven on.
    private Vector4 clear;
    private Vector2 shapedFor;
    private int stage;
    private bool isNewClear, hasRemark, isDone;
    private float elapsed, driveAt;

    public bool IsDone => isDone;

    /// <summary>Fills its place. Whatever matters stays this far from the left, lower, right and upper side.</summary>
    public static MapStrip Create(MenuFactory factory, RectTransform place, RunResult result, GameData data, Vector4 clear)
    {
        var strip = place.gameObject.AddComponent<MapStrip>();
        strip.window = MenuFactory.FullScreen(place, "Window");
        strip.clear = clear;
        strip.stage = result.isEndless ? CampaignRules.ENDLESS_STAGE : result.stageNumber;
        strip.isNewClear = result.victory && !result.isEndless && !result.isReplay;
        strip.map = RoadMap.CreatePart(factory, strip.window, strip.stage);
        strip.map.ShowPart(data, strip.stage, strip.isNewClear, !result.victory && !result.isEndless);
        strip.Frame(result);
        strip.Aim();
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
        else
        {
            // The road is out there, and what is written about it takes the whole width.
            Add(Around(MapRoute.Stop(stage + MapRoute.BEYOND), Vector2.one * STOP_ROOM));
            part = Rect.MinMaxRect(0f, part.yMin, MapRoute.WIDTH, part.yMax);
        }
        if (isNewClear && stage == CampaignRules.ENDLESS_STAGE) Add(Around(RoadMap.EndlessAt, RoadMap.ENDLESS_SIZE * 0.5f));
        hasRemark = CampaignRemarks.TryGet(stage, out CampaignRemarks.Remark remark) && remark.note != null;
        if (hasRemark) Add(Around(remark.at, remark.note.rect.size / RoadMap.NOTE_PIXELS * 0.5f));
        driveAt = CROSS_AT + CROSS_SECONDS + (hasRemark ? WRITE_AFTER + WRITE_SECONDS : 0f) + DRIVE_AFTER;
    }

    // Starts a little lower on the road, and goes along with the vehicle.
    private void Aim()
    {
        goal = part;
        if (isNewClear && stage < MapRoute.STAGES) part.center = Vector2.Lerp(part.center, MapRoute.Stop(stage), 0.55f);
    }

    private static Rect Around(Vector2 at, Vector2 reach) => new Rect(at - reach, reach * 2f);

    private void Add(Rect more) => part = Rect.MinMaxRect(Mathf.Min(part.xMin, more.xMin), Mathf.Min(part.yMin, more.yMin), Mathf.Max(part.xMax, more.xMax), Mathf.Max(part.yMax, more.yMax));

    private Rect Shown()
    {
        float share = isDone ? 1f : Mathf.SmoothStep(0f, 1f, (elapsed - driveAt) / DRIVE_SECONDS);
        return new Rect(Vector2.Lerp(part.position, goal.position, share), part.size);
    }

    void LateUpdate()
    {
        if (window.rect.size != shapedFor)
        {
            shapedFor = window.rect.size;
            map.Frame(Shown(), CLOSEST, clear);
        }
        if (isDone) return;
        elapsed += Mathf.Min(Time.unscaledDeltaTime, MAX_STEP);
        map.Cross(stage, (elapsed - CROSS_AT) / CROSS_SECONDS);
        if (hasRemark) map.Write(stage, (elapsed - CROSS_AT - CROSS_SECONDS - WRITE_AFTER) / WRITE_SECONDS);
        if (stage < MapRoute.STAGES)
        {
            map.DriveOn(stage, (elapsed - driveAt) / DRIVE_SECONDS);
            map.Frame(Shown(), CLOSEST, clear);
        }
        isDone = elapsed >= driveAt + DRIVE_SECONDS;
    }
}
