using UnityEngine;

/// <summary>
/// The squad's shield: a gun shield from a car door, steel plates and a road sign, pushed ahead of the leader. PlayerManager shows
/// and hides it, and HitSpray throws its pieces when it breaks. It is laid out in cells, as it was when it was a honeycomb. Its place and shape are only here,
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
    private const float DROP_SECONDS = 0.17f, DROP = 1.5f, LEAN = 16f, SETTLE_SECONDS = 0.16f, SINK = 0.05f;

    private float elapsed;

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
        elapsed = 0f;
        Place();
    }

    void Update()
    {
        if (elapsed >= DROP_SECONDS + SETTLE_SECONDS) return;
        elapsed += Time.deltaTime;
        Place();
    }

    // Slams down and settles into the road. Nothing this heavy bounces.
    private void Place()
    {
        float falling = 1f - Mathf.Clamp01(elapsed / DROP_SECONDS), settling = Mathf.Clamp01((elapsed - DROP_SECONDS) / SETTLE_SECONDS);
        falling = 1f - (1f - falling) * (1f - falling);
        float sunk = elapsed < DROP_SECONDS ? 0f : SINK * Mathf.Sin(settling * Mathf.PI);
        Vector3 at = transform.position;
        at.y = DROP * falling - sunk;
        transform.position = at;
        transform.localRotation = Quaternion.Euler(LEAN * falling, 0f, 0f);
    }
#endif
}
