using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>What every sector of the campaign shares: how its stages become meshes and looks, and the ground they stand on.</summary>
public static class SectorArt
{
    public const float LENGTH = 25f, HALF = LENGTH * 0.5f, ROAD = 5f, TILE = 50f;
    public const int PIECES = 8;
    private const string MESHES = "Assets/Prefabs/Roadside/";
    public static readonly Color DIRT = new Color(0.41f, 0.35f, 0.28f), GRASS = new Color(0.33f, 0.38f, 0.2f), DRY = new Color(0.5f, 0.45f, 0.27f);
    public static readonly Color LEAVES = new Color(0.25f, 0.34f, 0.17f), CONCRETE = new Color(0.47f, 0.46f, 0.44f), SAND = new Color(0.45f, 0.36f, 0.28f), ASPHALT = new Color(0.3f, 0.31f, 0.33f);
    public static readonly Color[] WALLS = { new Color(0.5f, 0.5f, 0.45f), new Color(0.35f, 0.43f, 0.46f), new Color(0.52f, 0.44f, 0.32f), new Color(0.4f, 0.45f, 0.36f), new Color(0.5f, 0.38f, 0.33f) };
    public static readonly Color[] ROOFS = { new Color(0.26f, 0.25f, 0.27f), new Color(0.34f, 0.23f, 0.19f), new Color(0.24f, 0.29f, 0.31f) };
    public static readonly Color[] CARS = { new Color(0.28f, 0.4f, 0.46f), new Color(0.5f, 0.48f, 0.43f), new Color(0.42f, 0.2f, 0.16f), new Color(0.3f, 0.36f, 0.26f), new Color(0.5f, 0.4f, 0.22f) };

    /// <summary>How one biome is built. Stage numbers are campaign stages, and a lot is one side of one piece.</summary>
    public class Sector
    {
        public string name, biome;
        public int first, last;
        public Func<int, BiomeLook> light;
        public Func<int, MeshKit> ground, divider;
        /// <summary>Kit, stage, side (-1 is left) and lot.</summary>
        public Action<MeshKit, int, int, int> build;
        public Func<int, int, bool> canTurn;
        public Func<int, Material> roadside = _ => Plain();
    }

    /// <summary>All stages of a biome, or only one of them.</summary>
    public static BiomeData Generate(Sector sector, StringBuilder log, int onlyStage = 0)
    {
        Directory.CreateDirectory(MESHES);
        var biome = AssetDatabase.LoadAssetAtPath<BiomeData>($"Assets/GameData/Biomes/{sector.biome}.asset");
        int count = sector.last - sector.first + 1;
        if (biome.looks.Length != count) Array.Resize(ref biome.looks, count);
        for (int stage = sector.first; stage <= sector.last; stage++)
        {
            if (onlyStage != 0 && stage != onlyStage) continue;
            BiomeLook look = sector.light(stage);
            look.firstStage = stage;
            look.groundMesh = Save(log, $"{sector.name}{stage}_Ground", sector.ground(stage));
            look.dividerMesh = Save(log, $"{sector.name}{stage}_Divider", sector.divider(stage));
            look.groundMaterial = look.dividerMaterial = Plain();
            look.roadsideMaterial = sector.roadside(stage);
            look.roadsideLength = LENGTH;
            look.roadside = new RoadsidePiece[PIECES];
            for (int i = 0; i < PIECES; i++)
            {
                var kit = new MeshKit(1000 * stage + i) { ShadeReach = 1f };
                for (int side = -1; side <= 1; side += 2)
                {
                    // Left and right show different places, never the same one, and every place comes up on both sides.
                    int lot = side < 0 ? i : (i * 3 + 3) % PIECES;
                    kit.Limb(0f).At(Vector3.zero);
                    sector.build(kit, stage, side, lot);
                }
                look.roadside[i] = new RoadsidePiece { mesh = Save(log, $"{sector.name}{stage}_{i}", kit), canTurn = sector.canTurn(stage, i) };
            }
            biome.looks[stage - sector.first] = look;
        }
        EditorUtility.SetDirty(biome);
        AssetDatabase.SaveAssets();
        return biome;
    }

    /// <summary>The material of all ground, and of scenery where nothing shines.</summary>
    public static Material Plain() => Scenery("Roadside", Color.black);

    /// <summary>Scenery whose glow mask shines in this color. Values above 1 bloom.</summary>
    public static Material Scenery(string name, Color glow)
    {
        Material material = CombatArt.Make(name, CombatArt.STYLIZED);
        material.SetFloat("_Rim", 0f);
        material.SetColor("_GlowColor", glow);
        return material;
    }

    public static Mesh Save(StringBuilder log, string name, MeshKit kit)
    {
        var clock = Stopwatch.StartNew();
        string path = MESHES + name + ".asset";
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (mesh == null)
        {
            mesh = new Mesh { name = name };
            AssetDatabase.CreateAsset(mesh, path);
        }
        SetReadable(mesh, true);
        kit.Bake(mesh, Matrix4x4.identity, false, true);
        mesh.UploadMeshData(false);
        SetReadable(mesh, false); // The player only needs the copy on the graphics card.
        EditorUtility.SetDirty(mesh);
        log.AppendLine($"{name}: {kit.TriangleCount} triangles, {mesh.vertexCount} corners, {clock.ElapsedMilliseconds} ms");
        return mesh;
    }

    public static void SetReadable(Mesh mesh, bool isReadable)
    {
        var saved = new SerializedObject(mesh);
        saved.FindProperty("m_IsReadable").boolValue = isReadable;
        saved.ApplyModifiedPropertiesWithoutUndo();
    }

    // Takes the sun as it should look. The light in the scene has a warm filter, so that is divided out first.
    public static BiomeLook Look(Color sun, float strength, Vector3 angles, Color ambient, Color fog, Color rim)
    {
        Color filter = Mathf.CorrelatedColorTemperatureToRGB(ArtReview.SUN_KELVIN), wanted = sun.linear;
        var light = new Color(wanted.r / filter.r, wanted.g / filter.g, wanted.b / filter.b);
        float brightest = light.maxColorComponent;
        return new BiomeLook
        {
            lightColor = new Color(light.r / brightest, light.g / brightest, light.b / brightest).gamma, lightIntensity = strength * brightest,
            lightAngles = angles, ambientColor = ambient, fogColor = fog, rimColor = rim
        };
    }

    // Road
    #region
    // A spot on the tile, squeezed along Z because the tile is stretched.
    public static void Flat(MeshKit kit, float x, float z, float radius, Color color)
    {
        var rim = new Vector3[6];
        for (int i = 0; i < rim.Length; i++)
        {
            float angle = i * 2f * Mathf.PI / rim.Length, reach = radius * kit.Range(0.7f, 1.2f);
            rim[i] = new Vector3(x + Mathf.Cos(angle) * reach, 0.005f, z + Mathf.Sin(angle) * reach / 5f);
        }
        kit.Paint(color).Patch(Vector3.up, rim);
    }

    public static void Crack(MeshKit kit, Color color)
    {
        float x = kit.Range(-4.4f, 4.4f), z = kit.Range(-4.7f, 4.2f);
        kit.Paint(color);
        for (int part = 0; part < 4; part++)
        {
            float nextX = x + kit.Range(-0.55f, 0.55f), nextZ = z + kit.Range(0.05f, 0.14f), wide = 0.05f * (1f - part * 0.2f);
            kit.Patch(Vector3.up, new Vector3(x - wide, 0.008f, z), new Vector3(nextX - wide * 0.8f, 0.008f, nextZ), new Vector3(nextX + wide * 0.8f, 0.008f, nextZ), new Vector3(x + wide, 0.008f, z));
            x = nextX;
            z = nextZ;
        }
    }

    /// <summary>Paint that has worn off in places, in meters. A double line, or dashes.</summary>
    public static void Dashes(MeshKit kit, Color paint, float worn, bool isDouble = false)
    {
        const float PERIOD = 6.25f, PART = 0.5f;
        for (float z = -TILE * 0.5f; z < TILE * 0.5f - 0.01f; z += PART)
        {
            if (!isDouble && Mathf.Repeat(z + TILE, PERIOD) >= 3f || kit.Range(0f, 1f) < worn) continue;
            for (int side = -1; side <= (isDouble ? 1 : -1); side += 2)
            {
                float x = isDouble ? side * 0.14f : 0f, wide = isDouble ? 0.07f : 0.11f;
                kit.Paint(kit.Vary(paint, 0.09f)).Patch(Vector3.up, new Vector3(x - wide, 0f, z), new Vector3(x - wide, 0f, z + PART), new Vector3(x + wide, 0f, z + PART), new Vector3(x + wide, 0f, z));
            }
        }
    }
    #endregion

    // Roadside
    #region
    /// <summary>
    /// Ground strips away from the road. The first and last rows match in every piece of a stage and on both sides, so the
    /// pieces join in any order and also turned around.
    /// </summary>
    public static void Terrain(MeshKit kit, int side, float[] across, float[] height, Color[] from, Color[] to, float rough)
    {
        const int STEPS = 6;
        kit.At(Vector3.zero);
        var ground = new Vector3[across.Length, STEPS + 1];
        for (int i = 0; i < across.Length; i++)
        {
            for (int step = 0; step <= STEPS; step++)
            {
                bool isFixed = step == 0 || step == STEPS || i == 0 || i == across.Length - 1;
                float push = isFixed ? 0f : kit.Range(-1f, 1f) * rough * Mathf.Min(across[i] - across[i - 1], across[i + 1] - across[i]) * 0.3f, lift = isFixed || across[i] < 8f ? 0f : kit.Range(-0.12f, 0.12f) * rough;
                ground[i, step] = new Vector3(side * (across[i] + push), height[i] + lift, (step / (float)STEPS - 0.5f) * LENGTH);
            }
        }
        for (int i = 0; i < across.Length - 1; i++)
        {
            for (int step = 0; step < STEPS; step++)
            {
                Color color = Color.Lerp(from[i], to[i], kit.Range(0f, 1f)) * kit.Range(0.93f, 1.06f);
                kit.Paint(color).Patch(Vector3.up, ground[i, step], ground[i, step + 1], ground[i + 1, step + 1]);
                kit.Paint(color * kit.Range(0.95f, 1.05f)).Patch(Vector3.up, ground[i, step], ground[i + 1, step + 1], ground[i + 1, step]);
            }
        }
    }

    // Puts a thing beside the road with its front toward it. Turn swings it from there.
    public static void Stand(MeshKit kit, int side, float x, float y, float z, float turn = 0f, float tilt = 0f) => kit.At(new Vector3(side * x, y, z), new Vector3(0f, -90f * side + turn, tilt));

    public static void Trees(MeshKit kit, int side, float near, float far, float ground, int count, Color leaves, float dead = 0.25f)
    {
        for (int i = 0; i < count; i++)
        {
            Stand(kit, side, kit.Range(near, far), ground, (i + kit.Range(0.2f, 0.8f)) * LENGTH / count - HALF, kit.Range(0f, 360f));
            if (kit.Range(0f, 1f) < dead) SceneryKit.DeadTree(kit, kit.Range(4f, 6f));
            else SceneryKit.Tree(kit, kit.Range(4.5f, 7f), leaves);
        }
        kit.At(Vector3.zero);
    }

    public static void Tufts(MeshKit kit, int side, float near, float far, float ground, int count, float high, Color color)
    {
        kit.At(Vector3.zero);
        for (int i = 0; i < count; i++) SceneryKit.Tuft(kit, new Vector3(side * kit.Range(near, far), ground, kit.Range(-12.2f, 12.2f)), high, color);
    }

    public static Color Pick(MeshKit kit, Color[] colors) => colors[Mathf.Min(colors.Length - 1, (int)(kit.Range(0f, 1f) * colors.Length))];

    // Kerb and sidewalk along the whole piece.
    public static void Sidewalk(MeshKit kit, int side, float to, Color color)
    {
        kit.At(Vector3.zero).Paint(color * 1.1f).Slab(side * 5.12f, 0.05f, 0f, 0.3f, 0.2f, LENGTH);
        const int SLABS = 10;
        for (int i = 0; i < SLABS; i++)
        {
            float from = i * LENGTH / SLABS - HALF, end = from + LENGTH / SLABS;
            kit.Paint(kit.Vary(color, 0.08f) * (kit.Range(0f, 1f) < 0.15f ? 0.8f : 1f)).Patch(Vector3.up, new Vector3(side * 5.27f, 0.13f, from), new Vector3(side * 5.27f, 0.13f, end), new Vector3(side * to, 0.13f, end), new Vector3(side * to, 0.13f, from));
        }
    }

    // The arm points along the road, never over it.
    public static void LampPost(MeshKit kit, int side, float z, float fall)
    {
        kit.At(new Vector3(side * 13f, -0.15f, z), new Vector3(0f, 0f, -side * fall));
        kit.Paint(SceneryKit.STEEL * 0.8f).Bone(Vector3.zero, new Vector3(0f, 8f, 0f), 0.14f, 0.09f, 6).Bone(new Vector3(0f, 7.9f, 0f), new Vector3(0f, 8.3f, -1.9f), 0.08f, 0.06f, 4);
        kit.Paint(SceneryKit.STEEL * 0.6f).Slab(0f, 8.3f, -2.2f, 0.4f, 0.16f, 1f);
        kit.At(Vector3.zero);
    }
    #endregion
}
