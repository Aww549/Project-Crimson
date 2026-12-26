using UnityEngine;
using static SurvivorArt;

/// <summary>
/// The Riflemen, who grow with Sanctuary: civilians in their own torn clothes, the same people patched up, a militia in
/// matching vests and shoulder pads but still bareheaded, and at Rank 4 the Sanctuary Guard, the only ones with helmets
/// and plates: dark steel they beat into shape themselves, over blue work clothes, with leather and a painted mark.
/// </summary>
public static class SoldierArt
{
    // Blue and ochre, stronger than any zombie's rags.
    private static readonly Color BLUE = new Color(0.4f, 0.66f, 0.98f), DEEP_BLUE = new Color(0.27f, 0.47f, 0.78f), TEAL = new Color(0.34f, 0.62f, 0.64f), OCHRE = new Color(0.9f, 0.62f, 0.28f), YELLOW = new Color(0.94f, 0.77f, 0.34f), CAMEL = new Color(0.82f, 0.58f, 0.36f);
    private static readonly Color CREAM = new Color(0.94f, 0.9f, 0.78f), SCAVENGED = new Color(0.66f, 0.56f, 0.4f), MILITIA = new Color(0.8f, 0.76f, 0.62f), PLATE = new Color(0.4f, 0.42f, 0.46f), LEATHER = new Color(0.46f, 0.3f, 0.19f);

    /// <summary>How many different people each Rank has.</summary>
    public static readonly int[] LOOKS = { 6, 5, 4, 4 };

    public static MeshKit Rifleman(int rank, int look)
    {
        var kit = new MeshKit(100 * rank + look);
        switch (rank)
        {
            case 1: Civilian(kit, look); break;
            case 2: Patched(kit, look); break;
            case 3: Militia(kit, look); break;
            default: Guard(kit, look); break;
        }
        return kit;
    }

    // The first five live on through Rank 2, so the player sees the same faces get better gear.
    private static Person Someone(int look)
    {
        switch (look)
        {
            case 0: return new Person { skin = FAIR, hair = BROWN_HAIR, cut = Hair.Short, headgear = Hat.Beanie, hat = OCHRE, top = BLUE, legs = KHAKI };
            case 1: return new Person { isFemale = true, skin = TAN, hair = BLACK_HAIR, cut = Hair.Tail, top = OCHRE, legs = DENIM };
            case 2: return new Person { skin = BROWN, hair = BLACK_HAIR, headgear = Hat.Hood, hat = YELLOW, top = YELLOW, legs = DENIM * 0.85f };
            case 3: return new Person { isFemale = true, skin = BROWN, hair = BLACK_HAIR, cut = Hair.Bun, headgear = Hat.Bandana, hat = CREAM, top = TEAL, legs = DENIM };
            case 4: return new Person { skin = TAN, hair = GRAY_HAIR, cut = Hair.Short, headgear = Hat.Cap, hat = DEEP_BLUE, top = CREAM, legs = DEEP_BLUE * 0.9f };
            default: return new Person { isFemale = true, skin = FAIR, hair = RED_HAIR, cut = Hair.Long, top = CAMEL, legs = KHAKI * 0.9f };
        }
    }

    private static void Civilian(MeshKit kit, int look)
    {
        Person who = Someone(look);
        Legs(kit, who, false, default);
        Torso(kit, who, look != 4, look == 4 ? 0f : look == 5 ? 0.36f : 0.2f);
        // Patched and frayed, but never the zombies' bare skin.
        int worn = look % 2 == 0 ? 1 : -1;
        kit.Limb(worn, 0.92f, 0f).Paint(who.legs * 1.35f).Brick(new Vector3(worn * 0.12f, 0.68f, -0.07f), new Vector3(0.11f, 0.13f, 0.05f), 0.005f, new Vector3(6f, 0f, 12f));
        kit.Limb(-worn, 0.92f, 0f).Paint(who.legs * 0.8f).Tatters(new Vector3(-worn * 0.128f, 0.36f, 0.01f), 0.088f, 0.088f, 0.15f, 6, 1.2f);
        kit.Limb(0f);
        if (look == 3) Skirt(kit, TEAL);
        if (look == 4) Vest(kit, who, OCHRE, STRAP); // A road worker's.
        // The hoodie's hood hangs down his back.
        if (look == 0) kit.Paint(BLUE * 0.85f).Brick(new Vector3(0f, 1.47f, -0.1f), new Vector3(0.27f, 0.1f, 0.16f), 0.04f);
        // A checked shirt: two dark lines down the back and one across.
        if (look == 1) kit.Paint(OCHRE * 0.62f).Brick(new Vector3(-0.09f, 1.27f, -0.115f), new Vector3(0.045f, 0.4f, 0.02f), 0f, new Vector3(8f, 0f, 0f)).Brick(new Vector3(0.09f, 1.27f, -0.115f), new Vector3(0.045f, 0.4f, 0.02f), 0f, new Vector3(8f, 0f, 0f)).Brick(new Vector3(0f, 1.3f, -0.12f), new Vector3(0.38f, 0.045f, 0.02f), 0f, new Vector3(8f, 0f, 0f));
        Head(kit, who);
        Pack[] packs = { Pack.School, Pack.Satchel, Pack.Duffel, Pack.School, Pack.Roll, Pack.Roll };
        Color[] colors = { new Color(0.78f, 0.36f, 0.25f), WOOD * 1.2f, DEEP_BLUE, CAMEL, STRAP * 1.4f, STRAP * 1.5f };
        Carry(kit, packs[look], colors[look], look == 4 ? BLUE * 0.85f : TEAL * 0.9f);
        Arms(kit, who, look == 1 || look == 4 ? 0.6f : look == 3 ? 0f : 1f, who.skin);
        Hold(kit, look % 2 == 0 ? Gun.Shotgun : Gun.Hunting);
    }

    private static void Patched(MeshKit kit, int look)
    {
        Person who = Someone(look);
        Legs(kit, who, true, SCAVENGED * 0.75f);
        Torso(kit, who, look != 4);
        Vest(kit, who, look % 2 == 0 ? SCAVENGED : SCAVENGED * 0.8f, STRAP * 1.3f);
        Head(kit, who);
        Pack[] packs = { Pack.Frame, Pack.Roll, Pack.Duffel, Pack.Frame, Pack.School };
        Color[] colors = { CANVAS, WOOD * 1.2f, DEEP_BLUE, CAMEL, CANVAS * 0.8f };
        Color[] rolls = { BLUE * 0.8f, OCHRE * 0.85f, BLUE, TEAL, BLUE };
        Carry(kit, packs[look], colors[look], rolls[look]);
        Arms(kit, who, look == 1 || look == 4 || look == 3 ? 0.6f : 1f, STRAP * 1.3f);
        // One shoulder each: whatever could be found.
        int side = look % 2 == 0 ? 1 : -1;
        kit.At(Vector3.zero).Paint(SCAVENGED * 1.1f).Brick(new Vector3(side * (who.Shoulder + 0.03f), 1.445f, 0.03f), new Vector3(0.16f, 0.09f, 0.21f), 0.03f, new Vector3(0f, 0f, side * -24f), 0.8f, 0.85f);
        Hold(kit, look == 2 ? Gun.Shotgun : look == 0 || look == 4 ? Gun.Carbine : Gun.Hunting);
    }

    private static void Militia(MeshKit kit, int look)
    {
        Person[] people =
        {
            new Person { skin = FAIR, hair = BROWN_HAIR, cut = Hair.Short, headgear = Hat.Cap, hat = DEEP_BLUE },
            new Person { isFemale = true, skin = BROWN, hair = BLACK_HAIR, cut = Hair.Bun },
            new Person { skin = TAN, hair = BLACK_HAIR, cut = Hair.Short, headgear = Hat.Bandana, hat = OCHRE },
            new Person { isFemale = true, skin = FAIR, hair = BLOND_HAIR, cut = Hair.Braid, headgear = Hat.Cap, hat = DEEP_BLUE }
        };
        Person who = people[look];
        who.top = look % 2 == 0 ? BLUE : BLUE * 0.92f;
        who.legs = new Color(0.34f, 0.4f, 0.5f);
        Legs(kit, who, true, MILITIA * 0.8f);
        Torso(kit, who);
        Vest(kit, who, MILITIA, MILITIA * 0.78f);
        Head(kit, who, look == 2 ? OCHRE * 0.9f : default);
        Carry(kit, look == 1 || look == 2 ? Pack.Frame : Pack.School, CANVAS, DEEP_BLUE);
        Arms(kit, who, look == 2 ? 0.6f : 1f, STRAP * 1.2f);
        Shoulders(kit, who, MILITIA, 1f);
        Hold(kit, Gun.Rifle);
    }

    // The only ones with helmets and plates, in one uniform. Two kinds of helmet and pack tell them apart.
    private static void Guard(MeshKit kit, int look)
    {
        var who = new Person
        {
            isFemale = look % 2 == 1, skin = look == 0 || look == 3 ? TAN : look == 1 ? FAIR : BROWN, hair = look == 1 ? BLOND_HAIR : BLACK_HAIR,
            cut = look == 1 ? Hair.Tail : look == 3 ? Hair.Braid : Hair.None, headgear = look == 0 || look == 3 ? Hat.Visor : Hat.Helmet, hat = PLATE * 1.05f, top = BLUE * 0.92f, legs = DEEP_BLUE * 0.7f, bulk = look % 2 == 0 ? 0.93f : 1f
        };
        Legs(kit, who, true, PLATE * 0.9f);
        for (int side = -1; side <= 1; side += 2) kit.Limb(side, 0.92f, 0f).Paint(PLATE * 0.85f).Brick(new Vector3(side * 0.13f, 0.32f, 0.045f), new Vector3(0.13f, 0.24f, 0.09f), 0.025f).Brick(new Vector3(side * 0.15f, 0.76f, 0.03f), new Vector3(0.11f, 0.22f, 0.19f), 0.025f);
        kit.Limb(0f);
        Torso(kit, who);
        Vest(kit, who, LEATHER, LEATHER * 0.72f);
        kit.At(Vector3.zero).Paint(PLATE * 0.95f).Brick(new Vector3(0f, 1.36f, 0.23f), new Vector3(0.3f, 0.19f, 0.06f), 0.02f, new Vector3(8f, 0f, 0f), 1.1f);
        kit.Paint(DEEP_BLUE).Lathe(new Vector3(0f, 1.46f, 0.03f), default, new Vector3(1f, 1f, 0.9f), 8, false, new Vector2(0.18f, 0f), new Vector2(0.15f, 0.075f));
        Head(kit, who, DEEP_BLUE * 0.8f);
        // A stripe of paint over the helmet, and scratches down to the bare metal.
        kit.At(new Vector3(0f, 0f, 0.07f)).Paint(CREAM * 0.94f).Brick(new Vector3(0.075f, 1.79f, -0.02f), new Vector3(0.045f, 0.03f, 0.22f), 0.008f, new Vector3(0f, 0f, -26f));
        kit.Paint(PLATE * 1.7f).Brick(new Vector3(-0.1f, 1.765f, -0.07f), new Vector3(0.012f, 0.02f, 0.1f), 0f, new Vector3(0f, 24f, 32f)).At(Vector3.zero);
        Carry(kit, look < 2 ? Pack.Hard : Pack.Frame, look < 2 ? LEATHER * 1.12f : CANVAS * 0.95f, DEEP_BLUE);
        Mark(kit, look < 2 ? new Vector3(0f, 1.3f, -0.392f) : new Vector3(0f, 1.18f, -0.42f), CREAM);
        Arms(kit, who, 1f, LEATHER * 0.8f);
        Shoulders(kit, who, PLATE, 1.15f, BLUE);
        Hold(kit, Gun.Rifle);
    }
}
