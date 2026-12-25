using UnityEngine;

/// <summary>
/// The enemies' models: pale starved beasts that were people once. Bone-white bodies whose hands, feet and mouths go dark with
/// old blood, black sockets with a small glint, and jaws that hang too wide. The outline says which kind it is: a hunched
/// Shambler with its head pushed forward, a Runner with elbows and knees above its back, a Heavy that walks on its fists, and
/// a gaunt Spitter with a torn, glowing throat. Every stretch of the campaign adds the mark of the boss that commands it, which
/// is in ZombieMarks.cs.
/// Built facing +Z with the feet at 0, and turned when placed.
/// </summary>
public static partial class ZombieArt
{
    /// <summary>One Shambler. Side 1 has the long arm on the right.</summary>
    private class Wretch
    {
        public Color cloth, legs;
        public bool isFemale, hasShirt, hasLongHair, hasOpenChest, hasSkirt;
        public int side = 1;
        public float tilt = 10f;
    }

    public const int SHAMBLERS = 4, RUNNERS = 2;

    private static readonly Color SOCKET = new Color(0.05f, 0.03f, 0.04f), NAIL = new Color(0.16f, 0.12f, 0.12f), HAIR = new Color(0.1f, 0.08f, 0.09f);
    // Dark and matte, so it is never taken for the red of a warning.
    private static readonly Color BLOOD = new Color(0.27f, 0.025f, 0.03f), WET = new Color(0.4f, 0.035f, 0.04f), DRY = new Color(0.17f, 0.05f, 0.05f);
    private static readonly Color ACID = new Color(0.55f, 0.83f, 0.1f);
    private static readonly Color RUST = new Color(0.45f, 0.24f, 0.14f), STEEL = new Color(0.36f, 0.38f, 0.41f), CHROME = new Color(0.68f, 0.7f, 0.72f), CAR = new Color(0.31f, 0.115f, 0.085f), GLASS = new Color(0.62f, 0.78f, 0.78f);

    // Shared parts
    #region
    /// <summary>Skin over a bent path. Each point has a half width and a half depth.</summary>
    private static MeshKit Flesh(MeshKit kit, int sides, params (Vector3 at, float wide, float deep)[] path)
    {
        var rings = new Vector3[path.Length][];
        for (int i = 0; i < path.Length; i++)
        {
            Vector3 along = (path[Mathf.Min(i + 1, path.Length - 1)].at - path[Mathf.Max(i - 1, 0)].at).normalized;
            Vector3 right = Mathf.Abs(along.x) > 0.9f ? Vector3.forward : Vector3.ProjectOnPlane(Vector3.right, along).normalized, other = Vector3.Cross(right, along);
            rings[i] = new Vector3[sides];
            for (int side = 0; side < sides; side++)
            {
                float angle = (side + 0.5f) * 2f * Mathf.PI / sides;
                rings[i][side] = path[i].at + right * (Mathf.Cos(angle) * path[i].wide) + other * (Mathf.Sin(angle) * path[i].deep);
            }
        }
        return kit.Loft(false, rings);
    }

    private static MeshKit Spike(MeshKit kit, Vector3 from, Vector3 to, float radius, int sides = 4) => kit.Bone(from, to, radius, radius * 0.08f, sides);

    /// <summary>
    /// Around the middle of the head, in the group that is set. Black angry sockets, a torn mouth full of teeth, and a jaw that
    /// snaps while it runs.
    /// </summary>
    private static void Skull(MeshKit kit, float gape = 34f, bool hasEyes = true, float jawSize = 1f)
    {
        kit.Paint(flesh).Lathe(new Vector3(0f, 0.015f, -0.03f), new Vector3(-10f, 0f, 0f), new Vector3(0.92f, 1f, 1.25f), 8, false, new Vector2(0.08f, -0.09f), new Vector2(0.125f, -0.01f), new Vector2(0.13f, 0.07f), new Vector2(0.085f, 0.135f), new Vector2(0.025f, 0.155f));
        kit.StaysClean = true;
        // A narrow face that hollows toward the mouth.
        kit.Paint(flesh * 0.94f).Brick(new Vector3(0f, -0.01f, 0.095f), new Vector3(0.15f, 0.17f, 0.12f), 0.02f, new Vector3(-4f, 0f, 0f), 1.4f, 0.95f);
        for (int side = -1; side <= 1; side += 2)
        {
            if (isBlind)
            {
                // Grown shut, with a scar where the eye was.
                kit.Paint(flesh * 0.62f).Brick(new Vector3(side * 0.054f, 0.018f, 0.143f), new Vector3(0.082f, 0.07f, 0.026f), 0.008f, new Vector3(-4f, side * 10f, side * 16f), 0.8f);
                kit.Paint(DRY).Brick(new Vector3(side * 0.054f, 0.014f, 0.159f), new Vector3(0.062f, 0.013f, 0.008f), 0f, new Vector3(-4f, side * 10f, side * -14f));
            }
            else kit.Paint(SOCKET).Brick(new Vector3(side * 0.054f, 0.022f, 0.148f), new Vector3(0.08f, 0.074f, 0.03f), 0.004f, new Vector3(-4f, side * 10f, side * 16f), 0.72f);
            kit.Paint(flesh * 0.86f).Brick(new Vector3(side * 0.053f, 0.065f, 0.15f), new Vector3(0.105f, 0.026f, 0.05f), 0.006f, new Vector3(0f, side * 10f, side * 22f), 0.9f);
            kit.Paint(bruised).Brick(new Vector3(side * 0.077f, -0.042f, 0.128f), new Vector3(0.045f, 0.03f, 0.07f), 0.006f, new Vector3(0f, side * 14f, side * -28f));
            if (hasEyes && !isBlind) kit.Paint(eyes, 1f).Brick(new Vector3(side * 0.049f, 0.022f, 0.166f), new Vector3(0.017f, 0.014f, 0.01f), 0f, new Vector3(-4f, side * 10f, side * 20f));
        }
        kit.Paint(SOCKET).Brick(new Vector3(0f, -0.028f, 0.157f), new Vector3(0.036f, 0.04f, 0.02f), 0.002f, default, 0.3f);
        // The lip has rotted away above the teeth.
        kit.Paint(DRY).Brick(new Vector3(0f, -0.08f, 0.118f), new Vector3(0.125f, 0.034f, 0.1f), 0.006f, default, 0.95f);
        // Smeared over one cheek, never a clean edge.
        kit.Paint(BLOOD).Patch(Vector3.forward, new Vector3(0.01f, -0.066f, 0.171f), new Vector3(0.07f, -0.09f, 0.166f), new Vector3(0.088f, -0.03f, 0.166f), new Vector3(0.05f, -0.05f, 0.171f));
        kit.Paint(SOCKET * 1.5f).Brick(new Vector3(0f, -0.11f, 0.06f), new Vector3(0.115f, 0.09f, 0.1f), 0.006f);
        kit.Paint(bone);
        for (int i = -2; i <= 2; i++) Spike(kit, new Vector3(i * 0.029f, -0.085f, 0.168f - Mathf.Abs(i) * 0.01f), new Vector3(i * 0.03f, -0.145f - (i & 1) * 0.025f, 0.176f - Mathf.Abs(i) * 0.01f), 0.017f, 3);

        // The lower jaw hangs from its own joint.
        Vector3 hinge = new Vector3(0f, -0.08f, 0f), pivot = kit.ToWorld(hinge), ahead = Quaternion.Euler(gape, 0f, 0f) * Vector3.forward, up = Quaternion.Euler(gape, 0f, 0f) * Vector3.up;
        kit.Joint(0.5f, pivot.y, pivot.z);
        kit.Paint(WET * 0.8f).Brick(hinge + ahead * 0.1f * jawSize + up * 0.012f, new Vector3(0.1f, 0.03f, 0.17f * jawSize), 0.006f, new Vector3(gape, 0f, 0f), 0.85f);
        kit.Paint(flesh * 0.8f).Brick(hinge + ahead * 0.105f * jawSize - up * 0.018f, new Vector3(0.14f, 0.045f, 0.21f * jawSize), 0.012f, new Vector3(gape, 0f, 0f), 0.95f, 0.9f);
        kit.Paint(DRY * 0.8f);
        for (int i = 0; i < 3; i++)
        {
            // Runs down the chin.
            Vector3 lip = hinge + ahead * (0.207f * jawSize) + Vector3.right * ((i - 1.2f) * 0.04f);
            Spike(kit, lip + up * 0.008f, lip - up * 0.03f + Vector3.down * (i * 2 % 3 * 0.009f), 0.03f, 3);
        }
        kit.Paint(bone);
        for (int i = 0; i < 4; i++)
        {
            float x = (i - 1.5f) * 0.034f;
            Vector3 root = hinge + ahead * ((0.195f - Mathf.Abs(x) * 0.5f) * jawSize) + up * 0.004f + Vector3.right * x;
            Spike(kit, root, root + up * (0.055f + (i & 1) * 0.022f), 0.016f, 3);
        }
        // Torn cheeks between the jaws.
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 low = hinge + ahead * 0.08f + Vector3.right * (side * 0.071f);
            kit.Paint(BLOOD).Patch(Vector3.right * side, new Vector3(side * 0.074f, -0.06f, 0.02f), new Vector3(side * 0.074f, -0.07f, 0.075f), low + ahead * 0.02f, low - ahead * 0.06f);
        }
        kit.Joint(0f, 0f, 0f);
        kit.StaysClean = false;
    }

    // Bruises first, then blood over them.
    private static void Bruise(MeshKit kit, params Vector3[] spots)
    {
        foreach (Vector3 spot in spots) kit.Splash(spot, 0.2f, bruised, 0.6f);
    }

    /// <summary>Long fingers with claws, spread and hooked. Down is where the palm faces.</summary>
    private static void Claws(MeshKit kit, Vector3 wrist, Vector3 reach, Vector3 down, float size, float length, Color nails)
    {
        Vector3 across = Vector3.Cross(down, reach).normalized;
        kit.Paint(rotten * 1.15f).Bone(wrist - reach * (0.02f * size), wrist + reach * (0.09f * size), 0.045f * size, 0.055f * size, 5);
        for (int i = 0; i < 4; i++)
        {
            float spread = i - 1.5f;
            Vector3 root = wrist + reach * (0.07f * size) + across * (spread * 0.032f * size), knuckle = root + reach * (length * 0.5f) + across * (spread * 0.026f * size) - down * (0.025f * size);
            kit.Paint(rotten).Bone(root, knuckle, 0.02f * size, 0.016f * size, 3);
            kit.Paint(nails);
            Spike(kit, knuckle, knuckle + reach * (length * 0.55f) + across * (spread * 0.012f * size) + down * (length * 0.3f), 0.018f * size, 3);
        }
    }

    /// <summary>Muscle and bone from the shoulder to the claws. It goes dark toward the hand.</summary>
    private static void Arm(MeshKit kit, Vector3 shoulder, Vector3 elbow, Vector3 wrist, float thick, float claw, Color upper)
    {
        kit.Paint(upper);
        Flesh(kit, 6, (shoulder, thick * 1.15f, thick * 1.2f), (Vector3.Lerp(shoulder, elbow, 0.35f), thick * 0.95f, thick), (Vector3.Lerp(shoulder, elbow, 0.96f), thick * 0.6f, thick * 0.6f));
        kit.Joint(0.55f, elbow.y, elbow.z);
        Vector3 back = (elbow - wrist).normalized;
        kit.Paint(bone * 0.9f);
        Spike(kit, elbow, elbow + back * (thick * 1.5f), thick * 0.55f);
        kit.Paint(flesh * 0.92f);
        Vector3 cut = Vector3.Lerp(elbow, wrist, 0.55f);
        Flesh(kit, 6, (elbow, thick * 0.66f, thick * 0.66f), (Vector3.Lerp(elbow, wrist, 0.25f), thick * 0.8f, thick * 0.75f), (cut, thick * 0.6f, thick * 0.55f));
        Vector3 low = Vector3.Lerp(cut, wrist, 0.45f);
        kit.Paint(bruised);
        Flesh(kit, 6, (cut, thick * 0.61f, thick * 0.56f), (low, thick * 0.52f, thick * 0.49f));
        kit.Paint(rotten * 1.35f);
        Flesh(kit, 6, (low, thick * 0.525f, thick * 0.495f), (wrist, thick * 0.42f, thick * 0.4f));
    }

    // Dark hole with ribs across it, on a surface that faces the way the group does.
    private static void OpenRibs(MeshKit kit, Vector3 at, float wide, float high, int ribs)
    {
        kit.Paint(inside * 0.62f, insideGlow).Lathe(at, new Vector3(90f, 0f, 0f), new Vector3(1f, 0.35f, high / wide), 7, false, new Vector2(wide * 0.95f, -0.05f), new Vector2(wide, 0.03f), new Vector2(wide * 0.6f, 0.07f));
        for (int i = 0; i < ribs; i++)
        {
            float y = at.y + high * 0.75f * (1f - 2f * i / Mathf.Max(1, ribs - 1)), reach = wide * (i == 0 || i == ribs - 1 ? 0.8f : 1.05f);
            kit.Paint(bone * 0.9f);
            kit.StaysClean = true;
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 bend = new Vector3(at.x + side * reach * 0.55f, y - 0.01f, at.z + 0.055f);
                kit.Bone(new Vector3(at.x + side * reach, y + 0.015f, at.z), bend, 0.014f, 0.014f, 4);
                if ((i + side) % 3 != 0) kit.Bone(bend, new Vector3(at.x + side * 0.015f, y - 0.03f, at.z + 0.045f), 0.014f, 0.008f, 4);
            }
            kit.StaysClean = false;
        }
    }

    // Vertebrae pushing through the skin along a path.
    private static void Spine(MeshKit kit, Vector3[] path, int count, float size, Vector3 outward)
    {
        for (int i = 0; i < count; i++)
        {
            float along = i / (count - 1f) * (path.Length - 1);
            int at = Mathf.Min((int)along, path.Length - 2);
            Vector3 root = Vector3.Lerp(path[at], path[at + 1], along - at);
            float tall = size * (0.7f + 0.6f * Mathf.Sin(i / (count - 1f) * Mathf.PI));
            kit.Paint(bone * (i % 2 == 0 ? 0.95f : 0.8f));
            Spike(kit, root - outward * size * 0.4f, root + outward * tall, size * 0.5f);
        }
    }
    #endregion

    // Shamblers
    #region
    /// <summary>Starved travelers, two men and two women, hunched so far that the head leads.</summary>
    public static MeshKit Shambler(Horde horde, int look)
    {
        Take(horde);
        var kit = new MeshKit(7 + look + (int)horde * 100) { Wear = 0.1f, Prowl = 0.09f };
        Wretch who = Someone(horde, look);
        int s = who.side;
        float w = who.isFemale ? 0.88f : 1f;

        for (int side = -1; side <= 1; side += 2)
        {
            // The leg on the short side is dead weight: it trails, turned out, and hardly bends.
            bool isDragged = side == -s;
            Vector3 hip = new Vector3(side * 0.1f * w, 0.92f, -0.03f), knee = isDragged ? new Vector3(side * 0.16f, 0.5f, -0.02f) : new Vector3(side * 0.16f, 0.52f, 0.17f), ankle = isDragged ? new Vector3(side * 0.24f, 0.12f, -0.27f) : new Vector3(side * 0.15f, 0.12f, -0.02f);
            kit.At(Vector3.zero).Limb(side * (isDragged ? 0.55f : 1.05f), hip.y, hip.z).Habit(isDragged ? 0.5f : 0f);
            bool isBare = who.hasSkirt;
            kit.Paint(isBare ? flesh * 0.95f : who.legs);
            Flesh(kit, 6, (hip, 0.1f * w, 0.115f), (Vector3.Lerp(hip, knee, 0.5f), 0.08f, 0.09f), (knee, 0.058f, 0.065f));
            kit.Joint(isDragged ? -0.15f : -0.8f, knee.y, knee.z);
            if (!isBare) kit.Paint(who.legs * 0.7f).Tatters(knee + Vector3.up * 0.05f, 0.078f, 0.085f, 0.24f, 7, 1.15f, 0.1f);
            kit.Paint(flesh * 0.9f);
            Vector3 shin = Vector3.Lerp(knee, ankle, 0.6f);
            Flesh(kit, 6, (knee, 0.058f, 0.065f), (Vector3.Lerp(knee, ankle, 0.25f), 0.052f, 0.066f), (shin, 0.042f, 0.046f));
            kit.Paint(rotten * 1.25f);
            Flesh(kit, 6, (shin, 0.043f, 0.047f), (ankle, 0.034f, 0.036f));
            float turn = isDragged ? side * 55f : side * 10f;
            Vector3 toes = Quaternion.Euler(0f, turn, 0f) * Vector3.forward;
            kit.Paint(rotten).Bone(ankle, new Vector3(ankle.x, 0.045f, ankle.z) + toes * 0.13f, 0.045f, 0.055f, 5);
            for (int toe = -1; toe <= 1; toe++) Spike(kit.Paint(NAIL), new Vector3(ankle.x, 0.045f, ankle.z) + toes * 0.12f + Vector3.Cross(Vector3.up, toes) * (toe * 0.034f), new Vector3(ankle.x, 0.01f, ankle.z) + toes * 0.24f + Vector3.Cross(Vector3.up, toes) * (toe * 0.05f), 0.024f, 3);
        }

        // Pelvis, a waist with nothing left in it, and a ribcage that hangs forward.
        kit.At(Vector3.zero).Limb(0f);
        Vector3 waist = new Vector3(0f, 1.06f, -0.03f), chest = new Vector3(s * 0.01f, 1.3f, 0.05f), high = new Vector3(s * 0.02f, 1.45f, 0.1f), nape = new Vector3(s * 0.02f, 1.53f, 0.2f);
        kit.Paint(who.hasSkirt ? who.cloth * 0.85f : who.legs * 0.9f);
        Flesh(kit, 8, (new Vector3(0f, 0.84f, -0.03f), 0.13f * w, 0.1f), (new Vector3(0f, 0.93f, -0.04f), 0.165f * w, 0.125f), (new Vector3(0f, 1f, -0.035f), 0.13f * w, 0.1f));
        kit.Paint(flesh * 0.88f);
        Flesh(kit, 8, (new Vector3(0f, 0.97f, -0.035f), 0.115f * w, 0.09f), (waist, 0.1f * w, 0.08f), (Vector3.Lerp(waist, chest, 0.45f), 0.145f * w, 0.115f));
        kit.Paint(flesh);
        Flesh(kit, 8, (Vector3.Lerp(waist, chest, 0.4f), 0.14f * w, 0.115f), (chest, 0.2f * w, 0.155f), (high, 0.215f * w, 0.15f), (nape, 0.11f, 0.1f));
        Spine(kit, new[] { new Vector3(0f, 1f, -0.12f), new Vector3(0f, 1.24f, -0.09f), new Vector3(s * 0.02f, 1.46f, -0.02f), new Vector3(s * 0.02f, 1.6f, 0.12f) }, 7, 0.07f, new Vector3(0f, 0.5f, -0.87f));
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = 0; i < 3; i++) kit.Paint(bruised * 1.2f).Bone(new Vector3(side * 0.185f * w, 1.24f + i * 0.075f, 0.0f), new Vector3(side * 0.07f * w, 1.2f + i * 0.075f, 0.2f), 0.017f, 0.013f, 3);
            kit.Paint(flesh * 0.95f).Bone(new Vector3(side * 0.03f, 1.49f, 0.22f), new Vector3(side * 0.22f * w, 1.5f, 0.1f), 0.025f, 0.022f, 4);
        }
        if (who.hasOpenChest) OpenRibs(kit, new Vector3(-s * 0.05f, 1.27f, 0.17f), 0.105f, 0.13f, 4);

        if (who.hasShirt)
        {
            // Hangs off one shoulder, soaked and torn open in front.
            kit.Paint(who.cloth);
            Flesh(kit, 8, (new Vector3(0f, 1.13f, -0.015f), 0.155f * w, 0.125f), (chest + Vector3.back * 0.025f, 0.222f * w, 0.165f), (high + Vector3.back * 0.02f, 0.235f * w, 0.155f), (nape + new Vector3(0f, 0.01f, -0.05f), 0.13f, 0.1f));
            kit.Paint(who.cloth * 0.72f).Tatters(new Vector3(0f, 1.15f, -0.01f), 0.165f * w, 0.135f, 0.3f, 9, 1.2f, 0.12f);
        }
        else kit.Paint(who.cloth * 0.8f).Tatters(new Vector3(0f, 1f, -0.035f), 0.14f * w, 0.115f, 0.22f, 8, 1.2f, 0.3f);
        if (who.hasSkirt) kit.Paint(who.cloth * 0.75f).Tatters(new Vector3(0f, 0.92f, -0.04f), 0.18f * w, 0.15f, 0.42f, 10, 1.35f, 0.08f);

        // The long arm nearly drags its claws. The other is drawn up like a mantis, ready to strike.
        (Vector3 farShoulder, Vector3 farElbow, Vector3 farWrist) = FarArm(s, w);
        OnFarArm(kit, s, false);
        Arm(kit, farShoulder, farElbow, farWrist, 0.085f, 0.2f, who.hasShirt ? who.cloth * 0.9f : flesh);
        Claws(kit, farWrist, new Vector3(-s * 0.1f, -0.8f, 0.6f).normalized, new Vector3(0f, -0.6f, -0.8f), 1.25f, 0.24f, NAIL);
        (Vector3 nearShoulder, Vector3 nearElbow, Vector3 nearWrist) = NearArm(s, w);
        OnNearArm(kit, s, false);
        Arm(kit, nearShoulder, nearElbow, nearWrist, 0.07f, 0.2f, flesh);
        Claws(kit, nearWrist, new Vector3(s * 0.15f, -0.25f, 0.95f).normalized, Vector3.down, 1.1f, 0.2f, NAIL);

        // Neck and head swing on their own.
        Vector3 head = Head(s);
        OnHead(kit, s, who.tilt).At(Vector3.zero);
        kit.Paint(flesh * 0.86f);
        Flesh(kit, 6, (nape + new Vector3(0f, -0.03f, -0.04f), 0.09f, 0.085f), (Vector3.Lerp(nape, head, 0.55f), 0.06f, 0.065f), (head + new Vector3(0f, -0.02f, -0.04f), 0.07f, 0.07f));
        OnHead(kit, s, who.tilt);
        Skull(kit, horde == Horde.Siren ? 58f : 36f);
        if (who.hasLongHair) LongHair(kit, s);
        else if (look == 0 && horde != Horde.Tanker) kit.Paint(HAIR).Brick(new Vector3(-s * 0.05f, 0.1f, -0.09f), new Vector3(0.12f, 0.09f, 0.16f), 0.02f, new Vector3(-30f, 0f, s * 20f), 0.6f, 0.6f);

        // It has fed: from the mouth down the chest, and up both arms.
        Bruise(kit, farElbow, new Vector3(-s * 0.2f, 1.4f, 0f), new Vector3(s * 0.1f, 1.1f, 0.05f), new Vector3(s * 0.1f, 1.68f, 0.36f));
        kit.Splash(new Vector3(0f, 1.36f, 0.24f), 0.2f, BLOOD).Splash(new Vector3(s * 0.08f, 1.12f, 0.14f), 0.17f, DRY);
        kit.Splash(farWrist + new Vector3(0f, -0.08f, 0.06f), 0.2f, BLOOD, 0.7f).Splash(nearWrist + new Vector3(0f, 0f, 0.1f), 0.18f, BLOOD, 0.7f).Splash(new Vector3(-s * 0.12f, 0.62f, 0.12f), 0.16f, DRY);
        MarkShambler(kit, horde, look, s, w, who.tilt);
        return kit;
    }

    // Wet strands over the face, with one eye left free.
    private static void LongHair(MeshKit kit, int s)
    {
        kit.Paint(HAIR).Lathe(new Vector3(0f, 0.035f, -0.04f), new Vector3(-22f, 0f, 0f), new Vector3(1f, 1f, 1.25f), 7, false, new Vector2(0.142f, -0.03f), new Vector2(0.135f, 0.07f), new Vector2(0.08f, 0.135f), new Vector2(0.02f, 0.15f));
        for (int i = 0; i < 6; i++)
        {
            float x = (i - 2.5f) * 0.048f, length = 0.26f + (i * 5 % 4) * 0.06f;
            kit.Paint(HAIR * (i % 2 == 0 ? 1.4f : 1f)).Brick(new Vector3(x, -0.08f, -0.13f), new Vector3(0.055f, length, 0.035f), 0.004f, new Vector3(18f, 0f, x * 60f), 1f, 1f);
        }
        kit.Paint(HAIR * 1.2f).Brick(new Vector3(s * 0.1f, -0.05f, 0.13f), new Vector3(0.05f, 0.34f, 0.03f), 0.004f, new Vector3(6f, 0f, s * 5f));
        kit.Paint(HAIR).Brick(new Vector3(s * 0.06f, 0f, 0.175f), new Vector3(0.04f, 0.26f, 0.02f), 0.004f, new Vector3(4f, 0f, s * -4f));
        kit.Brick(new Vector3(s * -0.13f, -0.08f, 0.08f), new Vector3(0.035f, 0.36f, 0.06f), 0.004f, new Vector3(0f, 0f, s * -4f));
    }

    #endregion

    /// <summary>
    /// The pale freak. It runs like a spider: the body slung low between bent limbs, elbows and knees higher than its back, a
    /// long neck and a jaw that never closes.
    /// </summary>
    public static MeshKit Runner(Horde horde, int look)
    {
        Take(horde);
        var kit = new MeshKit(40 + look + (int)horde * 100) { Wear = 0.1f, Pace = 2.3f, Prowl = -0.13f };
        int s = look == 0 ? 1 : -1;
        Color skin = flesh * 1.1f;

        for (int side = -1; side <= 1; side += 2)
        {
            // Hind legs, folded up past the hips and dug in far behind. Left and right follow each other closely, as in a gallop.
            Vector3 hip = new Vector3(side * 0.13f, 0.82f, -0.42f), knee = new Vector3(side * 0.45f, 1.16f + side * s * 0.05f, -0.34f), ankle = new Vector3(side * 0.42f, 0.24f, -0.68f), foot = new Vector3(side * 0.46f, 0.05f, -0.5f);
            kit.At(Vector3.zero).Limb(-1f, hip.y, hip.z).Habit(side == s ? 0f : 0.6f);
            kit.Paint(skin);
            Flesh(kit, 6, (hip, 0.085f, 0.1f), (Vector3.Lerp(hip, knee, 0.45f), 0.078f, 0.088f), (knee, 0.045f, 0.05f));
            kit.Joint(-0.55f, knee.y, knee.z);
            Spike(kit.Paint(bone), knee - Vector3.up * 0.05f, knee + new Vector3(side * 0.05f, 0.14f, -0.02f), 0.045f);
            kit.Paint(skin * 0.95f);
            Vector3 shin = Vector3.Lerp(knee, ankle, 0.6f);
            Flesh(kit, 6, (knee, 0.047f, 0.05f), (Vector3.Lerp(knee, ankle, 0.22f), 0.05f, 0.062f), (shin, 0.035f, 0.036f));
            kit.Paint(rotten * 1.3f);
            Flesh(kit, 5, (shin, 0.036f, 0.037f), (ankle, 0.03f, 0.032f), (foot, 0.045f, 0.03f));
            for (int toe = -1; toe <= 1; toe++) Spike(kit.Paint(NAIL), foot + Vector3.right * (toe * 0.03f), foot + new Vector3(toe * 0.07f, -0.04f, 0.17f), 0.024f, 3);

            // Arms as long as the whole body, thrown out ahead.
            Vector3 shoulder = new Vector3(side * 0.18f, 0.9f, 0.3f), elbow = new Vector3(side * 0.56f, 1.24f - side * s * 0.06f, 0.34f), wrist = new Vector3(side * (side == s ? 0.4f : 0.52f), 0.09f, side == s ? 0.95f : 0.72f);
            kit.Limb(1f, shoulder.y, shoulder.z).Habit(side == s ? 0.35f : 1.1f, 0.2f);
            kit.Paint(skin);
            Flesh(kit, 6, (shoulder, 0.09f, 0.1f), (Vector3.Lerp(shoulder, elbow, 0.4f), 0.075f, 0.08f), (elbow, 0.042f, 0.045f));
            kit.Joint(0.6f, elbow.y, elbow.z);
            Spike(kit.Paint(bone), elbow - Vector3.up * 0.05f, elbow + new Vector3(side * 0.08f, 0.16f, -0.05f), 0.045f);
            kit.Paint(skin * 0.95f);
            Vector3 cut = Vector3.Lerp(elbow, wrist, 0.55f);
            Flesh(kit, 6, (elbow, 0.045f, 0.047f), (Vector3.Lerp(elbow, wrist, 0.22f), 0.055f, 0.058f), (cut, 0.037f, 0.038f));
            kit.Paint(rotten * 1.3f);
            Flesh(kit, 6, (Vector3.Lerp(cut, wrist, 0.3f), 0.0365f, 0.037f), (wrist, 0.03f, 0.03f));
            kit.Paint(bruised);
            Flesh(kit, 6, (cut, 0.037f, 0.038f), (Vector3.Lerp(cut, wrist, 0.34f), 0.036f, 0.037f));
            Claws(kit, wrist + new Vector3(0f, -0.01f, 0f), new Vector3(side * 0.15f, 0f, 1f).normalized, Vector3.down, 1.3f, 0.2f, NAIL);
        }

        // Slung low: narrow hips, no belly at all, and a keel of a chest.
        kit.At(Vector3.zero).Limb(0f);
        kit.Paint(skin * 0.92f);
        Flesh(kit, 8, (new Vector3(0f, 0.8f, -0.54f), 0.08f, 0.07f), (new Vector3(0f, 0.85f, -0.42f), 0.14f, 0.11f), (new Vector3(0f, 0.93f, -0.2f), 0.085f, 0.07f), (new Vector3(0f, 0.93f, -0.04f), 0.12f, 0.12f));
        kit.Paint(skin);
        Flesh(kit, 8, (new Vector3(0f, 0.93f, -0.08f), 0.115f, 0.115f), (new Vector3(0f, 0.9f, 0.1f), 0.185f, 0.19f), (new Vector3(0f, 0.91f, 0.28f), 0.19f, 0.165f), (new Vector3(0f, 0.95f, 0.42f), 0.1f, 0.095f));
        for (int side = -1; side <= 1; side += 2)
        for (int i = 0; i < 4; i++) kit.Paint(bruised * 1.15f).Bone(new Vector3(side * 0.06f, 1.06f - i * 0.004f, i * 0.09f - 0.03f), new Vector3(side * 0.19f, 0.86f, i * 0.09f + 0.02f), 0.016f, 0.016f, 3);
        Spine(kit, new[] { new Vector3(0f, 0.9f, -0.52f), new Vector3(0f, 1f, -0.2f), new Vector3(0f, 1.07f, 0.1f), new Vector3(0f, 1.05f, 0.36f) }, 9, 0.085f, new Vector3(0f, 0.94f, -0.34f));
        // Raw where the skin did not grow along.
        kit.Paint(inside * 0.7f, insideGlow).Lathe(new Vector3(s * 0.15f, 0.96f, 0.14f), new Vector3(0f, 0f, -s * 62f), new Vector3(1f, 0.6f, 1.5f), 7, false, new Vector2(0.075f, -0.02f), new Vector2(0.085f, 0.03f), new Vector2(0.05f, 0.055f));
        kit.Paint(horde != Horde.Roadblock ? rags * 0.8f : look == 0 ? new Color(0.27f, 0.29f, 0.36f) : new Color(0.4f, 0.2f, 0.17f)).Tatters(new Vector3(0f, 0.9f, -0.42f), 0.155f, 0.13f, 0.26f, 8, 1.25f, 0.15f);

        // The neck stretches toward the next meal, and the head whips from side to side.
        Vector3 nape = new Vector3(0f, 0.96f, 0.38f), head = new Vector3(0f, 1.2f, 0.8f);
        OnRunnerHead(kit, s).At(Vector3.zero);
        kit.Paint(skin * 0.9f);
        Flesh(kit, 6, (nape, 0.085f, 0.085f), (Vector3.Lerp(nape, head, 0.5f) + Vector3.up * 0.04f, 0.055f, 0.06f), (head + new Vector3(0f, -0.02f, -0.06f), 0.07f, 0.07f));
        OnRunnerHead(kit, s);
        Skull(kit, 46f, true, 1.25f);
        if (look == 1 && horde != Horde.Tanker && horde != Horde.Wardens) for (int i = 0; i < 5; i++) kit.Paint(HAIR * (1f + i % 2 * 0.4f)).Brick(new Vector3((i - 2) * 0.05f, 0.06f - Mathf.Abs(i - 2) * 0.02f, -0.24f), new Vector3(0.04f, 0.02f, 0.3f + i * 3 % 4 * 0.05f), 0.003f, new Vector3(-16f, (i - 2) * 9f, 0f));

        Bruise(kit, new Vector3(0.3f, 1.1f, 0.3f), new Vector3(-0.3f, 1.05f, -0.4f), new Vector3(0f, 1f, 0.05f), new Vector3(0.4f, 0.9f, -0.5f), new Vector3(-0.5f, 0.85f, 0.45f), head + new Vector3(0f, 0.12f, -0.1f));
        kit.Splash(new Vector3(0f, 0.9f, 0.44f), 0.2f, BLOOD).Splash(new Vector3(0f, 1.05f, 0.62f), 0.12f, BLOOD).Splash(new Vector3(s * 0.4f, 0.12f, 1f), 0.24f, BLOOD, 0.7f).Splash(new Vector3(-s * 0.52f, 0.12f, 0.8f), 0.2f, BLOOD, 0.7f);

        MarkRunner(kit, horde, look, s);
        return kit;
    }

    /// <summary>
    /// A wall of muscle that walks on its fists. The ribs have burst open into a second mouth, the head hangs low in front of
    /// the shoulders, and what its boss left behind has grown into its back.
    /// </summary>
    public static MeshKit Heavy(Horde horde)
    {
        Take(horde);
        var kit = new MeshKit(60 + (int)horde * 100) { Wear = 0.1f, Pace = 1.35f, Prowl = -0.055f };
        Color skin = flesh * 0.92f;
        for (int side = -1; side <= 1; side += 2)
        {
            // Short bowed legs that only follow.
            Vector3 hip = new Vector3(side * 0.2f, 0.74f, -0.3f), knee = new Vector3(side * 0.35f, 0.44f, -0.06f), ankle = new Vector3(side * 0.32f, 0.1f, -0.3f);
            kit.At(Vector3.zero).Limb(side * 0.6f, hip.y, hip.z).Habit(0.5f);
            kit.Paint(trousers);
            Flesh(kit, 7, (hip, 0.17f, 0.2f), (Vector3.Lerp(hip, knee, 0.5f), 0.155f, 0.17f), (knee, 0.11f, 0.12f));
            kit.Joint(-0.4f, knee.y, knee.z);
            kit.Paint(trousers * 0.73f).Tatters(knee + Vector3.up * 0.04f, 0.125f, 0.13f, 0.2f, 8, 1.15f, 0.1f);
            kit.Paint(skin * 0.8f);
            Flesh(kit, 7, (knee, 0.11f, 0.12f), (Vector3.Lerp(knee, ankle, 0.35f), 0.105f, 0.12f), (ankle, 0.075f, 0.08f));
            kit.Paint(rotten).Brick(new Vector3(side * 0.33f, 0.055f, -0.2f), new Vector3(0.2f, 0.11f, 0.32f), 0.03f, new Vector3(0f, side * 16f, 0f), 0.8f, 0.7f, new Vector2(0f, -0.04f));
            for (int toe = -1; toe <= 1; toe++) Spike(kit.Paint(NAIL), new Vector3(side * 0.36f + toe * 0.06f, 0.05f, -0.07f), new Vector3(side * 0.38f + toe * 0.075f, 0.01f, 0.06f), 0.035f, 3);

            // Arms like tree trunks, down to the road.
            bool isGiant = side == 1;
            float big = isGiant ? 1.14f : 1f;
            Vector3 shoulder = new Vector3(side * 0.47f, 1.46f, 0.1f), elbow = new Vector3(side * 0.7f, 0.86f, 0.1f), fist = new Vector3(side * 0.6f, 0.2f, 0.46f);
            kit.Limb(-side * 0.55f, shoulder.y, shoulder.z).Habit(0f, 0.5f);
            kit.Paint(skin);
            Flesh(kit, 8, (shoulder + new Vector3(-side * 0.06f, 0.2f, -0.02f), 0.12f, 0.13f), (shoulder + new Vector3(side * 0.03f, 0.08f, 0f), 0.23f * big, 0.25f * big), (Vector3.Lerp(shoulder, elbow, 0.35f), 0.2f * big, 0.22f * big), (Vector3.Lerp(shoulder, elbow, 0.75f), 0.135f, 0.15f), (elbow, 0.125f, 0.13f));
            kit.Joint(0.3f, elbow.y, elbow.z);
            for (int i = 0; i < 3; i++) Spike(kit.Paint(bone * (1f - i * 0.07f)), Vector3.Lerp(elbow, fist, i * 0.2f) + new Vector3(side * 0.05f, 0f, -0.06f), Vector3.Lerp(elbow, fist, i * 0.2f) + new Vector3(side * 0.2f, 0.06f, -0.24f + i * 0.02f), 0.06f, 5);
            kit.Paint(skin * 0.92f);
            Vector3 cut = Vector3.Lerp(elbow, fist, 0.55f);
            Flesh(kit, 8, (elbow, 0.13f, 0.135f), (Vector3.Lerp(elbow, fist, 0.3f), 0.185f * big, 0.18f * big), (cut, 0.17f * big, 0.165f * big));
            kit.Paint(rotten * 1.3f);
            Vector3 low = Vector3.Lerp(elbow, fist, 0.75f);
            Flesh(kit, 8, (low, 0.15f * big, 0.146f * big), (fist + new Vector3(0f, -0.02f, 0f), 0.115f * big, 0.115f * big));
            kit.Paint(bruised);
            Flesh(kit, 8, (cut, 0.171f * big, 0.166f * big), (low, 0.149f * big, 0.145f * big));
            // Knuckles on the road, claws curled forward.
            kit.Paint(rotten).Box(new Vector3(fist.x, 0.14f, fist.z + 0.03f), new Vector3(0.3f, 0.26f, 0.26f) * big, 0.06f, new Vector3(-10f, 0f, 0f), 0.85f, 0.85f);
            for (int i = 0; i < 4; i++)
            {
                Vector3 root = new Vector3(fist.x + (i - 1.5f) * 0.075f * big, 0.09f, fist.z + 0.14f);
                kit.Paint(rotten * 1.2f).Bone(root + new Vector3(0f, 0.09f, -0.03f), root + new Vector3(0f, 0f, 0.07f), 0.045f, 0.04f, 4);
                Spike(kit.Paint(bone * 0.75f), root + new Vector3(0f, 0.01f, 0.05f), root + new Vector3((i - 1.5f) * 0.02f, -0.07f, 0.26f), 0.036f, 4);
            }
        }

        // The body rises from narrow hips to a hump above everything else.
        kit.At(Vector3.zero).Limb(0f);
        kit.Paint(trousers);
        Flesh(kit, 9, (new Vector3(0f, 0.6f, -0.34f), 0.2f, 0.15f), (new Vector3(0f, 0.74f, -0.3f), 0.28f, 0.23f), (new Vector3(0f, 0.86f, -0.24f), 0.27f, 0.22f));
        kit.Paint(skin * 0.9f);
        Flesh(kit, 10, (new Vector3(0f, 0.8f, -0.25f), 0.25f, 0.21f), (new Vector3(0f, 0.95f, -0.14f), 0.3f, 0.26f), (new Vector3(0f, 1.15f, -0.03f), 0.41f, 0.32f));
        kit.Paint(skin);
        Flesh(kit, 10, (new Vector3(0f, 1.12f, -0.04f), 0.4f, 0.32f), (new Vector3(0f, 1.36f, 0.04f), 0.5f, 0.35f), (new Vector3(0f, 1.58f, 0.02f), 0.46f, 0.32f), (new Vector3(0f, 1.74f, -0.06f), 0.3f, 0.22f), (new Vector3(0f, 1.8f, -0.1f), 0.12f, 0.1f));
        for (int side = -1; side <= 1; side += 2)
        {
            // Slabs of muscle over the chest and the neck.
            kit.Paint(skin * 1.03f).Box(new Vector3(side * 0.27f, 1.36f, 0.27f), new Vector3(0.32f, 0.26f, 0.18f), 0.07f, new Vector3(-14f, side * 20f, side * 10f), 0.95f, 0.8f);
            // Veins as thick as fingers.
            kit.Paint(rotten * 1.6f);
            Vector3[] vein = { new Vector3(side * 0.16f, 1.68f, 0.24f), new Vector3(side * 0.3f, 1.68f, 0.23f), new Vector3(side * 0.42f, 1.62f, 0.31f), new Vector3(side * 0.53f, 1.62f, 0.33f), new Vector3(side * 0.58f, 1.48f, 0.35f) };
            for (int i = 0; i < vein.Length - 1; i++) kit.Bone(vein[i], vein[i + 1], 0.02f, 0.017f, 3);
            kit.Paint(skin * 0.96f);
            Flesh(kit, 6, (new Vector3(side * 0.09f, 1.52f, 0.36f), 0.07f, 0.08f), (new Vector3(side * 0.2f, 1.66f, 0.16f), 0.11f, 0.12f), (new Vector3(side * 0.38f, 1.62f, 0.02f), 0.09f, 0.1f));
        }

        // The ribcage has split down the middle, and the ribs close like teeth.
        kit.Paint(inside * 0.55f, insideGlow).Lathe(new Vector3(0f, 1.02f, 0.2f), new Vector3(78f, 0f, 0f), new Vector3(0.75f, 0.6f, 1.25f), 9, false, new Vector2(0.24f, -0.06f), new Vector2(0.25f, 0.08f), new Vector2(0.17f, 0.15f));
        for (int side = -1; side <= 1; side += 2)
        for (int i = 0; i < 5; i++)
        {
            float y = 1.26f - i * 0.115f, wide = 0.2f + Mathf.Sin((i + 0.6f) / 5f * Mathf.PI) * 0.06f, z = 0.3f - i * 0.03f;
            Vector3 bend = new Vector3(side * wide * 0.72f, y - 0.01f, z + 0.16f);
            kit.StaysClean = true;
            kit.Paint(bone * 0.92f).Bone(new Vector3(side * wide, y + 0.03f, z - 0.02f), bend, 0.034f, 0.03f, 4);
            Spike(kit, bend, new Vector3(side * 0.025f, y - 0.05f, z + 0.17f), 0.031f);
            kit.StaysClean = false;
        }
        Spine(kit, new[] { new Vector3(0f, 0.95f, -0.38f), new Vector3(0f, 1.36f, -0.3f), new Vector3(0f, 1.66f, -0.24f), new Vector3(0f, 1.8f, -0.06f) }, 7, 0.17f, new Vector3(0f, 0.6f, -0.8f));

        // The head hangs in front, small eyes under a heavy brow, and a jaw that could take an arm off.
        OnHeavyHead(kit).At(Vector3.zero);
        kit.Paint(skin * 0.9f);
        Flesh(kit, 7, (new Vector3(0f, 1.54f, 0.2f), 0.2f, 0.19f), (new Vector3(0f, 1.56f, 0.5f), 0.12f, 0.12f));
        OnHeavyHead(kit);
        Skull(kit, 38f, true, 1.35f);
        // Bone has broken through the scalp on one side.
        for (int i = 0; i < 3; i++) Spike(kit.Paint(bone * 0.85f), new Vector3(0.06f + i * 0.02f, 0.1f - i * 0.02f, 0.06f - i * 0.06f), new Vector3(0.1f + i * 0.04f, 0.2f - i * 0.02f, -0.02f - i * 0.09f), 0.032f, 4);

        Bruise(kit, new Vector3(0.55f, 1.55f, 0.2f), new Vector3(-0.68f, 1.15f, 0.2f), new Vector3(0.72f, 0.9f, 0.2f), new Vector3(0.2f, 1.72f, 0f), new Vector3(-0.3f, 1.2f, 0.3f), new Vector3(-0.68f, 0.7f, 0.3f));
        kit.Splash(new Vector3(0f, 1.02f, 0.3f), 0.27f, BLOOD, 0.75f).Splash(new Vector3(0.62f, 0.12f, 0.62f), 0.32f, BLOOD, 0.7f).Splash(new Vector3(-0.6f, 0.12f, 0.62f), 0.26f, BLOOD, 0.7f).Splash(new Vector3(0.66f, 0.65f, 0.3f), 0.16f, BLOOD, 0.8f).Splash(new Vector3(-0.15f, 0.75f, 0.05f), 0.24f, DRY);

        MarkHeavy(kit, horde);
        return kit;
    }

    /// <summary>
    /// Tall and starved, held upright by the pressure in its throat. The neck has torn from the collar to the chin around a sac
    /// of glowing acid, and the head whips as it retches.
    /// </summary>
    public static MeshKit Spitter(Horde horde)
    {
        Take(horde);
        var kit = new MeshKit(80 + (int)horde * 100) { Wear = 0.1f, Pace = 1.2f, Prowl = 0.06f };
        Color skin = flesh * 0.98f;
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 hip = new Vector3(side * 0.09f, 1f, 0f), knee = new Vector3(side * 0.17f, 0.56f, 0.13f), ankle = new Vector3(side * 0.13f, 0.11f, -0.08f);
            kit.At(Vector3.zero).Limb(side * 0.9f, hip.y, hip.z).Habit(0f, 0f, 0f, 0.03f);
            kit.Paint(skin * 0.95f);
            Flesh(kit, 6, (hip, 0.075f, 0.085f), (Vector3.Lerp(hip, knee, 0.5f), 0.052f, 0.06f), (knee, 0.055f, 0.06f));
            kit.Joint(-0.7f, knee.y, knee.z);
            Spike(kit.Paint(bone), knee, knee + new Vector3(side * 0.02f, 0.06f, 0.12f), 0.045f);
            Vector3 shin = Vector3.Lerp(knee, ankle, 0.55f);
            kit.Paint(skin * 0.9f);
            Flesh(kit, 6, (knee, 0.052f, 0.056f), (shin, 0.036f, 0.042f));
            kit.Paint(rotten * 1.25f);
            Flesh(kit, 6, (shin, 0.037f, 0.043f), (ankle, 0.03f, 0.032f));
            kit.Paint(rotten).Bone(ankle, new Vector3(ankle.x + side * 0.02f, 0.04f, 0.07f), 0.04f, 0.05f, 5);
            for (int toe = -1; toe <= 1; toe++) Spike(kit.Paint(NAIL), new Vector3(ankle.x + side * 0.02f + toe * 0.034f, 0.045f, 0.06f), new Vector3(ankle.x + side * 0.03f + toe * 0.05f, 0.01f, 0.19f), 0.022f, 3);

            // Arms bent back like wings, claws open.
            Vector3 shoulder = new Vector3(side * 0.21f, 1.55f, -0.02f), elbow = new Vector3(side * 0.5f, 1.27f, -0.22f), wrist = new Vector3(side * 0.48f, 0.92f, 0.16f);
            kit.Limb(side * 0.4f, shoulder.y, shoulder.z).Habit(side * 0.8f, 0.6f, 0f, 0.1f);
            Arm(kit, shoulder, elbow, wrist, 0.062f, 0.2f, skin);
            Claws(kit, wrist, new Vector3(-side * 0.1f, -0.6f, 0.8f).normalized, new Vector3(0f, -0.8f, -0.6f), 1.2f, 0.26f, NAIL);
        }

        kit.At(Vector3.zero).Limb(0f);
        kit.Paint(rags * 0.8f);
        Flesh(kit, 8, (new Vector3(0f, 0.92f, 0f), 0.14f, 0.11f), (new Vector3(0f, 1.02f, -0.01f), 0.15f, 0.115f), (new Vector3(0f, 1.12f, -0.02f), 0.1f, 0.08f));
        kit.Paint(rags * 0.7f).Tatters(new Vector3(0f, 1.03f, -0.01f), 0.155f, 0.125f, 0.5f, 11, 1.45f, 0.1f);
        kit.Paint(skin * 0.9f);
        Flesh(kit, 8, (new Vector3(0f, 1.05f, -0.015f), 0.095f, 0.08f), (new Vector3(0f, 1.18f, -0.03f), 0.09f, 0.075f), (new Vector3(0f, 1.32f, -0.01f), 0.15f, 0.125f));
        kit.Paint(skin);
        Flesh(kit, 8, (new Vector3(0f, 1.3f, -0.015f), 0.148f, 0.125f), (new Vector3(0f, 1.46f, 0.01f), 0.19f, 0.14f), (new Vector3(0f, 1.58f, 0f), 0.17f, 0.11f), (new Vector3(0f, 1.64f, -0.02f), 0.08f, 0.07f));
        for (int side = -1; side <= 1; side += 2)
        for (int i = 0; i < 4; i++) kit.Paint(bruised * 1.2f).Bone(new Vector3(side * 0.165f, 1.3f + i * 0.06f, 0.02f), new Vector3(side * 0.04f, 1.26f + i * 0.06f, 0.145f), 0.015f, 0.012f, 3);
        Spine(kit, new[] { new Vector3(0f, 1.05f, -0.1f), new Vector3(0f, 1.4f, -0.13f), new Vector3(0f, 1.64f, -0.09f) }, 6, 0.075f, new Vector3(0f, 0.3f, -0.95f));
        kit.Paint(rags).Patch(Vector3.forward, new Vector3(-0.17f, 1.15f, 0.13f), new Vector3(0.05f, 1.12f, 0.135f), new Vector3(-0.02f, 1.3f, 0.155f), new Vector3(-0.1f, 1.56f, 0.15f), new Vector3(-0.19f, 1.57f, 0.12f));

        // The sac: dim at the edge, burning in the middle, between flaps of torn skin.
        Vector3 nape = new Vector3(0f, 1.62f, 0f);
        OnSpitterHead(kit).At(Vector3.zero);
        kit.At(new Vector3(0f, 1.7f, 0.1f), new Vector3(66f, 0f, 0f));
        kit.Paint(WET * 0.6f).Lathe(Vector3.zero, default, new Vector3(1f, 1f, 1.35f), 9, false, new Vector2(0.1f, -0.1f), new Vector2(0.15f, 0f));
        kit.Paint(ACID * 0.45f, 0.05f).Lathe(Vector3.zero, default, new Vector3(1f, 1f, 1.35f), 9, false, new Vector2(0.15f, 0f), new Vector2(0.14f, 0.07f));
        kit.Paint(ACID * 0.8f, 0.22f).Lathe(Vector3.zero, default, new Vector3(1f, 1f, 1.35f), 9, false, new Vector2(0.14f, 0.07f), new Vector2(0.085f, 0.125f), new Vector2(0.02f, 0.14f));
        kit.At(Vector3.zero);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(ACID * 0.6f, 0.12f).Lathe(new Vector3(side * 0.13f, 1.6f, 0.14f), new Vector3(60f, side * 30f, 0f), Vector3.one, 6, false, new Vector2(0.05f, -0.03f), new Vector2(0.045f, 0.03f), new Vector2(0.015f, 0.05f));
            for (int i = 0; i < 3; i++) Spike(kit.Paint(i % 2 == 0 ? skin * 0.85f : BLOOD), new Vector3(side * 0.12f, 1.6f + i * 0.09f, 0.08f), new Vector3(side * (0.21f - i * 0.02f), 1.62f + i * 0.1f, 0.22f), 0.045f, 4);
            kit.Paint(WET * 0.8f).Bone(new Vector3(side * 0.09f, 1.6f, 0.02f), new Vector3(side * 0.06f, 1.88f, 0.06f), 0.035f, 0.028f, 4);
        }
        kit.Paint(skin * 0.85f);
        Flesh(kit, 6, (nape, 0.075f, 0.07f), (new Vector3(0f, 1.76f, -0.05f), 0.06f, 0.055f), (new Vector3(0f, 1.94f, 0.03f), 0.07f, 0.07f));

        OnSpitterHead(kit);
        Skull(kit, 56f, true, 1.2f);
        kit.Paint(ACID, 0.9f).Brick(new Vector3(0f, -0.115f, 0.07f), new Vector3(0.09f, 0.07f, 0.09f), 0.01f);
        for (int i = 0; i < 4; i++) kit.Paint(HAIR * (1.6f + i % 2)).Brick(new Vector3((i - 1.5f) * 0.05f, -0.04f, -0.15f), new Vector3(0.035f, 0.3f + i % 2 * 0.1f, 0.02f), 0.003f, new Vector3(16f, 0f, (i - 1.5f) * 6f));
        Bruise(kit, new Vector3(0.35f, 1.4f, -0.1f), new Vector3(-0.35f, 1.42f, -0.1f), new Vector3(0f, 1.35f, 0f), new Vector3(0.15f, 0.7f, 0.1f));
        kit.Splash(new Vector3(0f, 1.5f, 0.15f), 0.2f, BLOOD, 0.8f).Splash(new Vector3(0.48f, 0.8f, 0.25f), 0.18f, BLOOD, 0.7f).Splash(new Vector3(-0.48f, 0.8f, 0.25f), 0.18f, BLOOD, 0.7f).Splash(new Vector3(0.05f, 0.85f, 0.15f), 0.2f, DRY).Splash(new Vector3(-0.09f, 1.72f, 0.2f), 0.09f, DRY, 0.6f);
        MarkSpitter(kit, horde);
        return kit;
    }
}
