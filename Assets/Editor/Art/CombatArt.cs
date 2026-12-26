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
            (FlashState.HitWalking, Walking(Flash("Hit_Walking", new Color(1f, 0.93f, 0.88f), 0.95f), 2), Walking(Flash("Hit_Walking_Soft", new Color(0.75f, 0.74f, 0.7f), 0.45f), 2)),
            (FlashState.Lunge, Walking(Flash("Lunge", new Color(1f, 0.72f, 0.08f), 0.85f), 2), Walking(Flash("Lunge_Soft", new Color(0.8f, 0.55f, 0.12f), 0.55f), 2)),
            (FlashState.Hurt, Walking(Flash("Hurt", new Color(1f, 0.12f, 0.08f), 0.9f), 1), Walking(Flash("Hurt_Soft", new Color(0.65f, 0.12f, 0.1f), 0.55f), 1)),
            (FlashState.Immune, Walking(Flash("Immune", new Color(1f, 0.82f, 0.3f), 0.75f), 1), Walking(Flash("Immune_Soft", new Color(0.8f, 0.66f, 0.3f), 0.45f), 1)),
            (FlashState.GateLocked, Tint("Gate_Locked", new Color(0.25f, 0.25f, 0.27f)), null),
            (FlashState.RescueLocked, Tint("Rescue_Locked", new Color(0.45f, 0.45f, 0.48f)), null),
            (FlashState.RescueLost, Tint("Rescue_Lost", new Color(0.3f, 0.08f, 0.08f)), null),
            // Only a tint, so the body stays readable under it. The pose says the rest.
            (FlashState.Vulnerable, Striding(Flash("Boss_Vulnerable", new Color(1f, 0.72f, 0.1f), 0.13f)), null),
            (FlashState.Barricaded, Striding(Flash("Boss_Barricaded", new Color(0.3f, 0.42f, 0.55f), 0.2f)), null),
            (FlashState.Channeling, Striding(Flash("Boss_Channeling", new Color(1f, 0.1f, 0.6f), 0.08f)), null),
            (FlashState.HitBoss, Striding(Flash("Hit_Boss", new Color(1f, 0.93f, 0.88f), 0.7f)), Striding(Flash("Hit_Boss_Soft", new Color(0.75f, 0.74f, 0.7f), 0.35f)))
        };
        Striding(Make("Boss", STYLIZED)).SetFloat("_Gradient", 0.25f);

        var palette = AssetDatabase.LoadAssetAtPath<FlashPalette>(PALETTE);
        if (palette == null)
        {
            palette = ScriptableObject.CreateInstance<FlashPalette>();
            AssetDatabase.CreateAsset(palette, PALETTE);
        }
        palette.bloodMaterial = Effect("Blood", Color.white, BLEND_COVER, true, false);
        palette.sparkMaterial = Effect("Spark", new Color(4f, 2.2f, 0.7f), BLEND_ADD, true, false);
        palette.shieldMaterial = Effect("Shield", new Color(0.24f, 0.56f, 1f), BLEND_COVER, false, true);
        palette.shieldPieceMaterial = Effect("ShieldPiece", Color.white, BLEND_COVER, false, false);
        ReadabilityArtGenerator.SaveMesh("ShieldPiece", PieceMesh());
        palette.shieldCell = AssetDatabase.LoadAssetAtPath<Mesh>(ReadabilityArtGenerator.MESH_FOLDER + "ShieldPiece.asset");
        ReadabilityArtGenerator.SaveMesh("BlueShield", BluePane());
        DressShield(AssetDatabase.LoadAssetAtPath<Mesh>(ReadabilityArtGenerator.MESH_FOLDER + "BlueShield.asset"), palette.shieldMaterial);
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

        Ring("Riflemen", GateArt.LEAF);
        Ring("Damage", GateArt.COBALT);
        Ring("Shield", GateArt.CYAN);
        Ring("Overdrive", GateArt.ORANGE);
        Ring("Reset", GateArt.VIOLET);
        Ring("Scrap", GateArt.GOLD);
        Ring("Scream", new Color(1f, 0.1f, 0.6f));

        Effect("MuzzleFlash", new Color(1.7f, 1.45f, 1.2f), BLEND_ADD, false, false);
        ReadabilityArtGenerator.SaveMesh("MuzzleFlash", MuzzleMesh());
        DressBullet(Effect("Tracer", new Color(1.25f, 1.1f, 0.85f), BLEND_COVER, false, false), Effect("Tracer_Piercing", new Color(1.7f, 0.75f, 0.35f), BLEND_COVER, false, false));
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
        material.SetFloat("_StepLength", isSquad ? 1.9f : 0.7f);
        material.SetFloat("_Swing", isSquad ? 0.7f : 0.6f);
        material.SetFloat("_Bob", isSquad ? 0.07f : 0.05f);
        material.SetFloat("_Sway", 0f);
        return material;
    }

    // The stride of a giant. BossPose moves the body, so the shader leaves it alone. Eyes and embers glow in their own paint.
    private static Material Striding(Material material)
    {
        Walking(material, 2);
        material.SetFloat("_StepLength", 2.4f);
        material.SetFloat("_Bob", 0f);
        material.SetColor("_GlowColor", new Color(1.6f, 1.6f, 1.6f));
        material.SetFloat("_GlowPaint", 1f);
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

    // Only what is seen of the bullet. Its hitbox stays as it is.
    private static void DressBullet(Material normal, Material piercing)
    {
        const string PREFAB = "Assets/Prefabs/Bullet.prefab";
        ReadabilityArtGenerator.SaveMesh("Tracer", TracerMesh());
        GameObject bullet = PrefabUtility.LoadPrefabContents(PREFAB);
        Transform streak = bullet.transform.Find("Visual");
        streak.localScale = Vector3.one;
        streak.GetComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(ReadabilityArtGenerator.MESH_FOLDER + "Tracer.asset");
        var view = streak.GetComponent<MeshRenderer>();
        view.sharedMaterial = normal;
        view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        view.receiveShadows = false;
        var saved = new SerializedObject(bullet.GetComponent<BulletLogic>());
        saved.FindProperty("normalMaterial").objectReferenceValue = normal;
        saved.FindProperty("piercingMaterial").objectReferenceValue = piercing;
        saved.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(bullet, PREFAB);
        PrefabUtility.UnloadPrefabContents(bullet);
    }

    // One meter long with its head at 0: a hot core in a wider orange glow, both thinning out toward the tail. Crossed blades, so
    // it has a width from every side.
    private static Mesh TracerMesh()
    {
        var points = new List<Vector3>();
        var colors = new List<Color>();
        var triangles = new List<int>();
        void Blade(Vector3 side, float width, Color head, Color tail)
        {
            int first = points.Count;
            points.AddRange(new[] { Vector3.zero, Vector3.back * 0.1f + side * width, Vector3.back * 0.1f - side * width, Vector3.back });
            colors.AddRange(new[] { head, head, head, tail });
            triangles.AddRange(new[] { first, first + 1, first + 2, first + 1, first + 3, first + 2 });
        }
        for (int i = 0; i < 3; i++)
        {
            Vector3 side = Quaternion.Euler(0f, 0f, i * 60f) * Vector3.right;
            Blade(side, 0.13f, new Color(1f, 0.42f, 0.06f, 0.55f), new Color(1f, 0.2f, 0.02f, 0f));
        }
        for (int i = 0; i < 3; i++)
        {
            Vector3 side = Quaternion.Euler(0f, 0f, i * 60f) * Vector3.right;
            Blade(side, 0.055f, new Color(1f, 0.93f, 0.7f, 1f), new Color(1f, 0.6f, 0.15f, 0.1f));
        }
        var mesh = new Mesh();
        mesh.SetVertices(points);
        mesh.SetColors(colors);
        mesh.SetUVs(0, points.ConvertAll(_ => new Vector2(0.5f, 0.5f)));
        mesh.SetNormals(points.ConvertAll(_ => Vector3.up));
        mesh.SetTriangles(triangles, 0);
        return mesh;
    }

    private static void DressShield(Mesh mesh, Material material)
    {
        const string PREFAB = "Assets/Prefabs/Shield_Visual.prefab";
        GameObject shield = PrefabUtility.LoadPrefabContents(PREFAB);
        shield.transform.localPosition = Vector3.zero;
        shield.transform.localScale = Vector3.one;
        if (shield.GetComponent<ShieldWall>() == null) shield.AddComponent<ShieldWall>();
        shield.GetComponent<MeshFilter>().sharedMesh = mesh;
        var view = shield.GetComponent<MeshRenderer>();
        view.sharedMaterial = material;
        view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        view.receiveShadows = false;
        PrefabUtility.SaveAsPrefabAsset(shield, PREFAB);
        PrefabUtility.UnloadPrefabContents(shield);
    }

    /// <summary>
    /// A plain, curved pane of light. Everything about it is soft: a little stronger at the foot and near the top, clear in the
    /// middle, and gone at the sides. No cells, lines or signs, which made the first one look like science fiction.
    /// </summary>
    private static Mesh BluePane()
    {
        const int ACROSS = 28, UP = 14;
        const float FOOT = 0.04f;
        var points = new List<Vector3>();
        var colors = new List<Color32>();
        var triangles = new List<int>();
        for (int j = 0; j <= UP; j++)
        for (int i = 0; i <= ACROSS; i++)
        {
            float u = i * 2f / ACROSS - 1f, v = j / (float)UP;
            float high = ShieldWall.HEIGHT * (1f - 0.22f * Mathf.Pow(Mathf.Abs(u), 3f)); // Rounded shoulders instead of corners.
            points.Add(ShieldWall.Bend(new Vector3(u * ShieldWall.HALF_WIDTH, FOOT + v * high, 0f)));
            float body = 0.3f + 0.4f * Mathf.Pow(1f - v, 3f) + 0.7f * Mathf.Exp(-Mathf.Pow((v - 0.86f) / 0.1f, 2f));
            float edge = Mathf.SmoothStep(0f, 1f, (1f - v) / 0.14f) * Mathf.SmoothStep(0f, 1f, v / 0.16f + 0.1f) * Mathf.SmoothStep(0f, 1f, (1f - Mathf.Abs(u)) / 0.42f);
            colors.Add(new Color(1f, 1f, 1f, Mathf.Clamp01(body * edge)));
            if (i == ACROSS || j == UP) continue;
            int at = j * (ACROSS + 1) + i;
            triangles.AddRange(new[] { at, at + ACROSS + 1, at + 1, at + 1, at + ACROSS + 1, at + ACROSS + 2 });
        }
        var mesh = new Mesh();
        mesh.SetVertices(points);
        mesh.SetColors(colors);
        mesh.SetUVs(0, points.ConvertAll(_ => new Vector2(0.5f, 0.5f)));
        mesh.SetTriangles(triangles, 0);
        return mesh;
    }

    // A long, uneven sliver, brighter along one side. Bytes, because particles read a mesh's colors as bytes.
    private static Mesh PieceMesh()
    {
        Vector3[] rim = { new Vector3(-0.06f, -0.2f, 0f), new Vector3(0.05f, -0.12f, 0f), new Vector3(0.085f, 0.06f, 0f), new Vector3(0.015f, 0.22f, 0f), new Vector3(-0.07f, 0.05f, 0f) };
        float[] light = { 0.55f, 0.75f, 1f, 1f, 0.6f };
        var mesh = new Mesh { vertices = rim, triangles = new[] { 0, 4, 3, 0, 3, 2, 0, 2, 1 } };
        mesh.SetColors(System.Array.ConvertAll(light, share => (Color32)new Color(1f, 1f, 1f, share)));
        mesh.uv = System.Array.ConvertAll(rim, _ => new Vector2(0.5f, 0.5f));
        mesh.normals = System.Array.ConvertAll(rim, _ => Vector3.back);
        return mesh;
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
