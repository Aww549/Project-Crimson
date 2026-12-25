using UnityEngine;
using static SurvivorArt;

/// <summary>
/// The player, a supply runner and never an officer: hood up, orange scarf flying, and the biggest pack in the squad. Those
/// stay the same at every Rank, and only the gear around them improves. Also the stranded survivor.
/// </summary>
public static class LeaderArt
{
    private static readonly Color JACKET = new Color(0.98f, 0.95f, 0.85f), SCARF = new Color(1f, 0.46f, 0.12f), PACK = new Color(0.72f, 0.48f, 0.28f), VEST = new Color(0.36f, 0.42f, 0.5f), BLANKET = new Color(1f, 0.52f, 0.16f);

    public static MeshKit Leader(int rank)
    {
        var kit = new MeshKit(50 + rank);
        var who = new Person { skin = TAN, headgear = Hat.Hood, hat = JACKET, top = JACKET, legs = new Color(0.36f, 0.4f, 0.48f) };
        Legs(kit, who, rank >= 2, VEST);
        Torso(kit, who, true, rank == 1 ? 0.12f : 0f);
        if (rank >= 2) Vest(kit, who, VEST, STRAP * 1.3f);
        Head(kit, who);
        Scarf(kit);
        Courier(kit, rank);
        Arms(kit, who, 1f, STRAP * 1.3f);
        if (rank >= 3) Shoulders(kit, who, rank == 4 ? VEST * 1.5f : VEST, rank == 4 ? 1.15f : 1f, rank == 4 ? SCARF : default);
        if (rank == 4)
        {
            for (int side = -1; side <= 1; side += 2) kit.Limb(side, 0.92f, 0f).Paint(VEST * 1.3f).Brick(new Vector3(side * 0.13f, 0.32f, 0.045f), new Vector3(0.13f, 0.24f, 0.09f), 0.025f);
            kit.Limb(0f);
        }
        Hold(kit, rank >= 3 ? Gun.Rifle : Gun.Carbine, 1f);
        return kit;
    }

    // Wound around the neck, with two ends that fly out over the left shoulder.
    private static void Scarf(MeshKit kit)
    {
        kit.At(Vector3.zero).Limb(0f).Paint(SCARF).Lathe(new Vector3(0f, 1.47f, 0.045f), new Vector3(6f, 0f, 0f), new Vector3(1f, 1f, 1f), 9, false, new Vector2(0.15f, -0.055f), new Vector2(0.215f, -0.01f), new Vector2(0.205f, 0.05f), new Vector2(0.14f, 0.085f));
        for (int i = 0; i < 2; i++)
        {
            Vector3 root = new Vector3(-0.19f - i * 0.02f, 1.5f, -0.06f);
            kit.Paint(SCARF * (i == 0 ? 1f : 0.86f)).Brick(root + new Vector3(-0.05f, 0.015f, -0.13f), new Vector3(0.12f, 0.03f, 0.26f), 0.008f, new Vector3(-8f, 14f + i * 14f, 10f));
            kit.Brick(root + new Vector3(-0.115f - i * 0.05f, -0.035f, -0.33f + i * 0.05f), new Vector3(0.14f, 0.028f, 0.24f), 0.008f, new Vector3(-24f, 20f + i * 14f, 14f));
        }
    }

    // A tall pack with a bedroll on top, side pockets and a dented thermos. Better Ranks strap more to it.
    private static void Courier(MeshKit kit, int rank)
    {
        kit.At(Vector3.zero).Limb(0f);
        kit.Paint(PACK).Box(new Vector3(0f, 1.25f, -0.27f), new Vector3(0.4f, 0.54f, 0.26f), 0.055f, new Vector3(5f, 0f, 0f), 0.9f, 0.85f);
        kit.Paint(PACK * 1.22f).Brick(new Vector3(0f, 1.44f, -0.29f), new Vector3(0.4f, 0.13f, 0.31f), 0.03f, new Vector3(5f, 0f, 0f));
        kit.Paint(PACK * 0.8f).Brick(new Vector3(0f, 1.13f, -0.42f), new Vector3(0.27f, 0.22f, 0.09f), 0.03f, new Vector3(5f, 0f, 0f));
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(STRAP).Brick(new Vector3(side * 0.11f, 1.3f, -0.405f), new Vector3(0.035f, 0.42f, 0.03f), 0.01f, new Vector3(4f, 0f, 0f));
            kit.Paint(STRAP).Brick(new Vector3(side * 0.13f, 1.49f, 0f), new Vector3(0.06f, 0.05f, 0.34f), 0.015f);
            kit.Paint(PACK * 0.88f).Brick(new Vector3(side * 0.24f, 1.12f, -0.25f), new Vector3(0.09f, 0.2f, 0.16f), 0.025f);
        }
        kit.Paint(VEST * 1.25f).Tube(new Vector3(-0.25f, 1.58f, -0.28f), new Vector3(0.25f, 1.58f, -0.28f), 0.095f, 0.095f, 7);
        for (int side = -1; side <= 1; side += 2) kit.Paint(STRAP).Bone(new Vector3(side * 0.13f - 0.015f, 1.58f, -0.28f), new Vector3(side * 0.13f + 0.015f, 1.58f, -0.28f), 0.102f, 0.102f, 7);
        kit.Paint(new Color(0.62f, 0.66f, 0.68f)).Tube(new Vector3(0.25f, 1.2f, -0.25f), new Vector3(0.25f, 1.36f, -0.25f), 0.045f, 0.04f, 6);
        if (rank >= 3)
        {
            // A radio, for the voices from camp.
            kit.Paint(GUN * 1.4f).Brick(new Vector3(-0.24f, 1.32f, -0.25f), new Vector3(0.08f, 0.17f, 0.1f), 0.015f);
            kit.Paint(GUN).Bone(new Vector3(-0.25f, 1.38f, -0.27f), new Vector3(-0.27f, 1.86f, -0.31f), 0.014f, 0.01f, 4);
        }
    }

    // Stranded
    #region
    /// <summary>On one knee behind a dropped bag, waving, in the orange blanket of a rescue kit. Nothing about it stands like a zombie.</summary>
    public static MeshKit Stranded(bool isFemale)
    {
        var kit = new MeshKit(isFemale ? 61 : 60);
        var who = new Person { isFemale = isFemale, skin = isFemale ? BROWN : FAIR, hair = isFemale ? BLACK_HAIR : BROWN_HAIR, cut = isFemale ? Hair.Tail : Hair.Short, top = new Color(0.45f, 0.68f, 0.92f), legs = DENIM };

        // The right knee is on the ground, the left one up.
        kit.Paint(who.legs).Bone(new Vector3(0.1f, 0.5f, 0f), new Vector3(0.14f, 0.09f, 0.12f), 0.11f, 0.088f, 6).Bone(new Vector3(0.14f, 0.09f, 0.12f), new Vector3(0.14f, 0.08f, -0.3f), 0.085f, 0.06f, 6);
        kit.Paint(who.legs).Bone(new Vector3(-0.1f, 0.5f, 0f), new Vector3(-0.14f, 0.5f, 0.38f), 0.11f, 0.088f, 6).Bone(new Vector3(-0.14f, 0.5f, 0.38f), new Vector3(-0.14f, 0.13f, 0.36f), 0.085f, 0.062f, 6);
        kit.Paint(BOOTS).Brick(new Vector3(-0.14f, 0.07f, 0.41f), new Vector3(0.125f, 0.14f, 0.28f), 0.035f, default, 0.85f, 0.7f, new Vector2(0f, -0.035f));
        kit.Paint(BOOTS).Brick(new Vector3(0.14f, 0.09f, -0.38f), new Vector3(0.12f, 0.2f, 0.12f), 0.03f);
        kit.Paint(who.legs).Brick(new Vector3(0f, 0.54f, 0f), new Vector3(0.35f, 0.2f, 0.26f), 0.05f);

        // The upper body is built standing, 41 centimeters too high, so only the shared head needs moving.
        const float DOWN = -0.41f;
        kit.Paint(who.top).Box(new Vector3(0f, 1.25f + DOWN, 0.03f), new Vector3(0.36f * who.Wide, 0.44f, 0.24f), 0.06f, new Vector3(6f, 0f, 0f), 0.86f);
        // The blanket: closed behind, open in front.
        kit.Paint(BLANKET).Lathe(new Vector3(0f, 0.36f, -0.05f), new Vector3(3f, 0f, 0f), new Vector3(1.05f, 1f, 0.86f), 9, false, new Vector2(0.36f, 0f), new Vector2(0.33f, 0.22f), new Vector2(0.31f, 0.52f), new Vector2(0.23f, 0.7f), new Vector2(0.13f, 0.75f));
        kit.Paint(BLANKET * 0.85f).Tatters(new Vector3(0f, 0.38f, -0.05f), 0.37f, 0.31f, 0.14f, 12, 1.08f, 0.05f);
        kit.Paint(who.top * 0.9f).Brick(new Vector3(0f, 0.8f, 0.225f), new Vector3(0.18f, 0.5f, 0.05f), 0.015f, new Vector3(-6f, 0f, 0f), 0.7f);

        // One arm straight up, the other holding the blanket shut.
        Vector3 shoulder = new Vector3(-0.25f, 1.0f, 0f), elbow = new Vector3(-0.38f, 1.28f, 0.06f), hand = new Vector3(-0.33f, 1.6f, 0.1f);
        kit.Paint(who.top).Tube(shoulder, elbow, 0.092f, 0.078f, 6);
        kit.Paint(who.skin).Bone(elbow, hand, 0.066f, 0.046f, 6);
        kit.Paint(who.skin).Brick(hand + new Vector3(0f, 0.07f, 0f), new Vector3(0.11f, 0.13f, 0.045f), 0.02f, new Vector3(0f, 0f, 8f), 1.15f);
        kit.Paint(who.skin).Brick(new Vector3(0.05f, 0.9f, 0.27f), new Vector3(0.1f, 0.09f, 0.08f), 0.02f);

        LowHead(kit, who, DOWN);
        kit.Paint(CANVAS).Box(new Vector3(0.42f, 0.17f, 0.2f), new Vector3(0.3f, 0.32f, 0.36f), 0.07f, new Vector3(0f, 24f, 0f), 0.8f, 0.8f);
        kit.Paint(STRAP).Brick(new Vector3(0.42f, 0.33f, 0.2f), new Vector3(0.07f, 0.04f, 0.3f), 0.01f, new Vector3(0f, 24f, 0f));
        return kit;
    }

    private static void LowHead(MeshKit kit, Person who, float down)
    {
        kit.Origin = new Vector3(0f, down, -0.02f);
        Head(kit, who);
        kit.Origin = Vector3.zero;
        kit.At(Vector3.zero);
    }
    #endregion
}
