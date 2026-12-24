using UnityEngine;

/// <summary>Industry: containers, tanks, trains, trucks and machines. Glow is the glow mask, and shines in the color of the stage's material.</summary>
public static partial class SceneryKit
{
    public static readonly Color SOOT = new Color(0.13f, 0.12f, 0.12f), FADED_RED = new Color(0.42f, 0.23f, 0.18f), OCHRE = new Color(0.46f, 0.38f, 0.23f), GRAY_TEAL = new Color(0.29f, 0.36f, 0.36f), CREAM = new Color(0.5f, 0.48f, 0.42f);

    /// <summary>Lamp glass and flames are painted this pale, and the glow does the rest.</summary>
    private static readonly Color HOT = new Color(0.75f, 0.6f, 0.36f);

    // Light
    #region
    /// <summary>A few tongues of fire, pale inside and dull orange at the tips. Keep it far from the lanes, where red and orange mean danger.</summary>
    public static void Flames(MeshKit kit, Vector3 at, float size, int tongues = 5)
    {
        for (int i = 0; i < tongues + 2; i++)
        {
            bool isTall = i == 0;
            float angle = i * 2.4f + kit.Range(0f, 0.8f), off = size * (isTall ? 0f : kit.Range(0.22f, 0.55f)), high = size * (isTall ? kit.Range(1.2f, 1.6f) : kit.Range(0.4f, 0.85f)), wide = size * (isTall ? 0.36f : 0.2f);
            Vector3 foot = at + new Vector3(Mathf.Cos(angle) * off, 0f, Mathf.Sin(angle) * off), sway = new Vector3(kit.Range(-0.16f, 0.16f), 0f, kit.Range(-0.16f, 0.16f)) * size;
            // It leans one way, then the other.
            Vector3 low = foot + Vector3.up * high * 0.3f + sway, middle = foot + Vector3.up * high * 0.62f - sway * 0.4f, tip = foot + Vector3.up * high + sway * 1.3f;
            kit.Paint(HOT, 0.7f).Bone(foot, low, wide * 0.75f, wide, 5);
            kit.Paint(new Color(0.68f, 0.42f, 0.17f), 0.5f).Bone(low, middle, wide, wide * 0.62f, 5);
            kit.Paint(new Color(0.55f, 0.27f, 0.1f), 0.28f).Bone(middle, tip, wide * 0.62f, wide * 0.05f, 5);
        }
    }

    /// <summary>A tall mast with four lamps that look down at the road.</summary>
    public static void FloodMast(MeshKit kit, float high, float glow)
    {
        kit.Paint(STEEL * 0.7f).Bone(Vector3.zero, new Vector3(0f, high, 0f), 0.17f, 0.1f, 5).Slab(0f, high, 0.1f, 2.6f, 0.14f, 0.14f);
        kit.Paint(STEEL * 0.6f).Slab(0f, 0.25f, 0f, 0.8f, 0.5f, 0.8f);
        for (int i = 0; i < 4; i++)
        {
            var at = new Vector3(-1.05f + i * 0.7f, high + 0.15f, 0.25f);
            kit.Paint(STEEL * 0.5f).Slab(at, new Vector3(0.56f, 0.5f, 0.3f), new Vector3(28f, 0f, 0f));
            kit.Paint(glow > 0f ? HOT : GLASS, glow).Panel(at + new Vector3(0f, -0.09f, 0.17f), new Vector3(0f, -0.47f, 0.88f), 0.46f, 0.4f);
        }
    }

    /// <summary>A window of small panes. Lit ones glow, and some panes are always out.</summary>
    public static void Panes(MeshKit kit, Vector3 center, Vector3 normal, float wide, float high, int columns, float glow)
    {
        kit.Paint(STEEL * 0.45f).Panel(center + normal * 0.03f, normal, wide + 0.2f, high + 0.2f);
        Vector3 across = Quaternion.LookRotation(normal) * Vector3.right;
        float pane = wide / columns;
        for (int i = 0; i < columns; i++)
        {
            float state = kit.Range(0f, 1f), shine = state < 0.25f ? 0f : glow * kit.Range(0.75f, 1f);
            kit.Paint(shine > 0f ? HOT * 0.7f : state < 0.12f ? DARK : GLASS * 1.6f, shine).Panel(center + across * ((i + 0.5f) * pane - wide * 0.5f) + normal * 0.06f, normal, pane * 0.84f, high * 0.94f);
        }
    }
    #endregion

    // Buildings and yards
    #region
    /// <summary>A factory hall whose roof is a row of teeth, with windows in each. Its front is a wall with a loading door.</summary>
    public static void SawtoothHall(MeshKit kit, float wide, float high, float deep, int teeth, Color wall, float glow, float doorOpen = 0f)
    {
        kit.Paint(wall).Slab(0f, high * 0.5f, 0f, wide, high, deep);
        kit.Paint(wall * 0.65f).Slab(0f, 0.3f, 0f, wide + 0.14f, 0.6f, deep + 0.14f);
        float step = wide / teeth, rise = 1.7f;
        for (int i = 0; i < teeth; i++)
        {
            float from = -wide * 0.5f + i * step, to = from + step;
            Vector3 a = new Vector3(from, high, deep * 0.5f), b = new Vector3(to, high, deep * 0.5f), top = new Vector3(from, high + rise, deep * 0.5f), back = Vector3.back * deep;
            kit.Paint(kit.Vary(wall * 0.9f, 0.05f)).Patch(Vector3.forward, a, b, top).Patch(Vector3.back, a + back, b + back, top + back);
            kit.Paint(kit.Vary(STEEL * 0.62f, 0.08f)).Patch(new Vector3(1f, 1.5f, 0f), top, b, b + back, top + back);
            kit.Paint(wall * 0.7f).Patch(Vector3.left, a, top, top + back, a + back);
            Panes(kit, new Vector3(from, high + rise * 0.5f, 0f), Vector3.left, deep * 0.9f, rise * 0.62f, 4, glow);
        }
        for (int i = 0; i < teeth; i++)
        {
            float x = -wide * 0.5f + (i + 0.5f) * step;
            if (i == teeth / 2) Shutter(kit, new Vector3(x, 0f, deep * 0.5f), Mathf.Min(step * 0.8f, 4f), high * 0.72f, STEEL * 0.8f, doorOpen);
            else Panes(kit, new Vector3(x, high * 0.62f, deep * 0.5f), Vector3.forward, step * 0.7f, high * 0.3f, 4, glow);
        }
    }

    /// <summary>A plain warehouse of ribbed steel with a low gable, and doors along its front.</summary>
    public static void Warehouse(MeshKit kit, float wide, float high, float deep, Color wall, int doors, int openDoor)
    {
        float front = deep * 0.5f, rise = deep * 0.13f, half = wide * 0.5f;
        kit.Paint(wall).Slab(0f, high * 0.5f, 0f, wide, high, deep);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(wall * 0.92f).Patch(Vector3.right * side, new Vector3(side * half, high, -front), new Vector3(side * half, high, front), new Vector3(side * half, high + rise, 0f));
            for (int i = 0; i < 6; i++)
            {
                float from = Mathf.Lerp(-half - 0.2f, half + 0.2f, i / 6f), to = Mathf.Lerp(-half - 0.2f, half + 0.2f, (i + 1f) / 6f);
                kit.Paint(kit.Vary(i == 4 ? RUST * 0.95f : STEEL * 0.7f, 0.07f)).Patch(new Vector3(0f, 1f, side * 0.2f), new Vector3(from, high - 0.05f, side * (front + 0.3f)), new Vector3(to, high - 0.05f, side * (front + 0.3f)), new Vector3(to, high + rise, 0f), new Vector3(from, high + rise, 0f));
            }
        }
        int ribs = Mathf.RoundToInt(wide / 1.3f);
        for (int i = 0; i <= ribs; i++) kit.Paint(kit.Vary(wall * 0.82f, 0.08f)).Panel(new Vector3(Mathf.Lerp(-half + 0.1f, half - 0.1f, i / (float)ribs), high * 0.5f, front + 0.03f), Vector3.forward, 0.16f, high);
        for (int i = 0; i < doors; i++) Shutter(kit, new Vector3(((i + 0.5f) / doors - 0.5f) * wide, 0f, front + 0.05f), Mathf.Min(3.2f, wide / doors * 0.7f), high * 0.66f, FADED_RED, i == openDoor ? 0.75f : 0f);
    }

    /// <summary>Upright, on a concrete ring, with a stair around it. Torn ones are open at the top and streaked with soot.</summary>
    public static void StorageTank(MeshKit kit, float radius, float high, Color color, bool isTorn)
    {
        const int SIDES = 14;
        kit.Paint(CREAM * 0.8f).Lathe(Vector3.zero, Vector3.zero, Vector3.one, SIDES, false, new Vector2(radius + 0.5f, 0f), new Vector2(radius + 0.4f, 0.35f));
        if (isTorn)
        {
            kit.Paint(color * 0.6f).Lathe(Vector3.zero, Vector3.zero, Vector3.one, SIDES, false, new Vector2(radius, 0f), new Vector2(radius, high * 0.45f), new Vector2(radius * 0.97f, high * 0.8f));
            kit.Paint(SOOT * 0.7f).Spot(Vector3.up * (high * 0.8f + 0.03f), radius * 0.9f);
            for (int i = 0; i < SIDES; i++)
            {
                float angle = (i + 0.5f) * 2f * Mathf.PI / SIDES, next = (i + 1.5f) * 2f * Mathf.PI / SIDES, tall = kit.Range(0.02f, 0.3f) * high;
                Vector3 a = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * (radius * 0.97f), b = new Vector3(Mathf.Cos(next), 0f, Mathf.Sin(next)) * (radius * 0.97f), up = Vector3.up * (high * 0.8f);
                Vector3 tip = Vector3.Lerp(a, b, kit.Range(0.2f, 0.8f)) * kit.Range(0.85f, 1.12f) + up + Vector3.up * tall;
                kit.Paint(kit.Vary(SOOT * 1.5f, 0.2f)).Patch(a, a + up, b + up, tip).Patch(-a, a + up, b + up, tip);
            }
        }
        else
        {
            kit.Paint(color).Lathe(Vector3.zero, Vector3.zero, Vector3.one, SIDES, false, new Vector2(radius, 0f), new Vector2(radius, high * 0.33f), new Vector2(radius, high * 0.66f), new Vector2(radius, high), new Vector2(radius * 0.12f, high + radius * 0.2f));
            kit.Paint(STEEL * 0.8f).Lathe(new Vector3(0f, high, 0f), Vector3.zero, Vector3.one, SIDES, false, new Vector2(radius + 0.08f, -0.12f), new Vector2(radius + 0.08f, 0.05f));
        }
        int stairs = Mathf.RoundToInt(high * 1.6f);
        for (int i = 0; i < stairs; i++)
        {
            float share = i / (float)stairs, angle = Mathf.Lerp(0.5f, 2.7f, share);
            var way = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            kit.Paint(STEEL * 0.55f).Slab(way * (radius + 0.4f) + Vector3.up * (high * (isTorn ? 0.75f : 0.95f) * share + 0.3f), new Vector3(0.8f, 0.1f, 0.5f), new Vector3(0f, -angle * Mathf.Rad2Deg, 0f));
        }
        for (int i = 0; i < 3; i++)
        {
            float angle = kit.Range(0f, 6.28f);
            var way = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            kit.Paint(isTorn ? SOOT : Color.Lerp(color, RUST, 0.6f) * 0.8f).Panel(way * (radius + 0.04f) + Vector3.up * high * 0.5f, way, 0.35f, high * kit.Range(0.25f, 0.55f));
        }
    }

    public static void Chimney(MeshKit kit, float radius, float high, Color color)
    {
        kit.Paint(color).Lathe(Vector3.zero, Vector3.zero, Vector3.one, 9, false, new Vector2(radius, 0f), new Vector2(radius * 0.86f, high * 0.55f), new Vector2(radius * 0.72f, high));
        kit.Paint(color * 0.55f).Lathe(new Vector3(0f, high * 0.86f, 0f), Vector3.zero, Vector3.one, 9, false, new Vector2(radius * 0.82f, 0f), new Vector2(radius * 0.8f, high * 0.07f));
        kit.Paint(DARK).Panel(new Vector3(0f, high + 0.02f, 0f), Vector3.up, radius * 0.9f, radius * 0.9f);
    }

    /// <summary>A guard's or clerk's booth with windows on three sides.</summary>
    public static void Booth(MeshKit kit, Color wall, float glow, bool isBroken = false)
    {
        kit.Paint(wall).Slab(0f, 1.25f, 0f, 2.6f, 2.5f, 2.2f);
        kit.Paint(wall * 0.6f).Slab(new Vector3(0f, 2.6f, 0.15f), new Vector3(3.2f, 0.18f, 3f), new Vector3(isBroken ? 8f : 3f, 0f, 0f));
        Panes(kit, new Vector3(0f, 1.6f, 1.1f), Vector3.forward, 2f, 0.95f, 3, glow);
        for (int side = -1; side <= 1; side += 2) Panes(kit, new Vector3(side * 1.3f, 1.6f, 0f), Vector3.right * side, 1.5f, 0.95f, 2, glow);
        if (isBroken) kit.Paint(PLANK).Panel(new Vector3(0.1f, 1.6f, 1.2f), Vector3.forward, 2.5f, 0.22f, 12f);
    }

    /// <summary>Pipes on frames, 25 meters along Z, so they run on from piece to piece.</summary>
    public static void PipeRack(MeshKit kit, float x, float ground, float high, Color[] pipes, float length)
    {
        kit.At(Vector3.zero);
        for (int i = 0; i < 4; i++)
        {
            float z = (i + 0.5f) * length / 4f - length * 0.5f;
            for (int side = -1; side <= 1; side += 2) kit.Paint(STEEL * 0.6f).Slab(x + side * 0.95f, (ground + high) * 0.5f, z, 0.18f, high - ground, 0.18f);
            kit.Paint(STEEL * 0.55f).Slab(x, high, z, 2.3f, 0.18f, 0.22f).Slab(x, high - 1.1f, z, 2.1f, 0.14f, 0.16f);
        }
        for (int i = 0; i < pipes.Length; i++)
        {
            float at = x + (i % 3 - 1) * 0.62f, y = i < 3 ? high + 0.32f : high - 0.8f;
            kit.Paint(pipes[i]).Bone(new Vector3(at, y, -length * 0.5f), new Vector3(at, y, length * 0.5f), 0.23f, 0.23f, 6);
        }
    }

    /// <summary>A lattice tower whose wires meet at the seams of the pieces.</summary>
    public static void Pylon(MeshKit kit, float x, float ground, float high, float length)
    {
        kit.At(new Vector3(x, ground, 0f));
        Color steel = STEEL * 0.75f;
        for (int a = -1; a <= 1; a += 2)
        {
            for (int b = -1; b <= 1; b += 2) kit.Paint(steel).Bone(new Vector3(a * 1.3f, 0f, b * 1.3f), new Vector3(a * 0.25f, high, b * 0.25f), 0.09f, 0.06f, 3);
            for (int level = 0; level < 3; level++)
            {
                float low = high * level * 0.27f, top = high * (level + 1) * 0.27f, lowX = Mathf.Lerp(1.3f, 0.25f, low / high), topX = Mathf.Lerp(1.3f, 0.25f, top / high);
                kit.Bone(new Vector3(-lowX, low, a * lowX), new Vector3(topX, top, a * topX), 0.045f, 0.045f, 3).Bone(new Vector3(a * lowX, low, -lowX), new Vector3(a * topX, top, topX), 0.045f, 0.045f, 3);
            }
        }
        foreach (float y in new[] { 0.78f, 0.95f })
        {
            float reach = y < 0.9f ? 2.4f : 1.7f;
            kit.Paint(steel).Slab(0f, high * y, 0f, reach * 2f, 0.14f, 0.2f);
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 top = new Vector3(side * reach, high * y - 0.3f, 0f), sag = Vector3.down * 0.8f;
                kit.Paint(DARK * 1.5f, NO_SHADOW).Bone(top, top + sag + Vector3.forward * length * 0.5f, 0.03f, 0.03f, 3).Bone(top, top + sag + Vector3.back * length * 0.5f, 0.03f, 0.03f, 3);
            }
        }
        kit.At(Vector3.zero);
    }

    /// <summary>Steel posts with a rail and a few crossed wires for the mesh. Cut bays hang open.</summary>
    public static void ChainFence(MeshKit kit, float x, float from, float to, float ground, float cut = 0.1f)
    {
        const float SPAN = 3.125f, HIGH = 2.1f;
        kit.At(Vector3.zero);
        int bays = Mathf.RoundToInt((to - from) / SPAN);
        for (int i = 0; i < bays; i++)
        {
            float z = from + i * SPAN, next = z + SPAN;
            kit.Paint(STEEL * 0.8f).Slab(new Vector3(x, ground + HIGH * 0.5f, z), new Vector3(0.1f, HIGH, 0.1f), new Vector3(0f, 0f, kit.Range(-2f, 2f)));
            if (kit.Range(0f, 1f) < cut)
            {
                kit.Paint(STEEL * 0.7f).Bone(new Vector3(x, ground + HIGH, z), new Vector3(x + 0.3f, ground + 0.4f, z + SPAN * 0.6f), 0.035f, 0.035f, 3);
                continue;
            }
            kit.Paint(STEEL * 0.85f).Bone(new Vector3(x, ground + HIGH, z), new Vector3(x, ground + HIGH, next), 0.04f, 0.04f, 3);
            kit.Paint(STEEL * 0.6f, NO_SHADOW);
            for (int wire = 0; wire < 2; wire++)
            {
                float a = z + wire * SPAN * 0.5f, b = a + SPAN * 0.5f;
                kit.Bone(new Vector3(x, ground + 0.1f, a), new Vector3(x, ground + HIGH, b), 0.016f, 0.016f, 3).Bone(new Vector3(x, ground + HIGH, a), new Vector3(x, ground + 0.1f, b), 0.016f, 0.016f, 3);
            }
        }
    }

    /// <summary>Rails and sleepers along Z, the whole length of a piece.</summary>
    public static void Track(MeshKit kit, float x, float ground, float length)
    {
        kit.At(Vector3.zero);
        const int SLEEPERS = 25;
        for (int i = 0; i < SLEEPERS; i++) kit.Paint(kit.Vary(WOOD * 0.7f, 0.2f)).Panel(new Vector3(x, ground + 0.04f, (i + 0.5f) * length / SLEEPERS - length * 0.5f), Vector3.up, 2.5f, 0.34f);
        for (int side = -1; side <= 1; side += 2) kit.Paint(new Color(0.34f, 0.3f, 0.28f)).Slab(x + side * 0.72f, ground + 0.12f, 0f, 0.12f, 0.16f, length);
    }

    /// <summary>A board on two posts, for whoever comes up the road. Put it up with the board facing -Z.</summary>
    public static void Sign(MeshKit kit, string text, float wide, float high, float foot, Color board, Color ink, float letters, float missing = 0f)
    {
        for (int i = -1; i <= 1; i += 2) kit.Paint(STEEL * 0.65f).Slab(i * wide * 0.36f, (foot + high) * 0.5f, 0.16f, 0.16f, foot + high, 0.16f);
        kit.Paint(board).Slab(0f, foot + high * 0.5f, 0f, wide, high, 0.14f);
        if (text != null) Text(kit, text, new Vector3(0f, foot + high * 0.5f, -0.08f), Vector3.back, letters, ink, missing);
    }

    public static void Sandbags(MeshKit kit, float wide, int rows)
    {
        for (int row = 0; row < rows; row++)
        {
            int count = Mathf.RoundToInt(wide / 0.62f) - row % 2;
            for (int i = 0; i < count; i++) kit.Paint(kit.Vary(new Color(0.44f, 0.38f, 0.28f), 0.12f)).Brick(new Vector3((i - (count - 1) * 0.5f) * 0.62f, 0.14f + row * 0.25f, kit.Range(-0.04f, 0.04f)), new Vector3(0.62f, 0.28f, 0.38f), 0.08f, new Vector3(0f, kit.Range(-6f, 6f), 0f));
        }
    }

    /// <summary>Poles and planks in two or three levels, along X.</summary>
    public static void Scaffold(MeshKit kit, int bays, int levels)
    {
        const float BAY = 2.6f, LEVEL = 2f, DEEP = 1.2f;
        float half = bays * BAY * 0.5f;
        for (int i = 0; i <= bays; i++)
        {
            for (int side = 0; side <= 1; side++) kit.Paint(STEEL * 0.85f).Bone(new Vector3(-half + i * BAY, 0f, side * DEEP), new Vector3(-half + i * BAY, levels * LEVEL + 0.8f, side * DEEP), 0.05f, 0.05f, 4);
        }
        for (int level = 1; level <= levels; level++)
        {
            for (int i = 0; i < bays; i++)
            {
                if (kit.Range(0f, 1f) < 0.15f) continue;
                kit.Paint(kit.Vary(PLANK * 0.9f, 0.15f)).Slab(new Vector3(-half + (i + 0.5f) * BAY, level * LEVEL, DEEP * 0.5f), new Vector3(BAY, 0.1f, DEEP), new Vector3(0f, 0f, kit.Range(-2f, 2f)));
                kit.Paint(STEEL * 0.7f).Bone(new Vector3(-half + i * BAY, (level - 1) * LEVEL, DEEP), new Vector3(-half + (i + 1) * BAY, level * LEVEL, DEEP), 0.035f, 0.035f, 3);
            }
            kit.Paint(STEEL * 0.8f).Bone(new Vector3(-half, level * LEVEL + 0.75f, DEEP), new Vector3(half, level * LEVEL + 0.75f, DEEP), 0.035f, 0.035f, 3);
        }
    }

    /// <summary>A helmet that somebody put on a pole, as a warning.</summary>
    public static void HelmetPole(MeshKit kit, float high, Color helmet)
    {
        kit.Paint(WOOD).Bone(Vector3.zero, new Vector3(kit.Range(-0.12f, 0.12f), high, 0f), 0.07f, 0.05f, 4);
        Helmet(kit, new Vector3(0f, high, 0f), helmet);
        kit.Paint(FADED_RED * 0.9f).Panel(new Vector3(0.24f, high - 0.45f, 0.02f), Vector3.back, 0.5f, 0.35f, 8f);
    }

    public static void Helmet(MeshKit kit, Vector3 at, Color color)
    {
        kit.Paint(color).Lathe(at, new Vector3(kit.Range(-12f, 12f), 0f, kit.Range(-12f, 12f)), Vector3.one, 7, false, new Vector2(0.3f, 0f), new Vector2(0.24f, 0.05f), new Vector2(0.2f, 0.19f), new Vector2(0.08f, 0.26f));
    }

    public static void Drum(MeshKit kit, Vector3 at, Color color, bool isDown = false)
    {
        kit.Paint(color).Lathe(at + Vector3.up * (isDown ? 0.32f : 0f), isDown ? new Vector3(90f, kit.Range(0f, 180f), 0f) : Vector3.zero, Vector3.one, 8, false, new Vector2(0.32f, 0f), new Vector2(0.32f, 0.45f), new Vector2(0.32f, 0.92f));
    }
    #endregion

    // Transport
    #region
    /// <summary>A shipping container, long side along X. 0 closed, 1 burst open at one end.</summary>
    public static void Container(MeshKit kit, Vector3 at, Color color, int state = 0, float yaw = 0f, float length = 6.1f)
    {
        const float HIGH = 2.6f, DEEP = 2.44f;
        Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
        Vector3 On(float x, float y, float z) => at + turn * new Vector3(x, y, z);
        kit.Paint(color).Slab(On(0f, HIGH * 0.5f, 0f), new Vector3(length, HIGH, DEEP), new Vector3(0f, yaw, 0f));
        int ribs = Mathf.RoundToInt(length / 0.75f);
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 normal = turn * Vector3.forward * side;
            for (int i = 0; i < ribs; i++) kit.Paint(kit.Vary(color * 0.78f, 0.06f)).Panel(On((i + 0.5f) * length / ribs - length * 0.5f, HIGH * 0.5f, side * (DEEP * 0.5f + 0.02f)), normal, 0.28f, HIGH * 0.86f);
            if (kit.Range(0f, 1f) < 0.5f) kit.Paint(RUST).Panel(On(kit.Range(-length * 0.35f, length * 0.35f), kit.Range(0.5f, 1.4f), side * (DEEP * 0.5f + 0.04f)), normal, kit.Range(0.6f, 1.3f), kit.Range(0.5f, 0.9f));
            // Doors with their bars.
            Vector3 end = turn * Vector3.right * side;
            kit.Paint(state == 1 && side < 0 ? DARK : color * 0.88f).Panel(On(side * (length * 0.5f + 0.02f), HIGH * 0.5f, 0f), end, DEEP * 0.92f, HIGH * 0.9f);
            if (state == 1 && side < 0) continue;
            for (int bar = -1; bar <= 1; bar += 2) kit.Paint(STEEL * 0.9f).Panel(On(side * (length * 0.5f + 0.05f), HIGH * 0.5f, bar * 0.35f), end, 0.07f, HIGH * 0.86f);
        }
        if (state != 1) return;
        for (int bar = -1; bar <= 1; bar += 2) kit.Paint(color * 0.85f).Slab(On(-length * 0.5f - 0.45f, HIGH * 0.5f, bar * (DEEP * 0.5f + 0.25f)), new Vector3(1.1f, HIGH * 0.9f, 0.08f), new Vector3(0f, yaw + bar * 32f, 0f));
        for (int i = 0; i < 4; i++) kit.Paint(kit.Vary(PLANK, 0.18f)).Slab(On(-length * 0.5f - kit.Range(0.3f, 2f), 0.28f, kit.Range(-1f, 1f)), Vector3.one * kit.Range(0.45f, 0.65f), new Vector3(0f, kit.Range(0f, 90f), 0f));
    }

    private static void Bogie(MeshKit kit, float x)
    {
        for (int wheel = -1; wheel <= 1; wheel += 2) kit.Paint(DARK * 2f).Lathe(new Vector3(x + wheel * 0.75f, 0.45f, 0f), new Vector3(90f, 0f, 0f), Vector3.one, 8, false, new Vector2(0.43f, -0.8f), new Vector2(0.43f, 0.8f));
        kit.Paint(STEEL * 0.4f).Slab(x, 0.65f, 0f, 2.1f, 0.35f, 1.9f);
    }

    /// <summary>A railway tank wagon along X, wheels on the rails at 0.</summary>
    public static void TankWagon(MeshKit kit, Color color)
    {
        kit.Paint(color).Lathe(new Vector3(0f, 2.15f, 0f), new Vector3(0f, 0f, 90f), Vector3.one, 10, false, new Vector2(0.75f, -4.7f), new Vector2(1.2f, -4.35f), new Vector2(1.2f, 0f), new Vector2(1.2f, 4.35f), new Vector2(0.75f, 4.7f));
        kit.Paint(color * 0.6f).Slab(0f, 0.95f, 0f, 9.8f, 0.24f, 2f).Slab(0f, 3.4f, 0f, 1f, 0.35f, 0.9f);
        foreach (float x in new[] { -2.6f, 2.6f }) kit.Paint(color * 0.72f).Lathe(new Vector3(x, 2.15f, 0f), new Vector3(0f, 0f, 90f), Vector3.one, 10, false, new Vector2(1.24f, -0.09f), new Vector2(1.24f, 0.09f));
        for (int i = 0; i < 6; i++) kit.Paint(STEEL * 0.7f).Slab(1f, 1.1f + i * 0.42f, 1.32f - (i > 3 ? (i - 3) * 0.18f : 0f), 0.5f, 0.06f, 0.06f);
        Bogie(kit, -3.4f);
        Bogie(kit, 3.4f);
    }

    /// <summary>A railway goods wagon along X.</summary>
    public static void Boxcar(MeshKit kit, Color color, bool isOpen)
    {
        const float LONG = 9.4f, HIGH = 2.7f, DEEP = 2.5f;
        kit.Paint(color).Slab(0f, 0.95f + HIGH * 0.5f, 0f, LONG, HIGH, DEEP);
        kit.Paint(color * 0.55f).Brick(new Vector3(0f, 0.95f + HIGH + 0.12f, 0f), new Vector3(LONG + 0.2f, 0.26f, DEEP + 0.2f), 0.1f);
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 normal = Vector3.forward * side;
            for (int i = 0; i < 9; i++) kit.Paint(kit.Vary(color * 0.82f, 0.08f)).Panel(new Vector3(-LONG * 0.5f + (i + 0.5f) * LONG / 9f, 0.95f + HIGH * 0.5f, side * (DEEP * 0.5f + 0.02f)), normal, 0.13f, HIGH);
            kit.Paint(isOpen ? DARK : color * 0.7f).Panel(new Vector3(0f, 0.95f + HIGH * 0.48f, side * (DEEP * 0.5f + 0.05f)), normal, 2.1f, HIGH * 0.88f);
            if (isOpen) kit.Paint(color * 0.75f).Slab(new Vector3(2.1f, 0.95f + HIGH * 0.48f, side * (DEEP * 0.5f + 0.14f)), new Vector3(2.1f, HIGH * 0.88f, 0.1f));
        }
        Bogie(kit, -3.2f);
        Bogie(kit, 3.2f);
    }

    /// <summary>The tank of a fuel truck. Like Trailer, its coupling is at 0 and it reaches backward.</summary>
    public static void TankTrailer(MeshKit kit, Color color, Color stripe, float length, bool isTorn)
    {
        float middle = -length * 0.5f, half = length * 0.5f;
        kit.Paint(color).Lathe(new Vector3(0f, 2.3f, middle), new Vector3(90f, 0f, 0f), new Vector3(1.1f, 1f, 0.95f), 10, false, new Vector2(0.8f, -half), new Vector2(1.2f, -half + 0.35f), new Vector2(1.2f, half - 0.35f), new Vector2(0.8f, half));
        kit.Paint(STEEL * 0.4f).Slab(0f, 1.05f, middle, 1.7f, 0.25f, length * 0.96f);
        kit.Paint(STEEL * 0.7f).Slab(0f, 3.5f, middle, 0.6f, 0.12f, length * 0.7f);
        for (int i = 0; i < 3; i++) kit.Paint(STEEL * 0.6f).Slab(0f, 3.6f, middle + (i - 1) * length * 0.25f, 0.55f, 0.2f, 0.55f);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(stripe).Panel(new Vector3(side * 1.34f, 2.3f, middle), Vector3.right * side, length * 0.82f, 0.42f);
            if (isTorn) kit.Paint(DARK).Patch(new Vector3(side, 0.3f, 0f), new Vector3(side * 1.36f, 1.9f, middle - 1.5f), new Vector3(side * 1.36f, 2.7f, middle - 0.7f), new Vector3(side * 1.34f, 2.9f, middle + 0.9f), new Vector3(side * 1.36f, 2f, middle + 0.6f));
            Wheel(kit, side * 1.05f, -length + 0.9f, 0.52f);
            Wheel(kit, side * 1.05f, -length + 2.1f, 0.52f);
        }
    }

    public static void Forklift(MeshKit kit, Color color, float lift)
    {
        kit.Paint(color).Brick(new Vector3(0f, 0.75f, -0.3f), new Vector3(1.2f, 0.8f, 1.9f), 0.1f);
        kit.Paint(DARK * 2f).Slab(0f, 1.3f, -0.35f, 0.6f, 0.4f, 0.6f);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(STEEL * 0.5f).Slab(side * 0.5f, 1.7f, -0.9f, 0.08f, 1.2f, 0.08f).Slab(side * 0.5f, 1.7f, 0.4f, 0.08f, 1.2f, 0.08f);
            kit.Paint(STEEL * 0.65f).Slab(side * 0.35f, 1.5f, 0.85f, 0.12f, 2.9f, 0.12f).Slab(side * 0.3f, lift, 1.45f, 0.14f, 0.07f, 1.2f);
            foreach (float z in new[] { -0.9f, 0.4f }) kit.Paint(TIRE).Lathe(new Vector3(side * 0.55f, 0.32f, z), new Vector3(0f, 0f, 90f), Vector3.one, 7, false, new Vector2(0.32f, -0.12f), new Vector2(0.32f, 0.12f));
        }
        kit.Paint(color * 0.8f).Slab(0f, 2.33f, -0.25f, 1.15f, 0.08f, 1.5f);
    }

    /// <summary>A big yard machine on wheels, its arm raised along +Z.</summary>
    public static void ReachStacker(MeshKit kit, Color color)
    {
        kit.Paint(color).Brick(new Vector3(0f, 1.5f, -0.6f), new Vector3(2.6f, 1.2f, 5.4f), 0.16f);
        kit.Paint(GLASS).Brick(new Vector3(0f, 2.8f, -0.4f), new Vector3(1.4f, 1.4f, 1.5f), 0.1f, default, 0.85f, 0.85f);
        for (int side = -1; side <= 1; side += 2) foreach (float z in new[] { -2.4f, 1.4f }) Wheel(kit, side * 1.25f, z, 0.8f);
        kit.Paint(color * 0.8f).Slab(new Vector3(0f, 4.4f, 1.4f), new Vector3(0.6f, 0.7f, 7f), new Vector3(-32f, 0f, 0f));
        kit.Paint(STEEL * 0.5f).Slab(0f, 5.7f, 4.4f, 0.5f, 1f, 0.5f).Slab(0f, 5.2f, 4.4f, 5.6f, 0.35f, 0.6f);
    }

    /// <summary>A crawler crane with a magnet, its boom along +X.</summary>
    public static void MagnetCrane(MeshKit kit, Color color, float boom, float drop)
    {
        for (int side = -1; side <= 1; side += 2) kit.Paint(DARK * 2f).Brick(new Vector3(0f, 0.5f, side * 1.2f), new Vector3(4.2f, 1f, 0.75f), 0.25f);
        kit.Paint(color).Brick(new Vector3(-0.5f, 2.1f, 0f), new Vector3(4f, 1.8f, 2.6f), 0.18f);
        kit.Paint(GLASS).Slab(1.2f, 2.5f, 0.85f, 1f, 1.3f, 1f);
        Vector3 foot = new Vector3(1.2f, 2.4f, -0.3f), tip = new Vector3(1.2f + boom * 0.75f, 2.4f + boom * 0.66f, -0.3f);
        for (int side = -1; side <= 1; side += 2) kit.Paint(color * 0.75f).Bone(foot + Vector3.forward * (side * 0.45f), tip + Vector3.forward * (side * 0.2f), 0.1f, 0.07f, 4);
        for (int i = 1; i < 7; i++)
        {
            Vector3 a = Vector3.Lerp(foot, tip, i / 7f), b = Vector3.Lerp(foot, tip, (i + 0.8f) / 7f);
            kit.Paint(color * 0.65f).Bone(a + Vector3.back * 0.4f, b + Vector3.forward * 0.35f, 0.04f, 0.04f, 3);
        }
        kit.Paint(DARK * 1.5f).Bone(tip, tip + Vector3.down * drop, 0.05f, 0.05f, 3);
        kit.Paint(STEEL * 0.5f).Lathe(tip + Vector3.down * (drop + 0.5f), Vector3.zero, Vector3.one, 9, false, new Vector2(0.95f, 0f), new Vector2(0.95f, 0.3f), new Vector2(0.35f, 0.55f));
    }

    /// <summary>A truck with a mixing drum, front toward +Z.</summary>
    public static void MixerTruck(MeshKit kit, Color cab, Color drum)
    {
        kit.At(kit.ToWorld(new Vector3(0f, 0f, 1.4f)), Quaternion.LookRotation(kit.ToWorldDirection(Vector3.forward)).eulerAngles);
        TruckCab(kit, cab);
        kit.Paint(drum).Lathe(new Vector3(0f, 2.75f, -2.9f), new Vector3(72f, 0f, 0f), Vector3.one, 9, false, new Vector2(0.55f, -2.3f), new Vector2(1.35f, -0.9f), new Vector2(1.35f, 0.5f), new Vector2(0.8f, 1.7f));
        kit.Paint(drum * 0.7f).Lathe(new Vector3(0f, 2.75f, -2.9f), new Vector3(72f, 0f, 0f), Vector3.one, 9, false, new Vector2(1.39f, -0.3f), new Vector2(1.39f, 0f));
    }

    /// <summary>A car after the press.</summary>
    public static void CrushedCar(MeshKit kit, Vector3 at, Color color, float yaw)
    {
        Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
        kit.Paint(color).Brick(at + Vector3.up * 0.32f, new Vector3(1.9f, 0.62f, 4f), 0.12f, new Vector3(kit.Range(-3f, 3f), yaw, kit.Range(-3f, 3f)), kit.Range(0.85f, 1f), kit.Range(0.88f, 1f), new Vector2(kit.Range(-0.12f, 0.12f), 0f));
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(DARK).Panel(at + turn * new Vector3(side * 0.97f, 0.42f, kit.Range(-0.3f, 0.3f)), turn * Vector3.right * side, 1.9f, 0.16f);
            kit.Paint(STEEL * 0.6f).Panel(at + turn * new Vector3(0f, 0.24f, side * 2.03f), turn * Vector3.forward * side, 1.6f, 0.14f);
        }
    }
    #endregion

    // Heaps and leftovers
    #region
    public static void Heap(MeshKit kit, Vector3 at, float radius, float high, Color color, float glow = 0f)
    {
        // Rings of loose corners, so it lies there like something tipped out, not like a tent.
        const int SIDES = 11;
        float[] reach = { 1f, 0.84f, 0.6f, 0.34f }, level = { -0.05f, 0.3f, 0.68f, 0.92f };
        var rings = new Vector3[reach.Length, SIDES];
        for (int ring = 0; ring < reach.Length; ring++)
        {
            for (int i = 0; i < SIDES; i++)
            {
                float angle = (i + kit.Range(-0.25f, 0.25f)) * 2f * Mathf.PI / SIDES, away = radius * reach[ring] * kit.Range(0.84f, 1.14f);
                rings[ring, i] = at + new Vector3(Mathf.Cos(angle) * away, high * level[ring] * (ring == 0 ? 1f : kit.Range(0.82f, 1.12f)), Mathf.Sin(angle) * away);
            }
        }
        Vector3 top = at + new Vector3(kit.Range(-0.2f, 0.2f) * radius, high, kit.Range(-0.2f, 0.2f) * radius);
        for (int i = 0; i < SIDES; i++)
        {
            int next = (i + 1) % SIDES;
            for (int ring = 0; ring < reach.Length - 1; ring++)
            {
                Vector3 facing = rings[ring, i] - at + Vector3.up * radius;
                kit.Paint(kit.Vary(color, 0.13f)).Patch(facing, rings[ring, i], rings[ring, next], rings[ring + 1, next]);
                kit.Paint(kit.Vary(color, 0.13f)).Patch(facing, rings[ring, i], rings[ring + 1, next], rings[ring + 1, i]);
            }
            kit.Paint(kit.Vary(color, 0.1f)).Patch(Vector3.up, rings[reach.Length - 1, i], rings[reach.Length - 1, next], top);
        }
        for (int i = 0; i < 7; i++)
        {
            float angle = kit.Range(0f, 6.28f), size = kit.Range(0.25f, 0.6f);
            kit.Paint(kit.Vary(color * 1.12f, 0.15f)).Slab(at + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * (radius * kit.Range(0.85f, 1.15f)) + Vector3.up * size * 0.3f, new Vector3(size, size * 0.7f, size * 0.8f), new Vector3(kit.Range(-20f, 20f), kit.Range(0f, 90f), kit.Range(-20f, 20f)));
        }
        if (glow <= 0f) return;
        for (int i = 0; i < 5; i++)
        {
            float angle = kit.Range(0f, 6.28f), share = kit.Range(0.25f, 0.6f);
            var way = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            kit.Paint(HOT * 0.5f, glow).Panel(at + way * (radius * (1f - share) * 0.92f) + Vector3.up * (high * share * 0.95f), (way * high + Vector3.up * radius).normalized, 0.5f, 0.3f, kit.Range(0f, 90f));
        }
    }

    /// <summary>Concrete pipes stacked as a pyramid, along X.</summary>
    public static void PipeStack(MeshKit kit, float radius, float length, Color color)
    {
        for (int row = 0; row < 2; row++)
        {
            for (int i = 0; i < 3 - row; i++)
            {
                var at = new Vector3(kit.Range(-0.15f, 0.15f), radius + row * radius * 1.74f, (i - (2 - row) * 0.5f) * radius * 2.02f);
                kit.Paint(kit.Vary(color, 0.07f)).Lathe(at, new Vector3(0f, 0f, 90f), Vector3.one, 9, false, new Vector2(radius, -length * 0.5f), new Vector2(radius, length * 0.5f));
                for (int end = -1; end <= 1; end += 2) kit.Paint(DARK).Lathe(at + Vector3.right * (end * (length * 0.5f + 0.01f)), new Vector3(0f, 0f, 90f), Vector3.one, 9, false, new Vector2(radius * 0.74f, -0.005f), new Vector2(radius * 0.74f, 0.005f));
            }
        }
    }

    /// <summary>Bent steel bars standing out of new concrete.</summary>
    public static void Rebar(MeshKit kit, Vector3 at, float wide, float deep, float high, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 foot = at + new Vector3(kit.Range(-0.5f, 0.5f) * wide, 0f, kit.Range(-0.5f, 0.5f) * deep);
            kit.Paint(kit.Vary(RUST * 1.2f, 0.15f)).Bone(foot, foot + new Vector3(kit.Range(-0.2f, 0.2f), high * kit.Range(0.7f, 1.1f), kit.Range(-0.2f, 0.2f)), 0.035f, 0.035f, 3);
        }
    }
    #endregion
}
