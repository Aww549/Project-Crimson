using UnityEngine;
using static SurvivorArt;

/// <summary>
/// The three Specialist classes at their three Tiers. The class is the outline: the Sniper is a tall cloak with a rifle case
/// above the shoulder, the Engineer a square box with a mast, the Grenadier a broad block with a drum. The Tier is how much
/// is on it: bare, then vest and pack, then dark steel plates with gold.
/// </summary>
public static class SpecialistArt
{
    // The colors of their roster cards, as cloth.
    private static readonly Color PLUM = new Color(0.68f, 0.52f, 0.74f), SHIRT = new Color(0.86f, 0.79f, 0.66f), PLATE = new Color(0.4f, 0.42f, 0.46f), OLIVE = new Color(0.6f, 0.62f, 0.36f);
    private static readonly Color DARK_PLUM = new Color(0.36f, 0.28f, 0.38f), HAZARD = new Color(1f, 0.6f, 0.14f), STEEL = new Color(0.5f, 0.55f, 0.6f), DARK_OLIVE = new Color(0.36f, 0.37f, 0.25f);

    // Where all three hold their weapon. SpecialistSquad shows the flash here.
    private const float REACH = 0.88f;

    /// <summary>
    /// On the road with weapon and headgear, seated with the weapon put down beside them, or standing without headgear for a
    /// picture.
    /// </summary>
    public enum Pose { Road, Seated, Portrait }

    /// <summary>A body without its head. PeopleArt has the heads, and the material gives it its skin.</summary>
    public static MeshKit Build(SpecialistClass kind, int tier, bool isFemale, Pose pose = Pose.Road)
    {
        bool isSeated = pose == Pose.Seated;
        var kit = new MeshKit(300 + (int)kind * 20 + tier * 2 + (isFemale ? 1 : 0));
        switch (kind)
        {
            case SpecialistClass.Sniper: Sniper(kit, tier, isFemale, pose); break;
            case SpecialistClass.Engineer: Engineer(kit, tier, isFemale, pose); break;
            default: Grenadier(kit, tier, isFemale, pose); break;
        }
        if (!isSeated) return kit;

        kit.Sit();
        int first = kit.TriangleCount;
        if (kind == SpecialistClass.Sniper) LongRifle(kit, tier);
        else if (kind == SpecialistClass.Engineer) Hold(kit, Gun.Carbine, REACH);
        else DrumLauncher(kit, tier);
        // Muzzle up, its butt on the ground.
        Matrix4x4 lean = Matrix4x4.TRS(new Vector3(kind == SpecialistClass.Grenadier ? 0.5f : 0.4f, kind == SpecialistClass.Sniper ? 0.2f : 0f, 0.08f), Quaternion.Euler(-6f, 0f, -7f) * Quaternion.Euler(-90f, 0f, 0f), Vector3.one);
        return kit.MoveSince(first, lean * Matrix4x4.Translate(new Vector3(-0.08f, -1.28f, 0f))).PutDown();
    }

    // Around the fire: on the knees, held out to the warmth, or folded.
    private static void RestingArms(MeshKit kit, Person who, float sleeve, Color gloves, SpecialistClass kind)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 elbow = new Vector3(side * 0.33f * who.Wide, 1.12f, 0.12f), hand = new Vector3(side * 0.14f, 0.99f, 0.36f);
            if (kind == SpecialistClass.Engineer) (elbow, hand) = (new Vector3(side * 0.3f * who.Wide, 1.12f, 0.2f), new Vector3(side * 0.11f, 1.14f, 0.5f));
            if (kind == SpecialistClass.Grenadier) (elbow, hand) = (new Vector3(side * 0.28f * who.Wide, 1.05f, 0.26f), new Vector3(side * 0.05f, 1.04f, 0.52f));
            Arm(kit, who, side, elbow, hand, sleeve, gloves);
        }
    }

    // Sniper
    #region
    private static void Sniper(MeshKit kit, int tier, bool isFemale, Pose pose)
    {
        bool isSeated = pose == Pose.Seated, isOnDuty = pose == Pose.Road;
        var who = new Person { isFemale = isFemale, hasTintedSkin = true, skin = isFemale ? FAIR : BROWN, hair = isFemale ? BLOND_HAIR : BLACK_HAIR, headgear = Hat.Hood, hat = PLUM, top = DARK_PLUM * 1.2f, legs = DARK_PLUM, bulk = 0.92f };
        Legs(kit, who, tier >= 2, DARK_PLUM * 1.5f);
        Torso(kit, who);
        if (tier >= 2) Vest(kit, who, DARK_PLUM * 1.7f, STRAP * 1.3f);
        if (isOnDuty) Headgear(kit, who);
        else
        {
            // The hood lies on the shoulders.
            kit.At(Vector3.zero).Limb(0f).Paint(PLUM * 0.9f).Lathe(new Vector3(0f, 1.44f, -0.03f), new Vector3(-12f, 0f, 0f), new Vector3(1f, 1f, 1.05f), 9, false, new Vector2(0.2f, -0.05f), new Vector2(0.19f, 0.035f), new Vector2(0.125f, 0.065f), new Vector2(0.1f, 0.01f));
            kit.Paint(PLUM * 0.8f).Brick(new Vector3(0f, 1.43f, -0.2f), new Vector3(0.22f, 0.13f, 0.1f), 0.035f, new Vector3(24f, 0f, 0f), 0.75f);
        }

        // The cloak gets longer with every Tier.
        float hem = tier == 1 ? 0.98f : tier == 2 ? 0.72f : 0.5f;
        kit.At(Vector3.zero).Limb(0f).Paint(PLUM * 0.92f).Lathe(new Vector3(0f, 0f, -0.07f), default, new Vector3(1f, 1f, 0.82f), 9, false,
            new Vector2(tier == 1 ? 0.33f : 0.36f, hem), new Vector2(0.33f, Mathf.Lerp(hem, 1.4f, 0.5f)), new Vector2(0.29f, 1.38f), new Vector2(0.17f, 1.5f));
        kit.Paint(PLUM * 0.74f).Tatters(new Vector3(0f, hem + 0.01f, -0.07f), tier == 1 ? 0.33f : 0.36f, tier == 1 ? 0.27f : 0.3f, 0.2f, 11, 1.06f, 0.08f);

        if (tier >= 2)
        {
            // A rifle case across the back, well above the head.
            kit.At(new Vector3(0.05f, 1.36f, -0.4f), new Vector3(4f, 0f, -24f));
            kit.Paint(GUN * 1.5f).Box(new Vector3(0f, -0.2f, 0f), new Vector3(0.21f, 0.86f, 0.11f), 0.03f, default, 0.8f);
            kit.Paint(GUN * 1.35f).Box(new Vector3(0f, 0.42f, 0f), new Vector3(0.13f, 0.44f, 0.095f), 0.03f, default, 0.85f);
            for (int i = -1; i <= 1; i += 2) kit.Paint(tier == 3 ? GOLD : CANVAS).Brick(new Vector3(0f, i * 0.3f - 0.12f, 0f), new Vector3(i < 0 ? 0.225f : 0.2f, 0.06f, 0.13f), 0.01f);
            kit.At(Vector3.zero);
            kit.Paint(CANVAS * 0.8f).Brick(new Vector3(-0.17f, 1.08f, -0.38f), new Vector3(0.19f, 0.22f, 0.13f), 0.035f);
        }
        if (tier == 3)
        {
            Shoulders(kit, who, PLATE, 1.2f, GOLD);
            if (isOnDuty) kit.Paint(GOLD).Lathe(new Vector3(0f, 1.6f, -0.005f), new Vector3(-10f, 0f, 0f), new Vector3(1f, 1f, 1.05f), 8, false, new Vector2(0.187f, -0.012f), new Vector2(0.187f, 0.022f)); // Around the hood.
        }
        if (isSeated)
        {
            RestingArms(kit, who, 1f, STRAP * 1.2f, SpecialistClass.Sniper);
            return;
        }
        Arms(kit, who, 1f, STRAP * 1.2f);
        LongRifle(kit, tier);
    }

    // The butt sits well behind the shoulder, so the muzzle stays clear of the leader in front.
    private static void LongRifle(MeshKit kit, int tier)
    {
        int first = kit.TriangleCount;
        kit.At(new Vector3(0.08f, 1.28f, 0f));
        Color body = tier == 3 ? WOOD * 0.72f : tier == 2 ? DARK_PLUM * 1.5f : WOOD;
        kit.Paint(body).Brick(new Vector3(0f, -0.03f, -0.02f), new Vector3(0.07f, 0.15f, 0.34f), 0.02f, new Vector3(-6f, 0f, 0f), 1f, 0.9f).Brick(new Vector3(0f, 0f, 0.34f), new Vector3(0.08f, 0.12f, 0.46f), 0.02f);
        kit.Paint(GUN).Bone(new Vector3(0f, 0.01f, 0.5f), new Vector3(0f, 0.01f, REACH), 0.036f, 0.03f, 5);
        kit.Paint(tier == 3 ? GOLD : GUN * 0.8f).Bone(new Vector3(0f, 0.01f, REACH - 0.12f), new Vector3(0f, 0.01f, REACH), 0.055f, 0.055f, 6);
        float scope = 0.036f + tier * 0.012f;
        kit.Paint(GUN * 1.3f).Tube(new Vector3(0f, 0.14f, 0.1f), new Vector3(0f, 0.14f, 0.36f + tier * 0.05f), scope, scope * 1.25f, 6);
        if (tier >= 2) for (int side = -1; side <= 1; side += 2) kit.Paint(GUN).Bone(new Vector3(side * 0.02f, -0.02f, 0.72f), new Vector3(side * 0.13f, -0.2f, 0.68f), 0.018f, 0.014f, 4);
        kit.HeldSince(first).At(Vector3.zero);
    }
    #endregion

    // Engineer
    #region
    private static void Engineer(MeshKit kit, int tier, bool isFemale, Pose pose)
    {
        bool isSeated = pose == Pose.Seated, isOnDuty = pose == Pose.Road;
        var who = new Person { isFemale = isFemale, hasTintedSkin = true, skin = isFemale ? TAN : FAIR, hair = isFemale ? BLACK_HAIR : RED_HAIR, cut = isFemale ? Hair.Tail : Hair.Short, headgear = Hat.HardHat, hat = tier == 3 ? HAZARD * 1.02f : HAZARD, top = SHIRT * 0.96f, legs = new Color(0.38f, 0.46f, 0.56f), bulk = 1.04f };
        Legs(kit, who, true, tier == 1 ? STRAP * 1.3f : STEEL);
        Torso(kit, who);
        // Work braces at Tier 1, a hazard vest from Tier 2.
        if (tier == 1) for (int side = -1; side <= 1; side += 2) kit.Paint(HAZARD).Brick(new Vector3(side * 0.12f, 1.48f, 0.03f), new Vector3(0.06f, 0.05f, 0.33f), 0.012f).Brick(new Vector3(side * 0.12f, 1.27f, 0.19f), new Vector3(0.055f, 0.4f, 0.025f), 0.005f, new Vector3(8f, 0f, 0f));
        else Vest(kit, who, HAZARD, STRAP * 1.3f);
        if (isOnDuty) Headgear(kit, who);

        // The box: square, hard edged and wider at each Tier.
        float wide = 0.4f + tier * 0.05f, high = 0.4f + tier * 0.045f, deep = 0.23f + tier * 0.02f, back = -0.15f - deep * 0.5f;
        kit.At(new Vector3(0f, 1.27f, back), new Vector3(3f, 0f, 0f)).Limb(0f);
        kit.Paint(tier == 1 ? STEEL : tier == 2 ? new Color(0.62f, 0.4f, 0.24f) : PLATE * 1.15f).Box(Vector3.zero, new Vector3(wide, high, deep), 0.025f);
        kit.Paint(tier == 1 ? STEEL * 0.7f : STEEL * 0.8f).Brick(new Vector3(0f, -0.02f, -deep * 0.5f - 0.01f), new Vector3(wide * 0.7f, high * 0.6f, 0.05f), 0.01f);
        for (int i = -1; i <= 1; i++) kit.Paint(GUN).Slab(new Vector3(0f, i * 0.07f - 0.02f, -deep * 0.5f - 0.04f), new Vector3(wide * 0.55f, 0.03f, 0.012f));
        for (int side = -1; side <= 1; side += 2) kit.Paint(HAZARD).Brick(new Vector3(side * (wide * 0.5f - 0.03f), high * 0.5f, 0f), new Vector3(0.06f, 0.035f, deep + 0.02f), 0.008f);
        Mast(kit, tier, wide, high);

        if (tier == 3)
        {
            Shoulders(kit, who, PLATE, 1.2f, GOLD);
            kit.At(Vector3.zero).Paint(PLATE * 1.1f).Brick(new Vector3(0f, 1.34f, 0.235f), new Vector3(0.32f, 0.22f, 0.06f), 0.02f, new Vector3(8f, 0f, 0f), 1.1f);
            if (isOnDuty) kit.Paint(GOLD).Lathe(new Vector3(0f, 1.675f, 0.07f), default, new Vector3(1f, 1f, 1.12f), 8, false, new Vector2(0.173f, 0.02f), new Vector2(0.168f, 0.05f));
        }
        if (isSeated) RestingArms(kit, who, 0.6f, HAZARD * 0.85f, SpecialistClass.Engineer);
        else Arms(kit, who, 0.6f, HAZARD * 0.85f);
        // A tool belt.
        kit.At(Vector3.zero).Paint(STRAP * 1.2f).Brick(new Vector3(0.21f, 0.98f, -0.02f), new Vector3(0.1f, 0.17f, 0.17f), 0.02f).Brick(new Vector3(-0.21f, 0.98f, -0.02f), new Vector3(0.1f, 0.17f, 0.17f), 0.02f);
        if (isSeated) return;
        Hold(kit, Gun.Carbine, REACH);
        int sight = kit.TriangleCount;
        if (tier >= 2) kit.At(new Vector3(0.08f, 1.27f, 0f)).Paint(HAZARD).Brick(new Vector3(0f, 0.09f, 0.38f), new Vector3(0.09f, 0.08f, 0.2f), 0.015f).At(Vector3.zero);
        kit.HeldSince(sight);
    }

    // A whip aerial, then a dish, then a sentry's sensor head between two panels.
    private static void Mast(MeshKit kit, int tier, float wide, float high)
    {
        float foot = high * 0.5f, x = tier == 3 ? 0f : wide * 0.5f + (tier == 2 ? 0.03f : -0.08f), // The dish stays clear of the head.
             top = foot + 0.42f + tier * 0.1f;
        kit.Paint(GUN * 1.4f).Brick(new Vector3(x, foot + 0.03f, 0f), new Vector3(0.1f, 0.07f, 0.1f), 0.015f);
        kit.Paint(STEEL).Bone(new Vector3(x, foot, 0f), new Vector3(x, top, 0f), 0.028f, tier == 1 ? 0.014f : 0.022f, 5);
        if (tier == 1)
        {
            kit.Paint(HAZARD).Brick(new Vector3(x, top, 0f), new Vector3(0.07f, 0.09f, 0.07f), 0.015f);
            return;
        }
        if (tier == 2)
        {
            kit.Paint(STEEL * 1.25f).Lathe(new Vector3(x, top, 0.02f), new Vector3(62f, 0f, 0f), Vector3.one, 8, false, new Vector2(0.03f, -0.05f), new Vector2(0.16f, 0.02f), new Vector2(0.17f, 0.04f), new Vector2(0.02f, 0f));
            kit.Paint(HAZARD).Brick(new Vector3(x, top + 0.02f, 0.1f), new Vector3(0.05f, 0.05f, 0.09f), 0.01f);
            return;
        }
        kit.Paint(HAZARD).Box(new Vector3(0f, top, 0f), new Vector3(0.2f, 0.15f, 0.2f), 0.03f);
        kit.Paint(GUN).Brick(new Vector3(0f, top, 0.1f), new Vector3(0.14f, 0.08f, 0.05f), 0.015f);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(STEEL * 0.55f).Box(new Vector3(side * 0.27f, top - 0.03f, 0f), new Vector3(0.27f, 0.025f, 0.26f), 0.008f, new Vector3(-16f, 0f, side * -14f));
            kit.Paint(GOLD).Brick(new Vector3(side * 0.4f, top - 0.06f, 0f), new Vector3(0.03f, 0.04f, 0.28f), 0.008f, new Vector3(-16f, 0f, side * -14f));
        }
    }
    #endregion

    // Grenadier
    #region
    private static void Grenadier(MeshKit kit, int tier, bool isFemale, Pose pose)
    {
        bool isSeated = pose == Pose.Seated, isOnDuty = pose == Pose.Road;
        var who = new Person { isFemale = isFemale, hasTintedSkin = true, skin = isFemale ? BROWN : TAN, hair = isFemale ? RED_HAIR : BLACK_HAIR, cut = !isFemale ? Hair.None : tier == 3 ? Hair.Braid : Hair.Bun, headgear = tier == 3 ? Hat.Helmet : Hat.Bandana, hat = tier == 3 ? OLIVE : HAZARD * 0.95f, top = tier == 1 ? SHIRT * 0.95f : OLIVE, legs = DARK_OLIVE * 1.15f, bulk = isFemale ? 1.38f : 1.32f };
        Legs(kit, who, tier >= 2, DARK_OLIVE * 1.6f);
        Torso(kit, who);
        if (tier >= 2) Vest(kit, who, DARK_OLIVE * 1.35f, STRAP * 1.4f);
        if (isOnDuty) Headgear(kit, who);

        // A belt of shells across the back, the one thing on it at Tier 1.
        kit.At(new Vector3(0f, 1.27f, tier == 1 ? -0.135f : -0.16f), new Vector3(8f, 0f, 38f)).Limb(0f).Paint(STRAP).Brick(Vector3.zero, new Vector3(0.1f, 0.62f, 0.03f), 0.008f);
        for (int i = -2; i <= 2; i++) kit.Paint(HAZARD).Brick(new Vector3(0f, i * 0.115f, -0.03f), new Vector3(0.13f, 0.065f, 0.06f), 0.018f);
        kit.At(Vector3.zero);

        if (tier >= 2)
        {
            // A crate of shells, their tips showing.
            float wide = tier == 3 ? 0.56f : 0.46f;
            kit.Paint(DARK_OLIVE * 1.2f).Box(new Vector3(0f, 1.2f, -0.31f), new Vector3(wide, 0.36f, 0.22f), 0.035f, new Vector3(4f, 0f, 0f));
            int shells = tier == 3 ? 4 : 3;
            for (int i = 0; i < shells; i++)
            {
                float x = (i - (shells - 1) * 0.5f) * 0.128f;
                kit.Paint(tier == 3 ? GOLD : HAZARD).Lathe(new Vector3(x, 1.36f, -0.31f), default, Vector3.one, 6, false, new Vector2(0.055f, 0f), new Vector2(0.055f, 0.1f), new Vector2(0.02f, 0.17f));
            }
        }
        if (tier == 3)
        {
            // The high collar of a bomb suit, folded down when off duty.
            float high = isOnDuty ? 0.13f : 0.02f;
            kit.Paint(OLIVE * 0.85f).Lathe(new Vector3(0f, 1.45f, 0.04f), default, new Vector3(1.15f, 1f, 1f), 9, false, new Vector2(0.25f, -0.05f), new Vector2(0.24f, high), new Vector2(0.19f, high + 0.01f), new Vector2(0.17f, high - 0.1f));
            kit.Paint(OLIVE).Brick(new Vector3(0f, 1.3f, 0.235f), new Vector3(0.44f, 0.3f, 0.09f), 0.03f, new Vector3(8f, 0f, 0f), 1.1f);
            kit.Paint(GOLD).Brick(new Vector3(0f, 1.41f, 0.28f), new Vector3(0.28f, 0.04f, 0.03f), 0.008f, new Vector3(8f, 0f, 0f));
        }
        Shoulders(kit, who, tier == 1 ? DARK_OLIVE * 1.5f : OLIVE, tier == 1 ? 1f : tier == 2 ? 1.25f : 1.5f, tier == 3 ? GOLD : default);
        if (isSeated)
        {
            RestingArms(kit, who, tier == 1 ? 0f : 1f, STRAP * 1.3f, SpecialistClass.Grenadier);
            return;
        }
        Arms(kit, who, tier == 1 ? 0f : 1f, STRAP * 1.3f);
        DrumLauncher(kit, tier);
    }

    private static void DrumLauncher(MeshKit kit, int tier)
    {
        int first = kit.TriangleCount;
        kit.At(new Vector3(0.08f, 1.27f, 0f)).Limb(0f);
        kit.Paint(tier == 1 ? WOOD : DARK_OLIVE * 1.4f).Brick(new Vector3(0f, -0.02f, 0.13f), new Vector3(0.08f, 0.15f, 0.26f), 0.025f, new Vector3(-6f, 0f, 0f));
        float drum = 0.125f + tier * 0.012f;
        kit.Paint(GUN * 1.5f).Tube(new Vector3(0f, 0f, 0.3f), new Vector3(0f, 0f, 0.52f), drum, drum, 8);
        for (int i = 0; i < 6; i++)
        {
            float angle = i * Mathf.PI / 3f;
            kit.Paint(HAZARD).Bone(new Vector3(Mathf.Cos(angle) * drum * 0.62f, Mathf.Sin(angle) * drum * 0.62f, 0.5f), new Vector3(Mathf.Cos(angle) * drum * 0.62f, Mathf.Sin(angle) * drum * 0.62f, 0.565f), 0.028f, 0.02f, 4);
        }
        kit.Paint(GUN).Bone(new Vector3(0f, 0.02f, 0.5f), new Vector3(0f, 0.01f, REACH), 0.062f, 0.07f, 7);
        kit.Paint(tier == 3 ? GOLD : GUN * 0.75f).Bone(new Vector3(0f, 0.01f, REACH - 0.09f), new Vector3(0f, 0.01f, REACH), 0.088f, 0.088f, 7);
        kit.Paint(Color.black).Panel(new Vector3(0f, 0.01f, REACH + 0.003f), Vector3.forward, 0.09f, 0.09f);
        kit.HeldSince(first).At(Vector3.zero);
    }
    #endregion
}
