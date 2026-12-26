using UnityEngine;

/// <summary>
/// The part of the road map this run was about, on top of the results. Somebody circles the stage that was played. After a first
/// win it is crossed off, gets its remark, and the vehicle drives on. After every win the map moves to the next stage, and that
/// one is circled. After a defeat the circle stays where the squad fell. Endless shows its loop. RoadMap draws all of it. On
/// real time.
/// </summary>
public class MapStrip : MonoBehaviour
{
    private const float CIRCLE_AT = 0.95f, CROSS_AT = 1.75f, CROSS_SECONDS = 0.28f, WRITE_AFTER = 0.15f, WRITE_SECONDS = 0.7f, DRIVE_AFTER = 0.25f, DRIVE_SECONDS = 1.3f, REPLAY_AT = 2.35f;
    private const float CLOSEST = 1.3f, STOP_ROOM = 105f, MAX_STEP = 1f / 30f;
    private const float APPROACH_SCALE = 2.6f;
    private static readonly Vector2 VEHICLE_ROOM = new Vector2(190f, 160f); // From its stop.

    private RoadMap map;
    private RectTransform window;
    private Rect part, goal; // What is looked at first, and once it has moved on.
    private Vector4 clear;
    private Vector2 shapedFor;
    private int stage, next; // Next is 0 if there is nowhere to go.
    private bool isNewClear, hasRemark, isDone, isEndless;
    private float elapsed, driveAt, approach = -1f, approachSeconds;

    public bool IsDone => isDone;

    /// <summary>The stage that is circled now, or 0.</summary>
    public int Circled => map.Circled;

    /// <summary>Fills its place. Whatever matters stays this far from the left, lower, right and upper side.</summary>
    public static MapStrip Create(MenuFactory factory, RectTransform place, RunResult result, GameData data, Vector4 clear)
    {
        var strip = place.gameObject.AddComponent<MapStrip>();
        strip.window = MenuFactory.FullScreen(place, "Window");
        strip.clear = clear;
        strip.isEndless = result.isEndless;
        strip.stage = result.isEndless ? CampaignRules.ENDLESS_STAGE : result.stageNumber;
        strip.next = result.victory && !result.isEndless && strip.stage < MapRoute.STAGES && CampaignRules.IsUnlocked(data, strip.stage + 1) ? strip.stage + 1 : 0;
        strip.isNewClear = result.victory && !result.isEndless && !result.isReplay;
        strip.map = RoadMap.CreatePart(factory, strip.window, strip.stage);
        strip.map.ShowPart(data, strip.stage, strip.isNewClear, !result.victory && !result.isEndless);
        strip.Frame(result);
        strip.isDone = result.isEndless;
        return strip;
    }

    /// <summary>Moves in on the stage the next run is about, while something else covers it.</summary>
    public void Approach(int target, float seconds)
    {
        part = Shown();
        goal = Around(target > 0 ? MapRoute.Stop(target) : RoadMap.EndlessAt, Vector2.one * STOP_ROOM);
        if (target > 0 && map.Circled != target) map.Circle(target);
        approach = 0f;
        approachSeconds = seconds;
        isDone = true;
    }

    // Everything that has to be seen.
    private void Frame(RunResult result)
    {
        if (result.isEndless)
        {
            part = Around(RoadMap.EndlessAt, RoadMap.ENDLESS_SIZE * 0.5f);
            (Vector2 at, Vector2 size) = RoadMap.EndlessWay;
            Add(Around(at, size * 0.5f));
            goal = part;
            return;
        }
        Vector2 stop = MapRoute.Stop(stage);
        part = Around(stop, Vector2.one * STOP_ROOM);
        if (!result.victory)
        {
            Add(Around(stop, VEHICLE_ROOM));
            goal = part;
            return;
        }
        if (stage < MapRoute.STAGES) Add(Around(MapRoute.Stop(stage + 1), isNewClear ? VEHICLE_ROOM : Vector2.one * STOP_ROOM));
        else
        {
            // The road is out there, and what is written about it takes the whole width.
            Add(Around(MapRoute.Stop(stage + MapRoute.BEYOND), Vector2.one * STOP_ROOM));
            part = Rect.MinMaxRect(0f, part.yMin, MapRoute.WIDTH, part.yMax);
        }
        if (isNewClear && stage == CampaignRules.ENDLESS_STAGE) Add(Around(RoadMap.EndlessAt, RoadMap.ENDLESS_SIZE * 0.5f));
        hasRemark = isNewClear && CampaignRemarks.TryGet(stage, out CampaignRemarks.Remark remark) && remark.note != null;
        if (hasRemark && CampaignRemarks.TryGet(stage, out remark)) Add(Around(remark.at, remark.note.rect.size / RoadMap.NOTE_PIXELS * 0.5f));
        driveAt = isNewClear ? CROSS_AT + CROSS_SECONDS + (hasRemark ? WRITE_AFTER + WRITE_SECONDS : 0f) + DRIVE_AFTER : REPLAY_AT;
        // Starts at the stage that was played, and ends a little past the next one.
        goal = part;
        if (next == 0) return;
        part.center = Vector2.Lerp(part.center, stop, isNewClear ? 0.55f : 1f);
        if (!hasRemark) goal.center = Vector2.Lerp(goal.center, MapRoute.Stop(next), 0.45f); // Or what was written would be cut off.
    }

    private static Rect Around(Vector2 at, Vector2 reach) => new Rect(at - reach, reach * 2f);

    private void Add(Rect more) => part = Rect.MinMaxRect(Mathf.Min(part.xMin, more.xMin), Mathf.Min(part.yMin, more.yMin), Mathf.Max(part.xMax, more.xMax), Mathf.Max(part.yMax, more.yMax));

    private Rect Shown()
    {
        float share = approach >= 0f ? approach / approachSeconds : isDone ? 1f : (elapsed - driveAt) / DRIVE_SECONDS;
        share = Mathf.SmoothStep(0f, 1f, share);
        return new Rect(Vector2.Lerp(part.position, goal.position, share), Vector2.Lerp(part.size, goal.size, share));
    }

    private void Look() => map.Frame(Shown(), approach >= 0f ? Mathf.Lerp(CLOSEST, APPROACH_SCALE, approach / approachSeconds) : CLOSEST, clear);

    void LateUpdate()
    {
        if (window.rect.size != shapedFor)
        {
            shapedFor = window.rect.size;
            Look();
        }
        float step = Mathf.Min(Time.unscaledDeltaTime, MAX_STEP);
        if (approach >= 0f && approach < approachSeconds)
        {
            approach = Mathf.Min(approachSeconds, approach + step);
            Look();
        }
        if (isDone) return;
        elapsed += step;
        if (elapsed >= CIRCLE_AT && map.Circled == 0) map.Circle(stage);
        if (isNewClear)
        {
            map.Cross(stage, (elapsed - CROSS_AT) / CROSS_SECONDS);
            if (hasRemark) map.Write(stage, (elapsed - CROSS_AT - CROSS_SECONDS - WRITE_AFTER) / WRITE_SECONDS);
            if (next > 0) map.DriveOn(stage, (elapsed - driveAt) / DRIVE_SECONDS);
        }
        if (next > 0)
        {
            Look();
            if (elapsed >= driveAt + DRIVE_SECONDS * 0.8f && map.Circled != next) map.Circle(next);
        }
        isDone = elapsed >= (next > 0 ? driveAt + DRIVE_SECONDS : isNewClear ? driveAt : CIRCLE_AT + 0.1f);
    }
}
