using UnityEngine;

/// <summary>The jersey barrier, and the plain road tile every sector without its own ground still uses.</summary>
public static class RoadsideArt
{
    private const float BARRIER_LENGTH = 2.9f;
    private static readonly Color CONCRETE = new Color(0.5f, 0.48f, 0.46f);
    private static readonly Color RAW = new Color(0.62f, 0.59f, 0.54f);
    private static readonly Color STRIPE = new Color(0.68f, 0.52f, 0.24f);
    private static readonly Color STEEL = new Color(0.36f, 0.22f, 0.16f);

    /// <summary>The single barrier, for the review sheet.</summary>
    public static MeshKit Barrier()
    {
        var kit = new MeshKit(3);
        AddBarrier(kit, Vector3.zero, 0f, true);
        return kit;
    }

    // A jersey barrier along Z: a wide foot, a kink and a narrow top, with one worn stripe and a broken corner.
    public static void AddBarrier(MeshKit kit, Vector3 position, float yaw, bool isChipped)
    {
        float[] widths = { 0.32f, 0.32f, 0.19f, 0.135f, 0.125f, 0.085f }, heights = { 0f, 0.09f, 0.34f, 0.62f, 0.8f, 0.92f };
        const float HALF = BARRIER_LENGTH * 0.5f, BEVEL = 0.05f;
        float[] along = { -HALF, -HALF + BEVEL, -0.5f, 0.45f, HALF - BEVEL, HALF };
        kit.Limb(0f).At(position, new Vector3(0f, yaw, 0f));

        Vector3 Point(int ring, int level, int side)
        {
            float inset = ring == 0 || ring == along.Length - 1 ? BEVEL * 0.7f : 0f;
            return new Vector3(side * (widths[level] - inset), Mathf.Max(0f, heights[level] - (level == widths.Length - 1 ? inset : 0f)), along[ring]);
        }
        for (int side = -1; side <= 1; side += 2)
        {
            for (int level = 0; level < widths.Length - 1; level++)
            {
                for (int ring = 0; ring < along.Length - 1; ring++)
                {
                    // The paint has worn off in places.
                    bool isPainted = level == 3 && kit.Range(0f, 1f) > 0.18f;
                    kit.Paint((isPainted ? STRIPE : CONCRETE) * kit.Range(0.93f, 1.05f));
                    var out4 = new Vector3(side, 0.35f, 0f);
                    kit.Patch(out4, Point(ring, level, side), Point(ring + 1, level, side), Point(ring + 1, level + 1, side), Point(ring, level + 1, side));
                }
            }
        }
        int top = widths.Length - 1;
        kit.Paint(CONCRETE * 1.08f);
        for (int ring = 0; ring < along.Length - 1; ring++) kit.Patch(Vector3.up, Point(ring, top, -1), Point(ring + 1, top, -1), Point(ring + 1, top, 1), Point(ring, top, 1));
        for (int end = 0; end < along.Length; end += along.Length - 1)
        {
            kit.Paint(CONCRETE * 0.9f);
            for (int level = 0; level < top; level++) kit.Patch(new Vector3(0f, 0f, end == 0 ? -1f : 1f), Point(end, level, -1), Point(end, level, 1), Point(end, level + 1, 1), Point(end, level + 1, -1));
        }
        if (!isChipped) return;

        // Broken off at one top corner, down to raw concrete with bent steel sticking out.
        Vector3 corner = kit.ToWorld(new Vector3(0.05f, 0.92f, HALF));
        kit.Push(corner, 0.5f, kit.ToWorldDirection(new Vector3(-0.02f, -0.2f, -0.16f)));
        kit.Paint(RAW).Box(new Vector3(0f, 0.7f, HALF - 0.12f), new Vector3(0.17f, 0.16f, 0.17f), 0.05f, new Vector3(24f, 12f, 8f));
        kit.Paint(STEEL).Tube(new Vector3(0.03f, 0.72f, HALF - 0.1f), new Vector3(0.06f, 0.95f, HALF + 0.05f), 0.02f, 0.016f, 4);
        kit.Paint(STEEL).Tube(new Vector3(-0.05f, 0.72f, HALF - 0.1f), new Vector3(-0.1f, 0.88f, HALF + 0.12f), 0.02f, 0.016f, 4);
        for (int i = 0; i < 3; i++) kit.Paint(RAW * 0.9f).Box(new Vector3(kit.Range(0.38f, 0.75f), 0.05f, HALF - kit.Range(0f, 0.7f)), Vector3.one * kit.Range(0.1f, 0.2f), 0.03f, new Vector3(kit.Range(0f, 90f), kit.Range(0f, 90f), 0f));
    }

    /// <summary>
    /// The road tile, 10 by 10 because its object is stretched to 50 meters. White is the plain road, so its material
    /// still sets the color: tires have polished the lanes, and patches and cracks have been filled darker.
    /// </summary>
    public static MeshKit Road()
    {
        var kit = new MeshKit(50) { Wear = 0f };
        float[] across = { -5f, -4.6f, -3.55f, -3.05f, -1.95f, -1.45f, -0.35f, 0.35f, 1.45f, 1.95f, 3.05f, 3.55f, 4.6f, 5f };
        float[] shade = { 0.74f, 0.95f, 1.07f, 0.98f, 1.07f, 0.97f, 0.92f, 0.97f, 1.07f, 0.98f, 1.07f, 0.95f, 0.74f };
        const int STEPS = 20;
        for (int i = 0; i < across.Length - 1; i++)
        {
            for (int step = 0; step < STEPS; step++)
            {
                float from = step * 10f / STEPS - 5f, to = (step + 1) * 10f / STEPS - 5f, tone = shade[i] * kit.Range(0.95f, 1.05f);
                if (kit.Range(0f, 1f) < 0.045f) tone *= 0.88f; // Filled with fresh tar.
                kit.Paint(tone, tone, tone).Patch(Vector3.up, new Vector3(across[i], 0f, from), new Vector3(across[i], 0f, to), new Vector3(across[i + 1], 0f, to), new Vector3(across[i + 1], 0f, from));
            }
        }
        // Long thin cracks, a hair above the road. Lengths look short here because the tile is stretched.
        for (int i = 0; i < 9; i++)
        {
            float x = kit.Range(-4.4f, 4.4f), z = kit.Range(-4.7f, 4.2f);
            kit.Paint(0.62f, 0.62f, 0.62f);
            for (int part = 0; part < 4; part++)
            {
                float nextX = x + kit.Range(-0.55f, 0.55f), nextZ = z + kit.Range(0.05f, 0.14f), wide = 0.05f * (1f - part * 0.2f);
                kit.Patch(Vector3.up, new Vector3(x - wide, 0.004f, z), new Vector3(nextX - wide * 0.8f, 0.004f, nextZ), new Vector3(nextX + wide * 0.8f, 0.004f, nextZ), new Vector3(x + wide, 0.004f, z));
                x = nextX;
                z = nextZ;
            }
        }
        return kit;
    }
}
