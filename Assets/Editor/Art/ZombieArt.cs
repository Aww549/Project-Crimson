using UnityEngine;

/// <summary>
/// The zombies' models. Players see their front from above: scalp, shoulders and reaching arms. Pale flesh sets every
/// one apart from the road, and the torn clothing says which kind it is. Built facing +Z, and turned when placed.
/// </summary>
public static class ZombieArt
{
    private static readonly Color FLESH = new Color(0.96f, 1f, 0.92f);
    private static readonly Color BRUISE = new Color(0.7f, 0.7f, 0.62f);
    private static readonly Color SOCKET = new Color(0.12f, 0.07f, 0.08f);
    private static readonly Color WOUND = new Color(0.42f, 0.07f, 0.07f);
    private static readonly Color HAIR = new Color(0.45f, 0.4f, 0.37f);
    private static readonly Color RUST = new Color(0.97f, 0.52f, 0.42f);
    private static readonly Color TROUSERS = new Color(0.5f, 0.51f, 0.56f);
    private static readonly Color BOOT = new Color(0.16f, 0.13f, 0.12f);

    // Upright but lopsided: the right shoulder has dropped, the head lolls the other way, and one foot is bare. The shirt
    // is torn off one shoulder, because pale skin is what stands out from the road.
    public static MeshKit Shambler()
    {
        var kit = new MeshKit(7);
        Leg(kit, -1, true);
        Leg(kit, 1, false);

        kit.Limb(0f).At(new Vector3(0f, 0.94f, 0f), new Vector3(7f, 0f, -9f));
        kit.Paint(TROUSERS).Brick(new Vector3(0f, 0f, 0f), new Vector3(0.3f, 0.18f, 0.21f), 0.03f);
        kit.Paint(RUST * 0.92f).Brick(new Vector3(0f, 0.17f, 0.01f), new Vector3(0.32f, 0.22f, 0.23f), 0.02f, default, 1.12f, 1.05f);
        kit.Paint(FLESH).Box(new Vector3(0f, 0.41f, 0.02f), new Vector3(0.38f, 0.34f, 0.27f), 0.075f, new Vector3(6f, 0f, 0f), 1.14f, 0.95f);
        // What is left of the shirt runs from the left hip up over the left shoulder, a finger's width off the skin.
        kit.Paint(RUST).Patch(Vector3.forward, new Vector3(-0.205f, 0.24f, 0.13f), new Vector3(0.205f, 0.24f, 0.13f), new Vector3(0.2f, 0.33f, 0.155f), new Vector3(0.1f, 0.3f, 0.168f), new Vector3(0.06f, 0.4f, 0.172f), new Vector3(-0.02f, 0.38f, 0.172f), new Vector3(-0.08f, 0.55f, 0.172f), new Vector3(-0.2f, 0.56f, 0.16f));
        kit.Paint(RUST).Patch(Vector3.back, new Vector3(-0.21f, 0.24f, -0.135f), new Vector3(0.21f, 0.24f, -0.135f), new Vector3(0.17f, 0.42f, -0.13f), new Vector3(0.05f, 0.5f, -0.125f), new Vector3(-0.2f, 0.58f, -0.12f));
        kit.Paint(RUST).Brick(new Vector3(-0.175f, 0.545f, 0.02f), new Vector3(0.15f, 0.08f, 0.29f), 0.03f, new Vector3(6f, 0f, 14f));
        kit.Paint(RUST * 0.96f).Patch(Vector3.left, new Vector3(-0.212f, 0.24f, 0.13f), new Vector3(-0.23f, 0.55f, 0.15f), new Vector3(-0.23f, 0.55f, -0.12f), new Vector3(-0.212f, 0.24f, -0.135f));
        kit.Paint(RUST * 0.96f).Patch(Vector3.right, new Vector3(0.212f, 0.24f, 0.13f), new Vector3(0.216f, 0.34f, 0.14f), new Vector3(0.218f, 0.42f, -0.12f), new Vector3(0.212f, 0.24f, -0.135f));
        kit.Paint(RUST * 0.78f).Tatters(new Vector3(0f, 0.1f, 0.01f), 0.17f, 0.125f, 0.2f, 9);
        // Three claw marks across the bare side.
        kit.Paint(WOUND);
        for (int i = 0; i < 3; i++) kit.Patch(Vector3.forward, new Vector3(0.05f + i * 0.045f, 0.5f - i * 0.012f, 0.171f), new Vector3(0.07f + i * 0.045f, 0.505f - i * 0.012f, 0.17f), new Vector3(0.115f + i * 0.03f, 0.37f - i * 0.01f, 0.17f));

        kit.Paint(BRUISE * 1.1f).Bone(new Vector3(0.01f, 0.53f, 0.03f), new Vector3(0.06f, 0.7f, 0.1f), 0.1f, 0.075f, 6);
        Head(kit);

        // One arm reaches out, the other hangs low.
        Arm(kit, -1, new Vector3(-0.24f, 0.5f, 0.03f), new Vector3(-0.35f, 0.36f, 0.24f), new Vector3(-0.3f, 0.44f, 0.55f), 0.12f, true);
        Arm(kit, 1, new Vector3(0.24f, 0.47f, 0.03f), new Vector3(0.38f, 0.2f, 0.12f), new Vector3(0.36f, 0.02f, 0.34f), -0.25f, false);
        return kit;
    }

    private static void Leg(MeshKit kit, int side, bool isBare)
    {
        kit.At(Vector3.zero).Limb(side, 0.92f, 0f);
        Vector3 hip = new Vector3(side * 0.095f, 0.9f, 0f), knee = new Vector3(side * 0.13f, 0.49f, 0.06f), ankle = new Vector3(side * 0.14f, 0.1f, -0.03f);
        kit.Paint(TROUSERS).Bone(hip, knee, 0.105f, 0.082f);
        if (isBare)
        {
            // Torn off at the knee.
            kit.Paint(TROUSERS * 0.85f).Tatters(knee + Vector3.up * 0.02f, 0.085f, 0.085f, 0.15f, 6, 1.15f, 0f);
            kit.Paint(FLESH).Bone(knee + Vector3.up * 0.03f, ankle, 0.07f, 0.045f);
            kit.Paint(FLESH).Brick(new Vector3(side * 0.145f, 0.05f, 0.05f), new Vector3(0.11f, 0.1f, 0.27f), 0.03f, new Vector3(0f, side * 12f, 0f), 0.75f, 0.6f, new Vector2(0f, -0.045f));
            return;
        }
        kit.Paint(TROUSERS * 0.92f).Bone(knee, ankle, 0.084f, 0.07f);
        kit.Paint(BOOT).Brick(new Vector3(side * 0.145f, 0.075f, 0.035f), new Vector3(0.13f, 0.15f, 0.28f), 0.035f, new Vector3(0f, side * 14f, 0f), 0.85f, 0.7f, new Vector2(0f, -0.035f));
    }

    private static void Head(MeshKit kit)
    {
        Vector3 center = new Vector3(0f, 0.94f, 0f) + Quaternion.Euler(7f, 0f, -9f) * new Vector3(0.07f, 0.78f, 0.13f);
        kit.At(center, new Vector3(8f, -8f, 17f));
        // Skull, cheeks and a jaw that hangs open.
        kit.Paint(FLESH).Lathe(new Vector3(0f, -0.02f, 0f), default, new Vector3(1f, 1f, 1.16f), 8, true,
            new Vector2(0.1f, -0.06f), new Vector2(0.137f, 0.03f), new Vector2(0.135f, 0.1f), new Vector2(0.095f, 0.165f), new Vector2(0.035f, 0.19f));
        kit.Paint(FLESH * 0.95f).Brick(new Vector3(0f, -0.06f, 0.06f), new Vector3(0.18f, 0.1f, 0.17f), 0.02f);
        kit.Paint(SOCKET).Brick(new Vector3(0f, -0.13f, 0.075f), new Vector3(0.13f, 0.06f, 0.12f), 0.005f);
        kit.Paint(BRUISE).Brick(new Vector3(0.008f, -0.18f, 0.07f), new Vector3(0.145f, 0.05f, 0.15f), 0.012f, new Vector3(16f, 0f, 0f));
        // One heavy brow over two dark sockets.
        kit.Paint(FLESH * 0.94f).Brick(new Vector3(0f, 0.075f, 0.125f), new Vector3(0.2f, 0.035f, 0.06f), 0.012f, new Vector3(-8f, 0f, 0f), 0.9f);
        for (int side = -1; side <= 1; side += 2) kit.Paint(SOCKET).Brick(new Vector3(side * 0.053f, 0.03f, 0.125f), new Vector3(0.07f, 0.06f, 0.05f), 0.01f, new Vector3(0f, side * 16f, 0f));
        kit.Paint(BRUISE).Brick(new Vector3(0f, -0.005f, 0.15f), new Vector3(0.035f, 0.055f, 0.035f), 0.01f);
        // Hair only low at the back and over one ear, so the pale scalp still shows from above.
        kit.Paint(HAIR).Brick(new Vector3(-0.015f, 0.02f, -0.115f), new Vector3(0.21f, 0.18f, 0.1f), 0.035f, new Vector3(-6f, 0f, 0f), 0.85f);
        kit.Paint(HAIR).Brick(new Vector3(-0.125f, 0.05f, -0.03f), new Vector3(0.05f, 0.12f, 0.16f), 0.02f, new Vector3(0f, 0f, -12f));
    }

    private static void Arm(MeshKit kit, int side, Vector3 shoulder, Vector3 elbow, Vector3 hand, float swing, bool hasSleeve)
    {
        kit.At(new Vector3(0f, 0.94f, 0f), new Vector3(7f, 0f, -9f)).Limb(swing, 1.42f, 0.05f);
        if (hasSleeve) kit.Paint(RUST * 0.95f).Bone(shoulder, Vector3.Lerp(shoulder, elbow, 0.6f), 0.1f, 0.092f, 6);
        else kit.Paint(FLESH).Tube(shoulder + new Vector3(-0.03f, 0f, 0f), Vector3.Lerp(shoulder, elbow, 0.3f), 0.095f, 0.08f, 5);
        kit.Paint(FLESH).Bone(shoulder, elbow, 0.08f, 0.064f);
        kit.Paint(FLESH).Bone(elbow, hand, 0.066f, 0.045f);

        // Stiff hooked fingers, thick enough to read.
        Vector3 reach = (hand - elbow).normalized, across = Vector3.Cross(Vector3.up, reach).normalized;
        kit.Paint(FLESH * 0.95f).Tube(hand, hand + reach * 0.07f, 0.055f, 0.052f, 4, 0.7f);
        kit.Paint(BRUISE);
        for (int i = -1; i <= 1; i++)
        {
            Vector3 root = hand + reach * 0.08f + across * (i * 0.036f);
            kit.Bone(root, root + reach * 0.1f + across * (i * 0.02f) + Vector3.down * 0.04f, 0.024f, 0.006f, 3);
        }
        kit.Bone(hand - across * (side * 0.045f), hand - across * (side * 0.09f) + reach * 0.07f, 0.024f, 0.006f, 3);
    }
}