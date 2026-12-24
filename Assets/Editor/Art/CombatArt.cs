using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Makes the materials behind every flash, tint, ring and splash, the palette that lists them, and the muzzle flash.
/// Always gives the same result, and replaces everything in place.
/// </summary>
public static class CombatArt
{
    public const string FOLDER = "Assets/Materials/Stylized/";
    private const string PALETTE = "Assets/Resources/FlashPalette.asset";
    public const string STYLIZED = "The Last Mile/Stylized";
    private const string EFFECT = "The Last Mile/Effect";
    private const int BLEND_ADD = 1, BLEND_COVER = 10;

    [MenuItem("The Last Mile/Art/Generate Combat Art")]
    public static void Generate()
    {
        Directory.CreateDirectory(FOLDER);
        AssetDatabase.Refresh();

        var entries = new List<(FlashState state, Material material, Material soft)>
        {
            (FlashState.Hit, Flash("Hit_White", Color.white, 1f), Flash("Hit_White_Soft", new Color(0.75f, 0.74f, 0.7f), 0.45f)),
            (FlashState.Lunge, Walking(Flash("Lunge", new Color(1f, 0.72f, 0.08f), 0.85f), 2), Walking(Flash("Lunge_Soft", new Color(0.8f, 0.55f, 0.12f), 0.55f), 2)),
            (FlashState.Hurt, Walking(Flash("Hurt", new Color(1f, 0.12f, 0.08f), 0.9f), 1), Walking(Flash("Hurt_Soft", new Color(0.65f, 0.12f, 0.1f), 0.55f), 1)),
            (FlashState.Immune, Walking(Flash("Immune", new Color(1f, 0.82f, 0.3f), 0.75f), 1), Walking(Flash("Immune_Soft", new Color(0.8f, 0.66f, 0.3f), 0.45f), 1)),
            (FlashState.GateLocked, Tint("Gate_Locked", new Color(0.25f, 0.25f, 0.27f)), null),
            (FlashState.RescueLocked, Tint("Rescue_Locked", new Color(0.45f, 0.45f, 0.48f)), null),
            (FlashState.RescueLost, Tint("Rescue_Lost", new Color(0.3f, 0.08f, 0.08f)), null),
            (FlashState.Vulnerable, Flash("Boss_Vulnerable", new Color(1f, 0.85f, 0.2f), 0.85f), null),
            (FlashState.Barricaded, Tint("Boss_Barricaded", new Color(0.4f, 0.5f, 0.6f)), null),
            (FlashState.Channeling, Flash("Boss_Channeling", new Color(1f, 0.1f, 0.6f), 0.9f), null)
        };

        var palette = AssetDatabase.LoadAssetAtPath<FlashPalette>(PALETTE);
        if (palette == null)
        {
            palette = ScriptableObject.CreateInstance<FlashPalette>();
            AssetDatabase.CreateAsset(palette, PALETTE);
        }
        palette.bloodMaterial = Effect("Blood", Color.white, BLEND_COVER, true, false);
        palette.sparkMaterial = Effect("Spark", new Color(4f, 2.2f, 0.7f), BLEND_ADD, true, false);
        var saved = new SerializedObject(palette);
        saved.UpdateIfRequiredOrScript();
        SerializedProperty list = saved.FindProperty("entries");
        list.arraySize = entries.Count;
        for (int i = 0; i < entries.Count; i++)
        {
            SerializedProperty entry = list.GetArrayElementAtIndex(i);
            entry.FindPropertyRelative("state").intValue = (int)entries[i].state;
            entry.FindPropertyRelative("material").objectReferenceValue = entries[i].material;
            entry.FindPropertyRelative("softMaterial").objectReferenceValue = entries[i].soft;
        }
        saved.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(palette);

        Ring("Riflemen", new Color(0.3f, 0.68f, 0.27f));
        Ring("Damage", new Color(0.15f, 0.42f, 0.74f));
        Ring("Shield", new Color(0.05f, 0.65f, 0.75f));
        Ring("Overdrive", new Color(0.95f, 0.38f, 0.05f));
        Ring("Reset", new Color(0.55f, 0.25f, 1f));
        Ring("Scrap", new Color(1f, 0.75f, 0.2f));
        Ring("Scream", new Color(1f, 0.1f, 0.6f));

        Effect("MuzzleFlash", new Color(1.7f, 1.45f, 1.2f), BLEND_ADD, false, false);
        ReadabilityArtGenerator.SaveMesh("MuzzleFlash", MuzzleMesh());
        AssetDatabase.SaveAssets();
    }

    public static Material Load(string name) => AssetDatabase.LoadAssetAtPath<Material>(FOLDER + name + ".mat");

    /// <summary>Finds or makes a material, and leaves its settings to the caller.</summary>
    public static Material Make(string name, string shader)
    {
        Material material = Load(name);
        if (material == null)
        {
            material = new Material(Shader.Find(shader));
            AssetDatabase.CreateAsset(material, FOLDER + name + ".mat");
        }
        material.shader = Shader.Find(shader);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Material Flash(string name, Color color, float amount)
    {
        Material material = Make("Flash_" + name, STYLIZED);
        material.SetColor("_FlashColor", color);
        material.SetFloat("_FlashAmount", amount);
        return material;
    }

    // A resting color, lit like any other surface and never glowing.
    private static Material Tint(string name, Color color)
    {
        Material material = Make("Tint_" + name, STYLIZED);
        material.SetColor("_BaseColor", color);
        return material;
    }

    /// <summary>The same walk as the figure's own material, so it never skips a step while it flashes.</summary>
    public static Material Walking(Material material, int walk)
    {
        bool isSquad = walk == 1;
        material.SetFloat("_Walk", walk);
        material.SetFloat("_StepLength", isSquad ? 1.9f : 0.8f);
        material.SetFloat("_Swing", isSquad ? 0.7f : 0.5f);
        material.SetFloat("_Bob", isSquad ? 0.07f : 0.05f);
        material.SetFloat("_Sway", isSquad ? 0f : 0.16f);
        return material;
    }

    private static void Ring(string name, Color color) => Effect("Ring_" + name, color, BLEND_COVER, false, true);

    private static Material Effect(string name, Color color, int blend, bool isRound, bool fadesWithScale)
    {
        Material material = Make(name, EFFECT);
        material.SetColor("_BaseColor", color);
        material.SetFloat("_DstBlend", blend);
        material.SetFloat("_Round", isRound ? 1f : 0f);
        material.SetFloat("_FadeWithScale", fadesWithScale ? 1f : 0f);
        return material;
    }

    // Yellow-hot at the barrel, orange further out (any brighter and tonemapping turns it white), with a long tongue forward and uneven spikes to the sides. The barrel points along Z.
    private static Mesh MuzzleMesh()
    {
        Color hot = new Color(1f, 0.72f, 0.3f, 1f), flame = new Color(1f, 0.24f, 0.02f, 0.9f), smoke = new Color(0.7f, 0.06f, 0f, 0f);
        var points = new List<Vector3>();
        var colors = new List<Color>();
        var triangles = new List<int>();

        void Tongue(Vector3 direction, Vector3 side, float length, float width, float bulge)
        {
            int first = points.Count;
            points.AddRange(new[] { -direction * 0.05f, direction * (length * bulge) - side * width, direction * length, direction * (length * bulge) + side * width, direction * (length * bulge * 0.9f) });
            colors.AddRange(new[] { hot, flame, smoke, flame, hot });
            triangles.AddRange(new[] { first, first + 1, first + 4, first, first + 4, first + 3, first + 1, first + 2, first + 4, first + 4, first + 2, first + 3 });
        }

        for (int i = 0; i < 3; i++) Tongue(Vector3.forward, Quaternion.Euler(0f, 0f, i * 60f) * Vector3.right, 1.25f, 0.17f, 0.32f);
        float[] lengths = { 0.62f, 0.4f, 0.55f, 0.36f, 0.5f };
        for (int i = 0; i < lengths.Length; i++)
        {
            Quaternion around = Quaternion.Euler(0f, 0f, i * 72f);
            Vector3 direction = around * new Vector3(0.84f, 0f, 0.54f);
            Tongue(direction, around * Vector3.up, lengths[i], 0.09f, 0.35f);
            Tongue(direction, Vector3.Cross(direction, around * Vector3.up), lengths[i], 0.09f, 0.35f);
        }

        var mesh = new Mesh();
        mesh.SetVertices(points);
        mesh.SetColors(colors);
        mesh.SetUVs(0, points.ConvertAll(_ => new Vector2(0.5f, 0.5f)));
        mesh.SetNormals(points.ConvertAll(_ => Vector3.up));
        mesh.SetTriangles(triangles, 0);
        return mesh;
    }
}
