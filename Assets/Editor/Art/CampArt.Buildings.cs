using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static SceneryKit;

/// <summary>
/// The four buildings of the camp at every Rank: Ruins, Outpost, Fortified Camp, Stronghold. Each is built in its own space
/// with its front toward -Z, and in three parts: the building with a real room in it, the lids that open it, and what is
/// inside, which only exists while somebody looks in.
/// </summary>
public static partial class CampArt
{
    private static readonly Color HOT_GLASS = new Color(0.62f, 0.45f, 0.24f), BRASS = new Color(0.85f, 0.62f, 0.26f), LAMP = new Color(1f, 0.42f, 0.15f), WHITE_LAMP = new Color(0.95f, 0.82f, 0.6f), SCREEN = new Color(0.2f, 0.75f, 0.68f);

    // Things that several of them use
    #region
    private static void Crate(MeshKit kit, float x, float y, float z, float size, float yaw)
    {
        kit.Paint(kit.Vary(PLANK * 0.85f, 0.12f)).Brick(new Vector3(x, y + size * 0.5f, z), Vector3.one * size, 0.04f, new Vector3(0f, yaw, 0f));
        kit.Paint(WOOD * 0.8f).Slab(new Vector3(x, y + size * 0.5f, z), new Vector3(size * 1.04f, size * 0.16f, size * 1.04f), new Vector3(0f, yaw, 0f));
    }

    // Rifles upright against a board.
    private static void Rack(MeshKit kit, Vector3 at, float yaw, int guns)
    {
        kit.At(at, new Vector3(0f, yaw, 0f)).Paint(WOOD).Slab(new Vector3(0f, 0.75f, 0.12f), new Vector3(guns * 0.28f + 0.2f, 1.5f, 0.08f));
        for (int i = 0; i < guns; i++)
        {
            float x = (i - (guns - 1) * 0.5f) * 0.28f;
            kit.Paint(DARK * 2.6f).Slab(x, 0.95f, 0f, 0.07f, 1f, 0.09f);
            kit.Paint(SurvivorArt.WOOD * 0.8f).Slab(x, 0.36f, 0f, 0.09f, 0.42f, 0.14f);
        }
    }

    private static void Lantern(MeshKit kit, Vector3 at, Color light)
    {
        kit.At(at).Paint(light, 1f).Slab(0f, 0f, 0f, 0.13f, 0.2f, 0.13f).Paint(DARK * 2f).Slab(0f, 0.12f, 0f, 0.18f, 0.04f, 0.18f).Slab(0f, -0.12f, 0f, 0.18f, 0.04f, 0.18f).Bone(Vector3.up * 0.13f, Vector3.up * 0.34f, 0.01f, 0.01f, 3);
    }

    // On the wall, muzzle to the left.
    private static void WallGun(MeshKit kit, Vector3 at, float turn, float size, bool isWood)
    {
        kit.At(at, new Vector3(0f, 0f, turn));
        kit.Paint(DARK * 3.2f).Slab(new Vector3(-0.3f, 0.02f, 0f) * size, new Vector3(0.75f, 0.04f, 0.04f) * size).Slab(new Vector3(0.12f, 0f, 0f) * size, new Vector3(0.34f, 0.1f, 0.06f) * size);
        kit.Paint(isWood ? SurvivorArt.WOOD : DARK * 2.6f).Slab(new Vector3(0.42f, -0.03f, 0f) * size, new Vector3(0.3f, 0.11f, 0.055f) * size, new Vector3(0f, 0f, -8f)).Slab(new Vector3(-0.18f, 0f, -0.005f) * size, new Vector3(0.28f, 0.07f, 0.06f) * size);
        kit.Paint(DARK * 2.6f).Slab(new Vector3(0.08f, -0.12f, 0f) * size, new Vector3(0.07f, 0.17f, 0.045f) * size, new Vector3(0f, 0f, 14f));
    }

    private static void AmmoCan(MeshKit kit, Vector3 at, float yaw)
    {
        var green = new Color(0.36f, 0.43f, 0.33f);
        kit.At(at, new Vector3(0f, yaw, 0f)).Paint(kit.Vary(green, 0.08f)).Slab(0f, 0.11f, 0f, 0.3f, 0.22f, 0.16f).Paint(green * 0.7f).Slab(0f, 0.23f, 0f, 0.32f, 0.03f, 0.18f).Paint(OCHRE).Panel(new Vector3(0f, 0.12f, -0.085f), Vector3.back, 0.18f, 0.06f);
    }

    private static void Rounds(MeshKit kit, Vector3 at, int count)
    {
        for (int i = 0; i < count; i++) kit.At(at + new Vector3(i % 5 * 0.055f, 0f, i / 5 * 0.06f)).Paint(BRASS).Bone(Vector3.zero, Vector3.up * 0.09f, 0.02f, 0.02f, 5).Paint(BRASS * 0.7f).Bone(Vector3.up * 0.09f, Vector3.up * 0.13f, 0.018f, 0.005f, 5);
    }

    private static void Vise(MeshKit kit, Vector3 at, float yaw)
    {
        kit.At(at, new Vector3(0f, yaw, 0f)).Paint(STEEL * 0.7f).Slab(0f, 0.05f, 0f, 0.18f, 0.1f, 0.14f).Slab(-0.05f, 0.15f, 0f, 0.05f, 0.14f, 0.13f).Slab(0.05f, 0.15f, 0f, 0.05f, 0.14f, 0.13f).Paint(OCHRE).Bone(new Vector3(0.06f, 0.13f, 0f), new Vector3(0.24f, 0.13f, 0f), 0.014f, 0.014f, 4);
    }

    private static void Bottle(MeshKit kit, Vector3 at, Color color, float size = 1f)
    {
        kit.At(at).Paint(color).Bone(Vector3.zero, Vector3.up * 0.13f * size, 0.04f * size, 0.04f * size, 6).Paint(CREAM).Bone(Vector3.up * 0.13f * size, Vector3.up * 0.19f * size, 0.022f * size, 0.022f * size, 5);
    }

    // Boards between two uprights.
    private static void Shelf(MeshKit kit, Vector3 at, float wide, int boards, float step, Color color)
    {
        kit.At(at).Paint(color);
        for (int i = 0; i < boards; i++) kit.Slab(0f, 0.45f + i * step, 0f, wide, 0.05f, 0.34f);
        for (int side = -1; side <= 1; side += 2) kit.Paint(color * 0.8f).Slab(side * wide * 0.5f, (0.5f + boards * step) * 0.5f, 0f, 0.06f, 0.5f + boards * step, 0.34f);
    }

    // A sheet of cloth or steel that shows from both sides. Its inside catches a little of the lamplight.
    private static void Sheet(MeshKit kit, Color outside, Color inside, float glow, Vector3 facing, params Vector3[] corners)
    {
        kit.Paint(outside).Patch(facing, corners);
        kit.Paint(inside, glow).Patch(-facing, corners);
    }

    /// <summary>Planks on their side, one above the other, between two points on the ground.</summary>
    private static void PlankWall(MeshKit kit, Vector3 from, Vector3 to, float low, float high, Color color)
    {
        Vector3 along = to - from;
        float yaw = Mathf.Atan2(-along.z, along.x) * Mathf.Rad2Deg;
        int rows = Mathf.Max(1, Mathf.RoundToInt((high - low) / 0.3f));
        for (int i = 0; i < rows; i++) kit.Paint(kit.Vary(color, 0.1f)).Slab((from + to) * 0.5f + Vector3.up * (low + (i + 0.5f) * (high - low) / rows), new Vector3(along.magnitude + kit.Range(0f, 0.08f), (high - low) / rows * 0.96f, 0.09f), new Vector3(0f, yaw, 0f));
    }
    #endregion

    // Armory
    #region
    private static void Armory(MeshKit kit, int rank)
    {
        if (rank == 1) ArmoryTarp(kit);
        else if (rank == 2) ArmoryStall(kit);
        else ArmoryContainer(kit, rank == 4);
    }

    // Three crates under a plank are the counter, and more of them the store.
    private static void ArmoryTarp(MeshKit kit)
    {
        kit.At(Vector3.zero, new Vector3(0f, 3f, 0f));
        Crate(kit, -1.1f, 0f, -0.35f, 0.9f, 4f);
        Crate(kit, 0f, 0f, -0.3f, 0.86f, -7f);
        Crate(kit, 1.05f, 0f, -0.35f, 0.88f, 11f);
        kit.Paint(PLANK * 1.05f).Slab(0f, 0.95f, -0.52f, 3.1f, 0.08f, 0.34f).Slab(new Vector3(0.05f, 0.95f, -0.17f), new Vector3(3f, 0.08f, 0.32f), new Vector3(0f, 1.2f, 0f));
        Crate(kit, -1.45f, 0f, 1.05f, 0.85f, 12f);
        Crate(kit, -1.4f, 0.85f, 1.1f, 0.7f, -8f);
        Crate(kit, 1.5f, 0f, 1.15f, 0.8f, -15f);
        kit.At(Vector3.zero);
        // The tarp slides up along its poles, so the front ones are far too long for it.
        Vector3[] feet = { new Vector3(-2.08f, 0f, -0.95f), new Vector3(1.98f, 0f, -0.85f), new Vector3(1.87f, 0f, 1.78f), new Vector3(-1.98f, 0f, 1.68f) };
        for (int i = 0; i < 4; i++) kit.Paint(WOOD).Bone(feet[i], feet[i] * 0.97f + Vector3.up * (i < 2 ? 3.2f : i == 2 ? 3.22f : 2.97f), 0.06f, 0.05f, 4);
        Rack(kit, new Vector3(2.35f, 0f, -0.75f), 12f, 2);
        kit.At(new Vector3(-0.7f, 0f, -1.9f), new Vector3(0f, -6f, 0f));
        Sandbags(kit, 2.5f, 1);
    }

    // A stall of sound planks with a counter across its front.
    private static void ArmoryStall(MeshKit kit)
    {
        Color wood = PLANK * 0.88f;
        kit.At(Vector3.zero).Paint(PLANK * 0.6f).Slab(0f, 0.06f, 0.3f, 4f, 0.12f, 2.7f);
        PlankWall(kit, new Vector3(-2f, 0f, 1.6f), new Vector3(2f, 0f, 1.6f), 0.1f, 2.35f, wood * 0.9f);
        for (int side = -1; side <= 1; side += 2)
        {
            PlankWall(kit, new Vector3(side * 2f, 0f, -1f), new Vector3(side * 2f, 0f, 1.6f), 0.1f, 2.3f, wood);
            kit.Paint(WOOD).Slab(side * 2f, 1.35f, -1.02f, 0.18f, 2.7f, 0.18f).Slab(side * 2f, 1.22f, 1.62f, 0.18f, 2.44f, 0.18f);
        }
        PlankWall(kit, new Vector3(-1.95f, 0f, -1.02f), new Vector3(1.95f, 0f, -1.02f), 0.1f, 0.9f, wood);
        kit.Paint(PLANK * 1.1f).Slab(0f, 0.96f, -1.08f, 4.1f, 0.1f, 0.72f);
        kit.Paint(WOOD).Slab(0f, 2.62f, -1.02f, 4.3f, 0.18f, 0.2f);
        // A roof of boards that falls toward the back.
        for (int i = 0; i < 8; i++) kit.Paint(kit.Vary(WOOD * 1.05f, 0.12f)).Slab(new Vector3((i - 3.5f) * 0.58f, 2.62f, 0.38f), new Vector3(0.56f, 0.09f, 3.2f), new Vector3(6f, 0f, 0f));
        kit.Paint(WOOD * 0.7f, 0.04f).Panel(new Vector3(0f, 2.55f, 0.38f), new Vector3(0f, -1f, -0.1f).normalized, 4.5f, 3.1f);
        kit.Paint(HOT_GLASS, 0.25f).Panel(new Vector3(0f, 1.2f, 1.53f), Vector3.back, 3.8f, 2f);
        Rack(kit, new Vector3(2.55f, 0f, -1.1f), 12f, 2);
        kit.At(new Vector3(-1.3f, 0f, -2f));
        Sandbags(kit, 2f, 2);
        kit.At(new Vector3(0.9f, 0f, -1.75f), new Vector3(0f, 10f, 0f));
        Crate(kit, 0f, 0f, 0f, 0.6f, 0f);
    }

    // A container with its front cut open, so there is a real room behind the counter.
    private static void ArmoryContainer(MeshKit kit, bool isStrongest)
    {
        const float LONG = 4.6f, HIGH = 2.6f, DEEP = 2.44f, LEFT = -1.35f, RIGHT = 1.85f, SILL = 0.84f, TOP = 2.2f;
        const float MIDDLE = (LEFT + RIGHT) * 0.5f, OPEN = RIGHT - LEFT, FRONT = -DEEP * 0.5f + 0.05f;
        Color steel = isStrongest ? GRAY_TEAL : new Color(0.47f, 0.36f, 0.25f);
        kit.At(new Vector3(-0.1f, 0f, 0.6f), new Vector3(0f, 7f, 0f));
        kit.Paint(steel).Slab(0f, HIGH - 0.05f, 0f, LONG, 0.1f, DEEP).Slab(0f, HIGH * 0.5f, DEEP * 0.5f - 0.05f, LONG, HIGH, 0.1f);
        for (int side = -1; side <= 1; side += 2) kit.Paint(steel * 0.95f).Slab(side * (LONG * 0.5f - 0.05f), HIGH * 0.5f, 0f, 0.1f, HIGH, DEEP);
        kit.Paint(steel * 0.5f).Slab(0f, 0.04f, 0f, LONG - 0.1f, 0.08f, DEEP - 0.1f);
        kit.Paint(steel).Slab((LEFT - LONG * 0.5f) * 0.5f, HIGH * 0.5f, FRONT, LONG * 0.5f + LEFT, HIGH, 0.1f).Slab((RIGHT + LONG * 0.5f) * 0.5f, HIGH * 0.5f, FRONT, LONG * 0.5f - RIGHT, HIGH, 0.1f);
        kit.Paint(steel).Slab(MIDDLE, SILL * 0.5f, FRONT, OPEN, SILL, 0.1f).Slab(MIDDLE, (TOP + HIGH) * 0.5f, FRONT, OPEN, HIGH - TOP, 0.1f);
        for (int i = 0; i < 7; i++)
        {
            float x = -LONG * 0.5f + (i + 0.5f) * LONG / 7f;
            bool isOpen = x > LEFT && x < RIGHT;
            kit.Paint(kit.Vary(steel * 0.76f, 0.05f)).Panel(new Vector3(x, isOpen ? SILL * 0.5f : HIGH * 0.5f, FRONT - 0.07f), Vector3.back, 0.3f, (isOpen ? SILL : HIGH) * 0.8f);
        }
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = 0; i < 3; i++) kit.Paint(kit.Vary(steel * 0.76f, 0.05f)).Panel(new Vector3(side * (LONG * 0.5f + 0.02f), HIGH * 0.5f, (i - 1) * 0.75f), Vector3.right * side, 0.3f, HIGH * 0.85f);
        }
        kit.Paint(RUST).Panel(new Vector3(-1.95f, 0.5f, FRONT - 0.09f), Vector3.back, 0.5f, 0.45f);
        // The room glows warm behind the counter, also from far above.
        kit.Paint(HOT_GLASS, 0.3f).Panel(new Vector3(MIDDLE, 1.35f, DEEP * 0.5f - 0.11f), Vector3.back, OPEN, 2.2f);
        kit.Paint(HOT_GLASS, 0.22f).Panel(new Vector3(MIDDLE, 0.1f, 0f), Vector3.up, OPEN, DEEP - 0.3f);
        kit.Paint(PLANK * 0.85f).Slab(MIDDLE, SILL + 0.06f, FRONT - 0.18f, OPEN + 0.2f, 0.12f, 0.75f);
        for (int i = -1; i <= 1; i += 2) kit.Paint(STEEL * 0.5f).Bone(new Vector3(MIDDLE + i * 1.4f, 0.4f, FRONT - 0.08f), new Vector3(MIDDLE + i * 1.4f, SILL, FRONT - 0.5f), 0.04f, 0.04f, 4);
        if (isStrongest) kit.Paint(STEEL * 0.75f).Slab(-1.2f, 2.8f, 0.1f, 0.9f, 0.4f, 0.9f).Slab(1.2f, 2.7f, 0.2f, 1.3f, 0.2f, 1f);
        else kit.Paint(TARP).Slab(new Vector3(-1.3f, 2.68f, 0.2f), new Vector3(1.4f, 0.12f, 1.7f), new Vector3(0f, 8f, 0f));

        Rack(kit, new Vector3(2.2f, 0f, -1.2f), 14f, isStrongest ? 3 : 2);
        if (isStrongest)
        {
            kit.At(new Vector3(-1.2f, 0f, 2.6f), new Vector3(0f, 160f, 0f));
            FloodMast(kit, 5f, 0.6f);
        }
        kit.At(new Vector3(-1.7f, 0f, -2f));
        Sandbags(kit, 1.5f, isStrongest ? 3 : 2);
    }

    // The part that lifts, built around its hinge: a tarp, a hatch of planks, a hatch of steel.
    private static void ArmoryLid(MeshKit kit, int rank)
    {
        kit.At(Vector3.zero);
        if (rank >= 3)
        {
            kit.At(Vector3.zero, new Vector3(0f, 7f, 0f)).Paint(STEEL * 0.62f).Slab(0f, 0f, -0.78f, 3.4f, 0.09f, 1.5f);
            for (int i = 0; i < 6; i++) kit.Paint(kit.Vary(STEEL * 0.5f, 0.05f)).Slab(-1.4f + i * 0.56f, 0.05f, -0.78f, 0.08f, 0.05f, 1.46f);
            kit.Paint(OCHRE * 0.9f).Panel(new Vector3(0f, 0f, -1.54f), Vector3.back, 3.3f, 0.09f);
            // Seen from below, with a strip of lamps for the counter.
            kit.Paint(STEEL * 0.45f, 0.06f).Panel(new Vector3(0f, -0.046f, -0.78f), Vector3.down, 3.4f, 1.5f);
            kit.Paint(HOT_GLASS, 0.9f).Panel(new Vector3(0f, -0.06f, -0.5f), Vector3.down, 2.2f, 0.1f);
            for (int side = -1; side <= 1; side += 2) kit.Paint(STEEL * 0.45f).Bone(new Vector3(side * 1.6f, -0.03f, -1.3f), new Vector3(side * 1.6f, -0.62f, -0.06f), 0.035f, 0.035f, 4);
            return;
        }
        if (rank == 2)
        {
            for (int i = 0; i < 7; i++) kit.Paint(kit.Vary(PLANK * 0.95f, 0.1f)).Slab((i - 3) * 0.55f, 0f, -0.72f, 0.53f, 0.08f, 1.4f);
            for (int i = 0; i < 2; i++) kit.Paint(WOOD * 0.85f).Slab(0f, 0.06f, -0.35f - i * 0.75f, 3.8f, 0.06f, 0.13f);
            kit.Paint(PLANK * 0.55f, 0.05f).Panel(new Vector3(0f, -0.042f, -0.72f), Vector3.down, 3.8f, 1.4f);
            for (int side = -1; side <= 1; side += 2) kit.Paint(WOOD).Bone(new Vector3(side * 1.8f, -0.03f, -1.2f), new Vector3(side * 1.85f, -0.75f, 0f), 0.035f, 0.035f, 4);
            return;
        }
        Vector3 hinge = ArmoryHinge(1);
        Vector3[] edge = { new Vector3(-2f, 1.95f, -0.9f) - hinge, new Vector3(1.9f, 2.1f, -0.8f) - hinge, new Vector3(1.8f, 3.1f, 1.7f) - hinge, new Vector3(-1.9f, 2.85f, 1.6f) - hinge };
        Vector3 sag = new Vector3(0f, 2.2f, 0.4f) - hinge;
        for (int i = 0; i < 4; i++) Sheet(kit, kit.Vary(TARP, 0.08f), TARP * 0.7f, 0.03f, Vector3.up, edge[i], edge[(i + 1) % 4], sag);
        for (int i = 0; i < 2; i++) kit.Paint(CLOTH * 0.8f).Bone(edge[i], edge[i] + Vector3.down * 0.28f, 0.03f, 0.012f, 4); // Loose ends of the rope.
    }

    private static Vector3 ArmoryHinge(int rank) => rank >= 3 ? new Vector3(0.35f, 2.62f, -0.68f) : rank == 2 ? new Vector3(0f, 2.6f, -1.1f) : new Vector3(0f, 2.97f, 1.65f);

    private static void ArmoryInside(MeshKit kit, int rank)
    {
        if (rank == 1)
        {
            // A wall of old boards for the guns, with nothing behind it but the camp.
            kit.At(new Vector3(0.05f, 0f, 1.5f));
            for (int i = 0; i < 4; i++) kit.Paint(kit.Vary(PLANK * 0.75f, 0.14f)).Slab(new Vector3(kit.Range(-0.06f, 0.06f), 0.95f + i * 0.36f, 0f), new Vector3(2.1f, 0.33f, 0.06f), new Vector3(0f, 0f, kit.Range(-1.5f, 1.5f)));
            for (int side = -1; side <= 1; side += 2) kit.Paint(WOOD * 0.7f).Slab(side * 0.9f, 1.1f, 0.06f, 0.1f, 2.2f, 0.08f);
            WallGun(kit, new Vector3(0.05f, 1.95f, 1.42f), 3f, 1f, true);
            WallGun(kit, new Vector3(0f, 1.6f, 1.42f), -4f, 0.9f, true);
            AmmoCan(kit, new Vector3(-1.2f, 0.99f, -0.4f), 14f);
            Rounds(kit, new Vector3(-0.86f, 0.99f, -0.45f), 7);
            AmmoCan(kit, new Vector3(1.2f, 0.99f, -0.36f), -20f);
            // A tin of oil and a rag.
            kit.At(new Vector3(0.86f, 0.99f, -0.5f)).Paint(FADED_RED).Bone(Vector3.zero, Vector3.up * 0.13f, 0.05f, 0.05f, 7).Paint(STEEL).Bone(Vector3.up * 0.13f, new Vector3(0.05f, 0.22f, 0f), 0.02f, 0.008f, 5);
            Lantern(kit, new Vector3(-0.6f, 1.11f, -0.3f), LAMP);
            Lantern(kit, new Vector3(0.75f, 2.2f, 0.75f), LAMP);
            kit.LampLit(new Vector3(-0.5f, 1.35f, -0.35f), 2.4f, 0.7f).LampLit(new Vector3(0.7f, 2.1f, 0.55f), 3.4f, 0.9f);
            return;
        }
        if (rank == 2)
        {
            kit.At(Vector3.zero).Paint(PLANK * 0.62f).Panel(new Vector3(0f, 1.2f, 1.52f), Vector3.back, 3.85f, 2.2f);
            for (int i = 0; i < 5; i++) kit.Paint(PLANK * 0.45f).Slab(0f, 0.35f + i * 0.42f, 1.51f, 3.8f, 0.03f, 0.03f);
            for (int i = 0; i < 4; i++) WallGun(kit, new Vector3(0.05f, 1.05f + i * 0.33f, 1.44f), i % 2 == 0 ? 2f : -2f, 0.95f, i != 2);
            foreach (float x in new[] { -1.4f, 1.45f })
            {
                Shelf(kit, new Vector3(x, 0f, 1.3f), 0.95f, 3, 0.55f, PLANK * 0.8f);
                for (int i = 0; i < 5; i++) AmmoCan(kit, new Vector3(x - 0.28f + i % 3 * 0.3f, 0.48f + i / 3 * 0.55f, 1.28f), kit.Range(-9f, 9f));
            }
            AmmoCan(kit, new Vector3(-1.3f, 1.01f, -1.15f), 18f);
            Rounds(kit, new Vector3(-0.95f, 1.01f, -1.2f), 9);
            AmmoCan(kit, new Vector3(1.4f, 1.01f, -1.1f), -12f);
            Vise(kit, new Vector3(0.95f, 1.01f, -1.2f), 15f);
            Lantern(kit, new Vector3(-0.85f, 2.15f, 0f), LAMP);
            Lantern(kit, new Vector3(1f, 2.15f, 0f), LAMP);
            kit.LampLit(new Vector3(0f, 2.05f, -0.35f), 4.4f, 1.35f);
            return;
        }

        // In the room of the container, which stands turned by seven degrees.
        bool isStrongest = rank == 4;
        Vector3 In(float x, float y, float z) => new Vector3(-0.1f, 0f, 0.6f) + Quaternion.Euler(0f, 7f, 0f) * new Vector3(x, y, z);
        kit.At(new Vector3(-0.1f, 0f, 0.6f), new Vector3(0f, 7f, 0f));
        kit.Paint(new Color(0.34f, 0.36f, 0.38f)).Panel(new Vector3(0.25f, 1.35f, 1.08f), Vector3.back, 4.2f, 2.3f);
        for (int i = 0; i < 6; i++) kit.Paint(new Color(0.26f, 0.28f, 0.3f)).Slab(0.25f, 0.55f + i * 0.36f, 1.07f, 4.1f, 0.03f, 0.03f);
        kit.Paint(PLANK * 0.7f).Panel(new Vector3(0.25f, 0.11f, 0f), Vector3.up, 4.2f, 2.2f).Panel(new Vector3(0.25f, 2.48f, 0f), Vector3.down, 4.2f, 2.2f);
        // Shelves of ammunition beside the wall of guns.
        foreach (int side in isStrongest ? new[] { -1, 1 } : new[] { 1 })
        {
            kit.At(In(side * 1.45f + 0.25f, 0f, 0.88f), new Vector3(0f, 7f, 0f));
            for (int shelf = 0; shelf < 4; shelf++) kit.Paint(STEEL * 0.6f).Slab(0f, 0.5f + shelf * 0.5f, 0f, 1f, 0.05f, 0.36f);
            for (int i = 0; i < (isStrongest ? 9 : 6); i++) AmmoCan(kit, In(side * 1.45f - 0.08f + i % 3 * 0.33f, 0.53f + i / 3 * 0.5f, 0.84f), 7f + kit.Range(-7f, 7f));
        }
        for (int i = 0; i < (isStrongest ? 5 : 4); i++) WallGun(kit, In(isStrongest ? 0.25f : -0.2f, 0.98f + i * 0.3f, 1f), i % 2 == 0 ? 2f : -2f, 0.95f, i % 2 == 0);
        AmmoCan(kit, In(-1f, 0.9f, -1.3f), 22f);
        Rounds(kit, In(-0.72f, 0.9f, -1.38f), 10);
        AmmoCan(kit, In(1.35f, 0.9f, -1.32f), -8f);
        if (isStrongest) AmmoCan(kit, In(1.33f, 1.15f, -1.32f), 12f);
        Vise(kit, In(0.98f, 0.9f, -1.35f), 20f);
        Lantern(kit, In(-0.75f, 2.25f, -0.3f), LAMP);
        Lantern(kit, In(1.1f, 2.25f, -0.3f), LAMP);
        kit.LampLit(In(0.1f, 2.2f, -0.65f), 4.5f, 1.1f);
    }
    #endregion

    // Hospital
    #region
    private const float WARD = 2f, WARD_DEEP = 2.2f, EAVE = 2.3f, RIDGE = 3.25f; // Half as wide, half as deep, and how high.

    // A tent with a real room in it. Torn at first, then mended, then new.
    private static void Hospital(MeshKit kit, int rank)
    {
        const int BAYS = 4;
        Color cloth = rank == 1 ? CANVAS * 0.8f : rank == 2 ? CANVAS * 0.98f : LINEN * (rank == 3 ? 0.86f : 0.97f), lining = cloth * 0.72f;
        float worn = rank == 1 ? 1f : rank == 2 ? 0.25f : 0f, glow = 0.05f + rank * 0.012f;
        kit.At(Vector3.zero);
        Vector3[] left = new Vector3[BAYS + 1], top = new Vector3[BAYS + 1], right = new Vector3[BAYS + 1];
        for (int i = 0; i <= BAYS; i++)
        {
            float z = WARD_DEEP * (1f - 2f * i / BAYS), sag = (i % 2 == 1 ? 0.1f : 0f) + worn * kit.Range(0f, 0.18f);
            left[i] = new Vector3(-WARD, EAVE - sag * 0.3f, z);
            right[i] = new Vector3(WARD, EAVE - sag * 0.3f, z);
            top[i] = new Vector3(kit.Range(-0.12f, 0.12f) * worn, RIDGE - sag, z);
        }
        for (int i = 0; i < BAYS; i++)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 a = side < 0 ? left[i] : right[i], b = side < 0 ? left[i + 1] : right[i + 1], over = new Vector3(side * 0.22f, -0.1f, 0f), outward = Vector3.right * side;
                if (rank == 1 && side > 0 && i == 1)
                {
                    // Torn open. Rags hang from the ridge, and the pole behind them shows.
                    for (int rag = 0; rag < 3; rag++) Sheet(kit, cloth * 0.8f, lining, glow, new Vector3(1f, 1f, 0f), Vector3.Lerp(top[i], top[i + 1], rag / 3f), Vector3.Lerp(top[i], top[i + 1], (rag + 0.8f) / 3f), Vector3.Lerp(Vector3.Lerp(top[i], top[i + 1], (rag + 0.4f) / 3f), a, kit.Range(0.3f, 0.6f)));
                    kit.Paint(WOOD).Bone(top[i], a, 0.04f, 0.04f, 4);
                }
                else Sheet(kit, kit.Vary(cloth, 0.05f), lining, glow, new Vector3(side, 2f, 0f), a + over, b + over, top[i + 1], top[i]);
                Sheet(kit, kit.Vary(cloth * 0.82f, 0.04f), lining, glow, outward, new Vector3(side * WARD * 1.05f, 0f, a.z), new Vector3(side * WARD * 1.05f, 0f, b.z), b, a);
            }
        }
        Sheet(kit, cloth * 0.85f, lining, glow, Vector3.forward, new Vector3(-WARD, 0f, WARD_DEEP), new Vector3(WARD, 0f, WARD_DEEP), right[0], top[0], left[0]);
        // The front above the curtains, and a post at each corner.
        Sheet(kit, cloth * 0.86f, lining, glow, Vector3.back, left[BAYS] + Vector3.down * 0.06f, right[BAYS] + Vector3.down * 0.06f, right[BAYS], top[BAYS], left[BAYS]);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(rank >= 3 ? STEEL * 0.8f : WOOD).Bone(new Vector3(side * WARD, 0f, -WARD_DEEP), new Vector3(side * WARD, EAVE, -WARD_DEEP), 0.06f, 0.055f, 5).Bone(new Vector3(side * WARD, EAVE, -WARD_DEEP), new Vector3(side * (WARD + 0.75f), 0f, -WARD_DEEP - 0.6f), 0.022f, 0.022f, 3);
        }
        kit.Paint(rank >= 3 ? STEEL * 0.8f : WOOD).Bone(new Vector3(0f, RIDGE - 0.02f, -WARD_DEEP), new Vector3(0f, RIDGE - 0.02f, WARD_DEEP), 0.045f, 0.045f, 4);

        // Floor: bare earth and a mat, then boards.
        if (rank == 1) kit.Paint(TARP * 0.9f, 0.08f).Panel(new Vector3(0f, 0.03f, 0f), Vector3.up, 3f, 3.6f, 3f);
        else kit.Paint(PLANK * (rank == 2 ? 0.75f : 0.9f), 0.1f).Panel(new Vector3(0f, 0.05f, 0f), Vector3.up, 3.96f, 4.36f);
        for (int side = -1; side <= 1; side += 2)
        {
            if (rank == 1 || rank == 2 && side < 0) continue;
            Vector3 normal = new Vector3(side * (RIDGE - EAVE), WARD, 0f).normalized;
            Cross(kit, (side < 0 ? left[2] + top[2] : right[2] + top[2]) * 0.5f + normal * 0.1f, normal, 1.15f, TEAL);
        }
        if (rank == 2) kit.Paint(LINEN * 0.8f).Patch(new Vector3(-1f, 2f, 0f), new Vector3(-1.5f, 2.27f, -0.9f), new Vector3(-0.9f, 2.58f, -0.8f), new Vector3(-0.95f, 2.56f, -0.1f), new Vector3(-1.55f, 2.24f, -0.2f)); // Mended.

        if (rank <= 2)
        {
            MedCrate(kit, new Vector3(1.6f, 0f, -2.85f), 24f, 0.7f, rank == 1);
            kit.At(new Vector3(-2.2f, 0f, -2.7f)).Paint(WOOD * 0.8f).Bone(Vector3.zero, new Vector3(0.05f, 2.3f, 0f), 0.06f, 0.045f, 4).Bone(new Vector3(0.05f, 2.25f, 0f), new Vector3(-0.35f, 2.3f, -0.1f), 0.035f, 0.03f, 4);
            kit.Paint(HOT_GLASS, 0.85f).Slab(-0.35f, 2.08f, -0.1f, 0.2f, 0.28f, 0.2f);
            return;
        }
        kit.At(new Vector3(1.75f, 0f, -2.9f), new Vector3(0f, -10f, 0f));
        MedStack(kit, 1.2f, 2);
        if (rank < 4) return;
        // A cross on a post, lit from above.
        kit.At(new Vector3(-2.75f, 0f, -2.5f)).Paint(STEEL * 0.6f).Bone(Vector3.zero, Vector3.up * 2.5f, 0.06f, 0.05f, 5).Paint(CREAM * 1.05f).Slab(0f, 2.75f, 0f, 0.95f, 0.95f, 0.12f);
        Cross(kit, new Vector3(0f, 2.75f, -0.08f), Vector3.back, 0.7f, TEAL);
        kit.Paint(HOT_GLASS, 0.95f).Slab(0f, 3.32f, -0.16f, 0.7f, 0.09f, 0.16f);
        kit.At(new Vector3(-2.9f, 0f, 0.9f), new Vector3(0f, 90f, 0f)).Paint(CREAM * 0.9f).Brick(new Vector3(0f, 0.62f, 0f), new Vector3(1.6f, 1.1f, 0.8f), 0.08f).Paint(DARK * 1.8f).Slab(0f, 0.06f, 0f, 1.75f, 0.12f, 0.95f);
    }

    // One half of the curtain. It hangs from its side of the door, so pulling it aside makes it narrow.
    private static void HospitalCurtain(MeshKit kit, int rank, int side)
    {
        const int FOLDS = 5;
        const float HIGH = EAVE - 0.08f, REACH = WARD - 0.04f;
        Color cloth = rank == 1 ? CANVAS * 0.72f : rank == 2 ? CANVAS * 0.9f : LINEN * (rank == 3 ? 0.78f : 0.88f);
        kit.At(Vector3.zero);
        Vector3 On(int fold, float y) => new Vector3(-side * REACH * fold / FOLDS, y, fold % 2 == 0 ? 0f : -0.12f);
        for (int i = 0; i < FOLDS; i++)
        {
            float a = rank == 1 ? kit.Range(0.05f, 0.4f) : 0.04f, b = rank == 1 ? kit.Range(0.05f, 0.4f) : 0.04f;
            Sheet(kit, kit.Vary(cloth, 0.05f), cloth * 0.7f, 0.05f, Vector3.back, On(i, a), On(i + 1, b), On(i + 1, HIGH), On(i, HIGH));
        }
        if (side < 0) return;
        Vector3 middle = new Vector3(-REACH * 0.5f, 1.15f, -0.16f);
        kit.Paint(CREAM * (rank == 1 ? 0.75f : 0.95f)).Panel(middle, Vector3.back, 0.85f, 0.85f, rank == 1 ? 5f : 0f);
        Cross(kit, middle + Vector3.back * 0.02f, Vector3.back, 0.62f, TEAL);
    }

    private static void HospitalInside(MeshKit kit, int rank)
    {
        // The table she works at: a door on two crates, then wood, then steel.
        kit.At(Vector3.zero);
        if (rank == 1)
        {
            Crate(kit, -0.75f, 0f, -1.38f, 0.8f, 6f);
            Crate(kit, 0.75f, 0f, -1.38f, 0.8f, -9f);
            kit.Paint(CREAM * 0.62f).Slab(new Vector3(0f, 0.86f, -1.38f), new Vector3(2.1f, 0.09f, 0.72f), new Vector3(0f, 2f, 0f)).Paint(CREAM * 0.5f).Panel(new Vector3(-0.5f, 0.91f, -1.38f), Vector3.up, 0.7f, 0.5f).Panel(new Vector3(0.5f, 0.91f, -1.38f), Vector3.up, 0.7f, 0.5f);
        }
        else
        {
            Color table = rank == 2 ? PLANK : STEEL * 1.25f;
            kit.Paint(table).Slab(0f, 0.87f, -1.38f, 2.3f, 0.08f, 0.72f).Paint(table * 0.8f).Slab(0f, 0.35f, -1.38f, 2.1f, 0.05f, 0.6f);
            for (int i = 0; i < 4; i++) kit.Paint(table * 0.7f).Slab((i & 1) * 2.1f - 1.05f, 0.43f, -1.66f + (i >> 1) * 0.56f, 0.07f, 0.86f, 0.07f);
            for (int i = 0; i < 3; i++) MedCrate(kit, new Vector3(-0.7f + i * 0.7f, 0.38f, -1.38f), i * 14f - 10f, 0.32f);
        }
        const float TABLE = 0.92f;
        // Bandages, bottles, a tray of instruments.
        kit.At(new Vector3(0.72f, TABLE, -1.45f), new Vector3(0f, 12f, 0f)).Paint(STEEL * 1.2f).Slab(0f, 0.015f, 0f, 0.42f, 0.03f, 0.26f);
        for (int i = 0; i < 4; i++) kit.Paint(STEEL * 1.7f).Slab(new Vector3(-0.13f + i * 0.085f, 0.04f, 0f), new Vector3(0.018f, 0.012f, 0.18f), new Vector3(0f, i * 6f - 9f, 0f));
        for (int i = 0; i < 3; i++) kit.At(new Vector3(-0.62f - i % 2 * 0.17f, TABLE, -1.5f + i * 0.13f)).Paint(kit.Vary(LINEN * 1.05f, 0.05f)).Bone(Vector3.zero, Vector3.up * 0.1f, 0.07f, 0.07f, 8);
        Color[] glass = { new Color(0.5f, 0.3f, 0.14f), TEAL * 1.2f, new Color(0.62f, 0.7f, 0.68f) };
        for (int i = 0; i < 2 + rank; i++) Bottle(kit, new Vector3(-1f + (i % 3) * 0.11f, TABLE, -1.24f - i / 3 * 0.12f), glass[i % 3], 0.9f + i % 2 * 0.25f);

        // Beds along both sides. At first there is one, on pallets.
        kit.At(Vector3.zero);
        if (rank == 1)
        {
            kit.At(new Vector3(1.05f, 0f, 0.75f), new Vector3(0f, 6f, 0f)).Paint(PLANK * 0.7f).Slab(0f, 0.14f, 0f, 1f, 0.28f, 2.1f).Paint(LINEN * 0.65f).Slab(0f, 0.36f, 0f, 0.9f, 0.16f, 1.95f).Paint(CLOTH * 0.9f).Slab(0f, 0.46f, -0.3f, 0.95f, 0.08f, 1.2f).Paint(LINEN * 0.8f).Slab(0f, 0.5f, 0.75f, 0.6f, 0.13f, 0.34f);
        }
        else
        {
            foreach (int side in new[] { -1, 1 }) SceneryKit.Bed(kit, new Vector3(side * 1.3f, 0f, 0.85f), 180f);
        }
        // Shelves at the back wall.
        Shelf(kit, new Vector3(-0.2f, 0f, 1.95f), 1.3f, rank == 1 ? 2 : 4, 0.42f, rank >= 3 ? STEEL : PLANK * 0.85f);
        for (int i = 0; i < 3 + rank * 3; i++) Bottle(kit, new Vector3(-0.72f + i % 6 * 0.2f, 0.48f + i / 6 * 0.42f, 1.9f), glass[(i * 2 + i / 6) % 3], 1f + i % 3 * 0.12f);
        if (rank >= 3)
        {
            foreach (int side in new[] { -1, 1 })
            {
                // Drips.
                kit.At(new Vector3(side * 0.72f, 0f, 0.7f)).Paint(STEEL * 1.2f).Bone(Vector3.zero, Vector3.up * 1.95f, 0.02f, 0.02f, 4).Slab(0f, 1.95f, 0f, 0.3f, 0.02f, 0.02f).Slab(0f, 0.03f, 0f, 0.36f, 0.04f, 0.36f);
                kit.Paint(new Color(0.66f, 0.82f, 0.8f), 0.15f).Slab(side * 0.12f, 1.75f, 0f, 0.13f, 0.24f, 0.05f);
            }
        }
        if (rank == 4)
        {
            foreach (int side in new[] { -1, 1 })
            {
                // Monitors at the heads of the beds.
                kit.At(new Vector3(side * 0.72f, 1.28f, 1.55f), new Vector3(0f, side * -14f, 0f)).Paint(CREAM * 0.9f).Slab(0f, 0f, 0f, 0.5f, 0.38f, 0.2f).Paint(SCREEN * 0.35f, 0.5f).Panel(new Vector3(0f, 0.01f, -0.105f), Vector3.back, 0.41f, 0.29f);
                for (int i = 0; i < 6; i++) kit.Paint(SCREEN, 1f).Panel(new Vector3(-0.17f + i * 0.068f, 0.02f + (i == 2 ? 0.09f : i == 3 ? -0.06f : 0f), -0.11f), Vector3.back, 0.07f, 0.018f, i == 2 ? 50f : i == 3 ? -60f : 0f);
                kit.Paint(STEEL).Bone(new Vector3(0f, -0.19f, 0f), new Vector3(0f, -1.25f, 0f), 0.03f, 0.03f, 4);
            }
        }

        if (rank <= 2)
        {
            Lantern(kit, new Vector3(-0.85f, 2.1f, -0.7f), LAMP);
            if (rank == 2) Lantern(kit, new Vector3(0.85f, 2.1f, -0.5f), LAMP);
            kit.LampLit(new Vector3(-0.4f, 2f, -1f), rank == 1 ? 3.6f : 4.6f, rank == 1 ? 1f : 1.1f);
            return;
        }
        // Work lamps on a rail.
        kit.At(new Vector3(0f, 2.35f, -0.6f)).Paint(STEEL * 0.7f).Slab(0f, 0.06f, 0f, 2.6f, 0.05f, 0.08f);
        for (int i = -1; i <= 1; i++) kit.Paint(WHITE_LAMP, 1f).Slab(i * 0.85f, 0f, 0f, 0.55f, 0.06f, 0.14f);
        kit.LampLit(new Vector3(0f, 2.2f, -0.9f), 5f, 1.15f);
    }
    #endregion

    // Workshop
    #region
    private const float GARAGE = 2.9f, GARAGE_DEEP = 2.1f, BAY_LEFT = -2.7f, BAY_RIGHT = 0.4f, BAY_HIGH = 2.5f; // Half as wide, half as deep, and the open bay.

    private static float GarageHigh(int rank) => rank >= 3 ? 3.3f : 3f;

    // Two bays: she works in the left one, and the right one holds whatever she works on next.
    private static void Workshop(MeshKit kit, int rank)
    {
        float high = GarageHigh(rank);
        Color wall = rank == 1 ? SectorArt.WALLS[2] * 0.7f : rank == 2 ? PLANK * 0.92f : new Color(0.6f, 0.49f, 0.32f) * (rank == 3 ? 0.85f : 1f);
        kit.At(Vector3.zero);
        if (rank == 2)
        {
            PlankWall(kit, new Vector3(-GARAGE, 0f, GARAGE_DEEP), new Vector3(GARAGE, 0f, GARAGE_DEEP), 0f, high, wall * 0.9f);
            for (int side = -1; side <= 1; side += 2) PlankWall(kit, new Vector3(side * GARAGE, 0f, -GARAGE_DEEP), new Vector3(side * GARAGE, 0f, GARAGE_DEEP), 0f, high, wall);
            PlankWall(kit, new Vector3(-GARAGE, 0f, -GARAGE_DEEP), new Vector3(GARAGE, 0f, -GARAGE_DEEP), BAY_HIGH, high, wall);
            PlankWall(kit, new Vector3(BAY_RIGHT + 0.1f, 0f, -GARAGE_DEEP), new Vector3(GARAGE, 0f, -GARAGE_DEEP), 0f, 1.05f, wall);
        }
        else
        {
            kit.Paint(wall).Slab(0f, high * 0.5f, GARAGE_DEEP, GARAGE * 2f, high, 0.16f).Slab(-GARAGE, high * 0.5f, 0f, 0.16f, high, GARAGE_DEEP * 2f);
            kit.Paint(wall).Slab(GARAGE, rank == 1 ? 1f : high * 0.5f, 0f, 0.16f, rank == 1 ? 2f : high, GARAGE_DEEP * 2f);
            kit.Paint(wall * 1.05f).Slab(rank == 1 ? -1.2f : 0f, (BAY_HIGH + high) * 0.5f, -GARAGE_DEEP, rank == 1 ? 3.5f : GARAGE * 2f, high - BAY_HIGH, 0.16f);
            for (int i = 0; i < 9 && rank >= 3; i++) kit.Paint(kit.Vary(wall * 0.82f, 0.06f)).Panel(new Vector3(Mathf.Lerp(-GARAGE + 0.15f, GARAGE - 0.15f, i / 8f), (BAY_HIGH + high) * 0.5f, -GARAGE_DEEP - 0.09f), Vector3.back, 0.14f, high - BAY_HIGH);
        }
        foreach (float x in new[] { -GARAGE + 0.1f, BAY_RIGHT + 0.12f, GARAGE - 0.1f }) kit.Paint(rank <= 2 ? WOOD : STEEL * 0.6f).Slab(x, BAY_HIGH * 0.5f, -GARAGE_DEEP - 0.02f, 0.22f, BAY_HIGH, 0.22f);
        // Oil on the floor.
        kit.Paint(SectorArt.CONCRETE * 0.55f, 0.06f).Panel(new Vector3(0f, 0.03f, 0f), Vector3.up, GARAGE * 2f - 0.1f, GARAGE_DEEP * 2f - 0.1f).Paint(DARK * 1.6f).Spot(new Vector3(0.9f, 0.045f, -0.4f), 0.5f);

        if (rank == 1)
        {
            // Half of the roof came down on the car.
            kit.Paint(RUST * 0.9f).Slab(new Vector3(-1.35f, 3.08f, 0f), new Vector3(3.2f, 0.12f, 4.6f), new Vector3(0f, 0f, 2.5f));
            kit.Paint(RUST * 0.6f, 0.05f).Panel(new Vector3(-1.35f, 3.01f, 0f), Vector3.down, 3.1f, 4.4f);
            kit.Paint(RUST * 0.75f).Slab(new Vector3(1.6f, 2f, 0.35f), new Vector3(3.2f, 0.12f, 3.5f), new Vector3(0f, 0f, -36f));
            kit.At(new Vector3(1.65f, 0f, -0.75f), new Vector3(0f, 188f, 0f));
            Car(kit, SectorArt.CARS[1], 1, true);
            kit.At(new Vector3(2.6f, 0f, -3f));
            Drum(kit, Vector3.zero, RUST);
            Drum(kit, new Vector3(-0.8f, 0f, -0.1f), GRAY_TEAL, true);
            kit.At(Vector3.zero);
            for (int i = 0; i < 8; i++) kit.Paint(kit.Vary(wall, 0.15f)).Slab(new Vector3(kit.Range(0.6f, 3.4f), 0.12f, kit.Range(-3.4f, -2.4f)), new Vector3(kit.Range(0.25f, 0.6f), 0.26f, 0.4f), new Vector3(kit.Range(-14f, 14f), kit.Range(0f, 180f), 0f));
            return;
        }

        // A gable of boards or sheets, its ridge from left to right.
        const int SHEETS = 7;
        float ridge = high + 0.62f, eave = high - 0.02f;
        for (int side = -1; side <= 1; side += 2)
        {
            Sheet(kit, wall * 0.9f, wall * 0.5f, 0.05f, Vector3.right * side, new Vector3(side * GARAGE, eave, -GARAGE_DEEP), new Vector3(side * GARAGE, eave, GARAGE_DEEP), new Vector3(side * GARAGE, ridge, 0f));
            for (int i = 0; i < SHEETS; i++)
            {
                float from = Mathf.Lerp(-GARAGE - 0.2f, GARAGE + 0.2f, i / (float)SHEETS), to = Mathf.Lerp(-GARAGE - 0.2f, GARAGE + 0.2f, (i + 1f) / SHEETS);
                Color roof = rank == 2 ? WOOD * 1.1f : i == 5 && rank == 3 ? RUST : STEEL * 0.7f;
                Sheet(kit, kit.Vary(roof, 0.08f), roof * 0.6f, 0.05f, new Vector3(0f, 1f, side * 0.3f), new Vector3(from, eave - 0.08f, side * (GARAGE_DEEP + 0.3f)), new Vector3(to, eave - 0.08f, side * (GARAGE_DEEP + 0.3f)), new Vector3(to, ridge, 0f), new Vector3(from, ridge, 0f));
            }
        }
        // Skylights: from above the roof is most of what shows.
        for (int i = 0; i < rank - 1 && rank >= 3; i++) kit.Paint(HOT_GLASS, 0.35f).Slab(new Vector3((i - (rank - 2) * 0.5f) * 1.9f, high + 0.35f, -1.05f), new Vector3(0.85f, 0.16f, 0.9f), new Vector3(-16f, 0f, 0f));

        float bay = (BAY_RIGHT + GARAGE) * 0.5f, wide = GARAGE - BAY_RIGHT - 0.3f;
        if (rank == 2)
        {
            // Half open, with a truck's tires stacked behind the wall.
            for (int i = 0; i < 4; i++) kit.Paint(TIRE * 1.3f).Lathe(new Vector3(bay + (i % 2) * 0.75f - 0.35f, 0.25f + i / 2 * 0.27f + 0.8f, -GARAGE_DEEP + 0.8f), Vector3.zero, Vector3.one, 9, false, new Vector2(0.38f, -0.12f), new Vector2(0.38f, 0.12f));
            Drum(kit, new Vector3(2.4f, 0f, -2.8f), GRAY_TEAL);
            Crate(kit, 1.5f, 0f, -2.8f, 0.7f, 14f);
            return;
        }
        // The other bay is shut.
        for (int i = 0; i < 6; i++) kit.Paint(kit.Vary(FADED_RED, 0.06f)).Slab(new Vector3(bay, (i + 0.5f) * BAY_HIGH / 6f, -GARAGE_DEEP - 0.02f), new Vector3(wide, BAY_HIGH / 6f * 0.97f, 0.09f), new Vector3(-7f, 0f, 0f));
        if (rank == 3)
        {
            Drum(kit, new Vector3(2.5f, 0f, -2.9f), RUST);
            Crate(kit, 1.5f, 0f, -2.9f, 0.8f, 9f);
            return;
        }
        kit.At(new Vector3(2.9f, 0f, -3.5f), new Vector3(0f, 184f, 0f));
        Generator(kit, FADED_RED);
        // A small crane that reaches over the yard, clear of the sign.
        Vector3 foot = new Vector3(-3.7f, 0f, -1.2f), mast = foot + Vector3.up * 5.2f, tip = mast + new Vector3(0.4f, 0.5f, -2.6f);
        kit.At(Vector3.zero).Paint(OCHRE).Bone(foot, mast, 0.17f, 0.13f, 4).Bone(mast - Vector3.up * 0.3f, tip, 0.12f, 0.08f, 4);
        kit.Paint(DARK * 2f).Bone(tip, tip + Vector3.down * 2.3f, 0.03f, 0.03f, 3).Slab(tip + Vector3.down * 2.5f, new Vector3(0.75f, 0.5f, 0.55f));
    }

    // Built around the edge it hangs from: a curtain and two doors at the side, a shutter at the top.
    private static void WorkshopLid(MeshKit kit, int rank, int side)
    {
        const float WIDE = BAY_RIGHT - BAY_LEFT, HALF = WIDE * 0.5f;
        kit.At(Vector3.zero);
        if (rank == 1)
        {
            const int FOLDS = 6;
            Vector3 On(int fold, float y) => new Vector3(WIDE * fold / FOLDS, y, fold % 2 == 0 ? 0f : -0.13f);
            for (int i = 0; i < FOLDS; i++) Sheet(kit, kit.Vary(TARP * 1.05f, 0.07f), TARP * 0.7f, 0.05f, Vector3.back, On(i, kit.Range(0.05f, 0.35f)), On(i + 1, kit.Range(0.05f, 0.35f)), On(i + 1, BAY_HIGH), On(i, BAY_HIGH));
            return;
        }
        if (rank == 2)
        {
            for (int i = 0; i < 4; i++) kit.Paint(kit.Vary(PLANK * 1.02f, 0.1f)).Slab(-side * (i + 0.5f) * HALF / 4f, BAY_HIGH * 0.5f, 0f, HALF / 4f * 0.96f, BAY_HIGH - 0.08f, 0.1f);
            foreach (float y in new[] { 0.45f, 2.05f }) kit.Paint(WOOD * 0.8f).Slab(-side * HALF * 0.5f, y, -0.08f, HALF * 0.94f, 0.18f, 0.08f);
            kit.Paint(WOOD * 0.8f).Slab(new Vector3(-side * HALF * 0.5f, 1.25f, -0.075f), new Vector3(2.05f, 0.16f, 0.07f), new Vector3(0f, 0f, side * -46f));
            return;
        }
        const int SLATS = 9;
        for (int i = 0; i < SLATS; i++) kit.Paint(kit.Vary(rank == 4 ? TEAL * 0.8f : STEEL * 0.8f, 0.05f)).Slab(new Vector3(0f, -(i + 0.5f) * BAY_HIGH / SLATS, 0f), new Vector3(WIDE - 0.1f, BAY_HIGH / SLATS * 0.97f, 0.08f), new Vector3(-8f, 0f, 0f));
        kit.Paint(OCHRE).Slab(0f, -BAY_HIGH + 0.08f, -0.03f, WIDE - 0.1f, 0.12f, 0.1f);
    }

    private static void WorkshopInside(MeshKit kit, int rank)
    {
        const float X = -1.2f, BENCH = 0.98f, FRONT = -1.62f;
        kit.At(Vector3.zero);
        // The bench: boards on drums, then wood, then steel with drawers.
        if (rank == 1)
        {
            foreach (int side in new[] { -1, 1 }) Drum(kit, new Vector3(X + side * 0.85f, 0f, FRONT), side < 0 ? RUST : GRAY_TEAL);
            kit.Paint(PLANK * 0.95f).Slab(new Vector3(X, BENCH - 0.05f, FRONT - 0.17f), new Vector3(2.7f, 0.1f, 0.33f), new Vector3(0f, 1f, 0f)).Slab(X, BENCH - 0.05f, FRONT + 0.17f, 2.6f, 0.1f, 0.33f);
        }
        else
        {
            Color bench = rank == 2 ? PLANK * 1.05f : STEEL * 1.05f;
            kit.Paint(bench).Slab(X, BENCH - 0.05f, FRONT, 2.7f, 0.1f, 0.74f);
            foreach (int side in new[] { -1, 1 })
            {
                kit.Paint(rank == 2 ? WOOD : FADED_RED * 1.05f).Slab(X + side * 0.95f, 0.46f, FRONT, rank == 2 ? 0.14f : 0.62f, 0.92f, 0.62f);
                for (int i = 0; i < 3 && rank >= 3; i++) kit.Paint(FADED_RED * 0.75f).Panel(new Vector3(X + side * 0.95f, 0.22f + i * 0.27f, FRONT - 0.32f), Vector3.back, 0.52f, 0.21f).Paint(STEEL * 1.3f).Slab(X + side * 0.95f, 0.27f + i * 0.27f, FRONT - 0.34f, 0.2f, 0.025f, 0.03f);
            }
        }
        // What she works on: a small engine, open at the top.
        kit.At(new Vector3(X - 0.02f, BENCH, FRONT - 0.13f), new Vector3(0f, 14f, 0f)).Paint(DARK * 3.4f).Slab(0f, 0.12f, 0f, 0.52f, 0.24f, 0.3f).Paint(STEEL * 0.9f).Slab(0f, 0.26f, 0f, 0.46f, 0.05f, 0.24f);
        for (int i = 0; i < 3; i++) kit.Paint(STEEL * 1.3f).Bone(new Vector3(-0.15f + i * 0.15f, 0.28f, 0f), new Vector3(-0.15f + i * 0.15f, 0.34f, 0f), 0.05f, 0.05f, 7).Paint(STEEL * 0.7f).Slab(new Vector3(-0.16f + i * 0.16f, 0.12f, -0.16f), new Vector3(0.1f, 0.14f, 0.03f));
        // Toolbox, bolts, a vise.
        kit.At(new Vector3(X + 0.95f, BENCH, FRONT), new Vector3(0f, -14f, 0f)).Paint(FADED_RED * 1.1f).Slab(0f, 0.11f, 0f, 0.48f, 0.22f, 0.24f).Paint(STEEL).Bone(new Vector3(-0.15f, 0.27f, 0f), new Vector3(0.15f, 0.27f, 0f), 0.016f, 0.016f, 4).Slab(-0.15f, 0.24f, 0f, 0.02f, 0.07f, 0.02f).Slab(0.15f, 0.24f, 0f, 0.02f, 0.07f, 0.02f);
        Vise(kit, new Vector3(X - 0.95f, BENCH, FRONT - 0.1f), -18f);
        for (int i = 0; i < 6; i++) kit.At(new Vector3(X + 0.45f + i % 3 * 0.07f, BENCH, FRONT - 0.18f + i / 3 * 0.08f)).Paint(STEEL * 1.2f).Bone(Vector3.zero, Vector3.up * 0.045f, 0.025f, 0.025f, 6);

        // Tools on a board at the back, more of them at each Rank.
        const float BACK = GARAGE_DEEP - 0.16f;
        kit.At(new Vector3(X, 0f, BACK)).Paint(rank >= 3 ? new Color(0.36f, 0.38f, 0.38f) : PLANK * 0.7f).Slab(0f, 1.65f, 0f, 2.6f, 1.25f, 0.06f);
        for (int i = 0; i < 4 + rank * 2; i++)
        {
            float x = -1.12f + i % 6 * 0.43f, y = 1.95f - i / 6 * 0.6f, size = 0.32f + i % 3 * 0.07f;
            kit.At(new Vector3(X + x, y, BACK - 0.06f), new Vector3(0f, 0f, i % 2 * 12f - 6f)).Paint(STEEL * (1f + i % 2 * 0.25f)).Slab(0f, 0f, 0f, 0.045f, size, 0.025f);
            if (i % 3 == 0) kit.Paint(WOOD * 1.1f).Slab(0f, -size * 0.35f, -0.01f, 0.06f, size * 0.5f, 0.04f).Paint(DARK * 3f).Slab(0f, size * 0.5f, 0f, 0.2f, 0.08f, 0.06f);
            else foreach (int side in new[] { -1, 1 }) kit.Slab(new Vector3(side * 0.035f, size * 0.55f, 0f), new Vector3(0.035f, 0.09f, 0.028f), new Vector3(0f, 0f, side * -14f));
        }
        for (int i = 0; i < 3; i++) kit.At(new Vector3(X - 1.05f + i * 0.05f, 0.14f + i * 0.25f, 1.2f)).Paint(TIRE * 1.4f).Lathe(Vector3.zero, Vector3.zero, Vector3.one, 10, false, new Vector2(0.2f, -0.11f), new Vector2(0.36f, -0.11f), new Vector2(0.36f, 0.11f), new Vector2(0.2f, 0.11f));
        if (rank >= 3)
        {
            // An engine on a chain, waiting for its car.
            kit.At(new Vector3(X + 0.95f, 0f, 0.75f)).Paint(DARK * 2.4f).Bone(new Vector3(0f, 3.2f, 0f), new Vector3(0f, 1.95f, 0f), 0.025f, 0.025f, 4).Paint(DARK * 3.2f).Slab(0f, 1.62f, 0f, 0.62f, 0.42f, 0.5f).Paint(STEEL).Slab(0f, 1.88f, 0f, 0.5f, 0.12f, 0.4f).Paint(BRASS * 0.9f).Bone(new Vector3(-0.31f, 1.55f, 0f), new Vector3(-0.42f, 1.55f, 0f), 0.13f, 0.13f, 8);
        }

        Color light = rank >= 3 ? WHITE_LAMP : LAMP;
        if (rank <= 2)
        {
            Lantern(kit, new Vector3(X + 0.72f, 2.2f, -0.7f), light);
            if (rank == 2) Lantern(kit, new Vector3(X - 0.8f, 2.2f, -0.5f), light);
        }
        else
        {
            kit.At(new Vector3(X, 2.6f, -0.8f)).Paint(STEEL * 0.6f).Slab(0f, 0.07f, 0f, 2.5f, 0.05f, 0.16f);
            for (int i = 0; i < rank - 1; i++) kit.Paint(light, 1f).Slab((i - (rank - 2) * 0.5f) * 0.85f, 0f, 0f, 0.6f, 0.06f, 0.12f);
        }
        kit.LampLit(new Vector3(X + 0.25f, 2.3f, -1.05f), rank == 1 ? 3.8f : 4.8f, rank == 1 ? 1f : 1.1f);
    }
    #endregion

    // Campfire
    #region
    private static void Campfire(MeshKit kit, int rank)
    {
        kit.At(Vector3.zero);
        for (int i = 0; i < PEOPLE; i++)
        {
            float angle = FireAngle(i);
            kit.At(Quaternion.Euler(0f, angle, 0f) * Vector3.forward * (RING / FIRE_SCALE), new Vector3(0f, angle + 180f, 0f));
            Seat(kit, rank, i);
        }
        kit.At(Vector3.zero);
        if (rank == 1)
        {
            Drum(kit, Vector3.zero, RUST * 0.8f);
            kit.Paint(HOT_GLASS, 0.6f).Lathe(new Vector3(0f, 0.93f, 0f), Vector3.zero, Vector3.one, 8, false, new Vector2(0.27f, 0f), new Vector2(0.1f, 0.03f));
            for (int i = 0; i < 7; i++)
            {
                // Holes punched into the drum, all over it: a tidy row looks like a face.
                Vector3 way = Quaternion.Euler(0f, 22.5f + Mathf.Floor(i * 2.6f % 8f) * 45f, 0f) * Vector3.forward;
                kit.Paint(HOT_GLASS, 0.8f).Panel(way * 0.305f + Vector3.up * (0.14f + i * 0.09f), way, 0.06f, 0.06f, 45f);
            }
            return;
        }

        int stones = 8 + rank;
        for (int i = 0; i < stones; i++)
        {
            float angle = i * 360f / stones, size = rank == 2 ? kit.Range(0.75f, 1f) : 1f;
            kit.Paint(kit.Vary(SectorArt.CONCRETE * (rank == 2 ? 0.7f : 0.8f), 0.12f)).Brick(Quaternion.Euler(0f, angle, 0f) * Vector3.forward * 0.85f + Vector3.up * 0.17f * size, new Vector3(0.5f, 0.36f, 0.32f) * size, 0.07f, new Vector3(0f, angle, 0f));
        }
        kit.Paint(HOT_GLASS * 0.7f, 0.5f).Spot(Vector3.up * 0.1f, 0.68f);
        for (int i = 0; i < 4; i++) kit.Paint(kit.Vary(WOOD * 0.7f, 0.15f)).Bone(Quaternion.Euler(0f, i * 90f + 20f, 0f) * Vector3.forward * 0.62f + Vector3.up * 0.12f, Vector3.up * 0.62f, 0.09f, 0.06f, 5);
        if (rank != 3) return;
        // A pot over the fire.
        for (int i = 0; i < 3; i++) kit.Paint(STEEL * 0.5f).Bone(Quaternion.Euler(0f, i * 120f + 30f, 0f) * Vector3.forward * 0.98f, Vector3.up * 1.95f, 0.035f, 0.03f, 4);
        kit.Paint(DARK * 2f).Bone(Vector3.up * 1.95f, Vector3.up * 1.5f, 0.015f, 0.015f, 3).Lathe(new Vector3(0f, 1.2f, 0f), Vector3.zero, Vector3.one, 8, false, new Vector2(0.15f, 0f), new Vector2(0.26f, 0.08f), new Vector2(0.25f, 0.3f), new Vector2(0.28f, 0.32f));
    }

    // 0.46 high in the space of the fire, which is what a seated Specialist needs. Whatever was found, then logs, then benches.
    private static void Seat(MeshKit kit, int rank, int index)
    {
        const float HIGH = 0.46f;
        if (rank == 1)
        {
            switch (index % 4)
            {
                case 0: kit.Paint(kit.Vary(SectorArt.CONCRETE * 0.75f, 0.1f)).Slab(new Vector3(0f, HIGH * 0.5f, -0.05f), new Vector3(0.75f, HIGH, 0.5f), new Vector3(0f, 9f, 0f)); break;
                case 1: for (int i = 0; i < 2; i++) kit.Paint(TIRE * 1.5f).Lathe(new Vector3(0.03f * i, 0.115f + i * 0.23f, -0.05f), Vector3.zero, Vector3.one, 9, false, new Vector2(0.36f, -0.115f), new Vector2(0.36f, 0.115f)); break;
                case 2: Crate(kit, 0f, 0f, -0.05f, HIGH, 11f); break;
                default: kit.Paint(kit.Vary(GRAY_TEAL * 0.8f, 0.1f)).Bone(new Vector3(-0.38f, 0.23f, -0.05f), new Vector3(0.38f, 0.23f, -0.05f), 0.24f, 0.24f, 8); break;
            }
            return;
        }
        if (rank == 2)
        {
            kit.Paint(kit.Vary(WOOD * 1.1f, 0.12f)).Bone(new Vector3(-0.55f, 0.23f, -0.05f), new Vector3(0.55f, 0.24f, -0.05f), 0.25f, 0.23f, 7);
            for (int side = -1; side <= 1; side += 2) kit.Paint(PLANK * 1.1f).Panel(new Vector3(side * 0.552f, 0.235f, -0.05f), Vector3.right * side, 0.3f, 0.3f, 45f);
            return;
        }
        kit.Paint(kit.Vary(PLANK * 0.95f, 0.08f)).Brick(new Vector3(0f, HIGH - 0.05f, -0.05f), new Vector3(1.15f, 0.1f, 0.46f), 0.03f);
        for (int side = -1; side <= 1; side += 2) kit.Paint(WOOD * 0.8f).Slab(side * 0.42f, HIGH * 0.5f - 0.05f, -0.05f, 0.12f, HIGH - 0.1f, 0.38f);
        if (rank < 4) return;
        // A back to lean on, and a blanket over every other one.
        kit.Paint(PLANK * 0.85f).Slab(new Vector3(0f, 0.85f, -0.34f), new Vector3(1.15f, 0.2f, 0.06f), new Vector3(-8f, 0f, 0f));
        for (int side = -1; side <= 1; side += 2) kit.Paint(WOOD * 0.8f).Slab(new Vector3(side * 0.46f, 0.66f, -0.31f), new Vector3(0.08f, 0.56f, 0.06f), new Vector3(-8f, 0f, 0f));
        if (index % 2 == 0) kit.Paint(index % 4 == 0 ? CLOTH * 1.1f : TEAL * 0.9f).Slab(new Vector3(-0.3f, 0.8f, -0.35f), new Vector3(0.4f, 0.34f, 0.1f), new Vector3(-8f, 0f, 0f)).Slab(-0.3f, HIGH + 0.015f, -0.1f, 0.4f, 0.03f, 0.4f);
    }

    // What somebody recovers on, its head end toward -Z and its top at CotHigh: a stretcher on the ground, a wooden cot, a
    // steel stretcher on wheels, a real bed with a drip.
    private static void Cot(MeshKit kit, int rank)
    {
        const float WIDE = 0.86f, LONG = 2.3f;
        float high = CotHigh(rank);
        Color cloth = rank == 1 ? CANVAS * 0.75f : rank == 2 ? CANVAS * 0.95f : LINEN;
        kit.At(Vector3.zero);
        if (rank <= 2)
        {
            for (int side = -1; side <= 1; side += 2) kit.Paint(WOOD * (rank == 1 ? 1f : 0.9f)).Bone(new Vector3(side * WIDE * 0.5f, high - 0.03f, -LONG * 0.56f), new Vector3(side * WIDE * 0.5f, high - 0.03f, LONG * 0.56f), 0.045f, 0.045f, 5);
            kit.Paint(cloth).Slab(0f, high - 0.05f, 0f, WIDE, 0.07f, LONG * 0.94f);
            if (rank == 1) for (int end = -1; end <= 1; end += 2) kit.Paint(PLANK * 0.7f).Slab(0f, 0.04f, end * LONG * 0.36f, WIDE * 1.05f, 0.08f, 0.14f);
            else for (int end = -1; end <= 1; end += 2) for (int side = -1; side <= 1; side += 2) kit.Paint(WOOD).Slab(new Vector3(side * WIDE * 0.24f, high * 0.47f, end * LONG * 0.36f), new Vector3(0.07f, high * 1.25f, 0.07f), new Vector3(0f, 0f, side * 42f));
        }
        else
        {
            Color frame = rank == 3 ? STEEL * 0.95f : CREAM * 0.85f;
            kit.Paint(cloth).Brick(new Vector3(0f, high - 0.08f, 0f), new Vector3(WIDE, 0.16f, LONG * 0.95f), 0.03f);
            kit.Paint(frame).Slab(0f, high - 0.2f, 0f, WIDE * 1.04f, 0.07f, LONG);
            for (int end = -1; end <= 1; end += 2)
            {
                if (rank == 4) kit.Paint(frame).Slab(0f, high + (end < 0 ? 0.16f : 0.02f), end * LONG * 0.5f, WIDE * 1.06f, end < 0 ? 0.62f : 0.4f, 0.06f);
                for (int side = -1; side <= 1; side += 2)
                {
                    kit.Paint(frame * 0.8f).Slab(side * WIDE * 0.42f, (high - 0.2f) * 0.5f + 0.05f, end * LONG * 0.4f, 0.05f, high - 0.24f, 0.05f);
                    kit.Paint(TIRE * 1.6f).Bone(new Vector3(side * WIDE * 0.42f - 0.03f, 0.07f, end * LONG * 0.4f), new Vector3(side * WIDE * 0.42f + 0.03f, 0.07f, end * LONG * 0.4f), 0.07f, 0.07f, 7);
                }
            }
            if (rank == 3) for (int side = -1; side <= 1; side += 2) kit.Paint(frame).Bone(new Vector3(side * WIDE * 0.55f, high + 0.1f, -0.1f), new Vector3(side * WIDE * 0.55f, high + 0.1f, 0.75f), 0.022f, 0.022f, 4);
        }
        kit.Paint(LINEN * (rank == 1 ? 0.75f : 1f)).Brick(new Vector3(0f, high + 0.045f, -LONG * 0.39f), new Vector3(0.62f, 0.11f, 0.38f), 0.04f, new Vector3(-7f, 0f, 0f));
        if (rank < 4) return;
        kit.Paint(STEEL * 1.2f).Bone(new Vector3(-WIDE * 0.62f, 0f, -LONG * 0.42f), new Vector3(-WIDE * 0.62f, 1.95f, -LONG * 0.42f), 0.022f, 0.02f, 4).Slab(-WIDE * 0.62f, 0.03f, -LONG * 0.42f, 0.36f, 0.05f, 0.36f).Slab(-WIDE * 0.62f, 1.94f, -LONG * 0.42f, 0.28f, 0.025f, 0.025f);
        kit.Paint(new Color(0.66f, 0.82f, 0.8f)).Slab(-WIDE * 0.62f + 0.11f, 1.75f, -LONG * 0.42f, 0.13f, 0.26f, 0.05f).Paint(CREAM).Bone(new Vector3(-WIDE * 0.62f + 0.11f, 1.62f, -LONG * 0.42f), new Vector3(-0.3f, high + 0.2f, -0.2f), 0.008f, 0.008f, 3);
    }
    #endregion

    // Stepping into them
    #region
    private struct Plan
    {
        public SanctuaryBuilding building;
        public Transform root; // The building, whose space everything below is in.
        public Vector3 origin;
        public float yaw, scale;
        public Action<MeshKit, int> inside;
        public VendorArt.Vendor vendor;
        public Vector3 stand, lamp; // Where the vendor stands, and the lamp in front of them, in their own space.
        public float vendorYaw;
        public List<(string name, Action<MeshKit, int> build, Vector3 hinge, Vector3 shut, Vector3 open, Vector3 size)> lids;
        public float tallAway, wideAway, wideView;
    }

    private static void Shops(StringBuilder log, Transform root, SerializedProperty shops, int rank, Transform armory, Transform hospital, Transform workshop, Material scenery, Material people)
    {
        // Lit by lamps that are painted on, in the colors of whatever they shine on.
        var light = new Color(1.5f, 1.12f, 0.72f);
        Material inside = SectorArt.Scenery("CampInside", light), vendorLook = CombatArt.Make("CampVendor", CombatArt.STYLIZED);
        inside.SetFloat("_GlowPaint", 1f);
        vendorLook.CopyPropertiesFromMaterial(people);
        vendorLook.SetColor("_GlowColor", light);
        vendorLook.SetFloat("_GlowPaint", 1f);

        Vector3 one = Vector3.one, none = Vector3.zero;
        bool isStrong = rank >= 3;
        var plans = new List<Plan>
        {
            new Plan
            {
                building = SanctuaryBuilding.Armory, root = armory, origin = ARMORY, yaw = ARMORY_YAW, scale = ARMORY_SCALE, inside = ArmoryInside, vendor = VendorArt.Gunsmith(rank),
                stand = isStrong ? new Vector3(0f, 0.08f, -0.05f) : rank == 2 ? new Vector3(0f, 0.1f, -0.42f) : new Vector3(0f, 0f, 0.3f), vendorYaw = isStrong ? 187f : 180f, lamp = isStrong ? new Vector3(0.3f, 2.2f, 1f) : new Vector3(0.45f, 1.5f, 0.95f),
                lids = new List<(string, Action<MeshKit, int>, Vector3, Vector3, Vector3, Vector3)> { ("Lid", ArmoryLid, ArmoryHinge(rank), new Vector3(isStrong ? -3f : rank == 2 ? -12f : 0f, 0f, 0f), new Vector3(isStrong ? 16f : rank == 2 ? 20f : 24f, 0f, 0f), one) },
                tallAway = 6.5f, wideAway = 7.6f, wideView = 40f
            },
            new Plan
            {
                building = SanctuaryBuilding.Hospital, root = hospital, origin = HOSPITAL, yaw = HOSPITAL_YAW, scale = HOSPITAL_SCALE, inside = HospitalInside, vendor = VendorArt.Nurse(rank),
                stand = new Vector3(0f, 0.04f, -0.86f), vendorYaw = 180f, lamp = new Vector3(0.35f, 1.9f, 0.9f),
                lids = new List<(string, Action<MeshKit, int>, Vector3, Vector3, Vector3, Vector3)>
                {
                    ("Curtain left", (kit, r) => HospitalCurtain(kit, r, -1), new Vector3(-WARD + 0.04f, 0f, -WARD_DEEP - 0.02f), none, none, new Vector3(0.16f, 1f, 1f)),
                    ("Curtain right", (kit, r) => HospitalCurtain(kit, r, 1), new Vector3(WARD - 0.04f, 0f, -WARD_DEEP - 0.02f), none, none, new Vector3(0.16f, 1f, 1f))
                },
                tallAway = 6.4f, wideAway = 7.2f, wideView = 42f
            },
            new Plan
            {
                building = SanctuaryBuilding.Workshop, root = workshop, origin = WORKSHOP, yaw = WORKSHOP_YAW, scale = WORKSHOP_SCALE, inside = WorkshopInside, vendor = VendorArt.Mechanic(rank),
                stand = new Vector3(-1.2f, 0.03f, -1.12f), vendorYaw = 180f, lamp = new Vector3(-0.25f, 2f, 0.9f),
                lids = rank >= 3 ? new List<(string, Action<MeshKit, int>, Vector3, Vector3, Vector3, Vector3)> { ("Shutter", (kit, r) => WorkshopLid(kit, r, 0), new Vector3((BAY_LEFT + BAY_RIGHT) * 0.5f, BAY_HIGH, -GARAGE_DEEP), none, none, new Vector3(1f, 0.1f, 1f)) }
                    : rank == 2 ? new List<(string, Action<MeshKit, int>, Vector3, Vector3, Vector3, Vector3)>
                    {
                        ("Door left", (kit, r) => WorkshopLid(kit, r, -1), new Vector3(BAY_LEFT, 0f, -GARAGE_DEEP - 0.08f), none, new Vector3(0f, 118f, 0f), one),
                        ("Door right", (kit, r) => WorkshopLid(kit, r, 1), new Vector3(BAY_RIGHT, 0f, -GARAGE_DEEP - 0.08f), none, new Vector3(0f, -112f, 0f), one)
                    }
                    : new List<(string, Action<MeshKit, int>, Vector3, Vector3, Vector3, Vector3)> { ("Curtain", (kit, r) => WorkshopLid(kit, r, 0), new Vector3(BAY_LEFT, 0f, -GARAGE_DEEP - 0.1f), none, none, new Vector3(0.1f, 1f, 1f)) },
                tallAway = 6.1f, wideAway = 6.3f, wideView = 48f
            }
        };

        shops.arraySize = plans.Count + 1;
        for (int i = 0; i < plans.Count; i++) AddShop(log, shops.GetArrayElementAtIndex(i), plans[i], rank, root, scenery, inside, vendorLook);

        // The fire is open to everybody. The crew sits above the roster on an upright screen, and beside it on a wide one.
        SerializedProperty fire = shops.GetArrayElementAtIndex(plans.Count);
        Vector3 focus = FIRE + new Vector3(0f, 0.8f, 0.5f);
        fire.FindPropertyRelative("building").intValue = (int)SanctuaryBuilding.Campfire;
        fire.FindPropertyRelative("focus").vector3Value = focus;
        fire.FindPropertyRelative("tallEye").vector3Value = focus + new Vector3(0f, 3.7f, -8.4f);
        fire.FindPropertyRelative("wideEye").vector3Value = focus + new Vector3(0f, 3.6f, -8.6f);
        fire.FindPropertyRelative("tallCenter").vector2Value = new Vector2(0.5f, 0.84f);
        fire.FindPropertyRelative("wideCenter").vector2Value = new Vector2(0.2f, 0.5f);
        fire.FindPropertyRelative("tallView").floatValue = 46f;
        fire.FindPropertyRelative("wideView").floatValue = 48f;
        fire.FindPropertyRelative("shades").arraySize = 0;
        // Its board sinks into the ground, or it would stand between the crew and whoever joins them.
        var letters = new MeshKit(rank * 1000 + 60) { ShadeReach = 0.5f, Wear = 0.07f };
        CampfireSign(letters, rank);
        Transform board = Show(root, "Campfire sign", SectorArt.Save(log, MESHES, $"Camp{rank}_CampfireSign", letters, Matrix4x4.identity, false, true), scenery).transform;
        board.localPosition = FIRE + new Vector3(0f, 0f, -3.3f);
        SerializedProperty lids = fire.FindPropertyRelative("lids");
        lids.arraySize = 1;
        SerializedProperty sinking = lids.GetArrayElementAtIndex(0);
        sinking.FindPropertyRelative("part").objectReferenceValue = board;
        sinking.FindPropertyRelative("shutTurn").vector3Value = sinking.FindPropertyRelative("openTurn").vector3Value = none;
        sinking.FindPropertyRelative("openSize").vector3Value = new Vector3(1f, 0.01f, 1f);
        fire.FindPropertyRelative("inside").objectReferenceValue = null;
    }

    private static void AddShop(StringBuilder log, SerializedProperty shop, Plan plan, int rank, Transform root, Material scenery, Material inside, Material vendorLook)
    {
        string prefix = $"Camp{rank}_{plan.building}";
        int seed = rank * 1000 + 20 + (int)plan.building * 10;
        Transform Pivot(Transform parent, string name, Vector3 at)
        {
            Transform pivot = new GameObject(name).transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = at;
            return pivot;
        }
        MeshKit Kit(int part, Action<MeshKit, int> build)
        {
            var kit = new MeshKit(seed + part) { ShadeReach = 0.5f, Wear = 0.07f };
            build(kit, rank);
            return kit;
        }

        var shades = new List<UnityEngine.Object> { plan.root.GetComponent<MeshRenderer>() };
        SerializedProperty lids = shop.FindPropertyRelative("lids");
        lids.arraySize = 0;
        void AddLid(Transform pivot, string name, MeshKit kit, Vector3 shut, Vector3 open, Vector3 size, bool hasShadow)
        {
            MeshRenderer lid = Show(pivot, name, SectorArt.Save(log, MESHES, $"{prefix}{name.Replace(" ", "")}", kit, Matrix4x4.identity, false, true), scenery);
            lid.transform.localRotation = Quaternion.Euler(shut);
            if (hasShadow) shades.Add(lid);
            else lid.shadowCastingMode = ShadowCastingMode.Off;
            SerializedProperty entry = lids.GetArrayElementAtIndex(lids.arraySize++);
            entry.FindPropertyRelative("part").objectReferenceValue = lid.transform;
            entry.FindPropertyRelative("shutTurn").vector3Value = shut;
            entry.FindPropertyRelative("openTurn").vector3Value = open;
            entry.FindPropertyRelative("openSize").vector3Value = size;
        }
        for (int i = 0; i < plan.lids.Count; i++)
        {
            var (name, build, hinge, shut, open, size) = plan.lids[i];
            AddLid(Pivot(plan.root, name + " hinge", hinge), name, Kit(1 + i, build), shut, open, size, plan.building == SanctuaryBuilding.Armory); // Doors and curtains stand in the shadow of their building.
        }
        // Its board turns around its lower edge, and lies flat for whoever stands below.
        Board board = BoardOf(plan.building, rank);
        Vector3 up = Quaternion.Euler(TIP, 0f, 0f) * Vector3.up * (board.letters * 0.8f);
        Quaternion facing = Quaternion.Euler(0f, plan.yaw, 0f);
        Transform edge = Pivot(root, plan.building + " sign hinge", plan.origin + facing * (board.at * plan.scale - up));
        edge.localRotation = facing;
        var letters = new MeshKit(seed + 6) { ShadeReach = 0.5f, Wear = 0.07f };
        Sign(letters, up, 0f, plan.building.ToString().ToUpperInvariant(), board.letters, board.board, board.ink, rank);
        AddLid(edge, "Sign", letters, Vector3.zero, new Vector3(62f, 0f, 0f), Vector3.one, true);

        MeshRenderer room = Show(plan.root, "Inside", SectorArt.Save(log, MESHES, prefix + "Inside", Kit(5, plan.inside), Matrix4x4.identity, false, true), inside);
        // Behind the counter, facing whoever comes in.
        Transform spot = Pivot(room.transform, "Vendor spot", plan.stand);
        spot.localRotation = Quaternion.Euler(0f, plan.vendorYaw, 0f);
        spot.localScale = Vector3.one * (FIGURE_SCALE / plan.scale);
        MeshRenderer Limb(Transform parent, string name, MeshKit kit, Vector3 pivot)
        {
            kit.LampLit(plan.lamp, 2.8f, rank >= 3 ? 0.9f : 0.75f);
            MeshRenderer limb = Show(parent, name, SectorArt.Save(log, MESHES, prefix + name.Replace(" ", ""), kit, Matrix4x4.Translate(-pivot), pivot == Vector3.zero, false), vendorLook);
            limb.transform.localPosition = pivot;
            limb.shadowCastingMode = ShadowCastingMode.Off;
            return limb;
        }
        MeshRenderer vendor = Limb(spot, "Vendor", plan.vendor.body, Vector3.zero);
        Vector3 shoulder = plan.vendor.shoulder;
        var work = new SerializedObject(vendor.gameObject.AddComponent<CampVendor>());
        work.FindProperty("building").intValue = (int)plan.building;
        work.FindProperty("rightArm").objectReferenceValue = Limb(vendor.transform, "Vendor right arm", plan.vendor.right, shoulder).transform;
        work.FindProperty("leftArm").objectReferenceValue = Limb(vendor.transform, "Vendor left arm", plan.vendor.left, Vector3.Scale(shoulder, new Vector3(-1f, 1f, 1f))).transform;
        work.ApplyModifiedPropertiesWithoutUndo();
        room.shadowCastingMode = ShadowCastingMode.Off;
        room.gameObject.SetActive(false);

        Quaternion turn = Quaternion.Euler(0f, plan.yaw, 0f);
        Vector3 focus = plan.origin + turn * (plan.stand * plan.scale) + Vector3.up * 1.6f;
        shop.FindPropertyRelative("building").intValue = (int)plan.building;
        shop.FindPropertyRelative("focus").vector3Value = focus;
        shop.FindPropertyRelative("tallEye").vector3Value = focus + turn * new Vector3(0f, 1.15f, -plan.tallAway);
        shop.FindPropertyRelative("wideEye").vector3Value = focus + turn * new Vector3(0f, 1.2f, -plan.wideAway);
        shop.FindPropertyRelative("tallCenter").vector2Value = shop.FindPropertyRelative("wideCenter").vector2Value = new Vector2(CampView.FREE_SHARE * 0.5f, 0.52f);
        shop.FindPropertyRelative("tallView").floatValue = 30f;
        shop.FindPropertyRelative("wideView").floatValue = plan.wideView;
        shop.FindPropertyRelative("inside").objectReferenceValue = room.gameObject;
        List(shop.FindPropertyRelative("shades"), shades);
    }
    #endregion
}
