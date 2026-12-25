using UnityEngine;
using static SceneryKit;

/// <summary>
/// The camp as whoever comes home sees it, for the main menu: the gate of its Rank stands open, a few people wait at the fire
/// inside, and behind the wall the camp climbs a hill. Every Rank adds houses, lights and height.
/// </summary>
public static partial class CampArt
{
    // How far the ground has risen behind the gate.
    private static float Hill(float behind) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(9f, 30f, behind)) * 5.2f;

    /// <summary>The middle of the gate is at 0, and the road leads to it along +Z.</summary>
    public static MeshKit Front(int rank)
    {
        const float REACH = 17f;
        bool isStrong = rank >= 3;
        var kit = new MeshKit(rank * 1000 + 90) { ShadeReach = 1.1f, Wear = 0.07f };
        foreach (int side in new[] { -1, 1 })
        {
            Vector3 near = new Vector3(GATE_X + side * (GATE + 0.3f), 0f, WALL_Z), far = new Vector3(GATE_X + side * REACH, 0f, WALL_Z);
            Vector3 from = side < 0 ? far : near, to = side < 0 ? near : far;
            if (rank == 4) Row(from, to, 2.5f, (at, yaw, length) => Concrete(kit, at, yaw, length, 3.6f));
            else if (rank == 3) Row(from, to, 2f, (at, yaw, length) => Plates(kit, at, yaw, length, 3.3f));
            else if (rank == 2) Row(from, to, 2.2f, (at, yaw, length) => Palisade(kit, at, yaw, length, 3f));
            else Row(from, to, 1.45f, (at, yaw, length) => Scrap(kit, at, yaw, length, 1f));
        }
        if (isStrong) SteelGate(kit, rank == 4, true);
        else TimberGate(kit, rank == 2, true);
        RankSockets(kit, rank);
        kit.LampLit(new Vector3(GATE_X, isStrong ? 4.9f : 4.5f, WALL_Z - 3.4f), 4.6f, 0.75f); // So the name can be read from far away.
        for (int i = 0; i < rank; i++) kit.At(Vector3.zero).Paint(new Color(0.85f, 0.6f, 0.28f), 1f).Slab(RankLamp(i, isStrong), new Vector3(0.36f, 0.44f, 0.36f));
        kit.MoveSince(0, Matrix4x4.Translate(new Vector3(-GATE_X, 0f, -WALL_Z)));

        Welcome(kit, rank);
        Settlement(kit, rank);
        return kit;
    }

    // What the open gate shows: a fire, people who look up, and the first house with its lights on.
    private static void Welcome(MeshKit kit, int rank)
    {
        kit.At(Vector3.zero).Paint(EARTH * 1.15f).Panel(new Vector3(0f, 0.02f, 5f), Vector3.up, 9f, 10f);
        // The house at the end of the yard closes the view.
        Color wall = rank == 1 ? CANVAS * 0.8f : rank == 2 ? PLANK * 0.85f : rank == 3 ? GRAY_TEAL * 0.9f : CREAM * 0.55f;
        kit.At(new Vector3(0.2f, 0f, 9.4f)).Paint(wall).Slab(0f, 1.7f, 0f, 7.4f, 3.4f, 1f).Paint(wall * 0.7f).Slab(0f, 3.5f, -0.3f, 8f, 0.25f, 2f);
        kit.Paint(WOOD * 0.7f).Slab(-0.4f, 1f, -0.54f, 1.1f, 2f, 0.1f).Paint(HOT_GLASS, 0.9f).Panel(new Vector3(-0.4f, 1f, -0.61f), Vector3.back, 0.8f, 1.75f);
        foreach (float x in new[] { -2.1f, 1.25f, 2.6f }) kit.Paint(WOOD * 0.6f).Slab(x, 1.9f, -0.54f, 0.95f, 0.95f, 0.08f).Paint(HOT_GLASS, 0.95f).Panel(new Vector3(x, 1.9f, -0.6f), Vector3.back, 0.75f, 0.75f);
        kit.Paint(TEAL).Panel(new Vector3(0.55f, 2.75f, -0.56f), Vector3.back, 0.5f, 0.16f).Panel(new Vector3(0.55f, 2.75f, -0.565f), Vector3.back, 0.16f, 0.5f);
        // Lanterns on a line across the yard.
        for (int i = 0; i < 5; i++)
        {
            float x = (i - 2) * 1.05f, hang = 3.25f - 0.32f * Mathf.Cos((i - 2) * 0.6f);
            kit.At(Vector3.zero).Paint(DARK * 2f, NO_SHADOW).Bone(new Vector3(x - 0.52f, hang + 0.14f, 4.2f), new Vector3(x + 0.52f, hang + 0.14f, 4.2f), 0.02f, 0.02f, 3).Paint(new Color(1f, 0.68f, 0.34f), 1f).Slab(x, hang, 4.2f, 0.17f, 0.22f, 0.17f);
        }
        kit.At(new Vector3(-1.75f, 0f, 6.6f));
        Crate(kit, 0f, 0f, 0f, 0.8f, 12f);
        Crate(kit, 0.1f, 0.8f, 0f, 0.6f, -8f);
        // Everything so far is lit by the fire.
        var fire = new Vector3(0.95f, 0.5f, 5.4f);
        Resident(kit, new Vector3(-0.7f, 0f, 4.7f), 170f, true, true, new Color(0.62f, 0.4f, 0.24f), rank);
        Resident(kit, new Vector3(1.95f, 0f, 5.3f), 215f, false, false, new Color(0.36f, 0.48f, 0.5f), rank);
        if (rank >= 2) Resident(kit, new Vector3(0.2f, 0f, 6.5f), 184f, true, false, new Color(0.55f, 0.5f, 0.38f), rank);
        kit.LampLit(fire + new Vector3(0f, 0.9f, -0.3f), 5.2f, 0.7f);
        kit.At(Vector3.zero);
        if (rank == 1) kit.Paint(RUST).Lathe(new Vector3(fire.x, 0f, fire.z), Vector3.zero, Vector3.one, 8, false, new Vector2(0.36f, 0f), new Vector2(0.36f, 0.85f));
        else for (int i = 0; i < 8; i++) kit.Paint(SectorArt.CONCRETE * 0.6f).Slab(new Vector3(fire.x, 0.14f, fire.z) + Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * 0.6f, new Vector3(0.44f, 0.28f, 0.24f), new Vector3(0f, i * 45f, 0f));
        Flames(kit, new Vector3(fire.x, rank == 1 ? 0.8f : 0.15f, fire.z), 0.85f, 5);
        kit.At(Vector3.zero);
    }

    // Somebody who stayed behind. The first one waves.
    private static void Resident(MeshKit kit, Vector3 at, float yaw, bool isFemale, bool isWaving, Color top, int rank)
    {
        int first = kit.TriangleCount;
        var who = new SurvivorArt.Person { isFemale = isFemale, skin = isFemale ? SurvivorArt.TAN : SurvivorArt.BROWN, hair = isWaving ? SurvivorArt.RED_HAIR : SurvivorArt.BLACK_HAIR, cut = isFemale ? SurvivorArt.Hair.Tail : SurvivorArt.Hair.Short, top = top, legs = SurvivorArt.DENIM * 0.8f };
        SurvivorArt.Legs(kit, who, false, default);
        SurvivorArt.Torso(kit, who, true);
        SurvivorArt.Head(kit, who);
        SurvivorArt.Arm(kit, who, 1, isWaving ? new Vector3(0.42f, 1.55f, 0.08f) : new Vector3(0.31f, 1.13f, 0.04f), isWaving ? new Vector3(0.4f, 1.95f, 0.14f) : new Vector3(0.27f, 0.9f, 0.16f), 0.6f, who.skin);
        SurvivorArt.Arm(kit, who, -1, new Vector3(-0.31f, 1.13f, 0.04f), new Vector3(-0.27f, 0.9f, 0.16f), 0.6f, who.skin);
        kit.Limb(0f).At(Vector3.zero);
        kit.MoveSince(first, Matrix4x4.TRS(at, Quaternion.Euler(0f, yaw, 0f), Vector3.one * FIGURE_SCALE));
    }

    // Behind the wall the camp climbs a hill, roof over roof.
    private static void Settlement(MeshKit kit, int rank)
    {
        bool isStrong = rank >= 3;
        // The hill itself, in steps.
        Color ground = Color.Lerp(EARTH, SectorArt.GRASS, 0.35f) * 0.55f;
        for (float z = 11f; z < 33f; z += 2.2f) kit.At(Vector3.zero).Paint(kit.Vary(ground, 0.06f)).Slab(0f, Hill(z) * 0.5f - 0.4f, z + 1.1f, 46f - Mathf.Abs(z - 11f) * 0.7f, Hill(z) + 0.8f, 2.3f);

        // Three rows of houses. The lower ones hide the feet of the higher ones.
        int[] rows = { 3 + rank, 2 + rank, rank };
        for (int row = 0; row < 3; row++)
        {
            float z = 13f + row * 7f;
            for (int i = 0; i < rows[row]; i++)
            {
                float spread = 15.5f - row * 3f, x = rows[row] == 1 ? 1.5f : Mathf.Lerp(-spread, spread, i / (rows[row] - 1f)) + kit.Range(-0.9f, 0.9f);
                int floors = 1 + (isStrong && (i + row) % 2 == 0 ? 1 : 0) + (rank == 4 && (i + row) % 3 == 0 ? 1 : 0);
                float wide = kit.Range(3.4f, 4.8f), high = 1.1f + floors * 1.5f;
                Color wall = kit.Vary(rank == 1 ? (i % 2 == 0 ? CANVAS * 0.55f : RUST * 0.75f) : rank == 2 ? PLANK * 0.62f : (i % 2 == 0 ? GRAY_TEAL * 0.62f : SectorArt.CONCRETE * 0.55f), 0.08f);
                kit.At(new Vector3(x, Hill(z), z + kit.Range(-0.8f, 0.8f)), new Vector3(0f, kit.Range(-9f, 9f), 0f)).Paint(wall).Slab(0f, high * 0.5f, 0f, wide, high, 3.4f);
                float tilt = i % 2 == 0 ? 8f : -8f;
                kit.Paint(rank == 1 ? TARP * 0.8f : isStrong ? STEEL * 0.4f : WOOD * 0.62f).Slab(new Vector3(0f, high + 0.22f, 0f), new Vector3(wide + 0.6f, 0.16f, 4.1f), new Vector3(0f, 0f, tilt));
                for (int floor = 0; floor < floors; floor++)
                {
                    for (int window = -1; window <= 1; window++)
                    {
                        bool isLit = kit.Range(0f, 1f) < 0.42f + rank * 0.12f;
                        kit.Paint(isLit ? HOT_GLASS : DARK * 1.5f, isLit ? kit.Range(0.75f, 1f) : 0f).Panel(new Vector3(window * wide * 0.29f, 1.25f + floor * 1.5f, -1.73f), Vector3.back, 0.62f, 0.62f);
                    }
                }
                if (i % 3 == 1) kit.Paint(DARK * 2.2f).Bone(new Vector3(wide * 0.3f, high, 0.6f), new Vector3(wide * 0.3f, high + 1.1f, 0.6f), 0.13f, 0.11f, 5);
            }
        }

        // What stands out against the sky.
        kit.At(new Vector3(8.6f, Hill(27f), 27f));
        RadioTower(kit, 6.4f, 0f);
        kit.At(Vector3.zero);
        Tank(kit, new Vector3(-9.5f, Hill(24f) + 1.4f, 24f), GRAY_TEAL * 0.75f);
        for (int i = 0; i < 4; i++) kit.At(Vector3.zero).Paint(WOOD * 0.6f).Bone(new Vector3(-9.5f + ((i & 1) * 2 - 1) * 0.7f, Hill(24f) - 0.3f, 24f + ((i >> 1) * 2 - 1) * 0.7f), new Vector3(-9.5f + ((i & 1) * 2 - 1) * 0.65f, Hill(24f) + 1.6f, 24f + ((i >> 1) * 2 - 1) * 0.65f), 0.1f, 0.1f, 4);
        if (rank >= 2)
        {
            // Two masts with floodlights over the yard.
            for (int side = -1; side <= 1; side += 2)
            {
                kit.At(new Vector3(side * 6.4f, 0f, 11f)).Paint(STEEL * 0.5f).Bone(Vector3.zero, Vector3.up * 6.6f, 0.13f, 0.09f, 5).Slab(0f, 6.6f, 0f, 1.9f, 0.12f, 0.14f);
                for (int lamp = -1; lamp <= 1; lamp++) kit.Paint(new Color(1f, 0.82f, 0.55f), 1f).Slab(lamp * 0.62f, 6.85f, -0.12f, 0.42f, 0.32f, 0.16f);
            }
        }
        if (rank == 4)
        {
            // A crane, because they are not done building.
            kit.At(new Vector3(-3.6f, Hill(25f), 25f)).Paint(OCHRE).Slab(0f, 3.2f, 0f, 0.5f, 6.4f, 0.5f).Slab(1.6f, 6.3f, 0f, 6.4f, 0.32f, 0.32f).Paint(SectorArt.CONCRETE * 0.6f).Slab(-1.3f, 6f, 0f, 0.8f, 0.7f, 0.7f).Paint(DARK * 2f, NO_SHADOW).Bone(new Vector3(4f, 6.2f, 0f), new Vector3(4f, 4.2f, 0f), 0.04f, 0.04f, 3).Paint(PLANK).Slab(4f, 4f, 0f, 1.1f, 0.3f, 0.5f);
            for (int side = -1; side <= 1; side += 2) kit.At(new Vector3(side * 13.2f, 0f, 0f)).Paint(WOOD * 0.7f).Bone(Vector3.zero, Vector3.up * 6.2f, 0.09f, 0.07f, 5).Paint(CLOTH * 1.15f).Patch(Vector3.back, new Vector3(0.1f, 6.1f, -0.05f), new Vector3(1.6f, 5.9f, -0.05f), new Vector3(1.35f, 5.35f, -0.05f), new Vector3(1.6f, 4.8f, -0.05f), new Vector3(0.1f, 5f, -0.05f));
        }
        kit.At(Vector3.zero);
    }
}
