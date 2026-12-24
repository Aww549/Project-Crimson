using UnityEngine;

/// <summary>
/// Things that stand beside the road, for any sector. Everything is built in the group set with MeshKit.At: feet at 0, front
/// toward +Z, width along X. Only what the camera can see gets faces.
/// </summary>
public static partial class SceneryKit
{
    public static readonly Color GLASS = new Color(0.1f, 0.13f, 0.16f), RUST = new Color(0.36f, 0.21f, 0.14f), STEEL = new Color(0.4f, 0.42f, 0.44f), TIRE = new Color(0.09f, 0.09f, 0.1f);
    public static readonly Color WOOD = new Color(0.36f, 0.28f, 0.21f), PLANK = new Color(0.5f, 0.41f, 0.3f), DARK = new Color(0.06f, 0.055f, 0.06f), PAPER = new Color(0.6f, 0.58f, 0.52f);
    public static readonly Color SPRAY = new Color(0.68f, 0.2f, 0.12f);

    /// <summary>Instead of a glow, for wires too thin to cast a shadow.</summary>
    public const float NO_SHADOW = -1f;

    // Basics
    #region
    /// <summary>A plain box without its underside, the cheapest solid there is.</summary>
    public static MeshKit Slab(this MeshKit kit, Vector3 center, Vector3 size, Vector3 angles = default) => kit.Brick(center, size, 0f, angles);

    public static MeshKit Slab(this MeshKit kit, float x, float y, float z, float wide, float high, float deep) => kit.Slab(new Vector3(x, y, z), new Vector3(wide, high, deep));

    /// <summary>A flat rectangle on a wall. Normal is where it faces, and turn rolls it in its own plane.</summary>
    public static MeshKit Panel(this MeshKit kit, Vector3 center, Vector3 normal, float wide, float high, float roll = 0f)
    {
        Quaternion turn = Quaternion.LookRotation(normal) * Quaternion.Euler(0f, 0f, roll);
        Vector3 across = turn * Vector3.right * (wide * 0.5f), up = turn * Vector3.up * (high * 0.5f);
        return kit.Patch(normal, center - across - up, center + across - up, center + across + up, center - across + up);
    }

    public static Color Vary(this MeshKit kit, Color color, float by = 0.1f) => color * kit.Range(1f - by, 1f + by);

    /// <summary>A disc lying on the ground, or a puddle.</summary>
    public static MeshKit Spot(this MeshKit kit, Vector3 center, float radius)
    {
        var rim = new Vector3[7];
        for (int i = 0; i < rim.Length; i++)
        {
            float angle = i * 2f * Mathf.PI / rim.Length, reach = radius * kit.Range(0.7f, 1.15f);
            rim[i] = center + new Vector3(Mathf.Cos(angle) * reach, 0f, Mathf.Sin(angle) * reach);
        }
        return kit.Patch(Vector3.up, rim);
    }
    #endregion

    // Buildings
    #region
    /// <summary>0 is lived in, 1 boarded up, 2 broken open.</summary>
    public static void Window(MeshKit kit, Vector3 at, Vector3 normal, float wide, float high, int decay)
    {
        kit.Paint(PAPER * 0.9f).Panel(at + normal * 0.03f, normal, wide + 0.24f, high + 0.24f);
        kit.Paint(decay == 2 ? DARK : GLASS).Panel(at + normal * 0.05f, normal, wide, high);
        if (decay == 0) kit.Paint(PAPER * 0.8f).Panel(at + normal * 0.07f, normal, 0.07f, high);
        if (decay != 1) return;
        for (int i = 0; i < 3; i++) kit.Paint(kit.Vary(PLANK, 0.18f)).Panel(at + normal * (0.08f + i * 0.01f) + Vector3.up * ((i - 1) * high * 0.34f), normal, wide + 0.5f, high * 0.24f, kit.Range(-9f, 9f));
    }

    public static void Door(MeshKit kit, Vector3 foot, Vector3 normal, Color color, int decay, bool isMarked)
    {
        kit.Paint(PAPER * 0.85f).Panel(foot + Vector3.up * 1.08f + normal * 0.03f, normal, 1.25f, 2.2f);
        kit.Paint(decay == 2 ? DARK : color).Panel(foot + Vector3.up * 1.03f + normal * 0.05f, normal, 1f, 2.06f);
        if (decay == 1) for (int i = 0; i < 2; i++) kit.Paint(kit.Vary(PLANK, 0.15f)).Panel(foot + Vector3.up * (0.75f + i * 0.7f) + normal * 0.08f, normal, 1.6f, 0.2f, kit.Range(-14f, 14f));
        if (isMarked) Mark(kit, foot + Vector3.up * 1.2f + normal * 0.12f, normal, 1.7f);
    }

    /// <summary>The searched-house X, sprayed by whoever came through first.</summary>
    public static void Mark(MeshKit kit, Vector3 at, Vector3 normal, float size)
    {
        for (int i = -1; i <= 1; i += 2) kit.Paint(SPRAY).Panel(at + normal * (0.01f * i), normal, size * 1.25f, size * 0.14f, 45f * i + kit.Range(-5f, 5f));
    }

    /// <summary>A family home with a gable roof. The ridge runs along X, and the front has a porch.</summary>
    public static void House(MeshKit kit, float wide, float deep, Color wall, Color roof, int decay, bool isMarked = false, bool hasPorch = true)
    {
        const float HIGH = 3f;
        float rise = deep * 0.34f, half = wide * 0.5f, front = deep * 0.5f;
        kit.Paint(wall).Slab(0f, HIGH * 0.5f, 0f, wide, HIGH, deep);
        kit.Paint(wall * 0.72f).Slab(0f, 0.2f, 0f, wide + 0.12f, 0.4f, deep + 0.12f);
        for (int end = -1; end <= 1; end += 2)
        {
            kit.Paint(kit.Vary(wall, 0.05f)).Patch(Vector3.right * end, new Vector3(end * half, HIGH, -front), new Vector3(end * half, HIGH, front), new Vector3(end * half, HIGH + rise, 0f));
            Window(kit, new Vector3(end * half, 1.65f, front * 0.45f), Vector3.right * end, 1.1f, 1.2f, decay);
            Window(kit, new Vector3(end * half, 1.65f, -front * 0.45f), Vector3.right * end, 1.1f, 1.2f, decay == 2 && end > 0 ? 1 : decay);
        }

        const int COLUMNS = 6;
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = 0; i < COLUMNS; i++)
            {
                float from = Mathf.Lerp(-half - 0.35f, half + 0.35f, i / (float)COLUMNS), to = Mathf.Lerp(-half - 0.35f, half + 0.35f, (i + 1f) / COLUMNS);
                bool isGone = decay == 2 && (i == 2 || i == 3 && side > 0 || kit.Range(0f, 1f) < 0.12f);
                float drop = isGone ? 0.4f : decay == 2 ? kit.Range(0f, 0.14f) : 0f, eave = HIGH - 0.18f - drop, reach = side * (front + (isGone ? 0f : 0.45f));
                Vector3 a = new Vector3(from, eave, reach), b = new Vector3(to, eave, reach), c = new Vector3(to, HIGH + rise - drop, 0f), d = new Vector3(from, HIGH + rise - drop, 0f);
                kit.Paint(isGone ? DARK : kit.Vary(roof, 0.09f)).Patch(new Vector3(0f, 1f, side * 0.4f), a, b, c, d);
                if (isGone)
                {
                    Vector3 lift = Vector3.up * 0.3f;
                    kit.Paint(WOOD).Bone(Vector3.Lerp(a, b, 0.3f) + lift, Vector3.Lerp(d, c, 0.3f) + lift, 0.09f, 0.09f, 4);
                    kit.Paint(WOOD * 0.8f).Bone(Vector3.Lerp(a, b, 0.8f) + lift, Vector3.Lerp(a, c, 0.55f) + lift, 0.09f, 0.07f, 4);
                    continue;
                }
                kit.Paint(roof * 0.6f).Patch(Vector3.forward * side, a, b, b + Vector3.down * 0.2f, a + Vector3.down * 0.2f);
            }
        }
        kit.Paint(new Color(0.42f, 0.27f, 0.22f)).Slab(half * 0.55f, HIGH + rise * 0.75f, -front * 0.35f, 0.8f, rise * 1.1f, 0.8f);

        Window(kit, new Vector3(-half * 0.55f, 1.65f, front), Vector3.forward, 1.7f, 1.25f, decay);
        Window(kit, new Vector3(half * 0.62f, 1.65f, front), Vector3.forward, 1.3f, 1.25f, decay);
        Door(kit, new Vector3(half * 0.08f, 0.35f, front), Vector3.forward, new Color(0.24f, 0.3f, 0.32f), decay, isMarked);
        if (!hasPorch) return;
        kit.Paint(PLANK * 0.75f).Slab(0f, 0.17f, front + 0.8f, wide * 0.62f, 0.34f, 1.6f);
        for (int i = -1; i <= 1; i += 2) kit.Paint(PAPER * 0.8f).Slab(i * wide * 0.28f, 1.35f, front + 1.45f, 0.16f, 2.2f, 0.16f);
        kit.Paint(roof * 0.85f).Slab(new Vector3(0f, 2.55f, front + 0.85f), new Vector3(wide * 0.66f, 0.14f, 1.9f), new Vector3(decay == 2 ? 24f : 9f, 0f, decay == 2 ? 6f : 0f));
    }

    /// <summary>A flat-roofed block with an edge around its roof.</summary>
    public static void Block(MeshKit kit, float wide, float high, float deep, Color wall, Color trim)
    {
        kit.Paint(wall).Slab(0f, high * 0.5f, 0f, wide, high, deep);
        kit.Paint(trim * 0.55f).Panel(new Vector3(0f, high + 0.01f, 0f), Vector3.up, wide, deep);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(kit.Vary(trim, 0.04f)).Slab(0f, high + 0.12f, side * deep * 0.5f, wide + 0.3f, 0.5f, 0.3f);
            kit.Paint(kit.Vary(trim, 0.04f)).Slab(side * wide * 0.5f, high + 0.12f, 0f, 0.3f, 0.5f, deep);
        }
        kit.Paint(STEEL * 0.9f).Slab(wide * 0.2f, high + 0.45f, -deep * 0.15f, 1.3f, 0.8f, 1.1f);
    }

    /// <summary>A steel roll-up door made of slats. Open is how much of it is rolled up.</summary>
    public static void Shutter(MeshKit kit, Vector3 foot, float wide, float high, Color color, float open = 0f)
    {
        kit.Paint(DARK).Panel(foot + new Vector3(0f, high * 0.5f, 0.03f), Vector3.forward, wide, high);
        const int SLATS = 6;
        for (int i = 0; i < SLATS; i++)
        {
            float low = high * (open + (1f - open) * i / SLATS), top = high * (open + (1f - open) * (i + 1f) / SLATS);
            // Each slat leans out a little, so the light catches its edge.
            kit.Paint(kit.Vary(color, 0.06f)).Patch(Vector3.forward, foot + new Vector3(-wide * 0.5f, low, 0.14f), foot + new Vector3(wide * 0.5f, low, 0.14f), foot + new Vector3(wide * 0.5f, top, 0.06f), foot + new Vector3(-wide * 0.5f, top, 0.06f));
        }
    }

    // Three by five dots each, top row first.
    private static readonly string[] LETTERS =
    {
        "A.#. #.# ### #.# #.#", "E### #.. ##. #.. ###", "F### #.. ##. #.. #..", "G### #.. #.# #.# ###", "I### .#. .#. .#. ###", "K#.# ##. #.. ##. #.#", "L#.. #.. #.. #.. ###", "M#.# ### ### #.# #.#",
        "N##. #.# #.# #.# #.#", "O### #.# #.# #.# ###", "P### #.# ### #.. #..", "R##. #.# ##. #.# #.#", "S### #.. ### ..# ###", "T### .#. .#. .#. .#.", "U#.# #.# #.# #.# ###", "X#.# #.# .#. #.# #.#",
        "B##. #.# ##. #.# ##.", "C### #.. #.. #.. ###", "D##. #.# #.# #.# ##.", "H#.# #.# ### #.# #.#", "J..# ..# ..# #.# ###", "V#.# #.# #.# #.# .#.", "W#.# #.# ### ### #.#", "Y#.# #.# .#. .#. .#.", "Q### #.# #.# ### ..#", "Z### ..# .#. #.. ###",
        "0### #.# #.# #.# ###", "1.#. ##. .#. .#. ###", "2### ..# ### #.. ###", "3### ..# .## ..# ###", "4#.# #.# ### ..# ..#", "5### #.. ### ..# ###", "6### #.. ### #.# ###", "7### ..# ..# .#. .#.", "8### #.# ### #.# ###", "9### #.# ### ..# ###"
    };

    /// <summary>Blocky painted letters, centered. Missing is the chance that a stroke has fallen off.</summary>
    public static void Text(MeshKit kit, string text, Vector3 center, Vector3 normal, float high, Color color, float missing = 0f)
    {
        Quaternion turn = Quaternion.LookRotation(-normal); // So the text runs to the right for whoever reads it.
        float dot = high / 5f, wide = (text.Length * 4 - 1) * dot;
        for (int i = 0; i < text.Length; i++)
        {
            string shape = System.Array.Find(LETTERS, letter => letter[0] == text[i]);
            if (shape == null) continue;
            for (int row = 0; row < 5; row++)
            {
                for (int column = 0; column < 3; column++)
                {
                    int from = column;
                    while (column < 3 && shape[1 + row * 4 + column] == '#') column++;
                    if (column == from || kit.Range(0f, 1f) < missing) continue;
                    var at = new Vector3((i * 4 + (from + column) * 0.5f) * dot - wide * 0.5f, high * 0.5f - (row + 0.5f) * dot, 0f);
                    kit.Paint(color).Panel(center + turn * at + normal * 0.04f, normal, (column - from) * dot, dot);
                }
            }
        }
    }
    #endregion

    // Vehicles
    #region
    /// <summary>0 parked and dusty, 1 crashed with its hood up, 2 burned out.</summary>
    public static void Car(MeshKit kit, Color color, int state, bool isPickup = false)
    {
        if (state == 2) color = new Color(0.17f, 0.13f, 0.12f);
        Color glass = state == 2 ? DARK : GLASS;
        float sag = state == 2 ? -0.16f : 0f;
        kit.Paint(color).Box(new Vector3(0f, 0.62f + sag, 0f), new Vector3(1.86f, 0.6f, 4.5f), 0.13f);
        kit.Paint(color * 0.45f).Slab(0f, 0.32f + sag, 0f, 1.7f, 0.25f, 4.2f);
        float cabin = isPickup ? 0.35f : -0.25f, length = isPickup ? 1.7f : 2.5f;
        kit.Paint(glass).Brick(new Vector3(0f, 1.18f + sag, cabin), new Vector3(1.66f, 0.56f, length), 0.02f, default, 0.84f, 0.68f);
        kit.Paint(color * 1.06f).Brick(new Vector3(0f, 1.49f + sag, cabin), new Vector3(1.42f, 0.09f, length * 0.7f), 0.03f);
        for (int side = -1; side <= 1; side += 2) kit.Paint(color * 0.95f).Slab(new Vector3(side * 0.77f, 1.18f + sag, cabin), new Vector3(0.07f, 0.56f, 0.12f), new Vector3(0f, 0f, side * 13f));
        if (isPickup) kit.Paint(DARK * 1.6f).Panel(new Vector3(0f, 0.935f + sag, -1.35f), Vector3.up, 1.5f, 1.5f);

        for (int side = -1; side <= 1; side += 2)
        {
            for (int end = -1; end <= 1; end += 2)
            {
                if (state != 0 && side == 1 && end == 1) continue; // One wheel is gone.
                kit.Paint(state == 2 ? RUST * 0.6f : TIRE).Lathe(new Vector3(side * 0.86f, 0.34f, end * 1.38f), new Vector3(0f, 0f, 90f), Vector3.one, 8, false, new Vector2(0.35f, -0.13f), new Vector2(0.35f, 0.13f));
                if (state != 2) kit.Paint(STEEL).Panel(new Vector3(side * 1f, 0.34f, end * 1.38f), Vector3.right * side, 0.3f, 0.3f, 45f);
            }
            kit.Paint(state == 0 ? PAPER : DARK).Panel(new Vector3(side * 0.62f, 0.7f + sag, 2.26f), Vector3.forward, 0.38f, 0.18f);
            kit.Paint(state == 2 ? DARK : new Color(0.42f, 0.08f, 0.07f)).Panel(new Vector3(side * 0.66f, 0.72f + sag, -2.26f), Vector3.back, 0.34f, 0.18f);
        }
        kit.Paint(STEEL * 0.7f).Slab(new Vector3(0f, 0.45f + sag, 2.28f), new Vector3(1.8f, 0.16f, 0.14f), new Vector3(0f, 0f, state == 0 ? 0f : 9f));
        kit.Paint(STEEL * 0.7f).Slab(0f, 0.45f + sag, -2.28f, 1.8f, 0.16f, 0.14f);
        if (state == 0) return;
        kit.Paint(DARK).Panel(new Vector3(0f, 0.93f + sag, 1.62f), Vector3.up, 1.5f, 1.1f);
        kit.Paint(color * 0.9f).Slab(new Vector3(0f, 1.32f + sag, 1.2f), new Vector3(1.6f, 0.06f, 1.2f), new Vector3(-58f, 0f, 0f));
        kit.Paint(color * 0.85f).Slab(new Vector3(-1.25f, 0.75f + sag, 0.75f), new Vector3(0.08f, 0.7f, 1.05f), new Vector3(0f, 48f, 0f));
    }

    /// <summary>The cab of a semi truck. Its trailer is separate, so the two can fold.</summary>
    public static void TruckCab(MeshKit kit, Color color)
    {
        kit.Paint(STEEL * 0.35f).Slab(0f, 0.75f, -0.9f, 1.3f, 0.35f, 6.4f);
        kit.Paint(color).Box(new Vector3(0f, 2.1f, 0.2f), new Vector3(2.5f, 2.5f, 2.2f), 0.16f, default, 0.96f, 0.86f);
        kit.Paint(color * 0.92f).Box(new Vector3(0f, 1.45f, 1.95f), new Vector3(1.9f, 1.25f, 1.8f), 0.18f, default, 0.92f, 0.94f);
        kit.Paint(GLASS).Panel(new Vector3(0f, 2.65f, 1.27f), new Vector3(0f, 0.12f, 1f), 2.05f, 0.85f);
        kit.Paint(STEEL).Panel(new Vector3(0f, 1.4f, 2.87f), Vector3.forward, 1.25f, 0.85f);
        kit.Paint(STEEL * 0.8f).Slab(0f, 0.65f, 2.85f, 2.4f, 0.35f, 0.25f);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(GLASS).Panel(new Vector3(side * 1.25f, 2.5f, 0.35f), Vector3.right * side, 1f, 0.8f);
            kit.Paint(STEEL * 1.1f).Bone(new Vector3(side * 1.05f, 1.2f, -1.15f), new Vector3(side * 1.05f, 4f, -1.15f), 0.11f, 0.11f, 6);
            foreach (float z in new[] { 2f, -2.2f, -3.4f }) Wheel(kit, side * 1.05f, z, 0.52f);
        }
    }

    /// <summary>The box of a semi truck. Its coupling is at 0 and it reaches backward.</summary>
    public static void Trailer(MeshKit kit, Color color, float length, bool isTorn)
    {
        float middle = -length * 0.5f;
        kit.Paint(color).Slab(0f, 2.55f, middle, 2.6f, 2.7f, length);
        kit.Paint(STEEL * 0.4f).Slab(0f, 1.1f, middle, 2.4f, 0.22f, length);
        int ribs = Mathf.RoundToInt(length / 1.4f);
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = 0; i <= ribs; i++) kit.Paint(kit.Vary(color * 0.8f, 0.08f)).Panel(new Vector3(side * 1.33f, 2.55f, -length * i / ribs * 0.98f - 0.1f), Vector3.right * side, 0.12f, 2.7f);
            if (isTorn) kit.Paint(DARK).Patch(Vector3.right * side, new Vector3(side * 1.35f, 1.6f, middle - 1.6f), new Vector3(side * 1.35f, 2.2f, middle + 1.7f), new Vector3(side * 1.35f, 3f, middle + 0.6f), new Vector3(side * 1.35f, 2.7f, middle - 1.1f));
            Wheel(kit, side * 1.05f, -length + 1.2f, 0.52f);
            Wheel(kit, side * 1.05f, -length + 2.4f, 0.52f);
        }
        kit.Paint(DARK).Panel(new Vector3(0f, 2.5f, -length - 0.02f), Vector3.back, 2.2f, 2.3f);
        kit.Paint(color * 0.75f).Slab(new Vector3(1.75f, 2.5f, -length - 0.5f), new Vector3(0.1f, 2.4f, 1.15f), new Vector3(0f, 32f, 0f));
    }

    private static void Wheel(MeshKit kit, float x, float z, float radius)
    {
        kit.Paint(TIRE).Lathe(new Vector3(x, radius, z), new Vector3(0f, 0f, 90f), Vector3.one, 8, false, new Vector2(radius, -0.2f), new Vector2(radius, 0.2f));
        kit.Paint(STEEL * 0.8f).Panel(new Vector3(x + Mathf.Sign(x) * 0.21f, radius, z), Vector3.right * Mathf.Sign(x), radius, radius, 45f);
    }
    #endregion

    // Plants
    #region
    public static void Tree(MeshKit kit, float high, Color leaves)
    {
        kit.Paint(WOOD * 0.8f).Bone(Vector3.zero, new Vector3(0.1f, high * 0.55f, 0f), high * 0.045f, high * 0.025f);
        for (int i = 0; i < 3; i++)
        {
            float size = high * (i == 0 ? 0.3f : kit.Range(0.18f, 0.24f)), angle = i * 2.4f + kit.Range(0f, 1.5f), off = i == 0 ? 0f : high * 0.2f;
            Leaves(kit, new Vector3(Mathf.Cos(angle) * off, high * (i == 0 ? 0.68f : kit.Range(0.5f, 0.64f)), Mathf.Sin(angle) * off), size, kit.Vary(leaves, 0.12f));
        }
    }

    public static void DeadTree(MeshKit kit, float high)
    {
        Color bark = new Color(0.3f, 0.26f, 0.23f);
        var fork = new Vector3(kit.Range(-0.3f, 0.3f), high * 0.45f, kit.Range(-0.3f, 0.3f));
        kit.Paint(bark).Bone(Vector3.zero, fork, high * 0.045f, high * 0.03f);
        for (int i = 0; i < 4; i++)
        {
            float angle = i * 1.6f + kit.Range(0f, 0.8f);
            Vector3 tip = fork + new Vector3(Mathf.Cos(angle) * high * 0.25f, high * kit.Range(0.25f, 0.5f), Mathf.Sin(angle) * high * 0.25f), knee = Vector3.Lerp(fork, tip, 0.5f) + Vector3.up * high * 0.03f;
            kit.Paint(kit.Vary(bark)).Bone(fork, tip, high * 0.022f, high * 0.006f, 4);
            kit.Bone(knee, knee + new Vector3(Mathf.Cos(angle + 1f), 0.9f, Mathf.Sin(angle + 1f)) * high * 0.13f, high * 0.012f, high * 0.004f, 3);
        }
    }

    public static void Bush(MeshKit kit, Vector3 at, float size, Color leaves) => Leaves(kit, at + Vector3.up * size * 0.45f, size, kit.Vary(leaves, 0.14f));

    private static void Leaves(MeshKit kit, Vector3 center, float size, Color color)
    {
        kit.Paint(color).Lathe(center, new Vector3(kit.Range(-14f, 14f), kit.Range(0f, 90f), kit.Range(-14f, 14f)), new Vector3(size, size * kit.Range(0.75f, 0.95f), size), 7, false,
            new Vector2(0.45f, -0.8f), new Vector2(0.95f, -0.25f), new Vector2(0.85f, 0.4f), new Vector2(0.35f, 0.9f));
    }

    public static void Tuft(MeshKit kit, Vector3 at, float high, Color color, int blades = 4)
    {
        for (int i = 0; i < blades; i++)
        {
            float angle = kit.Range(0f, 6.28f), tall = high * kit.Range(0.6f, 1.15f);
            Vector3 lean = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)), wide = new Vector3(-lean.z, 0f, lean.x) * high * 0.16f;
            kit.Paint(kit.Vary(color, 0.18f)).Patch(Vector3.up + lean, at - wide, at + wide, at + lean * tall * 0.5f + Vector3.up * tall);
        }
    }
    #endregion

    // Street furniture, in the piece's own space
    #region
    /// <summary>Posts with wires along Z. Some posts lean, and some wires have snapped.</summary>
    public static void WireFence(MeshKit kit, float x, float from, float to, float ground)
    {
        const float SPAN = 3.125f;
        int posts = Mathf.RoundToInt((to - from) / SPAN);
        for (int i = 0; i < posts; i++)
        {
            float z = from + i * SPAN;
            kit.Paint(kit.Vary(WOOD, 0.15f)).Slab(new Vector3(x, ground + 0.6f, z), new Vector3(0.15f, 1.3f, 0.15f), new Vector3(kit.Range(-5f, 5f), 0f, kit.Range(-6f, 6f)));
            for (int wire = 0; wire < 3; wire++)
            {
                if (kit.Range(0f, 1f) < 0.12f) continue;
                float y = ground + 0.4f + wire * 0.36f;
                kit.Paint(STEEL * 0.75f, NO_SHADOW).Bone(new Vector3(x, y, z), new Vector3(x, y, z + SPAN), 0.022f, 0.022f, 3);
            }
        }
    }

    /// <summary>White boards along Z, with gaps where the garden path runs or where someone broke through.</summary>
    public static void PicketFence(MeshKit kit, float x, float from, float to, float ground, float gapFrom, float gapTo, float broken = 0.08f)
    {
        const float STEP = 0.42f;
        var paint = new Color(0.56f, 0.55f, 0.51f);
        for (float z = from + STEP * 0.5f; z < to; z += STEP)
        {
            if (z > gapFrom && z < gapTo || kit.Range(0f, 1f) < broken) continue;
            float lean = kit.Range(0f, 1f) < broken ? kit.Range(-22f, 22f) : kit.Range(-2f, 2f), high = kit.Range(0.86f, 0.96f);
            kit.Paint(kit.Vary(paint, 0.08f)).Slab(new Vector3(x, ground + high * 0.5f, z), new Vector3(0.06f, high, 0.2f), new Vector3(lean, 0f, 0f));
        }
        void Rail(float a, float b)
        {
            if (b - a < 0.5f) return;
            foreach (float y in new[] { 0.3f, 0.7f }) kit.Paint(paint * 0.85f).Slab(x + 0.05f, ground + y, (a + b) * 0.5f, 0.05f, 0.09f, b - a);
        }
        Rail(from, Mathf.Clamp(gapFrom, from, to));
        Rail(Mathf.Clamp(gapTo, from, to), to);
    }

    public static void PowerPole(MeshKit kit, float x, float ground, float length)
    {
        const float HIGH = 7.5f;
        kit.Paint(WOOD * 0.85f).Bone(new Vector3(x, ground, 0f), new Vector3(x, HIGH, 0f), 0.17f, 0.12f, 6);
        kit.Paint(WOOD * 0.75f).Slab(x, HIGH - 0.5f, 0f, 2f, 0.16f, 0.16f);
        for (int side = -1; side <= 1; side += 2)
        {
            // Both ends meet at the seam, so the wires run on from piece to piece.
            Vector3 top = new Vector3(x + side * 0.85f, HIGH - 0.35f, 0f), sag = Vector3.down * 0.7f;
            kit.Paint(DARK * 1.5f, NO_SHADOW).Bone(top, top + sag + Vector3.forward * length * 0.5f, 0.025f, 0.025f, 3);
            kit.Bone(top, top + sag + Vector3.back * length * 0.5f, 0.025f, 0.025f, 3);
        }
    }

    public static void Mailbox(MeshKit kit, Color color, float lean)
    {
        kit.Paint(WOOD).Slab(new Vector3(0f, 0.5f, 0f), new Vector3(0.12f, 1.1f, 0.12f), new Vector3(0f, 0f, lean));
        float shift = -Mathf.Sin(lean * Mathf.Deg2Rad) * 0.6f;
        kit.Paint(color).Brick(new Vector3(shift, 1.18f, 0.05f), new Vector3(0.3f, 0.34f, 0.6f), 0.09f, new Vector3(0f, 0f, lean));
        kit.Paint(DARK).Panel(new Vector3(shift, 1.15f, 0.37f), Vector3.forward, 0.22f, 0.22f);
    }

    /// <summary>Papers, cans and boxes, scattered between two distances from the road.</summary>
    public static void Litter(MeshKit kit, int side, float near, float far, float ground, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 at = new Vector3(side * kit.Range(near, far), ground, kit.Range(-12f, 12f)), turn = new Vector3(0f, kit.Range(0f, 180f), 0f);
            float kind = kit.Range(0f, 1f);
            if (kind < 0.55f) kit.Paint(kit.Vary(PAPER, 0.15f)).Slab(at + Vector3.up * 0.02f, new Vector3(0.3f, 0.03f, 0.22f), turn);
            else if (kind < 0.8f) kit.Paint(kit.Vary(PLANK, 0.15f)).Slab(at + Vector3.up * 0.16f, new Vector3(0.45f, 0.32f, 0.36f), turn);
            else kit.Paint(DARK * 2f).Brick(at + Vector3.up * 0.2f, new Vector3(0.55f, 0.42f, 0.5f), 0.16f, turn, 0.6f, 0.6f);
        }
    }

    public static void Suitcase(MeshKit kit, Vector3 at, Color color, float yaw, bool isOpen)
    {
        if (!isOpen)
        {
            kit.Paint(color).Brick(at + Vector3.up * 0.32f, new Vector3(0.75f, 0.6f, 0.26f), 0.06f, new Vector3(0f, yaw, 0f));
            kit.Paint(DARK).Slab(at + Vector3.up * 0.66f, new Vector3(0.24f, 0.08f, 0.06f), new Vector3(0f, yaw, 0f));
            return;
        }
        kit.Paint(color).Slab(at + Vector3.up * 0.09f, new Vector3(0.8f, 0.18f, 0.55f), new Vector3(0f, yaw, 0f));
        kit.Paint(color * 0.8f).Slab(at + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 0.3f, -0.34f), new Vector3(0.8f, 0.5f, 0.1f), new Vector3(-20f, yaw, 0f));
        for (int i = 0; i < 4; i++)
        {
            Color cloth = i % 2 == 0 ? new Color(0.5f, 0.42f, 0.45f) : new Color(0.32f, 0.42f, 0.5f);
            kit.Paint(cloth).Slab(at + new Vector3(kit.Range(-0.8f, 0.8f), 0.04f, kit.Range(-0.8f, 0.8f)), new Vector3(0.4f, 0.07f, 0.3f), new Vector3(0f, kit.Range(0f, 180f), 0f));
        }
    }
    #endregion
}
