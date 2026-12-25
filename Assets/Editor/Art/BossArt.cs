using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// The six bosses, each the source of the marks its horde carries. A boss is a few stiff parts that BossPose turns, and legs
/// that walk in the shader. Only what is under the visual ever changes, so combat never notices.
/// Built facing +Z with the feet at 0, like the others.
/// </summary>
public static partial class ZombieArt
{
    /// <summary>One moving part. The pivot is where it turns, in the model. The first part of a body stands still.</summary>
    public class BossPart
    {
        public string name, parent;
        public MeshKit kit;
        public Vector3 pivot;
        public float size = 1f; // Around the pivot.
        public Vector3 swing;
        public int phase; // Grows out when the boss gets there.
        /// <summary>One for each BossStance, or fewer: the rest look like the first. X leans back above 0 and lifts an arm forward.</summary>
        public BossPose.Pose[] poses;
    }

    private const float BOSS_PACE = 2f;

    private static MeshKit BossKit(int seed) => new MeshKit(seed) { Wear = 0.1f, Pace = BOSS_PACE, Prowl = 0f, ShadeReach = 0.6f };

    private static BossPose.Pose At(float x, float y = 0f, float z = 0f, float down = 0f, float ahead = 0f) => new BossPose.Pose { angles = new Vector3(x, y, z), shift = new Vector3(0f, -down, -ahead) };

    // Legs that carry a giant: bowed, uneven, and torn open at the knee.
    private static MeshKit BossLegs(int seed, float wide, float thick, Color cloth)
    {
        MeshKit kit = BossKit(seed);
        for (int side = -1; side <= 1; side += 2)
        {
            float big = side == 1 ? 1.12f : 0.95f;
            Vector3 hip = new Vector3(side * wide * 0.62f, 0.8f, -0.08f), knee = new Vector3(side * wide * 1.05f, 0.45f, 0.08f), ankle = new Vector3(side * wide * 0.98f, 0.11f, -0.1f);
            kit.At(Vector3.zero).Limb(side * 0.75f, hip.y, hip.z);
            kit.Paint(cloth);
            Flesh(kit, 8, (hip, thick * 1.1f * big, thick * 1.2f * big), (Vector3.Lerp(hip, knee, 0.5f), thick * big, thick * 1.08f * big), (knee, thick * 0.68f * big, thick * 0.74f * big));
            kit.Joint(-0.45f, knee.y, knee.z);
            kit.Paint(cloth * 0.7f).Tatters(knee + Vector3.up * 0.05f, thick * 0.8f * big, thick * 0.84f * big, 0.2f, 9, 1.15f, 0.15f);
            Spike(kit.Paint(bone), knee + new Vector3(0f, 0f, thick * 0.3f), knee + new Vector3(side * 0.03f, 0.07f, thick * 1.25f), thick * 0.4f, 5);
            kit.Paint(flesh * 0.82f);
            Flesh(kit, 8, (knee, thick * 0.66f * big, thick * 0.72f * big), (Vector3.Lerp(knee, ankle, 0.35f), thick * 0.62f * big, thick * 0.74f * big), (ankle, thick * 0.42f * big, thick * 0.46f * big));
            kit.Paint(rotten).Brick(new Vector3(ankle.x + side * 0.01f, 0.055f, 0f), new Vector3(thick * 1.25f, 0.11f, 0.32f) * big, 0.03f, new Vector3(0f, side * 14f, 0f), 0.8f, 0.7f, new Vector2(0f, -0.04f));
            for (int toe = -1; toe <= 1; toe++) Spike(kit.Paint(NAIL), new Vector3(ankle.x + side * 0.03f + toe * 0.055f, 0.05f, 0.13f), new Vector3(ankle.x + side * 0.06f + toe * 0.075f, 0.01f, 0.26f), 0.034f, 4);
            kit.Splash(knee + new Vector3(0f, -0.04f, 0.1f), 0.16f, BLOOD, 0.75f).Splash(ankle, 0.15f, DRY, 0.7f);
        }
        kit.At(Vector3.zero).Limb(0f).Paint(cloth);
        Flesh(kit, 9, (new Vector3(0f, 0.62f, -0.08f), wide * 0.75f, 0.16f), (new Vector3(0f, 0.76f, -0.08f), wide * 1.2f, 0.23f), (new Vector3(0f, 0.92f, -0.05f), wide * 1.1f, 0.22f));
        return kit;
    }

    // Roadblock
    #region
    /// <summary>
    /// The driver who stopped the evacuation, and everything that ran into him. One arm ends in the front of a car, with a
    /// headlight that still burns. The other is a fist that drags. A plank of the barrier stands in his back.
    /// </summary>
    public static List<BossPart> Roadblock()
    {
        Take(Horde.Roadblock);
        Color skin = flesh * 0.94f;

        // A hump of muscle over narrow hips, pulled down on the side of the car.
        MeshKit torso = BossKit(501);
        torso.Paint(skin * 0.86f);
        Flesh(torso, 10, (new Vector3(0f, 0.8f, -0.06f), 0.24f, 0.2f), (new Vector3(0.02f, 0.98f, 0f), 0.3f, 0.25f), (new Vector3(0.03f, 1.14f, 0.05f), 0.39f, 0.31f));
        torso.Paint(skin);
        Flesh(torso, 11, (new Vector3(0.03f, 1.1f, 0.04f), 0.38f, 0.3f), (new Vector3(0.04f, 1.32f, 0.08f), 0.49f, 0.35f), (new Vector3(0.02f, 1.52f, 0.03f), 0.5f, 0.33f), (new Vector3(-0.04f, 1.7f, -0.07f), 0.34f, 0.25f), (new Vector3(-0.06f, 1.79f, -0.12f), 0.13f, 0.11f));
        // Torn open from the collar to the belly on the side of the fist. The ribs stand out like the teeth of a trap.
        torso.Paint(inside * 0.5f).Lathe(new Vector3(-0.1f, 1.13f, 0.27f), new Vector3(80f, 0f, 12f), new Vector3(0.8f, 0.6f, 1.3f), 10, false, new Vector2(0.23f, -0.08f), new Vector2(0.25f, 0.08f), new Vector2(0.16f, 0.14f));
        torso.StaysClean = true;
        for (int side = -1; side <= 1; side += 2)
        for (int i = 0; i < 5; i++)
        {
            float y = 1.37f - i * 0.115f, wide = 0.2f + Mathf.Sin((i + 0.6f) / 5f * Mathf.PI) * 0.06f, z = 0.38f - i * 0.03f;
            Vector3 bend = new Vector3(-0.1f + side * wide * 0.85f, y, z + 0.13f);
            torso.Paint(bone * (0.95f - i * 0.02f)).Bone(new Vector3(-0.1f + side * wide * 1.1f, y + 0.05f, z - 0.06f), bend, 0.036f, 0.031f, 5);
            Spike(torso, bend, new Vector3(-0.1f + side * 0.05f, y - 0.05f, z + 0.15f + i % 2 * 0.04f), 0.032f);
        }
        torso.StaysClean = false;
        for (int side = -1; side <= 1; side += 2)
        {
            torso.Paint(skin * 0.95f);
            Flesh(torso, 7, (new Vector3(side * 0.08f, 1.5f, 0.32f), 0.09f, 0.1f), (new Vector3(side * 0.24f, 1.66f, 0.1f), 0.14f, 0.14f), (new Vector3(side * 0.42f, 1.6f, 0.02f), 0.13f, 0.14f));
        }
        Line(torso, rotten * 1.7f, 0f, 0.022f, new Vector3(0.12f, 1.62f, 0.27f), new Vector3(0.26f, 1.55f, 0.35f), new Vector3(0.34f, 1.4f, 0.4f), new Vector3(0.42f, 1.32f, 0.33f));
        Line(torso, rotten * 1.7f, 0f, 0.02f, new Vector3(0.3f, 1.24f, 0.35f), new Vector3(0.22f, 1.1f, 0.33f), new Vector3(0.26f, 0.98f, 0.24f));
        Spine(torso, new[] { new Vector3(0f, 0.92f, -0.25f), new Vector3(0.02f, 1.25f, -0.25f), new Vector3(0f, 1.6f, -0.28f), new Vector3(-0.05f, 1.8f, -0.12f) }, 8, 0.16f, new Vector3(0f, 0.6f, -0.8f));

        // A door of the car over the shoulder it came through, and glass that never came out.
        torso.At(new Vector3(0.45f, 1.66f, 0.03f), new Vector3(8f, -14f, -34f)).Paint(CAR * 1.25f).Box(Vector3.zero, new Vector3(0.44f, 0.07f, 0.46f), 0.025f, default, 0.86f, 0.9f);
        torso.Paint(CAR * 0.8f).Brick(new Vector3(0.02f, 0.05f, 0f), new Vector3(0.3f, 0.03f, 0.3f), 0.008f);
        torso.Paint(CHROME).Brick(new Vector3(0.1f, 0.055f, 0.17f), new Vector3(0.12f, 0.03f, 0.03f), 0.004f);
        torso.At(Vector3.zero);
        for (int i = 0; i < 7; i++) Spike(torso.Paint(GLASS * (0.8f + i % 3 * 0.12f)), new Vector3(0.12f + i * 0.05f, 1.64f - i * 0.012f, -0.08f - i % 2 * 0.06f), new Vector3(0.13f + i * 0.075f, 1.86f + i * 3 % 4 * 0.035f - i * 0.025f, -0.2f), 0.042f, 3);
        // The barrier he broke through, still in his back.
        torso.At(new Vector3(-0.2f, 1.6f, -0.2f), new Vector3(-12f, 12f, 24f));
        for (int i = 0; i < 5; i++) torso.Paint(i % 2 == 0 ? new Color(0.62f, 0.6f, 0.55f) : HAZARD * 1.15f).Brick(new Vector3(0f, -0.26f + i * 0.13f, 0f), new Vector3(0.15f, 0.13f, 0.045f), i == 4 ? 0.02f : 0f, default, i == 4 ? 0.55f : 1f);
        torso.At(Vector3.zero);
        torso.Paint(NAIL * 1.6f).Brick(new Vector3(0.24f, 1.2f, 0.37f), new Vector3(0.07f, 0.5f, 0.025f), 0.004f, new Vector3(-6f, 24f, 38f));
        Bruise(torso, new Vector3(0.35f, 1.35f, 0.3f), new Vector3(-0.45f, 1.4f, 0.1f), new Vector3(0.1f, 1f, 0.25f), new Vector3(-0.2f, 1.66f, 0.1f), new Vector3(0.3f, 1.2f, -0.2f));
        torso.Splash(new Vector3(-0.1f, 1.1f, 0.35f), 0.3f, BLOOD, 0.8f).Splash(new Vector3(-0.08f, 0.88f, 0.2f), 0.22f, DRY, 0.8f).Splash(new Vector3(0.4f, 1.55f, 0.15f), 0.2f, BLOOD, 0.7f).Splash(new Vector3(-0.18f, 1.6f, -0.2f), 0.18f, BLOOD, 0.75f);

        // Small, low and forward, as if the rest of him were a thing it hides under.
        MeshKit neck = BossKit(502);
        neck.At(Vector3.zero).Limb(0f);
        Skull(neck, 42f, true, 1.4f);
        for (int i = 0; i < 4; i++) Spike(neck.Paint(bone * 0.85f), new Vector3(0.05f + i * 0.02f, 0.11f - i * 0.02f, 0.06f - i * 0.05f), new Vector3(0.09f + i * 0.045f, 0.22f - i * 0.025f, -0.02f - i * 0.08f), 0.032f, 4);
        neck.Paint(skin * 0.88f);
        Flesh(neck, 8, (new Vector3(0f, -0.05f, -0.34f), 0.15f, 0.15f), (new Vector3(0f, -0.02f, -0.16f), 0.12f, 0.12f), (new Vector3(0f, 0f, -0.05f), 0.1f, 0.1f));
        neck.Splash(new Vector3(0f, -0.15f, 0.12f), 0.12f, BLOOD, 0.7f);

        // The arm of the car.
        MeshKit car = BossKit(503);
        Vector3 shoulder = new Vector3(0.48f, 1.46f, 0.06f), elbow = new Vector3(0.63f, 1.02f, 0.08f);
        car.Paint(skin);
        Flesh(car, 8, (shoulder + new Vector3(-0.06f, 0.12f, 0f), 0.16f, 0.17f), (shoulder + new Vector3(0.03f, 0f, 0f), 0.23f, 0.24f), (Vector3.Lerp(shoulder, elbow, 0.55f), 0.18f, 0.19f), (elbow, 0.16f, 0.17f), (new Vector3(0.64f, 0.84f, 0.12f), 0.19f, 0.15f));
        car.At(new Vector3(0.64f, 0.52f, 0.17f), new Vector3(-8f, 6f, 4f));
        CarFront(car);
        car.At(Vector3.zero);
        // Skin has grown over the hood like roots.
        for (int i = 0; i < 5; i++)
        {
            float x = 0.46f + i * 0.09f, low = 0.5f + i * 3 % 5 * 0.055f;
            car.Paint(i % 2 == 0 ? skin * 0.85f : bruised * 1.1f);
            Flesh(car, 5, (new Vector3(x, 0.9f, 0.2f), 0.055f, 0.05f), (new Vector3(x + 0.01f, 0.72f, 0.335f), 0.042f, 0.035f), (new Vector3(x - 0.015f, low, 0.36f), 0.012f, 0.012f));
        }
        car.Splash(new Vector3(0.6f, 0.86f, 0.3f), 0.2f, BLOOD, 0.75f).Splash(new Vector3(0.66f, 0.16f, 0.35f), 0.26f, BLOOD, 0.7f).Splash(new Vector3(0.8f, 0.6f, 0.2f), 0.18f, RUST, 0.7f).Splash(new Vector3(0.5f, 0.4f, 0.35f), 0.13f, RUST, 0.7f);

        // The other arm: longer than it should be, and all of it in the fist.
        MeshKit fist = BossKit(504);
        shoulder = new Vector3(-0.47f, 1.48f, 0.06f);
        elbow = new Vector3(-0.68f, 0.98f, 0.02f);
        Vector3 hand = new Vector3(-0.62f, 0.34f, 0.26f), cut = Vector3.Lerp(elbow, hand, 0.55f);
        fist.Paint(skin);
        Flesh(fist, 8, (shoulder + new Vector3(0.06f, 0.13f, 0f), 0.14f, 0.15f), (shoulder, 0.2f, 0.21f), (Vector3.Lerp(shoulder, elbow, 0.45f), 0.16f, 0.17f), (elbow, 0.1f, 0.105f));
        for (int i = 0; i < 4; i++) Spike(fist.Paint(bone * (1f - i * 0.06f)), Vector3.Lerp(elbow, hand, i * 0.17f) + new Vector3(-0.04f, 0f, -0.04f), Vector3.Lerp(elbow, hand, i * 0.17f) + new Vector3(-0.17f, 0.09f, -0.2f), 0.055f, 5);
        fist.Paint(skin * 0.92f);
        Flesh(fist, 8, (elbow, 0.105f, 0.11f), (Vector3.Lerp(elbow, hand, 0.3f), 0.165f, 0.16f), (cut, 0.16f, 0.155f));
        fist.Paint(bruised);
        Flesh(fist, 8, (cut, 0.161f, 0.156f), (hand + new Vector3(0f, 0.08f, -0.03f), 0.13f, 0.13f));
        fist.Paint(rotten * 1.1f).Box(hand, new Vector3(0.38f, 0.32f, 0.3f), 0.075f, new Vector3(-16f, 0f, 4f), 0.8f, 0.85f);
        for (int i = 0; i < 4; i++)
        {
            Vector3 root = hand + new Vector3((i - 1.5f) * 0.095f, -0.1f, 0.13f);
            fist.Paint(rotten * 1.35f).Bone(root + new Vector3(0f, 0.12f, -0.04f), root + new Vector3(0f, 0f, 0.07f), 0.056f, 0.05f, 5);
            fist.Paint(rotten).Bone(root + new Vector3(0f, 0.01f, 0.06f), root + new Vector3(0f, -0.1f, 0.03f), 0.05f, 0.04f, 5);
            Spike(fist.Paint(bone * 0.75f), root + new Vector3(0f, -0.09f, 0.03f), root + new Vector3((i - 1.5f) * 0.02f, -0.23f, 0.1f), 0.038f, 4);
        }
        Bruise(fist, elbow, shoulder + new Vector3(-0.1f, -0.1f, 0.1f));
        fist.Splash(hand + new Vector3(0f, -0.05f, 0.1f), 0.34f, BLOOD, 0.7f).Splash(cut + Vector3.forward * 0.1f, 0.14f, BLOOD, 0.7f);

        return new List<BossPart>
        {
            new BossPart { name = "Legs", kit = BossLegs(500, 0.27f, 0.17f, trousers) },
            new BossPart { name = "Torso", kit = torso, pivot = new Vector3(0f, 0.85f, -0.05f), swing = new Vector3(1.5f, 4f, 3f), poses = new[] { At(-4f), At(12f, -14f, 0f, 0.05f, -0.2f), At(-30f, 10f, 0f, 0.35f, 0.5f), At(-33f, 12f, 5f, 0.5f, 0.5f) } },
            new BossPart { name = "Head", parent = "Torso", kit = neck, pivot = new Vector3(-0.04f, 1.5f, 0.5f), size = 1.35f, swing = new Vector3(2f, -5f, 0f), poses = new[] { At(4f), At(-10f), At(24f), At(-20f, 14f, 16f) } },
            new BossPart { name = "CarArm", parent = "Torso", kit = car, pivot = new Vector3(0.48f, 1.46f, 0.06f), swing = new Vector3(-7f, 0f, 0f), poses = new[] { At(4f), At(108f, 0f, 6f), At(58f), At(56f, 0f, -4f) } },
            new BossPart { name = "FistArm", parent = "Torso", kit = fist, pivot = new Vector3(-0.47f, 1.48f, 0.06f), swing = new Vector3(8f, 0f, 0f), poses = new[] { At(6f), At(-24f, 0f, -14f), At(22f, 0f, -12f), At(44f, 0f, -6f) } }
        };
    }

    // The front of a car hanging by its firewall: the nose points down, the hood faces ahead.
    private static void CarFront(MeshKit kit)
    {
        Color body = CAR * 1.35f;
        kit.Paint(body).Box(new Vector3(0f, -0.04f, 0f), new Vector3(0.5f, 0.64f, 0.28f), 0.05f, default, 0.95f, 1f);
        kit.Paint(body * 1.18f).Box(new Vector3(0f, -0.12f, 0.145f), new Vector3(0.4f, 0.4f, 0.05f), 0.02f, new Vector3(5f, 0f, 3f), 0.92f, 1f);
        // The windshield is all teeth.
        kit.Paint(SOCKET * 1.5f).Brick(new Vector3(0f, 0.2f, 0.12f), new Vector3(0.4f, 0.17f, 0.06f), 0.01f, new Vector3(-22f, 0f, 0f), 0.85f);
        for (int i = 0; i < 6; i++) Spike(kit.Paint(GLASS * (0.8f + i % 2 * 0.2f)), new Vector3((i - 2.5f) * 0.07f, i % 2 == 0 ? 0.12f : 0.28f, 0.165f), new Vector3((i - 2.3f) * 0.07f, 0.2f, 0.18f), 0.035f, 3);
        kit.Paint(SOCKET * 1.6f).Brick(new Vector3(0f, -0.345f, 0.075f), new Vector3(0.3f, 0.05f, 0.15f), 0.005f);
        kit.Paint(CHROME * 0.9f);
        for (int i = 0; i < 4; i++) kit.Brick(new Vector3((i - 1.5f) * 0.07f, -0.355f, 0.08f), new Vector3(0.018f, 0.06f, 0.15f), 0f);
        kit.Paint(CHROME).Box(new Vector3(-0.03f, -0.4f, 0.03f), new Vector3(0.58f, 0.075f, 0.13f), 0.025f, new Vector3(0f, 0f, -7f));
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(CHROME * 0.8f).Lathe(new Vector3(side * 0.2f, -0.3f, 0.15f), new Vector3(70f, 0f, 0f), Vector3.one, 8, false, new Vector2(0.07f, -0.04f), new Vector2(0.075f, 0.02f), new Vector2(0.055f, 0.03f));
            // One of them never went out.
            kit.Paint(side == 1 ? new Color(1f, 0.78f, 0.42f) : SOCKET, side == 1 ? 1f : 0f).Lathe(new Vector3(side * 0.2f, -0.3f, 0.15f), new Vector3(70f, 0f, 0f), Vector3.one, 8, false, new Vector2(0.055f, 0.025f), new Vector2(0.03f, 0.045f));
            kit.Paint(TAR * 1.6f).Lathe(new Vector3(side * 0.27f, -0.14f, -0.05f), new Vector3(0f, 0f, 90f), Vector3.one, 9, false, new Vector2(0.09f, -0.055f), new Vector2(0.135f, -0.05f), new Vector2(0.135f, 0.05f), new Vector2(0.09f, 0.055f));
            kit.Paint(STEEL).Lathe(new Vector3(side * 0.27f, -0.14f, -0.05f), new Vector3(0f, 0f, 90f), Vector3.one, 6, false, new Vector2(0.06f, -0.065f), new Vector2(0.06f, 0.065f));
        }
        kit.Push(kit.ToWorld(new Vector3(-0.25f, -0.36f, 0.14f)), 0.24f, kit.ToWorldDirection(new Vector3(0.06f, 0.1f, -0.06f)));
    }
    #endregion
}

/// <summary>Bakes the bosses, puts them into their prefabs, and makes the lane warnings.</summary>
public static class BossArt
{
    private const string PREFABS = "Assets/Prefabs/", FIGURES = "Assets/Prefabs/Figures/";

    [MenuItem("The Last Mile/Art/Generate Bosses")]
    private static void Menu() => Debug.Log(Generate());

    public static string Generate()
    {
        var log = new StringBuilder();
        Warnings();
        Hazard(log, "LaneHazard", ZombieArt.FirePool(), ZombieArt.FuelDrum());
        Hazard(log, "InfectedPool", ZombieArt.AcidPool(), ZombieArt.AcidLump());
        Edit("Boss_Roadblock", root => Dress(log, root, root, "Boss_Roadblock", ZombieArt.Roadblock(), 2.85f));
        Edit("Boss_Tanker", root => Dress(log, root, root, "Boss_Tanker", ZombieArt.Tanker(), 2.75f));
        Edit("Boss_Foreman", root =>
        {
            GameObject slab = root.transform.Find("Visual/Barricade").gameObject;
            slab.transform.localPosition = new Vector3(0f, -root.transform.localPosition.y, -1.7f);
            slab.transform.localScale = Vector3.one;
            // Built facing ahead like everything else, and turned to the squad.
            Prop(slab, SectorArt.Save(log, FIGURES, "Boss_Foreman_Slab", ZombieArt.Slab(), Matrix4x4.Rotate(Quaternion.Euler(0f, 180f, 0f)), false, true), CombatArt.Load("Hazard"), true);
            Dress(log, root, root, "Boss_Foreman", ZombieArt.Foreman(), 2.85f, slab, 5f);
        });
        Edit("Boss_Siren", root => Dress(log, root, root, "Boss_Siren", ZombieArt.Siren(), 2.75f));
        Edit("Boss_Wardens", root =>
        {
            Warden(log, root, root, "Boss_Wardens", false);
            Warden(log, root, root.transform.Find("Partner").gameObject, "Boss_Wardens_Partner", true);
        });
        Edit("Boss_PatientZero", root =>
        {
            Dress(log, root, root, "Boss_PatientZero", ZombieArt.PatientZero(), 2.85f);
            var strip = root.GetComponentInChildren<LaneFlood>(true).transform.Find("Strip").GetComponent<MeshRenderer>();
            strip.sharedMaterial = CombatArt.Load("Warning_Flood");
            Quiet(strip);
        });
        Impact(log);
        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    private static Material Warning(string name, Color fill, Color marks, Color edge, float border, float closing, float front, float spacing)
    {
        Material material = CombatArt.Make(name, "The Last Mile/Lane Warning");
        material.SetColor("_BaseColor", fill);
        material.SetColor("_MarkColor", marks);
        material.SetColor("_EdgeColor", edge);
        material.SetFloat("_Border", border);
        material.SetFloat("_Closing", closing);
        material.SetFloat("_Front", front);
        material.SetFloat("_Spacing", spacing);
        return material;
    }

    private static Color Fade(Color color, float alpha) => new Color(color.r, color.g, color.b, alpha);

    private static void Warnings()
    {
        Color bright = new Color(1f, 0.3f, 0.04f);
        Warning("Warning_Lane", Fade(new Color(0.75f, 0.24f, 0f), 0.34f), Fade(bright, 0.75f), Fade(bright, 0.95f), 0.13f, 0f, 0f, 3.2f);
        Warning("Warning_Spot", Fade(new Color(0.75f, 0.24f, 0f), 0.3f), Fade(bright, 0f), Fade(bright, 0.95f), 0.16f, 0f, 0f, 0f);
        // Only the infection itself is magenta, and its edge still says that it hurts.
        Warning("Warning_Flood", new Color(0.5f, 0.01f, 0.28f, 0.66f), new Color(1f, 0.08f, 0.55f, 0.55f), Fade(bright, 1f), 0.2f, 0f, 0f, 2.4f);
        Material hazard = CombatArt.Make("Hazard", CombatArt.STYLIZED);
        hazard.SetColor("_GlowColor", new Color(1.6f, 1.6f, 1.6f));
        hazard.SetFloat("_GlowPaint", 1f);
        Warning("Warning_Fill", Fade(new Color(0.8f, 0.25f, 0f), 0.62f), Fade(bright, 0f), Fade(bright, 0.95f), 0.13f, 1.1f, 0.4f, 0f);
    }

    /// <summary>The road breaking open under a slam. PooledEffect stretches it over the lane, so it is built that big and shrunk.</summary>
    private static void Impact(StringBuilder log)
    {
        const string PREFAB = PREFABS + "SlamImpact.prefab";
        const float WIDE = 4.5f, HIGH = 1.5f, LONG = 32f;
        var kit = new MeshKit(530) { Wear = 0.14f };
        Color road = new Color(0.36f, 0.34f, 0.33f), dust = new Color(0.56f, 0.52f, 0.48f), dark = new Color(0.07f, 0.06f, 0.06f);
        for (int i = 0; i < 46; i++)
        {
            float z = Mathf.Lerp(-LONG * 0.49f, LONG * 0.49f, i / 45f), side = i % 2 == 0 ? 1f : -1f, x = side * kit.Range(0.3f, 1.9f), high = kit.Range(0.35f, 1f) * HIGH;
            var root = new Vector3(x, -0.05f, z);
            kit.Paint(kit.Range(0f, 1f) < 0.4f ? dust : road).Bone(root, root + new Vector3(side * high * 0.45f, high, kit.Range(-0.3f, 0.3f)), kit.Range(0.2f, 0.42f), 0.03f, 4);
        }
        var from = new Vector3(0f, 0.03f, -LONG * 0.49f);
        for (int i = 1; i <= 16; i++)
        {
            var to = new Vector3(kit.Range(-0.8f, 0.8f), 0.03f, Mathf.Lerp(-LONG * 0.49f, LONG * 0.49f, i / 16f));
            kit.Paint(dark).Patch(Vector3.up, from + Vector3.left * 0.16f, from + Vector3.right * 0.16f, to + Vector3.right * 0.16f, to + Vector3.left * 0.16f);
            from = to;
        }
        Mesh mesh = SectorArt.Save(log, FIGURES, "SlamImpact", kit, Matrix4x4.Scale(new Vector3(1f / WIDE, 1f / HIGH, 1f / LONG)), false, true);
        Material material = CombatArt.Make("Debris", CombatArt.STYLIZED);

        GameObject root1 = PrefabUtility.LoadPrefabContents(PREFAB);
        root1.GetComponent<MeshFilter>().sharedMesh = mesh;
        var view = root1.GetComponent<MeshRenderer>();
        view.sharedMaterial = material;
        view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        PrefabUtility.SaveAsPrefabAsset(root1, PREFAB);
        PrefabUtility.UnloadPrefabContents(root1);
    }

    private static void Quiet(MeshRenderer view)
    {
        view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        view.receiveShadows = false;
    }

    private static void Prop(GameObject owner, Mesh mesh, Material material, bool hasShadow)
    {
        owner.GetComponent<MeshFilter>().sharedMesh = mesh;
        var view = owner.GetComponent<MeshRenderer>();
        view.sharedMaterial = material;
        if (!hasShadow) view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    private static void Edit(string prefab, Action<GameObject> change)
    {
        string path = PREFABS + prefab + ".prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            change(root);
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    // The canister, the mark where it lands and the pool it leaves. The collider and the timing stay as they are.
    private static void Hazard(StringBuilder log, string prefab, MeshKit pool, MeshKit canister) => Edit(prefab, root =>
    {
        Material material = CombatArt.Load("Hazard");
        Transform marker = root.transform.Find("Marker"), puddle = root.transform.Find("Pool"), thrown = root.transform.Find("Canister");
        puddle.localPosition = Vector3.zero;
        puddle.localScale = thrown.localScale = Vector3.one;
        Prop(puddle.gameObject, SectorArt.Save(log, FIGURES, prefab + "_Pool", pool, Matrix4x4.identity, false, true), material, false);
        Prop(thrown.gameObject, SectorArt.Save(log, FIGURES, prefab + "_Canister", canister, Matrix4x4.identity, false, true), material, true);

        var view = marker.GetComponent<MeshRenderer>();
        view.sharedMaterial = CombatArt.Load("Warning_Spot");
        Quiet(view);
        Transform closing = marker.Find("Closing");
        if (closing == null)
        {
            closing = new GameObject("Closing", typeof(MeshFilter), typeof(MeshRenderer)) { layer = marker.gameObject.layer }.transform;
            closing.SetParent(marker, false);
        }
        closing.localPosition = Vector3.up;
        closing.GetComponent<MeshFilter>().sharedMesh = marker.GetComponent<MeshFilter>().sharedMesh;
        view = closing.GetComponent<MeshRenderer>();
        view.sharedMaterial = CombatArt.Load("Warning_Spot");
        Quiet(view);
        var saved = new SerializedObject(root.GetComponent<LaneHazard>());
        saved.FindProperty("closing").objectReferenceValue = closing;
        saved.ApplyModifiedPropertiesWithoutUndo();
    });

    // The lamps are the object that combat switches on and off. They ride on the arm that carries the shield.
    private static void Warden(StringBuilder log, GameObject root, GameObject body, string name, bool isTall)
    {
        const float SIZE = 2.6f;
        Transform visual = body.transform.Find("Visual");
        GameObject lamps = null;
        foreach (Transform child in visual.GetComponentsInChildren<Transform>(true)) if (child.name == "Shield") lamps = child.gameObject;
        lamps.transform.SetParent(visual, false);
        Dress(log, root, body, name, ZombieArt.Warden(isTall), SIZE, lamps, 0f, true);

        Transform arm = visual.Find("Figure/Torso/ShieldArm");
        // Measured at rest, where no joint is turned.
        Vector3 rest = Vector3.zero;
        foreach (BossPose.Part part in body.GetComponent<BossPose>().parts) if (part.joint.name == "Torso" || part.joint.name == "ShieldArm") rest += part.rest;
        Matrix4x4 place = Matrix4x4.TRS(Vector3.down * root.transform.localPosition.y, Quaternion.Euler(0f, 180f, 0f), Vector3.one * SIZE);
        lamps.transform.SetParent(arm, false);
        lamps.transform.localPosition = Vector3.zero;
        lamps.transform.localRotation = Quaternion.identity;
        lamps.transform.localScale = Vector3.one;
        Prop(lamps, SectorArt.Save(log, FIGURES, name + "_Lamps", ZombieArt.ShieldLamps(isTall), Matrix4x4.Translate(-rest) * place, false, true), CombatArt.Load("Hazard"), false);
        lamps.SetActive(false);
    }

    // Replaces what is under the visual of a body, except its guard. Everything on the body stays, and BossPose comes last.
    private static void Dress(StringBuilder log, GameObject root, GameObject body, string name, List<ZombieArt.BossPart> parts, float size, GameObject guard = null, float guardDrop = 0f, bool isPair = false)
    {
        Transform visual = body.transform.Find("Visual");
        for (int i = visual.childCount - 1; i >= 0; i--) if (visual.GetChild(i).gameObject != guard) UnityEngine.Object.DestroyImmediate(visual.GetChild(i).gameObject);
        var figure = new GameObject("Figure") { layer = body.layer };
        figure.transform.SetParent(visual, false);
        figure.transform.SetAsFirstSibling();

        Material material = CombatArt.Load("Boss");
        Matrix4x4 place = Matrix4x4.TRS(Vector3.down * root.transform.localPosition.y, Quaternion.Euler(0f, 180f, 0f), Vector3.one * size);
        var joints = new Dictionary<string, Transform>();
        var pivots = new Dictionary<string, Vector3>();
        var renderers = new List<Renderer>();
        var moving = new List<BossPose.Part>();
        int stances = Enum.GetValues(typeof(BossStance)).Length, triangles = 0;
        foreach (ZombieArt.BossPart part in parts)
        {
            var joint = new GameObject(part.name) { layer = body.layer };
            // The head is built around its own middle, everything else where it belongs in the body.
            bool isLoose = part.size != 1f;
            Vector3 pivot = place.MultiplyPoint3x4(part.pivot);
            Matrix4x4 toJoint = isLoose ? Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0f, 180f, 0f), Vector3.one * (size * part.size)) : Matrix4x4.Translate(-pivot) * place;
            joint.transform.SetParent(part.parent == null ? figure.transform : joints[part.parent], false);
            joint.transform.localPosition = part.parent == null ? pivot : pivot - pivots[part.parent];
            joint.AddComponent<MeshFilter>().sharedMesh = SectorArt.Save(log, FIGURES, $"{name}_{part.name}", part.kit, toJoint, part.poses == null, false);
            triangles += part.kit.TriangleCount;
            var view = joint.AddComponent<MeshRenderer>();
            view.sharedMaterial = material;
            renderers.Add(view);
            joints[part.name] = joint.transform;
            pivots[part.name] = pivot;
            if (part.poses == null) continue;
            var poses = new BossPose.Pose[stances];
            for (int i = 0; i < stances; i++) poses[i] = part.poses[i < part.poses.Length ? i : 0];
            moving.Add(new BossPose.Part { joint = joint.transform, poses = poses, swing = part.swing, phase = part.phase, rest = joint.transform.localPosition });
        }
        log.AppendLine($"== {name}: {triangles} triangles");

        var saved = new SerializedObject(body.GetComponent<HitFlash>());
        saved.FindProperty("targetRenderer").objectReferenceValue = renderers[0];
        SerializedProperty extras = saved.FindProperty("extraRenderers");
        extras.arraySize = renderers.Count - 1;
        for (int i = 1; i < renderers.Count; i++) extras.GetArrayElementAtIndex(i - 1).objectReferenceValue = renderers[i];
        saved.ApplyModifiedPropertiesWithoutUndo();

        var strike = root.GetComponentInChildren<LaneStrike>(true);
        if (strike != null) foreach (string strip in new[] { "Warning", "Fill" })
        {
            var view = strike.transform.Find(strip).GetComponent<MeshRenderer>();
            view.sharedMaterial = CombatArt.Load(strip == "Fill" ? "Warning_Fill" : "Warning_Lane");
            Quiet(view);
        }

        if (!body.TryGetComponent(out BossPose pose)) pose = body.AddComponent<BossPose>();
        pose.parts = moving.ToArray();
        saved = new SerializedObject(pose);
        saved.FindProperty("boss").objectReferenceValue = root.GetComponent<BossController>();
        saved.FindProperty("strike").objectReferenceValue = strike;
        saved.FindProperty("hazard").objectReferenceValue = root.GetComponent<HazardAttack>();
        saved.FindProperty("guard").objectReferenceValue = guard;
        saved.FindProperty("guardDrop").floatValue = guardDrop;
        saved.FindProperty("isPair").boolValue = isPair;
        saved.FindProperty("stride").floatValue = material.GetFloat("_StepLength") * parts[0].kit.Pace;
        saved.ApplyModifiedPropertiesWithoutUndo();
        pose.Show(BossStance.Walk);
    }
}