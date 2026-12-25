using UnityEngine;
using static SurvivorArt;

/// <summary>
/// The people who run the buildings of Sanctuary. They work, so nobody carries a gun ready to fire. The same faces at every
/// Rank, and their clothes and tools get better: scraps, then mended, then matching, then the real thing. Facing +Z, with
/// both hands over a bench about 1.08 meters high. The arms are pieces of their own, with whatever is in the hand, so
/// CampVendor can put them to work.
/// </summary>
public static class VendorArt
{
    private static readonly Color LEATHER = new Color(0.47f, 0.3f, 0.18f), TROUSERS = new Color(0.3f, 0.32f, 0.36f), CLOTH = new Color(0.72f, 0.62f, 0.45f), BRASS = new Color(0.85f, 0.65f, 0.3f), STEEL = new Color(0.55f, 0.58f, 0.62f);
    private static readonly Color LINEN = new Color(0.9f, 0.88f, 0.82f), TEAL = new Color(0.2f, 0.52f, 0.52f), OCHRE = new Color(0.86f, 0.62f, 0.28f);

    /// <summary>All three pieces are in the space of the body.</summary>
    public class Vendor
    {
        public MeshKit body, right, left;
        /// <summary>Where the arms turn: x to both sides.</summary>
        public Vector3 shoulder;

        public Vendor(int seed)
        {
            body = new MeshKit(seed);
            right = new MeshKit(seed + 100);
            left = new MeshKit(seed + 200);
        }

        public MeshKit Side(int side) => side > 0 ? right : left;
    }

    // Gunsmith
    #region
    /// <summary>Gray, broad and patient, cleaning a rifle. A patched vest at first, and a proper leather apron from Rank 3 on.</summary>
    public static Vendor Gunsmith(int rank)
    {
        var made = new Vendor(70 + rank);
        MeshKit kit = made.body;
        bool hasApron = rank >= 3;
        Color[] shirts = { new Color(0.5f, 0.44f, 0.37f), new Color(0.56f, 0.47f, 0.36f), new Color(0.4f, 0.47f, 0.47f), new Color(0.36f, 0.5f, 0.53f) };
        var who = new Person { skin = TAN, hair = GRAY_HAIR, cut = Hair.Short, headgear = hasApron ? Hat.Cap : Hat.Bandana, hat = hasApron ? LEATHER * 0.75f : new Color(0.62f, 0.3f, 0.18f), top = shirts[rank - 1], legs = TROUSERS, bulk = 1.14f };
        Legs(kit, who, false, default);
        Torso(kit, who);
        if (hasApron) Apron(kit, LEATHER, rank == 4);
        else
        {
            Vest(kit, who, new Color(0.34f, 0.3f, 0.25f), new Color(0.44f, 0.36f, 0.27f));
            // Patches that do not match, until somebody had time to sew.
            if (rank == 1)
            {
                kit.Paint(CLOTH * 0.8f).Brick(new Vector3(0.12f, 1.36f, 0.222f), new Vector3(0.11f, 0.1f, 0.02f), 0.004f, new Vector3(8f, 0f, 9f));
                kit.Paint(new Color(0.42f, 0.5f, 0.5f)).Brick(new Vector3(-0.13f, 1.31f, 0.225f), new Vector3(0.1f, 0.12f, 0.02f), 0.004f, new Vector3(8f, 0f, -7f));
            }
        }
        Head(kit, who);

        // A short beard, a mustache and gray brows.
        kit.At(new Vector3(0f, 0f, 0.07f));
        kit.Paint(GRAY_HAIR * 0.92f).Brick(new Vector3(0f, 1.515f, 0.085f), new Vector3(0.185f, 0.12f, 0.13f), 0.035f, new Vector3(10f, 0f, 0f), 1.05f);
        kit.Paint(GRAY_HAIR * 1.1f).Brick(new Vector3(0f, 1.562f, 0.142f), new Vector3(0.11f, 0.03f, 0.03f), 0.01f);
        for (int side = -1; side <= 1; side += 2) kit.Paint(GRAY_HAIR * 0.85f).Brick(new Vector3(side * 0.05f, 1.668f, 0.122f), new Vector3(0.056f, 0.016f, 0.02f), 0.004f, new Vector3(0f, 0f, side * -7f));
        if (rank == 4)
        {
            // Magnifying glasses, pushed up over the cap.
            for (int side = -1; side <= 1; side += 2) kit.Paint(BRASS).Bone(new Vector3(side * 0.05f, 1.74f, 0.11f), new Vector3(side * 0.05f, 1.765f, 0.175f), 0.04f, 0.034f, 6);
        }

        Bench(made, who, 0.6f, who.skin);
        made.right.At(Vector3.zero).Paint(CLOTH).Brick(new Vector3(0.21f, 1.12f, 0.49f), new Vector3(0.16f, 0.05f, 0.13f), 0.02f, new Vector3(0f, 24f, 6f));
        // The rifle lies across the bench, its muzzle to the right of whoever stands in front.
        kit.At(new Vector3(0f, 1.1f, 0.48f), new Vector3(0f, 8f, 0f));
        kit.Paint(WOOD).Brick(new Vector3(0.46f, -0.01f, 0f), new Vector3(0.34f, 0.055f, 0.13f), 0.015f, new Vector3(0f, -7f, 0f));
        kit.Paint(GUN * 1.5f).Brick(new Vector3(0.14f, 0f, 0f), new Vector3(0.36f, 0.07f, 0.085f), 0.015f);
        kit.Paint(WOOD * 1.1f).Brick(new Vector3(-0.2f, 0f, 0f), new Vector3(0.36f, 0.055f, 0.08f), 0.015f);
        kit.Paint(GUN * 1.3f).Bone(new Vector3(0f, 0.01f, 0f), new Vector3(-0.72f, 0.01f, 0f), 0.026f, 0.022f, 5);
        made.shoulder = new Vector3(who.Shoulder, 1.4f, 0.03f);
        return made;
    }

    // Both hands on what lies in front.
    private static void Bench(Vendor made, Person who, float sleeve, Color gloves)
    {
        for (int side = -1; side <= 1; side += 2) Arm(made.Side(side), who, side, new Vector3(side * 0.31f * who.Wide, 1.13f, 0.17f), new Vector3(side * 0.2f, 1.13f, 0.465f), sleeve, gloves);
    }

    private static void Apron(MeshKit kit, Color color, bool hasTools)
    {
        kit.At(Vector3.zero).Limb(0f);
        kit.Paint(color).Brick(new Vector3(0f, 1.27f, 0.2f), new Vector3(0.34f, 0.36f, 0.035f), 0.012f, new Vector3(8f, 0f, 0f), 0.82f);
        kit.Paint(color * 0.94f).Brick(new Vector3(0f, 0.86f, 0.17f), new Vector3(0.46f, 0.5f, 0.035f), 0.012f, new Vector3(-3f, 0f, 0f), 0.9f);
        kit.Paint(color * 0.7f).Brick(new Vector3(0f, 1.08f, 0.02f), new Vector3(0.45f, 0.05f, 0.34f), 0.012f);
        for (int side = -1; side <= 1; side += 2) kit.Paint(color * 0.7f).Brick(new Vector3(side * 0.11f, 1.475f, 0.06f), new Vector3(0.045f, 0.04f, 0.28f), 0.008f, new Vector3(8f, side * -14f, 0f));
        // A chest pocket, later with a brush and two punches in it.
        kit.Paint(color * 1.2f).Brick(new Vector3(-0.06f, 1.28f, 0.228f), new Vector3(0.14f, 0.12f, 0.025f), 0.006f, new Vector3(8f, 0f, 0f));
        if (!hasTools) return;
        for (int i = 0; i < 3; i++) kit.Paint(i == 0 ? WOOD * 1.2f : BRASS * (0.8f + i * 0.1f)).Bone(new Vector3(-0.1f + i * 0.04f, 1.3f, 0.226f), new Vector3(-0.1f + i * 0.04f, 1.385f, 0.238f), 0.011f, 0.011f, 4);
    }
    #endregion

    // Nurse
    #region
    /// <summary>Calm, hair up, winding a bandage. Faded scrubs and a torn apron at first, a white coat at Rank 4.</summary>
    public static Vendor Nurse(int rank)
    {
        var made = new Vendor(80 + rank);
        MeshKit kit = made.body;
        Color[] scrubs = { new Color(0.42f, 0.55f, 0.52f), new Color(0.38f, 0.58f, 0.56f), new Color(0.27f, 0.58f, 0.57f), new Color(0.24f, 0.6f, 0.6f) };
        var who = new Person { isFemale = true, skin = BROWN, hair = BLACK_HAIR, cut = Hair.Bun, top = scrubs[rank - 1], legs = scrubs[rank - 1] * 0.85f, bulk = 0.98f };
        Legs(kit, who, false, default);
        Torso(kit, who, true, rank == 1 ? 0.12f : 0f);
        if (rank < 3)
        {
            // An apron made from a sheet, with a cross sewn on.
            Color sheet = LINEN * (rank == 1 ? 0.75f : 0.9f);
            kit.At(Vector3.zero).Paint(sheet).Brick(new Vector3(0f, 1.25f, 0.195f), new Vector3(0.28f, 0.36f, 0.03f), 0.01f, new Vector3(8f, 0f, 0f), 0.85f).Brick(new Vector3(0f, 0.86f, 0.175f), new Vector3(0.42f, 0.44f, 0.03f), 0.01f, new Vector3(-3f, 0f, 0f), 0.9f);
            kit.Paint(sheet * 0.8f).Brick(new Vector3(0f, 1.06f, 0.02f), new Vector3(0.42f, 0.045f, 0.33f), 0.01f);
            if (rank == 1) kit.Paint(CLOTH * 0.7f).Brick(new Vector3(0.1f, 0.8f, 0.193f), new Vector3(0.12f, 0.13f, 0.012f), 0.003f, new Vector3(-3f, 0f, 12f));
        }
        else if (rank == 4)
        {
            // The coat stands open over the scrubs, down to the knees.
            Color coat = LINEN * 1.05f;
            for (int side = -1; side <= 1; side += 2)
            {
                kit.At(Vector3.zero).Paint(coat).Brick(new Vector3(side * 0.135f, 1.27f, 0.07f), new Vector3(0.17f, 0.44f, 0.3f), 0.03f, new Vector3(8f, 0f, 0f), 1.08f);
                kit.Paint(coat * 0.95f).Brick(new Vector3(side * 0.15f, 0.82f, 0.02f), new Vector3(0.17f, 0.5f, 0.33f), 0.02f, new Vector3(0f, 0f, side * 3f), 0.9f);
                kit.Paint(coat * 0.82f).Brick(new Vector3(side * 0.07f, 1.4f, 0.215f), new Vector3(0.045f, 0.2f, 0.02f), 0.006f, new Vector3(8f, 0f, side * 14f));
            }
            who.top = coat;
        }
        Cross(kit, rank >= 3 ? new Vector3(0.11f, 1.33f, 0.232f) : new Vector3(0f, 1.29f, 0.222f), rank == 4 ? 0.07f : 0.1f);
        Head(kit, who);
        // A mask pulled down under the chin.
        kit.At(new Vector3(0f, 0f, 0.07f)).Paint(rank == 1 ? CLOTH : new Color(0.62f, 0.78f, 0.78f)).Brick(new Vector3(0f, 1.475f, 0.085f), new Vector3(0.15f, 0.07f, 0.09f), 0.02f, new Vector3(-12f, 0f, 0f), 1.1f);
        if (rank >= 3)
        {
            // A stethoscope around the neck.
            kit.At(Vector3.zero);
            for (int side = -1; side <= 1; side += 2) kit.Paint(GUN * 1.2f).Bone(new Vector3(side * 0.09f, 1.5f, 0.1f), new Vector3(side * 0.045f, 1.27f, 0.25f), 0.012f, 0.012f, 4);
            kit.Paint(STEEL).Bone(new Vector3(0.045f, 1.27f, 0.245f), new Vector3(0.045f, 1.235f, 0.26f), 0.03f, 0.03f, 6);
        }
        Bench(made, who, rank == 4 ? 1f : 0.55f, rank >= 3 ? new Color(0.62f, 0.78f, 0.78f) : who.skin);
        // The bandage: a roll in one hand, its end in the other.
        made.left.At(Vector3.zero).Paint(LINEN * 1.1f).Bone(new Vector3(-0.2f, 1.09f, 0.52f), new Vector3(-0.2f, 1.21f, 0.52f), 0.06f, 0.06f, 8);
        made.right.At(Vector3.zero).Paint(LINEN * 0.95f).Slab(new Vector3(0f, 1.15f, 0.53f), new Vector3(0.36f, 0.085f, 0.012f), new Vector3(0f, 0f, 2f));
        made.shoulder = new Vector3(who.Shoulder, 1.4f, 0.03f);
        return made;
    }

    private static void Cross(MeshKit kit, Vector3 at, float size)
    {
        kit.At(Vector3.zero).Paint(LINEN * 1.1f).Brick(at, new Vector3(size * 1.5f, size * 1.5f, 0.012f), 0.003f, new Vector3(8f, 0f, 0f));
        kit.Paint(TEAL).Brick(at + new Vector3(0f, 0f, 0.008f), new Vector3(size * 1.1f, size * 0.36f, 0.012f), 0f, new Vector3(8f, 0f, 0f)).Brick(at + new Vector3(0f, 0f, 0.009f), new Vector3(size * 0.36f, size * 1.1f, 0.012f), 0f, new Vector3(8f, 0f, 0f));
    }
    #endregion

    // Mechanic
    #region
    /// <summary>Red hair, rolled sleeves, a wrench in her hand. Overalls with one strap down at first, a welding mask later.</summary>
    public static Vendor Mechanic(int rank)
    {
        var made = new Vendor(90 + rank);
        MeshKit kit = made.body;
        Color overalls = rank == 1 ? new Color(0.3f, 0.36f, 0.45f) : rank == 2 ? new Color(0.3f, 0.39f, 0.52f) : new Color(0.27f, 0.4f, 0.57f);
        var who = new Person { isFemale = true, skin = FAIR, hair = RED_HAIR, cut = rank == 1 ? Hair.Tail : Hair.Bun, headgear = rank >= 3 ? Hat.None : Hat.Bandana, hat = OCHRE, top = rank == 1 ? new Color(0.62f, 0.58f, 0.5f) : OCHRE * 0.95f, legs = overalls, bulk = 1.02f };
        Legs(kit, who, rank >= 2, rank >= 3 ? STEEL : STRAP * 1.4f);
        Torso(kit, who);
        // The bib and its straps. One hangs down while there is nothing to mend it with.
        kit.At(Vector3.zero).Paint(overalls).Brick(new Vector3(0f, 1.23f, 0.19f), new Vector3(0.3f, 0.32f, 0.035f), 0.01f, new Vector3(8f, 0f, 0f), 0.85f).Brick(new Vector3(0f, 1.05f, 0.012f), new Vector3(0.4f, 0.17f, 0.31f), 0.02f);
        for (int side = rank == 1 ? 1 : -1; side <= 1; side += 2) kit.Paint(overalls * 0.85f).Brick(new Vector3(side * 0.11f, 1.475f, 0.05f), new Vector3(0.05f, 0.04f, 0.32f), 0.008f, new Vector3(8f, 0f, 0f)).Brick(new Vector3(side * 0.115f, 1.42f, 0.205f), new Vector3(0.05f, 0.13f, 0.02f), 0.006f, new Vector3(8f, 0f, 0f));
        if (rank == 1) kit.Paint(overalls * 0.85f).Brick(new Vector3(-0.14f, 1.2f, 0.215f), new Vector3(0.05f, 0.26f, 0.015f), 0.004f, new Vector3(8f, 0f, -14f));
        kit.Paint(overalls * 1.2f).Brick(new Vector3(0f, 1.25f, 0.215f), new Vector3(0.15f, 0.11f, 0.02f), 0.005f, new Vector3(8f, 0f, 0f));
        // Oil.
        kit.Paint(GUN).Brick(new Vector3(0.1f, 1.13f, 0.205f), new Vector3(0.08f, 0.05f, 0.012f), 0.002f, new Vector3(8f, 0f, 24f));
        if (rank >= 2) kit.Paint(STRAP * 1.2f).Brick(new Vector3(0.21f, 0.98f, 0.02f), new Vector3(0.09f, 0.17f, 0.17f), 0.02f).Paint(STEEL).Bone(new Vector3(0.21f, 1.04f, 0.03f), new Vector3(0.22f, 1.17f, 0.03f), 0.015f, 0.015f, 4);
        Head(kit, who);
        if (rank >= 3)
        {
            // The welding mask, tipped up over her hair.
            kit.At(new Vector3(0f, 1.745f, 0.09f), new Vector3(-62f, 0f, 0f)).Paint(rank == 4 ? OCHRE : GUN * 1.6f).Box(new Vector3(0f, 0.06f, 0.03f), new Vector3(0.24f, 0.27f, 0.1f), 0.04f, default, 0.9f);
            kit.Paint(GUN * 0.6f).Brick(new Vector3(0f, 0.09f, 0.085f), new Vector3(0.15f, 0.07f, 0.015f), 0.004f);
            kit.At(new Vector3(0f, 0f, 0.07f)).Paint(GUN).Lathe(new Vector3(0f, 1.69f, -0.005f), new Vector3(-10f, 0f, 0f), new Vector3(1f, 1f, 1.12f), 8, false, new Vector2(0.134f, 0f), new Vector2(0.134f, 0.03f));
        }
        Color hands = rank == 1 ? who.skin : LEATHER * 1.15f;
        Arm(made.right, who, 1, new Vector3(0.33f, 1.12f, 0.16f), new Vector3(0.21f, 1.2f, 0.45f), 0.55f, hands);
        Arm(made.left, who, -1, new Vector3(-0.31f, 1.13f, 0.17f), new Vector3(-0.17f, 1.14f, 0.47f), 0.55f, hands);
        // The wrench.
        made.right.At(new Vector3(0.2f, 1.21f, 0.47f), new Vector3(20f, 0f, 38f)).Paint(STEEL * 1.15f).Brick(new Vector3(0f, 0.08f, 0f), new Vector3(0.04f, 0.38f, 0.022f), 0.006f);
        for (int side = -1; side <= 1; side += 2) made.right.Paint(STEEL * 1.15f).Brick(new Vector3(side * 0.035f, 0.3f, 0f), new Vector3(0.035f, 0.1f, 0.028f), 0.006f, new Vector3(0f, 0f, side * -10f));
        made.shoulder = new Vector3(who.Shoulder, 1.4f, 0.03f);
        return made;
    }
    #endregion
}
