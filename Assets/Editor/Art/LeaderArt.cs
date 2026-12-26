using UnityEngine;
using static SurvivorArt;

/// <summary>
/// The player, a supply runner and never an officer: hair free, sleeves rolled up, a leather holster harness and a pistol in
/// both hands. No pack, vest or hat at any Rank, so the person stays visible. Also the stranded survivor.
/// </summary>
public static class LeaderArt
{
    private static readonly Color SLATE = new Color(0.5f, 0.59f, 0.69f), PALE_SLATE = new Color(0.59f, 0.67f, 0.76f), TROUSERS = new Color(0.27f, 0.3f, 0.36f), LEATHER = new Color(0.25f, 0.18f, 0.145f), GUARD_BLUE = new Color(0.27f, 0.47f, 0.78f), PLATE = new Color(0.44f, 0.47f, 0.52f);
    private static readonly Color ASH_BLOND = new Color(1f, 0.9f, 0.69f), ASH_BROWN = new Color(0.62f, 0.49f, 0.35f);
    private static readonly Color BLANKET = new Color(1f, 0.52f, 0.16f);

    public static MeshKit Leader(int rank, bool isFemale)
    {
        var kit = new MeshKit((isFemale ? 50 : 40) + rank);
        var who = new Person
        {
            // His darker hair needs a lighter shirt to stand out from the road.
            isFemale = isFemale, skin = FAIR, hair = isFemale ? ASH_BLOND : ASH_BROWN, cut = isFemale ? Hair.Lob : Hair.Swept,
            headgear = isFemale ? Hat.Headband : Hat.None, hat = new Color(0.24f, 0.52f, 0.95f), top = isFemale ? SLATE : PALE_SLATE, legs = TROUSERS
        };
        Legs(kit, who, false, default);
        Fitted(kit, who);
        Harness(kit, who);
        LegGear(kit, rank);
        Head(kit, who);
        int arms = kit.TriangleCount;
        Aim(kit, who, rank);
        kit.HeldSince(arms);
        Belt(kit, who, rank);
        Hold(kit, Gun.Pistol, rank == 4 ? 0.98f : 0.88f);
        int light = kit.TriangleCount;
        if (rank >= 3) kit.At(new Vector3(0.05f, 1.27f, 0f)).Paint(GUN * 1.5f).Bone(new Vector3(0f, -0.03f, 0.7f), new Vector3(0f, -0.03f, 0.82f), 0.022f, 0.026f, 5);
        kit.HeldSince(light).At(Vector3.zero);
        return kit;
    }

    // In the camp
    #region
    /// <summary>Sitting in their own corner of the camp, in pieces that CampHero turns.</summary>
    public enum Piece { Body, Head, RightArm, LeftArm, Pistol, Standing, RightUpper, RightLower, LeftUpper, LeftLower, Sidearm }

    /// <summary>Where an arm turns, in the space of a standing body. Side is 1 for the right one.</summary>
    public static Vector3 Shoulder(bool isFemale, int side) => new Vector3(side * new Person { isFemale = isFemale }.Shoulder, 1.4f, 0.03f);

    /// <summary>Where the pistol is held, in the same space.</summary>
    public static readonly Vector3 GRIP = new Vector3(0.075f, 1.1f, 0.4f);

    /// <summary>The body sits. Head and arms stay in the space of a standing one, and the pistol lies around its own grip.</summary>
    public static MeshKit Resting(int rank, bool isFemale, Piece piece)
    {
        var kit = new MeshKit(650 + rank * 10 + (int)piece) { Heights = piece == Piece.Head || piece >= Piece.RightUpper ? new Vector2(0f, 1.85f) : (Vector2?)null };
        var who = new Person
        {
            isFemale = isFemale, skin = FAIR, hair = isFemale ? ASH_BLOND : ASH_BROWN, cut = isFemale ? Hair.Lob : Hair.Swept,
            headgear = isFemale ? Hat.Headband : Hat.None, hat = new Color(0.24f, 0.52f, 0.95f), top = isFemale ? SLATE : PALE_SLATE, legs = TROUSERS
        };
        Color gloves = rank >= 2 ? LEATHER * 1.1f : who.skin;
        switch (piece)
        {
            case Piece.Body:
                Legs(kit, who, false, default);
                Fitted(kit, who);
                Harness(kit, who);
                LegGear(kit, rank);
                Belt(kit, who, rank);
                kit.Sit();
                break;
            case Piece.Standing:
                Legs(kit, who, false, default);
                Fitted(kit, who);
                Harness(kit, who);
                LegGear(kit, rank);
                Belt(kit, who, rank);
                Head(kit, who);
                break;
            case Piece.RightUpper: case Piece.LeftUpper: UpperArm(kit, who, rank, piece == Piece.LeftUpper); break;
            case Piece.RightLower: case Piece.LeftLower: Forearm(kit, who, rank, gloves); break;
            case Piece.Sidearm: Sidearm(kit, rank); break;
            case Piece.Head: Head(kit, who); break;
            case Piece.RightArm: Arm(kit, who, 1, new Vector3(0.285f, 1.14f, 0.09f), GRIP, 0.6f, gloves); break;
            case Piece.LeftArm: Arm(kit, who, -1, new Vector3(-0.285f, 1.15f, 0.08f), new Vector3(-0.115f, 1.12f, 0.29f), 0.6f, gloves); break;
            default:
                float slide = rank == 4 ? 0.3f : 0.25f;
                kit.Paint(GUN * 1.5f).Brick(new Vector3(0f, 0.075f, slide * 0.5f - 0.04f), new Vector3(0.05f, 0.06f, slide), 0.012f);
                kit.Paint(GUN).Brick(new Vector3(0f, 0.03f, 0.08f), new Vector3(0.042f, 0.04f, 0.16f), 0.01f);
                kit.Paint(GUN * 0.8f).Brick(Vector3.zero, new Vector3(0.05f, 0.14f, 0.075f), 0.012f, new Vector3(14f, 0f, 0f));
                break;
        }
        return kit.At(Vector3.zero);
    }

    // For HeroArms: each lies along +Z from its own joint, and matches what Aim builds in one piece.
    private static void UpperArm(MeshKit kit, Person who, int rank, bool isLeft)
    {
        float thick = Mathf.Lerp(who.isFemale ? 0.9f : 1f, who.bulk, 0.6f);
        Vector3 elbow = Vector3.forward * HeroArms.UPPER;
        kit.At(Vector3.zero).Limb(0f).Paint(who.top).Tube(Vector3.back * 0.03f, elbow * 0.5f, 0.095f * thick, 0.088f * thick, 5);
        kit.Paint(who.top * 0.97f).Bone(Vector3.zero, elbow, 0.085f * thick, 0.07f * thick);
        kit.Paint(who.top * 0.85f).Bone(elbow * 0.85f, elbow * 1.08f, 0.086f * thick, 0.08f * thick);
        if (rank == 4 && isLeft) kit.Paint(GUARD_BLUE * 1.15f).Bone(elbow * 0.42f, elbow * 0.66f, 0.105f, 0.1f, 6);
    }

    // The same pistol, closed on every side and a little larger, because it is seen from all around and has to read beside the head.
    private static void Sidearm(MeshKit kit, int rank)
    {
        float slide = rank == 4 ? 0.36f : 0.32f;
        kit.At(Vector3.zero).Limb(0f).Paint(GUN * 2.3f).Box(new Vector3(0f, 0.075f, slide * 0.5f - 0.05f), new Vector3(0.06f, 0.072f, slide), 0.014f);
        kit.Paint(GUN * 1.5f).Box(new Vector3(0f, 0.025f, 0.08f), new Vector3(0.05f, 0.05f, 0.19f), 0.01f);
        kit.Paint(GUN * 1.2f).Box(new Vector3(0f, -0.01f, 0f), new Vector3(0.055f, 0.17f, 0.085f), 0.014f, new Vector3(14f, 0f, 0f));
        kit.Paint(GUN * 0.6f).Bone(new Vector3(0f, 0.08f, slide - 0.06f), new Vector3(0f, 0.08f, slide - 0.035f), 0.022f, 0.022f, 6);
        if (rank >= 3) kit.Paint(GUN * 1.8f).Bone(new Vector3(0f, 0.015f, 0.15f), new Vector3(0f, 0.015f, 0.25f), 0.024f, 0.028f, 6);
    }

    private static void Forearm(MeshKit kit, Person who, int rank, Color gloves)
    {
        float thick = Mathf.Lerp(who.isFemale ? 0.9f : 1f, who.bulk, 0.6f);
        Vector3 hand = Vector3.forward * HeroArms.LOWER;
        kit.At(Vector3.zero).Limb(0f).Paint(who.skin).Bone(Vector3.zero, hand * 0.9f, 0.072f * thick, 0.05f * thick);
        kit.Paint(who.top * 0.85f).Bone(hand * -0.05f, hand * 0.18f, 0.084f * thick, 0.084f * thick);
        if (rank == 4) kit.Paint(PLATE).Bone(hand * 0.25f, hand * 0.72f, 0.076f, 0.064f, 6);
        kit.Paint(gloves).Brick(hand, new Vector3(0.085f, 0.09f, 0.11f), 0.025f);
    }
    #endregion

    // Close to the body: a chest, a narrower waist and an open collar.
    private static void Fitted(MeshKit kit, Person who)
    {
        float chest = who.isFemale ? 0.335f : 0.39f, waist = who.isFemale ? 0.28f : 0.335f;
        kit.At(Vector3.zero).Limb(0f).Paint(who.top).Box(new Vector3(0f, 1.32f, 0.04f), new Vector3(chest, 0.31f, 0.25f), 0.06f, new Vector3(8f, 0f, 0f), 1.12f);
        kit.Paint(who.top * 0.94f).Brick(new Vector3(0f, 1.12f, 0.015f), new Vector3(waist, 0.22f, 0.215f), 0.02f, new Vector3(6f, 0f, 0f), 1.12f, 1.05f);
        kit.Paint(who.top * 0.82f);
        for (int side = -1; side <= 1; side += 2) kit.Brick(new Vector3(side * 0.06f, 1.475f, 0.12f), new Vector3(0.055f, 0.05f, 0.12f), 0.012f, new Vector3(20f, side * 28f, side * 16f));
    }

    // Straps that cross between the shoulder blades, with a holster under the left arm and a spare magazine under the right.
    private static void Harness(MeshKit kit, Person who)
    {
        float wide = who.isFemale ? 1f : 1.14f;
        kit.At(Vector3.zero).Limb(0f).Paint(LEATHER);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Brick(new Vector3(0f, 1.33f, side > 0 ? -0.095f : -0.088f), new Vector3(0.048f, 0.35f, 0.026f), 0.006f, new Vector3(8f, 0f, side * -43f * wide));
            kit.Brick(new Vector3(side * 0.14f * wide, 1.474f, 0.065f), new Vector3(0.05f, 0.026f, 0.19f), 0.008f, new Vector3(8f, 0f, 0f));
            kit.Brick(new Vector3(side * 0.14f * wide, 1.36f, 0.175f), new Vector3(0.048f, 0.24f, 0.025f), 0.006f, new Vector3(8f, 0f, 0f));
            kit.Brick(new Vector3(side * 0.182f * wide, 1.24f, 0.04f), new Vector3(0.025f, 0.05f, 0.26f), 0.006f, new Vector3(8f, 0f, 0f));
        }
        kit.Paint(LEATHER * 1.4f).Brick(new Vector3(0f, 1.33f, -0.114f), new Vector3(0.07f, 0.07f, 0.02f), 0.006f, new Vector3(8f, 0f, 45f));
        kit.Paint(LEATHER * 0.8f).Brick(new Vector3(-0.215f * wide, 1.17f, 0.03f), new Vector3(0.07f, 0.17f, 0.14f), 0.02f, new Vector3(14f, 0f, -5f), 1.05f, 1.15f);
        kit.Paint(GUN * 1.3f).Brick(new Vector3(-0.215f * wide, 1.27f, -0.02f), new Vector3(0.045f, 0.09f, 0.05f), 0.012f, new Vector3(-24f, 0f, -5f));
        kit.Paint(LEATHER * 0.8f).Brick(new Vector3(0.21f * wide, 1.19f, 0.03f), new Vector3(0.05f, 0.13f, 0.09f), 0.015f, new Vector3(8f, 0f, 5f));
    }

    private static void Belt(MeshKit kit, Person who, int rank)
    {
        float wide = who.isFemale ? 0.35f : 0.37f;
        kit.At(Vector3.zero).Limb(0f).Paint(LEATHER).Brick(new Vector3(0f, 1.035f, 0.005f), new Vector3(wide, 0.06f, 0.27f), 0.012f);
        kit.Paint(PLATE).Brick(new Vector3(0f, 1.035f, 0.145f), new Vector3(0.06f, 0.05f, 0.02f), 0.006f);
        if (rank >= 2)
        {
            for (int side = -1; side <= 1; side += 2) kit.Paint(LEATHER * 1.25f).Brick(new Vector3(side * 0.07f - 0.02f, 1.01f, -0.15f), new Vector3(0.085f, 0.11f, 0.055f), 0.014f);
        }
        if (rank < 3) return;
        // A radio, for the voices from camp.
        kit.Paint(GUN * 1.5f).Brick(new Vector3(-0.17f, 1.03f, -0.12f), new Vector3(0.06f, 0.14f, 0.05f), 0.01f);
        kit.Paint(GUN).Bone(new Vector3(-0.185f, 1.09f, -0.125f), new Vector3(-0.2f, 1.24f, -0.15f), 0.011f, 0.008f, 4);
    }

    // Everything here swings with its leg.
    private static void LegGear(MeshKit kit, int rank)
    {
        kit.At(Vector3.zero);
        for (int side = 1; side >= -1; side -= 2)
        {
            kit.Limb(side, 0.92f, 0f);
            if (side == 1 || rank >= 3)
            {
                kit.Paint(LEATHER).Bone(new Vector3(side * 0.112f, 0.715f, 0.018f), new Vector3(side * 0.114f, 0.67f, 0.023f), 0.112f, 0.109f, 6);
                kit.Paint(LEATHER).Brick(new Vector3(side * 0.185f, 0.9f, 0f), new Vector3(0.025f, 0.2f, 0.05f), 0.006f, new Vector3(0f, 0f, side * 6f));
                kit.Paint(LEATHER * 0.85f).Brick(new Vector3(side * 0.215f, 0.72f, 0.01f), new Vector3(0.065f, 0.21f, 0.12f), 0.018f, new Vector3(4f, 0f, side * 3f), 1.05f, 1.25f);
                kit.Paint(GUN * 1.3f).Brick(new Vector3(side * 0.215f, 0.86f, -0.03f), new Vector3(0.045f, 0.1f, 0.055f), 0.012f, new Vector3(-18f, 0f, 0f));
            }
            if (side == -1 && rank >= 2 || rank == 4) kit.Paint(GUN * 1.7f).Brick(new Vector3(side * 0.125f, 0.5f, 0.1f), new Vector3(0.125f, 0.14f, 0.06f), 0.022f);
            if (rank == 4) kit.Paint(PLATE).Brick(new Vector3(side * 0.13f, 0.3f, 0.055f), new Vector3(0.11f, 0.22f, 0.07f), 0.02f);
            // Worn, but looked after: one patch below the back pocket.
            if (side == -1 && rank == 1) kit.Paint(TROUSERS * 1.4f).Brick(new Vector3(side * 0.112f, 0.7f, -0.08f), new Vector3(0.1f, 0.12f, 0.03f), 0.004f, new Vector3(6f, 0f, 8f));
        }
        kit.Limb(0f);
    }

    // Both arms out in front and both hands on the grip.
    private static void Aim(MeshKit kit, Person who, int rank)
    {
        Color gloves = rank >= 2 ? LEATHER * 1.1f : who.skin;
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 elbow = new Vector3(side * 0.265f * who.Wide, 1.21f, 0.27f), hand = new Vector3(0.05f + side * 0.035f, 1.24f + side * 0.01f, 0.56f);
            Arm(kit, who, side, elbow, hand, 0.6f, gloves);
            Vector3 shoulder = new Vector3(side * who.Shoulder, 1.4f, 0.03f);
            if (rank == 4) kit.Paint(PLATE).Bone(Vector3.Lerp(elbow, hand, 0.25f), Vector3.Lerp(elbow, hand, 0.72f), 0.076f, 0.064f, 6);
            if (rank == 4 && side == -1) kit.Paint(GUARD_BLUE * 1.15f).Bone(Vector3.Lerp(shoulder, elbow, 0.42f), Vector3.Lerp(shoulder, elbow, 0.66f), 0.105f, 0.1f, 6);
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
