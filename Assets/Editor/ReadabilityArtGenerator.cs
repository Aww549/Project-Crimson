using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore;

/// <summary>
/// Makes the greybox icons, textures and meshes that explain the game at a glance: the Settings gear, the blood and the
/// button light on the results, and the icons, models and chevrons of the gates. Always gives the same result. Replaces
/// them in place, so everything that uses them keeps working.
/// </summary>
public static class ReadabilityArtGenerator
{
    private const string UI_FOLDER = "Assets/Resources/UI/";
    public const string MESH_FOLDER = "Assets/Prefabs/GreyboxMeshes/";
    private const string GATE_FOLDER = "Assets/Prefabs/GateIcons/";
    private const int GLOW_PIXELS = 200;
    private const int ICON_PIXELS = 256;
    private const float OUTLINE = 0.09f;
    private const float STENCIL_OUTLINE = 0.03f; // Painted on, so only a faint edge.
    private static readonly Color OUTLINE_COLOR = new Color(0.05f, 0.06f, 0.09f);

    [MenuItem("The Last Mile/Art/Generate Readability Art")]
    public static void Generate()
    {
        SaveSprite(UI_FOLDER + "Gear", 128, 128, GearPixel);
        SaveBackIcon();
        SaveSanctuaryIcons();
        SaveSprite(UI_FOLDER + "RunEndBlood", 512, 1024, BloodPixels());
        SaveSprite(UI_FOLDER + "ButtonGlow", GLOW_PIXELS, GLOW_PIXELS, ButtonGlowPixel, 0, GLOW_PIXELS / 2 - 1);
        SaveSprite(UI_FOLDER + "ButtonGlowRound", 256, 256, RoundGlowPixel);
        SaveSprite(UI_FOLDER + "GhostHand", 256, 256, GhostHandPixel);
        SaveSkillButton();
        SaveSprite(UI_FOLDER + "Padlock", ICON_PIXELS, ICON_PIXELS, IconPixel(OUTLINE, Padlock));

        Directory.CreateDirectory(GATE_FOLDER);
        SaveStencil("Soldier", Soldier);
        SaveStencil("Bullets", Bullets);
        SaveIcon("Shield", point => Polygon(point, SHIELD));
        SaveIcon("Reset", ResetArrow);
        SaveIcon("Padlock", Padlock);
        SaveStencil("Plus", point => Mathf.Min(Box(point, Vector2.zero, new Vector2(0.78f, 0.24f), 0.04f), Box(point, Vector2.zero, new Vector2(0.24f, 0.78f), 0.04f)));
        SaveIcon("Scrap", SCRAP_PILE);
        SaveSprite(GATE_FOLDER + "Glow", 128, 128, GlowPixel, ICON_PIXELS / 2);
        GateArt.Generate();
        AssetDatabase.SaveAssets();
    }

    /// <summary>The tabs, the upgrades and the steel of the building screens.</summary>
    public static void SaveSanctuaryIcons()
    {
        void Save(string name, params System.Func<Vector2, float>[] shapes) => SaveSprite(UI_FOLDER + name, ICON_PIXELS, ICON_PIXELS, IconPixel(0.05f, shapes));
        float Plus(Vector2 point) => Mathf.Min(Box(point, Vector2.zero, new Vector2(0.72f, 0.25f), 0.05f), Box(point, Vector2.zero, new Vector2(0.25f, 0.72f), 0.05f));
        float Wrench(Vector2 point)
        {
            Vector2 local = Local(point, 0f, 0f, -45f);
            Vector2 head = local - new Vector2(0f, 0.5f);
            float jaw = Mathf.Max(head.magnitude - 0.36f, -Box(head, new Vector2(0f, 0.22f), new Vector2(0.14f, 0.3f), 0.02f));
            float end = Mathf.Max((local + new Vector2(0f, 0.62f)).magnitude - 0.24f, 0.1f - (local + new Vector2(0f, 0.62f)).magnitude);
            return Mathf.Min(jaw, Mathf.Min(Box(local, new Vector2(0f, -0.08f), new Vector2(0.13f, 0.42f), 0.03f), end));
        }
        // Round below, drawn to a point that leans aside.
        float Tongue(Vector2 point, float size)
        {
            Vector2 local = point / size;
            local.x -= 0.16f * Mathf.Max(0f, local.y) * Mathf.Sin(local.y * 3.2f);
            float half = local.y < 0f ? Mathf.Sqrt(Mathf.Max(0f, 0.3f - local.y * local.y)) : 0.548f * Mathf.Pow(Mathf.Max(0f, 1f - local.y / 1.05f), 0.8f);
            return Mathf.Max(Mathf.Abs(local.x) - half, Mathf.Max(local.y - 1.05f, -0.548f - local.y)) * size * 0.75f;
        }
        Save("Tab_Armory", Bullets);
        Save("Tab_Hospital", Plus);
        Save("Tab_Workshop", Wrench);
        Save("Tab_Campfire", point => Mathf.Max(Tongue(point + new Vector2(0f, 0.3f), 1f), -Tongue(point + new Vector2(0f, 0.5f), 0.5f)));
        Save("Icon_FortifyAmmo", Bullets);
        Save("Icon_CombatTraining", Soldier);
        Save("Icon_FirstAidKit", point => Mathf.Min(Mathf.Max(Box(point, new Vector2(0f, -0.12f), new Vector2(0.8f, 0.58f), 0.12f), -Plus((point - new Vector2(0f, -0.12f)) / 0.5f) * 0.5f), Mathf.Max(Box(point, new Vector2(0f, 0.5f), new Vector2(0.32f, 0.2f), 0.08f), -Box(point, new Vector2(0f, 0.46f), new Vector2(0.2f, 0.12f), 0.04f))));
        Save("Icon_ScrapScavenging", SCRAP_PILE);
        // One in front, and two behind who wait for their place.
        Save("Icon_SquadSlots", point => Soldier((point - new Vector2(-0.48f, 0.12f)) / 0.62f) * 0.62f, point => Soldier((point - new Vector2(0.48f, 0.12f)) / 0.62f) * 0.62f, point => Soldier((point - new Vector2(0f, -0.16f)) / 0.78f) * 0.78f);
        SaveSprite(UI_FOLDER + "Scrap", ICON_PIXELS, ICON_PIXELS, ScrapPixel);
        SaveScrapLetter();

        // One sign for each class: a scope, a cog, a grenade.
        Save("Class_Sniper", point => Mathf.Min(Mathf.Abs(point.magnitude - 0.56f) - 0.09f, Mathf.Max(Mathf.Min(Box(point, Vector2.zero, new Vector2(0.86f, 0.06f), 0f), Box(point, Vector2.zero, new Vector2(0.06f, 0.86f), 0f)), 0.2f - point.magnitude)), point => point.magnitude - 0.09f);
        Save("Class_Engineer", point => Cog(point / 1.75f) * 1.75f);
        Save("Class_Grenadier", GRENADE);
        SaveFrames();

        // One slat of a roll-up shutter: light on its upper edge, and a dark gap under it.
        SaveSprite(UI_FOLDER + "Shutter", 64, 64, (x, y) =>
        {
            float value = Mathf.Lerp(0.82f, 1f, y);
            if (y > 0.93f) value = 1.3f;
            if (y < 0.08f) value = 0.5f;
            return new Color(value / 1.3f, value / 1.3f, value / 1.3f, 1f);
        });
        // A steel plate with cut corners, a worn edge and a bolt in each corner.
        const int PLATE = 160, BORDER = 56;
        SaveSprite(UI_FOLDER + "Plate", PLATE, PLATE, (x, y) =>
        {
            Vector2 point = new Vector2(x, y) * PLATE, corner = Vector2.Min(point, PLATE * Vector2.one - point);
            float edge = Mathf.Min(Mathf.Min(corner.x, corner.y), (corner.x + corner.y - 18f) * 0.707f);
            float value = edge < 4f ? (y > 0.5f ? 1.3f : 0.62f) : edge < 7f ? 0.8f : 1f;
            float bolt = (corner - new Vector2(20f, 20f)).magnitude;
            if (bolt < 6f) value = 1f + 0.05f * Mathf.Clamp((point.y - Mathf.Round(point.y / 1f)) + (y > 0.5f ? point.y - (PLATE - 20f) : point.y - 20f), -4f, 5f);
            else if (bolt < 7.5f) value = 0.6f;
            return new Color(value / 1.3f, value / 1.3f, value / 1.3f, Mathf.Clamp01(edge));
        }, 0, BORDER);
    }

    // Around a portrait, as round as the buttons: a whole one, a broken one, and the blood that goes with the broken one.
    private static void SaveFrames()
    {
        const int SIZE = 256;
        const float HALF = 0.985f, CORNER = 0.34f, WIDE = 0.115f;
        // Where pieces are missing, and how large they are. Then where cracks start, bend and end.
        Vector3[] chips = { new Vector3(-0.42f, 0.98f, 0.13f), new Vector3(0.97f, 0.3f, 0.11f), new Vector3(0.2f, -0.98f, 0.12f), new Vector3(-0.98f, -0.55f, 0.1f), new Vector3(0.62f, 0.96f, 0.07f) };
        Vector2[][] cracks =
        {
            new[] { new Vector2(-0.42f, 0.92f), new Vector2(-0.36f, 0.72f), new Vector2(-0.5f, 0.58f) }, new[] { new Vector2(0.93f, 0.3f), new Vector2(0.74f, 0.36f), new Vector2(0.62f, 0.24f) },
            new[] { new Vector2(0.2f, -0.93f), new Vector2(0.1f, -0.76f), new Vector2(0.18f, -0.64f) }, new[] { new Vector2(-0.93f, -0.55f), new Vector2(-0.78f, -0.5f), new Vector2(-0.7f, -0.6f) }
        };

        Vector3[] runs = { new Vector3(-0.83f, -0.08f, 0.024f), new Vector3(-0.71f, 0.3f, 0.017f), new Vector3(-0.56f, 0.46f, 0.02f), new Vector3(-0.32f, 0.66f, 0.014f) };

        Color Metal(Vector2 point, float distance)
        {
            float share = Mathf.InverseLerp(-WIDE, 0f, distance), light = 0.5f + 0.5f * Mathf.Clamp(point.y * 1.1f, -1f, 1f);
            float value = Mathf.Lerp(0.62f, 1f, light) * (share < 0.14f || share > 0.9f ? 0.5f : share < 0.5f ? 1f : 0.86f);
            return new Color(value, value, value, Mathf.Clamp01(0.5f - distance * SIZE * 0.5f) * Mathf.Clamp01(0.5f + (distance + WIDE) * SIZE * 0.5f));
        }
        float Edge(Vector2 point) => Box(point, Vector2.zero, HALF * Vector2.one, CORNER);

        SaveSprite(UI_FOLDER + "Frame", SIZE, SIZE, (x, y) =>
        {
            var point = new Vector2(x * 2f - 1f, y * 2f - 1f);
            return Metal(point, Edge(point));
        });
        SaveSprite(UI_FOLDER + "FrameBroken", SIZE, SIZE, (x, y) =>
        {
            var point = new Vector2(x * 2f - 1f, y * 2f - 1f);
            // Bent inward here and there, and jagged where a piece broke off.
            float bend = 0.022f * Mathf.Sin(point.x * 5f + 1f) * Mathf.Sin(point.y * 4f), distance = Edge(point) + bend;
            Color color = Metal(point, distance);
            foreach (Vector3 chip in chips)
            {
                var way = point - new Vector2(chip.x, chip.y);
                float jag = 0.035f * Mathf.Abs(Mathf.Repeat(Mathf.Atan2(way.y, way.x) * 2.2f, 2f) - 1f), away = way.magnitude - chip.z + jag;
                color.a *= Mathf.Clamp01(away * SIZE * 0.4f);
                if (away < 0.05f) color = new Color(color.r * 0.55f, color.g * 0.55f, color.b * 0.55f, color.a);
            }
            if (Noise(x * 19f, y * 19f, 4.4f) > 0.64f) color = new Color(color.r * 0.72f, color.g * 0.72f, color.b * 0.72f, color.a);
            return color;
        });
        SaveSprite(UI_FOLDER + "FrameBlood", SIZE, SIZE, (x, y) =>
        {
            var point = new Vector2(x * 2f - 1f, y * 2f - 1f);
            float inside = Mathf.Clamp01(0.5f - (Edge(point) + 0.03f) * SIZE * 0.5f);
            // From the upper left and the lower right corner. The face in the middle stays free.
            float upper = (point - new Vector2(-1f, 1f)).magnitude, lower = (point - new Vector2(1.02f, -1.04f)).magnitude;
            float rough = Noise(x * 7f, y * 7f, 2.7f) * 0.5f + Noise(x * 21f, y * 21f, 9.1f) * 0.2f;
            // A splash with ragged fingers, and thin drops that run down from it, each to its own length.
            Vector2 fromUpper = point - new Vector2(-1f, 1f), fromLower = point - new Vector2(1.02f, -1.04f);
            float fingers = Mathf.PerlinNoise(Mathf.Atan2(fromUpper.y, fromUpper.x) * 5.5f + 20f, 3.1f) * 0.42f, lowerFingers = Mathf.PerlinNoise(Mathf.Atan2(fromLower.y, fromLower.x) * 5.5f + 40f, 7.7f) * 0.42f;
            float reach = Mathf.Max(0.34f + fingers + rough * 0.24f - upper, 0.27f + lowerFingers + rough * 0.24f - lower);
            foreach (Vector3 run in runs)
            {
                // Where it hangs, how far down it runs, and how wide it is. The end is a round drop.
                float down = Mathf.Clamp(point.y, run.y, 0.9f), away = new Vector2(point.x - run.x - 0.012f * Mathf.Sin(point.y * 9f), point.y - down).magnitude;
                float wide = run.z * (1f + 0.6f * Mathf.Clamp01(1f - (point.y - run.y) * 9f));
                reach = Mathf.Max(reach, (wide - away) * 2.2f);
            }
            float cover = Mathf.Clamp01(reach * 16f) * inside;
            float thick = Mathf.Clamp01(reach * 3.2f);
            Color color = Color.Lerp(new Color(0.5f, 0.045f, 0.035f), new Color(0.27f, 0.015f, 0.02f), thick * 0.75f + rough * 0.25f);
            color.a = cover * Mathf.Lerp(0.82f, 0.96f, thick);
            // Splashes, and cracks that run in from the broken pieces.
            float drop = Noise(x * 30f, y * 30f, 6.3f);
            if (drop > 0.8f && Mathf.Min(upper, lower) < 1.05f && inside > 0.5f && color.a < 0.3f) color = new Color(0.42f, 0.03f, 0.03f, Mathf.Clamp01((drop - 0.8f) * 22f) * 0.9f);
            foreach (Vector2[] crack in cracks)
            {
                float away = Mathf.Min(ToLine(point, crack[0], crack[1]), ToLine(point, crack[1], crack[2]) + 0.006f);
                float line = Mathf.Clamp01((0.016f - away) * SIZE * 0.5f) * inside;
                if (line > 0f) color = Color.Lerp(color, new Color(0.03f, 0.03f, 0.05f, 1f), line);
            }
            return color;
        });
    }

    /// <summary>The Scrap icon as a letter, so a text can have it in its middle. TextMeshPro finds it in this folder by its name.</summary>
    private static void SaveScrapLetter()
    {
        const string LETTERS = "Assets/Resources/Sprite Assets/", PATH = LETTERS + "Scrap.asset";
        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(UI_FOLDER + "Scrap.png");
        Directory.CreateDirectory(LETTERS);
        AssetDatabase.Refresh();
        if (AssetDatabase.LoadAssetAtPath<TMP_SpriteAsset>(PATH) != null) return; // It only points at the picture.

        var letter = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
        AssetDatabase.CreateAsset(letter, PATH);
        var saved = new SerializedObject(letter);
        saved.FindProperty("m_Version").stringValue = "1.1.0"; // Or it takes itself for an old one, and starts over empty.
        saved.ApplyModifiedPropertiesWithoutUndo();
        letter.spriteSheet = texture;
        var glyph = new TMP_SpriteGlyph(0, new GlyphMetrics(ICON_PIXELS, ICON_PIXELS, 0f, ICON_PIXELS * 0.84f, ICON_PIXELS * 1.02f), new GlyphRect(0, 0, ICON_PIXELS, ICON_PIXELS), 1f, 0);
        letter.spriteGlyphTable.Add(glyph);
        letter.spriteCharacterTable.Add(new TMP_SpriteCharacter(0xE000, letter, glyph) { name = "Scrap", scale = 1f });
        letter.material = new Material(Shader.Find("TextMeshPro/Sprite")) { name = "Scrap Material", mainTexture = texture };
        AssetDatabase.AddObjectToAsset(letter.material, letter);
        letter.UpdateLookupTables();
        EditorUtility.SetDirty(letter);
        AssetDatabase.SaveAssets();
    }

    // Loose parts in worn brass and steel, so it reads as Scrap at any size.
    private static Color ScrapPixel(float x, float y)
    {
        Color[] paints = { new Color(0.72f, 0.76f, 0.82f), new Color(0.93f, 0.7f, 0.3f), new Color(0.6f, 0.65f, 0.72f), new Color(1f, 0.79f, 0.36f), new Color(0.82f, 0.85f, 0.9f) };
        Color color = OUTLINE_COLOR;
        color.a = 0f;
        for (int i = 0; i < SCRAP_PILE.Length; i++)
        {
            Color layer = IconPixel(0.06f, SCRAP_PILE[i])(x, y);
            if (layer.a <= 0f) continue;
            float alpha = Mathf.Max(color.a, layer.a);
            Color own = Color.Lerp(OUTLINE_COLOR, paints[i] * Mathf.Lerp(0.8f, 1.05f, y), Mathf.InverseLerp(OUTLINE_COLOR.r, 1f, layer.r));
            color = Color.Lerp(color, own, layer.a);
            color.a = alpha;
        }
        return color;
    }

    /// <summary>An arrow to the left, for every way back. White, so it takes any color.</summary>
    public static void SaveBackIcon()
    {
        const float SOFT = 0.03f, THICK = 0.13f;
        SaveSprite(UI_FOLDER + "Back", 128, 128, (x, y) =>
        {
            var point = new Vector2(x * 2f - 1f, y * 2f - 1f);
            Vector2 tip = new Vector2(-0.68f, 0f), above = new Vector2(-0.12f, 0.56f), below = new Vector2(-0.12f, -0.56f);
            float away = Mathf.Min(ToLine(point, tip, new Vector2(0.7f, 0f)), Mathf.Min(ToLine(point, tip, above), ToLine(point, tip, below)));
            return new Color(1f, 1f, 1f, Mathf.Clamp01((THICK - away) / SOFT));
        });
    }

    /// <summary>For Overdrive: a fast bullet that does not stop at the first thing it hits.</summary>
    public static Sprite SavePierceIcon()
    {
        SaveIcon("Pierce", Pierce);
        return AssetDatabase.LoadAssetAtPath<Sprite>(GATE_FOLDER + "Pierce.png");
    }

    /// <summary>The layers of SkillButton. All cover the same square, so they lie on each other without any placing.</summary>
    public static void SaveSkillButton()
    {
        SaveSprite(UI_FOLDER + "SkillFrame", SKILL_PIXELS, SKILL_PIXELS, SkillFramePixel);
        SaveSprite(UI_FOLDER + "SkillCharge", SKILL_PIXELS, SKILL_PIXELS, SkillChargePixel);
        SaveSprite(UI_FOLDER + "SkillFace", SKILL_PIXELS, SKILL_PIXELS, SkillFacePixel);
        SaveSprite(UI_FOLDER + "SkillFlash", 128, 128, SkillFlashPixel);
        SaveSprite(UI_FOLDER + "SkillBurst", SKILL_PIXELS, SKILL_PIXELS, SkillBurstPixels());
        SaveSprite(UI_FOLDER + "SkillGrenade", ICON_PIXELS, ICON_PIXELS, IconPixel(0.07f, GRENADE));
    }

    // Textures
    #region
    public static void SaveSprite(string file, int width, int height, System.Func<float, float, Color> pixel, int pixelsPerMeter = 0, int border = 0)
    {
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++) texture.SetPixel(x, y, pixel((x + 0.5f) / width, (y + 0.5f) / height));
        }
        string path = file + ".png";
        File.WriteAllBytes(path, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path);

        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.mipmapEnabled = pixelsPerMeter > 0; // Things on the road are seen from far away.
        if (pixelsPerMeter > 0) importer.spritePixelsPerUnit = pixelsPerMeter;
        importer.spriteBorder = border * Vector4.one;
        importer.alphaIsTransparency = true;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.SaveAndReimport();
    }

    private static Color GearPixel(float x, float y)
    {
        const float SOFT = 0.012f;
        Vector2 point = new Vector2(x - 0.5f, y - 0.5f);
        float radius = point.magnitude;
        float wave = Mathf.Cos(Mathf.Atan2(point.y, point.x) * 8f);
        float edge = Mathf.Lerp(0.34f, 0.46f, Mathf.InverseLerp(-0.2f, 0.25f, wave));
        float alpha = Mathf.Clamp01((edge - radius) / SOFT) * Mathf.Clamp01((radius - 0.15f) / SOFT);
        return new Color(1f, 1f, 1f, alpha);
    }

    // A warm light that spills out from behind a button. Sliced, so it fits any size: the outer 90 pixels are the light.
    private static Color ButtonGlowPixel(float x, float y)
    {
        const float REACH = 90f, HALF = GLOW_PIXELS * 0.5f;
        var point = new Vector2(x * GLOW_PIXELS - HALF, y * GLOW_PIXELS - HALF);
        float left = Mathf.Clamp01(1f - Box(point, Vector2.zero, (HALF - REACH) * Vector2.one, HALF - REACH) / REACH);
        return new Color(1f, 1f, 1f, left * left);
    }

    // The skill button: a worn steel ring, a gauge set into it, and a painted face.
    #region
    private const int SKILL_PIXELS = 384;
    private const float SKILL_SOFT = 0.012f;

    // How far out a point is on a shape with this many flat sides, and how much light the side below it catches, -1 to 1.
    private static float Facet(Vector2 point, int sides, out float light)
    {
        float step = 2f * Mathf.PI / sides, angle = Mathf.Atan2(point.y, point.x);
        float middle = Mathf.Round(angle / step) * step;
        light = Vector2.Dot(new Vector2(Mathf.Cos(middle), Mathf.Sin(middle)), new Vector2(-0.45f, 0.89f));
        return point.magnitude * Mathf.Cos(angle - middle);
    }

    private static float Inside(float limit, float value) => Mathf.Clamp01(0.5f + (limit - value) / SKILL_SOFT);

    private static Color SkillFramePixel(float x, float y)
    {
        var point = new Vector2(x * 2f - 1f, y * 2f - 1f);
        float radius = Facet(point, 16, out float light);
        float wear = Noise(x * 9f, y * 9f, 3.3f), rust = Noise(x * 5f, y * 5f, 41.2f);

        Color Steel(float value) => Color.Lerp(new Color(value * 0.94f, value * 0.97f, value * 1.02f), new Color(value * 0.95f, value * 0.62f, value * 0.42f), Edge(0.56f, 0.7f, rust) * 0.7f);
        Color color = OUTLINE_COLOR;
        color = Color.Lerp(color, Steel(0.5f + 0.24f * light + (wear > 0.6f ? 0.1f : 0f)), Inside(0.955f, radius));
        color = Color.Lerp(color, Steel(0.45f + 0.05f * y + (wear > 0.62f ? 0.07f : 0f)), Inside(0.905f, radius));
        color = Color.Lerp(color, Steel(0.26f - 0.14f * light), Inside(0.8f, radius));
        color = Color.Lerp(color, new Color(0.04f, 0.045f, 0.06f), Inside(0.765f, radius));

        for (int i = 0; i < 8; i++)
        {
            float angle = (i + 0.5f) * Mathf.PI / 4f;
            Vector2 bolt = point - 0.855f * new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            float size = Facet(bolt, 6, out float side);
            color = Color.Lerp(color, OUTLINE_COLOR, Inside(0.052f, size) * 0.8f);
            color = Color.Lerp(color, Steel(0.6f + 0.2f * side), Inside(0.04f, size));
            color = Color.Lerp(color, Steel(0.7f), Inside(0.022f, size));
        }
        color.a = Inside(0.99f, radius);
        return color;
    }

    // Sixteen bars of light, one on each side of the ring.
    private static Color SkillChargePixel(float x, float y)
    {
        var point = new Vector2(x * 2f - 1f, y * 2f - 1f);
        float radius = Facet(point, 16, out _), step = Mathf.PI / 8f, angle = Mathf.Atan2(point.y, point.x);
        float along = Mathf.Abs(angle - Mathf.Round(angle / step) * step) * point.magnitude;
        return new Color(1f, 1f, 1f, Inside(0.745f, radius) * Inside(radius, 0.665f) * Inside(0.128f, along));
    }

    // Gray, so the button can paint it any color.
    private static Color SkillFacePixel(float x, float y)
    {
        var point = new Vector2(x * 2f - 1f, y * 2f - 1f);
        float radius = Facet(point, 12, out float light);
        float wear = Noise(x * 7f, y * 7f, 17.9f), chips = Noise(x * 24f, y * 24f, 8.8f);
        float value = Mathf.Lerp(0.74f + 0.26f * light, 0.8f + 0.2f * y, Inside(0.55f, radius));
        value *= 1f - 0.12f * Edge(0.5f, 0.75f, wear);
        if (radius > 0.5f && chips > 0.62f) value *= 0.55f; // Paint has come off at the edge.
        return new Color(value, value, value, Inside(0.635f, radius));
    }

    private static Color SkillFlashPixel(float x, float y)
    {
        float radius = Facet(new Vector2(x * 2f - 1f, y * 2f - 1f), 12, out _);
        return new Color(1f, 1f, 1f, 1f - Edge(0.55f, 0.95f, radius));
    }

    // A thin ring and the sparks that fly off it, uneven on purpose.
    private static System.Func<float, float, Color> SkillBurstPixels()
    {
        const int SPARKS = 15;
        var random = new System.Random(5);
        var sparks = new Vector4[SPARKS]; // Direction, where it starts and ends, and how wide.
        for (int i = 0; i < SPARKS; i++)
        {
            float from = 0.68f + 0.06f * (float)random.NextDouble();
            sparks[i] = new Vector4((i + 0.7f * (float)random.NextDouble()) / SPARKS * 2f * Mathf.PI, from, from + 0.08f + 0.17f * (float)random.NextDouble(), 0.012f + 0.012f * (float)random.NextDouble());
        }
        return (x, y) =>
        {
            var point = new Vector2(x * 2f - 1f, y * 2f - 1f);
            float alpha = Mathf.Clamp01(1f - Mathf.Abs(point.magnitude - 0.6f) / 0.035f) * 0.8f;
            foreach (Vector4 spark in sparks)
            {
                var direction = new Vector2(Mathf.Cos(spark.x), Mathf.Sin(spark.x));
                float along = Mathf.InverseLerp(spark.y, spark.z, Vector2.Dot(point, direction));
                float width = spark.w * (1f - 0.8f * along);
                alpha = Mathf.Max(alpha, Inside(width, ToLine(point, direction * spark.y, direction * spark.z)));
            }
            return new Color(1f, 1f, 1f, alpha);
        };
    }
    #endregion

    // The same light behind a round button, which hides the middle.
    private static Color RoundGlowPixel(float x, float y)
    {
        const float BUTTON = 0.55f;
        float distance = new Vector2(x - 0.5f, y - 0.5f).magnitude * 2f;
        float left = Mathf.Clamp01(1f - Mathf.InverseLerp(BUTTON, 1f, distance));
        return new Color(1f, 1f, 1f, left * left);
    }

    // A hand with one finger out, pressing down. White inside a dark edge, with a ring where it touches.
    private static Color GhostHandPixel(float x, float y)
    {
        const float SOFT = 0.02f, EDGE = 0.05f;
        var point = new Vector2(x * 2f - 1f, y * 2f - 1f);
        var tip = new Vector2(-0.28f, 0.62f);
        float finger = ToLine(point, tip, new Vector2(-0.2f, -0.3f)) - 0.15f;
        float knuckles = Mathf.Min(ToLine(point, new Vector2(0.06f, 0.02f), new Vector2(0.1f, -0.4f)) - 0.14f,
            Mathf.Min(ToLine(point, new Vector2(0.33f, -0.06f), new Vector2(0.34f, -0.4f)) - 0.13f, ToLine(point, new Vector2(0.57f, -0.18f), new Vector2(0.54f, -0.45f)) - 0.11f));
        float palm = Box(point, new Vector2(0.17f, -0.52f), new Vector2(0.48f, 0.34f), 0.24f);
        float thumb = ToLine(point, new Vector2(-0.62f, -0.12f), new Vector2(-0.2f, -0.52f)) - 0.13f;
        float hand = Mathf.Min(Mathf.Min(finger, knuckles), Mathf.Min(palm, thumb));
        float creases = Mathf.Max(0f, 1f - Mathf.Abs(knuckles) / 0.025f) * (point.y > -0.34f && point.y < 0.1f && finger > 0f ? 0.45f : 0f);

        float cover = Mathf.Clamp01(0.5f - (hand - EDGE) / SOFT);
        Color color = Color.Lerp(OUTLINE_COLOR, Color.white, Mathf.Clamp01(0.5f - hand / SOFT) * (1f - creases));
        float ring = Mathf.Clamp01(1f - Mathf.Abs((point - tip).magnitude - 0.31f) / 0.035f) * 0.9f;
        color = Color.Lerp(Color.white, color, cover);
        color.a = Mathf.Max(cover, ring);
        return color;
    }

    // Blood that has soaked in from every edge: uneven, almost black at the rim, with runs from the top and fine
    // spatter. Nothing in the middle, where the text is. Distances are in screen widths.
    private static System.Func<float, float, Color> BloodPixels()
    {
        const float TALL = 16f / 9f;
        var random = new System.Random(11);
        float Next(float from, float to) => Mathf.Lerp(from, to, (float)random.NextDouble());

        var runs = new List<Vector3>(); // Where, how wide and how long.
        for (int i = 0; i < 17; i++)
        {
            // Long ones only at the sides, away from the title.
            float across = (i + Next(0.1f, 0.9f)) / 17f, width = Next(0.004f, 0.011f), length = Next(0.12f, 0.2f), extra = Next(0.05f, 0.25f);
            bool isAtSide = Mathf.Abs(across - 0.5f) > 0.36f;
            runs.Add(new Vector3(across, width, isAtSide ? length + extra : length * 0.55f));
        }
        var drops = new List<Vector3>(); // Where, and how big.
        while (drops.Count < 150)
        {
            var drop = new Vector3(Next(0f, 1f), Next(0f, TALL), Next(0.0015f, 0.007f));
            float inside = Mathf.Min(Mathf.Min(drop.x, 1f - drop.x), Mathf.Min(drop.y, TALL - drop.y));
            if (inside < Next(0.05f, 0.26f)) drops.Add(drop);
        }

        return (x, y) =>
        {
            var point = new Vector2(x, y * TALL);
            float side = Mathf.Min(x, 1f - x), end = Mathf.Min(point.y, TALL - point.y);
            float edge = Mathf.Min(side, end) - 0.05f * Mathf.Exp(-(side + end) * 7f); // Gathers in the corners.
            float broad = Noise(x * 3f, point.y * 3f, 5.1f), fine = Noise(x * 17f, point.y * 17f, 23.7f);
            float reach = -0.03f + 0.36f * broad * broad + 0.05f * fine;

            // A wet body with a definite edge, and a stain that fades out beyond it.
            float body = Edge(reach + 0.012f, reach - 0.012f, edge);
            float stain = Mathf.Pow(Mathf.Clamp01(1f - edge / (0.06f + 0.42f * broad)), 2f) * (0.3f + 0.4f * fine);

            foreach (Vector3 run in runs)
            {
                float down = TALL - point.y, wobble = 0.003f * Mathf.Sin(down * 38f + run.x * 50f);
                float width = run.y * (1f + 0.7f * Edge(run.z - 0.05f, run.z, down));
                float distance = new Vector2(x - run.x - wobble, Mathf.Max(0f, down - run.z)).magnitude;
                body = Mathf.Max(body, Mathf.Clamp01((width - distance) / 0.0025f));
            }
            foreach (Vector3 drop in drops) body = Mathf.Max(body, Mathf.Clamp01((drop.z - Vector2.Distance(point, drop)) / 0.002f));

            float rim = Edge(0.02f + 0.13f * broad, -0.03f, edge); // Dries dark toward the outside.
            Color fresh = Color.Lerp(new Color(0.34f, 0.012f, 0.02f), new Color(0.52f, 0.03f, 0.035f), fine);
            Color color = Color.Lerp(fresh, new Color(0.07f, 0.002f, 0.006f), rim * 0.9f);
            color.a = Mathf.Max(body * 0.92f, stain);
            return color;
        };
    }

    private static Color GlowPixel(float x, float y)
    {
        float left = Mathf.Clamp01(1f - new Vector2(x - 0.5f, y - 0.5f).magnitude * 2f);
        return new Color(1f, 1f, 1f, left * left);
    }
    // 0 below the first value, 1 above the second, and smooth between.
    private static float Edge(float from, float to, float value) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, value));

    private static float Noise(float x, float y, float offset)
    {
        float sum = Mathf.PerlinNoise(x + offset, y + offset) * 0.6f + Mathf.PerlinNoise(x * 2.1f + offset, y * 2.1f + offset) * 0.28f
            + Mathf.PerlinNoise(x * 4.3f + offset, y * 4.3f + offset) * 0.12f;
        return Mathf.Clamp01(sum);
    }
    #endregion

    // Icons. Each shape says how far a point is from its edge, and is negative inside. Points run from -1 to 1.
    #region
    private static readonly Vector2[] SHIELD =
    {
        new Vector2(0f, 0.82f), new Vector2(0.62f, 0.62f), new Vector2(0.62f, 0f), new Vector2(0.52f, -0.35f), new Vector2(0.3f, -0.62f),
        new Vector2(0f, -0.84f), new Vector2(-0.3f, -0.62f), new Vector2(-0.52f, -0.35f), new Vector2(-0.62f, 0f), new Vector2(-0.62f, 0.62f)
    };
    private static readonly Vector2[] NUT =
    {
        new Vector2(0.8f, 0f), new Vector2(0.4f, 0.69f), new Vector2(-0.4f, 0.69f),
        new Vector2(-0.8f, 0f), new Vector2(-0.4f, -0.69f), new Vector2(0.4f, -0.69f)
    };
    private static readonly Vector2[] ARROW_HEAD = { new Vector2(0.2f, 0.92f), new Vector2(0.2f, 0.16f), new Vector2(0.72f, 0.54f) };

    // White with a dark edge, so it reads on every gate and against the road.
    private static void SaveIcon(string name, params System.Func<Vector2, float>[] shapes) => SaveIcon(name, OUTLINE, shapes);

    private static void SaveStencil(string name, System.Func<Vector2, float> shape) => SaveIcon(name, STENCIL_OUTLINE, shape);

    // Several shapes lie on top of each other, each with its own edge.
    private static void SaveIcon(string name, float outline, params System.Func<Vector2, float>[] shapes)
    {
        SaveSprite(GATE_FOLDER + name, ICON_PIXELS, ICON_PIXELS, IconPixel(outline, shapes), ICON_PIXELS);
    }

    private static System.Func<float, float, Color> IconPixel(float outline, params System.Func<Vector2, float>[] shapes)
    {
        const float SOFT = 0.012f;
        return (x, y) =>
        {
            var point = new Vector2(x * 2f - 1f, y * 2f - 1f);
            Color color = OUTLINE_COLOR;
            color.a = 0f;
            foreach (var shape in shapes)
            {
                float distance = shape(point);
                float cover = Mathf.Clamp01(0.5f - (distance - outline) / SOFT);
                Color own = Color.Lerp(OUTLINE_COLOR, Color.white, 0.5f - distance / SOFT);
                own.a = 1f;
                float alpha = Mathf.Max(color.a, cover);
                color = Color.Lerp(color, own, cover);
                color.a = alpha;
            }
            return color;
        };
    }

    // The pin, the lever, the body with its grooves, and the cap.
    private static readonly System.Func<Vector2, float>[] GRENADE =
    {
        point => Mathf.Abs((point - new Vector2(-0.5f, 0.5f)).magnitude - 0.2f) - 0.05f,
        point => Mathf.Min(ToLine(point, new Vector2(-0.02f, 0.62f), new Vector2(0.4f, 0.56f)), ToLine(point, new Vector2(0.4f, 0.56f), new Vector2(0.62f, 0.02f))) - 0.075f,
        point =>
        {
            float body = Box(point, new Vector2(-0.06f, -0.28f), new Vector2(0.5f, 0.54f), 0.4f);
            float across = Mathf.Min(Mathf.Abs(point.y + 0.09f), Mathf.Abs(point.y + 0.46f)), down = Mathf.Min(Mathf.Abs(point.x + 0.23f), Mathf.Abs(point.x - 0.11f));
            return Mathf.Max(body, 0.028f - Mathf.Min(across, down));
        },
        point => Box(point, new Vector2(-0.06f, 0.45f), new Vector2(0.23f, 0.15f), 0.04f)
    };

    // Loose parts thrown on a heap, the furthest first.
    private static readonly System.Func<Vector2, float>[] SCRAP_PILE =
    {
        point => Cog(Local(point, -0.12f, 0.36f, 10f)),
        point => Bolt(Local(point, 0.5f, 0.2f, -38f)),
        point => Nut(Local(point, -0.55f, -0.3f, 12f), 0.36f),
        point => Bolt(Local(point, 0.02f, -0.3f, 62f)),
        point => Nut(Local(point, 0.56f, -0.5f, 25f), 0.3f)
    };

    private static Vector2 Local(Vector2 point, float x, float y, float degrees)
    {
        return Quaternion.Euler(0f, 0f, -degrees) * (point - new Vector2(x, y));
    }

    private static float Cog(Vector2 point)
    {
        float wave = Mathf.Cos(Mathf.Atan2(point.y, point.x) * 8f);
        float edge = Mathf.Lerp(0.36f, 0.48f, Mathf.InverseLerp(-0.25f, 0.25f, wave));
        return Mathf.Max(point.magnitude - edge, 0.16f - point.magnitude);
    }

    private static float Nut(Vector2 point, float radius) => Mathf.Max(Polygon(point / radius, NUT) * radius, radius * 0.38f - point.magnitude);

    // Upright, with the head on top and a notched thread.
    private static float Bolt(Vector2 point)
    {
        float head = Box(point, new Vector2(0f, 0.36f), new Vector2(0.23f, 0.12f), 0.03f);
        float thread = 0.02f * Mathf.Cos(point.y * 40f) * (point.y < 0.1f ? 1f : 0f);
        float shank = Box(point, new Vector2(0f, -0.08f), new Vector2(0.115f + thread, 0.4f), 0.03f);
        return Mathf.Min(head, shank);
    }

    // Head and shoulders, with a helmet.
    private static float Soldier(Vector2 point)
    {
        float head = (point - new Vector2(0f, 0.3f)).magnitude - 0.25f;
        float helmet = Mathf.Max((point - new Vector2(0f, 0.42f)).magnitude - 0.38f, 0.42f - point.y);
        float brim = Box(point, new Vector2(0f, 0.42f), new Vector2(0.47f, 0.05f), 0.04f);
        float body = Mathf.Max(Box(point, new Vector2(0f, -0.62f), new Vector2(0.62f, 0.56f), 0.4f), -0.82f - point.y);
        return Mathf.Min(Mathf.Min(head, helmet), Mathf.Min(brim, body));
    }

    private static float Bullets(Vector2 point)
    {
        float nearest = 1f;
        for (int i = -1; i <= 1; i++)
        {
            Vector2 local = point - new Vector2(i * 0.58f, 0f);
            float casing = Box(local, new Vector2(0f, -0.42f), new Vector2(0.19f, 0.34f), 0.03f);
            // The tip is as wide as the casing, and comes to a rounded point.
            float tip = Mathf.Max(new Vector2(local.x * 2.6f, local.y - 0.1f).magnitude / 1.6f - 0.31f, 0.06f - local.y);
            nearest = Mathf.Min(nearest, Mathf.Min(casing, tip));
        }
        return nearest;
    }

    private static readonly Vector2[] UPPER_SHARD = { new Vector2(0.3f, 0.62f), new Vector2(0.56f, 0.72f), new Vector2(0.42f, 0.48f) };
    private static readonly Vector2[] LOWER_SHARD = { new Vector2(0.28f, -0.34f), new Vector2(0.58f, -0.4f), new Vector2(0.4f, -0.56f) };

    // A bullet on its way through a wall that stands upright, so nobody takes it for wings.
    private static float Pierce(Vector2 point)
    {
        Vector2 local = Local(point, 0f, 0f, -72f);
        float casing = Box(local, new Vector2(0f, -0.2f), new Vector2(0.21f, 0.26f), 0.03f);
        // Two arcs that meet in a point.
        const float ARC = 1.1f, FROM = ARC - 0.21f;
        float tip = Mathf.Max(Mathf.Max((local - new Vector2(FROM, 0.13f)).magnitude, (local - new Vector2(-FROM, 0.13f)).magnitude) - ARC, 0.13f - local.y);
        // The hole is wider than the bullet, and jagged.
        float jag = 0.07f * Mathf.Abs(Mathf.Repeat(point.x * 9f, 2f) - 1f);
        float wall = Mathf.Max(Box(point, new Vector2(-0.02f, 0f), new Vector2(0.13f, 0.8f), 0f), 0.36f + jag - Mathf.Abs(local.x));
        float trail = Mathf.Min(Box(local, new Vector2(0f, -0.76f), new Vector2(0.03f, 0.15f), 0.02f), Box(new Vector2(Mathf.Abs(local.x), local.y), new Vector2(0.17f, -0.7f), new Vector2(0.03f, 0.1f), 0.02f));
        float shards = Mathf.Min(Polygon(point, UPPER_SHARD), Polygon(point, LOWER_SHARD));
        return Mathf.Min(Mathf.Min(casing, tip), Mathf.Min(wall, Mathf.Min(trail, shards)));
    }
    private static float ResetArrow(Vector2 point)
    {
        float ring = Mathf.Abs(point.magnitude - 0.54f) - 0.13f;
        float gap = Mathf.Max(-point.x, 0.12f - point.y); // Open at the upper right, where the arrow is.
        return Mathf.Min(Mathf.Max(ring, -gap), Polygon(point, ARROW_HEAD));
    }

    private static float Padlock(Vector2 point)
    {
        float body = Box(point, new Vector2(0f, -0.32f), new Vector2(0.56f, 0.46f), 0.1f);
        float keyhole = Mathf.Min((point - new Vector2(0f, -0.24f)).magnitude - 0.13f, Box(point, new Vector2(0f, -0.42f), new Vector2(0.055f, 0.16f), 0f));
        Vector2 bend = point - new Vector2(0f, 0.38f);
        bend.y = Mathf.Max(bend.y, 0f); // Straight legs below the bend.
        float shackle = Mathf.Max(Mathf.Abs(bend.magnitude - 0.34f) - 0.1f, -point.y);
        return Mathf.Min(Mathf.Max(body, -keyhole), shackle);
    }

    private static float Box(Vector2 point, Vector2 center, Vector2 halfSize, float round)
    {
        Vector2 outside = new Vector2(Mathf.Abs(point.x - center.x), Mathf.Abs(point.y - center.y)) - halfSize + round * Vector2.one;
        return Vector2.Max(outside, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(outside.x, outside.y), 0f) - round;
    }

    private static float Polygon(Vector2 point, Vector2[] corners)
    {
        float nearest = float.MaxValue;
        bool isInside = false;
        for (int i = 0, last = corners.Length - 1; i < corners.Length; last = i++)
        {
            Vector2 a = corners[i], b = corners[last];
            nearest = Mathf.Min(nearest, ToLine(point, a, b));
            if (a.y > point.y != b.y > point.y && point.x < (b.x - a.x) * (point.y - a.y) / (b.y - a.y) + a.x) isInside = !isInside;
        }
        return isInside ? -nearest : nearest;
    }

    private static float ToLine(Vector2 point, Vector2 a, Vector2 b)
    {
        float along = Mathf.Clamp01(Vector2.Dot(point - a, b - a) / (b - a).sqrMagnitude);
        return (point - a - along * (b - a)).magnitude;
    }

    #endregion

    // Meshes
    #region
    public static void SaveMesh(string name, Mesh mesh)
    {
        mesh.name = name;
        mesh.RecalculateBounds();
        string path = MESH_FOLDER + name + ".asset";
        var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (existing == null)
        {
            AssetDatabase.CreateAsset(mesh, path);
            return;
        }
        EditorUtility.CopySerialized(mesh, existing);
        Object.DestroyImmediate(mesh);
        // Copying does not count as a change, so the old shape would stay on the graphics card.
        existing.vertices = existing.vertices;
        existing.triangles = existing.triangles;
        existing.UploadMeshData(false);
        EditorUtility.SetDirty(existing);
    }

    #endregion
}
