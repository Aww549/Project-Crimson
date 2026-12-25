using UnityEngine;

/// <summary>
/// The squad's shield: a small, slightly curved honeycomb that stands on the road ahead of the leader. PlayerManager shows and
/// hides it, and HitSpray throws its cells when it breaks. Its place and shape are only here,
/// and so is the rule for what runs into it.
/// </summary>
public class ShieldWall : MonoBehaviour
{
    /// <summary>From the squad's center to the wall.</summary>
    public const float DISTANCE = 1.9f;

    // From one flat side of a cell to the other, and from its center to a corner.
    private const float CELL_WIDTH = 0.55f;
    public const float CELL_RADIUS = CELL_WIDTH / 1.7320508f;
    private const int LONG_ROW = 6, ROWS = 3; // The middle row is one shorter, and sits in the gaps.
    /// <summary>How many cells it has.</summary>
    public const int CELLS = LONG_ROW * ROWS - 1;
    public const float HALF_WIDTH = CELL_WIDTH * LONG_ROW * 0.5f;

    // From a zombie's center to its front.
    private const float ZOMBIE_REACH = 0.5f;

    private const float GROUND_GAP = 0.08f;
    private const float CURVE = 0.12f;
    private const float RISE_SECONDS = 0.2f;

    private float risen;

    /// <summary>
    /// True if a zombie this far from the squad's center has run into the wall. One that comes in from the side misses it, and
    /// reaches the squad instead.
    /// </summary>
    public static bool Stops(Vector3 fromSquad) =>
        fromSquad.z > 0f && fromSquad.z < DISTANCE + ZOMBIE_REACH && Mathf.Abs(fromSquad.x) < HALF_WIDTH;

    /// <summary>The middle of a cell, measured from the foot of the wall.</summary>
    public static Vector3 Cell(int index)
    {
        int row = 0, inRow = LONG_ROW;
        while (index >= inRow)
        {
            index -= inRow;
            row++;
            inRow = row % 2 == 0 ? LONG_ROW : LONG_ROW - 1;
        }
        return Bend(new Vector3((index - (inRow - 1) * 0.5f) * CELL_WIDTH, GROUND_GAP + CELL_RADIUS * (1f + row * 1.5f), 0f));
    }

    /// <summary>The sides reach back toward the squad.</summary>
    public static Vector3 Bend(Vector3 point) => new Vector3(point.x, point.y, -CURVE * point.x * point.x);

#if !SWARM_SIM
    void OnEnable()
    {
        risen = 0f;
        Rise();
    }

    void Update()
    {
        if (risen >= 1f) return;
        risen = Mathf.Min(1f, risen + Time.deltaTime / RISE_SECONDS);
        Rise();
    }

    // Fast at first, then it settles. The material fades it in with its height.
    private void Rise() => transform.localScale = new Vector3(1f, Mathf.Max(0.01f, 1f - (1f - risen) * (1f - risen)), 1f);
#endif
}
