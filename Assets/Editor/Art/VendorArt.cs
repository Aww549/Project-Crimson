using UnityEngine;
using static SurvivorArt;

/// <summary>
/// The people who run the buildings of Sanctuary. They work, so nobody carries a gun ready to fire. Their clothes and tools
/// get better with the Rank. Facing +Z, with both hands on a bench about 1.08 meters high.
/// </summary>
public static class VendorArt
{
    private static readonly Color LEATHER = new Color(0.47f, 0.3f, 0.18f), SHIRT = new Color(0.36f, 0.5f, 0.53f), WORN_SHIRT = new Color(0.5f, 0.44f, 0.37f), TROUSERS = new Color(0.3f, 0.32f, 0.36f), CLOTH = new Color(0.72f, 0.62f, 0.45f), BRASS = new Color(0.85f, 0.65f, 0.3f);

    /// <summary>Gray, broad and patient, cleaning a rifle. A patched vest at first, and a proper leather apron at Rank 4.</summary>
    public static MeshKit Gunsmith(bool isStrong)
    {
        var kit = new MeshKit(isStrong ? 74 : 71);
        var who = new Person { skin = TAN, hair = GRAY_HAIR, cut = Hair.Short, headgear = isStrong ? Hat.Cap : Hat.Bandana, hat = isStrong ? LEATHER * 0.75f : new Color(0.62f, 0.3f, 0.18f), top = isStrong ? SHIRT : WORN_SHIRT, legs = TROUSERS, bulk = 1.14f };
        Legs(kit, who, false, default);
        Torso(kit, who);
        if (isStrong) Apron(kit);
        else
        {
            Vest(kit, who, new Color(0.34f, 0.3f, 0.25f), new Color(0.44f, 0.36f, 0.27f));
            // Patches that do not match.
            kit.Paint(CLOTH * 0.8f).Brick(new Vector3(0.12f, 1.36f, 0.222f), new Vector3(0.11f, 0.1f, 0.02f), 0.004f, new Vector3(8f, 0f, 9f));
            kit.Paint(new Color(0.42f, 0.5f, 0.5f)).Brick(new Vector3(-0.13f, 1.31f, 0.225f), new Vector3(0.1f, 0.12f, 0.02f), 0.004f, new Vector3(8f, 0f, -7f));
        }
        Head(kit, who);

        // A short beard, a mustache and gray brows.
        kit.At(new Vector3(0f, 0f, 0.07f));
        kit.Paint(GRAY_HAIR * 0.92f).Brick(new Vector3(0f, 1.515f, 0.085f), new Vector3(0.185f, 0.12f, 0.13f), 0.035f, new Vector3(10f, 0f, 0f), 1.05f);
        kit.Paint(GRAY_HAIR * 1.1f).Brick(new Vector3(0f, 1.562f, 0.142f), new Vector3(0.11f, 0.03f, 0.03f), 0.01f);
        for (int side = -1; side <= 1; side += 2) kit.Paint(GRAY_HAIR * 0.85f).Brick(new Vector3(side * 0.05f, 1.668f, 0.122f), new Vector3(0.056f, 0.016f, 0.02f), 0.004f, new Vector3(0f, 0f, side * -7f));
        if (isStrong)
        {
            // Magnifying glasses, pushed up over the cap.
            for (int side = -1; side <= 1; side += 2) kit.Paint(BRASS).Bone(new Vector3(side * 0.05f, 1.74f, 0.11f), new Vector3(side * 0.05f, 1.765f, 0.175f), 0.04f, 0.034f, 6);
        }

        Arm(kit, who, 1, new Vector3(0.36f, 1.13f, 0.16f), new Vector3(0.2f, 1.13f, 0.46f), 0.6f, who.skin);
        Arm(kit, who, -1, new Vector3(-0.36f, 1.13f, 0.18f), new Vector3(-0.2f, 1.13f, 0.47f), 0.6f, who.skin);
        kit.At(Vector3.zero).Paint(CLOTH).Brick(new Vector3(0.21f, 1.12f, 0.49f), new Vector3(0.16f, 0.05f, 0.13f), 0.02f, new Vector3(0f, 24f, 6f));

        // The rifle lies across the bench, its muzzle to the right of whoever stands in front.
        kit.At(new Vector3(0f, 1.1f, 0.48f), new Vector3(0f, 8f, 0f));
        kit.Paint(WOOD).Brick(new Vector3(0.46f, -0.01f, 0f), new Vector3(0.34f, 0.055f, 0.13f), 0.015f, new Vector3(0f, -7f, 0f));
        kit.Paint(GUN * 1.5f).Brick(new Vector3(0.14f, 0f, 0f), new Vector3(0.36f, 0.07f, 0.085f), 0.015f);
        kit.Paint(WOOD * 1.1f).Brick(new Vector3(-0.2f, 0f, 0f), new Vector3(0.36f, 0.055f, 0.08f), 0.015f);
        kit.Paint(GUN * 1.3f).Bone(new Vector3(0f, 0.01f, 0f), new Vector3(-0.72f, 0.01f, 0f), 0.026f, 0.022f, 5);
        kit.At(Vector3.zero);
        return kit;
    }

    private static void Apron(MeshKit kit)
    {
        kit.At(Vector3.zero).Limb(0f);
        kit.Paint(LEATHER).Brick(new Vector3(0f, 1.27f, 0.2f), new Vector3(0.34f, 0.36f, 0.035f), 0.012f, new Vector3(8f, 0f, 0f), 0.82f);
        kit.Paint(LEATHER * 0.94f).Brick(new Vector3(0f, 0.86f, 0.17f), new Vector3(0.46f, 0.5f, 0.035f), 0.012f, new Vector3(-3f, 0f, 0f), 0.9f);
        kit.Paint(LEATHER * 0.7f).Brick(new Vector3(0f, 1.08f, 0.02f), new Vector3(0.45f, 0.05f, 0.34f), 0.012f);
        for (int side = -1; side <= 1; side += 2) kit.Paint(LEATHER * 0.7f).Brick(new Vector3(side * 0.11f, 1.475f, 0.06f), new Vector3(0.045f, 0.04f, 0.28f), 0.008f, new Vector3(8f, side * -14f, 0f));
        // A chest pocket with a brush and two punches in it.
        kit.Paint(LEATHER * 1.2f).Brick(new Vector3(-0.06f, 1.28f, 0.228f), new Vector3(0.14f, 0.12f, 0.025f), 0.006f, new Vector3(8f, 0f, 0f));
        for (int i = 0; i < 3; i++) kit.Paint(i == 0 ? WOOD * 1.2f : BRASS * (0.8f + i * 0.1f)).Bone(new Vector3(-0.1f + i * 0.04f, 1.3f, 0.226f), new Vector3(-0.1f + i * 0.04f, 1.385f, 0.238f), 0.011f, 0.011f, 4);
    }
}
