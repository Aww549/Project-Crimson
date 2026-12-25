using UnityEngine;
using static SurvivorArt;

/// <summary>
/// People who live in the camp and have no name yet: the gardener with a watering can, and the guard. One piece each, heads
/// included. The gardener walks through CampWalker, so the limbs swing in the shader. Facing +Z.
/// </summary>
public static class CampFolkArt
{
    private const float TOOL = 4f; // Above 2, so the shader tips it instead of swinging it.
    private static readonly Color STRAW = new Color(0.8f, 0.66f, 0.38f), GREEN = new Color(0.42f, 0.52f, 0.36f), TIN = new Color(0.45f, 0.55f, 0.56f), LEATHER = new Color(0.47f, 0.3f, 0.18f);

    public static MeshKit Gardener(int rank)
    {
        var kit = new MeshKit(620 + rank);
        var who = new Person { skin = TAN, hair = GRAY_HAIR, cut = Hair.Short, top = rank == 4 ? new Color(0.72f, 0.62f, 0.45f) : new Color(0.6f, 0.52f, 0.42f), legs = GREEN * 0.75f, bulk = 1.04f };
        Legs(kit, who, false, default);
        Torso(kit, who);
        kit.At(Vector3.zero).Limb(0f).Paint(GREEN).Brick(new Vector3(0f, 1.24f, 0.2f), new Vector3(0.32f, 0.36f, 0.035f), 0.01f, new Vector3(8f, 0f, 0f), 0.85f).Brick(new Vector3(0f, 0.88f, 0.17f), new Vector3(0.42f, 0.4f, 0.035f), 0.01f, new Vector3(-3f, 0f, 0f), 0.9f);
        Head(kit, who);
        // A wide hat of straw, for a sun that is already low.
        kit.At(new Vector3(0f, 0f, 0.07f)).Paint(STRAW).Lathe(new Vector3(0f, 1.7f, 0f), new Vector3(-7f, 0f, 0f), Vector3.one, 9, false, new Vector2(0.29f, -0.02f), new Vector2(0.27f, 0.01f), new Vector2(0.14f, 0.03f), new Vector2(0.12f, 0.13f), new Vector2(0.04f, 0.15f));
        kit.Paint(LEATHER).Lathe(new Vector3(0f, 1.735f, 0f), new Vector3(-7f, 0f, 0f), Vector3.one, 9, false, new Vector2(0.143f, 0f), new Vector2(0.138f, 0.035f));

        // One arm swings along with the opposite leg, the other carries.
        Arm(kit, who, -1, new Vector3(-0.3f, 1.13f, 0.02f), new Vector3(-0.3f, 0.92f, 0.16f), 0.6f, LEATHER * 1.1f, 0.55f);
        Vector3 hand = new Vector3(0.29f, 1f, 0.33f);
        Arm(kit, who, 1, new Vector3(0.33f, 1.15f, 0.06f), hand, 0.6f, LEATHER * 1.1f);
        // The can hangs below the hand, its spout forward, and tips around the hand.
        kit.Limb(TOOL, hand.y, hand.z);
        kit.At(hand + new Vector3(0.02f, -0.27f, 0.03f)).Paint(TIN).Lathe(Vector3.zero, Vector3.zero, Vector3.one, 8, false, new Vector2(0.115f, -0.12f), new Vector2(0.115f, 0.1f), new Vector2(0.07f, 0.12f));
        kit.Paint(TIN * 0.85f).Bone(new Vector3(0f, -0.06f, 0.1f), new Vector3(0f, 0.13f, 0.34f), 0.03f, 0.022f, 5).Bone(new Vector3(0f, 0.12f, 0.33f), new Vector3(0f, 0.16f, 0.37f), 0.05f, 0.055f, 6);
        kit.Paint(TIN * 0.7f).Bone(new Vector3(0f, 0.1f, -0.09f), new Vector3(0f, 0.26f, -0.02f), 0.014f, 0.014f, 4).Bone(new Vector3(0f, 0.26f, -0.02f), new Vector3(0f, 0.1f, 0.09f), 0.014f, 0.014f, 4);
        return kit.Limb(0f).At(Vector3.zero);
    }

    /// <summary>A rifle across the chest. Better dressed with every Rank.</summary>
    public static MeshKit Guard(int rank)
    {
        var kit = new MeshKit(640 + rank);
        var who = new Person { skin = BROWN, hair = BLACK_HAIR, cut = Hair.Short, headgear = rank >= 3 ? Hat.Helmet : Hat.Cap, hat = rank == 4 ? new Color(0.24f, 0.46f, 0.47f) : new Color(0.42f, 0.42f, 0.36f), top = new Color(0.5f, 0.46f, 0.38f), legs = DENIM * 0.8f, bulk = 1.06f };
        Legs(kit, who, rank >= 3, STRAP * 1.4f);
        Torso(kit, who);
        Vest(kit, who, rank == 4 ? new Color(0.22f, 0.42f, 0.43f) : new Color(0.36f, 0.34f, 0.28f), STRAP * 1.4f);
        Head(kit, who);
        int first = kit.TriangleCount;
        Arms(kit, who, 0.6f, LEATHER);
        Hold(kit, Gun.Rifle);
        // Lowered and across, not ready to fire.
        Vector3 chest = new Vector3(0f, 1.3f, 0.1f);
        kit.MoveSince(first, Matrix4x4.Translate(chest) * Matrix4x4.Rotate(Quaternion.Euler(20f, -14f, 0f)) * Matrix4x4.Translate(-chest));
        return kit.At(Vector3.zero);
    }
}
