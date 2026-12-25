using System.Collections.Generic;
using UnityEngine;

/// <summary>The bosses after the Roadblock. Each is where the marks of its horde came from.</summary>
public static partial class ZombieArt
{
    private static readonly Color FIRE = new Color(1f, 0.42f, 0.08f), VOICE = new Color(1f, 0.08f, 0.55f), LAMP = new Color(0.62f, 0.8f, 1f);

    private static BossPose.Pose Gone => new BossPose.Pose { hide = 1f };

    // Parts that several bosses share
    #region
    /// <summary>One stiff arm with an open hand, longer than it should be.</summary>
    private static void BossArm(MeshKit kit, Vector3 shoulder, Vector3 elbow, Vector3 hand, float thick, float claw, Color upper)
    {
        Vector3 cut = Vector3.Lerp(elbow, hand, 0.55f), reach = (hand - elbow).normalized;
        kit.Paint(upper);
        Flesh(kit, 8, (shoulder + new Vector3(-Mathf.Sign(shoulder.x) * 0.05f, thick * 0.7f, 0f), thick * 0.8f, thick * 0.85f), (shoulder, thick * 1.15f, thick * 1.2f), (Vector3.Lerp(shoulder, elbow, 0.45f), thick * 0.9f, thick * 0.96f), (elbow, thick * 0.58f, thick * 0.6f));
        Spike(kit.Paint(bone * 0.95f), elbow, elbow - reach * thick * 1.7f + Vector3.back * thick * 0.6f, thick * 0.45f, 5);
        kit.Paint(flesh * 0.9f);
        Flesh(kit, 7, (elbow, thick * 0.6f, thick * 0.62f), (Vector3.Lerp(elbow, hand, 0.28f), thick * 0.84f, thick * 0.8f), (cut, thick * 0.68f, thick * 0.64f));
        kit.Paint(bruised);
        Flesh(kit, 7, (cut, thick * 0.69f, thick * 0.65f), (hand, thick * 0.46f, thick * 0.44f));
        Claws(kit, hand, reach, Vector3.Cross(reach, Vector3.right).normalized, thick * 15f, claw, bone * 0.7f);
        Bruise(kit, elbow, shoulder + Vector3.forward * thick);
        kit.Splash(hand, thick * 2f, BLOOD, 0.75f);
    }

    // A head on a neck, built around its own middle.
    private static MeshKit BossHead(int seed, float gape, float jaw, float neck)
    {
        MeshKit kit = BossKit(seed);
        kit.At(Vector3.zero).Limb(0f);
        Skull(kit, gape, true, jaw);
        kit.Paint(flesh * 0.88f);
        Flesh(kit, 8, (new Vector3(0f, -0.07f, -0.3f), neck * 1.25f, neck * 1.25f), (new Vector3(0f, -0.03f, -0.15f), neck, neck), (new Vector3(0f, 0f, -0.04f), neck * 0.85f, neck * 0.85f));
        kit.Splash(new Vector3(0f, -0.15f, 0.12f), 0.12f, BLOOD, 0.7f);
        return kit;
    }

    // Tongues of fire around a point, leaning back with the wind of the run.
    private static void Flames(MeshKit kit, Vector3 at, float wide, float high, int count)
    {
        for (int i = 0; i < count; i++)
        {
            float a = i * 2.4f, reach = wide * Mathf.Sqrt((i + 0.5f) / count), tall = high * (1.1f - 0.55f * reach / wide) * kit.Range(0.7f, 1.15f);
            Vector3 root = at + new Vector3(Mathf.Cos(a) * reach, 0f, Mathf.Sin(a) * reach), bend = root + new Vector3(kit.Range(-0.1f, 0.1f) * tall, tall * 0.45f, -tall * 0.08f);
            kit.Paint(i % 3 == 0 ? new Color(1f, 0.68f, 0.22f) : FIRE, 0.9f).Bone(root, bend, tall * 0.16f, tall * 0.19f, 4);
            Spike(kit.Paint(i % 3 == 0 ? FIRE : new Color(0.9f, 0.26f, 0.04f), 0.8f), bend, root + new Vector3(kit.Range(-0.12f, 0.12f) * tall, tall, -tall * 0.25f), tall * 0.19f, 4);
        }
    }
    #endregion

    // Tanker
    #region
    /// <summary>The driver of the fuel truck. He burned with it, drank what was left, and carries the drum it came from.</summary>
    public static List<BossPart> Tanker()
    {
        Take(Horde.Tanker);
        MeshKit torso = BossKit(510);
        torso.Paint(flesh);
        Flesh(torso, 11, (new Vector3(0f, 0.66f, 0f), 0.34f, 0.3f), (new Vector3(0.02f, 0.86f, 0.11f), 0.56f, 0.5f), (new Vector3(0.03f, 1.1f, 0.14f), 0.62f, 0.56f), (new Vector3(0.02f, 1.34f, 0.07f), 0.54f, 0.46f), (new Vector3(-0.02f, 1.54f, -0.02f), 0.4f, 0.33f), (new Vector3(-0.04f, 1.68f, -0.08f), 0.17f, 0.15f));
        torso.Splash(new Vector3(0.4f, 1.4f, 0.1f), 0.42f, CHAR, 0.85f).Splash(new Vector3(-0.5f, 1f, 0.2f), 0.36f, CHAR, 0.75f).Splash(new Vector3(0f, 1.5f, -0.3f), 0.5f, CHAR, 0.85f).Splash(new Vector3(0.3f, 0.75f, 0.4f), 0.26f, CHAR, 0.7f);
        // The belly has split, and what he drank still burns in there.
        torso.StaysClean = true;
        torso.Paint(CHAR).Lathe(new Vector3(-0.08f, 1.05f, 0.62f), new Vector3(86f, 0f, 14f), new Vector3(0.75f, 0.6f, 1.25f), 9, false, new Vector2(0.24f, -0.1f), new Vector2(0.27f, 0.06f), new Vector2(0.19f, 0.12f));
        torso.Paint(FIRE * 0.9f, 0.75f).Lathe(new Vector3(-0.08f, 1.05f, 0.64f), new Vector3(86f, 0f, 14f), new Vector3(0.75f, 0.6f, 1.25f), 9, false, new Vector2(0.18f, 0.08f), new Vector2(0.1f, 0.135f));
        for (int side = -1; side <= 1; side += 2)
        for (int i = 0; i < 4; i++)
        {
            float y = 1.27f - i * 0.14f, wide = i == 0 || i == 3 ? 0.13f : 0.2f;
            Spike(torso.Paint(bone * (0.9f - i % 2 * 0.12f)), new Vector3(-0.08f + side * (wide + 0.05f), y, 0.6f), new Vector3(-0.08f + side * wide * 0.3f, y - 0.05f, 0.76f), 0.04f);
        }
        Cracks(torso, new Vector3(0.14f, 1.22f, 0.68f), new Vector3(0.27f, 1.3f, 0.58f), new Vector3(0.3f, 1.43f, 0.45f), new Vector3(0.42f, 1.46f, 0.32f));
        Line(torso, EMBER, 0.7f, 0.03f, new Vector3(0.12f, 0.94f, 0.68f), new Vector3(0.3f, 0.92f, 0.6f), new Vector3(0.38f, 1.04f, 0.58f), new Vector3(0.52f, 1f, 0.44f));
        Line(torso, EMBER, 0.7f, 0.03f, new Vector3(-0.28f, 1.12f, 0.65f), new Vector3(-0.4f, 1.24f, 0.52f), new Vector3(-0.38f, 1.38f, 0.42f), new Vector3(-0.47f, 1.42f, 0.24f));
        Line(torso, EMBER, 0.7f, 0.028f, new Vector3(-0.25f, 0.86f, 0.58f), new Vector3(-0.4f, 0.8f, 0.42f), new Vector3(-0.5f, 0.92f, 0.3f));
        torso.StaysClean = false;
        torso.Paint(TAR).Tatters(new Vector3(-0.01f, 1.5f, 0f), 0.45f, 0.38f, 0.32f, 13, 1.16f, 0.25f);
        torso.Paint(TAR).Tatters(new Vector3(0.02f, 0.78f, 0.06f), 0.49f, 0.43f, 0.28f, 13, 1.05f, 0.2f);
        // The drum, sunk into his back up to the second ring.
        Vector3 drum = new Vector3(0.16f, 1.6f, -0.34f), tilt = new Vector3(-16f, 0f, -15f);
        torso.At(drum, tilt).Paint(RUST).Lathe(Vector3.zero, default, Vector3.one, 11, false, new Vector2(0.27f, -0.4f), new Vector2(0.27f, -0.1f), new Vector2(0.295f, -0.075f), new Vector2(0.27f, -0.05f), new Vector2(0.27f, 0.12f), new Vector2(0.295f, 0.145f), new Vector2(0.27f, 0.17f), new Vector2(0.27f, 0.27f), new Vector2(0.23f, 0.275f), new Vector2(0.21f, 0.2f));
        torso.Paint(HAZARD * 1.2f);
        Flesh(torso, 11, (new Vector3(0f, -0.03f, 0f), 0.276f, 0.276f), (new Vector3(0f, 0.09f, 0f), 0.276f, 0.276f));
        torso.Paint(EMBER, 0.55f).Lathe(Vector3.zero, default, Vector3.one, 9, false, new Vector2(0.21f, 0.2f), new Vector2(0.05f, 0.215f));
        for (int i = 0; i < 6; i++) Spike(torso.Paint(RUST * (0.6f + i % 2 * 0.35f)), Quaternion.Euler(0f, i * 60f + 20f, 0f) * new Vector3(0.25f, 0.25f, 0f), Quaternion.Euler(0f, i * 60f + 42f, 0f) * new Vector3(0.36f, 0.35f + i % 2 * 0.05f, 0f), 0.07f, 3);
        torso.At(Vector3.zero);
        // Its hose runs over the shoulder and into his throat.
        Line(torso, TAR * 2f, 0f, 0.075f, new Vector3(0.34f, 1.6f, -0.2f), new Vector3(0.42f, 1.68f, 0.02f), new Vector3(0.3f, 1.58f, 0.26f), new Vector3(0.12f, 1.5f, 0.36f));

        MeshKit neck = BossHead(511, 46f, 1.35f, 0.13f);
        neck.Splash(new Vector3(0.05f, 0.12f, -0.05f), 0.15f, CHAR, 0.8f);
        for (int i = 0; i < 4; i++) Spike(neck.Paint(i % 2 == 0 ? CHAR : bruised), new Vector3(-0.06f + i * 0.03f, 0.13f, -0.04f - i * 0.03f), new Vector3(-0.09f + i * 0.04f, 0.22f + i % 2 * 0.04f, -0.13f - i * 0.04f), 0.035f, 3);
        neck.Paint(FIRE, 0.7f).Brick(new Vector3(0f, -0.125f, 0.09f), new Vector3(0.08f, 0.04f, 0.09f), 0.005f);

        MeshKit left = BossKit(512);
        BossArm(left, new Vector3(-0.46f, 1.42f, 0.04f), new Vector3(-0.7f, 0.98f, 0.06f), new Vector3(-0.62f, 0.5f, 0.32f), 0.17f, 0.24f, flesh);
        left.Splash(new Vector3(-0.68f, 0.9f, 0.1f), 0.3f, CHAR, 0.8f);
        Line(left, EMBER, 0.7f, 0.028f, new Vector3(-0.5f, 1.38f, 0.23f), new Vector3(-0.6f, 1.24f, 0.22f), new Vector3(-0.58f, 1.12f, 0.2f), new Vector3(-0.68f, 1f, 0.18f));
        left.Paint(TAR).Tatters(new Vector3(-0.66f, 0.74f, 0.18f), 0.15f, 0.15f, 0.3f, 8, 1.05f, 0.2f);

        // The other hand has melted around a can.
        MeshKit right = BossKit(513);
        BossArm(right, new Vector3(0.47f, 1.4f, 0.04f), new Vector3(0.72f, 1f, 0.02f), new Vector3(0.68f, 0.58f, 0.24f), 0.185f, 0.1f, flesh * 0.95f);
        right.Splash(new Vector3(0.6f, 1.2f, 0.05f), 0.32f, CHAR, 0.85f);
        right.At(new Vector3(0.68f, 0.38f, 0.3f), new Vector3(-12f, 16f, 6f)).Paint(CAR * 1.35f).Box(Vector3.zero, new Vector3(0.22f, 0.4f, 0.34f), 0.04f);
        right.Paint(RUST).Brick(new Vector3(0.112f, 0f, 0f), new Vector3(0.015f, 0.05f, 0.3f), 0f, new Vector3(40f, 0f, 0f)).Brick(new Vector3(0.112f, 0f, 0f), new Vector3(0.015f, 0.05f, 0.3f), 0f, new Vector3(-40f, 0f, 0f));
        right.Paint(EMBER, 0.7f).Lathe(new Vector3(0f, 0.2f, 0.1f), default, Vector3.one, 6, false, new Vector2(0.045f, 0f), new Vector2(0.04f, 0.06f));
        right.At(Vector3.zero).Paint(TAR).Tatters(new Vector3(0.7f, 0.8f, 0.12f), 0.15f, 0.15f, 0.24f, 8, 1.05f, 0.2f);

        // Burns low while he walks, flares when he throws, and is out when he is spent.
        MeshKit fire = BossKit(514);
        Vector3 mouth = drum + Quaternion.Euler(tilt) * new Vector3(0f, 0.2f, 0f);
        Flames(fire.At(Vector3.zero).Limb(0f), mouth, 0.19f, 0.46f, 9);

        return new List<BossPart>
        {
            new BossPart { name = "Legs", kit = BossLegs(515, 0.32f, 0.19f, trousers) },
            new BossPart { name = "Torso", kit = torso, pivot = new Vector3(0f, 0.8f, -0.02f), swing = new Vector3(1.5f, 3f, 5f), poses = new[] { At(2f), At(12f), At(-14f), At(-34f, 6f, 4f, 0.35f, 0.3f), At(15f, 0f, 0f, 0.1f, -0.25f) } },
            new BossPart { name = "Head", parent = "Torso", kit = neck, pivot = new Vector3(-0.05f, 1.62f, 0.3f), size = 1.4f, swing = new Vector3(2f, 4f, 0f), poses = new[] { At(-2f), At(8f), At(-8f), At(-26f, -12f, -14f), At(16f) } },
            new BossPart { name = "LeftArm", parent = "Torso", kit = left, pivot = new Vector3(-0.46f, 1.42f, 0.04f), swing = new Vector3(9f, 0f, 0f), poses = new[] { At(4f), At(60f), At(20f), At(36f, 0f, -4f), At(118f, 0f, -14f) } },
            new BossPart { name = "RightArm", parent = "Torso", kit = right, pivot = new Vector3(0.47f, 1.4f, 0.04f), swing = new Vector3(-9f, 0f, 0f), poses = new[] { At(4f), At(60f), At(20f), At(32f, 0f, 4f), At(96f, 0f, 16f) } },
            new BossPart { name = "Fire", parent = "Torso", kit = fire, pivot = mouth, swing = new Vector3(0f, 14f, 0f), poses = new[] { new BossPose.Pose { hide = 0.45f }, At(0f), At(0f), Gone, At(0f) } }
        };
    }
    #endregion

    // Foreman
    #region
    /// <summary>He kept the bridge crew working after they died. What held the bridge up now holds him up.</summary>
    public static List<BossPart> Foreman()
    {
        Take(Horde.Foreman);
        MeshKit torso = BossKit(520);
        torso.Paint(flesh * 0.9f);
        Flesh(torso, 9, (new Vector3(0f, 0.78f, -0.04f), 0.22f, 0.18f), (new Vector3(0.04f, 0.98f, 0f), 0.24f, 0.2f), (new Vector3(0.08f, 1.16f, 0.04f), 0.32f, 0.25f));
        // The vest over the chest, open where the ribs came through.
        torso.Paint(HAZARD * 1.15f);
        Flesh(torso, 10, (new Vector3(0.07f, 1.12f, 0.03f), 0.33f, 0.26f), (new Vector3(0.09f, 1.34f, 0.07f), 0.43f, 0.31f), (new Vector3(0.05f, 1.54f, 0.03f), 0.43f, 0.29f), (new Vector3(-0.01f, 1.68f, -0.05f), 0.26f, 0.2f));
        torso.Paint(flesh);
        Flesh(torso, 8, (new Vector3(0.02f, 1.6f, -0.02f), 0.24f, 0.2f), (new Vector3(-0.03f, 1.76f, -0.05f), 0.12f, 0.11f));
        torso.Paint(REFLECTOR);
        Flesh(torso, 10, (new Vector3(0.082f, 1.23f, 0.05f), 0.392f, 0.294f), (new Vector3(0.087f, 1.285f, 0.06f), 0.415f, 0.306f));
        for (int side = -1; side <= 1; side += 2) torso.Paint(REFLECTOR * 0.95f).Brick(new Vector3(0.07f + side * 0.24f, 1.45f, 0.29f), new Vector3(0.06f, 0.3f, 0.03f), 0.004f, new Vector3(-16f, side * 24f, side * 6f));
        torso.StaysClean = true;
        torso.Paint(DRY * 0.8f).Lathe(new Vector3(0.06f, 1.27f, 0.31f), new Vector3(82f, 0f, -10f), new Vector3(0.6f, 0.6f, 1.25f), 8, false, new Vector2(0.2f, -0.06f), new Vector2(0.22f, 0.07f), new Vector2(0.14f, 0.12f));
        for (int side = -1; side <= 1; side += 2)
        for (int i = 0; i < 4; i++) Spike(torso.Paint(bone * (0.95f - i * 0.03f)), new Vector3(0.06f + side * 0.17f, 1.43f - i * 0.1f, 0.36f), new Vector3(0.06f + side * 0.025f, 1.37f - i * 0.1f, 0.46f), 0.03f);
        torso.StaysClean = false;
        torso.Paint(HAZARD * 0.9f).Tatters(new Vector3(0.06f, 1.14f, 0.03f), 0.35f, 0.28f, 0.34f, 11, 1.08f, 0.25f);
        // The bars went in at the back, and he grew upright along them.
        for (int i = 0; i < 7; i++) Rebar(torso, new Vector3(-0.28f + i * 0.1f, 1.38f, -0.1f), new Vector3(-0.44f + i * 0.145f, 1.98f - i * 3 % 5 * 0.07f, -0.44f + i % 3 * 0.05f), 0.026f);
        Rebar(torso, new Vector3(-0.2f, 1.44f, 0f), new Vector3(-0.3f, 1.36f, 0.6f), 0.026f);
        Rebar(torso, new Vector3(0.24f, 1.16f, 0f), new Vector3(0.36f, 1.05f, 0.52f), 0.026f);
        torso.Paint(CONCRETE).Box(new Vector3(-0.36f, 1.64f, -0.06f), new Vector3(0.38f, 0.22f, 0.36f), 0.06f, new Vector3(8f, 14f, 26f), 0.8f, 0.8f);
        torso.Paint(CONCRETE * 0.85f).Box(new Vector3(-0.2f, 1.72f, -0.2f), new Vector3(0.2f, 0.16f, 0.2f), 0.04f, new Vector3(20f, 40f, 10f), 0.8f, 0.8f);
        torso.Splash(new Vector3(0.05f, 1.15f, 0.3f), 0.24f, BLOOD, 0.8f).Splash(new Vector3(-0.28f, 1.38f, 0.25f), 0.16f, BLOOD, 0.75f).Splash(new Vector3(-0.3f, 1.5f, 0.1f), 0.2f, CONCRETE * 0.9f, 0.5f).Splash(new Vector3(0.35f, 1.5f, -0.1f), 0.2f, DRY, 0.7f);

        MeshKit neck = BossHead(521, 30f, 1.15f, 0.1f);
        Shell(neck.At(Vector3.zero).Limb(0f), HELMET * 1.25f, 1, true);

        // The arm that points. It ends in a girder.
        MeshKit girder = BossKit(522);
        Vector3 shoulder = new Vector3(0.48f, 1.5f, 0.02f), elbow = new Vector3(0.68f, 1.08f, 0f);
        girder.Paint(flesh);
        Flesh(girder, 8, (shoulder + new Vector3(-0.06f, 0.11f, 0f), 0.13f, 0.14f), (shoulder, 0.18f, 0.19f), (Vector3.Lerp(shoulder, elbow, 0.5f), 0.14f, 0.15f), (elbow, 0.13f, 0.14f), (new Vector3(0.7f, 0.92f, 0.04f), 0.17f, 0.17f), (new Vector3(0.7f, 0.82f, 0.06f), 0.1f, 0.1f));
        girder.At(new Vector3(0.7f, 0.5f, 0.14f), new Vector3(-12f, 8f, 3f));
        girder.Paint(RUST * 1.1f).Brick(Vector3.zero, new Vector3(0.05f, 0.92f, 0.22f), 0.004f);
        foreach (int side in new[] { -1, 1 })
        {
            girder.Paint(HAZARD * (side == 1 ? 1.5f : 1.1f)).Box(new Vector3(0f, 0f, side * 0.12f), new Vector3(0.25f, 0.92f, 0.04f), 0.008f);
            for (int i = 0; i < 3; i++) girder.Paint(STEEL * 1.2f).Brick(new Vector3((i % 2 - 0.5f) * 0.14f, -0.3f + i * 0.22f, side * 0.145f), new Vector3(0.04f, 0.04f, 0.02f), 0f);
        }
        girder.Paint(RUST * 0.7f).Brick(new Vector3(0.05f, -0.48f, 0.12f), new Vector3(0.12f, 0.12f, 0.035f), 0f, new Vector3(20f, 0f, 24f), 0.3f);
        girder.Push(girder.ToWorld(new Vector3(-0.12f, -0.46f, 0.12f)), 0.18f, girder.ToWorldDirection(new Vector3(0.03f, 0.08f, -0.08f)));
        girder.Splash(girder.ToWorld(new Vector3(0f, -0.4f, 0.12f)), 0.26f, BLOOD, 0.75f).Splash(girder.ToWorld(new Vector3(0f, 0.42f, 0f)), 0.17f, BLOOD, 0.75f);
        girder.At(Vector3.zero);

        // The other holds a wall up. It has set around his fingers.
        MeshKit hand = BossKit(523);
        BossArm(hand, new Vector3(-0.42f, 1.5f, 0.04f), new Vector3(-0.64f, 1.04f, 0.04f), new Vector3(-0.56f, 0.54f, 0.3f), 0.15f, 0.22f, flesh * 0.95f);
        hand.Paint(CONCRETE).Box(new Vector3(-0.59f, 0.72f, 0.21f), new Vector3(0.28f, 0.24f, 0.28f), 0.05f, new Vector3(-24f, 10f, 8f), 0.85f, 0.9f);
        Rebar(hand, new Vector3(-0.6f, 0.74f, 0.2f), new Vector3(-0.86f, 0.84f, 0.14f), 0.018f);
        Rebar(hand, new Vector3(-0.6f, 0.7f, 0.2f), new Vector3(-0.8f, 0.58f, 0.42f), 0.018f);

        return new List<BossPart>
        {
            new BossPart { name = "Legs", kit = BossLegs(524, 0.24f, 0.145f, trousers) },
            new BossPart { name = "Torso", kit = torso, pivot = new Vector3(0f, 0.85f, -0.04f), swing = new Vector3(1.5f, 4f, 3f), poses = new[] { At(-5f, 0f, 3f), At(12f, -16f, 0f, 0.05f, -0.2f), At(-28f, 12f, 0f, 0.3f, 0.45f), At(-32f, 10f, 8f, 0.45f, 0.4f), At(14f, 12f, 0f, 0.05f, -0.2f), At(0f), At(-14f, 0f, 0f, 0.25f, 0.1f) } },
            new BossPart { name = "Head", parent = "Torso", kit = neck, pivot = new Vector3(-0.05f, 1.74f, 0.24f), size = 1.25f, swing = new Vector3(2f, -5f, 0f), poses = new[] { At(4f, 0f, -6f), At(-8f), At(20f), At(-22f, 12f, 16f), At(-6f), At(0f), At(12f) } },
            new BossPart { name = "Girder", parent = "Torso", kit = girder, pivot = shoulder, swing = new Vector3(-7f, 0f, 0f), poses = new[] { At(4f), At(112f, 0f, 6f), At(56f), At(48f, 0f, -4f), At(-12f, 0f, 8f), At(0f), At(18f) } },
            new BossPart { name = "Hand", parent = "Torso", kit = hand, pivot = new Vector3(-0.42f, 1.5f, 0.04f), swing = new Vector3(9f, 0f, 0f), poses = new[] { At(6f), At(-22f, 0f, -12f), At(20f), At(40f, 0f, -4f), At(122f, 0f, -10f), At(0f), At(72f, 0f, -6f) } }
        };
    }

    /// <summary>A piece of the bridge, planted across the lane. In meters, standing on the road.</summary>
    public static MeshKit Slab()
    {
        Take(Horde.Foreman);
        var kit = new MeshKit(525) { Wear = 0.12f, ShadeReach = 1.2f };
        kit.Paint(CONCRETE).Box(new Vector3(-0.75f, 1.55f, 0f), new Vector3(3.1f, 3.1f, 0.5f), 0.12f, new Vector3(3f, 0f, 2f), 0.95f);
        kit.Paint(CONCRETE * 0.9f).Box(new Vector3(1.55f, 1.12f, 0.03f), new Vector3(1.7f, 2.3f, 0.46f), 0.12f, new Vector3(4f, -5f, -5f), 0.8f);
        kit.Paint(CONCRETE * 0.8f).Box(new Vector3(0f, 0.2f, 0.15f), new Vector3(4.7f, 0.42f, 0.85f), 0.12f, default, 0.95f, 0.7f);
        // The stripes of the old roadworks, worn but still a warning.
        for (int i = 0; i < 7; i++) kit.Paint(i % 2 == 0 ? HAZARD * 1.6f : REFLECTOR).Brick(new Vector3(-1.95f + i * 0.4f, 1.7f, 0.27f), new Vector3(0.3f, 0.5f, 0.05f), 0.005f, new Vector3(3f, 0f, -22f));
        for (int i = 0; i < 9; i++)
        {
            var from = new Vector3(-2.1f + i * 0.5f, i < 6 ? 3f : 2.1f, 0f);
            Rebar(kit, from, from + new Vector3(kit.Range(-0.2f, 0.2f), kit.Range(0.25f, 0.6f), kit.Range(-0.15f, 0.35f)), 0.045f);
        }
        kit.Push(new Vector3(-2.2f, 3.1f, 0.25f), 0.8f, new Vector3(0.25f, -0.3f, -0.1f));
        kit.Splash(new Vector3(0.7f, 1.2f, 0.25f), 0.7f, DRY, 0.7f).Splash(new Vector3(-1.4f, 0.8f, 0.25f), 0.5f, BLOOD, 0.6f).Splash(new Vector3(1.8f, 1.9f, 0.25f), 0.5f, RUST * 0.8f, 0.5f);
        return kit;
    }
    #endregion

    // Siren
    #region
    /// <summary>The voice of the evacuation broadcast. They all came when she called, and she never stopped calling.</summary>
    public static List<BossPart> Siren()
    {
        Take(Horde.Siren);
        MeshKit torso = BossKit(540);
        torso.Paint(flesh * 0.92f);
        Flesh(torso, 9, (new Vector3(0f, 0.8f, -0.05f), 0.19f, 0.15f), (new Vector3(0f, 0.98f, -0.02f), 0.15f, 0.13f), (new Vector3(0.01f, 1.14f, 0.03f), 0.22f, 0.18f), (new Vector3(0.02f, 1.34f, 0.06f), 0.3f, 0.22f), (new Vector3(0f, 1.5f, 0.02f), 0.29f, 0.19f), (new Vector3(-0.02f, 1.62f, -0.02f), 0.15f, 0.13f));
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = 0; i < 4; i++) torso.Paint(bone * (0.92f - i * 0.05f)).Bone(new Vector3(side * (0.27f - i * 0.025f), 1.33f - i * 0.075f, 0.1f), new Vector3(side * 0.07f, 1.27f - i * 0.075f, 0.28f - i * 0.03f), 0.022f, 0.016f, 4);
            Line(torso, SWOLLEN * 0.7f, 0f, 0.026f, new Vector3(side * 0.06f, 1.5f, 0.23f), new Vector3(side * 0.16f, 1.42f, 0.27f), new Vector3(side * 0.24f, 1.44f, 0.18f), new Vector3(side * 0.3f, 1.3f, 0.1f));
        }
        // Loudspeakers from the masts, grown in at uneven heights.
        Speaker(torso, new Vector3(0.4f, 1.64f, -0.02f), new Vector3(78f, 14f, 0f), 1.25f);
        Speaker(torso, new Vector3(-0.4f, 1.72f, -0.06f), new Vector3(70f, -16f, 0f), 1.02f);
        Speaker(torso, new Vector3(-0.5f, 1.43f, -0.02f), new Vector3(88f, -26f, 0f), 0.72f);
        foreach (int side in new[] { -1, 1 })
        {
            torso.Paint(SWOLLEN);
            Flesh(torso, 7, (new Vector3(side * 0.2f, 1.44f, -0.06f), 0.12f, 0.12f), (new Vector3(side * 0.36f, 1.6f, -0.13f), 0.13f, 0.13f));
            Line(torso, NAIL * 1.4f, 0f, 0.035f, new Vector3(side * 0.42f, 1.6f, -0.22f), new Vector3(side * 0.26f, 1.36f, -0.3f), new Vector3(side * 0.12f, 1.05f, -0.24f), new Vector3(side * 0.2f, 0.8f, -0.22f));
        }
        // What is left of the dress she broadcast in, down to the road.
        torso.Paint(rags).Tatters(new Vector3(0f, 1.2f, 0.02f), 0.24f, 0.2f, 0.26f, 11, 1.1f, 0.3f);
        torso.Paint(rags * 0.8f);
        Flesh(torso, 9, (new Vector3(0f, 0.78f, -0.05f), 0.29f, 0.24f), (new Vector3(0f, 0.95f, -0.03f), 0.18f, 0.16f));
        torso.Paint(rags * 0.85f).Tatters(new Vector3(0f, 0.82f, -0.05f), 0.28f, 0.23f, 0.62f, 13, 1.45f, 0.1f);
        torso.Splash(new Vector3(0f, 1.5f, 0.2f), 0.22f, SWOLLEN * 0.85f, 0.8f).Splash(new Vector3(0.05f, 1.2f, 0.2f), 0.18f, BLOOD, 0.7f).Splash(new Vector3(-0.1f, 0.85f, 0.15f), 0.18f, DRY, 0.7f);

        // Her head hangs back over a throat that opens from the chin to the collar.
        MeshKit neck = BossKit(541);
        neck.At(new Vector3(0f, 0.15f, -0.02f), new Vector3(-24f, 0f, 0f)).Limb(0f);
        Skull(neck, 50f, false, 1.5f);
        neck.At(Vector3.zero).Limb(0f);
        neck.Paint(HAIR);
        for (int i = 0; i < 9; i++) Spike(neck, new Vector3((i - 4f) * 0.028f, 0.26f - Mathf.Abs(i - 4) * 0.012f, -0.1f), new Vector3((i - 4f) * 0.06f, -0.12f + i * 5 % 4 * 0.05f, -0.34f), 0.04f, 3);
        neck.Paint(flesh * 0.85f);
        Flesh(neck, 8, (new Vector3(0f, -0.22f, -0.08f), 0.12f, 0.12f), (new Vector3(0f, -0.08f, -0.04f), 0.11f, 0.11f), (new Vector3(0f, 0.08f, -0.03f), 0.09f, 0.09f));
        Throat(neck, new Vector3(0f, -0.1f, 0.06f), 0.19f, new Vector3(0f, -0.1f, 1f));
        Throat(neck, new Vector3(-0.14f, -0.12f, 0f), 0.1f, new Vector3(-1f, 0.2f, 0.6f));

        MeshKit voice = BossKit(542);
        voice.At(Vector3.zero).Limb(0f);
        voice.Paint(VOICE, 1f).Lathe(new Vector3(0f, -0.1f, 0.2f), new Vector3(84f, 0f, 0f), new Vector3(0.6f, 1f, 1.35f), 9, false, new Vector2(0.13f, 0f), new Vector2(0.1f, 0.05f), new Vector2(0.03f, 0.065f));
        voice.Paint(VOICE * 0.9f, 0.9f).Lathe(new Vector3(0f, 0.09f, 0.13f), new Vector3(66f, 0f, 0f), Vector3.one, 7, false, new Vector2(0.055f, 0f), new Vector2(0.03f, 0.04f));

        // The same light in every speaker.
        MeshKit echo = BossKit(543);
        void Cone(Vector3 at, Vector3 angles, float size)
        {
            echo.At(at, angles).Limb(0f).Paint(VOICE, 0.9f).Lathe(Vector3.zero, default, Vector3.one * size, 8, false, new Vector2(0.2f, 0.202f), new Vector2(0.07f, 0.21f));
        }
        Cone(new Vector3(0.4f, 1.64f, -0.02f), new Vector3(78f, 14f, 0f), 1.25f);
        Cone(new Vector3(-0.4f, 1.72f, -0.06f), new Vector3(70f, -16f, 0f), 1.02f);
        Cone(new Vector3(-0.5f, 1.43f, -0.02f), new Vector3(88f, -26f, 0f), 0.72f);

        MeshKit left = BossKit(544), right = BossKit(545);
        BossArm(left, new Vector3(-0.31f, 1.46f, 0.02f), new Vector3(-0.52f, 1f, -0.02f), new Vector3(-0.46f, 0.46f, 0.2f), 0.092f, 0.3f, flesh);
        BossArm(right, new Vector3(0.31f, 1.46f, 0.02f), new Vector3(0.5f, 0.96f, -0.02f), new Vector3(0.48f, 0.4f, 0.16f), 0.088f, 0.32f, flesh * 0.96f);
        left.Paint(rags * 0.9f).Tatters(new Vector3(-0.4f, 1.26f, 0f), 0.11f, 0.11f, 0.26f, 7, 1.15f, 0.25f);

        return new List<BossPart>
        {
            new BossPart { name = "Legs", kit = BossLegs(546, 0.2f, 0.105f, flesh * 0.8f) },
            new BossPart { name = "Torso", kit = torso, pivot = new Vector3(0f, 0.85f, -0.05f), swing = new Vector3(1.5f, 5f, 4f), poses = new[] { At(-4f), At(8f), At(-20f), At(-36f, 8f, 6f, 0.4f, 0.4f), At(0f), At(13f, 0f, 0f, -0.05f, -0.1f) } },
            new BossPart { name = "Head", parent = "Torso", kit = neck, pivot = new Vector3(-0.01f, 1.7f, 0.1f), size = 1.2f, swing = new Vector3(0f, 6f, 5f), poses = new[] { At(-10f, 0f, 8f), At(10f), At(0f), At(-34f, 10f, 18f), At(0f), At(20f) } },
            new BossPart { name = "Voice", parent = "Head", kit = voice, pivot = new Vector3(-0.01f, 1.7f, 0.1f), size = 1.2f, poses = new[] { Gone, Gone, Gone, Gone, Gone, At(0f) } },
            new BossPart { name = "Echo", parent = "Torso", kit = echo, pivot = new Vector3(0f, 1.62f, 0f), poses = new[] { Gone, Gone, Gone, Gone, Gone, At(0f) } },
            new BossPart { name = "LeftArm", parent = "Torso", kit = left, pivot = new Vector3(-0.31f, 1.46f, 0.02f), swing = new Vector3(8f, 0f, 0f), poses = new[] { At(10f), At(60f), At(20f), At(34f), At(0f), At(-18f, 0f, -52f) } },
            new BossPart { name = "RightArm", parent = "Torso", kit = right, pivot = new Vector3(0.31f, 1.46f, 0.02f), swing = new Vector3(-8f, 0f, 0f), poses = new[] { At(14f), At(60f), At(20f), At(38f), At(0f), At(-18f, 0f, 52f) } }
        };
    }
    #endregion

    // Wardens
    #region
    private static readonly Vector3 SHIELD_AT = new Vector3(0.03f, 1.02f, 0.46f);

    /// <summary>
    /// The two guards of the last gate. One is broad and one is tall, and they share one order: nobody passes. The shield
    /// turns edge-on while it is down.
    /// </summary>
    public static List<BossPart> Warden(bool isTall)
    {
        Take(Horde.Wardens);
        // Both carry it on the same side, or the shields would meet between the lanes.
        const int s = 1;
        int seed = isTall ? 560 : 550;
        float w = isTall ? 0.82f : 1.08f, up = isTall ? 0.13f : 0f;
        MeshKit torso = BossKit(seed);
        torso.Paint(NAVY * 0.9f);
        Flesh(torso, 9, (new Vector3(0f, 0.78f, -0.04f), 0.25f * w, 0.19f), (new Vector3(0f, 0.98f, 0f), 0.28f * w, 0.22f));
        torso.Paint(flesh * 0.92f);
        Flesh(torso, 10, (new Vector3(0f, 0.96f, 0f), 0.27f * w, 0.21f), (new Vector3(0f, 1.18f + up * 0.5f, 0.05f), 0.4f * w, 0.29f), (new Vector3(0f, 1.42f + up, 0.03f), 0.45f * w, 0.28f), (new Vector3(0f, 1.6f + up, -0.04f), 0.27f * w, 0.2f), (new Vector3(0f, 1.7f + up, -0.05f), 0.12f, 0.12f));
        torso.StaysClean = true;
        torso.Paint(inside * 0.55f).Lathe(new Vector3(0f, 1.2f + up * 0.6f, 0.29f), new Vector3(82f, 0f, 0f), new Vector3(0.6f * w, 0.6f, 1.3f), 8, false, new Vector2(0.21f, -0.06f), new Vector2(0.23f, 0.06f), new Vector2(0.14f, 0.1f));
        for (int side = -1; side <= 1; side += 2)
        for (int i = 0; i < 4; i++) Spike(torso.Paint(bone * (0.95f - i * 0.03f)), new Vector3(side * 0.17f * w, 1.37f + up * 0.6f - i * 0.1f, 0.35f), new Vector3(side * 0.025f, 1.31f + up * 0.6f - i * 0.1f, 0.44f), 0.03f);
        torso.StaysClean = false;
        for (int side = -1; side <= 1; side += 2)
        {
            // Half a breastplate on each side, forced open by the ribs.
            torso.Paint(ARMOR * 1.15f).Box(new Vector3(side * 0.3f * w, 1.33f + up, 0.24f), new Vector3(0.25f * w, 0.36f, 0.12f), 0.045f, new Vector3(-10f, side * 26f, side * 8f), 0.9f, 0.85f);
            torso.Paint(ARMOR * 0.85f).Box(new Vector3(side * 0.27f * w, 1.05f + up * 0.5f, 0.2f), new Vector3(0.2f * w, 0.2f, 0.1f), 0.035f, new Vector3(6f, side * 24f, side * -6f), 0.9f, 0.85f);
            if (isTall && side == s) continue;
            torso.Paint(ARMOR * 1.25f).Box(new Vector3(side * 0.44f * w, 1.6f + up, 0f), new Vector3(0.36f, 0.14f, 0.42f), 0.055f, new Vector3(4f, 0f, side * -22f), 0.75f, 0.8f);
        }
        torso.Paint(REFLECTOR * 0.9f).Brick(new Vector3(-s * 0.3f * w, 1.42f + up, 0.312f), new Vector3(0.15f, 0.05f, 0.016f), 0.003f, new Vector3(-10f, -s * 26f, -s * 8f));
        for (int i = 0; i < 3; i++) torso.Paint(ARMOR * (1.05f - i * 0.1f)).Box(new Vector3(0f, 1.5f + up - i * 0.2f, -0.24f - i * 0.01f), new Vector3((0.46f - i * 0.05f) * w, 0.18f, 0.09f), 0.03f, new Vector3(18f - i * 10f, 0f, i * 5f - 5f), 0.9f, 0.9f);
        torso.Paint(TAR * 2f).Lathe(new Vector3(0f, 0.86f, -0.03f), default, new Vector3(w, 1f, 0.78f), 10, false, new Vector2(0.29f, -0.04f), new Vector2(0.3f, 0f), new Vector2(0.29f, 0.05f));
        for (int i = 0; i < 4; i++) torso.Paint(ARMOR * 0.8f).Brick(new Vector3((i - 1.5f) * 0.13f * w, 0.83f, 0.2f), new Vector3(0.09f, 0.13f, 0.07f), 0.012f);
        torso.Paint(NAVY).Tatters(new Vector3(0f, 0.84f, -0.03f), 0.28f * w, 0.21f, 0.3f, 10, 1.15f, 0.25f);
        if (isTall) for (int i = 0; i < 4; i++) Rebar(torso, new Vector3(s * (0.12f + i * 0.07f), 1.5f, -0.08f), new Vector3(s * (0.18f + i * 0.11f), 1.93f - i * 0.09f, -0.3f), 0.02f);
        torso.Splash(new Vector3(0f, 1.08f, 0.3f), 0.25f, BLOOD, 0.8f).Splash(new Vector3(s * 0.4f, 1.6f, 0.1f), 0.19f, BLOOD, 0.7f).Splash(new Vector3(-s * 0.2f, 1.4f, 0.3f), 0.13f, DRY, 0.7f);

        MeshKit neck = BossHead(seed + 1, isTall ? 44f : 28f, isTall ? 1.4f : 1.15f, 0.11f);
        neck.At(Vector3.zero).Limb(0f);
        Shell(neck, ARMOR * 1.35f, s, false);
        Visor(neck, -s);
        if (!isTall) neck.Paint(ARMOR).Lathe(new Vector3(0f, -0.1f, -0.12f), new Vector3(70f, 0f, 0f), new Vector3(1f, 1f, 0.9f), 8, false, new Vector2(0.16f, -0.05f), new Vector2(0.18f, 0.02f), new Vector2(0.15f, 0.05f));

        Vector3 shieldShoulder = new Vector3(s * 0.4f * w, 1.44f + up, 0.02f);
        MeshKit shield = BossKit(seed + 2);
        shield.Paint(flesh);
        Vector3 elbow = new Vector3(s * 0.48f * w, 1.08f + up * 0.5f, 0.14f);
        Flesh(shield, 7, (shieldShoulder + new Vector3(-s * 0.05f, 0.09f, 0f), 0.12f, 0.12f), (shieldShoulder, 0.16f, 0.17f), (elbow, 0.1f, 0.11f));
        shield.Paint(flesh * 0.9f);
        Flesh(shield, 7, (elbow, 0.105f, 0.115f), (Vector3.Lerp(elbow, SHIELD_AT, 0.45f), 0.12f, 0.11f), (SHIELD_AT + Vector3.back * 0.03f, 0.08f, 0.08f));
        ShieldPlate(shield, isTall);

        // The other arm is a club: a baton in a fist that never opened again.
        MeshKit baton = BossKit(seed + 3);
        Vector3 shoulder = new Vector3(-s * 0.42f * w, 1.44f + up, 0.02f), hand = new Vector3(-s * 0.58f * w, 0.62f, 0.24f);
        BossArm(baton, shoulder, new Vector3(-s * 0.62f * w, 1.02f + up * 0.5f, 0f), hand, isTall ? 0.13f : 0.17f, 0.1f, flesh);
        baton.Paint(ARMOR).Box(Vector3.Lerp(new Vector3(-s * 0.62f * w, 1.02f + up * 0.5f, 0f), hand, 0.4f), new Vector3(0.24f, 0.26f, 0.24f), 0.045f, new Vector3(-28f, 0f, s * -4f), 1.1f, 1.1f);
        Vector3 along = new Vector3(0f, -0.35f, 0.94f), tip = hand + along * 0.62f;
        baton.Paint(NAIL * 1.3f).Bone(hand - along * 0.16f, tip, 0.045f, 0.06f, 7);
        baton.Paint(STEEL * 1.2f).Bone(tip - along * 0.24f, tip - along * 0.19f, 0.075f, 0.075f, 7).Bone(tip - along * 0.08f, tip + along * 0.01f, 0.08f, 0.075f, 7);
        for (int i = 0; i < 6; i++)
        {
            Vector3 outward = Quaternion.AngleAxis(i * 60f, along) * Vector3.right;
            Spike(baton.Paint(i % 2 == 0 ? STEEL : BLOOD), tip - along * (0.05f + i % 2 * 0.12f), tip - along * (0.03f + i % 2 * 0.12f) + outward * 0.15f, 0.03f, 3);
        }
        baton.Splash(tip, 0.2f, BLOOD, 0.7f);

        float turn = s * 98f;
        return new List<BossPart>
        {
            new BossPart { name = "Legs", kit = BossLegs(seed + 4, 0.25f * w, isTall ? 0.13f : 0.165f, trousers) },
            new BossPart { name = "Torso", kit = torso, pivot = new Vector3(0f, 0.85f, -0.04f), swing = new Vector3(1.5f, 3f, 3f), poses = new[] { At(-3f), At(8f, s * -10f, 0f, 0.05f, -0.1f), At(-22f, s * 10f, 0f, 0.25f, 0.4f), At(-30f, 0f, s * -5f, 0.4f, 0.35f), At(0f), At(0f), At(-9f, 0f, 0f, 0.15f, 0.1f) } },
            new BossPart { name = "Head", parent = "Torso", kit = neck, pivot = new Vector3(0f, 1.68f + up, 0.2f), size = isTall ? 1.2f : 1.3f, swing = new Vector3(2f, -4f, 0f), poses = new[] { At(4f), At(-6f), At(16f), At(-24f, s * 14f, s * 14f), At(0f), At(0f), At(8f) } },
            new BossPart { name = "ShieldArm", parent = "Torso", kit = shield, pivot = shieldShoulder, swing = new Vector3(3f, 0f, 0f), poses = new[] { At(0f, turn, 0f), At(0f, s * 6f, 0f), At(8f, s * 22f, 0f), At(14f, turn, 0f, 0.35f), At(0f), At(0f), At(4f) } },
            new BossPart { name = "Baton", parent = "Torso", kit = baton, pivot = shoulder, swing = new Vector3(8f, 0f, 0f), poses = new[] { At(4f), At(112f, 0f, s * 24f), At(38f), At(30f), At(0f), At(0f), At(-14f) } }
        };
    }

    private static MeshKit ShieldPlate(MeshKit kit, bool isTall)
    {
        kit.At(SHIELD_AT, new Vector3(-3f, 0f, isTall ? 3f : -2f));
        kit.Paint(ARMOR * 1.25f).Box(new Vector3(0f, 0f, 0.04f), new Vector3(1.02f, 1.36f, 0.07f), 0.03f, default, 0.94f);
        kit.Paint(ARMOR * 0.8f).Box(new Vector3(0f, -0.1f, 0.085f), new Vector3(0.8f, 0.86f, 0.05f), 0.02f, default, 0.96f);
        kit.Paint(VISOR).Brick(new Vector3(0f, 0.5f, 0.085f), new Vector3(0.66f, 0.17f, 0.03f), 0.006f);
        for (int i = 0; i < 5; i++) kit.Paint(i % 2 == 0 ? REFLECTOR : HAZARD * 1.3f).Brick(new Vector3((i - 2f) * 0.15f, -0.44f, 0.115f), new Vector3(0.11f, 0.12f, 0.015f), 0f, new Vector3(0f, 0f, -18f));
        // Dented by everyone who tried to get through the gate.
        kit.Push(kit.ToWorld(new Vector3(isTall ? -0.46f : 0.48f, isTall ? 0.66f : -0.62f, 0.06f)), 0.4f, new Vector3(isTall ? 0.06f : -0.07f, isTall ? -0.1f : 0.09f, -0.08f));
        kit.Splash(kit.ToWorld(new Vector3(0.15f, -0.1f, 0.12f)), 0.3f, BLOOD, 0.75f).Splash(kit.ToWorld(new Vector3(-0.3f, 0.25f, 0.12f)), 0.18f, DRY, 0.7f).Splash(kit.ToWorld(new Vector3(-0.1f, -0.6f, 0.1f)), 0.22f, RUST, 0.6f);
        return kit.At(Vector3.zero);
    }

    /// <summary>The lamps around the shield. They blink before it goes up, and burn while nothing gets through it.</summary>
    public static MeshKit ShieldLamps(bool isTall)
    {
        MeshKit kit = BossKit(558);
        kit.At(SHIELD_AT, new Vector3(-3f, 0f, isTall ? 3f : -2f)).Limb(0f).Paint(LAMP, 0.9f);
        foreach (int side in new[] { -1, 1 })
        {
            kit.Brick(new Vector3(side * 0.485f, 0f, 0.09f), new Vector3(0.05f, 1.26f, 0.035f), 0f, new Vector3(0f, 0f, side * 1.2f));
            kit.Brick(new Vector3(0f, side * 0.645f, 0.09f), new Vector3(0.9f, 0.05f, 0.035f), 0f);
        }
        kit.Brick(new Vector3(0f, 0.36f, 0.11f), new Vector3(0.66f, 0.03f, 0.03f), 0f);
        return kit.At(Vector3.zero);
    }
    #endregion

    // Patient Zero
    #region
    /// <summary>Where it began. The hospital kept him alive to find out why, and he has not stopped growing since.</summary>
    public static List<BossPart> PatientZero()
    {
        Take(Horde.PatientZero);
        MeshKit torso = BossKit(570);
        torso.Paint(flesh * 0.9f);
        Flesh(torso, 10, (new Vector3(0f, 0.74f, -0.05f), 0.3f, 0.24f), (new Vector3(0.02f, 0.94f, 0.02f), 0.38f, 0.32f), (new Vector3(0f, 1.12f, 0.06f), 0.43f, 0.35f));
        torso.Paint(flesh);
        Flesh(torso, 11, (new Vector3(0f, 1.08f, 0.05f), 0.42f, 0.34f), (new Vector3(-0.03f, 1.3f, 0.08f), 0.54f, 0.38f), (new Vector3(-0.05f, 1.48f, 0.01f), 0.54f, 0.35f), (new Vector3(-0.02f, 1.63f, -0.1f), 0.36f, 0.26f), (new Vector3(0f, 1.71f, -0.14f), 0.14f, 0.12f));
        torso.Splash(new Vector3(0.36f, 1.45f, 0.1f), 0.36f, RAW, 0.85f).Splash(new Vector3(-0.3f, 1f, 0.3f), 0.26f, RAW, 0.8f).Splash(new Vector3(0f, 1.6f, -0.2f), 0.34f, RAW, 0.85f).Splash(new Vector3(-0.5f, 1.45f, 0f), 0.22f, bruised, 0.7f);
        // A second mouth has opened down the chest.
        torso.StaysClean = true;
        torso.Paint(SOCKET * 1.4f).Lathe(new Vector3(0.02f, 1.17f, 0.36f), new Vector3(82f, 0f, 6f), new Vector3(0.7f, 0.6f, 1.4f), 10, false, new Vector2(0.24f, -0.08f), new Vector2(0.27f, 0.07f), new Vector2(0.2f, 0.1f));
        for (int side = -1; side <= 1; side += 2)
        for (int i = 0; i < 6; i++)
        {
            float wide = 0.1f + Mathf.Sin((i + 0.7f) / 6.2f * Mathf.PI) * 0.12f;
            Spike(torso.Paint(bone * (0.98f - i % 2 * 0.1f)), new Vector3(0.02f + side * (wide + 0.04f), 1.46f - i * 0.115f, 0.41f - i * 0.012f), new Vector3(0.02f + side * wide * 0.25f, 1.4f - i * 0.11f, 0.55f - i * 0.012f), 0.042f);
        }
        torso.StaysClean = false;
        for (int i = 0; i < 6; i++)
        {
            float x = (i - 2.5f) * 0.15f;
            Vector3 root = new Vector3(x, 1.62f - x * x * 0.7f, -0.16f - i % 2 * 0.08f);
            Thorn(torso, root, root + new Vector3(x * 0.55f, 0.22f + i * 5 % 4 * 0.04f, -0.16f), 0.055f);
        }
        foreach (int side in new[] { -1, 1 }) Line(torso, RAW * 1.4f, 0f, 0.032f, new Vector3(side * 0.2f, 1.52f, 0.33f), new Vector3(side * 0.34f, 1.42f, 0.36f), new Vector3(side * 0.38f, 1.26f, 0.34f), new Vector3(side * 0.48f, 1.2f, 0.18f));
        // The gown, and the band they wrote his number on.
        torso.Paint(rags).Patch(new Vector3(-0.4f, 0f, 1f), new Vector3(-0.22f, 1.58f, 0.27f), new Vector3(-0.44f, 1.5f, 0.24f), new Vector3(-0.53f, 1.2f, 0.27f), new Vector3(-0.4f, 0.98f, 0.36f), new Vector3(-0.3f, 1.2f, 0.45f));
        torso.Paint(rags * 0.95f).Tatters(new Vector3(0.01f, 0.95f, 0f), 0.41f, 0.35f, 0.52f, 14, 1.2f, 0.15f);
        torso.Splash(new Vector3(0.02f, 0.98f, 0.38f), 0.26f, BLOOD, 0.8f).Splash(new Vector3(-0.4f, 1.1f, 0.35f), 0.15f, BLOOD, 0.7f);

        MeshKit neck = BossHead(571, 48f, 1.45f, 0.12f);
        neck.At(Vector3.zero).Limb(0f);
        neck.Splash(new Vector3(-0.08f, 0.1f, 0f), 0.13f, RAW, 0.85f);
        for (int i = 0; i < 5; i++) Thorn(neck, new Vector3(-0.08f + i * 0.04f, 0.12f, -0.05f), new Vector3(-0.17f + i * 0.085f, 0.25f + i % 2 * 0.06f, -0.16f), 0.026f);

        // One arm for each thing he does to the road.
        MeshKit slam = BossKit(572), toss = BossKit(573), high = BossKit(574), low = BossKit(575);
        BossArm(slam, new Vector3(0.5f, 1.44f, 0.02f), new Vector3(0.76f, 0.98f, 0f), new Vector3(0.7f, 0.42f, 0.28f), 0.19f, 0.3f, flesh);
        for (int i = 0; i < 4; i++) Thorn(slam, new Vector3(0.78f, 0.95f - i * 0.12f, 0.02f + i * 0.06f), new Vector3(0.98f, 1.02f - i * 0.13f, -0.12f + i * 0.05f), 0.04f);
        slam.Splash(new Vector3(0.6f, 1.3f, 0.1f), 0.26f, RAW, 0.8f);
        BossArm(toss, new Vector3(-0.52f, 1.42f, 0.02f), new Vector3(-0.78f, 1.02f, 0.04f), new Vector3(-0.7f, 0.56f, 0.34f), 0.155f, 0.26f, flesh);
        // What he throws grows on him.
        for (int i = 0; i < 4; i++) toss.Paint(ACID * (0.75f + i % 2 * 0.2f), 0.35f).Lathe(new Vector3(-0.84f + i % 2 * 0.05f, 0.94f - i * 0.1f, 0.1f + i * 0.06f), new Vector3(0f, 0f, 60f), Vector3.one * (0.09f + i * 3 % 4 * 0.012f), 6, false, new Vector2(0.6f, -0.4f), new Vector2(0.95f, 0.1f), new Vector2(0.6f, 0.75f), new Vector2(0.1f, 0.95f));
        BossArm(high, new Vector3(0.3f, 1.58f, -0.1f), new Vector3(0.62f, 1.84f, -0.08f), new Vector3(0.74f, 1.6f, 0.34f), 0.085f, 0.24f, RAW * 1.6f);
        BossArm(low, new Vector3(-0.34f, 1.12f, 0.12f), new Vector3(-0.56f, 0.84f, 0.3f), new Vector3(-0.3f, 0.78f, 0.62f), 0.08f, 0.22f, RAW * 1.6f);

        MeshKit voice = BossKit(576);
        voice.At(Vector3.zero).Limb(0f).Paint(VOICE, 0.95f).Lathe(new Vector3(0.02f, 1.17f, 0.4f), new Vector3(82f, 0f, 6f), new Vector3(0.62f, 0.6f, 1.35f), 9, false, new Vector2(0.23f, 0.02f), new Vector2(0.15f, 0.09f), new Vector2(0.03f, 0.11f));

        // The second phase: thorns as long as arms. The third: he opens like a flower of bone.
        MeshKit second = BossKit(577), third = BossKit(578);
        for (int i = 0; i < 7; i++)
        {
            float a = Mathf.Lerp(-72f, 72f, i / 6f);
            Vector3 outward = Quaternion.Euler(0f, 0f, -a) * Vector3.up, root = new Vector3(0f, 1.36f, -0.16f) + outward * 0.28f;
            Thorn(second, root, root + outward * (0.34f + i % 2 * 0.09f) * (Mathf.Abs(a) < 30f ? 0.7f : 1f) + Vector3.back * 0.1f, 0.062f);
        }
        for (int i = 0; i < 8; i++)
        {
            int side = i % 2 * 2 - 1;
            float y = 1.5f - i / 2 * 0.17f;
            Thorn(third, new Vector3(side * 0.36f, y, 0.2f), new Vector3(side * (0.72f - i / 2 * 0.05f), y + 0.12f, 0.46f), 0.05f);
        }
        foreach (int side in new[] { -1, 1 }) Line(third, WET * 1.8f, 0.45f, 0.045f, new Vector3(side * 0.12f, 1.6f, 0.26f), new Vector3(side * 0.27f, 1.5f, 0.38f), new Vector3(side * 0.31f, 1.3f, 0.43f), new Vector3(side * 0.3f, 1.1f, 0.4f), new Vector3(side * 0.18f, 0.9f, 0.37f));

        return new List<BossPart>
        {
            new BossPart { name = "Legs", kit = BossLegs(579, 0.29f, 0.17f, trousers) },
            new BossPart { name = "Torso", kit = torso, pivot = new Vector3(0f, 0.82f, -0.05f), swing = new Vector3(1.5f, 4f, 4f), poses = new[] { At(-5f), At(11f, -14f, 0f, 0.05f, -0.2f), At(-28f, 12f, 0f, 0.3f, 0.45f), At(-38f, 6f, 5f, 0.5f, 0.4f), At(12f, 14f, 0f, 0.05f, -0.2f), At(15f, 0f, 0f, -0.05f, -0.1f) } },
            new BossPart { name = "Head", parent = "Torso", kit = neck, pivot = new Vector3(0.02f, 1.6f, 0.3f), size = 1.3f, swing = new Vector3(2f, 6f, 4f), poses = new[] { At(4f, 0f, -8f), At(-6f), At(20f), At(-28f, 12f, 14f), At(-4f), At(26f) } },
            new BossPart { name = "SlamArm", parent = "Torso", kit = slam, pivot = new Vector3(0.5f, 1.44f, 0.02f), swing = new Vector3(-8f, 0f, 0f), poses = new[] { At(4f), At(126f, 0f, 8f), At(50f), At(44f, 0f, -10f), At(-10f, 0f, 8f), At(-14f, 0f, 44f) } },
            new BossPart { name = "TossArm", parent = "Torso", kit = toss, pivot = new Vector3(-0.52f, 1.42f, 0.02f), swing = new Vector3(8f, 0f, 0f), poses = new[] { At(4f), At(-18f, 0f, -12f), At(18f), At(46f, 0f, 10f), At(124f, 0f, -12f), At(-14f, 0f, -44f) } },
            new BossPart { name = "HighArm", parent = "Torso", kit = high, pivot = new Vector3(0.3f, 1.58f, -0.1f), swing = new Vector3(6f, 8f, 0f), poses = new[] { At(0f), At(26f), At(-24f), At(-30f, -16f, 0f), At(14f), At(24f, 0f, 14f) } },
            new BossPart { name = "LowArm", parent = "Torso", kit = low, pivot = new Vector3(-0.34f, 1.12f, 0.12f), swing = new Vector3(5f, -8f, 0f), poses = new[] { At(0f), At(18f), At(-12f), At(-10f, 14f, 0f), At(24f), At(10f, 30f, -20f) } },
            new BossPart { name = "Voice", parent = "Torso", kit = voice, pivot = new Vector3(0.02f, 1.17f, 0.36f), poses = new[] { Gone, Gone, Gone, Gone, Gone, At(0f) } },
            new BossPart { name = "Second", parent = "Torso", kit = second, pivot = new Vector3(0f, 1.36f, -0.16f), phase = 1, poses = new[] { At(0f) } },
            new BossPart { name = "Third", parent = "Torso", kit = third, pivot = new Vector3(0f, 1.25f, 0.1f), phase = 2, poses = new[] { At(0f) } }
        };
    }
    #endregion

    // What is thrown
    #region
    // The edge of anything that hurts to stand in: a bright, uneven ring as long and wide as the hit.
    private static void HotEdge(MeshKit kit, Color color)
    {
        const int POINTS = 22;
        Vector3 On(int i, float reach)
        {
            float a = i % POINTS * 2f * Mathf.PI / POINTS, c = Mathf.Cos(a), s = Mathf.Sin(a), uneven = 1f - i % POINTS * 7 % 5 * 0.012f;
            // Between a circle and a box, so it fills the lane.
            return new Vector3(Mathf.Sign(c) * Mathf.Pow(Mathf.Abs(c), 0.55f) * 2.05f * reach * uneven, 0f, Mathf.Sign(s) * Mathf.Pow(Mathf.Abs(s), 0.55f) * 2.95f * reach * uneven);
        }
        var ground = new Vector3[POINTS];
        for (int i = 0; i < POINTS; i++) ground[i] = On(i, 0.93f) + Vector3.up * 0.05f;
        kit.Paint(color).Patch(Vector3.up, ground);
        for (int i = 0; i < POINTS; i++) kit.Paint(new Color(0.95f, 0.2f, 0.01f), 0.75f).Patch(Vector3.up, On(i, 1f) + Vector3.up * 0.04f, On(i + 1, 1f) + Vector3.up * 0.04f, On(i + 1, 0.9f) + Vector3.up * 0.09f, On(i, 0.9f) + Vector3.up * 0.09f);
    }

    // A rounded, uneven spot lying on the pool.
    private static void Puddle(MeshKit kit, Vector3 at, float wide)
    {
        var edge = new Vector3[8];
        for (int i = 0; i < edge.Length; i++) edge[i] = at + Quaternion.Euler(0f, -i * 45f, 0f) * Vector3.right * (wide * kit.Range(0.75f, 1.1f));
        kit.Patch(Vector3.up, edge);
    }

    /// <summary>Burning fuel on the road. In meters, flat enough to see the zombies behind it.</summary>
    public static MeshKit FirePool()
    {
        var kit = new MeshKit(590) { Wear = 0.1f };
        HotEdge(kit, TAR * 1.6f);
        for (int i = 0; i < 9; i++)
        {
            float x = kit.Range(-1.3f, 1.3f), z = -2.4f + i * 0.6f;
            Puddle(kit.Paint(EMBER * 0.8f, 0.35f), new Vector3(x, 0.07f + i * 0.002f, z), kit.Range(0.25f, 0.6f));
        }
        for (int i = 0; i < 8; i++) Flames(kit, new Vector3((i % 3 - 1) * 1.15f + kit.Range(-0.2f, 0.2f), 0.03f, -2.3f + i * 0.66f), 0.42f, kit.Range(1f, 1.6f), 4);
        return kit;
    }

    /// <summary>What Spitters and Patient Zero throw, spread over the road.</summary>
    public static MeshKit AcidPool()
    {
        var kit = new MeshKit(591) { Wear = 0.1f };
        HotEdge(kit, ACID * 0.62f);
        for (int i = 0; i < 8; i++)
        {
            float x = kit.Range(-1.2f, 1.2f), z = -2.3f + i * 0.65f;
            Puddle(kit.Paint(ACID, 0.2f), new Vector3(x, 0.07f + i * 0.002f, z), kit.Range(0.35f, 0.7f));
        }
        for (int i = 0; i < 12; i++) kit.Paint(ACID * (i % 2 == 0 ? 1.1f : 0.85f), 0.35f).Lathe(new Vector3(kit.Range(-1.6f, 1.6f), 0.04f, -2.5f + i * 0.45f), default, Vector3.one * kit.Range(0.13f, 0.34f), 7, false, new Vector2(1f, 0f), new Vector2(0.85f, 0.5f), new Vector2(0.4f, 0.85f), new Vector2(0.05f, 0.95f));
        return kit;
    }

    public static MeshKit FuelDrum()
    {
        var kit = new MeshKit(592) { Wear = 0.12f };
        kit.Paint(CAR * 1.6f).Lathe(Vector3.zero, new Vector3(24f, 0f, 38f), Vector3.one, 9, false, new Vector2(0.36f, -0.5f), new Vector2(0.36f, -0.2f), new Vector2(0.4f, -0.17f), new Vector2(0.36f, -0.14f), new Vector2(0.36f, 0.14f), new Vector2(0.4f, 0.17f), new Vector2(0.36f, 0.2f), new Vector2(0.36f, 0.5f));
        Flames(kit, Quaternion.Euler(24f, 0f, 38f) * new Vector3(0f, 0.45f, 0f), 0.3f, 0.95f, 7);
        return kit;
    }

    public static MeshKit AcidLump()
    {
        var kit = new MeshKit(593) { Wear = 0.1f };
        kit.Paint(ACID, 0.35f).Lathe(Vector3.zero, new Vector3(14f, 0f, 20f), new Vector3(1f, 0.9f, 1.15f), 8, false, new Vector2(0.12f, -0.5f), new Vector2(0.42f, -0.3f), new Vector2(0.5f, 0.05f), new Vector2(0.36f, 0.36f), new Vector2(0.08f, 0.5f));
        for (int i = 0; i < 6; i++) Spike(kit.Paint(i % 2 == 0 ? ACID * 0.8f : RAW, i % 2 == 0 ? 0.3f : 0f), Quaternion.Euler(0f, i * 60f, 0f) * new Vector3(0.3f, 0.1f, 0f), Quaternion.Euler(0f, i * 60f + 15f, 0f) * new Vector3(0.62f, 0.35f + i % 3 * 0.12f, 0f), 0.13f, 4);
        return kit;
    }
    #endregion
}
