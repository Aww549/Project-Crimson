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
        palette.shieldMaterial = Effect("Shield", new Color(0.3f, 0.85f, 1f), BLEND_COVER, false, true);
        palette.shieldPieceMaterial = Effect("ShieldPiece", Color.white, BLEND_COVER, false, false);
        ReadabilityArtGenerator.SaveMesh("ShieldPiece", PieceMesh());
        palette.shieldCell = AssetDatabase.LoadAssetAtPath<Mesh>(ReadabilityArtGenerator.MESH_FOLDER + "ShieldPiece.asset");
        var shield = new MeshKit(77) { Wear = 0.09f, ShadeReach = 0.35f };
        ScrapShield(shield);
        DressShield(SectorArt.Save(new System.Text.StringBuilder(), ReadabilityArtGenerator.MESH_FOLDER, "ScrapShield", shield, Matrix4x4.identity, true, true));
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

    private static void DressShield(Mesh mesh)
    {
        const string PREFAB = "Assets/Prefabs/Shield_Visual.prefab";
        GameObject shield = PrefabUtility.LoadPrefabContents(PREFAB);
        shield.transform.localPosition = Vector3.zero;
        shield.transform.localScale = Vector3.one;
        if (shield.GetComponent<ShieldWall>() == null) shield.AddComponent<ShieldWall>();
        shield.GetComponent<MeshFilter>().sharedMesh = mesh;
        var view = shield.GetComponent<MeshRenderer>();
        view.sharedMaterial = Load("Gate"); // Painted steel in daylight, as every gate.
        view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        view.receiveShadows = true;
        PrefabUtility.SaveAsPrefabAsset(shield, PREFAB);
        PrefabUtility.UnloadPrefabContents(shield);
    }

    // The squad sees it from behind and above, so frame, straps and rims carry it. As wide as ShieldWall says, and lower than the
    // pistol that fires over it. The blue on its rim is the blue of the gate it comes from.
    private static void ScrapShield(MeshKit kit)
    {
        Color steel = new Color(0.42f, 0.45f, 0.5f), dark = new Color(0.24f, 0.25f, 0.28f), rust = new Color(0.55f, 0.32f, 0.2f), door = new Color(0.34f, 0.57f, 0.57f), hazard = new Color(0.95f, 0.72f, 0.2f), blue = new Color(0.16f, 0.62f, 0.95f);
        void Section(float x) => kit.At(ShieldWall.Bend(new Vector3(x, 0f, 0f)), new Vector3(-7f, x * 13.5f, 0f));
        void Rim(float wide, float y) => kit.Paint(blue, 0.45f).Slab(0f, y, 0f, wide, 0.075f, 0.13f);

        // The left door of a small car, its window open.
        Section(-1.08f);
        kit.Paint(door).Box(new Vector3(0f, 0.42f, 0f), new Vector3(1.04f, 0.6f, 0.11f), 0.03f);
        kit.Paint(door * 0.72f).Box(new Vector3(0f, 0.4f, -0.07f), new Vector3(0.82f, 0.4f, 0.04f), 0.02f);
        kit.Paint(dark).Slab(0.25f, 0.55f, -0.1f, 0.2f, 0.05f, 0.04f);
        foreach (float x in new[] { -0.47f, 0.47f }) kit.Paint(door * 0.9f).Slab(x, 0.88f, 0f, 0.09f, 0.4f, 0.09f);
        kit.Paint(door * 1.08f).Slab(0f, 1.09f, 0f, 1.03f, 0.1f, 0.1f);
        kit.Paint(rust).Slab(-0.36f, 0.24f, -0.062f, 0.26f, 0.16f, 0.02f);
        Rim(0.98f, 1.17f);

        // Two steel plates in the middle, with a slit to look through.
        Section(0f);
        kit.Paint(steel).Box(new Vector3(0f, 0.45f, 0.02f), new Vector3(1.14f, 0.68f, 0.08f), 0.02f);
        kit.Paint(steel * 0.86f).Box(new Vector3(0f, 1.04f, 0.02f), new Vector3(1.14f, 0.24f, 0.08f), 0.02f);
        foreach (float x in new[] { -0.52f, 0f, 0.52f }) kit.Paint(dark * 1.2f).Slab(x, 0.7f, -0.04f, 0.07f, 1f, 0.05f);
        for (int i = 0; i < 6; i++) kit.Paint(i % 2 == 0 ? hazard : dark).Slab(new Vector3(-0.43f + i * 0.172f, 1.05f, -0.035f), new Vector3(0.12f, 0.16f, 0.02f), new Vector3(0f, 0f, -18f));
        foreach (float x in new[] { -0.45f, -0.15f, 0.15f, 0.45f }) foreach (float y in new[] { 0.18f, 0.72f }) kit.Paint(steel * 1.35f).Slab(x, y, -0.035f, 0.05f, 0.05f, 0.03f);
        Rim(1.1f, 1.2f);

        // Corrugated iron, and half a stop sign that covers the hole in it.
        Section(1.1f);
        for (int i = 0; i < 9; i++) kit.Paint(kit.Vary(i % 3 == 1 ? rust * 1.15f : rust, 0.12f)).Bone(new Vector3(-0.46f + i * 0.115f, 0.1f, 0.02f), new Vector3(-0.46f + i * 0.115f, 1.08f + (i % 4 == 2 ? -0.07f : 0.02f), 0.02f), 0.066f, 0.066f, 5);
        kit.Paint(new Color(0.88f, 0.84f, 0.76f)).Lathe(new Vector3(-0.04f, 0.62f, -0.05f), new Vector3(-90f, 0f, 14f), Vector3.one, 8, false, new Vector2(0.37f, 0f), new Vector2(0.37f, 0.025f));
        kit.Paint(new Color(0.76f, 0.17f, 0.13f)).Lathe(new Vector3(-0.04f, 0.62f, -0.055f), new Vector3(-90f, 0f, 14f), Vector3.one, 8, false, new Vector2(0.32f, 0f), new Vector2(0.32f, 0.035f));
        kit.Paint(new Color(0.9f, 0.86f, 0.78f)).Slab(new Vector3(-0.04f, 0.62f, -0.096f), new Vector3(0.4f, 0.1f, 0.012f), new Vector3(0f, 0f, -9f));
        Rim(0.98f, 1.15f);

        // What carries it: two pipes, braces toward the squad, and a small wheel at each end.
        kit.At(Vector3.zero);
        foreach (float y in new[] { 0.16f, 0.74f }) for (int i = 0; i < 6; i++) kit.Paint(dark * 1.5f).Bone(ShieldWall.Bend(new Vector3(-1.62f + i * 0.54f, y, 0f)) + Vector3.back * 0.11f, ShieldWall.Bend(new Vector3(-1.08f + i * 0.54f, y, 0f)) + Vector3.back * 0.11f, 0.042f, 0.042f, 5);
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 top = ShieldWall.Bend(new Vector3(side * 0.62f, 0.74f, 0f)) + Vector3.back * 0.12f, foot = new Vector3(side * 0.66f, 0.07f, -0.62f), wheel = ShieldWall.Bend(new Vector3(side * 1.6f, 0.17f, 0f)) + Vector3.back * 0.13f;
            kit.Paint(steel * 0.9f).Bone(top, foot, 0.036f, 0.036f, 5).Slab(foot, new Vector3(0.16f, 0.06f, 0.24f));
            kit.Paint(new Color(0.1f, 0.1f, 0.11f)).Tube(wheel - Vector3.right * 0.05f, wheel + Vector3.right * 0.05f, 0.17f, 0.17f, 10);
            kit.Paint(steel * 1.2f).Tube(wheel - Vector3.right * 0.075f, wheel + Vector3.right * 0.075f, 0.07f, 0.07f, 6);
        }
    }

    // A bent bit of plate with a bolt still in it. Shaded in its own colors, because particles have no light. Bytes, because
    // particles read a mesh's colors as bytes.
    private static Mesh PieceMesh()
    {
        Vector3[] rim = { new Vector3(-0.2f, -0.13f, 0f), new Vector3(0.05f, -0.19f, 0.03f), new Vector3(0.22f, -0.05f, 0f), new Vector3(0.16f, 0.16f, -0.05f), new Vector3(-0.06f, 0.2f, 0f), new Vector3(-0.23f, 0.07f, 0.04f) };
        Vector3 thick = new Vector3(0f, 0f, 0.022f);
        var points = new List<Vector3>();
        var colors = new List<Color32>();
        var triangles = new List<int>();
        void Face(float light, params Vector3[] corners)
        {
            int first = points.Count;
            foreach (Vector3 corner in corners)
            {
                points.Add(corner);
                colors.Add(new Color(light, light, light, 1f));
            }
            for (int i = 1; i < corners.Length - 1; i++) triangles.AddRange(new[] { first, first + i, first + i + 1 });
        }
        for (int i = 0; i < rim.Length; i++)
        {
            Vector3 a = rim[i], b = rim[(i + 1) % rim.Length];
            Face(0.72f + 0.09f * (i % 4), Vector3.zero + thick, a + thick, b + thick);
            Face(0.5f + 0.07f * (i % 3), Vector3.zero - thick, b - thick, a - thick);
            Face(1f, a - thick, b - thick, b + thick, a + thick);
        }
        var mesh = new Mesh();
        mesh.SetVertices(points);
        mesh.SetColors(colors);
        mesh.SetUVs(0, points.ConvertAll(_ => new Vector2(0.5f, 0.5f)));
        mesh.SetNormals(points.ConvertAll(_ => Vector3.back));
        mesh.SetTriangles(triangles, 0);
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
