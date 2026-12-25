using UnityEngine;

/// <summary>What each boss has made of the ones it commands: their skin, their clothes and what has grown into them.</summary>
public static partial class ZombieArt
{
    // Dull and burnt, so it never reads as the lane that is about to be hit.
    private static readonly Color EMBER = new Color(0.8f, 0.3f, 0.07f), CHAR = new Color(0.08f, 0.07f, 0.07f), TAR = new Color(0.045f, 0.04f, 0.045f);
    private static readonly Color HAZARD = new Color(0.47f, 0.24f, 0.1f), REFLECTOR = new Color(0.6f, 0.6f, 0.52f), HELMET = new Color(0.45f, 0.35f, 0.13f), CONCRETE = new Color(0.47f, 0.46f, 0.44f), WOOD = new Color(0.4f, 0.29f, 0.19f);
    private static readonly Color SWOLLEN = new Color(0.33f, 0.18f, 0.32f), NAVY = new Color(0.14f, 0.18f, 0.28f), ARMOR = new Color(0.135f, 0.16f, 0.215f), VISOR = new Color(0.27f, 0.36f, 0.42f), RAW = new Color(0.36f, 0.06f, 0.075f);

    private static Color flesh, bruised, rotten, bone, eyes, rags, trousers, inside;
    private static float insideGlow;
    private static bool isBlind;

    /// <summary>Everything built after this belongs to that horde.</summary>
    private static void Take(Horde horde)
    {
        flesh = new Color(0.6f, 0.555f, 0.53f);
        bruised = new Color(0.4f, 0.35f, 0.39f);
        rotten = new Color(0.2f, 0.14f, 0.15f);
        bone = new Color(0.93f, 0.86f, 0.7f);
        eyes = new Color(1f, 0.8f, 0.5f);
        rags = new Color(0.5f, 0.54f, 0.53f);
        trousers = new Color(0.22f, 0.22f, 0.27f);
        inside = WET;
        insideGlow = 0f;
        isBlind = horde == Horde.Siren;
        switch (horde)
        {
            case Horde.Tanker:
                flesh = new Color(0.43f, 0.4f, 0.385f);
                bruised = new Color(0.23f, 0.2f, 0.195f);
                rotten = new Color(0.11f, 0.09f, 0.09f);
                bone = new Color(0.78f, 0.68f, 0.53f);
                eyes = new Color(1f, 0.55f, 0.18f);
                rags = trousers = new Color(0.17f, 0.15f, 0.15f);
                inside = EMBER;
                insideGlow = 0.35f;
                break;
            case Horde.Foreman:
                flesh = new Color(0.54f, 0.525f, 0.495f);
                bruised = new Color(0.37f, 0.35f, 0.34f);
                rags = trousers = new Color(0.27f, 0.29f, 0.33f);
                break;
            case Horde.Siren:
                flesh = new Color(0.58f, 0.62f, 0.67f);
                bruised = new Color(0.31f, 0.25f, 0.36f);
                rotten = new Color(0.2f, 0.14f, 0.24f);
                rags = new Color(0.38f, 0.42f, 0.47f);
                trousers = new Color(0.24f, 0.25f, 0.32f);
                break;
            case Horde.Wardens:
                flesh = new Color(0.55f, 0.555f, 0.565f);
                bruised = new Color(0.34f, 0.34f, 0.42f);
                rags = trousers = NAVY;
                break;
            case Horde.PatientZero:
                flesh = new Color(0.69f, 0.655f, 0.645f);
                bruised = new Color(0.4f, 0.24f, 0.25f);
                rotten = new Color(0.27f, 0.07f, 0.085f);
                rags = new Color(0.52f, 0.57f, 0.56f);
                trousers = rags * 0.75f;
                break;
        }
    }

    // Same four bodies in every horde: only what they wore is different.
    private static Wretch Someone(Horde horde, int look)
    {
        Wretch who = Traveler(look);
        switch (horde)
        {
            case Horde.Tanker:
                who.cloth = new Color(0.2f, 0.16f, 0.14f) * (1f + look % 2 * 0.25f);
                who.legs = new Color(0.16f, 0.15f, 0.16f);
                who.hasLongHair = false;
                break;
            case Horde.Foreman:
                who.cloth = HAZARD;
                who.legs = look % 2 == 0 ? new Color(0.24f, 0.28f, 0.36f) : new Color(0.36f, 0.31f, 0.24f);
                who.hasSkirt = false;
                break;
            case Horde.Siren:
                who.cloth = new[] { new Color(0.36f, 0.4f, 0.46f), new Color(0.44f, 0.46f, 0.5f), new Color(0.27f, 0.32f, 0.38f), new Color(0.35f, 0.3f, 0.4f) }[look];
                who.legs = new Color(0.22f, 0.24f, 0.31f);
                break;
            case Horde.Wardens:
                who.cloth = NAVY;
                who.legs = NAVY * 0.75f;
                who.hasSkirt = who.hasLongHair = false;
                who.hasShirt = look != 0;
                break;
            case Horde.PatientZero:
                // The gown is all they had.
                who.cloth = rags * (0.92f + look * 0.05f);
                who.hasSkirt = true;
                who.hasLongHair = look == 3;
                break;
        }
        return who;
    }

    private static Wretch Traveler(int look)
    {
        switch (look)
        {
            case 0: return new Wretch { cloth = new Color(0.36f, 0.24f, 0.2f), legs = new Color(0.27f, 0.28f, 0.34f), hasOpenChest = true };
            case 1: return new Wretch { isFemale = true, cloth = new Color(0.55f, 0.5f, 0.43f), legs = Color.black, hasLongHair = true, hasSkirt = true, hasShirt = true, side = -1, tilt = 20f };
            case 2: return new Wretch { cloth = new Color(0.3f, 0.35f, 0.42f), legs = new Color(0.33f, 0.28f, 0.23f), hasShirt = true, side = -1, tilt = 6f };
            default: return new Wretch { isFemale = true, cloth = new Color(0.45f, 0.17f, 0.17f), legs = new Color(0.24f, 0.24f, 0.28f), hasLongHair = true, hasOpenChest = true, tilt = 16f };
        }
    }

    // Where things are, so a mark moves with what it has grown into
    #region
    private static (Vector3 shoulder, Vector3 elbow, Vector3 wrist) FarArm(int s, float w) => (new Vector3(s * 0.235f * w, 1.44f, 0.08f), new Vector3(s * 0.4f, 1.04f, 0f), new Vector3(s * 0.36f, 0.62f, 0.2f));

    private static (Vector3 shoulder, Vector3 elbow, Vector3 wrist) NearArm(int s, float w) => (new Vector3(-s * 0.235f * w, 1.5f, 0.08f), new Vector3(-s * 0.42f, 1.22f, 0.1f), new Vector3(-s * 0.3f, 1.2f, 0.45f));

    private static MeshKit OnFarArm(MeshKit kit, int s, bool isForearm)
    {
        (Vector3 shoulder, Vector3 elbow, _) = FarArm(s, 1f);
        kit.At(Vector3.zero).Limb(-s * 0.55f, shoulder.y, shoulder.z).Habit(0.4f, 1.15f, 0f, 0.05f);
        return isForearm ? kit.Joint(0.55f, elbow.y, elbow.z) : kit;
    }

    private static MeshKit OnNearArm(MeshKit kit, int s, bool isForearm)
    {
        (Vector3 shoulder, Vector3 elbow, _) = NearArm(s, 1f);
        kit.At(Vector3.zero).Limb(s * 0.35f, shoulder.y, shoulder.z).Habit(1.9f, 0.55f, 0f, 0.09f);
        return isForearm ? kit.Joint(0.55f, elbow.y, elbow.z) : kit;
    }

    // The Siren's ones listen: their heads hang back and their throats are bare.
    private static Vector3 Head(int s) => isBlind ? new Vector3(s * 0.04f, 1.68f, 0.36f) : new Vector3(s * 0.04f, 1.56f, 0.42f);

    private static MeshKit OnHead(MeshKit kit, int s, float tilt) => kit.Limb(0.16f, 1.53f, 0.2f).Habit(0.8f, 0.1f, 0.22f, 0.1f).At(Head(s), new Vector3(isBlind ? -38f : -10f, -s * 6f, s * tilt));

    private static MeshKit OnRunnerHead(MeshKit kit, int s) => kit.Limb(0.3f, 0.96f, 0.38f).Habit(0.9f, 0.18f, 0.34f, 0.16f).At(new Vector3(0f, 1.2f, 0.8f), new Vector3(isBlind ? -34f : -12f, 0f, s * 14f));

    private static MeshKit OnHeavyHead(MeshKit kit) => kit.Limb(0.12f, 1.5f, 0.3f).Habit(0.6f, 0.12f, 0.16f, 0.05f).At(new Vector3(0f, 1.58f, 0.58f), new Vector3(isBlind ? -30f : -8f, 0f, -5f));

    private static MeshKit OnHeavyArm(MeshKit kit, int side) => kit.At(Vector3.zero).Limb(-side * 0.55f, 1.46f, 0.1f).Habit(0f, 0.5f).Joint(0.3f, 0.86f, 0.1f);

    private static MeshKit OnSpitterHead(MeshKit kit) => kit.Limb(0.32f, 1.62f, 0f).Habit(0f, -0.25f, 0.24f, 0.2f).At(new Vector3(0f, 2.02f, 0.13f), new Vector3(-14f, 0f, 9f));

    private static MeshKit OnBody(MeshKit kit) => kit.At(Vector3.zero).Limb(0f);

    // On the skin of a Shambler's trunk. Angle 0 is the middle of the chest, 180 the spine.
    private static Vector3 OnTrunk(float angle, float y, float w, float reach = 1f)
    {
        float[] heights = { 1.06f, 1.17f, 1.3f, 1.45f }, depths = { -0.03f, 0.006f, 0.05f, 0.1f }, wides = { 0.1f, 0.145f, 0.2f, 0.215f }, deeps = { 0.08f, 0.115f, 0.155f, 0.15f };
        int at = y < heights[1] ? 0 : y < heights[2] ? 1 : 2;
        float share = Mathf.InverseLerp(heights[at], heights[at + 1], y), turn = angle * Mathf.Deg2Rad;
        return new Vector3(Mathf.Sin(turn) * Mathf.Lerp(wides[at], wides[at + 1], share) * w * reach, y, Mathf.Lerp(depths[at], depths[at + 1], share) + Mathf.Cos(turn) * Mathf.Lerp(deeps[at], deeps[at + 1], share) * reach);
    }
    #endregion

    // Parts that several hordes share
    #region
    /// <summary>A thin line along the skin: a crack that still burns, or a swollen vein.</summary>
    private static void Line(MeshKit kit, Color color, float glow, float thick, params Vector3[] path)
    {
        for (int i = 0; i < path.Length - 1; i++) kit.Paint(color * (i % 2 == 0 ? 1f : 0.8f), glow * (i % 2 == 0 ? 1f : 0.6f)).Bone(path[i], path[i + 1], thick * (i % 2 == 0 ? 0.7f : 1.1f), thick * (i % 2 == 0 ? 1.1f : 0.6f), 3);
    }

    private static void Cracks(MeshKit kit, params Vector3[] path) => Line(kit, EMBER, 0.6f, 0.014f, path);

    /// <summary>A shell over the skull, in the group of the head, with one side broken away.</summary>
    private static void Shell(MeshKit kit, Color color, int broken, bool hasBrim)
    {
        kit.Paint(color).Lathe(new Vector3(0f, 0.03f, -0.03f), new Vector3(-10f, 0f, broken * -7f), new Vector3(0.95f, 1f, 1.25f), 8, false, new Vector2(0.15f, 0.01f), new Vector2(0.153f, 0.05f), new Vector2(0.125f, 0.125f), new Vector2(0.05f, 0.165f));
        if (hasBrim)
        {
            kit.Paint(color * 0.8f).Lathe(new Vector3(0f, 0.04f, -0.02f), new Vector3(-10f, 0f, broken * -7f), new Vector3(0.95f, 1f, 1.25f), 8, false, new Vector2(0.15f, 0f), new Vector2(0.192f, 0.005f), new Vector2(0.15f, 0.028f));
            for (int i = -1; i <= 1; i++) kit.Paint(color * 0.72f).Brick(new Vector3(i * 0.052f, 0.186f - Mathf.Abs(i) * 0.02f, -0.035f), new Vector3(0.02f, 0.024f, 0.24f), 0.004f, new Vector3(-6f, 0f, i * -24f + broken * -7f));
            // Years of dirt, and what ran down from the hole.
            kit.Splash(kit.ToWorld(new Vector3(-broken * 0.08f, 0.13f, -0.12f)), 0.12f, new Color(0.2f, 0.17f, 0.14f), 0.75f).Splash(kit.ToWorld(new Vector3(broken * 0.1f, 0.1f, 0.1f)), 0.09f, DRY, 0.85f);
        }
        // Caved in, with the skull showing.
        kit.Paint(DRY * 0.7f).Brick(new Vector3(broken * 0.095f, 0.125f, 0.03f), new Vector3(0.1f, 0.05f, 0.13f), 0.01f, new Vector3(0f, 12f, broken * -44f), 0.6f, 0.6f);
        for (int i = 0; i < 3; i++) Spike(kit.Paint(color * (0.7f + i * 0.12f)), new Vector3(broken * (0.075f + i * 0.02f), 0.13f - i * 0.02f, 0.1f - i * 0.07f), new Vector3(broken * (0.13f + i * 0.02f), 0.2f - i * 0.015f, 0.13f - i * 0.09f), 0.028f, 3);
    }

    // A steel bar right through the body.
    private static void Rebar(MeshKit kit, Vector3 from, Vector3 to, float thick = 0.017f)
    {
        kit.Paint(RUST).Bone(from, Vector3.Lerp(from, to, 0.6f), thick, thick, 4);
        kit.Paint(RUST * 0.75f).Bone(Vector3.Lerp(from, to, 0.6f), to, thick, thick * 0.8f, 4);
    }

    private static void SawBlade(MeshKit kit, Vector3 at, Vector3 angles, float radius)
    {
        kit.Paint(STEEL * 1.2f).Lathe(at, angles, Vector3.one, 10, false, new Vector2(radius * 0.94f, -0.008f), new Vector2(radius, 0f), new Vector2(radius * 0.94f, 0.008f));
        kit.Paint(RUST).Lathe(at, angles, Vector3.one, 6, false, new Vector2(radius * 0.32f, -0.02f), new Vector2(radius * 0.32f, 0.02f));
        Quaternion turn = Quaternion.Euler(angles);
        for (int i = 0; i < 7; i++)
        {
            float a = i * 2f * Mathf.PI / 7f;
            Vector3 out1 = turn * new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), out2 = turn * new Vector3(Mathf.Cos(a + 0.35f), 0f, Mathf.Sin(a + 0.35f));
            Spike(kit.Paint(i % 3 == 0 ? BLOOD : STEEL), at + out1 * radius * 0.88f, at + out2 * radius * 1.14f, radius * 0.13f, 3);
        }
    }

    /// <summary>A swollen throat that has split open. Out is where it bulges.</summary>
    private static void Throat(MeshKit kit, Vector3 at, float radius, Vector3 outward)
    {
        outward.Normalize();
        Quaternion turn = Quaternion.LookRotation(outward);
        Vector3 angles = (turn * Quaternion.Euler(90f, 0f, 0f)).eulerAngles;
        kit.Paint(SWOLLEN).Lathe(at, angles, new Vector3(0.9f, 1f, 1.15f), 8, false, new Vector2(radius * 0.7f, -radius * 0.7f), new Vector2(radius, 0f), new Vector2(radius * 0.86f, radius * 0.5f), new Vector2(radius * 0.4f, radius * 0.88f));
        Vector3 up = turn * Vector3.up, across = turn * Vector3.right;
        kit.StaysClean = true;
        kit.Paint(WET * 0.6f).Patch(outward, at + up * radius * 0.75f + outward * radius * 0.68f, at + across * radius * 0.26f + outward * radius * 0.96f, at - up * radius * 0.8f + outward * radius * 0.66f, at - across * radius * 0.26f + outward * radius * 0.96f);
        // The edges have grown teeth.
        for (int side = -1; side <= 1; side += 2)
        for (int i = 0; i < 3; i++)
        {
            Vector3 root = at + across * (side * radius * 0.3f) + up * ((i - 1) * radius * 0.38f) + outward * radius * (i == 1 ? 0.93f : 0.8f);
            Spike(kit.Paint(bone * 0.9f), root, root - across * (side * radius * 0.26f) + outward * radius * 0.24f, radius * 0.1f, 3);
        }
        kit.StaysClean = false;
    }

    // Bone that has grown out through the skin.
    private static void Thorn(MeshKit kit, Vector3 from, Vector3 to, float thick)
    {
        kit.Paint(RAW).Bone(from, Vector3.Lerp(from, to, 0.22f), thick * 1.5f, thick * 0.9f, 5);
        Vector3 bend = Vector3.Lerp(from, to, 0.55f) + Vector3.up * thick * 0.5f;
        kit.Paint(bone * 0.9f).Bone(from, bend, thick, thick * 0.68f, 4);
        Spike(kit.Paint(bone), bend, to, thick * 0.68f, 4);
    }

    // An arm that should not be there, thinner than the others.
    private static void SpareArm(MeshKit kit, Vector3 shoulder, Vector3 elbow, Vector3 wrist, float thick, float swing, float outOfStep)
    {
        kit.At(Vector3.zero).Limb(swing, shoulder.y, shoulder.z).Habit(outOfStep, 0.7f, 0f, 0.16f);
        kit.Paint(RAW).Bone(shoulder + (shoulder - elbow) * 0.12f, Vector3.Lerp(shoulder, elbow, 0.18f), thick * 1.7f, thick * 1.1f, 6);
        Arm(kit, shoulder, elbow, wrist, thick, 0.2f, flesh);
        Claws(kit, wrist, (wrist - elbow).normalized, Vector3.Cross(wrist - elbow, Vector3.right).normalized, thick * 15f, thick * 3f, NAIL);
    }
    #endregion

    // Shamblers
    #region
    private static void MarkShambler(MeshKit kit, Horde horde, int look, int s, float w, float tilt)
    {
        switch (horde)
        {
            case Horde.Roadblock: Wreckage(kit, look, s, w); break;
            case Horde.Tanker: Burn(kit, look, s, w); break;
            case Horde.Foreman: Employ(kit, look, s, w, tilt); break;
            case Horde.Siren: Swell(kit, look, s, w); break;
            case Horde.Wardens: Guard(kit, look, s, w, tilt); break;
            case Horde.PatientZero: Mutate(kit, look, s, w); break;
        }
    }

    // The Roadblock's mark: they never got out of their cars, and the cars never let go of them.
    private static void Wreckage(MeshKit kit, int look, int s, float w)
    {
        kit.At(Vector3.zero).Limb(0f);
        Vector3 back = new Vector3(-s * 0.1f, 1.46f, -0.04f);
        if (look == 0 || look == 3)
        {
            // A piece of a door through the shoulder.
            kit.Paint(CAR).Brick(back + new Vector3(-s * 0.08f, 0.13f, -0.03f), new Vector3(0.24f, 0.36f, 0.03f), 0.006f, new Vector3(-24f, s * 30f, s * 22f), 0.35f);
            kit.Paint(RUST).Brick(back + new Vector3(-s * 0.02f, 0.03f, -0.07f), new Vector3(0.2f, 0.2f, 0.025f), 0.006f, new Vector3(-40f, s * 10f, s * -18f), 0.5f);
        }
        if (look == 1 || look == 3)
        {
            for (int i = 0; i < 5; i++) Spike(kit.Paint(GLASS * (0.85f + i % 2 * 0.15f)), back + new Vector3(s * (0.02f + i * 0.045f), -0.02f, -0.02f - i % 2 * 0.05f), back + new Vector3(s * (0.03f + i * 0.075f), 0.15f + i * 3 % 4 * 0.05f, -0.12f), 0.032f, 3);
        }
        if (look == 2)
        {
            // Impaled on a bent bumper, which now belongs to it.
            kit.Paint(CHROME * 0.85f).Bone(new Vector3(s * 0.34f, 1.3f, -0.26f), new Vector3(-s * 0.02f, 1.33f, 0f), 0.034f, 0.034f, 5).Bone(new Vector3(-s * 0.02f, 1.3f, 0.14f), new Vector3(-s * 0.2f, 1.18f, 0.42f), 0.034f, 0.026f, 5);
            kit.Paint(RUST).Bone(new Vector3(-s * 0.19f, 1.185f, 0.4f), new Vector3(-s * 0.24f, 1.27f, 0.5f), 0.03f, 0.008f, 4);
            kit.Splash(new Vector3(-s * 0.05f, 1.28f, 0.2f), 0.13f, BLOOD);
        }
        // A seat belt cut into the chest.
        if (look == 2 || look == 0) kit.Paint(NAIL * 1.5f).Brick(new Vector3(s * 0.05f, 1.33f, 0.215f), new Vector3(0.055f, 0.36f, 0.02f), 0.004f, new Vector3(-8f, 0f, s * -42f));
    }

    // The Tanker's mark: they burned, and it never went out.
    private static void Burn(MeshKit kit, int look, int s, float w)
    {
        (Vector3 farShoulder, Vector3 farElbow, Vector3 farWrist) = FarArm(s, w);
        (Vector3 nearShoulder, Vector3 nearElbow, _) = NearArm(s, w);
        kit.Splash(new Vector3(0f, 1.42f, -0.08f), 0.3f, CHAR, 0.85f).Splash(farElbow, 0.24f, CHAR, 0.75f).Splash(nearShoulder, 0.17f, CHAR, 0.8f).Splash(new Vector3(s * 0.12f, 0.7f, 0.08f), 0.24f, CHAR, 0.75f).Splash(new Vector3(0f, 1.12f, 0f), 0.17f, CHAR, 0.7f);
        OnBody(kit);
        float over = look == 1 || look == 2 ? 1.12f : 1.01f;
        if (look == 1 || look == 2) Cracks(kit, OnTrunk(-48f, 1.2f, w, over), OnTrunk(-22f, 1.27f, w, over), OnTrunk(-30f, 1.34f, w, over), OnTrunk(4f, 1.39f, w, over), OnTrunk(-4f, 1.45f, w, over));
        Cracks(kit, OnTrunk(28f * s, 1.2f, w, over), OnTrunk(46f * s, 1.3f, w, over), OnTrunk(30f * s, 1.38f, w, over), OnTrunk(52f * s, 1.45f, w, over));
        // Across the back, where the game's camera looks.
        Cracks(kit, OnTrunk(-110f, 1.44f, w, over), OnTrunk(-140f, 1.4f, w, over), OnTrunk(-152f, 1.45f, w, over), OnTrunk(170f, 1.4f, w, over), OnTrunk(140f, 1.45f, w, over));
        OnFarArm(kit, s, false);
        Vector3 front = new Vector3(s * 0.02f, 0.01f, 0.082f);
        Cracks(kit, farShoulder + front, Vector3.Lerp(farShoulder, farElbow, 0.3f) + front * 0.96f + Vector3.right * 0.03f, Vector3.Lerp(farShoulder, farElbow, 0.55f) + front * 0.8f, Vector3.Lerp(farShoulder, farElbow, 0.8f) + front * 0.68f + Vector3.right * 0.02f);
        OnFarArm(kit, s, true);
        Cracks(kit, Vector3.Lerp(farElbow, farWrist, 0.1f) + front * 0.65f, Vector3.Lerp(farElbow, farWrist, 0.3f) + front * 0.78f + Vector3.right * 0.025f, Vector3.Lerp(farElbow, farWrist, 0.52f) + front * 0.62f);
        // Tar runs off the arms like torn sleeves.
        kit.Paint(TAR).Tatters(Vector3.Lerp(farElbow, farWrist, 0.35f), 0.075f, 0.075f, 0.22f, 6, 1f, 0.2f);
        OnNearArm(kit, s, true);
        kit.Paint(TAR).Tatters(Vector3.Lerp(nearElbow, NearArm(s, w).wrist, 0.45f) - Vector3.up * 0.02f, 0.06f, 0.09f, 0.24f, 6, 1f, 0.2f);
        OnBody(kit);
        kit.Paint(TAR).Tatters(new Vector3(0f, 1.47f, 0.07f), 0.245f * w, 0.175f, 0.2f, 9, 1.02f, 0.3f);
        if (look == 3)
        {
            // Pipe from the depot.
            kit.Paint(STEEL * 0.7f).Bone(new Vector3(-s * 0.1f, 1.36f, -0.02f), new Vector3(-s * 0.16f, 1.72f, -0.2f), 0.045f, 0.045f, 6);
            kit.Paint(EMBER, 0.5f).Bone(new Vector3(-s * 0.157f, 1.7f, -0.19f), new Vector3(-s * 0.162f, 1.735f, -0.207f), 0.036f, 0.03f, 6);
        }
        if (look == 0) for (int i = 0; i < 4; i++) Spike(kit.Paint(i % 2 == 0 ? CHAR : bruised), new Vector3(-s * (0.04f + i * 0.05f), 1.48f, -0.02f), new Vector3(-s * (0.05f + i * 0.075f), 1.68f - i % 2 * 0.06f, -0.12f), 0.04f, 3);
    }

    // The Foreman's mark: he put them to work, and the tools stayed in their hands.
    private static void Employ(MeshKit kit, int look, int s, float w, float tilt)
    {
        (_, Vector3 farElbow, Vector3 farWrist) = FarArm(s, w);
        Vector3 nearWrist = NearArm(s, w).wrist;
        OnBody(kit);
        if (look == 1 || look == 2)
        {
            // The strips on the vest are the last clean thing on them.
            foreach (float y in new[] { 1.22f, 1.36f })
            {
                float wide = Mathf.Lerp(0.185f, 0.233f, (y - 1.2f) / 0.18f) * w, deep = Mathf.Lerp(0.145f, 0.17f, (y - 1.2f) / 0.18f), z = y < 1.3f ? 0.006f : 0.045f;
                kit.Paint(REFLECTOR * (y < 1.3f ? 0.8f : 0.95f));
                Flesh(kit, 8, (new Vector3(0f, y - 0.022f, z - 0.004f), wide, deep), (new Vector3(0f, y + 0.022f, z + 0.004f), wide * 1.03f, deep * 1.02f));
            }
        }
        else
        {
            // Only one half of the vest is left.
            kit.Paint(HAZARD).Patch(new Vector3(s * 0.7f, 0f, 0.7f), OnTrunk(20f * s, 1.48f, w, 1.1f), OnTrunk(75f * s, 1.48f, w, 1.1f), OnTrunk(80f * s, 1.14f, w, 1.25f), OnTrunk(42f * s, 1.1f, w, 1.3f));
            kit.Paint(HAZARD * 0.9f).Patch(new Vector3(s * 0.4f, 0f, -0.9f), OnTrunk(75f * s, 1.48f, w, 1.1f), OnTrunk(170f * s, 1.48f, w, 1.12f), OnTrunk(165f * s, 1.12f, w, 1.25f), OnTrunk(80f * s, 1.14f, w, 1.25f));
            kit.Paint(REFLECTOR * 0.85f).Patch(new Vector3(s * 0.4f, 0f, -0.9f), OnTrunk(78f * s, 1.34f, w, 1.18f), OnTrunk(168f * s, 1.34f, w, 1.2f), OnTrunk(168f * s, 1.29f, w, 1.22f), OnTrunk(78f * s, 1.29f, w, 1.2f));
        }
        if (look == 0 || look == 3)
        {
            for (int i = 0; i < 3; i++) Rebar(kit, new Vector3(-s * (0.03f + i * 0.06f), 1.36f, 0.05f), new Vector3(-s * (0.06f + i * 0.11f), 1.74f - i * 3 % 4 * 0.04f, -0.24f + i * 0.04f));
            Rebar(kit, new Vector3(-s * 0.11f, 1.33f, 0.12f), new Vector3(-s * 0.16f, 1.25f, 0.4f));
        }
        if (look != 3) Shell(OnHead(kit, s, tilt), look == 1 ? new Color(0.55f, 0.54f, 0.5f) : HELMET, -s, true);
        if (look == 0)
        {
            // A pickaxe, held so long that the hand has closed around it for good.
            OnFarArm(kit, s, true);
            Vector3 along = new Vector3(-s * 0.1f, -0.62f, 0.78f).normalized, top = farWrist + along * 0.4f, across = Vector3.Cross(along, Vector3.right).normalized;
            kit.Paint(WOOD).Bone(farWrist - along * 0.24f, top + along * 0.03f, 0.024f, 0.028f, 5);
            kit.Paint(STEEL).Bone(top - across * 0.07f, top + across * 0.07f, 0.038f, 0.038f, 4);
            Spike(kit.Paint(STEEL * 1.15f), top + across * 0.06f, top + across * 0.3f - along * 0.07f, 0.036f);
            Spike(kit.Paint(BLOOD), top - across * 0.06f, top - across * 0.27f - along * 0.06f, 0.036f);
        }
        if (look == 2) SawBlade(OnNearArm(kit, s, true), nearWrist + new Vector3(-s * 0.03f, 0.03f, 0.14f), new Vector3(0f, 0f, 78f), 0.17f);
        if (look == 1)
        {
            // Concrete has set around the long arm.
            OnFarArm(kit, s, true);
            kit.Paint(CONCRETE).Box(Vector3.Lerp(farElbow, farWrist, 0.86f), new Vector3(0.24f, 0.25f, 0.24f), 0.045f, new Vector3(-22f, 14f, s * 8f), 0.85f, 0.9f);
            Rebar(kit, Vector3.Lerp(farElbow, farWrist, 0.86f), farWrist + new Vector3(s * 0.14f, 0.05f, 0.2f), 0.014f);
            Rebar(kit, Vector3.Lerp(farElbow, farWrist, 0.86f), farWrist + new Vector3(s * 0.2f, 0.2f, -0.06f), 0.014f);
        }
        // Cement dust over everything it leaned on.
        kit.Splash(new Vector3(-s * 0.12f, 0.6f, 0.1f), 0.16f, CONCRETE * 0.9f, 0.5f);
    }

    // The Siren's mark: they gave her their eyes, and their throats answer her.
    private static void Swell(MeshKit kit, int look, int s, float w)
    {
        kit.At(Vector3.zero).Limb(0.16f, 1.53f, 0.2f).Habit(0.8f, 0.1f, 0.22f, 0.1f);
        Throat(kit, new Vector3(s * 0.035f, 1.53f, 0.34f), look % 2 == 0 ? 0.125f : 0.11f, new Vector3(0f, -0.1f, 1f));
        if (look == 0 || look == 3) Throat(kit, new Vector3(-s * 0.09f, 1.6f, 0.25f), 0.07f, new Vector3(-s * 1f, 0.3f, 0.5f));
        OnBody(kit);
        float over = look == 1 || look == 2 ? 1.12f : 1.01f;
        foreach (int side in new[] { -1, 1 }) Line(kit, SWOLLEN * 0.7f, 0f, 0.015f, OnTrunk(side * 10f, 1.49f, w, over), OnTrunk(side * 26f, 1.4f, w, over), OnTrunk(side * 52f, 1.36f, w, over), OnTrunk(side * 60f, 1.24f, w, over));
        kit.Splash(new Vector3(s * 0.02f, 1.6f, 0.2f), 0.16f, SWOLLEN * 0.85f, 0.8f).Splash(new Vector3(-s * 0.22f, 1.5f, 0.05f), 0.13f, bruised, 0.8f);
        // What she speaks through on the Row has grown into some of them.
        if (look == 2) Speaker(kit, new Vector3(-s * 0.13f, 1.56f, -0.1f), new Vector3(66f, -s * 24f, 0f), 0.6f);
        if (look == 1) for (int i = 0; i < 3; i++) Line(kit, NAIL * 1.4f, 0f, 0.013f, new Vector3(-s * (0.02f + i * 0.06f), 1.46f, -0.05f), new Vector3(-s * (0.04f + i * 0.08f), 1.58f - i * 0.03f, -0.2f), new Vector3(-s * (0.02f + i * 0.1f), 1.3f - i * 0.06f, -0.26f));
    }

    private static void Speaker(MeshKit kit, Vector3 at, Vector3 angles, float size)
    {
        kit.At(at, angles).Paint(CONCRETE * 0.95f).Lathe(Vector3.zero, default, Vector3.one * size, 8, false, new Vector2(0.07f, -0.16f), new Vector2(0.09f, -0.04f), new Vector2(0.24f, 0.17f), new Vector2(0.25f, 0.2f));
        kit.Paint(SOCKET * 1.6f).Lathe(new Vector3(0f, 0.002f, 0f), default, Vector3.one * size, 8, false, new Vector2(0.215f, 0.199f), new Vector2(0.08f, 0.203f));
        kit.Paint(RUST).Lathe(Vector3.zero, default, Vector3.one * size, 6, false, new Vector2(0.06f, 0.19f), new Vector2(0.02f, 0.25f));
        kit.At(Vector3.zero);
    }

    // The Wardens' mark: the guards of the last gate, still in the armor that did not save them.
    private static void Guard(MeshKit kit, int look, int s, float w, float tilt)
    {
        (_, Vector3 farElbow, Vector3 farWrist) = FarArm(s, w);
        OnBody(kit);
        if (look != 0)
        {
            // The plate has sunk into the chest and cracked.
            kit.Paint(ARMOR).Box(OnTrunk(0f, 1.36f, w, 1.02f) + new Vector3(s * 0.02f, 0f, 0f), new Vector3(0.27f * w, 0.24f, 0.07f), 0.03f, new Vector3(16f, 0f, s * 4f), 0.82f, 0.9f);
            kit.Paint(ARMOR * 0.8f).Brick(OnTrunk(0f, 1.2f, w, 1.16f), new Vector3(0.22f * w, 0.1f, 0.06f), 0.012f, new Vector3(14f, 0f, s * -5f));
            kit.Paint(REFLECTOR * 0.8f).Brick(OnTrunk(-s * 20f, 1.41f, w, 1.02f) + new Vector3(0f, 0f, 0.038f), new Vector3(0.09f, 0.03f, 0.012f), 0.002f, new Vector3(16f, 0f, s * 4f));
        }
        kit.Paint(ARMOR * 0.9f).Box(OnTrunk(180f, 1.4f, w, 1.02f), new Vector3(0.3f * w, 0.28f, 0.07f), 0.03f, new Vector3(18f, 0f, s * -4f), 0.85f, 0.9f);
        for (int side = -1; side <= 1; side += 2)
        {
            if (look == 0 && side == s) continue;
            kit.Paint(ARMOR * 1.1f).Box(new Vector3(side * 0.25f * w, 1.555f, 0.08f), new Vector3(0.2f, 0.09f, 0.24f), 0.035f, new Vector3(0f, 0f, side * -28f), 0.75f, 0.8f);
            kit.Paint(ARMOR * 0.75f).Brick(new Vector3(side * 0.31f * w, 1.47f, 0.08f), new Vector3(0.05f, 0.12f, 0.19f), 0.012f, new Vector3(0f, 0f, side * 14f), 1f, 0.8f);
        }
        // A guard on the long arm, with the skin grown over its straps.
        OnFarArm(kit, s, true);
        kit.Paint(ARMOR);
        Flesh(kit, 6, (Vector3.Lerp(farElbow, farWrist, 0.12f), 0.082f, 0.08f), (Vector3.Lerp(farElbow, farWrist, 0.62f), 0.066f, 0.064f));
        OnHead(kit, s, tilt);
        if (look != 3)
        {
            Shell(kit, ARMOR * 1.15f, look == 0 ? s : -s, false);
            Visor(kit, look == 0 ? -s : s);
        }
        OnBody(kit);
        kit.Splash(new Vector3(-s * 0.05f, 1.27f, 0.24f), 0.13f, BLOOD, 0.75f).Splash(new Vector3(s * 0.2f, 1.52f, 0f), 0.12f, DRY, 0.7f);
        if (look == 3) for (int i = 0; i < 2; i++) Rebar(kit, new Vector3(-s * 0.05f, 1.4f - i * 0.12f, -0.05f), new Vector3(-s * (0.12f + i * 0.14f), 1.66f - i * 0.18f, -0.32f), 0.014f);
    }

    // Half of a face shield, over one eye.
    private static void Visor(MeshKit kit, int side)
    {
        kit.StaysClean = true;
        kit.Paint(VISOR).Patch(new Vector3(side * 0.4f, 0f, 1f), new Vector3(side * 0.012f, 0.085f, 0.196f), new Vector3(side * 0.13f, 0.08f, 0.13f), new Vector3(side * 0.128f, -0.03f, 0.135f), new Vector3(side * 0.085f, 0.004f, 0.18f), new Vector3(side * 0.05f, -0.045f, 0.196f));
        kit.Paint(ARMOR * 0.7f).Brick(new Vector3(side * 0.07f, 0.092f, 0.165f), new Vector3(0.14f, 0.022f, 0.03f), 0.004f, new Vector3(0f, side * 28f, 0f));
        kit.StaysClean = false;
    }

    // Patient Zero's mark: nothing in them stopped growing.
    private static void Mutate(MeshKit kit, int look, int s, float w)
    {
        kit.Splash(new Vector3(-s * 0.18f, 1.48f, -0.02f), 0.19f, RAW, 0.85f).Splash(new Vector3(s * 0.1f, 1.2f, -0.06f), 0.15f, RAW, 0.75f).Splash(new Vector3(-s * 0.12f, 0.66f, 0.1f), 0.15f, RAW, 0.7f);
        OnBody(kit);
        int thorns = look == 1 ? 7 : 4;
        for (int i = 0; i < thorns; i++)
        {
            float angle = 118f + i * 124f / (thorns - 1);
            Vector3 root = OnTrunk(angle, 1.45f - i % 2 * 0.12f, w, 0.9f), outward = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
            Thorn(kit, root, root + outward * 0.15f + Vector3.up * (0.2f + i * 3 % 4 * 0.045f), 0.036f);
        }
        if (look == 0 || look == 3) SpareArm(kit, new Vector3(-s * 0.11f, 1.5f, -0.05f), new Vector3(-s * 0.36f, 1.82f, -0.13f), new Vector3(-s * 0.3f, 1.86f, 0.24f), 0.056f, 0.3f, 2.4f);
        if (look == 2 || look == 3) SpareArm(kit, new Vector3(s * 0.13f, 1.18f, 0.06f), new Vector3(s * 0.3f, 0.98f, 0.2f), new Vector3(s * 0.12f, 1.02f, 0.46f), 0.045f, -0.3f, 1.2f);
        // Bone out of the long elbow, as long as a knife.
        (_, Vector3 farElbow, _) = FarArm(s, w);
        OnFarArm(kit, s, true);
        Thorn(kit, farElbow, farElbow + new Vector3(s * 0.12f, 0.1f, -0.28f), 0.036f);
    }
    #endregion

    // Runners
    #region
    private static void MarkRunner(MeshKit kit, Horde horde, int look, int s)
    {
        Vector3 Back(float x, float z, float out1 = 0f) => new Vector3(x, 1.075f - Mathf.Abs(x) * 0.55f - Mathf.Max(0f, -z) * 0.32f + out1, z);
        OnBody(kit);
        switch (horde)
        {
            case Horde.Roadblock:
                if (look == 0)
                {
                    kit.Paint(RUST).Brick(new Vector3(-0.1f, 1.1f, 0.02f), new Vector3(0.03f, 0.26f, 0.22f), 0.006f, new Vector3(-28f, 0f, 24f), 1f, 0.4f);
                    kit.Paint(CAR).Brick(new Vector3(0.08f, 1.1f, 0.2f), new Vector3(0.03f, 0.22f, 0.18f), 0.006f, new Vector3(-34f, 0f, -26f), 1f, 0.35f);
                }
                else for (int i = 0; i < 5; i++) Spike(kit.Paint(GLASS), new Vector3((i % 2 * 2 - 1) * 0.09f, 1f, -0.05f + i * 0.08f), new Vector3((i % 2 * 2 - 1) * 0.17f, 1.24f + i * 3 % 4 * 0.03f, -0.14f + i * 0.08f), 0.034f, 3);
                break;

            case Horde.Tanker:
                kit.Splash(new Vector3(0f, 1f, -0.35f), 0.26f, CHAR, 0.85f).Splash(new Vector3(0f, 1.05f, 0.25f), 0.18f, CHAR, 0.7f).Splash(new Vector3(0.5f, 1.15f, 0.34f), 0.2f, CHAR, 0.8f).Splash(new Vector3(-0.45f, 1.1f, -0.35f), 0.22f, CHAR, 0.8f);
                foreach (int side in new[] { -1, 1 })
                {
                    Cracks(kit, Back(side * 0.05f, -0.2f), Back(side * 0.1f, -0.05f), Back(side * 0.06f, 0.06f), Back(side * 0.13f, 0.18f), Back(side * 0.08f, 0.32f));
                    // Between the ribs.
                    for (int i = 0; i < 2; i++) Cracks(kit, new Vector3(side * 0.13f, 1.02f, 0.05f + i * 0.13f), new Vector3(side * 0.187f, 0.93f, 0.07f + i * 0.13f), new Vector3(side * 0.185f, 0.85f, 0.09f + i * 0.13f));
                }
                kit.Paint(TAR).Tatters(new Vector3(0f, 0.86f, 0.12f), 0.17f, 0.24f, look == 0 ? 0.26f : 0.18f, 9, 0.9f, 0.2f);
                if (look == 1) for (int i = 0; i < 5; i++) Spike(kit.Paint(i % 2 == 0 ? CHAR : bruised), Back((i % 2 * 2 - 1) * 0.07f, -0.12f + i * 0.1f), Back((i % 2 * 2 - 1) * 0.15f, -0.24f + i * 0.1f, 0.22f), 0.042f, 3);
                break;

            case Horde.Foreman:
                // The vest has ridden up around the ribs.
                kit.Paint(HAZARD);
                Flesh(kit, 8, (new Vector3(0f, 0.915f, -0.02f), 0.155f, 0.155f), (new Vector3(0f, 0.9f, 0.1f), 0.197f, 0.202f), (new Vector3(0f, 0.91f, 0.27f), 0.2f, 0.177f));
                kit.Paint(REFLECTOR * 0.9f);
                Flesh(kit, 8, (new Vector3(0f, 0.9f, 0.1f), 0.202f, 0.207f), (new Vector3(0f, 0.9f, 0.15f), 0.204f, 0.202f));
                if (look == 0)
                {
                    for (int i = 0; i < 5; i++) Rebar(kit, Back((i % 2 * 2 - 1) * 0.06f, 0.24f - i * 0.1f, -0.08f), Back((i % 2 * 2 - 1) * (0.12f + i * 0.012f), 0.06f - i * 0.1f, 0.3f - i * 0.02f));
                    Shell(OnRunnerHead(kit, s), HELMET, s, true);
                }
                else SawBlade(kit, new Vector3(0.02f, 1.14f, 0.06f), new Vector3(0f, 0f, 82f), 0.24f);
                break;

            case Horde.Siren:
                kit.At(Vector3.zero).Limb(0.3f, 0.96f, 0.38f).Habit(0.9f, 0.18f, 0.34f, 0.16f);
                Throat(kit, new Vector3(0f, 1.02f, 0.66f), 0.115f, new Vector3(0f, -0.45f, 1f));
                Throat(kit, new Vector3(-s * 0.075f, 1.06f, 0.54f), 0.07f, new Vector3(-s, 0.3f, 0.2f));
                OnBody(kit);
                foreach (int side in new[] { -1, 1 }) Line(kit, SWOLLEN * 0.7f, 0f, 0.016f, Back(side * 0.05f, 0.36f), Back(side * 0.11f, 0.2f), Back(side * 0.06f, 0.04f), Back(side * 0.1f, -0.12f), Back(side * 0.05f, -0.28f));
                kit.Splash(new Vector3(0f, 1.05f, 0.4f), 0.17f, SWOLLEN * 0.85f, 0.8f);
                if (look == 1) Throat(kit, new Vector3(s * 0.1f, 1.02f, 0.02f), 0.1f, new Vector3(s * 0.7f, 1f, 0f));
                break;

            case Horde.Wardens:
                for (int i = 0; i < 3; i++) kit.Paint(ARMOR * (1.1f - i * 0.12f)).Box(Back(0f, 0.26f - i * 0.18f, 0.015f), new Vector3(0.27f - i * 0.035f, 0.055f, 0.2f), 0.02f, new Vector3(-8f - i * 7f, 0f, i * 4f - 4f), 0.75f, 0.85f);
                foreach (int side in new[] { -1, 1 }) if (look == 0 || side == s) kit.Paint(ARMOR).Box(new Vector3(side * 0.22f, 1.03f, 0.3f), new Vector3(0.17f, 0.07f, 0.2f), 0.028f, new Vector3(0f, 0f, side * -20f), 0.75f, 0.8f);
                kit.Splash(Back(s * 0.1f, 0.05f), 0.13f, BLOOD, 0.75f);
                OnRunnerHead(kit, s);
                Shell(kit, ARMOR * 1.15f, look == 0 ? s : -s, false);
                Visor(kit, look == 0 ? -s : s);
                break;

            case Horde.PatientZero:
                kit.Splash(new Vector3(s * 0.12f, 1.02f, 0.2f), 0.18f, RAW, 0.85f).Splash(new Vector3(-s * 0.1f, 0.98f, -0.25f), 0.16f, RAW, 0.8f).Splash(new Vector3(-s * 0.5f, 1.15f, 0.34f), 0.15f, RAW, 0.7f);
                foreach (int side in new[] { -1, 1 })
                {
                    // Two more arms, folded over the back and never still.
                    if (look == 0 || side == s) SpareArm(kit, new Vector3(side * 0.1f, 1.02f, 0.1f), new Vector3(side * 0.3f, 1.42f, -0.12f), new Vector3(side * 0.2f, 1.5f, 0.3f), 0.052f, side * 0.4f, 1.6f);
                }
                OnBody(kit);
                for (int i = 0; i < (look == 0 ? 3 : 6); i++) Thorn(kit, Back((i % 2 * 2 - 1) * 0.07f, 0.16f - i * 0.1f, -0.03f), Back((i % 2 * 2 - 1) * 0.2f, 0f - i * 0.12f, 0.3f), 0.036f);
                break;
        }
    }
    #endregion

    // Heavies
    #region
    private static void MarkHeavy(MeshKit kit, Horde horde)
    {
        switch (horde)
        {
            case Horde.Roadblock:
                // The Roadblock's mark: a hood over one shoulder with a headlight that still burns, and an exhaust through the back.
                kit.At(new Vector3(-0.46f, 1.72f, 0.02f), new Vector3(8f, -14f, 28f)).Limb(0f);
                kit.Paint(CAR).Box(Vector3.zero, new Vector3(0.5f, 0.07f, 0.56f), 0.02f, default, 0.86f, 0.9f);
                kit.Paint(CAR * 0.7f).Brick(new Vector3(0f, 0.045f, 0f), new Vector3(0.12f, 0.03f, 0.5f), 0.008f);
                kit.Paint(RUST).Brick(new Vector3(-0.2f, -0.09f, 0.04f), new Vector3(0.05f, 0.24f, 0.46f), 0.01f, new Vector3(0f, 0f, -14f));
                kit.Paint(STEEL).Lathe(new Vector3(-0.08f, -0.03f, 0.29f), new Vector3(84f, 0f, 0f), Vector3.one, 8, false, new Vector2(0.07f, -0.05f), new Vector2(0.1f, 0.05f), new Vector2(0.085f, 0.055f));
                kit.Paint(new Color(1f, 0.86f, 0.6f), 0.85f).Lathe(new Vector3(-0.08f, -0.03f, 0.29f), new Vector3(84f, 0f, 0f), Vector3.one, 8, false, new Vector2(0.08f, 0.05f), new Vector2(0.05f, 0.075f), new Vector2(0.01f, 0.08f));
                kit.At(Vector3.zero);
                kit.Paint(STEEL * 0.8f).Bone(new Vector3(0.24f, 1.5f, -0.2f), new Vector3(0.38f, 1.98f, -0.34f), 0.05f, 0.05f, 6);
                kit.Paint(RUST * 0.8f).Bone(new Vector3(0.37f, 1.94f, -0.33f), new Vector3(0.4f, 2.03f, -0.36f), 0.062f, 0.066f, 6);
                kit.Paint(CAR * 0.8f).Brick(new Vector3(0.12f, 1.72f, -0.26f), new Vector3(0.34f, 0.36f, 0.03f), 0.008f, new Vector3(-34f, -12f, -20f), 0.4f);
                for (int i = 0; i < 4; i++) Spike(kit.Paint(GLASS), new Vector3(-0.3f + i * 0.05f, 1.66f, -0.2f), new Vector3(-0.42f + i * 0.08f, 1.88f + i % 2 * 0.07f, -0.36f), 0.04f, 3);
                break;

            case Horde.Tanker:
                kit.Splash(new Vector3(0f, 1.62f, -0.15f), 0.46f, CHAR, 0.8f).Splash(new Vector3(0.6f, 1.2f, 0.1f), 0.32f, CHAR, 0.75f).Splash(new Vector3(-0.5f, 1.5f, 0.15f), 0.26f, CHAR, 0.75f).Splash(new Vector3(-0.65f, 0.6f, 0.25f), 0.26f, CHAR, 0.75f);
                // A drum from the depot, burst open and still burning.
                kit.At(new Vector3(-0.36f, 1.78f, -0.1f), new Vector3(-24f, 0f, 30f)).Limb(0f);
                kit.Paint(RUST * 0.8f).Lathe(Vector3.zero, default, Vector3.one, 9, false, new Vector2(0.2f, -0.26f), new Vector2(0.2f, -0.1f), new Vector2(0.215f, -0.08f), new Vector2(0.2f, -0.06f), new Vector2(0.2f, 0.1f), new Vector2(0.215f, 0.12f), new Vector2(0.2f, 0.14f), new Vector2(0.2f, 0.27f));
                kit.Paint(EMBER, 0.6f).Lathe(Vector3.zero, default, Vector3.one, 9, false, new Vector2(0.165f, 0.272f), new Vector2(0.06f, 0.278f));
                for (int i = 0; i < 4; i++) Spike(kit.Paint(RUST * (0.6f + i % 2 * 0.3f)), Quaternion.Euler(0f, i * 90f + 20f, 0f) * new Vector3(0.18f, 0.26f, 0f), Quaternion.Euler(0f, i * 90f + 40f, 0f) * new Vector3(0.27f, 0.36f, 0f), 0.06f, 3);
                OnBody(kit).Paint(TAR).Tatters(new Vector3(-0.3f, 1.66f, 0.02f), 0.3f, 0.32f, 0.42f, 9, 1.08f, 0.25f);
                kit.Paint(STEEL * 0.7f).Bone(new Vector3(0.2f, 1.6f, -0.2f), new Vector3(0.32f, 1.98f, -0.34f), 0.055f, 0.055f, 6);
                kit.Paint(EMBER, 0.6f).Bone(new Vector3(0.317f, 1.97f, -0.337f), new Vector3(0.324f, 1.99f, -0.345f), 0.045f, 0.035f, 6);
                foreach (int side in new[] { -1, 1 })
                {
                    Line(kit.At(Vector3.zero).Limb(0f), EMBER, 0.6f, 0.024f, new Vector3(side * 0.12f, 1.45f, 0.38f), new Vector3(side * 0.24f, 1.4f, 0.385f), new Vector3(side * 0.28f, 1.3f, 0.375f), new Vector3(side * 0.4f, 1.33f, 0.31f), new Vector3(side * 0.45f, 1.22f, 0.22f));
                    kit.Limb(-side * 0.55f, 1.46f, 0.1f).Habit(0f, 0.5f);
                    float big = side == 1 ? 1.14f : 1f;
                    Line(kit, EMBER, 0.6f, 0.024f, new Vector3(side * 0.5f, 1.5f, 0.1f + 0.25f * big), new Vector3(side * 0.62f, 1.36f, 0.1f + 0.235f * big), new Vector3(side * 0.53f, 1.22f, 0.1f + 0.22f * big), new Vector3(side * 0.66f, 1.08f, 0.27f), new Vector3(side * 0.64f, 0.95f, 0.245f));
                    OnHeavyArm(kit, side);
                    Line(kit, EMBER, 0.6f, 0.022f, new Vector3(side * 0.72f, 0.78f, 0.13f + 0.16f * big), new Vector3(side * 0.62f, 0.66f, 0.2f + 0.18f * big), new Vector3(side * 0.7f, 0.55f, 0.27f + 0.165f * big));
                }
                break;

            case Horde.Foreman:
                // It carries the site on its shoulders: a girder that went through and stayed.
                kit.At(new Vector3(0.02f, 1.74f, -0.16f), new Vector3(0f, 6f, 9f)).Limb(0f);
                kit.Paint(RUST).Brick(Vector3.zero, new Vector3(1.5f, 0.2f, 0.05f), 0.006f);
                foreach (int side in new[] { -1, 1 }) kit.Paint(RUST * (side == 1 ? 1.15f : 0.75f)).Box(new Vector3(0f, side * 0.1f, 0f), new Vector3(1.5f, 0.035f, 0.2f), 0.006f);
                OnBody(kit);
                for (int i = 0; i < 4; i++) Rebar(kit, new Vector3(-0.3f + i * 0.17f, 1.6f, -0.12f), new Vector3(-0.42f + i * 0.24f, 2.02f - i * 3 % 4 * 0.04f, -0.42f), 0.024f);
                // What is left of the vest, stretched over the chest.
                foreach (int side in new[] { -1, 1 })
                {
                    kit.Paint(HAZARD).Patch(new Vector3(side * 0.4f, 0f, 1f), new Vector3(side * 0.24f, 1.6f, 0.37f), new Vector3(side * 0.42f, 1.58f, 0.32f), new Vector3(side * 0.47f, 1.2f, 0.27f), new Vector3(side * 0.34f, 1.08f, 0.35f), new Vector3(side * 0.29f, 1.3f, 0.41f));
                    kit.Paint(REFLECTOR * 0.9f).Patch(new Vector3(side * 0.4f, 0f, 1f), new Vector3(side * 0.28f, 1.4f, 0.412f), new Vector3(side * 0.455f, 1.4f, 0.312f), new Vector3(side * 0.465f, 1.33f, 0.305f), new Vector3(side * 0.285f, 1.33f, 0.418f));
                }
                kit.Paint(HAZARD * 0.8f).Tatters(new Vector3(0f, 1.18f, -0.03f), 0.43f, 0.34f, 0.3f, 11, 1.02f, 0.3f);
                Shell(OnHeavyHead(kit), HELMET, 1, true);
                // One fist is a block of concrete, torn out with the bars still in it.
                OnHeavyArm(kit, 1);
                kit.Paint(CONCRETE).Box(new Vector3(0.62f, 0.27f, 0.42f), new Vector3(0.46f, 0.42f, 0.46f), 0.07f, new Vector3(-8f, 12f, 5f), 0.88f, 0.9f);
                for (int i = 0; i < 4; i++) Rebar(kit, new Vector3(0.62f, 0.32f, 0.42f), new Vector3(0.62f + (i % 2 == 0 ? 0.36f : 0.3f), 0.2f + i * 0.12f, 0.62f - i * 0.17f), 0.02f);
                SawBlade(OnHeavyArm(kit, -1), new Vector3(-0.83f, 0.6f, 0.28f), new Vector3(0f, 0f, 80f), 0.24f);
                kit.Splash(new Vector3(0.62f, 0.12f, 0.66f), 0.2f, BLOOD, 0.7f);
                break;

            case Horde.Siren:
                kit.At(Vector3.zero).Limb(0.12f, 1.5f, 0.3f).Habit(0.6f, 0.12f, 0.16f, 0.05f);
                Throat(kit, new Vector3(0f, 1.42f, 0.5f), 0.17f, new Vector3(0f, -0.2f, 1f));
                OnBody(kit);
                Throat(kit, new Vector3(-0.27f, 1.6f, 0.3f), 0.15f, new Vector3(-0.5f, 0.5f, 1f));
                Throat(kit, new Vector3(0.3f, 1.55f, 0.32f), 0.13f, new Vector3(0.6f, 0.3f, 1f));
                Throat(kit, new Vector3(0.36f, 1.74f, 0.04f), 0.15f, new Vector3(0.5f, 1f, 0.5f));
                kit.Splash(new Vector3(0f, 1.6f, 0.1f), 0.42f, SWOLLEN * 0.8f, 0.55f).Splash(new Vector3(-0.6f, 1.3f, 0.2f), 0.24f, bruised, 0.7f);
                // Speakers from the masts on the Row. She talks, and it walks.
                Speaker(kit, new Vector3(-0.42f, 1.86f, -0.04f), new Vector3(72f, -16f, 0f), 1.15f);
                Speaker(kit, new Vector3(-0.2f, 1.93f, -0.24f), new Vector3(58f, 20f, 0f), 0.8f);
                Line(kit, NAIL * 1.4f, 0f, 0.03f, new Vector3(-0.4f, 1.76f, -0.22f), new Vector3(-0.2f, 1.7f, -0.36f), new Vector3(0.05f, 1.62f, -0.32f), new Vector3(0.24f, 1.4f, -0.34f));
                break;

            case Horde.Wardens:
                OnBody(kit);
                foreach (int side in new[] { -1, 1 })
                {
                    kit.Paint(ARMOR * 1.1f).Box(new Vector3(side * 0.52f, 1.72f, 0.06f), new Vector3(0.44f, 0.15f, 0.52f), 0.06f, new Vector3(6f, 0f, side * -24f), 0.75f, 0.8f);
                    kit.Paint(ARMOR * 0.8f).Box(new Vector3(side * 0.7f, 1.53f, 0.08f), new Vector3(0.1f, 0.24f, 0.44f), 0.035f, new Vector3(0f, 0f, side * 8f), 1f, 0.85f);
                    // Two halves of a breastplate, forced apart by the ribs.
                    kit.Paint(ARMOR).Box(new Vector3(side * 0.31f, 1.35f, 0.34f), new Vector3(0.27f, 0.36f, 0.1f), 0.04f, new Vector3(-8f, side * 24f, side * 9f), 0.9f, 0.85f);
                    kit.Paint(ARMOR * 0.8f).Brick(new Vector3(side * 0.34f, 0.32f, -0.09f), new Vector3(0.2f, 0.28f, 0.07f), 0.02f, new Vector3(-24f, side * 8f, 0f), 0.85f);
                }
                for (int i = 0; i < 3; i++) kit.Paint(ARMOR * (1f - i * 0.1f)).Box(new Vector3(0f, 1.72f - i * 0.23f, -0.24f - i * 0.045f), new Vector3(0.5f - i * 0.05f, 0.2f, 0.09f), 0.035f, new Vector3(34f - i * 12f, 0f, i * 5f - 5f), 0.9f, 0.9f);
                kit.Paint(REFLECTOR * 0.8f).Brick(new Vector3(-0.31f, 1.43f, 0.392f), new Vector3(0.15f, 0.045f, 0.014f), 0.003f, new Vector3(-8f, -24f, -9f));
                OnHeavyHead(kit);
                Shell(kit, ARMOR * 1.2f, 1, false);
                Visor(kit, -1);
                // The riot shield has grown onto the arm that held it.
                OnHeavyArm(kit, -1).At(new Vector3(-0.8f, 0.7f, 0.34f), new Vector3(-24f, -12f, 4f));
                kit.Paint(ARMOR * 0.9f).Box(Vector3.zero, new Vector3(0.06f, 0.92f, 0.5f), 0.024f, default, 1f, 0.92f);
                kit.Paint(VISOR * 0.8f).Brick(new Vector3(-0.022f, 0.22f, 0f), new Vector3(0.05f, 0.2f, 0.34f), 0.006f);
                kit.Paint(REFLECTOR * 0.7f).Brick(new Vector3(-0.022f, -0.12f, 0f), new Vector3(0.045f, 0.06f, 0.4f), 0.004f);
                kit.Splash(new Vector3(-0.84f, 0.42f, 0.46f), 0.24f, BLOOD, 0.7f).Splash(new Vector3(0.1f, 1.24f, 0.4f), 0.17f, BLOOD, 0.7f).Splash(new Vector3(0.55f, 1.72f, 0.1f), 0.2f, DRY, 0.6f);
                break;

            case Horde.PatientZero:
                kit.Splash(new Vector3(0.3f, 1.66f, -0.05f), 0.34f, RAW, 0.8f).Splash(new Vector3(-0.55f, 1.3f, 0.15f), 0.28f, RAW, 0.75f).Splash(new Vector3(0f, 1.2f, -0.3f), 0.3f, RAW, 0.7f).Splash(new Vector3(0.72f, 0.75f, 0.2f), 0.2f, RAW, 0.7f);
                OnBody(kit);
                for (int i = 0; i < 8; i++)
                {
                    float x = (i - 3.5f) * 0.135f, tall = 0.3f + i * 5 % 4 * 0.06f;
                    Vector3 root = new Vector3(x, 1.72f - x * x * 0.55f, -0.12f - i % 2 * 0.1f);
                    Thorn(kit, root, root + new Vector3(x * 0.6f, tall, -0.16f - i % 2 * 0.06f), 0.062f);
                }
                kit.Paint(rags).Tatters(new Vector3(0f, 0.92f, -0.2f), 0.31f, 0.27f, 0.42f, 11, 1.2f, 0.15f);
                // A third arm over the shoulder, and one that reaches out from under the ribs.
                SpareArm(kit, new Vector3(-0.3f, 1.66f, -0.06f), new Vector3(-0.56f, 2.06f, -0.1f), new Vector3(-0.42f, 1.98f, 0.48f), 0.12f, 0.35f, 1.8f);
                SpareArm(kit, new Vector3(0.32f, 1.08f, 0.16f), new Vector3(0.45f, 0.8f, 0.36f), new Vector3(0.2f, 0.76f, 0.66f), 0.075f, -0.4f, 0.9f);
                break;
        }
    }
    #endregion

    // The Spitter only comes with the last three hordes, and stays plain in Endless.
    private static void MarkSpitter(MeshKit kit, Horde horde)
    {
        switch (horde)
        {
            case Horde.Siren:
                foreach (int side in new[] { -1, 1 })
                {
                    kit.At(Vector3.zero).Limb(0.32f, 1.62f, 0f).Habit(0f, -0.25f, 0.24f, 0.2f);
                    Throat(kit, new Vector3(side * 0.13f, 1.78f, 0.02f), 0.085f, new Vector3(side, 0.1f, 0.6f));
                    Line(OnBody(kit), SWOLLEN * 0.7f, 0f, 0.014f, new Vector3(side * 0.04f, 1.58f, 0.115f), new Vector3(side * 0.09f, 1.5f, 0.14f), new Vector3(side * 0.05f, 1.42f, 0.15f), new Vector3(side * 0.11f, 1.33f, 0.115f));
                }
                Speaker(kit, new Vector3(0.12f, 1.6f, -0.16f), new Vector3(60f, 24f, 0f), 0.6f);
                break;

            case Horde.Wardens:
                OnBody(kit);
                foreach (int side in new[] { -1, 1 }) kit.Paint(ARMOR * 1.1f).Box(new Vector3(side * 0.21f, 1.63f, -0.01f), new Vector3(0.2f, 0.08f, 0.22f), 0.03f, new Vector3(0f, 0f, side * -20f), 0.75f, 0.8f);
                kit.Paint(ARMOR).Box(new Vector3(0.03f, 1.4f, 0.125f), new Vector3(0.24f, 0.2f, 0.07f), 0.026f, new Vector3(-6f, 0f, -7f), 0.85f, 0.9f);
                kit.Paint(ARMOR * 0.85f).Box(new Vector3(0f, 1.45f, -0.14f), new Vector3(0.27f, 0.3f, 0.07f), 0.028f, new Vector3(-4f, 0f, 5f), 0.85f, 0.9f);
                kit.Splash(new Vector3(0.02f, 1.48f, 0.16f), 0.12f, BLOOD, 0.75f);
                OnSpitterHead(kit);
                Shell(kit, ARMOR * 1.15f, 1, false);
                Visor(kit, -1);
                break;

            case Horde.PatientZero:
                kit.Splash(new Vector3(0.1f, 1.5f, -0.05f), 0.18f, RAW, 0.85f).Splash(new Vector3(-0.08f, 1.2f, 0.05f), 0.14f, RAW, 0.75f);
                foreach (int side in new[] { -1, 1 }) SpareArm(kit, new Vector3(side * 0.12f, 1.34f, 0.04f), new Vector3(side * 0.33f, 1.12f, 0.14f), new Vector3(side * 0.16f, 1.16f, 0.42f), 0.046f, side * 0.3f, side == 1 ? 0.6f : 1.9f);
                OnBody(kit);
                for (int i = 0; i < 5; i++) Thorn(kit, new Vector3((i % 2 * 2 - 1) * 0.07f, 1.6f - i * 0.09f, -0.09f), new Vector3((i % 2 * 2 - 1) * (0.2f + i * 0.015f), 1.86f - i * 0.11f, -0.34f), 0.034f);
                break;
        }
    }
}