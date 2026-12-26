using UnityEngine;

/// <summary>
/// The parts every living person is put together from. Players see them from behind and above, so hair, hats, shoulders
/// and packs carry the shape. Warm skin and clean, strong cloth set them apart from the zombies' pale flesh and rags.
/// Feet at 0, facing +Z, about 1.8 meters tall.
/// </summary>
public static class SurvivorArt
{
    public enum Hair { None, Short, Bun, Tail, Long, Braid, Lob, Swept }
    public enum Hat { None, Beanie, Cap, Bandana, Scarf, Hood, Helmet, Visor, HardHat, Headband }
    public enum Pack { None, School, Frame, Duffel, Roll, Satchel, Hard }
    public enum Gun { Hunting, Shotgun, Rifle, Carbine, Pistol }

    public static readonly Color STRAP = new Color(0.33f, 0.27f, 0.2f), BOOTS = new Color(0.2f, 0.17f, 0.15f), GUN = new Color(0.2f, 0.21f, 0.24f), WOOD = new Color(0.56f, 0.37f, 0.22f);
    public static readonly Color GOLD = new Color(1f, 0.76f, 0.22f), CANVAS = new Color(0.8f, 0.72f, 0.54f), DENIM = new Color(0.32f, 0.42f, 0.58f), KHAKI = new Color(0.5f, 0.46f, 0.37f);
    public static readonly Color FAIR = new Color(0.92f, 0.68f, 0.53f), TAN = new Color(0.8f, 0.55f, 0.39f), BROWN = new Color(0.56f, 0.36f, 0.25f);
    public static readonly Color BLACK_HAIR = new Color(0.15f, 0.12f, 0.12f), BROWN_HAIR = new Color(0.36f, 0.22f, 0.14f), BLOND_HAIR = new Color(0.82f, 0.62f, 0.34f), RED_HAIR = new Color(0.66f, 0.31f, 0.15f), GRAY_HAIR = new Color(0.62f, 0.6f, 0.58f);

    /// <summary>One person's body and colors.</summary>
    public class Person
    {
        public bool isFemale;
        public Color skin, hair, top, legs = DENIM, hat;
        public Hair cut;
        public Hat headgear;
        /// <summary>Wider or narrower than most, for the Specialists' shapes.</summary>
        public float bulk = 1f;
        /// <summary>The material decides the color of the skin, and the head is a piece of its own.</summary>
        public bool hasTintedSkin;

        public float Wide => (isFemale ? 0.9f : 1f) * bulk;
        public float Shoulder => 0.255f * Wide;
    }

    // Body
    #region
    public static void Legs(MeshKit kit, Person who, bool hasPads, Color pads)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            kit.At(Vector3.zero).Limb(side, 0.92f, 0f);
            float apart = Mathf.Max(1f, who.bulk), thick = Mathf.Lerp(1f, who.bulk, 0.6f);
            Vector3 hip = new Vector3(side * 0.1f * apart, 0.9f, 0f), knee = new Vector3(side * 0.125f * apart, 0.5f, 0.04f), ankle = new Vector3(side * 0.13f * apart, 0.14f, -0.02f);
            kit.Paint(who.legs).Bone(hip, knee, 0.108f * thick, 0.084f * thick, 6);
            kit.Paint(who.legs * 0.92f).Bone(knee + new Vector3(0f, 0.045f, -0.01f), ankle, 0.088f * thick, 0.064f * thick, 6); // Overlaps the thigh, or the bend would gape.
            if (hasPads) kit.Paint(pads).Brick(knee + new Vector3(0f, 0f, 0.06f), new Vector3(0.13f, 0.15f, 0.07f) * thick, 0.025f);
            kit.Paint(BOOTS).Brick(new Vector3(ankle.x, 0.075f, 0.045f), new Vector3(0.13f * thick, 0.15f, 0.29f), 0.035f, default, 0.85f, 0.7f, new Vector2(0f, -0.035f));
            kit.Paint(BOOTS * 1.4f).Brick(new Vector3(ankle.x, 0.16f, -0.01f), new Vector3(0.135f * thick, 0.05f, 0.15f), 0.012f);
        }
        kit.Limb(0f).At(Vector3.zero);
        kit.Paint(who.legs).Brick(new Vector3(0f, 0.95f, 0f), new Vector3((who.isFemale ? 0.36f : 0.34f) * who.bulk, 0.2f, 0.25f), 0.05f);
    }

    /// <summary>Chest and waist, leaning into the run. A long top hangs over the belt.</summary>
    public static void Torso(MeshKit kit, Person who, bool isLong = false, float torn = 0f)
    {
        kit.At(Vector3.zero).Paint(who.top).Box(new Vector3(0f, 1.27f, 0.04f), new Vector3((who.isFemale ? 0.36f : 0.4f) * who.bulk, 0.42f, 0.28f), 0.06f, new Vector3(8f, 0f, 0f), who.isFemale ? 1.14f : 1.12f);
        if (isLong) kit.Paint(who.top * 0.94f).Brick(new Vector3(0f, 1.01f, 0.005f), new Vector3((who.isFemale ? 0.42f : 0.42f) * who.bulk, 0.2f, 0.31f), 0.02f, default, 0.9f, 0.9f);
        else kit.Paint(STRAP).Brick(new Vector3(0f, 1.05f, 0.01f), new Vector3(0.37f * who.bulk, 0.07f, 0.28f), 0.02f);
        if (torn > 0f) kit.Paint(who.top * 0.86f).Tatters(new Vector3(0f, 0.94f, 0f), 0.23f * who.bulk, 0.17f, torn, 9);
    }

    /// <summary>A vest over the top, with pouches at the front. The straps show from behind.</summary>
    public static void Vest(MeshKit kit, Person who, Color color, Color pouch)
    {
        kit.At(Vector3.zero).Paint(color).Box(new Vector3(0f, 1.28f, 0.045f), new Vector3((who.isFemale ? 0.385f : 0.425f) * who.bulk, 0.35f, 0.33f), 0.05f, new Vector3(8f, 0f, 0f), 1.06f);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(pouch).Brick(new Vector3(side * 0.095f * who.bulk, 1.16f, 0.225f), new Vector3(0.15f, 0.14f, 0.07f), 0.02f, new Vector3(8f, 0f, 0f));
            kit.Paint(color * 0.9f).Brick(new Vector3(side * 0.13f * who.bulk, 1.475f, 0.03f), new Vector3(0.09f, 0.05f, 0.3f), 0.015f);
        }
    }

    private static MeshKit Skin(MeshKit kit, Person who) => who.hasTintedSkin ? kit.Paint(Color.white, MeshKit.SKIN) : kit.Paint(who.skin);

    /// <summary>Both arms, holding a gun. Sleeves run from 0, bare, to 1, down to the wrist.</summary>
    public static void Arms(MeshKit kit, Person who, float sleeve, Color gloves)
    {
        int first = kit.TriangleCount;
        Arm(kit, who, 1, new Vector3(0.31f * who.Wide, 1.19f, 0.09f), new Vector3(0.12f, 1.2f, 0.33f), sleeve, gloves);
        Arm(kit, who, -1, new Vector3(-0.27f * who.Wide, 1.17f, 0.23f), new Vector3(0.05f, 1.23f, 0.6f), sleeve, gloves);
        kit.HeldSince(first);
    }

    public static void Arm(MeshKit kit, Person who, int side, Vector3 elbow, Vector3 hand, float sleeve, Color gloves, float swing = 0f)
    {
        kit.At(Vector3.zero).Limb(swing, swing == 0f ? 0f : 1.4f, swing == 0f ? 0f : 0.03f);
        Vector3 shoulder = new Vector3(side * who.Shoulder, 1.4f, 0.03f), wrist = Vector3.Lerp(elbow, hand, 0.9f);
        float thick = Mathf.Lerp(who.isFemale ? 0.9f : 1f, who.bulk, 0.6f);
        kit.Paint(who.top).Tube(shoulder + new Vector3(-side * 0.02f, 0.02f, 0f), Vector3.Lerp(shoulder, elbow, 0.5f), 0.095f * thick, 0.088f * thick, 5);
        (sleeve > 0.4f ? kit.Paint(who.top * 0.97f) : Skin(kit, who)).Bone(shoulder, elbow, 0.085f * thick, 0.07f * thick);
        (sleeve > 0.9f ? kit.Paint(who.top * 0.93f) : Skin(kit, who)).Bone(elbow, wrist, 0.072f * thick, 0.05f * thick);
        if (sleeve > 0.4f && sleeve <= 0.9f) kit.Paint(who.top * 0.85f).Bone(Vector3.Lerp(shoulder, elbow, 0.85f), Vector3.Lerp(elbow, wrist, 0.18f), 0.086f * thick, 0.084f * thick);
        // White gloves on someone with a tinted skin are bare hands.
        (who.hasTintedSkin && gloves == Color.white ? Skin(kit, who) : kit.Paint(gloves)).Brick(hand, new Vector3(0.085f, 0.09f, 0.11f), 0.025f);
    }

    /// <summary>Pads over the shoulders, tilted so they catch the light from above. A trim runs along their lower edge.</summary>
    public static void Shoulders(MeshKit kit, Person who, Color color, float size, Color trim = default)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            kit.At(new Vector3(side * (who.Shoulder + 0.03f), 1.445f, 0.03f), new Vector3(0f, 0f, side * -24f)).Limb(0f);
            kit.Paint(color).Box(Vector3.zero, new Vector3(0.16f, 0.09f, 0.21f) * size, 0.03f, default, 0.8f, 0.85f);
            if (size > 1.05f) kit.Paint(color * 0.88f).Brick(new Vector3(side * 0.05f, -0.07f, 0f) * size, new Vector3(0.1f, 0.1f, 0.19f) * size, 0.02f);
            if (trim.a > 0f) kit.Paint(trim).Brick(new Vector3(side * 0.082f, -0.025f, 0f) * size, new Vector3(0.028f, 0.05f, 0.225f) * size, 0.008f);
        }
        kit.At(Vector3.zero);
    }

    /// <summary>Sanctuary, painted on by hand: a roof over a door. Seen from behind.</summary>
    public static void Mark(MeshKit kit, Vector3 at, Color color)
    {
        kit.At(at).Limb(0f).Paint(color);
        foreach (int side in new[] { -1, 1 })
        {
            kit.Brick(new Vector3(side * 0.034f, 0.05f, 0f), new Vector3(0.1f, 0.024f, 0.012f), 0f, new Vector3(0f, 0f, side * -38f));
            kit.Brick(new Vector3(side * 0.058f, -0.02f, 0f), new Vector3(0.024f, 0.1f, 0.012f), 0f);
        }
        kit.At(Vector3.zero);
    }

    /// <summary>A skirt over trousers.</summary>
    public static void Skirt(MeshKit kit, Color color)
    {
        kit.At(Vector3.zero).Limb(0f).Paint(color).Lathe(Vector3.zero, default, new Vector3(1f, 1f, 0.95f), 9, false, new Vector2(0.27f, 0.7f), new Vector2(0.25f, 0.8f), new Vector2(0.18f, 1.08f));
        kit.Paint(color * 0.85f).Tatters(new Vector3(0f, 0.71f, 0f), 0.265f, 0.25f, 0.11f, 11, 1.08f);
    }
    #endregion

    // Heads
    #region
    public static void Head(MeshKit kit, Person who, Color neck = default)
    {
        kit.At(new Vector3(0f, 0f, 0.07f)).Limb(0f);
        kit.Paint(neck.a > 0f ? neck : who.skin * 0.92f).Bone(new Vector3(0f, 1.42f, -0.01f), new Vector3(0f, 1.54f, 0f), neck.a > 0f ? 0.125f : 0.075f, neck.a > 0f ? 0.1f : 0.07f, 6);
        kit.Paint(who.skin).Brick(new Vector3(0f, 1.6f, 0.02f), new Vector3(0.18f, 0.25f, 0.2f), 0.05f, default, 1.1f);
        kit.Paint(who.skin * 0.9f).Brick(new Vector3(0f, 1.595f, 0.125f), new Vector3(0.035f, 0.06f, 0.04f), 0.01f);
        for (int side = -1; side <= 1; side += 2) kit.Paint(BLACK_HAIR).Brick(new Vector3(side * 0.048f, 1.64f, 0.118f), new Vector3(0.036f, 0.026f, 0.012f), 0.002f);

        if (who.cut != Hair.None) HairOf(kit, who);
        HatOf(kit, who);
        kit.At(Vector3.zero);
    }

    /// <summary>Only the hat, for a head that is a piece of its own.</summary>
    public static void Headgear(MeshKit kit, Person who)
    {
        kit.At(new Vector3(0f, 0f, 0.07f)).Limb(0f);
        HatOf(kit, who);
        kit.At(Vector3.zero);
    }

    // The skull cap leans back, so the face stays free.
    private static void HairOf(MeshKit kit, Person who)
    {
        Color hair = who.hair;
        bool isCovered = who.headgear != Hat.None && who.headgear != Hat.Bandana && who.headgear != Hat.Headband;
        if (!isCovered)
        {
            kit.Paint(hair).Lathe(new Vector3(0f, 1.645f, -0.01f), new Vector3(-14f, 0f, 0f), new Vector3(1f, 1f, 1.12f), 8, true,
                new Vector2(0.115f, -0.05f), new Vector2(0.127f, 0.03f), new Vector2(0.105f, 0.09f), new Vector2(0.045f, 0.125f));
        }
        kit.Paint(hair * 0.93f).Brick(new Vector3(0f, 1.575f, -0.085f), new Vector3(0.215f, 0.19f, 0.09f), 0.03f, new Vector3(-6f, 0f, 0f), 1.05f);
        switch (who.cut)
        {
            case Hair.Bun:
                kit.Paint(hair * 0.9f).Lathe(new Vector3(0f, 1.7f, -0.15f), new Vector3(-50f, 0f, 0f), Vector3.one, 6, true, new Vector2(0.04f, -0.03f), new Vector2(0.085f, 0.03f), new Vector2(0.075f, 0.085f), new Vector2(0.02f, 0.12f));
                break;
            case Hair.Tail:
                kit.Paint(hair).Tube(new Vector3(0f, 1.69f, -0.13f), new Vector3(0.02f, 1.38f, -0.27f), 0.05f, 0.035f, 5, 1f, false, 0.072f);
                kit.Paint(STRAP).Brick(new Vector3(0f, 1.68f, -0.14f), new Vector3(0.075f, 0.05f, 0.06f), 0.01f);
                break;
            case Hair.Long:
                kit.Paint(hair).Box(new Vector3(0f, 1.5f, -0.12f), new Vector3(0.27f, 0.34f, 0.12f), 0.045f, new Vector3(6f, 0f, 0f), 0.86f);
                for (int side = -1; side <= 1; side += 2) kit.Paint(hair * 0.93f).Brick(new Vector3(side * 0.115f, 1.55f, -0.01f), new Vector3(0.05f, 0.24f, 0.13f), 0.02f);
                break;
            case Hair.Braid:
                for (int i = 0; i < 4; i++) kit.Paint(hair * (i % 2 == 0 ? 1f : 0.86f)).Brick(new Vector3(0.01f * i, 1.56f - i * 0.085f, -0.15f - i * 0.02f), new Vector3(0.1f - i * 0.012f, 0.1f, 0.075f), 0.025f);
                break;
            case Hair.Lob: Lob(kit, hair); break;
            case Hair.Swept:
                // Short at the sides, long and combed over on top.
                kit.Paint(hair * 1.05f).Brick(new Vector3(0.02f, 1.75f, 0.02f), new Vector3(0.2f, 0.07f, 0.24f), 0.03f, new Vector3(-7f, 8f, -7f), 0.72f, 0.8f);
                kit.Paint(hair * 0.95f).Brick(new Vector3(-0.045f, 1.765f, 0.03f), new Vector3(0.09f, 0.06f, 0.22f), 0.022f, new Vector3(-10f, 16f, 10f), 0.7f, 0.8f);
                kit.Paint(hair * 1.1f).Brick(new Vector3(0.03f, 1.745f, 0.125f), new Vector3(0.17f, 0.055f, 0.06f), 0.018f, new Vector3(-24f, 10f, -9f), 0.8f);
                kit.Paint(hair * 0.9f).Brick(new Vector3(0f, 1.52f, -0.09f), new Vector3(0.15f, 0.09f, 0.05f), 0.012f, new Vector3(-8f, 0f, 0f), 1.3f);
                break;
        }
    }

    // Layered to the shoulders with loose, pointed ends, parted at the side. The short layer lies over the long one.
    private static void Lob(MeshKit kit, Color hair)
    {
        kit.Paint(hair * 0.88f).Box(new Vector3(0f, 1.545f, -0.075f), new Vector3(0.27f, 0.27f, 0.13f), 0.04f, new Vector3(5f, 0f, 0f), 0.86f);
        float[] drops = { 0.24f, 0.29f, 0.27f, 0.31f, 0.28f, 0.3f, 0.25f };
        for (int i = 0; i < drops.Length; i++) Lock(kit, hair * (i % 2 == 0 ? 0.92f : 0.98f), -108f + i * 36f, 0.122f, 1.67f, drops[i], 0.075f, 12f);
        float[] layers = { 0.16f, 0.19f, 0.17f, 0.2f, 0.15f };
        for (int i = 0; i < layers.Length; i++) Lock(kit, hair * (i % 2 == 0 ? 1.05f : 1f), -90f + i * 45f, 0.122f, 1.72f, layers[i], 0.095f, 18f);
        // The fringe falls to one side of the part.
        kit.Paint(hair * 1.06f).Brick(new Vector3(0.045f, 1.725f, 0.1f), new Vector3(0.15f, 0.05f, 0.07f), 0.015f, new Vector3(-24f, 12f, -14f), 0.8f);
        kit.Paint(hair).Brick(new Vector3(0.108f, 1.62f, 0.095f), new Vector3(0.028f, 0.21f, 0.06f), 0.008f, new Vector3(-6f, 0f, 5f), 1.2f, 1.7f);
        kit.Paint(hair * 0.95f).Brick(new Vector3(-0.108f, 1.64f, 0.085f), new Vector3(0.028f, 0.17f, 0.05f), 0.008f, new Vector3(-6f, 0f, -5f), 1.2f, 1.7f);
    }

    // One strand, narrow at its lower end and turned outward. The angle runs around the back of the head.
    private static void Lock(MeshKit kit, Color color, float angle, float radius, float top, float length, float tip, float flick)
    {
        Quaternion turn = Quaternion.Euler(0f, 180f + angle, 0f) * Quaternion.Euler(-flick, 0f, 0f);
        Vector3 root = new Vector3(0f, top, -0.01f) + Quaternion.Euler(0f, 180f + angle, 0f) * new Vector3(0f, 0f, radius);
        kit.Paint(color).Brick(root + turn * new Vector3(0f, -length * 0.5f, 0f), new Vector3(tip, length, 0.042f), 0.014f, turn.eulerAngles, 1.35f, 1.2f);
    }

    private static void HatOf(MeshKit kit, Person who)
    {
        Color hat = who.hat;
        switch (who.headgear)
        {
            case Hat.Beanie:
                kit.Paint(hat).Lathe(new Vector3(0f, 1.65f, -0.005f), new Vector3(-10f, 0f, 0f), new Vector3(1f, 1f, 1.12f), 8, true, new Vector2(0.125f, 0f), new Vector2(0.138f, 0.05f), new Vector2(0.12f, 0.12f), new Vector2(0.06f, 0.175f), new Vector2(0.015f, 0.185f));
                kit.Paint(hat * 0.8f).Lathe(new Vector3(0f, 1.65f, -0.005f), new Vector3(-10f, 0f, 0f), new Vector3(1f, 1f, 1.12f), 8, false, new Vector2(0.146f, -0.015f), new Vector2(0.146f, 0.045f));
                break;
            case Hat.Cap:
                kit.Paint(hat).Lathe(new Vector3(0f, 1.67f, -0.01f), new Vector3(-4f, 0f, 0f), new Vector3(1f, 1f, 1.14f), 8, true, new Vector2(0.132f, 0f), new Vector2(0.134f, 0.045f), new Vector2(0.11f, 0.105f), new Vector2(0.03f, 0.13f));
                kit.Paint(hat * 0.78f).Brick(new Vector3(0f, 1.69f, 0.19f), new Vector3(0.2f, 0.022f, 0.15f), 0.008f, new Vector3(10f, 0f, 0f), 0.85f);
                kit.Paint(hat * 1.15f).Brick(new Vector3(0f, 1.8f, -0.01f), new Vector3(0.035f, 0.02f, 0.035f), 0.005f);
                break;
            case Hat.Bandana:
                kit.Paint(hat).Lathe(new Vector3(0f, 1.655f, -0.005f), new Vector3(-12f, 0f, 0f), new Vector3(1f, 1f, 1.12f), 8, false, new Vector2(0.137f, 0f), new Vector2(0.139f, 0.065f));
                for (int side = -1; side <= 1; side += 2) kit.Paint(hat * 0.88f).Brick(new Vector3(side * 0.03f, 1.55f, -0.185f), new Vector3(0.05f, 0.17f, 0.02f), 0.005f, new Vector3(-14f, 0f, side * 13f), 0.7f);
                break;
            case Hat.Scarf:
                kit.Paint(hat).Lathe(new Vector3(0f, 1.62f, -0.03f), new Vector3(-16f, 0f, 0f), new Vector3(1f, 1f, 1.12f), 8, true, new Vector2(0.12f, -0.1f), new Vector2(0.14f, 0f), new Vector2(0.134f, 0.08f), new Vector2(0.08f, 0.15f), new Vector2(0.02f, 0.165f));
                kit.Paint(hat * 0.88f).Brick(new Vector3(0f, 1.47f, -0.17f), new Vector3(0.17f, 0.16f, 0.035f), 0.01f, new Vector3(16f, 0f, 0f), 1.5f);
                break;
            case Hat.Hood:
                // Set back, so the face looks out of it, and drawn to a point behind.
                kit.Paint(hat).Lathe(new Vector3(0f, 1.6f, -0.075f), new Vector3(-10f, 0f, 0f), new Vector3(1f, 1f, 1.05f), 8, true, new Vector2(0.15f, -0.16f), new Vector2(0.182f, -0.02f), new Vector2(0.172f, 0.09f), new Vector2(0.115f, 0.185f), new Vector2(0.03f, 0.235f));
                kit.Paint(hat * 0.86f).Brick(new Vector3(0f, 1.73f, 0.07f), new Vector3(0.24f, 0.05f, 0.13f), 0.018f, new Vector3(-6f, 0f, 0f), 0.8f);
                kit.Paint(hat * 0.9f).Lathe(new Vector3(0f, 1.43f, -0.05f), default, new Vector3(1f, 1f, 0.95f), 8, false, new Vector2(0.21f, -0.03f), new Vector2(0.19f, 0.04f), new Vector2(0.13f, 0.075f));
                break;
            case Hat.Helmet:
            case Hat.Visor:
                kit.Paint(hat).Lathe(new Vector3(0f, 1.63f, -0.005f), new Vector3(4f, 0f, 0f), new Vector3(1f, 1f, 1.14f), 8, true, new Vector2(0.172f, 0f), new Vector2(0.17f, 0.07f), new Vector2(0.142f, 0.145f), new Vector2(0.08f, 0.19f), new Vector2(0.02f, 0.2f));
                kit.Paint(hat * 0.72f).Lathe(new Vector3(0f, 1.63f, -0.005f), new Vector3(4f, 0f, 0f), new Vector3(1f, 1f, 1.14f), 8, false, new Vector2(0.181f, 0.02f), new Vector2(0.181f, 0.06f));
                kit.Paint(hat * 0.9f).Brick(new Vector3(0f, 1.57f, -0.15f), new Vector3(0.25f, 0.12f, 0.06f), 0.02f, new Vector3(12f, 0f, 0f));
                if (who.headgear == Hat.Visor)
                {
                    kit.Paint(GUN * 1.3f).Brick(new Vector3(0f, 1.645f, 0.15f), new Vector3(0.24f, 0.12f, 0.08f), 0.03f, new Vector3(6f, 0f, 0f), 1.05f);
                    kit.Paint(hat * 1.08f).Brick(new Vector3(0f, 1.815f, -0.02f), new Vector3(0.05f, 0.05f, 0.27f), 0.015f);
                }
                else kit.Paint(GUN).Brick(new Vector3(0f, 1.71f, 0.175f), new Vector3(0.2f, 0.07f, 0.05f), 0.02f, new Vector3(-18f, 0f, 0f));
                break;
            case Hat.Headband:
                // Thin metal from ear to ear, just proud of the hair it holds back.
                const int PARTS = 9;
                for (int i = 0; i < PARTS; i++)
                {
                    float angle = Mathf.Lerp(-96f, 96f, i / (PARTS - 1f));
                    Quaternion turn = Quaternion.Euler(0f, 0f, -angle);
                    kit.Paint(hat * (i % 2 == 0 ? 1f : 1.2f)).Brick(new Vector3(0f, 1.655f, 0.03f) + turn * new Vector3(0f, 0.136f, 0f), new Vector3(0.054f, 0.018f, 0.032f), 0.005f, new Vector3(0f, 0f, -angle));
                }
                break;
            case Hat.HardHat:
                kit.Paint(hat).Lathe(new Vector3(0f, 1.67f, 0f), default, new Vector3(1f, 1f, 1.12f), 8, true, new Vector2(0.195f, 0f), new Vector2(0.165f, 0.02f), new Vector2(0.158f, 0.07f), new Vector2(0.115f, 0.135f), new Vector2(0.03f, 0.155f));
                kit.Paint(hat * 1.1f).Brick(new Vector3(0f, 1.8f, 0f), new Vector3(0.055f, 0.06f, 0.27f), 0.02f);
                break;
        }
    }
    #endregion

    // Gear
    #region
    /// <summary>What the player sees most of. Everything stays clear of the arms.</summary>
    public static void Carry(MeshKit kit, Pack pack, Color color, Color roll)
    {
        kit.At(Vector3.zero).Limb(0f);
        bool hasStraps = true;
        switch (pack)
        {
            case Pack.None: return;
            case Pack.School:
                kit.Paint(color).Box(new Vector3(0f, 1.27f, -0.22f), new Vector3(0.32f, 0.4f, 0.2f), 0.07f, new Vector3(6f, 0f, 0f), 0.8f, 0.8f);
                kit.Paint(color * 0.8f).Brick(new Vector3(0f, 1.18f, -0.345f), new Vector3(0.23f, 0.18f, 0.07f), 0.03f, new Vector3(6f, 0f, 0f), 0.9f);
                break;
            case Pack.Frame:
                kit.Paint(color).Box(new Vector3(0f, 1.27f, -0.24f), new Vector3(0.36f, 0.44f, 0.22f), 0.05f, new Vector3(6f, 0f, 0f), 0.88f, 0.85f);
                kit.Paint(color * 0.85f).Brick(new Vector3(0f, 1.17f, -0.37f), new Vector3(0.25f, 0.2f, 0.09f), 0.03f, new Vector3(6f, 0f, 0f));
                for (int side = -1; side <= 1; side += 2) kit.Paint(STRAP).Brick(new Vector3(side * 0.1f, 1.29f, -0.355f), new Vector3(0.035f, 0.4f, 0.03f), 0.01f, new Vector3(4f, 0f, 0f));
                kit.Paint(roll).Tube(new Vector3(-0.23f, 1.53f, -0.24f), new Vector3(0.23f, 1.53f, -0.24f), 0.09f, 0.09f, 6);
                break;
            case Pack.Duffel:
                kit.Paint(color).Tube(new Vector3(-0.23f, 1.03f, -0.2f), new Vector3(0.2f, 1.45f, -0.22f), 0.115f, 0.115f, 7, 1f, false, 0.13f);
                kit.Paint(STRAP).Bone(new Vector3(-0.08f, 1.17f, -0.2f), new Vector3(-0.04f, 1.21f, -0.2f), 0.137f, 0.137f, 7).Bone(new Vector3(0.05f, 1.29f, -0.21f), new Vector3(0.09f, 1.33f, -0.21f), 0.137f, 0.137f, 7);
                hasStraps = false;
                kit.Paint(STRAP).Brick(new Vector3(0.13f, 1.48f, 0.03f), new Vector3(0.07f, 0.05f, 0.34f), 0.015f);
                break;
            case Pack.Roll:
                kit.Paint(roll).Tube(new Vector3(-0.22f, 1.4f, -0.21f), new Vector3(0.22f, 1.4f, -0.21f), 0.105f, 0.105f, 7);
                for (int side = -1; side <= 1; side += 2) kit.Paint(STRAP).Bone(new Vector3(side * 0.12f - 0.015f, 1.4f, -0.21f), new Vector3(side * 0.12f + 0.015f, 1.4f, -0.21f), 0.112f, 0.112f, 7);
                kit.Paint(color).Brick(new Vector3(0f, 1.15f, -0.17f), new Vector3(0.27f, 0.22f, 0.13f), 0.035f, new Vector3(6f, 0f, 0f), 0.9f);
                break;
            case Pack.Satchel:
                kit.Paint(color).Box(new Vector3(-0.22f, 1f, -0.12f), new Vector3(0.14f, 0.27f, 0.32f), 0.035f, new Vector3(0f, 14f, 5f), 0.85f, 0.95f);
                kit.Paint(color * 0.82f).Brick(new Vector3(-0.235f, 1.08f, -0.12f), new Vector3(0.155f, 0.13f, 0.33f), 0.02f, new Vector3(0f, 14f, 5f), 0.85f);
                kit.Paint(STRAP).Brick(new Vector3(0.0f, 1.28f, -0.13f), new Vector3(0.06f, 0.52f, 0.025f), 0.005f, new Vector3(8f, 0f, -40f));
                hasStraps = false;
                break;
            case Pack.Hard:
                kit.Paint(color).Box(new Vector3(0f, 1.28f, -0.25f), new Vector3(0.35f, 0.42f, 0.2f), 0.035f, new Vector3(5f, 0f, 0f), 0.92f, 0.85f);
                kit.Paint(color * 0.72f).Brick(new Vector3(0f, 1.3f, -0.36f), new Vector3(0.23f, 0.28f, 0.05f), 0.015f, new Vector3(5f, 0f, 0f), 0.85f);
                kit.Paint(roll).Brick(new Vector3(0f, 1.52f, -0.25f), new Vector3(0.29f, 0.07f, 0.13f), 0.02f);
                break;
        }
        if (!hasStraps) return;
        for (int side = -1; side <= 1; side += 2) kit.Paint(STRAP).Brick(new Vector3(side * 0.13f, 1.48f, 0.03f), new Vector3(0.055f, 0.05f, 0.34f), 0.015f);
    }

    /// <summary>
    /// A little larger than life, or it would vanish at this distance. Every muzzle is at (0.08, 1.28, reach): that is where
    /// PlayerVisuals and SpecialistSquad show the flash.
    /// </summary>
    public static void Hold(MeshKit kit, Gun gun, float reach = 1.12f)
    {
        int first = kit.TriangleCount;
        kit.At(new Vector3(0.08f, 1.27f, reach - 1.12f)).Limb(0f);
        switch (gun)
        {
            case Gun.Pistol:
                // The hands close around the grip at the back. Its reach counts from there, so a longer slide only grows forward.
                kit.At(new Vector3(0.05f, 1.27f, 0f));
                kit.Paint(GUN * 1.5f).Brick(new Vector3(0f, 0.035f, (0.5f + reach) * 0.5f), new Vector3(0.05f, 0.06f, reach - 0.5f), 0.012f);
                kit.Paint(GUN).Brick(new Vector3(0f, -0.02f, 0.66f), new Vector3(0.042f, 0.045f, 0.22f), 0.01f);
                kit.Paint(GUN * 0.8f).Brick(new Vector3(0f, -0.09f, 0.55f), new Vector3(0.05f, 0.15f, 0.08f), 0.012f, new Vector3(14f, 0f, 0f));
                kit.Paint(GUN * 0.7f).Bone(new Vector3(0f, 0.04f, reach - 0.02f), new Vector3(0f, 0.04f, reach + 0.02f), 0.02f, 0.02f, 5);
                break;
            case Gun.Hunting:
                kit.Paint(WOOD).Brick(new Vector3(0f, -0.03f, 0.13f), new Vector3(0.06f, 0.13f, 0.3f), 0.02f, new Vector3(-8f, 0f, 0f), 1f, 0.9f);
                kit.Paint(WOOD * 1.1f).Brick(new Vector3(0f, -0.015f, 0.52f), new Vector3(0.07f, 0.085f, 0.5f), 0.025f);
                kit.Paint(GUN).Bone(new Vector3(0f, 0.025f, 0.32f), new Vector3(0f, 0.01f, 1.12f), 0.034f, 0.026f, 5);
                kit.Paint(GUN * 1.2f).Bone(new Vector3(0f, 0.1f, 0.3f), new Vector3(0f, 0.1f, 0.55f), 0.034f, 0.034f, 5);
                break;
            case Gun.Shotgun:
                kit.Paint(WOOD * 0.85f).Brick(new Vector3(0f, -0.03f, 0.13f), new Vector3(0.065f, 0.13f, 0.28f), 0.02f, new Vector3(-8f, 0f, 0f), 1f, 0.9f);
                kit.Paint(GUN * 1.2f).Brick(new Vector3(0f, 0f, 0.36f), new Vector3(0.075f, 0.11f, 0.24f), 0.02f);
                for (int side = -1; side <= 1; side += 2) kit.Paint(GUN).Bone(new Vector3(side * 0.027f, 0.015f, 0.44f), new Vector3(side * 0.027f, 0.01f, 1.12f), 0.032f, 0.032f, 5);
                kit.Paint(WOOD).Brick(new Vector3(0f, -0.03f, 0.66f), new Vector3(0.09f, 0.07f, 0.26f), 0.025f);
                break;
            case Gun.Rifle:
                kit.Paint(GUN).Brick(new Vector3(0f, 0f, 0.42f), new Vector3(0.07f, 0.12f, 0.42f), 0.02f);
                kit.Paint(KHAKI).Brick(new Vector3(0f, -0.01f, 0.1f), new Vector3(0.06f, 0.13f, 0.24f), 0.02f, new Vector3(-6f, 0f, 0f), 1f, 0.9f);
                kit.Paint(KHAKI).Brick(new Vector3(0f, 0f, 0.71f), new Vector3(0.075f, 0.09f, 0.22f), 0.02f);
                kit.Paint(GUN).Bone(new Vector3(0f, 0.01f, 0.8f), new Vector3(0f, 0.01f, 1.08f), 0.026f, 0.026f, 4);
                kit.Paint(GUN * 0.8f).Bone(new Vector3(0f, 0.01f, 1.03f), new Vector3(0f, 0.01f, 1.12f), 0.042f, 0.042f, 5);
                kit.Paint(GUN * 1.2f).Brick(new Vector3(0f, -0.13f, 0.44f), new Vector3(0.05f, 0.2f, 0.09f), 0.015f, new Vector3(-16f, 0f, 0f));
                kit.Paint(GUN * 1.2f).Brick(new Vector3(0f, 0.09f, 0.43f), new Vector3(0.055f, 0.06f, 0.18f), 0.015f);
                break;
            case Gun.Carbine:
                kit.Paint(GUN * 1.15f).Brick(new Vector3(0f, 0f, 0.52f), new Vector3(0.075f, 0.12f, 0.36f), 0.02f);
                kit.Paint(WOOD).Brick(new Vector3(0f, -0.02f, 0.25f), new Vector3(0.06f, 0.12f, 0.22f), 0.02f, new Vector3(-6f, 0f, 0f), 1f, 0.9f);
                kit.Paint(WOOD).Brick(new Vector3(0f, -0.01f, 0.79f), new Vector3(0.08f, 0.09f, 0.22f), 0.02f);
                kit.Paint(GUN).Bone(new Vector3(0f, 0.01f, 0.85f), new Vector3(0f, 0.01f, 1.12f), 0.034f, 0.034f, 5);
                kit.Paint(GUN * 0.9f).Brick(new Vector3(0f, -0.13f, 0.56f), new Vector3(0.05f, 0.19f, 0.08f), 0.015f, new Vector3(-10f, 0f, 0f));
                break;
        }
        kit.HeldSince(first).At(Vector3.zero);
    }
    #endregion
}
