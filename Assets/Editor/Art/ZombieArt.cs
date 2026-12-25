using UnityEngine;

/// <summary>
/// The zombies' models. Players see their front from above: scalp, shoulders and reaching arms. Pale flesh and dull rags set
/// every one apart from the road and from the squad's clean, strong cloth, and the shape says which kind it is: a lopsided
/// civilian, a Runner on all fours, a bloated Heavy with a bone shoulder, and a gaunt Spitter with a glowing throat.
/// Built facing +Z with the feet at 0, and turned when placed.
/// </summary>
public static class ZombieArt
{
    private enum Top { Torn, Open, Vest, Shirt }
    private enum Cut { Patchy, Ring, Long, Tail, Bun }
    private enum Reach { One, Both, Low }

    /// <summary>One turned civilian. Side 1 drops the right shoulder, -1 the left.</summary>
    private class Civilian
    {
        public bool isFemale, hasSkirt;
        public Color cloth, legs, hair;
        public Top top;
        public Cut cut;
        public Reach reach;
        public int side = 1;
        public float pitch = 7f, roll = 9f;

        public float Wide => isFemale ? 0.88f : 1f;
    }

    public const int SHAMBLERS = 8, RUNNERS = 2;

    private static readonly Color FLESH = new Color(0.86f, 0.93f, 0.78f), BRUISE = new Color(0.55f, 0.55f, 0.47f), SOCKET = new Color(0.12f, 0.07f, 0.08f), BONE = new Color(1f, 0.94f, 0.76f);
    private static readonly Color BOOT = new Color(0.16f, 0.13f, 0.12f), TROUSERS = new Color(0.5f, 0.51f, 0.56f), DUST = new Color(0.52f, 0.46f, 0.38f);
    // Dull on purpose: the squad owns strong blue, ochre, yellow and teal.
    private static readonly Color RUST = new Color(0.65f, 0.37f, 0.3f), MOSS = new Color(0.47f, 0.49f, 0.35f), SLATE = new Color(0.44f, 0.49f, 0.55f), PLUM = new Color(0.55f, 0.4f, 0.46f);
    private static readonly Color DARK_HAIR = new Color(0.3f, 0.25f, 0.24f), ASH_HAIR = new Color(0.62f, 0.54f, 0.43f), GRAY_HAIR = new Color(0.58f, 0.57f, 0.55f);
    private static readonly Color GOWN = new Color(0.62f, 0.7f, 0.66f), ACID = new Color(0.78f, 0.95f, 0.2f);

    // Shamblers
    #region
    /// <summary>Four men, then four women, each in rust, moss, slate and plum.</summary>
    public static MeshKit Shambler(int look)
    {
        var kit = new MeshKit(7 + look);
        Civilian who = Someone(look);
        for (int side = -1; side <= 1; side += 2) Leg(kit, who, side, side == -who.side);
        if (who.hasSkirt)
        {
            kit.At(Vector3.zero).Limb(0f).Paint(who.cloth * 0.92f).Lathe(Vector3.zero, default, new Vector3(1f, 1f, 0.92f), 9, false, new Vector2(0.235f, 0.68f), new Vector2(0.225f, 0.8f), new Vector2(0.165f, 1.03f));
            kit.Paint(who.cloth * 0.74f).Tatters(new Vector3(0f, 0.69f, 0f), 0.232f, 0.215f, 0.22f, 10, 1.1f, 0.2f);
        }
        Torso(kit, who);
        Head(kit, who);

        // One arm reaches out and the other hangs, both grope ahead, or both hang low.
        int up = -who.side, down = who.side;
        Vector3 outElbow = new Vector3(0.35f, 0.36f, 0.24f), outHand = new Vector3(0.3f, 0.44f, 0.55f), lowElbow = new Vector3(0.38f, 0.2f, 0.12f), lowHand = new Vector3(0.36f, 0.02f, 0.34f);
        Arm(kit, who, up, who.reach == Reach.Low ? lowElbow : outElbow, who.reach == Reach.Low ? lowHand : outHand, 0.12f, true);
        if (who.reach == Reach.Both) Arm(kit, who, down, outElbow + new Vector3(0f, -0.04f, 0f), outHand + new Vector3(-0.06f, -0.14f, 0.02f), -0.12f, who.top != Top.Torn);
        else Arm(kit, who, down, lowElbow, lowHand, -0.25f, who.top != Top.Torn);
        return kit;
    }

    private static Civilian Someone(int look)
    {
        switch (look)
        {
            case 0: return new Civilian { cloth = RUST, legs = TROUSERS, hair = DARK_HAIR };
            case 1: return new Civilian { cloth = MOSS, legs = DUST, hair = GRAY_HAIR, cut = Cut.Ring, top = Top.Open, reach = Reach.Both, side = -1, pitch = 12f, roll = 5f };
            case 2: return new Civilian { cloth = SLATE, legs = TROUSERS * 0.75f, hair = ASH_HAIR, top = Top.Shirt, reach = Reach.One, side = -1, roll = 12f };
            case 3: return new Civilian { cloth = PLUM, legs = TROUSERS * 0.85f, hair = DARK_HAIR, cut = Cut.Ring, top = Top.Vest, reach = Reach.Low, pitch = 15f, roll = 7f };
            case 4: return new Civilian { isFemale = true, cloth = RUST * 0.92f, hair = DARK_HAIR, cut = Cut.Long, top = Top.Vest, hasSkirt = true, reach = Reach.Both, side = -1 };
            case 5: return new Civilian { isFemale = true, cloth = MOSS * 1.08f, legs = TROUSERS * 0.8f, hair = ASH_HAIR, cut = Cut.Tail, top = Top.Open, roll = 12f };
            case 6: return new Civilian { isFemale = true, cloth = SLATE * 1.05f, legs = DUST * 0.9f, hair = GRAY_HAIR, cut = Cut.Bun, top = Top.Torn, reach = Reach.One, side = -1, pitch = 12f };
            default: return new Civilian { isFemale = true, cloth = PLUM * 1.06f, hair = ASH_HAIR, cut = Cut.Long, top = Top.Shirt, hasSkirt = true, reach = Reach.Low, pitch = 11f, roll = 11f };
        }
    }

    // Everything above the hips leans as one, and to the side where the shoulder has dropped.
    private static MeshKit Upper(MeshKit kit, Civilian who) => kit.At(new Vector3(0f, 0.94f, 0f), new Vector3(who.pitch, 0f, -who.side * who.roll));

    private static void Leg(MeshKit kit, Civilian who, int side, bool isBare)
    {
        kit.At(Vector3.zero).Limb(side, 0.92f, 0f);
        Vector3 hip = new Vector3(side * 0.095f, 0.9f, 0f), knee = new Vector3(side * 0.13f, 0.49f, 0.06f), ankle = new Vector3(side * 0.14f, 0.1f, -0.03f);
        Color thigh = who.hasSkirt ? FLESH * 0.96f : who.legs;
        kit.Paint(thigh).Bone(hip, knee, 0.105f * who.Wide, 0.082f, 6);
        if (isBare || who.hasSkirt)
        {
            // Torn off at the knee.
            if (!who.hasSkirt) kit.Paint(who.legs * 0.85f).Tatters(knee + Vector3.up * 0.02f, 0.085f, 0.085f, 0.15f, 6, 1.15f, 0f);
            kit.Paint(FLESH).Bone(knee + Vector3.up * 0.03f, ankle, 0.07f, 0.045f, 6);
        }
        else kit.Paint(who.legs * 0.92f).Bone(knee + Vector3.up * 0.03f, ankle, 0.084f, 0.07f, 6);

        if (isBare) kit.Paint(FLESH).Brick(new Vector3(side * 0.145f, 0.05f, 0.05f), new Vector3(0.11f, 0.1f, 0.27f), 0.03f, new Vector3(0f, side * 12f, 0f), 0.75f, 0.6f, new Vector2(0f, -0.045f));
        else kit.Paint(BOOT).Brick(new Vector3(side * 0.145f, 0.075f, 0.035f), new Vector3(0.13f, 0.15f, 0.28f), 0.035f, new Vector3(0f, side * 14f, 0f), 0.85f, 0.7f, new Vector2(0f, -0.035f));
    }

    private static void Torso(MeshKit kit, Civilian who)
    {
        Upper(kit, who).Limb(0f);
        int s = who.side;
        float w = who.Wide;
        Color cloth = who.cloth;
        Vector3 P(float x, float y, float z) => new Vector3(s * x * w, y, z);

        if (!who.hasSkirt) kit.Paint(who.legs).Brick(Vector3.zero, new Vector3(0.3f, 0.18f, 0.21f), 0.03f);
        kit.Paint(cloth * 0.92f).Brick(new Vector3(0f, 0.17f, 0.01f), new Vector3(0.32f * w, 0.22f, 0.23f), 0.02f, default, 1.12f, 1.05f);
        kit.Paint(FLESH).Box(new Vector3(0f, 0.41f, 0.02f), new Vector3(0.38f * w, 0.34f, 0.27f), 0.075f, new Vector3(6f, 0f, 0f), 1.14f, 0.95f);
        kit.Paint(cloth * 0.78f).Tatters(new Vector3(0f, 0.1f, 0.01f), 0.17f * w, 0.125f, who.top == Top.Shirt ? 0.26f : 0.2f, 9);

        switch (who.top)
        {
            case Top.Torn:
                // What is left runs from one hip up over the other shoulder, a finger's width off the skin.
                kit.Paint(cloth).Patch(Vector3.forward, P(-0.205f, 0.24f, 0.13f), P(0.205f, 0.24f, 0.13f), P(0.2f, 0.33f, 0.155f), P(0.1f, 0.3f, 0.168f), P(0.06f, 0.4f, 0.172f), P(-0.02f, 0.38f, 0.172f), P(-0.08f, 0.55f, 0.172f), P(-0.2f, 0.56f, 0.16f));
                kit.Patch(Vector3.back, P(-0.21f, 0.24f, -0.135f), P(0.21f, 0.24f, -0.135f), P(0.17f, 0.42f, -0.13f), P(0.05f, 0.5f, -0.125f), P(-0.2f, 0.58f, -0.12f));
                kit.Brick(P(-0.175f, 0.545f, 0.02f), new Vector3(0.15f, 0.08f, 0.29f), 0.03f, new Vector3(6f, 0f, s * 14f));
                kit.Paint(cloth * 0.96f).Patch(new Vector3(-s, 0f, 0f), P(-0.212f, 0.24f, 0.13f), P(-0.23f, 0.55f, 0.15f), P(-0.23f, 0.55f, -0.12f), P(-0.212f, 0.24f, -0.135f));
                kit.Patch(new Vector3(s, 0f, 0f), P(0.212f, 0.24f, 0.13f), P(0.216f, 0.34f, 0.14f), P(0.218f, 0.42f, -0.12f), P(0.212f, 0.24f, -0.135f));
                break;
            case Top.Open:
                // Hangs open over the bare chest, with a lapel on each side.
                kit.Paint(cloth).Box(new Vector3(0f, 0.4f, -0.005f), new Vector3(0.43f * w, 0.38f, 0.27f), 0.05f, new Vector3(6f, 0f, 0f), 1.12f, 0.95f);
                kit.Paint(FLESH).Brick(new Vector3(0f, 0.4f, 0.13f), new Vector3(0.17f * w, 0.36f, 0.08f), 0.02f, new Vector3(6f, 0f, 0f), 1.5f);
                for (int side = -1; side <= 1; side += 2) kit.Paint(cloth * 0.84f).Brick(new Vector3(side * 0.135f * w, 0.42f, 0.155f), new Vector3(0.055f, 0.34f, 0.05f), 0.01f, new Vector3(6f, 0f, side * -7f));
                break;
            case Top.Vest:
                // An undershirt: two straps, bare shoulders.
                kit.Paint(cloth).Box(new Vector3(0f, 0.335f, 0.02f), new Vector3(0.405f * w, 0.25f, 0.3f), 0.04f, new Vector3(6f, 0f, 0f), 1.08f, 0.98f);
                for (int side = -1; side <= 1; side += 2) kit.Paint(cloth * 0.92f).Brick(new Vector3(side * 0.105f * w, 0.51f, 0.03f), new Vector3(0.065f, 0.17f, 0.295f), 0.02f, new Vector3(6f, 0f, 0f));
                kit.Paint(DUST * 0.75f).Patch(Vector3.forward, P(-0.02f, 0.27f, 0.181f), P(0.09f, 0.25f, 0.181f), P(0.12f, 0.35f, 0.19f), P(0.03f, 0.4f, 0.194f));
                break;
            default:
                kit.Paint(cloth).Box(new Vector3(0f, 0.4f, 0.02f), new Vector3(0.41f * w, 0.38f, 0.3f), 0.055f, new Vector3(6f, 0f, 0f), 1.13f, 0.96f);
                // An open collar, and a rip that shows the skin.
                for (int side = -1; side <= 1; side += 2) kit.Paint(cloth * 1.12f).Brick(new Vector3(side * 0.07f, 0.575f, 0.12f), new Vector3(0.1f, 0.05f, 0.09f), 0.012f, new Vector3(20f, 0f, side * -24f));
                kit.Paint(FLESH).Patch(Vector3.forward, P(0.03f, 0.27f, 0.176f), P(0.16f, 0.29f, 0.176f), P(0.13f, 0.4f, 0.187f), P(0.075f, 0.44f, 0.192f));
                break;
        }
        kit.Paint(who.hasSkirt ? cloth * 0.7f : BOOT * 1.3f).Brick(new Vector3(0f, 0.085f, 0.005f), new Vector3(0.325f * w, 0.05f, 0.24f), 0.01f);
        if (who.top != Top.Shirt) for (int side = -1; side <= 1; side += 2) kit.Paint(BRUISE * 1.25f).Bone(new Vector3(side * 0.03f, 0.55f, 0.145f), new Vector3(side * 0.17f * w, 0.575f, 0.1f), 0.02f, 0.016f, 4);
        kit.Paint(BRUISE * 1.1f).Bone(P(0.01f, 0.53f, 0.03f), P(0.06f, 0.7f, 0.1f), 0.1f, 0.075f, 6);
    }

    private static void Head(MeshKit kit, Civilian who)
    {
        Vector3 center = Upper(kit, who).ToWorld(new Vector3(who.side * 0.07f, 0.78f, 0.13f));
        kit.At(center, new Vector3(who.pitch * 0.5f + 4f, -who.side * 8f, who.side * 17f)).Limb(0f);
        Skull(kit, FLESH);

        Color hair = who.hair;
        int s = who.side;
        switch (who.cut)
        {
            case Cut.Patchy:
                // Only low at the back and over one ear, so the pale scalp still shows from above.
                kit.Paint(hair).Brick(new Vector3(s * -0.015f, 0.02f, -0.115f), new Vector3(0.21f, 0.18f, 0.1f), 0.035f, new Vector3(-6f, 0f, 0f), 0.85f);
                kit.Brick(new Vector3(s * -0.125f, 0.05f, -0.03f), new Vector3(0.05f, 0.12f, 0.16f), 0.02f, new Vector3(0f, 0f, s * -12f));
                kit.Paint(hair * 1.1f).Brick(new Vector3(s * -0.05f, 0.16f, -0.05f), new Vector3(0.12f, 0.05f, 0.15f), 0.015f, new Vector3(-18f, 0f, s * 14f));
                break;
            case Cut.Ring:
                kit.Paint(hair).Brick(new Vector3(0f, 0.01f, -0.125f), new Vector3(0.23f, 0.14f, 0.08f), 0.03f, new Vector3(-6f, 0f, 0f), 0.9f);
                for (int side = -1; side <= 1; side += 2) kit.Brick(new Vector3(side * 0.13f, 0.03f, -0.035f), new Vector3(0.045f, 0.11f, 0.17f), 0.015f, new Vector3(0f, 0f, side * 8f));
                break;
            default:
                // Set back, so the forehead stays pale.
                kit.Paint(hair).Lathe(new Vector3(0f, 0.045f, -0.03f), new Vector3(-24f, 0f, 0f), new Vector3(1f, 1f, 1.12f), 8, true, new Vector2(0.145f, 0f), new Vector2(0.135f, 0.075f), new Vector2(0.075f, 0.145f), new Vector2(0.02f, 0.16f));
                break;
        }
        if (who.cut == Cut.Long)
        {
            kit.Paint(hair * 0.9f).Box(new Vector3(0f, -0.09f, -0.12f), new Vector3(0.27f, 0.3f, 0.1f), 0.035f, new Vector3(8f, 0f, 0f), 0.9f);
            // Strands fall past the face, one longer than the other.
            kit.Paint(hair * 0.96f).Brick(new Vector3(s * 0.135f, -0.09f, 0.045f), new Vector3(0.05f, 0.34f, 0.12f), 0.015f, new Vector3(-4f, 0f, s * 6f), 1.2f, 1.5f);
            kit.Brick(new Vector3(s * -0.135f, -0.03f, 0.03f), new Vector3(0.045f, 0.24f, 0.11f), 0.015f, new Vector3(-4f, 0f, s * -6f), 1.2f, 1.5f);
        }
        else if (who.cut == Cut.Tail) kit.Paint(hair * 0.92f).Tube(new Vector3(s * 0.05f, 0.05f, -0.15f), new Vector3(s * 0.19f, -0.24f, -0.12f), 0.055f, 0.025f, 5, 1f, false, 0.06f);
        else if (who.cut == Cut.Bun)
        {
            kit.Paint(hair * 0.92f).Lathe(new Vector3(s * 0.06f, 0.1f, -0.15f), new Vector3(-60f, 0f, s * 20f), Vector3.one, 6, true, new Vector2(0.05f, -0.03f), new Vector2(0.085f, 0.03f), new Vector2(0.06f, 0.085f), new Vector2(0.02f, 0.1f));
            kit.Paint(hair).Brick(new Vector3(s * -0.13f, -0.05f, 0.05f), new Vector3(0.03f, 0.2f, 0.06f), 0.008f, new Vector3(0f, 0f, s * -9f), 1.4f, 1.6f);
        }
    }

    // A wasted face, around the middle of the head: small sunken eyes under a heavy brow, hollow cheeks and a slack jaw.
    private static void Skull(MeshKit kit, Color flesh, float jaw = 16f)
    {
        kit.Paint(flesh).Lathe(new Vector3(0f, -0.02f, 0f), default, new Vector3(1f, 1f, 1.16f), 9, true, new Vector2(0.1f, -0.06f), new Vector2(0.137f, 0.03f), new Vector2(0.135f, 0.1f), new Vector2(0.095f, 0.165f), new Vector2(0.035f, 0.19f));
        kit.Paint(flesh * 0.96f).Brick(new Vector3(0f, -0.045f, 0.065f), new Vector3(0.2f, 0.13f, 0.17f), 0.03f);
        kit.Paint(SOCKET).Brick(new Vector3(0f, -0.115f, 0.08f), new Vector3(0.105f, 0.05f, 0.13f), 0.005f);
        kit.Paint(flesh * 0.88f).Brick(new Vector3(0.008f, -0.16f, 0.07f), new Vector3(0.15f, 0.065f, 0.16f), 0.018f, new Vector3(jaw, 0f, 0f), 0.95f);
        kit.Paint(flesh * 0.92f).Brick(new Vector3(0f, 0.072f, 0.135f), new Vector3(0.21f, 0.045f, 0.06f), 0.014f, new Vector3(-8f, 0f, 0f), 0.88f);
        kit.Paint(flesh).Brick(new Vector3(0f, 0f, 0.165f), new Vector3(0.042f, 0.085f, 0.05f), 0.01f, new Vector3(-14f, 0f, 0f), 0.6f);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(SOCKET * 1.6f).Brick(new Vector3(side * 0.055f, 0.032f, 0.137f), new Vector3(0.052f, 0.034f, 0.035f), 0.006f, new Vector3(0f, side * 16f, side * -8f));
            kit.Paint(flesh * 0.94f).Brick(new Vector3(side * 0.142f, 0f, 0f), new Vector3(0.03f, 0.075f, 0.05f), 0.01f, new Vector3(0f, side * -18f, 0f));
        }
    }
    // Elbow and hand are given for the right side.
    private static void Arm(MeshKit kit, Civilian who, int side, Vector3 elbow, Vector3 hand, float swing, bool hasSleeve)
    {
        Upper(kit, who).Limb(swing, 1.42f, 0.05f);
        Vector3 shoulder = new Vector3(side * 0.24f * who.Wide, side == who.side ? 0.47f : 0.5f, 0.03f);
        elbow.x *= side * who.Wide;
        hand.x *= side * who.Wide;
        if (hasSleeve && who.top != Top.Vest)
        {
            float length = who.top == Top.Shirt || who.top == Top.Open ? 0.95f : 0.6f;
            kit.Paint(who.cloth * 0.95f).Bone(shoulder, Vector3.Lerp(shoulder, elbow, length), 0.1f, 0.092f, 6);
            if (length > 0.9f) kit.Paint(who.cloth * 0.72f).Tatters(Vector3.Lerp(shoulder, elbow, length), 0.09f, 0.09f, 0.12f, 6, 1.1f, 0.2f);
        }
        else kit.Paint(FLESH).Tube(shoulder + new Vector3(-side * 0.03f, 0f, 0f), Vector3.Lerp(shoulder, elbow, 0.3f), 0.095f, 0.08f, 5);
        kit.Paint(FLESH).Bone(shoulder, elbow, 0.08f, 0.064f, 6);
        kit.Paint(FLESH).Bone(elbow, hand, 0.066f, 0.045f, 6);
        Hand(kit, elbow, hand, side, 1f, 0.1f);
    }

    // Stiff hooked fingers, thick enough to read.
    private static void Hand(MeshKit kit, Vector3 elbow, Vector3 hand, int side, float size, float claw, Color nails = default)
    {
        Vector3 reach = (hand - elbow).normalized, across = Vector3.Cross(Vector3.up, reach).normalized;
        kit.Paint(FLESH * 0.95f).Tube(hand, hand + reach * (0.07f * size), 0.055f * size, 0.052f * size, 4, 0.7f);
        kit.Paint(nails.a > 0f ? nails : BRUISE);
        for (int i = -1; i <= 1; i++)
        {
            Vector3 root = hand + reach * (0.08f * size) + across * (i * 0.036f * size);
            kit.Bone(root, root + reach * (claw * size) + across * (i * 0.02f * size) + Vector3.down * (0.04f * size), 0.024f * size, 0.006f * size, 3);
        }
        kit.Bone(hand - across * (side * 0.045f * size), hand - across * (side * 0.09f * size) + reach * (0.07f * size), 0.024f * size, 0.006f * size, 3);
    }
    #endregion

    /// <summary>
    /// Gone feral: runs on all fours, with stretched limbs and a hump that carries it as high as a hunched person. Front and
    /// hind limbs swing against each other, so it gallops.
    /// </summary>
    public static MeshKit Runner(int look)
    {
        var kit = new MeshKit(40 + look) { Pace = 2f };
        Color flesh = look == 0 ? FLESH * 0.97f : new Color(0.78f, 0.77f, 0.7f), rag = look == 0 ? new Color(0.47f, 0.29f, 0.2f) : new Color(0.5f, 0.24f, 0.22f), legs = look == 0 ? TROUSERS * 0.8f : DUST * 0.9f;

        for (int side = -1; side <= 1; side += 2)
        {
            // Hind legs, folded like a dog's.
            float reach = side == 1 ? 1.25f : 1f;
            kit.At(Vector3.zero).Limb(-reach, 0.9f, -0.42f);
            Vector3 hip = new Vector3(side * 0.13f, 0.9f, -0.42f), knee = new Vector3(side * 0.27f, 0.56f, -0.12f), heel = new Vector3(side * 0.22f, 0.29f, -0.6f), toes = new Vector3(side * 0.23f, 0.05f, -0.46f);
            kit.Paint(legs).Bone(hip, knee, 0.135f, 0.085f, 6);
            kit.Paint(legs * 0.8f).Tatters(knee + new Vector3(0f, 0.05f, 0f), 0.09f, 0.09f, 0.17f, 6, 1.2f, 0.1f);
            kit.Paint(flesh).Bone(knee + new Vector3(0f, 0.02f, 0.02f), heel, 0.075f, 0.045f, 6);
            kit.Bone(heel + new Vector3(0f, 0.02f, -0.02f), toes, 0.05f, 0.045f, 5);
            kit.Paint(flesh * 0.9f).Brick(toes + new Vector3(0f, -0.01f, 0.07f), new Vector3(0.12f, 0.07f, 0.2f), 0.02f, default, 0.8f, 0.7f);

            // Arms as long as the legs, elbows out.
            kit.Limb(side == 1 ? 1f : 1.25f, 1.16f, 0.26f);
            Vector3 shoulder = new Vector3(side * 0.22f, 1.16f, 0.26f), elbow = new Vector3(side * 0.42f, 0.66f, 0.2f), hand = new Vector3(side * 0.33f, 0.15f, 0.54f);
            kit.Paint(flesh).Tube(shoulder + new Vector3(-side * 0.05f, 0.04f, 0f), Vector3.Lerp(shoulder, elbow, 0.45f), 0.13f, 0.09f, 6);
            kit.Bone(shoulder, elbow, 0.1f, 0.062f, 6);
            kit.Bone(elbow + new Vector3(0f, 0.03f, -0.02f), hand, 0.072f, 0.045f, 6);
            // Flat on the road, the claws spread forward.
            Hand(kit, hand + new Vector3(0f, 0.05f, -0.3f), hand + new Vector3(0f, -0.05f, 0f), side, 1.3f, 0.14f, SOCKET * 2.2f);
        }

        // Pelvis, a waist that is all spine, and the ribcage under the hump.
        kit.At(Vector3.zero).Limb(0f);
        kit.Paint(legs).Box(new Vector3(0f, 0.92f, -0.42f), new Vector3(0.32f, 0.23f, 0.27f), 0.06f, new Vector3(-22f, 0f, 0f), 0.9f, 0.9f);
        kit.Paint(flesh * 0.95f).Tube(new Vector3(0f, 0.95f, -0.4f), new Vector3(0f, 1.1f, 0.02f), 0.135f, 0.17f, 7);
        kit.Paint(flesh).Tube(new Vector3(0f, 1.08f, -0.08f), new Vector3(0f, 1.15f, 0.34f), 0.2f, 0.19f, 8, 1f, false, 0.245f);
        for (int side = -1; side <= 1; side += 2)
        for (int i = 0; i < 2; i++) kit.Paint(BRUISE * 1.12f).Brick(new Vector3(side * 0.205f, 1.05f, 0.03f + i * 0.12f), new Vector3(0.05f, 0.2f, 0.035f), 0.01f, new Vector3(-14f, 0f, side * 24f));
        // The spine stands out along the back.
        for (int i = 0; i < 6; i++)
        {
            float along = i / 5f;
            kit.Paint(BONE * 0.92f).Brick(new Vector3(0f, Mathf.Lerp(1.09f, 1.4f, Mathf.Sin(along * Mathf.PI * 0.62f)), Mathf.Lerp(-0.4f, 0.26f, along)), new Vector3(0.07f, 0.09f, 0.055f), 0.015f, new Vector3(-20f + along * 30f, 0f, 0f), 0.45f, 0.6f);
        }
        // What is left of a shirt, slung over one shoulder and streaming behind.
        kit.Paint(rag).Lathe(new Vector3(0f, 1.12f, 0.12f), new Vector3(80f, 0f, 0f), new Vector3(1f, 1f, 0.98f), 8, false, new Vector2(0.255f, -0.13f), new Vector2(0.268f, 0.06f));
        kit.Paint(rag * 0.8f);
        for (int i = 0; i < 5; i++)
        {
            float x = (i - 2) * 0.09f, tip = -0.3f - (i * 3 % 5) * 0.05f;
            kit.Brick(new Vector3(x, 1.32f - Mathf.Abs(x) * 0.7f, tip * 0.5f + 0.02f), new Vector3(0.08f, 0.02f, -tip), 0.004f, new Vector3(-12f, x * 60f, x * -120f));
        }

        // Head up and forward on a stretched neck, mouth wide open.
        kit.Paint(flesh * 0.92f).Bone(new Vector3(0f, 1.17f, 0.28f), new Vector3(0f, 1.4f, 0.52f), 0.13f, 0.085f, 6);
        kit.At(new Vector3(0f, 1.48f, 0.6f), new Vector3(-8f, 0f, look == 0 ? 9f : -9f));
        Skull(kit, flesh, 34f);
        Color hair = look == 0 ? DARK_HAIR : ASH_HAIR;
        kit.Paint(hair).Brick(new Vector3(0f, 0.07f, -0.13f), new Vector3(0.2f, 0.13f, 0.11f), 0.03f, new Vector3(-24f, 0f, 0f), 0.8f);
        for (int i = -1; i <= 1; i++) kit.Paint(hair * 0.9f).Brick(new Vector3(i * 0.065f, 0.06f + (i == 0 ? 0.05f : 0f), -0.25f), new Vector3(0.05f, 0.03f, 0.2f), 0.008f, new Vector3(-14f, i * 14f, 0f), 0.7f);
        return kit;
    }

    /// <summary>
    /// Swollen until the clothes gave way: a huge belly on short legs, a small head sunk between the shoulders, and bone plates
    /// grown over the left one.
    /// </summary>
    public static MeshKit Heavy()
    {
        var kit = new MeshKit(60) { Pace = 1.6f };
        Color cloth = new Color(0.5f, 0.34f, 0.38f), denim = new Color(0.4f, 0.42f, 0.5f);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.At(Vector3.zero).Limb(side * 0.7f, 0.66f, 0f);
            Vector3 hip = new Vector3(side * 0.21f, 0.66f, 0f), knee = new Vector3(side * 0.27f, 0.37f, 0.06f), ankle = new Vector3(side * 0.28f, 0.1f, 0f);
            kit.Paint(denim).Tube(hip, knee, 0.2f, 0.155f, 7);
            kit.Paint(denim * 0.9f).Bone(knee + Vector3.up * 0.05f, ankle, 0.155f, 0.12f, 7);
            kit.Paint(denim * 0.7f).Tatters(new Vector3(ankle.x, 0.2f, 0f), 0.14f, 0.14f, 0.11f, 7, 1.1f, 0.1f);
            kit.Paint(FLESH * 0.95f).Brick(new Vector3(side * 0.29f, 0.07f, 0.07f), new Vector3(0.22f, 0.14f, 0.34f), 0.04f, new Vector3(0f, side * 14f, 0f), 0.8f, 0.7f, new Vector2(0f, -0.04f));
        }

        kit.At(Vector3.zero).Limb(0f);
        kit.Paint(denim).Lathe(new Vector3(0f, 0.62f, 0.02f), default, new Vector3(1.05f, 1f, 0.9f), 10, false, new Vector2(0.3f, -0.05f), new Vector2(0.41f, 0.08f), new Vector2(0.44f, 0.18f));
        kit.Paint(FLESH).Lathe(new Vector3(0f, 0.98f, 0.1f), new Vector3(8f, 0f, 0f), new Vector3(1.08f, 1f, 1f), 12, true, new Vector2(0.3f, -0.32f), new Vector2(0.43f, -0.18f), new Vector2(0.47f, 0f), new Vector2(0.43f, 0.17f), new Vector2(0.3f, 0.32f));
        kit.Paint(BRUISE).Brick(new Vector3(0f, 0.95f, 0.565f), new Vector3(0.05f, 0.05f, 0.03f), 0.01f);
        // Chest and hunched back.
        kit.Paint(FLESH * 0.97f).Box(new Vector3(0f, 1.28f, -0.02f), new Vector3(0.82f, 0.42f, 0.56f), 0.14f, new Vector3(12f, 0f, 0f), 1.08f, 0.85f);
        kit.Paint(FLESH * 0.94f).Lathe(new Vector3(0.06f, 1.4f, -0.16f), new Vector3(-24f, 0f, 0f), new Vector3(1.4f, 1f, 1f), 8, true, new Vector2(0.27f, -0.06f), new Vector2(0.24f, 0.08f), new Vector2(0.12f, 0.17f));

        // A shirt split open over the belly.
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(cloth).Box(new Vector3(side * 0.36f, 1.2f, 0.06f), new Vector3(0.24f, 0.54f, 0.68f), 0.07f, new Vector3(9f, 0f, side * -5f), 0.95f, 0.8f);
            kit.Paint(cloth * 0.75f).Tatters(new Vector3(side * 0.37f, 0.96f, 0.05f), 0.15f, 0.34f, 0.24f, 8, 1.1f, 0.1f);
        }
        kit.Paint(cloth * 0.92f).Box(new Vector3(0f, 1.17f, -0.27f), new Vector3(0.78f, 0.52f, 0.16f), 0.06f, new Vector3(10f, 0f, 0f), 1.05f);
        // One brace still holds.
        kit.Paint(DUST).Brick(new Vector3(0.2f, 1.13f, 0.5f), new Vector3(0.08f, 0.52f, 0.05f), 0.012f, new Vector3(-22f, 0f, 6f));
        // Swellings.
        Vector3[] lumps = { new Vector3(-0.2f, 1.13f, 0.5f), new Vector3(-0.31f, 0.86f, 0.42f), new Vector3(0.3f, 0.83f, 0.45f), new Vector3(0.3f, 1.5f, -0.08f) };
        foreach (Vector3 lump in lumps) kit.Paint(BRUISE * 1.15f).Lathe(lump, new Vector3(50f, lump.x * 90f, 0f), Vector3.one, 6, true, new Vector2(0.09f, -0.02f), new Vector2(0.075f, 0.045f), new Vector2(0.025f, 0.07f));

        // Neckless, looking up from under the hump.
        kit.Paint(BRUISE * 1.15f).Lathe(new Vector3(0.03f, 1.45f, 0.17f), new Vector3(24f, 0f, 0f), Vector3.one, 8, false, new Vector2(0.24f, -0.04f), new Vector2(0.18f, 0.07f));
        kit.At(new Vector3(0.03f, 1.6f, 0.3f), new Vector3(10f, 0f, -6f));
        Skull(kit, FLESH, 22f);
        kit.Paint(DARK_HAIR).Brick(new Vector3(0.02f, 0.05f, -0.12f), new Vector3(0.2f, 0.13f, 0.08f), 0.025f, new Vector3(-8f, 0f, 0f), 0.85f);

        HeavyArm(kit, 1, new Vector3(0.47f, 1.38f, 0.02f), new Vector3(0.68f, 0.97f, 0.12f), new Vector3(0.62f, 0.56f, 0.38f), 0.3f);
        HeavyArm(kit, -1, new Vector3(-0.47f, 1.38f, 0.02f), new Vector3(-0.7f, 1f, 0.16f), new Vector3(-0.6f, 0.72f, 0.5f), -0.3f);

        // Bone: three overlapping plates over the left shoulder, spikes along the rim.
        kit.Limb(0f);
        for (int i = 0; i < 3; i++)
        {
            kit.At(new Vector3(-0.42f - i * 0.115f, 1.6f - i * 0.12f, 0f), new Vector3(4f, 0f, 24f + i * 22f));
            kit.Paint(BONE * (1f - i * 0.05f)).Box(Vector3.zero, new Vector3(0.34f, 0.1f, 0.58f - i * 0.05f), 0.04f, default, 0.75f, 0.8f);
        }
        kit.At(Vector3.zero).Paint(BONE * 0.86f);
        kit.Bone(new Vector3(-0.33f, 1.62f, 0.02f), new Vector3(-0.36f, 1.86f, -0.03f), 0.075f, 0.012f, 5);
        kit.Bone(new Vector3(-0.47f, 1.58f, 0.17f), new Vector3(-0.55f, 1.79f, 0.2f), 0.065f, 0.01f, 5);
        kit.Bone(new Vector3(-0.47f, 1.58f, -0.16f), new Vector3(-0.56f, 1.8f, -0.22f), 0.065f, 0.01f, 5);
        kit.Bone(new Vector3(-0.63f, 1.45f, 0.02f), new Vector3(-0.8f, 1.6f, 0f), 0.06f, 0.01f, 5);
        return kit;
    }

    private static void HeavyArm(MeshKit kit, int side, Vector3 shoulder, Vector3 elbow, Vector3 hand, float swing)
    {
        kit.At(Vector3.zero).Limb(swing, 1.38f, 0.02f);
        kit.Paint(FLESH).Tube(shoulder, elbow, 0.2f, 0.15f, 7, 1f, false, 0.2f);
        // The forearm is thicker than the upper arm.
        kit.Paint(FLESH * 0.97f).Tube(elbow, hand, 0.15f, 0.12f, 7, 1f, false, 0.19f);
        Hand(kit, elbow, hand, side, 2.2f, 0.08f);
    }

    /// <summary>
    /// A patient in the rags of a hospital gown, starved to the ribs. The head is thrown back over a throat full of glowing acid.
    /// </summary>
    public static MeshKit Spitter()
    {
        var kit = new MeshKit(80) { Pace = 1.15f };
        for (int side = -1; side <= 1; side += 2)
        {
            kit.At(Vector3.zero).Limb(side, 0.98f, 0f);
            Vector3 hip = new Vector3(side * 0.09f, 0.98f, 0f), knee = new Vector3(side * 0.14f, 0.54f, 0.09f), ankle = new Vector3(side * 0.13f, 0.1f, -0.04f);
            kit.Paint(FLESH * 0.95f).Bone(hip, knee, 0.075f, 0.05f, 6);
            kit.Paint(BRUISE * 1.2f).Lathe(knee, new Vector3(70f, 0f, 0f), Vector3.one, 6, true, new Vector2(0.055f, -0.04f), new Vector2(0.068f, 0.02f), new Vector2(0.03f, 0.065f));
            kit.Paint(FLESH).Bone(knee, ankle, 0.052f, 0.036f, 6);
            kit.Brick(new Vector3(side * 0.135f, 0.045f, 0.05f), new Vector3(0.1f, 0.09f, 0.28f), 0.025f, new Vector3(0f, side * 10f, 0f), 0.7f, 0.6f, new Vector2(0f, -0.045f));
        }

        // The gown hangs from one shoulder, and its hem is in shreds.
        kit.At(Vector3.zero).Limb(0f);
        kit.Paint(GOWN).Lathe(Vector3.zero, default, new Vector3(1f, 1f, 0.85f), 10, false, new Vector2(0.225f, 0.74f), new Vector2(0.205f, 0.88f), new Vector2(0.15f, 1.12f), new Vector2(0.17f, 1.24f));
        kit.Paint(GOWN * 0.78f).Tatters(new Vector3(0f, 0.75f, 0f), 0.222f, 0.19f, 0.3f, 11, 1.12f, 0.15f);
        kit.At(new Vector3(0f, 1.1f, 0f), new Vector3(-7f, 0f, 0f));
        kit.Paint(FLESH).Box(new Vector3(0f, 0.27f, 0f), new Vector3(0.29f, 0.36f, 0.23f), 0.07f, default, 1.24f, 1f);
        for (int side = -1; side <= 1; side += 2)
        for (int i = 0; i < 4; i++) kit.Paint(BRUISE * 1.1f).Brick(new Vector3(side * 0.082f, 0.16f + i * 0.068f, 0.115f), new Vector3(0.115f, 0.026f, 0.03f), 0.008f, new Vector3(0f, side * 14f, side * 13f));
        kit.Paint(GOWN * 0.96f).Patch(Vector3.forward, new Vector3(-0.185f, 0.1f, 0.135f), new Vector3(0.15f, 0.1f, 0.135f), new Vector3(0.04f, 0.2f, 0.142f), new Vector3(-0.07f, 0.3f, 0.146f), new Vector3(-0.12f, 0.45f, 0.142f), new Vector3(-0.2f, 0.45f, 0.13f));
        kit.Paint(GOWN).Patch(Vector3.back, new Vector3(-0.19f, 0.08f, -0.125f), new Vector3(0.17f, 0.08f, -0.125f), new Vector3(0.02f, 0.3f, -0.125f), new Vector3(-0.2f, 0.46f, -0.12f));
        kit.Brick(new Vector3(-0.165f, 0.45f, 0.005f), new Vector3(0.12f, 0.06f, 0.28f), 0.02f, new Vector3(0f, 0f, 16f));
        for (int i = 0; i < 4; i++) kit.Paint(BONE * 0.9f).Brick(new Vector3(0f, 0.16f + i * 0.09f, -0.13f), new Vector3(0.05f, 0.055f, 0.05f), 0.012f);

        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(BRUISE * 1.25f).Bone(new Vector3(side * 0.05f, 0.42f, 0.11f), new Vector3(side * 0.2f, 0.46f, 0.03f), 0.022f, 0.018f, 5);
            kit.Paint(FLESH * 0.94f).Lathe(new Vector3(side * 0.19f, 0.43f, -0.02f), new Vector3(0f, 0f, side * -50f), Vector3.one, 7, true, new Vector2(0.07f, -0.03f), new Vector2(0.075f, 0.02f), new Vector2(0.03f, 0.06f));
        }

        // The throat bulges out over the collarbones: skin at its edge, stretched thin and brighter toward the middle.
        kit.At(new Vector3(0f, 1.6f, 0.15f), new Vector3(62f, 0f, 0f));
        Color edge = Color.Lerp(FLESH, ACID, 0.45f) * 0.8f;
        kit.Paint(edge, 0.02f).Lathe(Vector3.zero, default, new Vector3(1f, 1f, 1.15f), 9, true, new Vector2(0.13f, -0.12f), new Vector2(0.175f, -0.02f));
        kit.Paint(ACID * 0.72f, 0.12f).Lathe(Vector3.zero, default, new Vector3(1f, 1f, 1.15f), 9, true, new Vector2(0.175f, -0.02f), new Vector2(0.155f, 0.07f));
        kit.Paint(ACID * 0.9f, 0.4f).Lathe(Vector3.zero, default, new Vector3(1f, 1f, 1.15f), 9, true, new Vector2(0.155f, 0.07f), new Vector2(0.095f, 0.135f), new Vector2(0.03f, 0.155f));
        // Smaller blisters beside it.
        for (int side = -1; side <= 1; side += 2) kit.Paint(ACID * 0.85f, 0.25f).Lathe(new Vector3(side * 0.135f, 0.03f, 0.1f), new Vector3(20f, 0f, side * -35f), Vector3.one, 6, true, new Vector2(0.06f, -0.03f), new Vector2(0.055f, 0.03f), new Vector2(0.02f, 0.06f));
        kit.At(new Vector3(0f, 1.6f, 0.11f), new Vector3(22f, 0f, 0f));
        for (int side = -1; side <= 1; side += 2) kit.Paint(BRUISE * 0.95f).Bone(new Vector3(side * 0.15f, -0.12f, -0.02f), new Vector3(side * 0.09f, 0.2f, 0.02f), 0.032f, 0.022f, 4);

        // The jaw points at the sky, and acid stands in the open mouth.
        kit.Paint(FLESH * 0.92f).Bone(new Vector3(0f, 0.02f, -0.11f), new Vector3(0f, 0.22f, -0.08f), 0.1f, 0.085f, 6);
        kit.At(new Vector3(0f, 1.92f, 0.05f), new Vector3(-30f, 0f, 4f));
        Skull(kit, FLESH, 40f);
        kit.Paint(ACID, 0.9f).Brick(new Vector3(0f, -0.13f, 0.1f), new Vector3(0.1f, 0.035f, 0.1f), 0.005f);
        kit.Paint(GRAY_HAIR);
        for (int i = -1; i <= 1; i++) kit.Brick(new Vector3(i * 0.07f, -0.05f, -0.15f), new Vector3(0.05f, 0.3f, 0.03f), 0.008f, new Vector3(22f, 0f, i * 8f), 1.3f);

        for (int side = -1; side <= 1; side += 2)
        {
            // Too long, held off the body, hands dangling.
            kit.At(Vector3.zero).Limb(side * 0.25f, 1.52f, 0f);
            Vector3 shoulder = new Vector3(side * 0.2f, 1.52f, -0.03f), elbow = new Vector3(side * 0.42f, 1.17f, -0.08f), hand = new Vector3(side * 0.4f, 0.86f, 0.24f);
            kit.Paint(FLESH).Tube(shoulder, Vector3.Lerp(shoulder, elbow, 0.3f), 0.075f, 0.058f, 5);
            kit.Bone(shoulder, elbow, 0.055f, 0.042f, 6);
            kit.Bone(elbow, hand, 0.045f, 0.032f, 6);
            kit.Paint(FLESH * 0.94f).Lathe(elbow, new Vector3(150f, 0f, 0f), Vector3.one, 6, true, new Vector2(0.045f, -0.03f), new Vector2(0.054f, 0.01f), new Vector2(0.02f, 0.05f));
            if (side == 1) kit.Paint(BONE).Tube(Vector3.Lerp(elbow, hand, 0.78f), Vector3.Lerp(elbow, hand, 0.9f), 0.05f, 0.05f, 6);
            Hand(kit, elbow, hand, side, 1.05f, 0.17f);
        }
        return kit;
    }
}
