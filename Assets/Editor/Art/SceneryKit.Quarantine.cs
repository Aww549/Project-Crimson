using UnityEngine;

/// <summary>Quarantine: convoys, checkpoints, hospitals and what the city became. The cross is pale on teal, because the red one is protected by law.</summary>
public static partial class SceneryKit
{
    public static readonly Color TEAL = new Color(0.17f, 0.35f, 0.36f), LINEN = new Color(0.58f, 0.57f, 0.52f), CANVAS = new Color(0.37f, 0.38f, 0.3f), IVY = new Color(0.22f, 0.33f, 0.16f);
    private static readonly Color COLD = new Color(0.6f, 0.66f, 0.68f);

    // Signs and small things
    #region
    public static void Cross(MeshKit kit, Vector3 at, Vector3 normal, float size, Color color)
    {
        kit.Paint(color).Panel(at, normal, size, size * 0.32f).Panel(at + normal * 0.004f, normal, size * 0.32f, size);
    }

    /// <summary>A bed on wheels, its head toward -Z.</summary>
    public static void Bed(MeshKit kit, Vector3 at, float yaw, float tip = 0f)
    {
        var turn = new Vector3(0f, yaw, tip);
        Vector3 On(float x, float y, float z) => at + Quaternion.Euler(turn) * new Vector3(x, y, z);
        kit.Paint(LINEN).Slab(On(0f, 0.68f, 0f), new Vector3(0.95f, 0.2f, 2f), turn);
        kit.Paint(GRAY_TEAL * 1.25f).Slab(On(0f, 0.8f, 0.35f), new Vector3(1f, 0.08f, 1.2f), turn);
        kit.Paint(LINEN * 1.1f).Slab(On(0f, 0.86f, -0.72f), new Vector3(0.65f, 0.14f, 0.38f), turn);
        kit.Paint(STEEL * 0.9f).Slab(On(0f, 0.85f, -1.05f), new Vector3(1f, 0.75f, 0.07f), turn).Slab(On(0f, 0.72f, 1.05f), new Vector3(1f, 0.5f, 0.07f), turn).Slab(On(0f, 0.5f, 0f), new Vector3(0.85f, 0.1f, 1.9f), turn);
        for (int i = 0; i < 4; i++) kit.Paint(STEEL * 0.7f).Slab(On(i % 2 * 0.8f - 0.4f, 0.23f, i / 2 * 1.8f - 0.9f), new Vector3(0.08f, 0.46f, 0.08f), turn);
    }

    public static void Wheelchair(MeshKit kit, Vector3 at, float yaw, float tip = 0f)
    {
        var turn = new Vector3(0f, yaw, tip);
        Vector3 On(float x, float y, float z) => at + Quaternion.Euler(turn) * new Vector3(x, y, z);
        kit.Paint(TEAL * 1.1f).Slab(On(0f, 0.55f, 0f), new Vector3(0.55f, 0.1f, 0.55f), turn).Slab(On(0f, 0.95f, -0.3f), new Vector3(0.55f, 0.75f, 0.08f), turn);
        kit.Paint(STEEL).Slab(On(0f, 0.2f, 0.6f), new Vector3(0.5f, 0.06f, 0.25f), turn);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(DARK * 2f).Lathe(On(side * 0.36f, 0.36f, -0.05f), new Vector3(0f, yaw, 90f + tip), Vector3.one, 9, false, new Vector2(0.36f, -0.03f), new Vector2(0.36f, 0.03f));
            kit.Paint(STEEL).Slab(On(side * 0.4f, 0.36f, -0.05f), new Vector3(0.03f, 0.42f, 0.42f), turn).Slab(On(side * 0.3f, 0.8f, 0f), new Vector3(0.06f, 0.05f, 0.5f), turn);
        }
    }

    /// <summary>Boxes of medicine: cream with a teal band.</summary>
    public static void MedCrate(MeshKit kit, Vector3 at, float yaw, float size = 0.8f, bool isOpen = false)
    {
        var turn = new Vector3(0f, yaw, 0f);
        kit.Paint(kit.Vary(LINEN * 0.95f, 0.08f)).Slab(at + Vector3.up * size * 0.4f, new Vector3(size * 1.25f, size * 0.8f, size), turn);
        kit.Paint(TEAL).Slab(at + Vector3.up * size * 0.4f, new Vector3(size * 1.27f, size * 0.24f, size * 1.02f), turn);
        if (isOpen) kit.Paint(DARK).Panel(at + Vector3.up * (size * 0.8f + 0.02f), Vector3.up, size * 0.7f, size * 0.7f, -yaw);
        else Cross(kit, at + Vector3.up * (size * 0.8f + 0.02f), Vector3.up, size * 0.5f, TEAL);
    }

    public static void MedStack(MeshKit kit, float wide, int rows)
    {
        int count = Mathf.RoundToInt(wide / 1.1f);
        for (int row = 0; row < rows; row++) for (int i = 0; i < count - row; i++) MedCrate(kit, new Vector3((i - (count - row - 1) * 0.5f) * 1.1f, row * 0.64f, kit.Range(-0.08f, 0.08f)), kit.Range(-6f, 6f));
    }

    /// <summary>A guard's shield, still standing against a sandbag or a helmet.</summary>
    public static void RiotShield(MeshKit kit, Vector3 at, float yaw, float lean = -14f)
    {
        var turn = new Vector3(lean, yaw, 0f);
        Quaternion way = Quaternion.Euler(turn);
        kit.Paint(DARK * 3f).Slab(at + Vector3.up * 0.62f, new Vector3(0.74f, 1.24f, 0.07f), turn);
        Vector3 front = way * Vector3.forward;
        kit.Paint(new Color(0.33f, 0.4f, 0.42f)).Panel(at + Vector3.up * 0.62f + way * new Vector3(0f, 0.3f, 0.05f), front, 0.6f, 0.4f, 0f);
        kit.Paint(LINEN).Panel(at + Vector3.up * 0.62f + way * new Vector3(0f, -0.12f, 0.05f), front, 0.66f, 0.16f);
    }

    /// <summary>A steel barrier for crowds, along X.</summary>
    public static void CrowdBarrier(MeshKit kit, Vector3 at, float yaw, float fall = 0f)
    {
        var turn = new Vector3(fall, yaw, 0f);
        Vector3 On(float x, float y) => at + Quaternion.Euler(turn) * new Vector3(x, y, 0f);
        kit.Paint(STEEL).Slab(On(0f, 1.05f), new Vector3(2.2f, 0.07f, 0.07f), turn).Slab(On(0f, 0.25f), new Vector3(2.2f, 0.06f, 0.06f), turn);
        for (int i = 0; i < 6; i++) kit.Slab(On(-1.05f + i * 0.42f, 0.62f), new Vector3(0.05f, i % 5 == 0 ? 1.2f : 0.8f, 0.05f), turn);
    }

    public static void Shoes(MeshKit kit, Vector3 at, Color color)
    {
        float yaw = kit.Range(0f, 360f);
        for (int i = -1; i <= 1; i += 2) kit.Paint(color).Slab(at + Quaternion.Euler(0f, yaw, 0f) * new Vector3(i * 0.14f, 0.07f, kit.Range(-0.1f, 0.1f)), new Vector3(0.14f, 0.15f, 0.36f), new Vector3(0f, yaw + i * 9f, 0f));
    }
    #endregion

    // Vehicles
    #region
    /// <summary>A medicine truck of Sanctuary's convoys. 0 is closed, 1 open and empty. Etched ones were spat at.</summary>
    public static void ConvoyTruck(MeshKit kit, int state, bool isEtched = false)
    {
        kit.Paint(STEEL * 0.35f).Slab(0f, 0.72f, -0.3f, 1.5f, 0.3f, 7.4f);
        kit.Paint(LINEN).Slab(0f, 2.2f, -1.2f, 2.5f, 2.6f, 5.2f);
        kit.Paint(LINEN * 0.85f).Box(new Vector3(0f, 1.6f, 2.55f), new Vector3(2.3f, 1.9f, 1.9f), 0.16f, default, 0.94f, 0.8f);
        kit.Paint(GLASS).Panel(new Vector3(0f, 2f, 3.42f), new Vector3(0f, 0.2f, 1f), 1.85f, 0.75f);
        kit.Paint(STEEL * 0.8f).Panel(new Vector3(0f, 1.15f, 3.53f), Vector3.forward, 1.3f, 0.45f).Slab(0f, 0.72f, 3.5f, 2.2f, 0.26f, 0.2f);
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 normal = Vector3.right * side;
            kit.Paint(TEAL).Panel(new Vector3(side * 1.27f, 1.5f, -1.2f), normal, 5.2f, 0.5f);
            Cross(kit, new Vector3(side * 1.28f, 2.6f, -1.2f), normal, 1.15f, TEAL);
            kit.Paint(GLASS).Panel(new Vector3(side * 1.15f, 2f, 2.6f), normal, 0.9f, 0.65f);
            foreach (float z in new[] { 2.5f, -2.9f }) Wheel(kit, side * 1.02f, z, 0.5f);
            if (!isEtched) continue;
            // Paint eaten away, and the pale metal under it, in streaks that ran down.
            for (int i = 0; i < 3; i++)
            {
                float z = kit.Range(-3.2f, 0.8f), y = kit.Range(1.9f, 3.1f), high = kit.Range(0.7f, 1.4f);
                kit.Paint(RUST * 0.8f).Panel(new Vector3(side * 1.29f, y - high * 0.3f, z), normal, 0.8f, high);
                kit.Paint(new Color(0.48f, 0.5f, 0.34f)).Panel(new Vector3(side * 1.3f, y, z), normal, 0.55f, high * 0.6f, 20f);
            }
        }
        kit.Paint(state == 1 ? DARK : LINEN * 0.75f).Panel(new Vector3(0f, 2.2f, -3.82f), Vector3.back, 2.2f, 2.3f);
        if (state == 1) for (int side = -1; side <= 1; side += 2) kit.Paint(LINEN * 0.8f).Slab(new Vector3(side * 1.55f, 2.2f, -4.3f), new Vector3(0.08f, 2.4f, 1.15f), new Vector3(0f, side * -32f, 0f));
    }

    public static void Ambulance(MeshKit kit, bool isOpen)
    {
        kit.Paint(LINEN).Slab(0f, 1.65f, -0.75f, 2f, 1.9f, 3.5f);
        kit.Paint(LINEN * 0.92f).Box(new Vector3(0f, 1.2f, 1.75f), new Vector3(1.9f, 1.15f, 1.7f), 0.15f, default, 0.92f, 0.72f);
        kit.Paint(GLASS).Panel(new Vector3(0f, 1.85f, 1.05f), new Vector3(0f, 0.4f, 1f), 1.6f, 0.6f);
        kit.Paint(TEAL * 1.1f).Slab(0f, 2.7f, 0.7f, 1.3f, 0.2f, 0.32f);
        kit.Paint(STEEL * 0.6f).Slab(0f, 0.6f, 2.55f, 1.8f, 0.22f, 0.2f);
        Cross(kit, new Vector3(0f, 2.62f, -0.9f), Vector3.up, 1.2f, TEAL);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(TEAL).Panel(new Vector3(side * 1.02f, 1.15f, -0.75f), Vector3.right * side, 3.5f, 0.32f);
            Cross(kit, new Vector3(side * 1.02f, 1.95f, -0.9f), Vector3.right * side, 0.85f, TEAL);
            foreach (float z in new[] { 1.6f, -1.6f }) Wheel(kit, side * 0.85f, z, 0.4f);
        }
        kit.Paint(isOpen ? DARK : LINEN * 0.75f).Panel(new Vector3(0f, 1.65f, -2.52f), Vector3.back, 1.7f, 1.7f);
        if (isOpen) for (int side = -1; side <= 1; side += 2) kit.Paint(LINEN * 0.8f).Slab(new Vector3(side * 1.25f, 1.65f, -2.9f), new Vector3(0.07f, 1.7f, 0.85f), new Vector3(0f, side * -30f, 0f));
    }
    #endregion

    // Checkpoints and camps
    #region
    /// <summary>A canvas tent. Its open end faces +Z. Fall is how far it has collapsed, from 0 to 1.</summary>
    public static void Tent(MeshKit kit, float wide, float deep, Color cloth, bool hasCross, float fall = 0f, float glow = 0f)
    {
        const int BAYS = 4;
        float eave = 1.7f * (1f - fall * 0.7f), half = wide * 0.5f;
        Vector3[] left = new Vector3[BAYS + 1], top = new Vector3[BAYS + 1], right = new Vector3[BAYS + 1];
        for (int i = 0; i <= BAYS; i++)
        {
            float z = deep * (0.5f - i / (float)BAYS), sag = i % 2 == 1 ? 0.14f + fall * kit.Range(0.4f, 1.3f) : fall * kit.Range(0f, 0.5f);
            left[i] = new Vector3(-half, eave - sag * 0.4f, z);
            right[i] = new Vector3(half, eave - sag * 0.4f, z);
            top[i] = new Vector3(kit.Range(-0.5f, 0.5f) * fall, Mathf.Max(0.5f, eave + wide * 0.26f - sag), z);
        }
        for (int i = 0; i < BAYS; i++)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 a = side < 0 ? left[i] : right[i], b = side < 0 ? left[i + 1] : right[i + 1], over = new Vector3(side * 0.25f, -0.12f, 0f);
                kit.Paint(kit.Vary(cloth, 0.07f)).Patch(new Vector3(side, 2f, 0f), a + over, b + over, top[i + 1]).Patch(new Vector3(side, 2f, 0f), a + over, top[i + 1], top[i]);
                kit.Paint(kit.Vary(cloth * 0.8f, 0.05f)).Patch(Vector3.right * side, new Vector3(side * half * 1.08f, 0f, a.z), new Vector3(side * half * 1.08f, 0f, b.z), b, a);
            }
        }
        kit.Paint(cloth * 0.75f).Patch(Vector3.back, new Vector3(-half, 0f, -deep * 0.5f), new Vector3(half, 0f, -deep * 0.5f), right[BAYS], top[BAYS], left[BAYS]);
        kit.Paint(cloth * 0.85f).Patch(Vector3.forward, new Vector3(-half, 0f, deep * 0.5f), new Vector3(half, 0f, deep * 0.5f), right[0], top[0], left[0]);
        if (fall < 0.4f)
        {
            Vector3 door = new Vector3(0f, 0f, deep * 0.5f + 0.03f);
            kit.Paint(glow > 0f ? COLD * 0.7f : DARK, glow).Patch(Vector3.forward, door + Vector3.left * wide * 0.2f, door + Vector3.right * wide * 0.2f, door + new Vector3(wide * 0.07f, eave * 1.15f, 0f), door + new Vector3(-wide * 0.07f, eave * 1.15f, 0f));
            for (int side = -1; side <= 1; side += 2) kit.Paint(WOOD).Bone(new Vector3(side * half, eave, deep * 0.5f), new Vector3(side * (half + 0.9f), 0f, deep * 0.5f + 0.7f), 0.03f, 0.03f, 3);
        }
        if (!hasCross) return;
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 a = side < 0 ? left[2] : right[2], normal = new Vector3(side * (top[2].y - a.y), half, 0f).normalized;
            Cross(kit, (a + top[2]) * 0.5f + normal * 0.16f, normal, Mathf.Min(1.5f, wide * 0.3f), TEAL);
        }
    }

    /// <summary>A guard tower whose lamps look at the road.</summary>
    public static void Watchtower(MeshKit kit, float high, Color wall, float glow)
    {
        for (int x = -1; x <= 1; x += 2)
        {
            for (int z = -1; z <= 1; z += 2) kit.Paint(STEEL * 0.6f).Bone(new Vector3(x * 1.35f, 0f, z * 1.35f), new Vector3(x * 1.05f, high, z * 1.05f), 0.12f, 0.1f, 4);
            for (int i = 0; i < 2; i++)
            {
                float low = high * (0.08f + i * 0.45f), top = low + high * 0.42f;
                kit.Paint(STEEL * 0.5f).Bone(new Vector3(-1.25f, low, x * 1.25f), new Vector3(1.15f, top, x * 1.15f), 0.05f, 0.05f, 3).Bone(new Vector3(x * 1.25f, low, 1.25f), new Vector3(x * 1.15f, top, -1.15f), 0.05f, 0.05f, 3);
            }
        }
        kit.Paint(wall * 0.7f).Slab(0f, high, 0f, 3.1f, 0.2f, 3.1f);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(kit.Vary(wall, 0.05f)).Slab(0f, high + 0.6f, side * 1.45f, 3f, 1.1f, 0.12f).Slab(side * 1.45f, high + 0.6f, 0f, 0.12f, 1.1f, 3f);
            for (int z = -1; z <= 1; z += 2) kit.Paint(STEEL * 0.6f).Slab(side * 1.35f, high + 1.6f, z * 1.35f, 0.13f, 1.2f, 0.13f);
        }
        kit.Paint(DARK * 1.4f).Slab(0f, high + 1.3f, 0f, 2.6f, 0.05f, 2.6f);
        kit.Paint(wall * 0.6f).Brick(new Vector3(0f, high + 2.4f, 0f), new Vector3(3.7f, 0.45f, 3.7f), 0.05f, default, 0.45f, 0.45f);
        for (int i = -1; i <= 1; i += 2)
        {
            kit.Paint(STEEL * 0.45f).Slab(new Vector3(i * 0.85f, high + 1.35f, 1.65f), new Vector3(0.7f, 0.65f, 0.35f), new Vector3(28f, 0f, 0f));
            kit.Paint(glow > 0f ? COLD : GLASS, glow).Panel(new Vector3(i * 0.85f, high + 1.27f, 1.87f), new Vector3(0f, -0.3f, 0.95f), 0.58f, 0.52f);
        }
    }

    /// <summary>Concrete wall segments along Z, in the piece's own space, with a coil of wire on top.</summary>
    public static void ConcreteWall(MeshKit kit, float x, float from, float to, float high, Color color, int missing = -1)
    {
        kit.At(Vector3.zero);
        int count = Mathf.RoundToInt((to - from) / 2.5f);
        float step = (to - from) / count, inward = -Mathf.Sign(x);
        for (int i = 0; i < count; i++)
        {
            float z = from + (i + 0.5f) * step;
            if (i == missing)
            {
                kit.Paint(color * 0.9f).Slab(new Vector3(x - inward * 1.6f, 0.35f, z), new Vector3(high * 0.8f, 0.45f, step * 0.9f), new Vector3(0f, 12f, 6f));
                continue;
            }
            kit.Paint(kit.Vary(color, 0.06f)).Slab(new Vector3(x, high * 0.5f, z), new Vector3(0.42f, high, step * 0.965f), new Vector3(0f, 0f, kit.Range(-0.8f, 0.8f)));
            kit.Paint(kit.Vary(color * 0.85f, 0.05f)).Brick(new Vector3(x, 0.3f, z), new Vector3(1.4f, 0.6f, step * 0.965f), 0.2f);
            kit.Paint(color * 0.72f).Panel(new Vector3(x + inward * 0.23f, high * kit.Range(0.62f, 0.75f), z + kit.Range(-0.6f, 0.6f)), Vector3.right * inward, 0.3f, high * 0.45f);
            Coil(kit, new Vector3(x, high + 0.25f, z - step * 0.5f), step);
        }
    }

    private static void Coil(MeshKit kit, Vector3 from, float length)
    {
        const int TURNS = 4;
        for (int i = 0; i < TURNS; i++)
        {
            Vector3 On(int at) => from + new Vector3(Mathf.Cos(at * 2.1f) * 0.28f, Mathf.Sin(at * 2.1f) * 0.28f, length * at / TURNS);
            kit.Paint(STEEL * 0.75f, NO_SHADOW).Bone(On(i), On(i + 1), 0.022f, 0.022f, 3);
        }
    }

    /// <summary>A chain fence with arms and wire on the side away from the road. It was put up to keep people in.</summary>
    public static void WardFence(MeshKit kit, float x, float ground, float cut)
    {
        ChainFence(kit, x, -12.5f, 12.5f, ground, cut);
        float away = Mathf.Sign(x);
        for (int i = 0; i < 8; i++) kit.Paint(STEEL * 0.8f).Bone(new Vector3(x, ground + 2.1f, -12.5f + i * 3.125f), new Vector3(x + away * 0.65f, ground + 2.65f, -12.5f + i * 3.125f), 0.05f, 0.04f, 3);
        for (int i = 1; i <= 2; i++) kit.Paint(STEEL * 0.6f, NO_SHADOW).Bone(new Vector3(x + away * 0.32f * i, ground + 2.1f + 0.27f * i, -12.5f), new Vector3(x + away * 0.32f * i, ground + 2.1f + 0.27f * i, 12.5f), 0.02f, 0.02f, 3);
    }

    /// <summary>A fence that a crowd walked over. All of it lies toward +Z, up the road.</summary>
    public static void TrampledFence(MeshKit kit, float x, float ground)
    {
        const float SPAN = 3.125f;
        kit.At(Vector3.zero);
        for (int i = 0; i < 8; i++)
        {
            float z = -12.5f + i * SPAN, fall = kit.Range(62f, 80f), wide = kit.Range(-0.3f, 0.3f);
            Vector3 foot = new Vector3(x, ground, z), top = foot + Quaternion.Euler(fall, 0f, 0f) * Vector3.up * 2f + Vector3.right * wide;
            kit.Paint(STEEL * 0.8f).Bone(foot, top, 0.06f, 0.05f, 4);
            kit.Paint(STEEL * 0.6f, NO_SHADOW);
            for (int wire = 0; wire < 3; wire++) kit.Bone(Vector3.Lerp(foot, top, 0.3f + wire * 0.33f), foot + new Vector3(wide, 0.12f + wire * 0.1f, SPAN + 0.5f + wire * 0.6f), 0.02f, 0.02f, 3);
        }
    }

    /// <summary>A mast with four horns. The Siren's voice came out of these.</summary>
    public static void SpeakerMast(MeshKit kit, float high, float glow)
    {
        kit.Paint(STEEL * 0.55f).Bone(Vector3.zero, Vector3.up * high, 0.2f, 0.12f, 5).Slab(0f, 0.25f, 0f, 1.1f, 0.5f, 1.1f);
        for (int level = 0; level < 2; level++)
        {
            float y = high - 0.5f - level * 1.35f;
            for (int i = 0; i < 4; i++)
            {
                var way = new Vector3(0f, level * 45f + i * 90f, 0f);
                Vector3 off = Quaternion.Euler(way) * Vector3.forward;
                kit.Paint(kit.Vary(LINEN * 0.72f, 0.06f)).Lathe(Vector3.up * y + off * 0.25f, new Vector3(90f, way.y, 0f), Vector3.one, 7, false, new Vector2(0.12f, 0f), new Vector2(0.2f, 0.4f), new Vector2(0.55f, 0.95f));
                kit.Paint(DARK).Lathe(Vector3.up * y + off * 1.18f, new Vector3(90f, way.y, 0f), Vector3.one, 7, false, new Vector2(0.5f, 0f), new Vector2(0.48f, 0.01f));
            }
        }
        kit.Paint(glow > 0f ? COLD : GLASS, glow).Slab(0f, high + 0.12f, 0f, 0.34f, 0.3f, 0.34f);
        kit.Paint(DARK * 2f).Slab(0f, 1.4f, 0.28f, 0.6f, 0.9f, 0.35f);
    }

    public static void RadioTower(MeshKit kit, float high, float glow)
    {
        for (int i = 0; i < 3; i++)
        {
            float angle = i * 2.094f, next = angle + 2.094f;
            Vector3 Leg(float around, float share) => new Vector3(Mathf.Cos(around), 0f, Mathf.Sin(around)) * Mathf.Lerp(1.5f, 0.25f, share) + Vector3.up * high * share;
            kit.Paint(STEEL * 0.6f).Bone(Leg(angle, 0f), Leg(angle, 1f), 0.11f, 0.07f, 4);
            for (int level = 0; level < 6; level++) kit.Paint(level % 2 == 0 ? FADED_RED : LINEN * 0.8f).Bone(Leg(angle, level / 6f), Leg(next, (level + 1) / 6f), 0.05f, 0.05f, 3);
        }
        kit.Paint(LINEN * 0.75f).Lathe(new Vector3(0f, high * 0.7f, 0.6f), new Vector3(70f, 20f, 0f), Vector3.one, 9, false, new Vector2(0.15f, 0f), new Vector2(0.75f, 0.15f), new Vector2(1.05f, 0.42f));
        kit.Paint(glow > 0f ? COLD : GLASS, glow).Slab(0f, high + 0.2f, 0f, 0.3f, 0.4f, 0.3f);
    }

    /// <summary>A generator on a skid, with its cables.</summary>
    public static void Generator(MeshKit kit, Color color)
    {
        kit.Paint(color).Brick(new Vector3(0f, 1f, 0f), new Vector3(3.2f, 1.6f, 1.5f), 0.12f);
        kit.Paint(DARK * 1.8f).Slab(0f, 0.12f, 0f, 3.5f, 0.24f, 1.7f);
        for (int i = 0; i < 4; i++) kit.Paint(DARK * 1.5f).Panel(new Vector3(-0.7f + i * 0.35f, 1f, 0.77f), Vector3.forward, 0.2f, 0.9f);
        kit.Paint(STEEL * 0.6f).Bone(new Vector3(1.1f, 1.7f, -0.3f), new Vector3(1.1f, 2.6f, -0.3f), 0.12f, 0.12f, 5);
        for (int i = 0; i < 2; i++) kit.Paint(DARK * 1.8f).Bone(new Vector3(-1f + i, 0.2f, 0.8f), new Vector3(-2.2f + i * 0.4f, 0.05f, 2.8f), 0.07f, 0.07f, 4);
    }
    #endregion

    // City
    #region
    /// <summary>
    /// An apartment house, its front toward +Z. Boarded is the share of windows with planks. Broken takes a corner off the top.
    /// </summary>
    public static void Apartments(MeshKit kit, float wide, int floors, float deep, Color wall, float boarded, bool isBroken = false, float glow = 0f)
    {
        const float FLOOR = 2.9f;
        float high = floors * FLOOR + 0.5f, front = deep * 0.5f;
        int columns = Mathf.RoundToInt(wide / 2.6f);
        float step = wide / columns;
        if (isBroken)
        {
            float cut = step * 2f;
            kit.Paint(wall).Slab(-cut * 0.5f, high * 0.5f, 0f, wide - cut, high, deep).Slab(wide * 0.5f - cut * 0.5f, (high - FLOOR) * 0.5f, 0f, cut, high - FLOOR, deep);
            kit.Paint(wall * 0.5f).Panel(new Vector3(wide * 0.5f - cut * 0.5f, high - FLOOR + 0.02f, 0f), Vector3.up, cut, deep);
            for (int i = 0; i < 6; i++) kit.Paint(kit.Vary(wall * 0.85f, 0.15f)).Slab(new Vector3(wide * 0.5f - kit.Range(0.2f, cut), high - FLOOR + 0.3f, kit.Range(-front, front) * 0.9f), new Vector3(0.9f, kit.Range(0.4f, 1.5f), 0.7f), new Vector3(kit.Range(-15f, 15f), kit.Range(0f, 90f), kit.Range(-15f, 15f)));
        }
        else kit.Paint(wall).Slab(0f, high * 0.5f, 0f, wide, high, deep);
        float roof = isBroken ? wide - step * 2f : wide, middle = (roof - wide) * 0.5f;
        kit.Paint(wall * 0.5f).Panel(new Vector3(middle, high + 0.01f, 0f), Vector3.up, roof, deep);
        for (int side = -1; side <= 1; side += 2) kit.Paint(wall * 0.8f).Slab(middle, high + 0.15f, side * front, roof + 0.3f, 0.5f, 0.35f);
        kit.Paint(wall * 0.65f).Slab(middle - roof * 0.2f, high + 0.9f, 0f, 1.6f, 1.7f, 1.6f);

        for (int floor = 0; floor < floors; floor++)
        {
            if (floor > 0) kit.Paint(wall * 0.82f).Panel(new Vector3(0f, floor * FLOOR + 0.35f, front + 0.02f), Vector3.forward, wide, 0.2f);
            for (int i = 0; i < columns; i++)
            {
                if (isBroken && floor == floors - 1 && i >= columns - 2) continue;
                var at = new Vector3(-wide * 0.5f + (i + 0.5f) * step, floor * FLOOR + 1.75f, front);
                if (floor == 0 && i == columns / 2)
                {
                    Door(kit, new Vector3(at.x, 0f, front), Vector3.forward, TEAL * 0.8f, 1, false);
                    continue;
                }
                float roll = kit.Range(0f, 1f);
                bool isLit = glow > 0f && roll > 0.72f;
                kit.Paint(wall * 1.18f).Panel(at + Vector3.forward * 0.03f, Vector3.forward, 1.45f, 1.6f);
                kit.Paint(isLit ? COLD * 0.6f : roll > 0.5f ? DARK : GLASS * 1.2f, isLit ? glow : 0f).Panel(at + Vector3.forward * 0.05f, Vector3.forward, 1.2f, 1.36f);
                if (roll < boarded) for (int plank = 0; plank < 2; plank++) kit.Paint(kit.Vary(PLANK * 0.85f, 0.18f)).Panel(at + new Vector3(0f, plank * 0.6f - 0.3f, 0.08f + plank * 0.01f), Vector3.forward, 1.6f, 0.32f, kit.Range(-9f, 9f));
                else if (floor > 0 && i % 2 == 0)
                {
                    kit.Paint(wall * 0.7f).Slab(at.x, floor * FLOOR + 0.75f, front + 0.5f, 1.9f, 0.14f, 1f);
                    kit.Paint(STEEL * 0.55f).Slab(at.x, floor * FLOOR + 1.6f, front + 0.96f, 1.9f, 0.07f, 0.07f);
                    for (int bar = 0; bar < 4; bar++) kit.Slab(at.x - 0.9f + bar * 0.6f, floor * FLOOR + 1.2f, front + 0.96f, 0.05f, 0.8f, 0.05f);
                }
            }
        }
    }

    /// <summary>A hospital wing: bands of windows, and a covered door under the cross.</summary>
    public static void HospitalWing(MeshKit kit, float wide, int floors, float deep, Color wall, float glow, bool isSealed, bool hasDoor = true)
    {
        const float FLOOR = 3f;
        float high = floors * FLOOR + 0.4f, front = deep * 0.5f;
        kit.Paint(wall).Slab(0f, high * 0.5f, 0f, wide, high, deep);
        kit.Paint(wall * 0.5f).Panel(new Vector3(0f, high + 0.01f, 0f), Vector3.up, wide, deep);
        for (int side = -1; side <= 1; side += 2) kit.Paint(wall * 0.88f).Slab(0f, high + 0.12f, side * front, wide + 0.3f, 0.6f, 0.4f).Slab(side * wide * 0.5f, high + 0.12f, 0f, 0.4f, 0.6f, deep);
        kit.Paint(STEEL * 0.8f).Slab(wide * 0.25f, high + 0.7f, 0f, 2.4f, 1.2f, 1.6f).Slab(-wide * 0.3f, high + 0.5f, -deep * 0.1f, 1.4f, 0.8f, 1.4f);
        int panes = Mathf.RoundToInt(wide / 1.5f);
        for (int floor = 0; floor < floors; floor++)
        {
            float y = floor * FLOOR + 1.85f, lit = glow > 0f && kit.Range(0f, 1f) < 0.6f ? glow : 0f; // Whole floors are dark.
            kit.Paint(TEAL * 0.75f).Panel(new Vector3(0f, y - 1.15f, front + 0.03f), Vector3.forward, wide, 0.3f);
            if (floor == 0 && hasDoor)
            {
                float reach = wide * 0.5f - 3f;
                for (int side = -1; side <= 1; side += 2) Panes(kit, new Vector3(side * (3f + reach * 0.5f), y, front), Vector3.forward, reach * 0.9f, 1.4f, Mathf.Max(2, panes / 3), lit);
            }
            else Panes(kit, new Vector3(0f, y, front), Vector3.forward, wide * 0.93f, 1.4f, panes, lit);
            if (!isSealed) continue;
            for (int i = 0; i < panes / 3; i++) kit.Paint(kit.Vary(LINEN * 0.7f, 0.08f)).Panel(new Vector3(kit.Range(-0.44f, 0.44f) * wide, y, front + 0.1f), Vector3.forward, 1.6f, 1.6f, kit.Range(-3f, 3f));
        }
        if (!hasDoor) return;
        kit.Paint(wall * 0.9f).Slab(0f, 3.05f, front + 1.5f, 6f, 0.4f, 3.2f);
        for (int side = -1; side <= 1; side += 2) kit.Paint(wall * 0.75f).Slab(side * 2.6f, 1.45f, front + 2.7f, 0.35f, 2.9f, 0.35f);
        kit.Paint(DARK).Panel(new Vector3(0f, 1.3f, front + 0.05f), Vector3.forward, 3.2f, 2.6f);
        if (isSealed) for (int i = 0; i < 3; i++) kit.Paint(kit.Vary(PLANK, 0.12f)).Panel(new Vector3(0f, 0.6f + i * 0.8f, front + 0.1f + i * 0.01f), Vector3.forward, 3.5f, 0.32f, kit.Range(-7f, 7f));
        kit.Paint(TEAL).Slab(0f, 4.3f, front + 2.9f, 2f, 2f, 0.2f);
        Cross(kit, new Vector3(0f, 4.3f, front + 3.02f), Vector3.forward, 1.4f, LINEN * 1.1f);
    }

    /// <summary>A lamp beside the road, its arm along the road.</summary>
    public static void Streetlight(MeshKit kit, float high, float glow, bool isWarm)
    {
        kit.Paint(STEEL * 0.55f).Bone(Vector3.zero, Vector3.up * high, 0.13f, 0.08f, 5).Bone(Vector3.up * (high - 0.05f), new Vector3(0f, high + 0.3f, -1.2f), 0.07f, 0.06f, 4);
        kit.Paint(STEEL * 0.45f).Slab(0f, high + 0.42f, -1.5f, 0.5f, 0.14f, 1.1f);
        kit.Paint(glow > 0f ? isWarm ? HOT : COLD : GLASS, glow).Slab(0f, high + 0.27f, -1.5f, 0.42f, 0.18f, 0.95f);
    }

    /// <summary>Leaves climbing a wall that faces normal. Center is the foot of the wall.</summary>
    public static void Ivy(MeshKit kit, Vector3 foot, Vector3 normal, float wide, float high, int leaves, Color color)
    {
        Vector3 across = Quaternion.LookRotation(normal) * Vector3.right;
        for (int i = 0; i < leaves; i++)
        {
            float x = kit.Range(-0.5f, 0.5f), y = kit.Range(0f, 1f) * (1f - Mathf.Abs(x) * 0.9f), size = Mathf.Lerp(1.5f, 0.7f, y) * kit.Range(0.7f, 1.2f), roll = kit.Range(0f, 6.28f);
            Vector3 at = foot + across * (x * wide) + Vector3.up * (y * high + 0.2f) + normal * kit.Range(0.1f, 0.3f), up = Vector3.up;
            var corners = new Vector3[5];
            for (int c = 0; c < corners.Length; c++)
            {
                float angle = roll + c * 6.283f / corners.Length, reach = size * 0.5f * kit.Range(0.7f, 1.2f);
                corners[c] = at + across * (Mathf.Cos(angle) * reach) + up * (Mathf.Sin(angle) * reach) + normal * kit.Range(0f, 0.12f);
            }
            kit.Paint(kit.Vary(color, 0.2f)).Patch(normal, corners);
        }
    }

    /// <summary>A ribbed air duct through the given points.</summary>
    public static void Duct(MeshKit kit, float radius, Color color, params Vector3[] points)
    {
        for (int i = 0; i < points.Length - 1; i++)
        {
            int ribs = Mathf.Max(2, Mathf.RoundToInt((points[i + 1] - points[i]).magnitude / 0.8f));
            for (int rib = 0; rib < ribs; rib++)
            {
                Vector3 a = Vector3.Lerp(points[i], points[i + 1], rib / (float)ribs), b = Vector3.Lerp(points[i], points[i + 1], (rib + 1f) / ribs), middle = (a + b) * 0.5f;
                kit.Paint(kit.Vary(color, 0.05f)).Bone(a, middle, radius * 0.82f, radius, 7).Bone(middle, b, radius, radius * 0.82f, 7);
            }
        }
    }
    #endregion
}
