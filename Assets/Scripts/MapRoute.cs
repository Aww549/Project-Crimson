using UnityEngine;

/// <summary>
/// Where the road runs on the campaign map, in units of the sheet: from Sanctuary at the bottom to the last stage at the top.
/// The drawing and whatever moves on it both ask here. After a change, run Generate Road Map again.
/// </summary>
public static class MapRoute
{
    public const int STAGES = 30;
    /// <summary>Stops that are drawn beyond the last stage, where the road is out for now.</summary>
    public const int BEYOND = 2;
    public const float WIDTH = 1080f, HEIGHT = 6800f;
    /// <summary>The sheet is cut into three pictures here, always between two stops.</summary>
    public static readonly float[] CUTS = { 0f, 1200f, 3120f, HEIGHT };

    private const float FIRST = 360f, STEP = 178f, AFTER_BOSS = 70f;
    private const int PER_BOSS = 5;

    /// <summary>The place of a stage. 0 is home.</summary>
    public static Vector2 Stop(int number)
    {
        if (number <= 0) return new Vector2(WIDTH * 0.5f, FIRST - STEP);
        float across = Mathf.Sin(number * 1.32f + 0.4f) * 215f + Mathf.Sin(number * 0.61f) * 60f;
        return new Vector2(WIDTH * 0.5f + across, FIRST + (number - 1) * STEP + (number - 1) / PER_BOSS * AFTER_BOSS);
    }

    /// <summary>A place on the road. 7.5 is halfway from stage 7 to stage 8. It goes on a little after the last stage.</summary>
    public static Vector2 Point(float along)
    {
        along = Mathf.Clamp(along, 0f, STAGES + BEYOND + 1);
        int from = Mathf.Min((int)along, STAGES + BEYOND);
        float t = along - from;
        // Catmull-Rom: through every stop, without a corner.
        Vector2 a = Stop(from - 1), b = Stop(from), c = Stop(from + 1), d = Stop(from + 2);
        if (from == 0) a = b - (c - b) * 0.5f;
        return 0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * (t * t) + (3f * b - a - 3f * c + d) * (t * t * t));
    }
}
