using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// The Outskirts, one day's journey away from Sanctuary: camp road in the morning, first houses, the neighborhood at noon,
/// the strip in the afternoon, and the on-ramp at sunset. Builds ground, divider, light and eight roadside pieces per stage.
/// </summary>
public static class OutskirtsArt
{
    private const string MESHES = "Assets/Prefabs/Roadside/", BIOME = "Assets/GameData/Biomes/Biome_Outskirts.asset";
    private const float LENGTH = 25f, HALF = LENGTH * 0.5f, ROAD = 5f, TILE = 50f;
    private const int PIECES = 8, ENDLESS_STAGE = 3;

    private static readonly Color DIRT = new Color(0.41f, 0.35f, 0.28f), GRASS = new Color(0.33f, 0.38f, 0.2f), DRY = new Color(0.5f, 0.45f, 0.27f), CROP = new Color(0.58f, 0.48f, 0.24f);
    private static readonly Color LEAVES = new Color(0.25f, 0.34f, 0.17f), CONCRETE = new Color(0.47f, 0.46f, 0.44f), SAND = new Color(0.45f, 0.36f, 0.28f), ASPHALT = new Color(0.3f, 0.31f, 0.33f);
    private static readonly Color[] WALLS = { new Color(0.5f, 0.5f, 0.45f), new Color(0.35f, 0.43f, 0.46f), new Color(0.52f, 0.44f, 0.32f), new Color(0.4f, 0.45f, 0.36f), new Color(0.5f, 0.38f, 0.33f) };
    private static readonly Color[] ROOFS = { new Color(0.26f, 0.25f, 0.27f), new Color(0.34f, 0.23f, 0.19f), new Color(0.24f, 0.29f, 0.31f) };
    private static readonly Color[] CARS = { new Color(0.28f, 0.4f, 0.46f), new Color(0.5f, 0.48f, 0.43f), new Color(0.42f, 0.2f, 0.16f), new Color(0.3f, 0.36f, 0.26f), new Color(0.5f, 0.4f, 0.22f) };

    [MenuItem("The Last Mile/Art/Generate Outskirts")]
    private static void Menu() => UnityEngine.Debug.Log(Generate());

    /// <summary>All five stages, or only one of them.</summary>
    public static string Generate(int onlyStage = 0)
    {
        Directory.CreateDirectory(MESHES);
        var log = new StringBuilder();
        Material scenery = CombatArt.Make("Roadside", CombatArt.STYLIZED);
        scenery.SetFloat("_Rim", 0f);

        var biome = AssetDatabase.LoadAssetAtPath<BiomeData>(BIOME);
        if (biome.looks.Length < 5) Array.Resize(ref biome.looks, 5);
        for (int stage = 1; stage <= 5; stage++)
        {
            if (onlyStage != 0 && stage != onlyStage) continue;
            BiomeLook look = Light(stage);
            look.firstStage = stage;
            look.groundMesh = Save(log, $"Outskirts{stage}_Ground", Ground(stage));
            look.dividerMesh = Save(log, $"Outskirts{stage}_Divider", Divider(stage));
            look.groundMaterial = look.dividerMaterial = look.roadsideMaterial = scenery;
            look.roadsideLength = LENGTH;
            look.roadside = new RoadsidePiece[PIECES];
            for (int i = 0; i < PIECES; i++)
            {
                var kit = new MeshKit(1000 * stage + i) { ShadeReach = 1f };
                Build(kit, stage, i);
                look.roadside[i] = new RoadsidePiece { mesh = Save(log, $"Outskirts{stage}_{i}", kit), canTurn = CanTurn(stage, i) };
            }
            biome.looks[stage - 1] = look;
        }
        biome.endlessStage = ENDLESS_STAGE;
        EditorUtility.SetDirty(biome);
        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    // Signs face the squad, and power poles stay on their side of the road.
    private static bool CanTurn(int stage, int i) => stage == 1 || stage == 3 || stage == 5 && i != 2 && i != 6;

    private static Mesh Save(StringBuilder log, string name, MeshKit kit)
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

    private static void SetReadable(Mesh mesh, bool isReadable)
    {
        var saved = new SerializedObject(mesh);
        saved.FindProperty("m_IsReadable").boolValue = isReadable;
        saved.ApplyModifiedPropertiesWithoutUndo();
    }

    // Light
    #region
    // The sun always stands behind the squad or beside it, so whatever comes at them is lit from the front.
    private static BiomeLook Light(int stage)
    {
        switch (stage)
        {
            case 1: // Clear, cool morning.
                return Look(new Color(1f, 0.93f, 0.8f), 2.1f, new Vector3(32f, 318f, 0f), new Color(0.46f, 0.54f, 0.66f), new Color(0.56f, 0.66f, 0.73f), new Color(0.5f, 0.5f, 0.45f));
            case 2: // Pale late morning.
                return Look(new Color(1f, 0.96f, 0.88f), 2.2f, new Vector3(46f, 326f, 0f), new Color(0.5f, 0.54f, 0.58f), new Color(0.64f, 0.66f, 0.64f), new Color(0.45f, 0.45f, 0.42f));
            case 3: // Hard midday sun: short black shadows under a bleached sky.
                return Look(new Color(1f, 0.97f, 0.9f), 2.7f, new Vector3(66f, 335f, 0f), new Color(0.38f, 0.42f, 0.5f), new Color(0.68f, 0.75f, 0.79f), new Color(0.5f, 0.5f, 0.46f));
            case 4: // Hot late afternoon.
                return Look(new Color(1f, 0.8f, 0.52f), 2.6f, new Vector3(31f, 316f, 0f), new Color(0.5f, 0.48f, 0.56f), new Color(0.82f, 0.64f, 0.43f), new Color(0.75f, 0.5f, 0.25f));
            default: // Red sunset. The red is in the sky, so the lane warnings still stand out on a cool road.
                return Look(new Color(1f, 0.68f, 0.48f), 2.1f, new Vector3(25f, 328f, 0f), new Color(0.45f, 0.47f, 0.64f), new Color(0.56f, 0.24f, 0.17f), new Color(0.9f, 0.42f, 0.2f));
        }
    }

    // Takes the sun as it should look. The light in the scene has a warm filter, so that is divided out first.
    private static BiomeLook Look(Color sun, float strength, Vector3 angles, Color ambient, Color fog, Color rim)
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
    #endregion

    // Road
    #region
    // The tile, 10 by 10 because its object is stretched to 50 meters. Always flat: stains, rings and warnings lie on it.
    private static MeshKit Ground(int stage)
    {
        var kit = new MeshKit(50 + stage) { Wear = 0f };
        Color road = stage == 1 ? DIRT : stage == 5 ? new Color(0.26f, 0.285f, 0.34f) : stage == 4 ? new Color(0.31f, 0.315f, 0.34f) : stage == 3 ? ASPHALT * 0.84f : ASPHALT;
        float[] across = { -5f, -4.6f, -3.55f, -3.05f, -1.95f, -1.45f, -0.35f, 0.35f, 1.45f, 1.95f, 3.05f, 3.55f, 4.6f, 5f };
        // Tires polish asphalt, but dig into dirt.
        float[] shade = stage == 1 ? new[] { 0.92f, 1.03f, 0.84f, 1.04f, 0.84f, 1.03f, 0.96f, 1.03f, 0.84f, 1.04f, 0.84f, 1.03f, 0.92f } : new[] { 0.78f, 0.95f, 1.06f, 0.98f, 1.06f, 0.97f, 0.93f, 0.97f, 1.06f, 0.98f, 1.06f, 0.95f, 0.78f };
        int steps = stage == 1 ? 32 : 24;
        float patched = stage == 1 ? 0f : stage == 5 ? 0.045f : 0.09f;
        for (int i = 0; i < across.Length - 1; i++)
        {
            for (int step = 0; step < steps; step++)
            {
                float from = step * 10f / steps - 5f, to = (step + 1) * 10f / steps - 5f;
                Color tone = road * (shade[i] * kit.Range(0.95f, 1.05f));
                if (kit.Range(0f, 1f) < patched) tone = road * kit.Range(0.76f, 0.88f);
                bool isEdge = i == 0 || i == across.Length - 2;
                if (isEdge && stage == 1) tone = Color.Lerp(DIRT, DRY, kit.Range(0.2f, 0.8f));
                if (isEdge && stage == 2 && kit.Range(0f, 1f) < 0.6f) tone = kit.Vary(SAND, 0.08f); // Broken away to the dirt.
                kit.Paint(tone).Patch(Vector3.up, new Vector3(across[i], 0f, from), new Vector3(across[i], 0f, to), new Vector3(across[i + 1], 0f, to), new Vector3(across[i + 1], 0f, from));
            }
        }
        if (stage == 1)
        {
            // Pebbles pressed into the ground, a hair above it.
            for (int i = 0; i < 70; i++) Flat(kit, kit.Range(-4.8f, 4.8f), kit.Range(-4.9f, 4.9f), kit.Range(0.05f, 0.13f), kit.Vary(DIRT * (i % 3 == 0 ? 0.7f : 1.18f), 0.08f));
            return kit;
        }
        for (int i = 0; i < (stage == 5 ? 9 : 15); i++) Crack(kit, road * 0.6f);
        if (stage == 4)
        {
            for (int i = 0; i < 16; i++) Flat(kit, kit.Range(-4.3f, 4.3f), kit.Range(-4.6f, 4.6f), kit.Range(0.3f, 0.75f), road * kit.Range(0.58f, 0.75f));
            for (int i = 0; i < 30; i++) Flat(kit, kit.Range(-4.8f, 4.8f), kit.Range(-4.8f, 4.8f), kit.Range(0.08f, 0.16f), kit.Vary(SceneryKit.PAPER * 0.8f, 0.15f));
        }
        return kit;
    }

    // A spot on the tile, squeezed along Z because the tile is stretched.
    private static void Flat(MeshKit kit, float x, float z, float radius, Color color)
    {
        var rim = new Vector3[6];
        for (int i = 0; i < rim.Length; i++)
        {
            float angle = i * 2f * Mathf.PI / rim.Length, reach = radius * kit.Range(0.7f, 1.2f);
            rim[i] = new Vector3(x + Mathf.Cos(angle) * reach, 0.005f, z + Mathf.Sin(angle) * reach / 5f);
        }
        kit.Paint(color).Patch(Vector3.up, rim);
    }

    private static void Crack(MeshKit kit, Color color)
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

    // In meters, 50 long, on an object 3 cm above the road.
    private static MeshKit Divider(int stage)
    {
        var kit = new MeshKit(80 + stage) { Wear = 0f };
        if (stage == 1)
        {
            const int STEPS = 40;
            float Edge(int step) => step % STEPS == 0 ? 0.36f : 0.36f + Mathf.Sin(step * 2.4f) * 0.09f;
            for (int i = 0; i < STEPS; i++)
            {
                float from = i * TILE / STEPS - TILE * 0.5f, to = from + TILE / STEPS;
                for (int side = -1; side <= 1; side += 2)
                {
                    kit.Paint(kit.Vary(GRASS, 0.12f)).Patch(Vector3.up, new Vector3(0f, 0.04f, from), new Vector3(0f, 0.04f, to), new Vector3(side * Edge(i + 1), -0.02f, to), new Vector3(side * Edge(i), -0.02f, from));
                }
                for (int tuft = 0; tuft < 2; tuft++) SceneryKit.Tuft(kit, new Vector3(kit.Range(-0.16f, 0.16f), 0.02f, kit.Range(from, to)), 0.15f, Color.Lerp(GRASS, DRY, kit.Range(0f, 0.7f)) * 1.15f, 3);
            }
            return kit;
        }

        // Paint that has worn off in places. The neighborhood has a double line, every other road has dashes.
        bool isDouble = stage == 3;
        Color paint = isDouble ? new Color(0.55f, 0.43f, 0.18f) : new Color(0.55f, 0.53f, 0.47f);
        const float PERIOD = 6.25f, PART = 0.5f;
        for (float z = -TILE * 0.5f; z < TILE * 0.5f - 0.01f; z += PART)
        {
            if (!isDouble && Mathf.Repeat(z + TILE, PERIOD) >= 3f || kit.Range(0f, 1f) < (stage == 5 ? 0.04f : 0.14f)) continue;
            for (int side = -1; side <= (isDouble ? 1 : -1); side += 2)
            {
                float x = isDouble ? side * 0.14f : 0f, wide = isDouble ? 0.07f : 0.11f;
                kit.Paint(kit.Vary(paint, 0.09f)).Patch(Vector3.up, new Vector3(x - wide, 0f, z), new Vector3(x - wide, 0f, z + PART), new Vector3(x + wide, 0f, z + PART), new Vector3(x + wide, 0f, z));
            }
        }
        return kit;
    }
    #endregion

    // Roadside
    #region
    private static void Build(MeshKit kit, int stage, int i)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            // Left and right show different places, never the same one, and every place comes up on both sides.
            int lot = side < 0 ? i : (i * 3 + 3) % PIECES;
            kit.Limb(0f).At(Vector3.zero);
            switch (stage)
            {
                case 1: CampRoad(kit, side, lot); break;
                case 2: FirstHouses(kit, side, lot); break;
                case 3: Neighborhood(kit, side, lot); break;
                case 4: Strip(kit, side, lot); break;
                default: OnRamp(kit, side, lot); break;
            }
        }
    }

    /// <summary>
    /// Ground strips away from the road. The first and last rows match in every piece of a stage and on both sides, so the
    /// pieces join in any order and also turned around.
    /// </summary>
    private static void Terrain(MeshKit kit, int side, float[] across, float[] height, Color[] from, Color[] to, float rough)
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
    private static void Stand(MeshKit kit, int side, float x, float y, float z, float turn = 0f, float tilt = 0f) => kit.At(new Vector3(side * x, y, z), new Vector3(0f, -90f * side + turn, tilt));

    private static void Trees(MeshKit kit, int side, float near, float far, float ground, int count, Color leaves, float dead = 0.25f)
    {
        for (int i = 0; i < count; i++)
        {
            Stand(kit, side, kit.Range(near, far), ground, (i + kit.Range(0.2f, 0.8f)) * LENGTH / count - HALF, kit.Range(0f, 360f));
            if (kit.Range(0f, 1f) < dead) SceneryKit.DeadTree(kit, kit.Range(4f, 6f));
            else SceneryKit.Tree(kit, kit.Range(4.5f, 7f), leaves);
        }
        kit.At(Vector3.zero);
    }

    private static void Tufts(MeshKit kit, int side, float near, float far, float ground, int count, float high, Color color)
    {
        kit.At(Vector3.zero);
        for (int i = 0; i < count; i++) SceneryKit.Tuft(kit, new Vector3(side * kit.Range(near, far), ground, kit.Range(-12.2f, 12.2f)), high, color);
    }

    private static Color Pick(MeshKit kit, Color[] colors) => colors[Mathf.Min(colors.Length - 1, (int)(kit.Range(0f, 1f) * colors.Length))];

    // Stage 1: fields someone still worked last season, and the last farm before the camp.
    private static void CampRoad(MeshKit kit, int side, int lot)
    {
        const float G = -0.12f;
        Terrain(kit, side, new[] { 4.88f, 5.9f, 7.4f, 10.5f, 17f, 26f, 36f, 50f }, new[] { 0.012f, 0f, G, G, G, -0.2f, -0.2f, -0.4f },
            new[] { DIRT, DRY, GRASS, GRASS, DRY, GRASS, CROP * 0.8f, GRASS * 0.8f }, new[] { DRY, GRASS, GRASS * 1.15f, DRY, GRASS, DRY, CROP, GRASS }, 1f);
        SceneryKit.WireFence(kit, side * 7.4f, -HALF, HALF, G);
        Tufts(kit, side, 5.4f, 7.2f, -0.04f, 16, 0.42f, Color.Lerp(GRASS, DRY, 0.4f) * 1.1f);
        Tufts(kit, side, 7.8f, 12f, G, 10, 0.55f, DRY);

        switch (lot)
        {
            case 0: // The farmhouse, with washing still on the line.
                Stand(kit, side, 17f, G, 2.5f, 6f);
                SceneryKit.House(kit, 9f, 6.5f, WALLS[0], ROOFS[1], 1);
                kit.At(Vector3.zero);
                for (int end = -1; end <= 1; end += 2) kit.Paint(SceneryKit.WOOD).Slab(side * 11f, 0.9f, -7.5f + end * 2.6f, 0.12f, 2f, 0.12f);
                for (int i = 0; i < 4; i++) kit.Paint(kit.Vary(i % 2 == 0 ? SceneryKit.PAPER : new Color(0.36f, 0.42f, 0.5f))).Slab(side * 11f, 1.35f, -9.3f + i * 1.2f, 0.05f, 0.9f, 0.85f);
                Trees(kit, side, 22f, 30f, -0.2f, 2, LEAVES);
                break;
            case 1:
                Crops(kit, side, 9.5f, 24f);
                Stand(kit, side, 11.6f, G, 1f, 25f);
                Scarecrow(kit);
                break;
            case 2:
                Stand(kit, side, 14f, G, -3f, 20f);
                WaterTank(kit);
                Trees(kit, side, 19f, 30f, G, 4, LEAVES);
                break;
            case 3: // Bales nobody came back for.
                for (int i = 0; i < 6; i++)
                {
                    float x = side * kit.Range(9.5f, 20f), z = -10f + i * 4f, radius = 0.95f;
                    kit.At(new Vector3(x, G + radius * 0.92f, z), new Vector3(0f, kit.Range(0f, 180f), 90f));
                    kit.Paint(kit.Vary(CROP, 0.08f)).Lathe(Vector3.zero, Vector3.zero, Vector3.one, 10, false, new Vector2(radius, -0.7f), new Vector2(radius, 0.7f));
                }
                Trees(kit, side, 24f, 34f, -0.2f, 3, LEAVES);
                break;
            case 4: // The barn.
                Stand(kit, side, 19f, G, -1f, -8f);
                SceneryKit.House(kit, 11f, 8.5f, new Color(0.4f, 0.24f, 0.19f), ROOFS[0], 0, false, false);
                kit.Paint(SceneryKit.DARK).Panel(new Vector3(0f, 1.4f, 4.33f), Vector3.forward, 3.4f, 2.8f);
                kit.Paint(new Color(0.46f, 0.3f, 0.24f)).Slab(new Vector3(2.5f, 1.4f, 4.7f), new Vector3(1.8f, 2.8f, 0.12f), new Vector3(0f, -25f, 0f));
                Trees(kit, side, 11f, 13f, G, 1, LEAVES, 1f);
                break;
            case 5:
                Crops(kit, side, 9.5f, 26f);
                Trees(kit, side, 29f, 36f, -0.2f, 3, LEAVES);
                break;
            case 6: // Broken down on the way to the camp gates.
                Stand(kit, side, 10.2f, G, 2f, 62f);
                SceneryKit.Car(kit, CARS[3], 0, true);
                Trees(kit, side, 14f, 28f, G, 5, LEAVES);
                break;
            default:
                Trees(kit, side, 10f, 22f, G, 5, LEAVES, 0.4f);
                for (int i = 0; i < 5; i++) SceneryKit.Bush(kit, new Vector3(side * kit.Range(9f, 16f), G, kit.Range(-11f, 11f)), kit.Range(0.6f, 1.1f), LEAVES * 1.1f);
                break;
        }
    }

    private static void Crops(MeshKit kit, int side, float near, float far)
    {
        kit.At(Vector3.zero);
        for (float x = near; x < far; x += 1.7f)
        {
            for (int i = 0; i < 8; i++)
            {
                if (kit.Range(0f, 1f) < 0.14f) continue;
                float high = kit.Range(0.6f, 1.05f);
                kit.Paint(kit.Vary(CROP, 0.12f)).Brick(new Vector3(side * x, high * 0.5f - 0.15f, (i + 0.5f) * LENGTH / 8f - HALF), new Vector3(0.75f, high, LENGTH / 8f), 0.12f, new Vector3(0f, kit.Range(-3f, 3f), 0f), 0.55f);
            }
        }
    }

    private static void Scarecrow(MeshKit kit)
    {
        kit.Paint(SceneryKit.WOOD).Slab(0f, 1.2f, 0f, 0.12f, 2.6f, 0.12f).Slab(new Vector3(0f, 1.85f, 0f), new Vector3(2f, 0.11f, 0.11f), new Vector3(0f, 0f, 5f));
        kit.Paint(new Color(0.34f, 0.36f, 0.42f)).Box(new Vector3(0f, 1.55f, 0f), new Vector3(0.62f, 0.85f, 0.34f), 0.08f, default, 1.15f);
        for (int i = -1; i <= 1; i += 2) kit.Paint(new Color(0.31f, 0.33f, 0.39f)).Bone(new Vector3(i * 0.25f, 1.87f, 0f), new Vector3(i * 0.9f, 1.76f + i * 0.08f, 0f), 0.16f, 0.2f);
        kit.Paint(new Color(0.3f, 0.32f, 0.38f)).Tatters(new Vector3(0f, 1.15f, 0f), 0.33f, 0.2f, 0.45f, 7);
        kit.Paint(CROP * 1.05f).Box(new Vector3(0.03f, 2.24f, 0f), new Vector3(0.36f, 0.4f, 0.36f), 0.1f, new Vector3(0f, 0f, 12f));
        kit.Paint(SceneryKit.WOOD * 0.7f).Lathe(new Vector3(0.06f, 2.42f, 0f), new Vector3(0f, 0f, 12f), Vector3.one, 8, false, new Vector2(0.5f, 0f), new Vector2(0.24f, 0.05f), new Vector2(0.17f, 0.34f));
    }

    private static void WaterTank(MeshKit kit)
    {
        for (int x = -1; x <= 1; x += 2)
        {
            for (int z = -1; z <= 1; z += 2) kit.Paint(SceneryKit.STEEL * 0.8f).Bone(new Vector3(x * 1.7f, 0f, z * 1.7f), new Vector3(x * 1.2f, 4.4f, z * 1.2f), 0.12f, 0.12f, 4);
            kit.Paint(SceneryKit.STEEL * 0.7f).Bone(new Vector3(x * 1.6f, 0.8f, -1.6f), new Vector3(x * 1.3f, 3.6f, 1.3f), 0.06f, 0.06f, 4).Bone(new Vector3(-1.6f, 0.8f, x * 1.6f), new Vector3(1.3f, 3.6f, x * 1.3f), 0.06f, 0.06f, 4);
        }
        kit.Paint(new Color(0.43f, 0.45f, 0.45f)).Lathe(new Vector3(0f, 4.4f, 0f), Vector3.zero, Vector3.one, 12, false, new Vector2(1.9f, 0f), new Vector2(2f, 0.2f), new Vector2(2f, 1.3f), new Vector2(2f, 2.5f), new Vector2(1.1f, 3.1f), new Vector2(0.2f, 3.4f));
        for (int i = 0; i < 5; i++)
        {
            float angle = kit.Range(0f, 6.28f), low = kit.Range(4.8f, 5.6f);
            var out1 = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            kit.Paint(SceneryKit.RUST).Panel(out1 * 2.03f + Vector3.up * (low + 0.6f), out1, 0.3f, kit.Range(0.8f, 1.5f));
        }
        for (int i = 0; i < 9; i++) kit.Paint(SceneryKit.STEEL * 0.6f).Slab(0f, 0.5f + i * 0.5f, 2.05f - i * 0.05f, 0.6f, 0.06f, 0.06f);
    }

    // Stage 2: neat little homes, boarded up by people who meant to come back.
    private static void FirstHouses(MeshKit kit, int side, int lot)
    {
        const float G = 0f;
        Terrain(kit, side, new[] { 4.88f, 6.1f, 7.6f, 12f, 20f, 32f, 50f }, new[] { 0.012f, 0.01f, G, G, G, -0.1f, -0.3f },
            new[] { SAND, SAND, GRASS * 1.1f, GRASS, GRASS * 0.95f, GRASS * 0.8f }, new[] { DIRT, GRASS, DRY, DRY * 0.9f, DRY * 0.85f, DRY * 0.8f }, 0.8f);
        if (side < 0) SceneryKit.PowerPole(kit, -6.6f, G, LENGTH); // On the left, so the shadow falls away from the road.
        Tufts(kit, side, 5.4f, 7.3f, G, 9, 0.38f, GRASS * 1.2f);
        if (lot != 5 && lot != 7) SceneryKit.PicketFence(kit, side * 7.8f, -HALF, HALF, G, -7.6f, -4.2f, lot % 3 == 1 ? 0.16f : 0.06f);

        if (lot == 5) // An empty lot, for sale since before.
        {
            Trees(kit, side, 11f, 26f, G, 6, LEAVES * 1.1f);
            for (int i = -1; i <= 1; i += 2) kit.Paint(SceneryKit.PAPER * 0.85f).Slab(side * 8.4f + i * 0.9f, 0.9f, -2f, 0.12f, 1.8f, 0.12f);
            kit.Paint(SceneryKit.PAPER).Slab(side * 8.4f, 1.5f, -2f, 2.2f, 1.1f, 0.08f);
            SceneryKit.Text(kit, "FOR SALE", new Vector3(side * 8.4f, 1.5f, -2.05f), Vector3.back, 0.34f, SceneryKit.SPRAY * 0.8f);
            return;
        }
        if (lot == 7) // Woods.
        {
            Trees(kit, side, 9f, 26f, G, 7, LEAVES);
            for (int i = 0; i < 6; i++) SceneryKit.Bush(kit, new Vector3(side * kit.Range(8.5f, 13f), G, kit.Range(-11f, 11f)), kit.Range(0.7f, 1.2f), LEAVES * 1.15f);
            return;
        }

        // The driveway, then the house, then the yard.
        kit.At(Vector3.zero).Paint(CONCRETE * 0.95f).Patch(Vector3.up, new Vector3(side * 5f, 0.03f, -7.5f), new Vector3(side * 5f, 0.03f, -4.3f), new Vector3(side * 15f, 0.03f, -4.3f), new Vector3(side * 15f, 0.03f, -7.5f));
        Stand(kit, side, 15f, G, 3.2f, kit.Range(-4f, 4f));
        SceneryKit.House(kit, kit.Range(8.5f, 9.6f), 7f, WALLS[lot % WALLS.Length], ROOFS[lot % ROOFS.Length], lot == 2 ? 0 : 1);
        Stand(kit, side, 6.9f, G, -3.6f);
        SceneryKit.Mailbox(kit, lot % 2 == 0 ? new Color(0.3f, 0.36f, 0.42f) : new Color(0.42f, 0.24f, 0.2f), kit.Range(-14f, 14f));
        if (lot == 0 || lot == 3 || lot == 6)
        {
            Stand(kit, side, 11.6f, 0.03f, -5.9f, lot == 3 ? 180f : 0f);
            SceneryKit.Car(kit, CARS[lot % CARS.Length], 0, lot == 3);
        }
        for (int i = 0; i < 3; i++)
        {
            kit.At(Vector3.zero);
            SceneryKit.Bush(kit, new Vector3(side * 10.8f, G, i * 2.6f - 0.2f + kit.Range(-0.4f, 0.4f)), kit.Range(0.5f, 0.8f), LEAVES * 1.2f);
        }
        Trees(kit, side, 21f, 28f, G, 3, LEAVES);
        Stand(kit, side, 10.2f, G, 10.4f);
        SceneryKit.Tree(kit, kit.Range(4.5f, 5.8f), LEAVES * 1.1f);
        if (lot != 1 && lot != 4) return;
        // A swing set, or a grill and chairs where a party stopped.
        if (lot == 1)
        {
            kit.At(new Vector3(side * 10.6f, G, -10f));
            for (int end = -1; end <= 1; end += 2)
            {
                for (int leg = -1; leg <= 1; leg += 2) kit.Paint(new Color(0.42f, 0.27f, 0.18f)).Bone(new Vector3(leg * 0.8f, 0f, end * 1.5f), new Vector3(0f, 2.1f, end * 1.3f), 0.06f, 0.06f, 4);
                kit.Paint(SceneryKit.STEEL).Bone(new Vector3(0f, 2.05f, end * 0.6f), new Vector3(end * 0.25f, 0.6f, end * 0.6f), 0.025f, 0.025f, 3).Slab(end * 0.25f, 0.58f, end * 0.6f, 0.3f, 0.06f, 0.55f);
            }
            kit.Paint(new Color(0.42f, 0.27f, 0.18f)).Bone(new Vector3(0f, 2.1f, -1.4f), new Vector3(0f, 2.1f, 1.4f), 0.06f, 0.06f, 4);
            return;
        }
        for (int i = 0; i < 4; i++) kit.At(new Vector3(side * kit.Range(9.2f, 11f), G, -11f + i * 0.9f), new Vector3(0f, kit.Range(0f, 360f), i == 2 ? 80f : 0f)).Paint(SceneryKit.PAPER * 0.9f).Slab(0f, 0.42f, 0f, 0.5f, 0.07f, 0.5f).Slab(0f, 0.7f, -0.22f, 0.5f, 0.6f, 0.06f).Slab(0f, 0.2f, 0f, 0.42f, 0.4f, 0.42f);
    }

    // Kerb and sidewalk along the whole piece.
    private static void Sidewalk(MeshKit kit, int side, float to, Color color)
    {
        kit.At(Vector3.zero).Paint(color * 1.1f).Slab(side * 5.12f, 0.05f, 0f, 0.3f, 0.2f, LENGTH);
        const int SLABS = 10;
        for (int i = 0; i < SLABS; i++)
        {
            float from = i * LENGTH / SLABS - HALF, end = from + LENGTH / SLABS;
            kit.Paint(kit.Vary(color, 0.08f) * (kit.Range(0f, 1f) < 0.15f ? 0.8f : 1f)).Patch(Vector3.up, new Vector3(side * 5.27f, 0.13f, from), new Vector3(side * 5.27f, 0.13f, end), new Vector3(side * to, 0.13f, end), new Vector3(side * to, 0.13f, from));
        }
    }

    // Stage 3: everyone left at once, and not everyone got far.
    private static void Neighborhood(MeshKit kit, int side, int lot)
    {
        const float G = 0.1f;
        Color lawn = Color.Lerp(DRY, GRASS, 0.35f);
        Terrain(kit, side, new[] { 4.88f, 7.2f, 7.4f, 12f, 20f, 32f, 50f }, new[] { 0f, 0.05f, G, G, G, 0f, -0.3f },
            new[] { SAND, lawn, lawn, DRY, lawn * 0.9f, DRY * 0.8f }, new[] { SAND, DRY, DRY, lawn, DRY * 0.9f, lawn * 0.8f }, 0.8f);
        Sidewalk(kit, side, 7.3f, CONCRETE);
        Tufts(kit, side, 7.6f, 11f, G, 7, 0.4f, DRY);
        SceneryKit.Litter(kit, side, 5.6f, 9f, 0.13f, 5);

        if (lot == 7) // Burned to the ground.
        {
            kit.At(Vector3.zero).Paint(SceneryKit.DARK * 1.6f).Spot(new Vector3(side * 15f, G + 0.04f, 2f), 6.5f);
            Stand(kit, side, 15f, G, 2f, 3f);
            Color soot = new Color(0.16f, 0.14f, 0.13f);
            kit.Paint(CONCRETE * 0.6f).Slab(0f, 0.2f, 0f, 9f, 0.4f, 7f);
            kit.Paint(new Color(0.34f, 0.22f, 0.18f)).Slab(2.6f, 2.6f, -2f, 1.1f, 5.2f, 1.1f);
            for (int i = 0; i < 12; i++)
            {
                float x = -4.4f + i % 6 * 1.75f, z = i < 6 ? 3.4f : -3.4f, high = kit.Range(0.7f, 2.9f);
                kit.Paint(kit.Vary(soot, 0.2f)).Slab(new Vector3(x, 0.4f + high * 0.5f, z), new Vector3(0.18f, high, 0.18f), new Vector3(kit.Range(-9f, 9f), 0f, kit.Range(-9f, 9f)));
            }
            for (int i = 0; i < 9; i++) kit.Paint(kit.Vary(soot * 1.3f, 0.2f)).Slab(new Vector3(kit.Range(-4f, 4f), 0.6f, kit.Range(-3f, 3f)), new Vector3(kit.Range(1.5f, 3.4f), 0.16f, 0.22f), new Vector3(kit.Range(-14f, 14f), kit.Range(0f, 180f), kit.Range(-10f, 10f)));
            Trees(kit, side, 8.6f, 12f, G, 2, LEAVES, 1f);
            Trees(kit, side, 23f, 30f, 0f, 2, LEAVES * 0.9f);
            return;
        }

        kit.At(Vector3.zero).Paint(CONCRETE * 0.9f).Patch(Vector3.up, new Vector3(side * 5.2f, 0.15f, -8f), new Vector3(side * 5.2f, 0.15f, -4.8f), new Vector3(side * 15f, 0.15f, -4.8f), new Vector3(side * 15f, 0.15f, -8f));
        Stand(kit, side, 14.6f, G, 3f, kit.Range(-3f, 3f));
        SceneryKit.House(kit, kit.Range(8.6f, 9.8f), 7.2f, WALLS[(lot * 2 + 1) % WALLS.Length] * 0.94f, ROOFS[lot % ROOFS.Length], lot % 3 == 1 ? 1 : 2, lot % 2 == 0);
        if (lot % 2 == 0) SceneryKit.PicketFence(kit.At(Vector3.zero), side * 7.7f, -1.5f, HALF, G, 4f, 5.6f, 0.3f);
        switch (lot)
        {
            case 0: // Straight through the fence.
                Stand(kit, side, 9.2f, 0.1f, -3f, 28f, -4f);
                SceneryKit.Car(kit, CARS[0], 1);
                break;
            case 1:
            case 4: // Packed, carried this far, dropped.
                kit.At(Vector3.zero);
                for (int i = 0; i < 4; i++) SceneryKit.Suitcase(kit, new Vector3(side * kit.Range(5.9f, 8.6f), 0.13f, -3.5f + i * 2.1f), Pick(kit, CARS), kit.Range(0f, 180f), i % 2 == lot % 2);
                Stand(kit, side, 11.5f, 0.15f, -6.4f);
                SceneryKit.Car(kit, CARS[1], 0);
                break;
            case 2: // Over the kerb, into a tree.
                Stand(kit, side, 8.9f, G, -8.6f);
                SceneryKit.DeadTree(kit, 5.5f);
                Stand(kit, side, 8f, 0.12f, -5.6f, 90f * side + 158f * side, 3f);
                SceneryKit.Car(kit, CARS[2], 1);
                break;
            case 3:
                Stand(kit, side, 10.5f, 0.12f, -6.4f, 14f);
                SceneryKit.Car(kit, CARS[4], 2);
                break;
            case 5: // A bed sheet on the roof for a helicopter that never came.
                Stand(kit, side, 14.6f, G, 3f);
                kit.Paint(SceneryKit.PAPER * 1.05f).Slab(new Vector3(0f, 2.05f, 5.2f), new Vector3(5f, 0.9f, 0.06f));
                SceneryKit.Text(kit, "NO FOOD", new Vector3(0f, 2.05f, 5.24f), Vector3.forward, 0.55f, SceneryKit.SPRAY);
                break;
            default:
                Stand(kit, side, 9f, G, -10.5f, 75f, 86f);
                kit.Paint(new Color(0.33f, 0.4f, 0.34f)).Brick(new Vector3(0f, 0.6f, 0f), new Vector3(0.75f, 1.2f, 0.75f), 0.05f, default, 1.15f, 1.15f);
                Stand(kit, side, 11.5f, 0.15f, -6.4f, 180f);
                SceneryKit.Car(kit, CARS[3], 0);
                break;
        }
        Trees(kit, side, 21f, 29f, 0f, 3, LEAVES * 0.95f, 0.45f);
        Stand(kit, side, 9.6f, G, 10.6f);
        if (lot % 2 == 0) SceneryKit.DeadTree(kit, 5f);
        else SceneryKit.Tree(kit, 5f, Color.Lerp(LEAVES, DRY, 0.35f));
    }

    // Stage 4: every sign still up, nothing behind it.
    private static void Strip(MeshKit kit, int side, int lot)
    {
        const float G = 0.1f;
        Color lotGround = new Color(0.33f, 0.31f, 0.3f);
        Terrain(kit, side, new[] { 4.88f, 7f, 7.2f, 12f, 21f, 32f, 50f }, new[] { 0f, 0.05f, G, G, G, 0f, -0.3f },
            new[] { SAND, lotGround, lotGround, lotGround, SAND * 0.9f, SAND * 0.8f }, new[] { SAND, lotGround * 0.9f, lotGround * 1.1f, lotGround * 0.9f, DRY * 0.8f, DRY * 0.8f }, 0.5f);
        Sidewalk(kit, side, 7.1f, CONCRETE * 0.92f);
        if (side < 0) SceneryKit.PowerPole(kit, -7.7f, G, LENGTH);
        SceneryKit.Litter(kit, side, 5.5f, 11f, 0.13f, 14);
        kit.At(Vector3.zero);
        for (int i = 0; i < 4; i++) kit.Paint(lotGround * 0.65f).Spot(new Vector3(side * kit.Range(8f, 13f), G + 0.05f + i * 0.004f, kit.Range(-11f, 11f)), kit.Range(0.5f, 1.2f));

        switch (lot)
        {
            case 0:
                GasStation(kit, side, G);
                break;
            case 1:
            case 5:
                Shops(kit, side, G, lot == 1 ? new[] { "LOANS", "GUNS", "TOOLS" } : new[] { "MARKET", "SALON", "TIRES" });
                break;
            case 2:
                Motel(kit, side, G);
                break;
            case 3: // Storage units. Somebody went through all of them.
                Stand(kit, side, 14.5f, G, 0f);
                SceneryKit.Block(kit, 23f, 3.1f, 6f, new Color(0.45f, 0.42f, 0.36f), new Color(0.42f, 0.36f, 0.3f));
                for (int i = 0; i < 7; i++) SceneryKit.Shutter(kit, new Vector3(-9.6f + i * 3.2f, 0f, 3f), 2.5f, 2.4f, new Color(0.47f, 0.29f, 0.16f), i == 2 ? 0.8f : i == 5 ? 0.35f : 0f);
                for (int i = 0; i < 5; i++) kit.Paint(kit.Vary(SceneryKit.PLANK, 0.15f)).Slab(new Vector3(-4f + kit.Range(-1.5f, 1.5f), 0.3f, 4.3f + i * 0.5f), Vector3.one * kit.Range(0.5f, 0.8f), new Vector3(0f, kit.Range(0f, 90f), 0f));
                Trees(kit, side, 22f, 30f, 0f, 2, DRY * 0.8f, 0.7f);
                break;
            case 4: // A parking lot that never emptied.
                for (int i = 0; i < 5; i++)
                {
                    kit.At(Vector3.zero).Paint(SceneryKit.PAPER * 0.85f).Patch(Vector3.up, new Vector3(side * 8.5f, 0.17f, i * 4f - 10.1f), new Vector3(side * 8.5f, 0.17f, i * 4f - 9.95f), new Vector3(side * 13.5f, 0.17f, i * 4f - 9.95f), new Vector3(side * 13.5f, 0.17f, i * 4f - 10.1f));
                    if (i == 3) continue;
                    Stand(kit, side, 11f + kit.Range(-0.4f, 0.4f), G + 0.02f, i * 4f - 8f, i % 2 * 180f + kit.Range(-5f, 5f));
                    SceneryKit.Car(kit, CARS[(i + 1) % CARS.Length], i == 1 ? 2 : i == 4 ? 1 : 0, i == 2);
                }
                Billboard(kit, side, 18f, "EXIT");
                break;
            case 6: // The diner lost its roof sign.
                Stand(kit, side, 14f, G, 1f);
                SceneryKit.Block(kit, 13f, 3.3f, 6.5f, new Color(0.46f, 0.45f, 0.42f), new Color(0.44f, 0.24f, 0.19f));
                for (int i = 0; i < 4; i++) SceneryKit.Window(kit, new Vector3(-5f + i * 2.6f, 1.6f, 3.25f), Vector3.forward, 2.1f, 1.4f, i == 1 ? 2 : i == 2 ? 1 : 0);
                SceneryKit.Door(kit, new Vector3(5f, 0f, 3.25f), Vector3.forward, SceneryKit.STEEL * 0.7f, 1, true);
                kit.Paint(new Color(0.44f, 0.24f, 0.19f)).Slab(new Vector3(-0.5f, 2.7f, 4f), new Vector3(11f, 0.12f, 1.6f), new Vector3(14f, 0f, 0f));
                SceneryKit.Text(kit, "GRILL", new Vector3(-1f, 4.6f, 3.2f), Vector3.forward, 1.5f, SceneryKit.PAPER, 0.12f);
                Stand(kit, side, 9.6f, G, -9f, 35f);
                SceneryKit.Car(kit, CARS[1], 1);
                break;
            default:
                Billboard(kit, side, 12f, "SALE");
                Stand(kit, side, 10f, G, 6f, 60f);
                SceneryKit.Car(kit, CARS[2], 2);
                Trees(kit, side, 14f, 28f, G, 4, DRY * 0.8f, 0.6f);
                break;
        }
    }

    // A sign on two posts for whoever drives up the road.
    private static void Billboard(MeshKit kit, int side, float x, string text)
    {
        kit.At(new Vector3(side * x, 0f, 9f), new Vector3(0f, side * 14f, 0f));
        for (int i = -1; i <= 1; i += 2) kit.Paint(SceneryKit.STEEL * 0.7f).Slab(i * 2.2f, 2.2f, 0.2f, 0.28f, 4.6f, 0.28f);
        kit.Paint(SceneryKit.PAPER * 0.8f).Slab(0f, 5.4f, 0f, 7.4f, 3f, 0.25f);
        kit.Paint(new Color(0.3f, 0.38f, 0.42f)).Panel(new Vector3(0f, 5.4f, -0.15f), Vector3.back, 7f, 2.6f);
        SceneryKit.Text(kit, text, new Vector3(0f, 5.5f, -0.17f), Vector3.back, 1.5f, SceneryKit.PAPER, 0.06f);
        kit.Paint(SceneryKit.PAPER * 0.7f).Panel(new Vector3(2.6f, 4.6f, -0.24f), Vector3.back, 1.7f, 1.2f, 22f);
    }

    private static void GasStation(MeshKit kit, int side, float ground)
    {
        var red = new Color(0.46f, 0.2f, 0.15f);
        Stand(kit, side, 18.5f, ground, 2f);
        SceneryKit.Block(kit, 11f, 3.2f, 5f, new Color(0.47f, 0.46f, 0.42f), red);
        SceneryKit.Window(kit, new Vector3(-3f, 1.5f, 2.5f), Vector3.forward, 3.4f, 1.6f, 2);
        SceneryKit.Window(kit, new Vector3(3.2f, 1.5f, 2.5f), Vector3.forward, 2.8f, 1.6f, 1);
        SceneryKit.Door(kit, new Vector3(0.4f, 0f, 2.5f), Vector3.forward, SceneryKit.STEEL * 0.6f, 2, true);

        // The canopy starts three meters from the road and never reaches over it.
        Stand(kit, side, 11.6f, ground, 1f);
        kit.Paint(CONCRETE).Slab(0f, 0.1f, 0f, 7f, 0.2f, 1.5f);
        for (int i = -1; i <= 1; i += 2)
        {
            kit.Paint(SceneryKit.PAPER * 0.85f).Slab(i * 2.9f, 2.2f, 0f, 0.35f, 4.4f, 0.35f);
            kit.Paint(red).Brick(new Vector3(i * 1.1f, 0.95f, 0f), new Vector3(0.75f, 1.6f, 0.55f), 0.06f);
            kit.Paint(SceneryKit.DARK).Panel(new Vector3(i * 1.1f, 1.35f, 0.29f), Vector3.forward, 0.5f, 0.35f);
        }
        kit.Paint(SceneryKit.PAPER * 0.9f).Slab(new Vector3(0f, 4.6f, 0f), new Vector3(10f, 0.6f, 5.4f), new Vector3(3f, 0f, 3.5f));
        kit.Paint(red).Slab(new Vector3(0f, 4.55f, 0f), new Vector3(10.1f, 0.24f, 5.5f), new Vector3(3f, 0f, 3.5f));
        Stand(kit, side, 10f, ground, -3.4f, 90f);
        SceneryKit.Car(kit, CARS[0], 1);

        kit.At(new Vector3(side * 8.6f, 0f, -10.2f), new Vector3(0f, side * 10f, 0f));
        kit.Paint(SceneryKit.STEEL * 0.7f).Slab(0f, 2.6f, 0.1f, 0.3f, 5.2f, 0.3f);
        kit.Paint(red).Slab(0f, 4.9f, 0f, 2.9f, 1.6f, 0.3f);
        SceneryKit.Text(kit, "GAS", new Vector3(0f, 4.9f, -0.16f), Vector3.back, 1.05f, SceneryKit.PAPER);
        kit.Paint(SceneryKit.PAPER * 0.8f).Slab(0f, 3.4f, 0f, 2.4f, 1.1f, 0.2f);
        SceneryKit.Text(kit, "NONE", new Vector3(0f, 3.4f, -0.11f), Vector3.back, 0.55f, SceneryKit.SPRAY);
    }

    private static void Shops(MeshKit kit, int side, float ground, string[] names)
    {
        Stand(kit, side, 14.4f, ground, 0f);
        for (int i = 0; i < 3; i++)
        {
            float x = (i - 1) * 7.6f, high = 3.7f + i % 2 * 0.7f;
            Color wall = WALLS[(i * 2 + names[0].Length) % WALLS.Length], trim = CARS[(i + names[0].Length) % CARS.Length];
            kit.Paint(wall).Slab(x, high * 0.5f, 0f, 7.5f, high, 7f);
            kit.Paint(wall * 0.55f).Panel(new Vector3(x, high + 0.01f, 0f), Vector3.up, 7.5f, 7f);
            kit.Paint(wall * 0.85f).Slab(x, high + 0.15f, 3.4f, 7.6f, 0.6f, 0.35f);
            if (i == 1) SceneryKit.Window(kit, new Vector3(x - 1.2f, 1.5f, 3.5f), Vector3.forward, 3.6f, 1.8f, 2);
            else SceneryKit.Shutter(kit, new Vector3(x - 1.2f, 0.1f, 3.5f), 4f, 2.4f, SceneryKit.STEEL * 0.95f, i == 2 ? 0.3f : 0f);
            SceneryKit.Door(kit, new Vector3(x + 2.5f, 0f, 3.5f), Vector3.forward, trim * 0.7f, i, i == 2);
            kit.Paint(trim).Slab(new Vector3(x, 2.75f, 4.1f), new Vector3(6.8f, 0.1f, 1.4f), new Vector3(20f, 0f, i == 1 ? 7f : 0f));
            SceneryKit.Text(kit, names[i], new Vector3(x, high - 0.35f, 3.56f), Vector3.forward, 0.75f, SceneryKit.PAPER, 0.05f);
        }
        // Loot dropped on the way out.
        for (int i = 0; i < 4; i++) kit.Paint(kit.Vary(SceneryKit.PLANK, 0.15f)).Slab(new Vector3(kit.Range(-4f, 3f), 0.25f, kit.Range(4.4f, 6f)), Vector3.one * 0.5f, new Vector3(0f, kit.Range(0f, 90f), 0f));
    }

    private static void Motel(MeshKit kit, int side, float ground)
    {
        Stand(kit, side, 15.5f, ground, 1.5f);
        SceneryKit.Block(kit, 21f, 3f, 5.5f, new Color(0.38f, 0.45f, 0.44f), new Color(0.48f, 0.4f, 0.3f));
        for (int i = 0; i < 5; i++)
        {
            float x = -8.4f + i * 4.2f;
            SceneryKit.Door(kit, new Vector3(x - 0.9f, 0f, 2.75f), Vector3.forward, new Color(0.46f, 0.25f, 0.18f), i == 1 ? 2 : 0, i == 3 || i == 0);
            SceneryKit.Window(kit, new Vector3(x + 0.8f, 1.5f, 2.75f), Vector3.forward, 1.3f, 1.1f, i % 3);
            kit.Paint(SceneryKit.PAPER * 0.8f).Slab(x + 2.1f, 1.35f, 4.2f, 0.14f, 2.7f, 0.14f);
        }
        kit.Paint(new Color(0.48f, 0.4f, 0.3f) * 0.9f).Slab(0f, 2.75f, 3.6f, 21f, 0.14f, 1.8f);
        Stand(kit, side, 10f, ground, 5f, 8f);
        SceneryKit.Car(kit, CARS[1], 0);

        kit.At(new Vector3(side * 8.7f, 0f, -11f), new Vector3(0f, side * 10f, 0f));
        kit.Paint(SceneryKit.STEEL * 0.7f).Slab(-1f, 2.5f, 0.1f, 0.25f, 5f, 0.25f).Slab(1f, 2.5f, 0.1f, 0.25f, 5f, 0.25f);
        kit.Paint(new Color(0.25f, 0.36f, 0.4f)).Slab(0f, 5f, 0f, 4f, 1.5f, 0.3f);
        SceneryKit.Text(kit, "MOTEL", new Vector3(0f, 5f, -0.16f), Vector3.back, 0.95f, SceneryKit.PAPER);
        kit.Paint(SceneryKit.PAPER * 0.75f).Slab(0f, 3.7f, 0f, 2.6f, 0.8f, 0.2f);
        SceneryKit.Text(kit, "FULL", new Vector3(0f, 3.7f, -0.11f), Vector3.back, 0.5f, SceneryKit.SPRAY);
    }

    // Stage 5: where everyone tried to get on the highway at the same time.
    private static void OnRamp(MeshKit kit, int side, int lot)
    {
        Color verge = new Color(0.27f, 0.24f, 0.25f), scrub = new Color(0.36f, 0.31f, 0.26f);
        Terrain(kit, side, new[] { 4.88f, 6.2f, 8.5f, 14f, 22f, 34f, 50f }, new[] { 0.012f, 0.01f, -0.05f, -0.15f, -0.3f, -0.6f, -1f },
            new[] { verge, verge, verge, scrub, scrub, scrub * 0.8f }, new[] { verge * 1.15f, scrub, scrub, verge, verge * 1.1f, verge }, 1f);
        const int SLOTS = 8;
        int gap = lot == 2 || lot == 6 ? 3 : (lot * 3 + 2) % SLOTS, knocked = (lot * 5 + 1) % SLOTS;
        for (int i = 0; i < SLOTS; i++)
        {
            if (i == gap) continue;
            bool isKnocked = i == knocked || i == gap + 1;
            float x = ROAD + 0.5f + (isKnocked ? 0.5f : kit.Range(-0.04f, 0.04f));
            RoadsideArt.AddBarrier(kit, new Vector3(side * x, 0f, (i + 0.5f) * LENGTH / SLOTS - HALF), (isKnocked ? side * kit.Range(10f, 20f) : kit.Range(-1.2f, 1.2f)) + (side > 0 ? 0f : 180f), i == (knocked + 3) % SLOTS);
        }
        Tufts(kit, side, 6.4f, 12f, -0.08f, 7, 0.5f, scrub * 1.25f);

        switch (lot)
        {
            case 0:
                WreckRow(kit, side, 3, 0);
                break;
            case 1:
                WreckRow(kit, side, 3, 2);
                LampPost(kit, side, 5f, 0f);
                break;
            case 2: // Folded across the ramp, with the load long gone.
                kit.At(new Vector3(side * 12.6f, -0.1f, 2f), new Vector3(0f, side * 24f, 0f));
                SceneryKit.Trailer(kit, new Color(0.44f, 0.45f, 0.44f), 11f, true);
                kit.At(new Vector3(side * 13.2f, -0.1f, 4.4f), new Vector3(0f, side * -58f, 0f));
                SceneryKit.TruckCab(kit, new Color(0.28f, 0.36f, 0.42f));
                break;
            case 3:
                WreckRow(kit, side, 3, 1);
                Trees(kit, side, 16f, 26f, -0.3f, 3, scrub, 1f);
                break;
            case 4:
                LampPost(kit, side, -4f, 34f);
                WreckRow(kit, side, 2, 3);
                Trees(kit, side, 15f, 26f, -0.3f, 2, scrub, 1f);
                break;
            case 5: // Two cars, one on top of the other.
                WreckRow(kit, side, 3, 4);
                kit.At(new Vector3(side * 9.2f, 1.25f, -8f), new Vector3(9f, side * 60f, 12f));
                SceneryKit.Car(kit, CARS[4], 2);
                break;
            case 6: // The sign that promised a way out.
                kit.At(new Vector3(side * 12.5f, -0.1f, 6f), new Vector3(0f, side * 12f, 0f));
                for (int i = -1; i <= 1; i += 2) kit.Paint(SceneryKit.STEEL * 0.75f).Slab(i * 2.6f, 2.7f, 0.2f, 0.24f, 5.6f, 0.24f);
                kit.Paint(new Color(0.2f, 0.33f, 0.28f)).Slab(0f, 4.6f, 0f, 7.6f, 2.8f, 0.2f);
                SceneryKit.Text(kit, "EXIT", new Vector3(-1f, 5.1f, -0.11f), Vector3.back, 1.1f, SceneryKit.PAPER);
                SceneryKit.Mark(kit, new Vector3(0.6f, 4.6f, -0.2f), Vector3.back, 2.6f);
                WreckRow(kit, side, 2, 0);
                break;
            default: // An overturned box truck.
                kit.At(new Vector3(side * 13.2f, 0f, 5f), new Vector3(0f, side * 35f, 90f));
                SceneryKit.Trailer(kit, new Color(0.46f, 0.4f, 0.32f), 6f, false);
                WreckRow(kit, side, 2, 2);
                break;
        }
    }

    // Cars that hit each other behind the barriers.
    private static void WreckRow(MeshKit kit, int side, int count, int first)
    {
        for (int i = 0; i < count; i++)
        {
            float z = -9.5f + i * 5.6f + kit.Range(-0.6f, 0.6f);
            kit.At(new Vector3(side * (8.4f + (i + first) % 2 * 2.3f), -0.06f, z), new Vector3(kit.Range(-2f, 2f), kit.Range(-38f, 38f), kit.Range(-4f, 4f)));
            SceneryKit.Car(kit, CARS[(i * 2 + first) % CARS.Length] * 0.9f, (i + first) % 3 == 0 ? 2 : 1, (i + first) % 4 == 1);
        }
        kit.At(Vector3.zero);
        for (int i = 0; i < 5; i++) kit.Paint(kit.Vary(SceneryKit.RUST, 0.2f)).Slab(new Vector3(side * kit.Range(6.6f, 11f), 0.03f, kit.Range(-11f, 11f)), new Vector3(0.6f, 0.07f, 0.4f), new Vector3(0f, kit.Range(0f, 180f), 0f));
        SceneryKit.Litter(kit, side, 6.4f, 12f, -0.05f, 4);
    }

    // The arm points along the road, never over it.
    private static void LampPost(MeshKit kit, int side, float z, float fall)
    {
        kit.At(new Vector3(side * 13f, -0.15f, z), new Vector3(0f, 0f, -side * fall));
        kit.Paint(SceneryKit.STEEL * 0.8f).Bone(Vector3.zero, new Vector3(0f, 8f, 0f), 0.14f, 0.09f, 6).Bone(new Vector3(0f, 7.9f, 0f), new Vector3(0f, 8.3f, -1.9f), 0.08f, 0.06f, 4);
        kit.Paint(SceneryKit.STEEL * 0.6f).Slab(0f, 8.3f, -2.2f, 0.4f, 0.16f, 1f);
        kit.At(Vector3.zero);
    }
    #endregion
}
