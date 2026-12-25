using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// The two gates that are shot to pieces: the outpost the riflemen come from, and the ammo cache. Both show what they give
/// from the start, and more of it as they break. The paint is its own mesh, because only that flashes. What carries the
/// icon holds to the end. Trim is the rest.
/// </summary>
public static partial class GateArt
{
    private static readonly Color SAND = new Color(0.63f, 0.55f, 0.39f), BARE = new Color(0.52f, 0.38f, 0.24f), OLIVE = new Color(0.33f, 0.39f, 0.2f), CANVAS = new Color(0.56f, 0.4f, 0.26f);
    private static readonly Color COPPER = new Color(0.72f, 0.37f, 0.2f), LAMP = new Color(1f, 0.74f, 0.36f);
    private static readonly string[] STAGES = { "Intact", "Damaged", "Wrecked" };

    private static void Barricades(StringBuilder log, Material material)
    {
        Barricade(log, material, "Gate_AddSurvivors", "Outpost", Outpost, new Vector3(-0.06f, 1.57f, -0.36f), 1.38f, new Vector3(0.78f, 2.06f, -0.36f));
        Barricade(log, material, "Gate_AddDamage", "Cache", Cache, new Vector3(-0.1f, 1.27f, -0.42f), 1.3f, new Vector3(0.76f, 1.84f, -0.42f));
    }

    private static void Barricade(StringBuilder log, Material material, string prefab, string name, System.Action<int, MeshKit, MeshKit> build, Vector3 icon, float iconSize, Vector3 plus)
    {
        var paints = new Mesh[STAGES.Length];
        var trims = new Mesh[STAGES.Length];
        for (int stage = 0; stage < STAGES.Length; stage++)
        {
            MeshKit paint = Kit(800 + stage), trim = Kit(810 + stage);
            build(stage, paint, trim);
            paints[stage] = Save(log, $"{name}{stage}_Paint", paint, default, true);
            trims[stage] = Save(log, $"{name}{stage}_Trim", trim, default, true);
        }
        Edit(prefab, root =>
        {
            Transform visual = root.transform.Find("Visual");
            var trimViews = new Renderer[STAGES.Length];
            for (int stage = 0; stage < STAGES.Length; stage++)
            {
                Transform part = Part(visual, STAGES[stage], paints[stage], material);
                trimViews[stage] = Part(part, "Trim", trims[stage], material).GetComponent<Renderer>();
            }
            AlsoLocked(root, trimViews);
            Transform sign = Find(root.transform, "Icon"), sum = Find(root.transform, "Plus");
            sign.localPosition = icon;
            sign.localScale = Vector3.one * iconSize;
            sum.localPosition = plus;
        });
    }

    // The dark board behind an icon, with a painted frame.
    private static void Board(MeshKit paint, MeshKit trim, Vector3 center, float wide, float high, Color color, float rim)
    {
        trim.Paint(BLACK).Box(center, new Vector3(wide, high, 0.1f), 0.02f);
        for (int side = -1; side <= 1; side += 2)
        {
            paint.Paint(color).Box(center + new Vector3(side * (wide + rim) * 0.5f, 0f, -0.03f), new Vector3(rim, high + rim * 2f, 0.18f), 0.03f, new Vector3(0f, 0f, side * 0.6f));
            paint.Paint(color * 0.93f).Box(center + new Vector3(0f, side * (high + rim) * 0.5f, -0.03f), new Vector3(wide, rim, 0.18f), 0.03f);
            Chips(paint, color.b > color.g ? STEEL : BARE, center + new Vector3(0f, side * (high + rim) * 0.5f, -0.123f), wide * 0.9f, rim, 3);
        }
    }

    // Outpost
    #region
    private static void Outpost(int stage, MeshKit paint, MeshKit trim)
    {
        Board(paint, trim, new Vector3(0.05f, 1.57f, -0.24f), 1.84f, 1.4f, LEAF, 0.13f);
        for (int side = -1; side <= 1; side += 2) trim.Paint(WOOD).Box(new Vector3(0.05f + side * 0.98f, 1.2f, -0.02f), new Vector3(0.18f, 2.4f, 0.22f), 0.03f);

        // Left: a plank wall with gear on it. A snapped plank shows bare wood.
        void Plank(float left, float right, float y, float shade, bool isBroken = false, float roll = 0f)
        {
            var middle = new Vector3((left + right) * 0.5f, y, -0.16f);
            paint.Paint(LEAF * shade).Box(middle, new Vector3(right - left, 0.36f, 0.12f), 0.025f, new Vector3(0f, 0f, roll));
            Chips(paint, BARE, middle + Vector3.back * 0.063f, (right - left) * 0.85f, 0.36f, 4);
            if (!isBroken) return;
            for (int i = -1; i <= 1; i += 2) trim.Paint(BARE).Bone(new Vector3(left + 0.1f, y + i * 0.09f, -0.16f), new Vector3(left - 0.24f - i * 0.07f, y + i * 0.11f, -0.18f), 0.09f, 0.015f, 4);
        }
        float[] shades = { 0.8f, 1f, 0.88f, 0.96f };
        int planks = stage == 0 ? 4 : stage == 1 ? 3 : 1;
        for (int i = 0; i < planks; i++)
        {
            bool isBroken = stage == 2 || stage == 1 && i == 2;
            Plank(isBroken ? -1.55f : -2.1f - i % 2 * 0.06f, -1.02f, 0.92f + i * 0.4f, shades[i], isBroken);
        }
        trim.Paint(WOOD).Box(new Vector3(-1.92f, stage == 2 ? 0.65f : 1.25f, 0f), new Vector3(0.22f, stage == 2 ? 1.3f : 2.5f, 0.24f), 0.03f, new Vector3(0f, 0f, stage == 0 ? 1f : stage * 6f));
        if (stage < 2)
        {
            Helmet(trim, new Vector3(-1.95f - stage * 0.14f, 2.5f, 0f), new Vector3(-8f, 12f, stage * 9f));
            Pack(trim, new Vector3(-1.4f, stage == 0 ? 2.56f : 2.16f, 0f), stage == 0 ? -4f : 9f);
        }
        else
        {
            Helmet(trim, new Vector3(-1.25f, 0.02f, -1.05f), new Vector3(0f, 40f, 8f));
            Pack(trim, new Vector3(-1.75f, 0.32f, -0.75f), 14f);
        }

        // Right: a low wall, and behind it the rack.
        if (stage < 2) paint.Paint(LEAF * 0.9f).Box(new Vector3(1.6f, 0.92f, -0.16f), new Vector3(1.1f, 0.36f, 0.12f), 0.025f, new Vector3(0f, 0f, stage * -5f));
        trim.Paint(WOOD * 0.6f).Box(new Vector3(1.6f, 1.35f, 0.34f), new Vector3(1.12f, 1.5f, 0.08f), 0.02f);
        trim.Paint(WOOD * 1.15f).Box(new Vector3(1.6f, 1.72f, 0.16f), new Vector3(1.16f, 0.1f, 0.3f), 0.02f);
        int rifles = stage == 2 ? 2 : 3;
        for (int i = 0; i < rifles; i++) Rifle(trim, new Vector3(1.24f + i * 0.36f, 0.72f, 0.02f), new Vector3(8f, 0f, stage * (i - 1) * -6f - 2f));
        if (stage == 2) Rifle(trim, new Vector3(1.9f, 0.08f, -1.25f), new Vector3(90f, -58f, 0f));

        // The lookout roof stands behind the rack, so it hides nothing.
        float[] heights = { 2.72f, 2.5f, 0.75f };
        Vector3 roof = new Vector3(1.5f, heights[stage], stage == 2 ? 1f : 0.72f), lean = new Vector3(stage == 2 ? -48f : -24f, 0f, stage == 1 ? -13f : -3f);
        paint.At(roof, lean);
        for (int i = 0; i < 6; i++) paint.Paint(i == 4 ? RUST * 1.5f : LEAF * (i % 2 == 0 ? 0.92f : 0.72f)).Brick(new Vector3((i - 2.5f) * 0.28f, i % 2 * -0.03f, 0f), new Vector3(0.28f, 0.07f, 1f), 0.02f);
        if (stage < 2)
        {
            for (int i = 0; i < 6; i++)
            {
                float left = (i - 3) * 0.28f, drop = paint.Range(0.16f, 0.4f);
                paint.Paint(LEAF * paint.Range(0.6f, 0.8f)).Patch(new Vector3(0f, 0.3f, -1f), new Vector3(left, 0f, -0.5f), new Vector3(left + 0.29f, 0f, -0.5f), new Vector3(left + 0.2f, -drop, -0.56f), new Vector3(left + 0.07f, -drop * 0.8f, -0.55f));
            }
        }
        paint.At(Vector3.zero);
        for (int side = -1; side <= 1; side += 2) trim.Paint(WOOD).Box(new Vector3(1.5f + side * 0.66f, stage == 2 ? 0.5f : 1.3f, 0.85f), new Vector3(0.15f, stage == 2 ? 1f : 2.6f, 0.15f), 0.02f, new Vector3(0f, 0f, stage * side * -4f));

        // Somebody left the light on.
        if (stage < 2) Lantern(trim, new Vector3(-0.55f, 2.4f, -0.12f));

        for (int i = 0; i < 5; i++) if (stage < 2 || i % 2 == 0) Bag(trim, new Vector3(-1.68f + i * 0.84f, 0.2f, -0.42f), i % 2 == 0 ? 4f : -5f, i % 2 == 0 ? 2f : -2f);
        for (int i = 0; i < 4; i++) if (stage == 0 || stage == 1 && i < 2) Bag(trim, new Vector3(-1.26f + i * 0.84f, 0.55f, -0.36f), i % 2 == 0 ? -6f : 5f, i % 2 == 0 ? -3f : 2f);
        if (stage > 0) Bag(trim, new Vector3(1.2f, 0.19f, -1.05f), 35f, 0f);
        if (stage > 1) Bag(trim, new Vector3(0.1f, 0.19f, -1.15f), -24f, 0f);
    }

    // A stuffed sack, slumped in the middle.
    private static void Bag(MeshKit kit, Vector3 at, float yaw, float roll) => kit.Paint(kit.Vary(SAND, 0.09f)).Lathe(at, new Vector3(0f, yaw, 90f + roll), new Vector3(1f, 1f, 1.35f), 8, false,
        new Vector2(0.09f, -0.44f), new Vector2(0.18f, -0.33f), new Vector2(0.2f, 0f), new Vector2(0.18f, 0.33f), new Vector2(0.09f, 0.44f));

    private static void Helmet(MeshKit kit, Vector3 at, Vector3 angles) => kit.Paint(OLIVE).Lathe(at, angles, new Vector3(1f, 1f, 1.15f), 9, false,
        new Vector2(0.3f, 0f), new Vector2(0.29f, 0.05f), new Vector2(0.25f, 0.08f), new Vector2(0.23f, 0.19f), new Vector2(0.14f, 0.29f), new Vector2(0.03f, 0.31f));

    private static void Pack(MeshKit kit, Vector3 at, float roll)
    {
        kit.At(at, new Vector3(0f, 6f, roll));
        kit.Paint(CANVAS).Box(Vector3.zero, new Vector3(0.52f, 0.56f, 0.34f), 0.09f, default, 0.86f, 0.8f);
        kit.Paint(CANVAS * 0.8f).Box(new Vector3(0f, -0.09f, -0.2f), new Vector3(0.36f, 0.26f, 0.14f), 0.04f);
        kit.Paint(RUST * 1.5f).Tube(new Vector3(-0.32f, 0.33f, 0f), new Vector3(0.32f, 0.33f, 0f), 0.12f, 0.12f, 7);
        for (int side = -1; side <= 1; side += 2) kit.Paint(BLACK * 2f).Slab(side * 0.17f, 0.33f, 0f, 0.05f, 0.26f, 0.26f);
        kit.At(Vector3.zero);
    }

    // Upright on its butt, 1.45 high: a little larger than life, to be read from far away.
    private static void Rifle(MeshKit kit, Vector3 foot, Vector3 angles)
    {
        kit.At(foot, angles);
        kit.Paint(BARE * 1.1f).Box(new Vector3(0f, 0.2f, 0f), new Vector3(0.12f, 0.42f, 0.17f), 0.03f, default, 0.8f, 0.6f);
        kit.Paint(BLACK * 2.2f).Box(new Vector3(0f, 0.58f, 0f), new Vector3(0.11f, 0.4f, 0.14f), 0.025f);
        kit.Paint(BLACK * 1.6f).Box(new Vector3(0.12f, 0.62f, -0.02f), new Vector3(0.2f, 0.12f, 0.08f), 0.02f, new Vector3(0f, 0f, 14f));
        kit.Paint(BARE).Box(new Vector3(0f, 0.92f, 0f), new Vector3(0.12f, 0.3f, 0.13f), 0.03f);
        kit.Paint(STEEL * 0.75f).Bone(new Vector3(0f, 1.05f, 0f), new Vector3(0f, 1.45f, 0f), 0.04f, 0.035f, 5);
        kit.At(Vector3.zero);
    }

    private static void Lantern(MeshKit kit, Vector3 foot)
    {
        kit.Paint(DARK).Lathe(foot, default, Vector3.one, 7, false, new Vector2(0.13f, 0f), new Vector2(0.13f, 0.06f), new Vector2(0.09f, 0.09f));
        kit.Paint(LAMP, 0.8f).Lathe(foot + Vector3.up * 0.08f, default, Vector3.one, 7, false, new Vector2(0.08f, 0f), new Vector2(0.11f, 0.1f), new Vector2(0.08f, 0.2f));
        kit.Paint(DARK).Lathe(foot + Vector3.up * 0.28f, default, Vector3.one, 7, false, new Vector2(0.13f, 0f), new Vector2(0.11f, 0.05f), new Vector2(0.04f, 0.1f));
    }
    #endregion

    // Cache
    #region
    private const float SHELF = 2.12f;

    private static void Cache(int stage, MeshKit paint, MeshKit trim)
    {
        SteelBoard(paint, trim, new Vector3(0.04f, 1.29f, -0.3f), stage);
        // Bolted onto a steel sheet, which shows around it.
        trim.Paint(STEEL * 0.8f).Box(new Vector3(0.04f, 1.29f, -0.2f), new Vector3(2.06f, 1.72f, 0.05f), 0.02f);
        trim.Paint(DARK).Box(new Vector3(0f, 0.17f, 0.12f), new Vector3(4.2f, 0.24f, 0.95f), 0.05f);

        // The rack. Its ends give way first.
        float[] left = { 0f, 2f, 9f }, right = { 0f, -6f, -13f };
        foreach (float z in new[] { -0.12f, 0.52f })
        {
            trim.Paint(DARK * 1.25f).Box(new Vector3(-2f, 1.2f, z), new Vector3(0.16f, 2f, 0.14f), 0.025f, new Vector3(0f, 0f, left[stage]));
            trim.Paint(DARK * 1.25f).Box(new Vector3(2f, stage == 2 ? 0.75f : 1.2f, z), new Vector3(0.16f, stage == 2 ? 1.1f : 2f, 0.14f), 0.025f, new Vector3(0f, 0f, right[stage]));
            for (int side = -1; side <= 1; side += 2) trim.Paint(DARK * 1.25f).Box(new Vector3(side * 0.98f, 1.2f, z), new Vector3(0.14f, 2f, 0.12f), 0.025f);
        }
        BackWall(trim, stage);
        for (int side = -1; side <= 1; side += 2)
        {
            float tilt = stage == 2 ? side * -9f : 0f, sink = stage == 2 ? 0.14f : 0f;
            trim.Paint(STEEL * 0.8f).Box(new Vector3(side * 1.48f, 1.12f - sink, 0.2f), new Vector3(1.02f, 0.07f, 0.72f), 0.02f, new Vector3(0f, 0f, tilt));
        }

        // The row on top: what this gate is about.
        float reach = stage == 2 ? 1.05f : 2.06f;
        trim.Paint(STEEL * 0.8f).Box(new Vector3(0f, SHELF, 0.2f), new Vector3(reach * 2f, 0.09f, 0.74f), 0.025f, new Vector3(0f, 0f, stage == 1 ? -1.2f : 0f));
        for (int i = 0; i < 11; i++)
        {
            float x = (i - 5) * 0.36f;
            if (Mathf.Abs(x) > reach - 0.12f || stage == 1 && (i == 8 || i == 10) || stage == 2 && i == 5) continue;
            bool hasTipped = stage == 1 && i == 9 || stage == 2 && i == 3;
            Shell(trim, new Vector3(x, SHELF + 0.04f, 0.1f + i % 2 * 0.12f), hasTipped ? new Vector3(0f, 0f, 24f) : new Vector3(0f, 0f, trim.Range(-2f, 2f)), 1f);
        }

        // Behind the plates. Only built where they no longer hide it.
        for (int side = -1; side <= 1; side += 2)
        {
            if (stage == 0) continue;
            for (int i = 0; i < 3; i++)
            for (int row = 0; row < 2; row++)
            {
                if (stage == 2 && (i + row + side) % 3 == 0) continue;
                Shell(trim, new Vector3(side * 1.48f + (i - 1) * 0.31f, row == 0 ? 0.29f : 1.16f - (stage == 2 ? 0.12f : 0f), 0.05f), default, 1f);
            }
        }

        if (stage == 0)
        {
            Plate(paint, trim, new Vector3(-1.52f, 1.24f, -0.26f), 0.92f, 1.66f, new Vector3(0f, 3f, 0.8f), 1f);
            Plate(paint, trim, new Vector3(1.54f, 1.52f, -0.26f), 0.92f, 1.02f, new Vector3(0f, -3f, -1.5f), 0.92f);
            Plate(paint, trim, new Vector3(1.52f, 0.66f, -0.3f), 0.96f, 0.6f, new Vector3(-4f, -2f, 1.5f), 0.78f);
        }
        else if (stage == 1)
        {
            Plate(paint, trim, new Vector3(-1.8f, 1.24f, -0.29f), 0.92f, 1.66f, new Vector3(0f, 0f, -15f), 1f);
            // The one bolt it still hangs from.
            Bolt(trim, -1.97f, 1.97f, -0.34f, 0.1f, STEEL * 1.3f);
            Plate(paint, trim, new Vector3(1.6f, 0.6f, -0.4f), 0.96f, 0.6f, new Vector3(-16f, -6f, -9f), 0.78f);
            Plate(paint, trim, new Vector3(0.85f, 0.09f, -1.2f), 0.92f, 1.02f, new Vector3(90f, 24f, 0f), 0.92f);
        }
        else
        {
            Plate(paint, trim, new Vector3(-1.35f, 0.09f, -1.25f), 0.92f, 1.5f, new Vector3(90f, -34f, 0f), 1f);
            Plate(paint, trim, new Vector3(1.62f, 0.09f, -1.15f), 0.92f, 0.8f, new Vector3(90f, 31f, 0f), 0.85f);
            for (int i = 0; i < 4; i++) Shell(trim, new Vector3(-0.35f + i * 0.4f, 0.13f, -0.95f - i % 2 * 0.35f), new Vector3(90f, i * 67f, 0f), 1f);
        }
        if (stage < 2) for (int side = -1; side <= 1; side += 2) AmmoCrate(trim, new Vector3(side * 1.6f, 0f, -0.68f), side * -9f);
    }

    // The icon plate of the cache. It holds to the end, but it takes the same beating as the armor beside it: the frame bends
    // away and corners tear off, down to the bare steel it is bolted to. Never where the icon is.
    private static void SteelBoard(MeshKit paint, MeshKit trim, Vector3 center, int stage)
    {
        const float WIDE = 1.76f, HIGH = 1.4f, RIM = 0.13f, X = (WIDE + RIM) * 0.5f, Y = (HIGH + RIM) * 0.5f;
        float right = WIDE * 0.5f, top = HIGH * 0.5f;
        void Rim(Vector3 at, Vector3 size, float shade, float roll = 0f)
        {
            at += center + Vector3.back * 0.03f;
            paint.Paint(COBALT * shade).Box(at, size, 0.03f, new Vector3(0f, 0f, roll));
            if (size.x > size.y && roll == 0f) Chips(paint, STEEL, at + Vector3.back * 0.093f, size.x * 0.9f, RIM, 3 + stage * 2);
        }

        Vector3 upright = new Vector3(RIM, HIGH + RIM * 2f, 0.18f), across = new Vector3(WIDE, RIM, 0.18f);
        Rim(new Vector3(-X, 0f, 0f), upright, 1f, -0.6f);
        Rim(new Vector3(0f, Y, 0f), across, 0.93f);
        if (stage < 2) Rim(new Vector3(X, 0f, 0f), upright, 1f, 0.6f);
        else Rim(new Vector3(X + 0.02f, 0.28f, -0.02f), new Vector3(RIM, HIGH * 0.72f, 0.18f), 1f, 7f);
        if (stage == 0) Rim(new Vector3(0f, -Y, 0f), across, 0.93f);
        else Rim(new Vector3(-WIDE * 0.16f, -Y, 0f), new Vector3(WIDE * 0.68f, RIM, 0.18f), 0.93f);
        if (stage == 1) Rim(new Vector3(0.62f, -Y - 0.06f, -0.04f), new Vector3(0.5f, RIM, 0.16f), 0.86f, -13f);

        // Each corner cut follows the tear, so what is gone is really gone.
        float cut = stage == 0 ? 0.02f : stage == 1 ? 0.34f : 0.46f, nick = stage == 2 ? 0.17f : 0.02f;
        Vector3[] Outline(float z) => new[]
        {
            center + new Vector3(-right, -top, z), center + new Vector3(right - cut * 1.15f, -top, z), center + new Vector3(right - cut * 0.62f, -top + cut * 0.38f, z), center + new Vector3(right - cut * 0.42f, -top + cut * 0.78f, z),
            center + new Vector3(right, -top + cut, z), center + new Vector3(right, top, z), center + new Vector3(-right + nick * 1.3f, top, z), center + new Vector3(-right, top - nick, z)
        };
        trim.Paint(DARK * 0.62f).Loft(false, Outline(0.04f), Outline(-0.05f));
        if (stage == 0) return;
        // Its bright edge, curled toward the squad.
        Vector3[] torn = Outline(-0.052f);
        for (int i = 1; i < 4; i++) trim.Paint(STEEL * 1.2f).Bone(torn[i], torn[i + 1], 0.022f, 0.022f, 4);
        if (stage == 2) trim.Paint(STEEL * 1.2f).Bone(torn[6], torn[7], 0.022f, 0.022f, 4);
    }

    // Corrugated sheet behind the shelves. It tears open where the plates come off, from the ends inward.
    private static void BackWall(MeshKit trim, int stage)
    {
        const int STRIPS = 16;
        const float WIDE = 0.25f, FOOT = 0.27f, TALL = 1.8f;
        float[] left = { 0.35f, 0.62f, 0.9f, 0.82f }, right = { 0.7f, 0.95f, 1f, 0.9f };
        float[] leftWrecked = { 0f, 0.16f, 0.38f, 0.72f }, rightWrecked = { 0f, 0.3f, 0.22f, 0.6f };
        for (int i = 0; i < STRIPS; i++)
        {
            int fromEnd = Mathf.Min(i, STRIPS - 1 - i);
            bool isLeft = i < STRIPS / 2;
            float share = stage == 0 || fromEnd > 3 ? 1f : stage == 1 ? (isLeft ? left : right)[fromEnd] : (isLeft ? leftWrecked : rightWrecked)[fromEnd];
            if (share <= 0f) continue;
            float x = (i - (STRIPS - 1) * 0.5f) * WIDE, high = TALL * share, z = 0.6f + i % 2 * 0.05f;
            bool isTorn = share < 1f;
            trim.Paint(trim.Vary(new Color(0.42f, 0.5f, 0.6f), 0.06f) * (i % 2 == 0 ? 1f : 0.82f)).Brick(new Vector3(x, FOOT + high * 0.5f, z), new Vector3(WIDE, high, 0.05f), 0f, new Vector3(isTorn ? 5f : 0f, 0f, 0f));
            if (!isTorn) continue;
            // A ragged, bright edge where it ripped.
            float top = FOOT + high - 0.01f, lean = (isLeft ? -1f : 1f) * 0.06f;
            trim.Paint(STEEL * 1.1f).Patch(Vector3.back, new Vector3(x - WIDE * 0.5f, top - 0.05f, z - 0.03f), new Vector3(x + lean, top + trim.Range(0.08f, 0.2f), z + 0.02f), new Vector3(x + WIDE * 0.5f, top - 0.05f, z - 0.03f));
        }
    }

    // Armor with a pale, worn edge and a bolt in every corner, dented by whatever came past.
    private static void Plate(MeshKit paint, MeshKit trim, Vector3 center, float wide, float high, Vector3 angles, float shade)
    {
        paint.At(center, angles);
        trim.At(center, angles);
        paint.Paint(COBALT * shade).Box(Vector3.zero, new Vector3(wide, high, 0.1f), 0.03f);
        paint.Paint(COBALT * (shade * 0.8f)).Box(new Vector3(0f, high * 0.1f, -0.06f), new Vector3(wide * 0.6f, high * 0.42f, 0.05f), 0.02f);
        Chips(paint, STEEL, new Vector3(0f, 0f, -0.053f), wide * 0.8f, high * 0.8f, 6);
        trim.Paint(STEEL * 1.25f);
        for (int side = -1; side <= 1; side += 2)
        {
            trim.Box(new Vector3(0f, side * (high * 0.5f - 0.03f), -0.03f), new Vector3(wide * 1.01f, 0.07f, 0.09f), 0.02f);
            for (int end = -1; end <= 1; end += 2) Bolt(trim, side * (wide * 0.5f - 0.11f), end * (high * 0.5f - 0.15f), -0.05f, 0.05f, STEEL * 1.25f);
        }
        paint.At(Vector3.zero);
        trim.At(Vector3.zero);
    }

    // Stands on its base, 0.62 high.
    private static void Shell(MeshKit kit, Vector3 foot, Vector3 angles, float size, int sides = 6)
    {
        Vector3 stretch = Vector3.one * size;
        kit.Paint(kit.Vary(BRASS, 0.06f)).Lathe(foot, angles, stretch, sides, false, new Vector2(0.125f, 0f), new Vector2(0.125f, 0.05f), new Vector2(0.11f, 0.38f), new Vector2(0.085f, 0.42f));
        kit.Paint(COPPER).Lathe(foot, angles, stretch, sides, false, new Vector2(0.08f, 0.41f), new Vector2(0.07f, 0.51f), new Vector2(0.02f, 0.62f));
    }

    private static void AmmoCrate(MeshKit kit, Vector3 foot, float yaw)
    {
        kit.At(foot, new Vector3(0f, yaw, 0f));
        kit.Paint(OLIVE * 0.75f).Slab(0f, 0.06f, 0f, 0.84f, 0.1f, 0.46f);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(OLIVE).Box(new Vector3(0f, 0.2f, side * 0.23f), new Vector3(0.86f, 0.34f, 0.05f), 0.015f);
            kit.Paint(OLIVE * 0.9f).Box(new Vector3(side * 0.42f, 0.2f, 0f), new Vector3(0.05f, 0.34f, 0.44f), 0.015f);
            kit.Paint(STEEL * 0.8f).Slab(side * 0.24f, 0.2f, -0.265f, 0.07f, 0.35f, 0.03f);
        }
        for (int i = 0; i < 8; i++) Shell(kit, new Vector3((i % 4 - 1.5f) * 0.19f, 0.1f, i < 4 ? -0.09f : 0.1f), new Vector3(kit.Range(-5f, 5f), 0f, kit.Range(-5f, 5f)), 0.6f, 5);
        kit.At(Vector3.zero);
    }
    #endregion
}
