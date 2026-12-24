using UnityEngine;

/// <summary>
/// The squad's models. Players see them from behind and above, so the backpack, helmet and shoulders carry the shape,
/// in pale worn gear that stands out from a dusk road. Blue cloth says Rifleman.
/// </summary>
public static class SoldierArt
{
    private static readonly Color SHIRT = new Color(0.5f, 0.72f, 0.95f);
    private static readonly Color VEST = new Color(0.82f, 0.81f, 0.72f);
    private static readonly Color POUCH = new Color(0.68f, 0.62f, 0.48f);
    private static readonly Color HELMET = new Color(0.92f, 0.91f, 0.84f);
    private static readonly Color PACK = new Color(0.86f, 0.79f, 0.62f);
    private static readonly Color STRAP = new Color(0.33f, 0.27f, 0.2f);
    private static readonly Color TROUSERS = new Color(0.3f, 0.35f, 0.42f);
    private static readonly Color BOOTS = new Color(0.17f, 0.15f, 0.14f);
    private static readonly Color SKIN = new Color(0.86f, 0.64f, 0.5f);
    private static readonly Color GUN = new Color(0.2f, 0.21f, 0.24f);

    public static MeshKit Rifleman()
    {
        var kit = new MeshKit(21);
        for (int side = -1; side <= 1; side += 2) Leg(kit, side);

        // Leaning into the run. The chest widens toward the shoulders.
        kit.Limb(0f).At(Vector3.zero);
        kit.Paint(TROUSERS).Brick(new Vector3(0f, 0.95f, 0f), new Vector3(0.34f, 0.2f, 0.25f), 0.05f);
        kit.Paint(STRAP).Brick(new Vector3(0f, 1.05f, 0.01f), new Vector3(0.37f, 0.07f, 0.28f), 0.02f);
        kit.Paint(VEST).Box(new Vector3(0f, 1.27f, 0.05f), new Vector3(0.4f, 0.42f, 0.31f), 0.055f, new Vector3(8f, 0f, 0f), 1.12f);
        for (int i = -1; i <= 1; i += 2) kit.Paint(POUCH).Brick(new Vector3(i * 0.095f, 1.15f, 0.22f), new Vector3(0.15f, 0.14f, 0.07f), 0.02f, new Vector3(8f, 0f, 0f));

        // The pack, with a rolled mat on top: what the player sees most.
        kit.Paint(PACK).Box(new Vector3(0f, 1.27f, -0.24f), new Vector3(0.36f, 0.44f, 0.22f), 0.05f, new Vector3(6f, 0f, 0f), 0.88f, 0.85f);
        kit.Paint(PACK * 0.85f).Brick(new Vector3(0f, 1.17f, -0.37f), new Vector3(0.25f, 0.2f, 0.09f), 0.03f, new Vector3(6f, 0f, 0f));
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(STRAP).Brick(new Vector3(side * 0.1f, 1.29f, -0.355f), new Vector3(0.035f, 0.4f, 0.03f), 0.01f, new Vector3(4f, 0f, 0f));
            kit.Paint(STRAP).Brick(new Vector3(side * 0.13f, 1.46f, 0.05f), new Vector3(0.06f, 0.05f, 0.36f), 0.015f);
        }
        kit.Paint(SHIRT * 0.9f).Tube(new Vector3(-0.23f, 1.53f, -0.24f), new Vector3(0.23f, 1.53f, -0.24f), 0.09f, 0.09f, 6);
        kit.Paint(POUCH * 0.8f).Brick(new Vector3(0.23f, 1.15f, -0.2f), new Vector3(0.1f, 0.2f, 0.11f), 0.03f);

        Head(kit);
        Arm(kit, 1, new Vector3(0.31f, 1.19f, 0.09f), new Vector3(0.12f, 1.2f, 0.33f));
        Arm(kit, -1, new Vector3(-0.27f, 1.17f, 0.23f), new Vector3(0.05f, 1.23f, 0.6f));
        Rifle(kit);
        return kit;
    }

    private static void Leg(MeshKit kit, int side)
    {
        kit.At(Vector3.zero).Limb(side, 0.92f, 0f);
        Vector3 hip = new Vector3(side * 0.1f, 0.9f, 0f), knee = new Vector3(side * 0.125f, 0.5f, 0.04f), ankle = new Vector3(side * 0.13f, 0.14f, -0.02f);
        kit.Paint(TROUSERS).Bone(hip, knee, 0.108f, 0.084f);
        kit.Paint(TROUSERS * 0.92f).Bone(knee, ankle, 0.084f, 0.062f);
        kit.Paint(POUCH).Brick(knee + new Vector3(0f, 0f, 0.06f), new Vector3(0.12f, 0.14f, 0.06f), 0.025f);
        kit.Paint(BOOTS).Brick(new Vector3(side * 0.13f, 0.075f, 0.045f), new Vector3(0.125f, 0.15f, 0.29f), 0.035f, default, 0.85f, 0.7f, new Vector2(0f, -0.035f));
    }

    private static void Head(MeshKit kit)
    {
        kit.At(new Vector3(0f, 0f, 0.07f));
        kit.Paint(SKIN).Brick(new Vector3(0f, 1.6f, 0.02f), new Vector3(0.19f, 0.24f, 0.21f), 0.05f, default, 1.08f);
        kit.Paint(SHIRT * 0.75f).Bone(new Vector3(0f, 1.42f, -0.01f), new Vector3(0f, 1.54f, 0f), 0.12f, 0.1f, 6);
        // A deep helmet with a brim, a band and goggles pushed up.
        kit.Paint(HELMET).Lathe(new Vector3(0f, 1.63f, -0.005f), new Vector3(4f, 0f, 0f), new Vector3(1f, 1f, 1.14f), 8, true,
            new Vector2(0.172f, 0f), new Vector2(0.17f, 0.07f), new Vector2(0.142f, 0.145f), new Vector2(0.08f, 0.19f), new Vector2(0.02f, 0.2f));
        kit.Paint(HELMET * 0.8f).Brick(new Vector3(0f, 1.645f, 0.17f), new Vector3(0.24f, 0.025f, 0.1f), 0.01f, new Vector3(14f, 0f, 0f));
        kit.Paint(STRAP).Lathe(new Vector3(0f, 1.63f, -0.005f), new Vector3(4f, 0f, 0f), new Vector3(1f, 1f, 1.14f), 8, false, new Vector2(0.18f, 0.025f), new Vector2(0.18f, 0.065f));
        kit.Paint(GUN).Brick(new Vector3(0f, 1.71f, 0.175f), new Vector3(0.2f, 0.07f, 0.05f), 0.02f, new Vector3(-18f, 0f, 0f));
    }

    private static void Arm(MeshKit kit, int side, Vector3 elbow, Vector3 hand)
    {
        kit.At(Vector3.zero);
        Vector3 shoulder = new Vector3(side * 0.255f, 1.4f, 0.03f);
        kit.Paint(SHIRT).Bone(shoulder, elbow, 0.09f, 0.07f);
        kit.Paint(SHIRT * 0.93f).Bone(elbow, Vector3.Lerp(elbow, hand, 0.9f), 0.072f, 0.05f);
        kit.Paint(BOOTS * 1.3f).Brick(hand, new Vector3(0.085f, 0.09f, 0.11f), 0.025f);
        // A shoulder plate, tilted outward so it catches the light from above.
        kit.Paint(VEST).Brick(shoulder + new Vector3(side * 0.035f, 0.045f, 0f), new Vector3(0.15f, 0.08f, 0.2f), 0.03f, new Vector3(0f, 0f, side * -24f), 0.8f, 0.85f);
    }

    // A little larger than life, or it would vanish at this distance. The muzzle is at (0.08, 1.27, 1.12).
    private static void Rifle(MeshKit kit)
    {
        kit.At(new Vector3(0.08f, 1.27f, 0f));
        kit.Paint(GUN).Brick(new Vector3(0f, 0f, 0.42f), new Vector3(0.07f, 0.12f, 0.42f), 0.02f);
        kit.Paint(POUCH * 0.75f).Brick(new Vector3(0f, -0.01f, 0.1f), new Vector3(0.06f, 0.13f, 0.24f), 0.02f, new Vector3(-6f, 0f, 0f), 1f, 0.9f);
        kit.Paint(POUCH * 0.75f).Brick(new Vector3(0f, 0f, 0.71f), new Vector3(0.075f, 0.09f, 0.22f), 0.02f);
        kit.Paint(GUN).Bone(new Vector3(0f, 0.01f, 0.8f), new Vector3(0f, 0.01f, 1.08f), 0.026f, 0.026f, 4);
        kit.Paint(GUN * 0.8f).Bone(new Vector3(0f, 0.01f, 1.03f), new Vector3(0f, 0.01f, 1.12f), 0.042f, 0.042f, 5);
        kit.Paint(GUN * 1.2f).Brick(new Vector3(0f, -0.13f, 0.44f), new Vector3(0.05f, 0.2f, 0.09f), 0.015f, new Vector3(-16f, 0f, 0f));
        kit.Paint(GUN * 1.2f).Brick(new Vector3(0f, 0.09f, 0.43f), new Vector3(0.055f, 0.06f, 0.18f), 0.015f);
    }
}
