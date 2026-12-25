using UnityEngine;

/// <summary>
/// Where the squad is seen to stand: a loose group behind a leader who walks ahead. Only for the eye. Hitboxes and aim stay
/// on the plain grid of PlayerVisuals and SpecialistSquad, because the swarm's golden batch depends on it.
/// Everything is measured from the squad's center on the road.
/// </summary>
public static class SquadFormation
{
    /// <summary>Someone's place, a slight turn to one side, and their height compared to the others.</summary>
    public struct Spot
    {
        public Vector3 position;
        public float yaw;
        public float height;
    }

    public static readonly Vector3 LEADER = new Vector3(0f, 0f, 0.5f);

    // On the flanks, never in the leader's line. One row for each size of the crew.
    private static readonly Vector3[][] SPECIALISTS =
    {
        new[] { new Vector3(-1.1f, 0f, -1.3f) },
        new[] { new Vector3(-1.1f, 0f, -1.05f), new Vector3(1.2f, 0f, -1.35f) },
        new[] { new Vector3(-1.8f, 0f, -1.15f), new Vector3(-0.75f, 0f, -1.5f), new Vector3(1.15f, 0f, -1.3f) }
    };
    private static readonly float[] SPECIALIST_YAWS = { -4f, 3f, 5f };

    // A new row starts beside the center and grows outward.
    private static readonly int[] COLUMNS = { 1, 3, 0, 4, 2 };
    private const float ROW_SHIFT = 0.2f;
    // Forward only, so the last row stays on the screen. The whole column moves alike, which keeps the rows apart.
    private static readonly float[] COLUMN_AHEAD = { 0.22f, 0.02f, 0f, 0.26f, 0.08f };
    // Side, ahead, turn and height, one for each of a full squad.
    private static readonly Vector4[] QUIRKS =
    {
        new Vector4(-0.03f, 0f, 3f, 0.98f), new Vector4(0.04f, 0.05f, -4f, 1.02f), new Vector4(0f, 0.02f, 5f, 1.03f), new Vector4(0.02f, 0f, -2f, 0.97f), new Vector4(-0.04f, 0.04f, 4f, 1.01f),
        new Vector4(0.05f, 0.06f, -5f, 1.03f), new Vector4(-0.02f, 0f, 2f, 0.97f), new Vector4(0.03f, 0f, -3f, 1f), new Vector4(-0.05f, 0.07f, 4f, 1.04f), new Vector4(0f, 0.03f, -1f, 0.98f),
        new Vector4(0.02f, 0f, 5f, 1f), new Vector4(-0.05f, 0.05f, -3f, 1.04f), new Vector4(0.04f, 0.07f, 1f, 0.97f), new Vector4(0f, 0.02f, -5f, 0.99f), new Vector4(0.05f, 0f, 3f, 1.02f),
        new Vector4(-0.04f, 0.04f, -2f, 0.98f), new Vector4(0.03f, 0f, 4f, 1.02f), new Vector4(-0.02f, 0.05f, -4f, 1.01f), new Vector4(0.05f, 0.02f, 2f, 0.96f), new Vector4(0f, 0.06f, -3f, 1.03f)
    };

    public static Spot Specialist(int index, int crew)
    {
        Vector3[] places = SPECIALISTS[Mathf.Clamp(crew, 1, SPECIALISTS.Length) - 1];
        index %= places.Length;
        return new Spot { position = places[index], yaw = SPECIALIST_YAWS[index], height = 1f };
    }

    /// <summary>Which place in their row someone takes, counted from the left.</summary>
    public static int Column(int index, int perRow) => perRow == COLUMNS.Length ? COLUMNS[index % perRow] : index % perRow;

    /// <summary>Depth is the room left for the Specialists.</summary>
    public static Spot Rifleman(int index, int perRow, float positionSpacing, float rowSpacing, float depth)
    {
        int row = index / perRow, column = Column(index, perRow);
        Vector4 quirk = QUIRKS[index % QUIRKS.Length];
        float x = (column - (perRow - 1) * 0.5f) * positionSpacing + (row % 2 == 0 ? ROW_SHIFT : -ROW_SHIFT) + quirk.x;
        float z = -(row + 1) * rowSpacing - depth + COLUMN_AHEAD[column % COLUMN_AHEAD.Length] + quirk.y;
        return new Spot { position = new Vector3(x, 0f, z), yaw = quirk.z, height = quirk.w };
    }
}