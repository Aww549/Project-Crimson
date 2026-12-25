using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using static SurvivorArt;

/// <summary>
/// The faces of everybody who can become a Specialist: one person for each name in the game. A head is a piece of its own that
/// goes on any body, in three versions: bare, under a hard hat or helmet, and inside a hood. In the space of a standing
/// body, like everything in SurvivorArt.
/// </summary>
public static class PeopleArt
{
    private enum Cut { Bald, Buzz, Short, Swept, Curls, Afro, Locs, Mohawk, Knot, Long, Lob, Tail, HighTail, Bun, Braid, TwoBraids, Pixie, LongCurls, TwoBuns, Bob, SideBraid }
    private enum Beard { None, Stubble, Full, Goatee, Mustache, Long }

    private struct Look
    {
        public string name;
        public bool isFemale;
        public int skin;
        public Color hair;
        public Cut cut;
        public Beard beard;
        public string extras; // Any of: freckles, scar, earring, brows.
    }

    /// <summary>From fair to deep. The skin of a look is its place in this list.</summary>
    public static readonly Color[] SKINS = { new Color(0.95f, 0.72f, 0.58f), new Color(0.88f, 0.63f, 0.46f), new Color(0.74f, 0.5f, 0.34f), new Color(0.55f, 0.35f, 0.24f), new Color(0.42f, 0.27f, 0.195f) };

    private static readonly Color BLACK = new Color(0.12f, 0.1f, 0.11f), DARK_BROWN = new Color(0.24f, 0.15f, 0.1f), BROWN_H = new Color(0.4f, 0.25f, 0.15f), RED = new Color(0.72f, 0.28f, 0.1f), GINGER = new Color(0.82f, 0.42f, 0.16f), BLOND = new Color(0.88f, 0.68f, 0.36f), SAND = new Color(0.7f, 0.52f, 0.31f), GRAY = new Color(0.6f, 0.59f, 0.58f), WHITE = new Color(0.84f, 0.83f, 0.8f);

    private static readonly Look[] LOOKS =
    {
        Man("Amos", 4, GRAY, Cut.Short, Beard.Full), Man("Boone", 0, BROWN_H, Cut.Long, Beard.Full), Man("Carver", 1, DARK_BROWN, Cut.Bald, Beard.Goatee, "brows"),
        Man("Diego", 2, BLACK, Cut.Swept, Beard.Mustache), Man("Elias", 0, BLOND, Cut.Short, Beard.Stubble), Man("Finch", 0, GINGER, Cut.Curls, Beard.None, "freckles"),
        Man("Grady", 1, WHITE, Cut.Buzz, Beard.Mustache, "brows"), Man("Hollis", 3, BLACK, Cut.Short, Beard.Goatee), Man("Idris", 4, BLACK, Cut.Locs, Beard.Full),
        Man("Jonah", 1, BROWN_H, Cut.Knot, Beard.Full), Man("Kessler", 0, SAND, Cut.Buzz, Beard.None, "scar"), Man("Leon", 3, BLACK, Cut.Afro, Beard.None),
        Man("Mercer", 1, GRAY, Cut.Swept, Beard.Stubble), Man("Niko", 2, DARK_BROWN, Cut.Curls, Beard.Stubble), Man("Omar", 2, BLACK, Cut.Short, Beard.Full, "brows"),
        Man("Price", 4, BLACK, Cut.Bald, Beard.None, "earring"), Man("Reyes", 2, BLACK, Cut.Mohawk, Beard.None), Man("Silas", 0, BLOND, Cut.Long, Beard.Long),
        Man("Tomas", 1, BROWN_H, Cut.Swept, Beard.None), Man("Ulrich", 0, RED, Cut.Bald, Beard.Long, "brows"), Man("Vance", 3, BLACK, Cut.Buzz, Beard.Stubble, "scar"), Man("Yusuf", 2, GRAY, Cut.Short, Beard.Long),

        Woman("Alma", 2, GRAY, Cut.Bun), Woman("Briar", 0, GINGER, Cut.Pixie, "freckles"), Woman("Carmen", 2, BLACK, Cut.LongCurls, "earring"), Woman("Dasha", 0, BLOND, Cut.Braid),
        Woman("Esme", 4, BLACK, Cut.Afro, "earring"), Woman("Freya", 0, BLOND, Cut.TwoBraids), Woman("Greta", 1, WHITE, Cut.Lob), Woman("Hana", 1, BLACK, Cut.Bob),
        Woman("Imani", 4, BLACK, Cut.TwoBuns, "earring"), Woman("June", 1, BROWN_H, Cut.Tail, "freckles"), Woman("Keiko", 1, BLACK, Cut.HighTail), Woman("Lena", 0, SAND, Cut.Bun),
        Woman("Maeve", 0, RED, Cut.LongCurls, "freckles"), Woman("Nadia", 2, DARK_BROWN, Cut.SideBraid), Woman("Odessa", 3, BLACK, Cut.Pixie, "earring"), Woman("Petra", 1, RED, Cut.Lob),
        Woman("Quinn", 0, BLACK, Cut.Pixie, "scar"), Woman("Rosa", 2, BROWN_H, Cut.LongCurls), Woman("Sadie", 0, BLOND, Cut.HighTail, "freckles"), Woman("Tamsin", 1, BROWN_H, Cut.SideBraid),
        Woman("Wren", 3, DARK_BROWN, Cut.TwoBraids), Woman("Zoya", 0, DARK_BROWN, Cut.Long)
    };

    private static Look Man(string name, int skin, Color hair, Cut cut, Beard beard, string extras = "") => new Look { name = name, skin = skin, hair = hair, cut = cut, beard = beard, extras = extras };

    private static Look Woman(string name, int skin, Color hair, Cut cut, string extras = "") => new Look { name = name, isFemale = true, skin = skin, hair = hair, cut = cut, extras = extras };

    public static IEnumerable<string> Names => LOOKS.Select(look => look.name);

    public static bool IsFemale(string name) => LOOKS.First(look => look.name == name).isFemale;

    public static Color Skin(string name) => SKINS[LOOKS.First(look => look.name == name).skin];

    // Heads
    #region
    /// <summary>Everybody's head in all versions, the skins as materials, and the list the game reads.</summary>
    public static string Generate()
    {
        const string FOLDER = "Assets/Resources/People/", LIST = "Assets/Resources/SpecialistLooks.asset";
        Directory.CreateDirectory(FOLDER);
        AssetDatabase.Refresh();
        var log = new StringBuilder();
        foreach (Look look in LOOKS)
        {
            foreach (HeadFit fit in Enum.GetValues(typeof(HeadFit))) SectorArt.Save(log, FOLDER, $"{look.name}_{fit}", Head(look.name, fit), Matrix4x4.identity, false, false);
        }

        var list = AssetDatabase.LoadAssetAtPath<SpecialistLooks>(LIST);
        if (list == null)
        {
            list = ScriptableObject.CreateInstance<SpecialistLooks>();
            AssetDatabase.CreateAsset(list, LIST);
        }
        list.people = LOOKS.Select(look => new SpecialistLooks.Person { name = look.name, isFemale = look.isFemale, skin = look.skin }).ToArray();
        list.roadSkins = Skins("Squad", "Specialist_Skin");
        list.campSkins = Skins("CampFigure", "CampFigure_Skin");
        list.roadHead = CombatArt.Load("Squad");
        list.campHead = CombatArt.Load("CampFigure");
        list.builds = ((SpecialistClass[])Enum.GetValues(typeof(SpecialistClass))).Select(ModelArt.SpecialistBuild).ToArray();
        EditorUtility.SetDirty(list);
        AssetDatabase.SaveAssets();
        return $"{LOOKS.Length} people, {log.ToString().Split('\n').Length - 1} heads";
    }

    private static Material[] Skins(string source, string name)
    {
        var skins = new Material[SKINS.Length];
        for (int i = 0; i < skins.Length; i++)
        {
            skins[i] = CombatArt.Make(name + i, CombatArt.STYLIZED);
            skins[i].CopyPropertiesFromMaterial(CombatArt.Load(source));
            skins[i].SetColor("_SkinColor", SKINS[i]);
        }
        return skins;
    }

    /// <summary>
    /// Somebody who recovers: on their back with their head toward -Z, a bandaged arm on top of the blanket. Without a head,
    /// which is laid on the pillow.
    /// </summary>
    public static MeshKit Patient(bool isFemale)
    {
        var kit = new MeshKit(isFemale ? 581 : 580);
        Color gown = new Color(0.8f, 0.8f, 0.74f), linen = new Color(0.92f, 0.9f, 0.85f);
        var who = new Person { isFemale = isFemale, hasTintedSkin = true, top = gown, legs = gown };
        Torso(kit, who);
        for (int side = -1; side <= 1; side += 2) Arm(kit, who, side, new Vector3(side * 0.3f, 1.12f, 0.1f), side > 0 ? new Vector3(0.1f, 1.05f, 0.22f) : new Vector3(-0.31f, 0.9f, 0.13f), 0.2f, Color.white);
        kit.Paint(linen).Bone(new Vector3(-0.285f, 1.25f, 0.075f), new Vector3(-0.305f, 1.06f, 0.11f), 0.085f, 0.078f, 6);
        kit.Paint(linen * 0.92f).Brick(new Vector3(0f, 1.3f, 0.18f), new Vector3(0.3f, 0.1f, 0.03f), 0.01f, new Vector3(8f, 0f, 24f));
        kit.Lie();
        // The blanket, over the knees and the feet.
        Color wool = new Color(0.3f, 0.45f, 0.46f);
        kit.At(Vector3.zero).Paint(wool).Box(new Vector3(0f, 0.13f, 0.24f), new Vector3(0.66f, 0.27f, 0.72f), 0.08f, default, 0.82f).Box(new Vector3(0f, 0.12f, 0.74f), new Vector3(0.6f, 0.24f, 0.5f), 0.08f, new Vector3(-4f, 0f, 0f), 0.78f);
        kit.Paint(linen).Brick(new Vector3(0f, 0.245f, -0.09f), new Vector3(0.6f, 0.06f, 0.17f), 0.02f);
        return kit;
    }

    public static MeshKit Head(string name, HeadFit fit)
    {
        int index = Array.FindIndex(LOOKS, candidate => candidate.name == name);
        Look look = LOOKS[index];
        var kit = new MeshKit(500 + index) { Heights = new Vector2(0f, 1.85f), ShadeReach = 0.12f };
        Face(kit, look);
        HairOf(kit, look);
        BeardOf(kit, look);
        kit.At(Vector3.zero);
        // What a hat covers goes, or it would poke through. A hood leaves only what is in front of the ears.
        if (fit == HeadFit.Hat) kit.Keep(point => point.y < 1.675f || new Vector2(point.x, point.z - 0.07f).magnitude < 0.115f && point.y < 1.76f);
        if (fit == HeadFit.Hood) kit.Keep(point => point.z > 0.075f && point.y < 1.74f || point.y < 1.56f && Mathf.Abs(point.x) < 0.09f);
        return kit;
    }

    // Eyes, nose, mouth, brows and ears. The mouth is what tells most, so it stays small.
    private static void Face(MeshKit kit, Look look)
    {
        Color skin = SKINS[look.skin], shade = skin * 0.86f, brow = look.isFemale ? Color.Lerp(look.hair, skin, 0.25f) : look.hair * 0.85f;
        float jaw = look.isFemale ? 1.2f : 1.08f;
        kit.At(new Vector3(0f, 0f, 0.07f)).Limb(0f);
        kit.Paint(skin * 0.9f).Bone(new Vector3(0f, 1.42f, -0.01f), new Vector3(0f, 1.54f, 0f), look.isFemale ? 0.066f : 0.078f, look.isFemale ? 0.06f : 0.072f, 6);
        kit.Paint(skin).Brick(new Vector3(0f, 1.6f, 0.02f), new Vector3(look.isFemale ? 0.165f : 0.18f, 0.25f, 0.2f), 0.05f, default, jaw);
        kit.Paint(shade).Brick(new Vector3(0f, 1.598f, 0.128f), new Vector3(look.isFemale ? 0.028f : 0.038f, 0.056f, look.isFemale ? 0.032f : 0.044f), 0.01f);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(BLACK_HAIR * 0.8f).Brick(new Vector3(side * 0.046f, 1.632f, 0.119f), new Vector3(0.034f, look.isFemale ? 0.032f : 0.026f, 0.012f), 0.002f);
            bool isStrong = look.extras.Contains("brows");
            kit.Paint(brow).Brick(new Vector3(side * 0.047f, 1.678f, 0.121f), new Vector3(look.isFemale ? 0.042f : 0.05f, isStrong ? 0.022f : look.isFemale ? 0.009f : 0.014f, 0.014f), 0.002f, new Vector3(0f, 0f, side * (look.isFemale ? -9f : -4f)));
            kit.Paint(shade).Brick(new Vector3(side * 0.1f, 1.61f, 0.005f), new Vector3(0.022f, 0.062f, 0.042f), 0.008f);
        }
        kit.Paint(look.isFemale ? new Color(skin.r * 0.86f, skin.g * 0.62f, skin.b * 0.62f) : skin * 0.68f).Brick(new Vector3(0f, 1.538f, 0.121f), new Vector3(look.isFemale ? 0.052f : 0.062f, look.isFemale ? 0.017f : 0.01f, 0.01f), 0.002f);

        if (look.extras.Contains("freckles"))
        {
            for (int i = 0; i < 6; i++) kit.Paint(skin * 0.74f).Brick(new Vector3((i % 2 * 2 - 1) * (0.032f + i / 2 * 0.019f), 1.592f + i % 3 * 0.01f, 0.1215f), Vector3.one * 0.008f, 0f);
        }
        if (look.extras.Contains("scar")) kit.Paint(Color.Lerp(skin, new Color(0.75f, 0.35f, 0.32f), 0.45f)).Brick(new Vector3(0.058f, 1.625f, 0.122f), new Vector3(0.009f, 0.105f, 0.01f), 0f, new Vector3(0f, 0f, 16f));
        if (look.extras.Contains("earring")) for (int side = -1; side <= 1; side += 2) kit.Paint(GOLD).Brick(new Vector3(side * 0.112f, 1.567f, 0.01f), new Vector3(0.016f, 0.026f, 0.016f), 0.003f);
    }

    // The skull cap leans back, so the face stays free.
    private static void Cap(MeshKit kit, Color hair, float thick, bool hasBack = true, float nape = 1.48f)
    {
        kit.Paint(hair).Lathe(new Vector3(0f, 1.665f, -0.012f), new Vector3(-26f, 0f, 0f), new Vector3(1f, 1f, 1.1f), 8, true,
            new Vector2(0.108f + thick, -0.04f), new Vector2(0.115f + thick, 0.03f), new Vector2(0.095f + thick * 0.9f, 0.08f + thick), new Vector2(0.045f, 0.11f + thick * 1.3f));
        if (hasBack) kit.Paint(hair * 0.93f).Brick(new Vector3(0f, (1.67f + nape) * 0.5f, -0.085f), new Vector3(0.205f, 1.67f - nape, 0.09f), 0.03f, new Vector3(-6f, 0f, 0f), 1.05f);
    }

    private static void Fringe(MeshKit kit, Color hair, float side) => kit.Paint(hair * 1.06f).Brick(new Vector3(side * 0.03f, 1.738f, 0.092f), new Vector3(0.17f, 0.04f, 0.06f), 0.015f, new Vector3(-22f, side * 12f, side * -10f), 0.85f);

    private static void Rope(MeshKit kit, Color hair, Vector3 from, Vector3 step, int links, float wide)
    {
        for (int i = 0; i < links; i++) kit.Paint(hair * (i % 2 == 0 ? 1.08f : 0.76f)).Brick(from + step * i, new Vector3(wide * (1f - i * 0.06f), step.magnitude * 1.12f, wide * 0.85f), 0.022f, new Vector3(0f, 0f, i % 2 * 10f - 5f));
        kit.Paint(STRAP).Brick(from + step * (links - 0.35f), new Vector3(wide * 0.6f, 0.03f, wide * 0.6f), 0.006f);
    }

    private static void Ball(MeshKit kit, Color color, Vector3 at, float size) => kit.Paint(color).Lathe(at, Vector3.zero, Vector3.one * size, 7, true, new Vector2(0.45f, -0.75f), new Vector2(0.95f, -0.3f), new Vector2(0.95f, 0.3f), new Vector2(0.45f, 0.75f), new Vector2(0.05f, 0.9f));

    private static void HairOf(MeshKit kit, Look look)
    {
        Color hair = look.hair;
        switch (look.cut)
        {
            case Cut.Bald: return;
            case Cut.Buzz: Cap(kit, Color.Lerp(hair, SKINS[look.skin], 0.28f), 0.002f, false); return;
            case Cut.Short:
                Cap(kit, hair, 0.012f, true, 1.55f);
                kit.Paint(hair * 1.05f).Brick(new Vector3(0f, 1.748f, 0.03f), new Vector3(0.19f, 0.05f, 0.19f), 0.02f, new Vector3(-9f, 0f, 0f), 0.85f, 0.85f);
                return;
            case Cut.Swept:
                Cap(kit, hair * 0.92f, 0.008f, true, 1.56f);
                kit.Paint(hair * 1.05f).Brick(new Vector3(0.02f, 1.755f, 0.02f), new Vector3(0.2f, 0.07f, 0.24f), 0.03f, new Vector3(-7f, 8f, -7f), 0.72f, 0.8f);
                kit.Paint(hair * 1.12f).Brick(new Vector3(0.03f, 1.75f, 0.125f), new Vector3(0.17f, 0.055f, 0.06f), 0.018f, new Vector3(-24f, 10f, -9f), 0.8f);
                return;
            case Cut.Curls:
                Cap(kit, hair * 0.9f, 0.01f, true, 1.55f);
                for (int i = 0; i < 13; i++)
                {
                    float angle = i * 137.5f * Mathf.Deg2Rad, reach = 0.035f + 0.026f * Mathf.Sqrt(i) * 1.05f;
                    Ball(kit, kit.Vary(hair, 0.12f), new Vector3(Mathf.Cos(angle) * reach, 1.77f - reach * reach * 4.4f, -0.005f + Mathf.Sin(angle) * reach * 1.08f), kit.Range(0.038f, 0.05f));
                }
                return;
            case Cut.Afro:
                kit.Paint(hair).Lathe(new Vector3(0f, 1.69f, -0.062f), new Vector3(-24f, 0f, 0f), new Vector3(1f, 1f, 0.96f), 9, true, new Vector2(0.1f, -0.13f), new Vector2(0.16f, -0.06f), new Vector2(0.183f, 0.03f), new Vector2(0.15f, 0.12f), new Vector2(0.07f, 0.165f), new Vector2(0.01f, 0.175f));
                return;
            case Cut.Locs:
                Cap(kit, hair, 0.012f);
                for (int i = 0; i < 9; i++)
                {
                    float angle = Mathf.Lerp(-112f, 112f, i / 8f);
                    Vector3 way = Quaternion.Euler(0f, 180f + angle, 0f) * Vector3.forward, root = new Vector3(0f, 1.66f, -0.01f) + way * 0.115f;
                    kit.Paint(kit.Vary(hair * 1.5f, 0.2f)).Bone(root, root + way * 0.03f + Vector3.down * kit.Range(0.17f, 0.23f), 0.023f, 0.017f, 5);
                }
                return;
            case Cut.Mohawk:
                Cap(kit, Color.Lerp(hair, SKINS[look.skin], 0.4f), 0.001f, false);
                for (int i = 0; i < 6; i++) kit.Paint(hair * (i % 2 == 0 ? 1.25f : 1.05f)).Brick(new Vector3(0f, 1.785f - Mathf.Abs(i - 1.8f) * 0.012f, 0.095f - i * 0.042f), new Vector3(0.05f, 0.085f, 0.05f), 0.014f, new Vector3(-16f + i * -7f, 0f, 0f), 0.6f, 0.8f);
                return;
            case Cut.Knot:
                Cap(kit, hair, 0.008f);
                Ball(kit, hair * 0.92f, new Vector3(0f, 1.77f, -0.105f), 0.055f);
                return;
            case Cut.Long:
                Cap(kit, hair, 0.012f);
                kit.Paint(hair).Box(new Vector3(0f, 1.49f, -0.11f), new Vector3(0.25f, 0.34f, 0.11f), 0.04f, new Vector3(6f, 0f, 0f), 0.88f);
                for (int side = -1; side <= 1; side += 2) kit.Paint(hair * 0.94f).Brick(new Vector3(side * 0.112f, look.isFemale ? 1.55f : 1.585f, 0f), new Vector3(0.045f, look.isFemale ? 0.27f : 0.2f, 0.12f), 0.018f);
                if (look.isFemale) Fringe(kit, hair, 1f);
                return;
            case Cut.Lob:
            case Cut.Bob:
                bool isBob = look.cut == Cut.Bob;
                Cap(kit, hair, 0.014f);
                kit.Paint(hair * 0.9f).Box(new Vector3(0f, 1.555f, -0.07f), new Vector3(0.27f, isBob ? 0.21f : 0.27f, 0.13f), 0.035f, new Vector3(4f, 0f, 0f), 0.86f);
                for (int side = -1; side <= 1; side += 2) kit.Paint(hair).Brick(new Vector3(side * 0.114f, isBob ? 1.59f : 1.565f, 0.03f), new Vector3(0.042f, isBob ? 0.19f : 0.24f, 0.135f), 0.016f, new Vector3(-5f, 0f, side * 3f));
                if (isBob) kit.Paint(hair * 1.08f).Brick(new Vector3(0f, 1.726f, 0.102f), new Vector3(0.2f, 0.055f, 0.045f), 0.012f, new Vector3(-6f, 0f, 0f), 0.95f);
                else Fringe(kit, hair, 1f);
                return;
            case Cut.Tail:
            case Cut.HighTail:
                bool isHigh = look.cut == Cut.HighTail;
                Cap(kit, hair, 0.01f);
                Vector3 knot = new Vector3(isHigh ? 0.02f : 0.04f, isHigh ? 1.79f : 1.7f, isHigh ? -0.09f : -0.115f);
                if (isHigh) Ball(kit, hair * 1.05f, knot + new Vector3(0.02f, 0.045f, -0.03f), 0.058f);
                kit.Paint(hair).Tube(knot + new Vector3(0.02f, 0.03f, -0.04f), knot + new Vector3(isHigh ? 0.15f : 0.12f, -0.36f, isHigh ? -0.07f : 0.05f), 0.055f, 0.03f, 6, 1f, false, 0.07f);
                kit.Paint(isHigh ? GOLD * 0.8f : STRAP).Brick(knot + new Vector3(0f, 0.005f, -0.005f), new Vector3(0.07f, 0.045f, 0.055f), 0.01f);
                for (int side = -1; side <= 1; side += 2) kit.Paint(hair * 1.05f).Brick(new Vector3(side * 0.1f, 1.62f, 0.085f), new Vector3(0.022f, 0.15f, 0.03f), 0.007f, new Vector3(-7f, 0f, side * 5f));
                return;
            case Cut.Bun:
                Cap(kit, hair, 0.01f);
                Ball(kit, hair * 0.95f, new Vector3(0.015f, 1.79f, -0.115f), 0.075f);
                for (int side = -1; side <= 1; side += 2) kit.Paint(hair * 1.05f).Brick(new Vector3(side * 0.1f, 1.63f, 0.082f), new Vector3(0.02f, 0.12f, 0.028f), 0.006f, new Vector3(-6f, 0f, side * 5f));
                return;
            case Cut.Braid:
                Cap(kit, hair, 0.012f);
                Rope(kit, hair, new Vector3(0.112f, 1.57f, 0.05f), new Vector3(0.004f, -0.066f, 0.03f), 6, 0.08f);
                Fringe(kit, hair, 1f);
                return;
            case Cut.SideBraid:
                Cap(kit, Color.Lerp(hair, SKINS[look.skin], 0.15f), 0.004f);
                kit.Paint(hair * 1.06f).Brick(new Vector3(0.045f, 1.745f, 0.02f), new Vector3(0.17f, 0.08f, 0.23f), 0.03f, new Vector3(-6f, 0f, -16f), 0.75f, 0.85f);
                Rope(kit, hair, new Vector3(0.118f, 1.65f, 0.04f), new Vector3(0.004f, -0.066f, 0.024f), 7, 0.074f);
                return;
            case Cut.TwoBraids:
                Cap(kit, hair, 0.012f);
                for (int side = -1; side <= 1; side += 2) Rope(kit, hair, new Vector3(side * 0.114f, 1.585f, 0.045f), new Vector3(side * 0.004f, -0.066f, 0.028f), 6, 0.07f);
                Fringe(kit, hair, 1f);
                return;
            case Cut.Pixie:
                Cap(kit, hair, 0.014f, false);
                kit.Paint(hair * 0.92f).Brick(new Vector3(0f, 1.61f, -0.085f), new Vector3(0.2f, 0.12f, 0.08f), 0.03f, new Vector3(-8f, 0f, 0f));
                kit.Paint(hair * 1.08f).Brick(new Vector3(-0.025f, 1.752f, 0.045f), new Vector3(0.2f, 0.06f, 0.2f), 0.026f, new Vector3(-12f, -10f, 9f), 0.75f, 0.8f);
                kit.Paint(hair * 1.14f).Brick(new Vector3(-0.045f, 1.73f, 0.108f), new Vector3(0.13f, 0.06f, 0.04f), 0.014f, new Vector3(-14f, -12f, 20f), 0.8f);
                return;
            case Cut.LongCurls:
                Cap(kit, hair * 0.94f, 0.016f);
                for (int i = 0; i < 17; i++)
                {
                    float angle = Mathf.Lerp(-118f, 118f, (i * 5 % 17) / 16f), low = i / 16f;
                    Vector3 way = Quaternion.Euler(0f, 180f + angle, 0f) * Vector3.forward;
                    Ball(kit, kit.Vary(hair, 0.13f), new Vector3(0f, Mathf.Lerp(1.69f, 1.43f, low), -0.005f) + way * Mathf.Lerp(0.115f, 0.155f, low), kit.Range(0.05f, 0.064f));
                }
                Fringe(kit, hair, -1f);
                return;
            case Cut.TwoBuns:
                Cap(kit, hair, 0.008f);
                for (int side = -1; side <= 1; side += 2) Ball(kit, hair * 1.25f, new Vector3(side * 0.082f, 1.795f, -0.03f), 0.062f);
                return;
        }
    }

    private static void BeardOf(MeshKit kit, Look look)
    {
        Color hair = look.hair;
        if (look.beard == Beard.None) return;
        if (look.beard == Beard.Stubble)
        {
            kit.Paint(Color.Lerp(SKINS[look.skin], hair, 0.42f)).Brick(new Vector3(0f, 1.515f, 0.045f), new Vector3(0.186f, 0.088f, 0.166f), 0.03f, default, 1.04f);
            kit.Paint(SKINS[look.skin] * 0.62f).Brick(new Vector3(0f, 1.538f, 0.128f), new Vector3(0.058f, 0.01f, 0.008f), 0.002f);
            return;
        }
        if (look.beard != Beard.Goatee) kit.Paint(hair * 1.08f).Brick(new Vector3(0f, 1.562f, 0.136f), new Vector3(look.beard == Beard.Mustache ? 0.125f : 0.1f, 0.026f, 0.03f), 0.01f, default, 0.7f);
        if (look.beard == Beard.Mustache)
        {
            for (int side = -1; side <= 1; side += 2) kit.Paint(hair).Brick(new Vector3(side * 0.062f, 1.54f, 0.13f), new Vector3(0.024f, 0.045f, 0.022f), 0.006f, new Vector3(0f, 0f, side * 10f));
            return;
        }
        if (look.beard == Beard.Goatee)
        {
            kit.Paint(hair).Brick(new Vector3(0f, 1.5f, 0.11f), new Vector3(0.075f, 0.075f, 0.05f), 0.016f, new Vector3(6f, 0f, 0f), 1.15f).Brick(new Vector3(0f, 1.56f, 0.132f), new Vector3(0.085f, 0.016f, 0.02f), 0.005f);
            return;
        }
        float length = look.beard == Beard.Long ? 0.21f : 0.115f;
        kit.Paint(hair).Brick(new Vector3(0f, 1.552f - length * 0.5f, 0.082f), new Vector3(0.15f, length, 0.1f), 0.03f, new Vector3(9f, 0f, 0f), 1.28f, 1.2f);
        for (int side = -1; side <= 1; side += 2) kit.Paint(hair * 0.94f).Brick(new Vector3(side * 0.094f, 1.565f, 0.045f), new Vector3(0.03f, 0.12f, 0.1f), 0.012f);
        kit.Paint(SKINS[look.skin] * 0.55f).Brick(new Vector3(0f, 1.54f, 0.139f), new Vector3(0.045f, 0.009f, 0.008f), 0.002f);
    }
    #endregion
}
