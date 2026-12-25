using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static SceneryKit;

/// <summary>
/// Builds the camp of Sanctuary, one prefab for each finished Rank, which CampView loads by name. Everything is in world space:
/// the camera looks along +Z, so the front of every building faces -Z. A blockout until E5b: only Ranks 1 and 4 exist.
/// </summary>
public static class CampArt
{
    private const string PREFABS = "Assets/Resources/Camp/", MESHES = "Assets/Prefabs/Camp/";
    private const string PROFILE = "Assets/Settings/SampleSceneProfile.asset";
    private const float GATE_X = -4.6f, WALL_Z = 21.5f, GATE = 2.4f; // Half as wide as the gate is.
    private const float DISTANCE = 34f, FIGURE_SCALE = 1.2f; // A little larger than life, to read from up there.
    private const float TILT = 45f; // How far the camera looks down, in degrees.
    private const float ARMORY_YAW = -12f, ARMORY_SCALE = 1.25f, HATCH = -3f; // How the hatch of Rank 4 hangs while nobody is inside.
    private const int RANKS = 4;
    private const int PEOPLE = 7; // A full roster, and the rescue that can push it over its cap.
    private static readonly Vector3 FIRE = new Vector3(0f, 0f, -5f), ARMORY = new Vector3(-4.8f, 0f, 8f), HOSPITAL = new Vector3(4.9f, 0f, 3.6f), WORKSHOP = new Vector3(4.3f, 0f, 14.9f), CROSSING = new Vector3(0.2f, 0f, 3f), LOOK_AT = new Vector3(0f, 0f, 5.2f);
    private static readonly Vector3[] LAMPS = { new Vector3(-1.4f, 0f, 13f), new Vector3(-6.6f, 0f, -2.6f) };
    // Where everybody walks, from one point to the next.
    private static readonly (Vector3 from, Vector3 to)[] PATHS = { (FIRE, CROSSING), (CROSSING, new Vector3(-4.2f, 0f, 4.8f)), (CROSSING, new Vector3(4.4f, 0f, 0.2f)), (CROSSING, new Vector3(0.4f, 0f, 8.5f)), (new Vector3(0.4f, 0f, 8.5f), new Vector3(3.6f, 0f, 10.8f)), (new Vector3(0.4f, 0f, 8.5f), new Vector3(-2.4f, 0f, 14.5f)), (new Vector3(-2.4f, 0f, 14.5f), new Vector3(GATE_X, 0f, WALL_Z)) };
    // Around the camp, with the inside on the right: from the back left corner to the back right one, and down to the camera.
    private static readonly Vector3[] CORNERS = { new Vector3(-9.8f, 0f, WALL_Z), new Vector3(9.8f, 0f, WALL_Z), new Vector3(6.4f, 0f, -13.5f), new Vector3(-6.4f, 0f, -13.5f) };
    private static readonly Color EARTH = new Color(0.33f, 0.28f, 0.24f), PAVING = new Color(0.4f, 0.39f, 0.38f), TARP = new Color(0.25f, 0.33f, 0.33f), CLOTH = new Color(0.47f, 0.31f, 0.18f);

    [MenuItem("The Last Mile/Art/Generate Camp")]
    private static void Menu() => Debug.Log(Generate());

    public static string Generate()
    {
        Directory.CreateDirectory(PREFABS);
        Directory.CreateDirectory(MESHES);
        AssetDatabase.Refresh();
        Material camp = SectorArt.Scenery("Camp", new Color(1.25f, 0.46f, 0.1f));
        // As the squad looks on the road, but standing still, whatever the highway last did.
        Material people = CombatArt.Make("CampFigure", CombatArt.STYLIZED), squad = CombatArt.Load("Squad");
        people.CopyPropertiesFromMaterial(squad);
        people.SetFloat("_Walk", 0f);
        Material halo = CombatArt.Make("CampHalo", "The Last Mile/Camp Halo");
        halo.SetColor("_BaseColor", new Color(1f, 0.8f, 0.5f, 0.36f)); // Faint: it hints, the sign says.
        // The one building the player is sent to, and the one under a finger.
        Material called = CombatArt.Make("CampHalo_Called", "The Last Mile/Camp Halo"), pressed = CombatArt.Make("CampHalo_Pressed", "The Last Mile/Camp Halo");
        called.SetColor("_BaseColor", new Color(1f, 0.62f, 0.2f, 0.85f));
        called.SetFloat("_Breath", 0.6f);
        called.SetFloat("_Pace", 3.2f);
        Material hover = CombatArt.Make("CampHalo_Hover", "The Last Mile/Camp Halo");
        hover.SetColor("_BaseColor", new Color(1.3f, 1.05f, 0.7f, 0.95f));
        hover.SetFloat("_Breath", 0f);
        pressed.SetColor("_BaseColor", new Color(2.2f, 1.8f, 1.2f, 1f));
        pressed.SetFloat("_Breath", 0f);

        var log = new StringBuilder();
        var halos = new[] { halo, called, pressed, hover };
        Camp(log, 1, camp, people, halos);
        Camp(log, 4, camp, people, halos);
        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    private static void Camp(StringBuilder log, int rank, Material scenery, Material people, Material[] halos)
    {
        bool isStrong = rank == 4;
        var root = new GameObject("Camp_Rank" + rank);
        try
        {
            Transform Part(string name, int seed, Action<MeshKit, bool> build, Vector3 at = default, float yaw = 0f, float scale = 1f)
            {
                var kit = new MeshKit(rank * 1000 + seed) { ShadeReach = 1.1f, Wear = 0.07f };
                build(kit, isStrong);
                Transform part = Show(root.transform, name, SectorArt.Save(log, MESHES, $"Camp{rank}_{name}", kit, Matrix4x4.identity, false, true), scenery).transform;
                part.SetLocalPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
                part.localScale = Vector3.one * scale;
                return part;
            }
            Part("Ground", 1, Ground);
            Part("Outside", 9, Outside);
            Part("Wall", 2, Wall);
            Part("Yard", 8, Yard);
            Transform armory = Part("Armory", 3, Armory, ARMORY, ARMORY_YAW, ARMORY_SCALE);
            Part("Hospital", 4, Hospital, HOSPITAL, 9f, 1.2f);
            Part("Workshop", 5, Workshop, WORKSHOP, 7f, 1.15f);
            Part("Campfire", 6, Campfire, FIRE, 0f, 1.2f);
            Part("Signs", 10, Signs);

            var fire = new MeshKit(rank * 1000 + 7) { ShadeReach = 0.05f };
            Flames(fire, Vector3.zero, isStrong ? 1.05f : 0.75f, isStrong ? 7 : 5);
            MeshRenderer flame = Show(root.transform, "Flame", SectorArt.Save(log, MESHES, $"Camp{rank}_Flame", fire, Matrix4x4.identity, false, true), scenery);
            flame.shadowCastingMode = ShadowCastingMode.Off;
            flame.transform.localPosition = FIRE + Vector3.up * (isStrong ? 0.36f : 1f);

            var lights = new Dictionary<SanctuaryBuilding, MeshRenderer>
            {
                [SanctuaryBuilding.Armory] = Halo(root.transform, halos[0], "Armory", ARMORY + new Vector3(0f, 0f, -0.2f), -12f, new Vector2(3.2f, 2.9f), 0.7f, 0f),
                [SanctuaryBuilding.Hospital] = Halo(root.transform, halos[0], "Hospital", HOSPITAL, 9f, new Vector2(2.75f, 3f), 0.7f, 0.3f),
                [SanctuaryBuilding.Workshop] = Halo(root.transform, halos[0], "Workshop", WORKSHOP, 7f, new Vector2(3.9f, 3.1f), 0.7f, 0.55f),
                [SanctuaryBuilding.Campfire] = Halo(root.transform, halos[0], "Campfire", FIRE, 0f, new Vector2(1.5f, 1.5f), 1.5f, 0.8f)
            };
            BiomeLook look = Light(root.transform, isStrong);

            Transform eye = new GameObject("Eye").transform;
            eye.SetParent(root.transform, false);
            Quaternion turn = Quaternion.Euler(TILT, 0f, 0f);
            eye.SetLocalPositionAndRotation(LOOK_AT - turn * Vector3.forward * DISTANCE, turn);

            var saved = new SerializedObject(root.AddComponent<CampView>());
            saved.FindProperty("eye").objectReferenceValue = eye;
            saved.FindProperty("ambient").colorValue = look.ambientColor;
            saved.FindProperty("fog").colorValue = look.fogColor;
            saved.FindProperty("rim").colorValue = look.rimColor;
            saved.FindProperty("fogRange").vector2Value = new Vector2(46f, 92f);
            ArmoryShop(log, root.transform, saved.FindProperty("shops"), armory, isStrong, scenery, people);
            List(saved.FindProperty("flames"), new List<UnityEngine.Object> { flame.transform });
            List(saved.FindProperty("rankLamps"), RankLamps(log, root.transform, rank, scenery));
            saved.FindProperty("haloIdle").objectReferenceValue = halos[0];
            saved.FindProperty("haloCalled").objectReferenceValue = halos[1];
            saved.FindProperty("haloPressed").objectReferenceValue = halos[2];
            saved.FindProperty("haloHover").objectReferenceValue = halos[3];
            People(root.transform, saved, people);
            Buildings(saved.FindProperty("buildings"), lights);
            saved.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, PREFABS + root.name + ".prefab");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(root);
        }
    }

    // Everything that is not a building
    #region
    private static MeshRenderer Show(Transform parent, string name, Mesh mesh, Material material)
    {
        var made = new GameObject(name);
        made.transform.SetParent(parent, false);
        made.AddComponent<MeshFilter>().sharedMesh = mesh;
        var view = made.AddComponent<MeshRenderer>();
        view.sharedMaterial = material;
        return view;
    }

    private static void List(SerializedProperty list, List<UnityEngine.Object> items)
    {
        list.arraySize = items.Count;
        for (int i = 0; i < items.Count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
    }

    // A band of light on the ground around a building, for the shader that makes it breathe.
    private static MeshRenderer Halo(Transform root, Material material, string name, Vector3 at, float yaw, Vector2 half, float corner, float start)
    {
        const int STEPS = 8; // In each corner.
        const float WIDTH = 1.25f;
        var inner = new List<Vector3>();
        var outer = new List<Vector3>();
        for (int i = 0; i < 4; i++)
        {
            var middle = new Vector3((i is 0 or 3 ? 1f : -1f) * (half.x - corner), 0.03f, (i < 2 ? 1f : -1f) * (half.y - corner));
            for (int step = 0; step <= STEPS; step++)
            {
                float angle = (i + step / (float)STEPS) * Mathf.PI * 0.5f;
                var way = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                inner.Add(middle + way * corner);
                outer.Add(middle + way * (corner + WIDTH));
            }
        }
        inner.Add(inner[0]);
        outer.Add(outer[0]);

        float length = 0f, walked = 0f;
        for (int i = 1; i < inner.Count; i++) length += (inner[i] - inner[i - 1]).magnitude;
        var points = new List<Vector3>();
        var places = new List<Vector2>();
        var corners = new List<int>();
        for (int i = 0; i < inner.Count; i++)
        {
            if (i > 0) walked += (inner[i] - inner[i - 1]).magnitude;
            points.Add(inner[i]);
            points.Add(outer[i]);
            places.Add(new Vector2(walked / length, 0f));
            places.Add(new Vector2(walked / length, 1f));
            if (i > 0) corners.AddRange(new[] { i * 2 - 2, i * 2, i * 2 - 1, i * 2 - 1, i * 2, i * 2 + 1 });
        }

        string path = $"{MESHES}Halo_{name}.asset";
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (mesh == null)
        {
            mesh = new Mesh { name = "Halo_" + name };
            AssetDatabase.CreateAsset(mesh, path);
        }
        SectorArt.SetReadable(mesh, true);
        mesh.Clear();
        mesh.SetVertices(points);
        mesh.SetUVs(0, places);
        mesh.SetColors(Enumerable.Repeat(new Color(start, 0f, 0f, 1f), points.Count).ToList());
        mesh.SetTriangles(corners, 0);
        mesh.RecalculateBounds();
        mesh.UploadMeshData(false);
        SectorArt.SetReadable(mesh, false);
        EditorUtility.SetDirty(mesh);

        MeshRenderer view = Show(root, "Halo " + name, mesh, material);
        view.shadowCastingMode = ShadowCastingMode.Off;
        view.receiveShadows = false;
        view.transform.SetLocalPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
        return view;
    }

    private static BiomeLook Light(Transform root, bool isStrong)
    {
        BiomeLook look = SectorArt.Look(new Color(1f, 0.74f, 0.55f), isStrong ? 1.15f : 0.95f, new Vector3(36f, 38f, 0f), isStrong ? new Color(0.34f, 0.31f, 0.37f) : new Color(0.27f, 0.27f, 0.35f), new Color(0.4f, 0.24f, 0.19f), new Color(0.45f, 0.27f, 0.16f));
        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.transform.SetParent(root, false);
        sun.type = LightType.Directional;
        sun.color = look.lightColor;
        sun.intensity = look.lightIntensity;
        sun.useColorTemperature = true;
        sun.colorTemperature = ArtReview.SUN_KELVIN;
        sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(look.lightAngles);

        var volume = new GameObject("Volume").AddComponent<Volume>();
        volume.transform.SetParent(root, false);
        volume.sharedProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(PROFILE);
        return look;
    }

    // Around the fire with a gap toward the camera, so nobody stands in front of it. The first ones in the roster are in the best places.
    private static void People(Transform root, SerializedObject saved, Material material)
    {
        const float RING = 2.5f, OPENING = 122f;
        int[] order = { 2, 4, 1, 5, 3, 0, 6 };
        var fire = new List<UnityEngine.Object>();
        var hospital = new List<UnityEngine.Object>();
        MeshFilter Place(string name, Vector3 at, float yaw)
        {
            MeshRenderer view = Show(root, name, null, material);
            view.transform.SetLocalPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
            view.transform.localScale = Vector3.one * FIGURE_SCALE;
            return view.GetComponent<MeshFilter>();
        }
        for (int i = 0; i < PEOPLE; i++)
        {
            float angle = Mathf.Lerp(-OPENING, OPENING, order[i] / (PEOPLE - 1f));
            Vector3 off = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
            fire.Add(Place("Fireplace " + i, FIRE + off * RING, angle + 180f + (i % 2 == 0 ? 14f : -11f)));
            hospital.Add(Place("Hospital place " + i, new Vector3(6.6f - i % 4 * 1f, 0f, -3.4f - i / 4 * 1.2f), 180f + (i * 37 % 50 - 25)));
        }
        List(saved.FindProperty("fireplaces"), fire);
        List(saved.FindProperty("hospitalPlaces"), hospital);
        saved.FindProperty("leader").objectReferenceValue = Place("Leader", new Vector3(-3.3f, 0.5f * FIGURE_SCALE, -6.7f), 128f);
    }

    private static void Buildings(SerializedProperty list, Dictionary<SanctuaryBuilding, MeshRenderer> lights)
    {
        // In the order of their touch areas: the last one wins where two meet.
        var all = new (SanctuaryBuilding building, Vector3 marker, Vector3 center, Vector3 size)[]
        {
            (SanctuaryBuilding.Workshop, WORKSHOP + new Vector3(0f, 5.4f, -1f), WORKSHOP + Vector3.up * 2f, new Vector3(7.4f, 4f, 5.2f)),
            (SanctuaryBuilding.Armory, ARMORY + new Vector3(0f, 5.2f, -0.8f), ARMORY + new Vector3(0f, 2.6f, 0.1f), new Vector3(5.6f, 5.2f, 4.6f)),
            (SanctuaryBuilding.Hospital, HOSPITAL + new Vector3(0f, 4.4f, -1.8f), HOSPITAL + Vector3.up * 1.5f, new Vector3(4.9f, 3f, 5.2f)),
            (SanctuaryBuilding.Campfire, FIRE + new Vector3(0f, 2.9f, 0f), FIRE + new Vector3(0f, 0.9f, -0.7f), new Vector3(5.4f, 1.8f, 6.2f))
        };
        list.arraySize = all.Length;
        for (int i = 0; i < all.Length; i++)
        {
            SerializedProperty entry = list.GetArrayElementAtIndex(i);
            entry.FindPropertyRelative("building").intValue = (int)all[i].building;
            entry.FindPropertyRelative("marker").vector3Value = all[i].marker;
            entry.FindPropertyRelative("halo").objectReferenceValue = lights[all[i].building];
            entry.FindPropertyRelative("bounds").boundsValue = new Bounds(all[i].center, all[i].size);
        }
    }
    #endregion

    // The camp
    #region
    /// <summary>How far a point is from the nearest path.</summary>
    private static float Trodden(Vector3 at)
    {
        float nearest = float.MaxValue;
        at.y = 0f;
        foreach ((Vector3 from, Vector3 to) in PATHS)
        {
            Vector3 way = to - from;
            nearest = Mathf.Min(nearest, (from + way * Mathf.Clamp01(Vector3.Dot(at - from, way) / way.sqrMagnitude) - at).magnitude);
        }
        return nearest;
    }

    private static void Ground(MeshKit kit, bool isStrong)
    {
        const float CELL = 1.2f;
        for (float x = -14.4f; x < 14.3f; x += CELL)
        {
            for (float z = -18f; z < WALL_Z + 1f; z += CELL)
            {
                var middle = new Vector3(x + CELL * 0.5f, 0f, z + CELL * 0.5f);
                float worn = Mathf.Min(Trodden(middle), (middle - FIRE).magnitude - 2.6f);
                // Trodden bare where people walk, grown over everywhere else.
                Color color = Color.Lerp(EARTH * 1.25f, Color.Lerp(EARTH, SectorArt.GRASS, isStrong ? 0.6f : 0.4f) * 0.8f, Mathf.InverseLerp(0.7f, 2.6f, worn));
                bool isPaved = isStrong && worn < 0.95f;
                if (isPaved) color = PAVING;
                kit.Paint(kit.Vary(color, 0.035f)).Patch(Vector3.up, new Vector3(x, 0f, z), new Vector3(x, 0f, z + CELL), new Vector3(x + CELL, 0f, z + CELL), new Vector3(x + CELL, 0f, z));
                if (isPaved) kit.Paint(PAVING * 0.75f).Panel(new Vector3(x, 0.006f, middle.z), Vector3.up, 0.05f, CELL).Panel(new Vector3(middle.x, 0.006f, z), Vector3.up, CELL, 0.05f);
            }
        }
        for (int i = 0; i < (isStrong ? 40 : 80); i++)
        {
            var at = new Vector3(kit.Range(-9.5f, 9.5f), 0f, kit.Range(-11f, 20f));
            if (Trodden(at) > 1.7f && (at - FIRE).magnitude > 4.2f) Tuft(kit, at, isStrong ? 0.35f : 0.45f, isStrong ? SectorArt.GRASS : SectorArt.DRY * 0.8f);
        }
        if (!isStrong)
        {
            for (int i = 0; i < 9; i++) kit.Paint(EARTH * 0.85f).Spot(new Vector3(kit.Range(-5f, 5f), 0.012f, kit.Range(0f, 12f)), kit.Range(0.3f, 0.8f));
        }

        // Shaders here know no lamps, so their light lies on the ground.
        kit.Lamplight(FIRE, isStrong ? 4.9f : 4f, isStrong ? 0.45f : 0.4f);
        // Two pools of light must not touch, or the edge of the second one shows.
        kit.Lamplight(new Vector3(isStrong ? 4.4f : 2.9f, 0f, 0.5f), isStrong ? 2.2f : 1.6f, isStrong ? 0.3f : 0.2f);
        kit.Lamplight(new Vector3(GATE_X, 0f, WALL_Z - 1.6f), isStrong ? 3.6f : 2.6f, isStrong ? 0.36f : 0.28f);
        if (!isStrong) return;
        kit.Lamplight(new Vector3(-4.4f, 0f, 4.6f), 2.9f, 0.3f);
        kit.Lamplight(new Vector3(4.4f, 0f, 11f), 3.6f, 0.32f);
        foreach (Vector3 lamp in LAMPS) kit.Lamplight(lamp, 1.7f, 0.25f);
    }

    // Pieces of about the same length from one point to another. Each one gets its middle, its turn and its length.
    private static void Row(Vector3 from, Vector3 to, float step, Action<Vector3, float, float> piece)
    {
        Vector3 way = to - from;
        int count = Mathf.Max(1, Mathf.RoundToInt(way.magnitude / step));
        float yaw = Mathf.Atan2(-way.z, way.x) * Mathf.Rad2Deg;
        for (int i = 0; i < count; i++) piece(from + way * ((i + 0.5f) / count), yaw, way.magnitude / count);
    }

    // Closed all the way around, with one way in. The wall toward the camera is low, so it hides nobody.
    private static void Wall(MeshKit kit, bool isStrong)
    {
        const float LOW = 0.5f;
        Vector3 left = new Vector3(GATE_X - GATE - 0.3f, 0f, WALL_Z), right = new Vector3(GATE_X + GATE + 0.3f, 0f, WALL_Z);
        var rows = new (Vector3 from, Vector3 to, float share)[] { (CORNERS[0], left, 1f), (right, CORNERS[1], 1f), (CORNERS[1], CORNERS[2], 0.85f), (CORNERS[2], CORNERS[3], LOW), (CORNERS[3], CORNERS[0], 0.85f) };
        foreach ((Vector3 from, Vector3 to, float share) in rows)
        {
            if (isStrong) Row(from, to, 2.5f, (at, yaw, length) => Concrete(kit, at, yaw, length, 3.6f * share));
            else Row(from, to, 1.45f, (at, yaw, length) => Scrap(kit, at, yaw, length, share));
        }
        if (isStrong) SteelGate(kit);
        else TimberGate(kit);
        RankSockets(kit, isStrong);
    }

    private static void Concrete(MeshKit kit, Vector3 at, float yaw, float length, float high)
    {
        kit.At(at, new Vector3(0f, yaw, 0f)).Paint(kit.Vary(SectorArt.CONCRETE * 0.9f, 0.06f)).Slab(0f, high * 0.5f, 0f, length - 0.06f, high, 0.45f);
        kit.Paint(SectorArt.CONCRETE * 0.65f).Panel(new Vector3(0f, high * 0.7f, -0.24f), Vector3.back, length * 0.6f, high * 0.09f);
        kit.Paint(SectorArt.CONCRETE * 1.1f).Slab(0f, high + 0.05f, 0f, length, 0.14f, 0.6f);
        for (int wire = 0; wire < 2; wire++) kit.Paint(STEEL * 0.7f, NO_SHADOW).Bone(new Vector3(-length * 0.5f, high + 0.3f + wire * 0.24f, 0f), new Vector3(length * 0.5f, high + 0.3f + wire * 0.24f, 0f), 0.03f, 0.03f, 3);
    }

    // Whatever could be dragged here: sheet metal, planks and doors on rough posts. Crooked, but without a hole.
    private static void Scrap(MeshKit kit, Vector3 at, float yaw, float length, float share)
    {
        float high = kit.Range(2.3f, 3.1f) * share, pick = kit.Range(0f, 1f);
        kit.At(at + Vector3.up * -0.05f, new Vector3(kit.Range(-4f, 4f), yaw + kit.Range(-4f, 4f), kit.Range(-3f, 3f)));
        if (pick < 0.4f)
        {
            for (int i = 0; i < 4; i++)
            {
                float tall = high * kit.Range(0.88f, 1.08f);
                kit.Paint(kit.Vary(PLANK * 0.8f, 0.14f)).Slab((i - 1.5f) * length * 0.26f, tall * 0.5f, 0f, length * 0.25f, tall, 0.09f);
            }
            kit.Paint(WOOD * 0.8f).Slab(0f, high * 0.3f, -0.1f, length, 0.14f, 0.08f).Slab(0f, high * 0.75f, -0.1f, length, 0.14f, 0.08f);
        }
        else
        {
            Color sheet = kit.Vary(pick < 0.65f ? RUST : pick < 0.85f ? STEEL * 0.65f : GRAY_TEAL * 0.9f, 0.1f);
            kit.Paint(sheet).Slab(0f, high * 0.5f, 0f, length * 1.06f, high, 0.08f);
            for (int i = -1; i <= 1; i++) kit.Paint(sheet * 0.75f).Panel(new Vector3(i * length * 0.3f, high * 0.5f, -0.05f), Vector3.back, 0.09f, high);
        }
        kit.Paint(WOOD * 0.85f).Slab(length * 0.5f, high * 0.56f, -0.12f, 0.2f, high * 1.12f, 0.2f);
        kit.Paint(STEEL * 0.6f, NO_SHADOW).Bone(new Vector3(-length * 0.5f, high * 1.12f, -0.1f), new Vector3(length * 0.5f, high * 1.12f, -0.1f), 0.03f, 0.03f, 3);
    }

    // Painted boards, tipped up so they can be read from above. They are all the name a building gets.
    private static void Signs(MeshKit kit, bool isStrong)
    {
        // Each one hangs on its building, wherever that stands.
        void On(Vector3 building, float yaw, float scale, Vector3 at, string text, Color board, Color ink, float high)
        {
            Sign(kit, building + Quaternion.Euler(0f, yaw, 0f) * at * scale, yaw, text, high, board, ink, isStrong);
        }
        Color wood = PLANK * 0.7f, chalk = CREAM * 1.3f;
        // On two posts at the back of the roof, so nothing hides what the Armory sells.
        void OnRoof(Vector3 at, float roof, Color board)
        {
            const float SCALE = ARMORY_SCALE;
            On(ARMORY, ARMORY_YAW, SCALE, at, "ARMORY", board, chalk, 0.75f);
            kit.At(ARMORY, new Vector3(0f, ARMORY_YAW, 0f)).Paint(isStrong ? STEEL * 0.5f : WOOD * 0.8f);
            for (int side = -1; side <= 1; side += 2) kit.Bone(new Vector3(at.x + side * 0.9f, roof, at.z + 0.25f) * SCALE, new Vector3(at.x + side * 0.9f, at.y + 0.1f, at.z + 0.1f) * SCALE, 0.08f, 0.07f, 5);
        }
        if (isStrong)
        {
            OnRoof(new Vector3(-0.1f, 3.35f, 1.3f), 2.6f, GRAY_TEAL * 0.7f);
            On(HOSPITAL, 9f, 1.2f, new Vector3(-0.25f, 2.6f, -2.45f), "HOSPITAL", CREAM * 0.95f, TEAL * 0.8f, 0.64f);
            On(WORKSHOP, 7f, 1.15f, new Vector3(0f, 3.95f, -2.55f), "WORKSHOP", RUST * 0.75f, chalk, 0.78f);
        }
        else
        {
            OnRoof(new Vector3(0f, 3.6f, 1.45f), 2.7f, wood);
            On(HOSPITAL, 9f, 1.2f, new Vector3(-0.25f, 2.35f, -2.45f), "HOSPITAL", LINEN * 0.75f, TEAL * 0.7f, 0.64f);
            On(WORKSHOP, 7f, 1.15f, new Vector3(-0.2f, 3.05f, -2.25f), "WORKSHOP", RUST * 0.6f, chalk, 0.78f);
        }

        // The fire has no wall to hang one on.
        Vector3 stand = FIRE + new Vector3(0f, 0.95f, -3.3f);
        kit.At(stand);
        for (int side = -1; side <= 1; side += 2) kit.Paint(WOOD * 0.8f).Bone(new Vector3(side * 1.5f, -0.95f, 0.12f), new Vector3(side * 1.5f, 0.35f, 0.12f), 0.09f, 0.08f, 5);
        Sign(kit, stand, 0f, "CAMPFIRE", 0.62f, isStrong ? PLANK * 0.55f : wood, chalk, false);
    }

    private static void Sign(MeshKit kit, Vector3 at, float yaw, string text, float high, Color board, Color ink, bool isSteel)
    {
        const float TIP = 35f;
        float wide = (text.Length * 4 - 1) * high / 5f + high * 0.75f, tall = high * 1.6f;
        Vector3 facing = Quaternion.Euler(TIP, 0f, 0f) * Vector3.back, up = Quaternion.Euler(TIP, 0f, 0f) * Vector3.up;
        kit.At(at, new Vector3(0f, yaw, isSteel ? 0f : kit.Range(-1.6f, 1.6f)));
        if (isSteel)
        {
            kit.Paint(STEEL * 0.5f).Slab(facing * -0.05f, new Vector3(wide + 0.16f, tall + 0.16f, 0.1f), new Vector3(TIP, 0f, 0f));
            kit.Paint(board).Slab(Vector3.zero, new Vector3(wide, tall, 0.1f), new Vector3(TIP, 0f, 0f));
            // Two lamps on arms shine down on it.
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 foot = up * tall * 0.5f + Vector3.right * side * wide * 0.3f, end = foot + up * 0.28f + facing * 0.42f;
                kit.Paint(DARK * 2f).Bone(foot, end, 0.04f, 0.035f, 4);
                kit.Paint(HOT_GLASS, 0.9f).Slab(end - up * 0.06f, new Vector3(0.36f, 0.12f, 0.2f), new Vector3(TIP, 0f, 0f));
            }
        }
        else
        {
            // Two boards that never belonged together, nailed to two battens.
            for (int side = -1; side <= 1; side += 2) kit.Paint(WOOD * 0.7f).Slab(facing * -0.09f + Vector3.right * side * wide * 0.34f, new Vector3(0.18f, tall * 1.12f, 0.08f), new Vector3(TIP, 0f, 0f));
            for (int half = -1; half <= 1; half += 2) kit.Paint(kit.Vary(board, 0.05f)).Slab(up * half * tall * 0.25f + Vector3.right * kit.Range(-0.09f, 0.09f), new Vector3(wide + kit.Range(-0.05f, 0.2f), tall * 0.495f, 0.1f), new Vector3(TIP, 0f, 0f));
        }
        Text(kit, text, facing * 0.05f, facing, high, ink);
    }

    // A row of four over the gate. CampView lights one for every Rank.
    private static List<UnityEngine.Object> RankLamps(StringBuilder log, Transform root, int rank, Material material)
    {
        var lamps = new List<UnityEngine.Object>();
        var kit = new MeshKit(rank * 1000 + 11) { ShadeReach = 0.05f };
        kit.Paint(new Color(0.85f, 0.6f, 0.28f), 1f).Slab(0f, 0f, 0f, 0.36f, 0.44f, 0.36f);
        Mesh mesh = SectorArt.Save(log, MESHES, "RankLamp", kit, Matrix4x4.identity, false, true);
        for (int i = 0; i < RANKS; i++)
        {
            MeshRenderer lamp = Show(root, "Rank lamp " + (i + 1), mesh, material);
            lamp.shadowCastingMode = ShadowCastingMode.Off;
            lamp.transform.localPosition = RankLamp(i, rank == RANKS);
            lamps.Add(lamp.gameObject);
        }
        return lamps;
    }

    private static Vector3 RankLamp(int index, bool isStrong) => new Vector3(GATE_X + (index - (RANKS - 1) * 0.5f) * 1.1f, isStrong ? 5.35f : 4.85f, WALL_Z - 0.5f);

    // Dark glass under a small roof. The light is a little larger, and covers it.
    private static void RankSockets(MeshKit kit, bool isStrong)
    {
        kit.At(Vector3.zero);
        Vector3 first = RankLamp(0, isStrong), last = RankLamp(RANKS - 1, isStrong);
        kit.Paint(isStrong ? STEEL * 0.5f : WOOD * 0.8f).Bone(first + new Vector3(-0.5f, -0.28f, 0f), last + new Vector3(0.5f, -0.28f, 0f), 0.08f, 0.08f, 5);
        for (int i = 0; i < RANKS; i++)
        {
            Vector3 at = RankLamp(i, isStrong);
            kit.Paint(DARK * 1.4f).Slab(at, new Vector3(0.32f, 0.4f, 0.32f), Vector3.zero).Slab(at + Vector3.up * 0.27f, new Vector3(0.46f, 0.08f, 0.46f), Vector3.zero);
        }
    }

    // The name of the place, tipped up so it can be read from the camp.
    private static void Name(MeshKit kit, float high, Color board, Color ink, float missing)
    {
        Vector3 facing = new Vector3(0f, 0.7f, -1f).normalized, at = new Vector3(0f, high, -0.85f); // Clear of the beam.
        kit.Paint(board).Slab(at, new Vector3(4.9f, 1.05f, 0.12f), new Vector3(35f, 0f, 0f));
        Text(kit, "SANCTUARY", at + facing * 0.04f, facing, 0.62f, ink, missing);
    }

    private static void TimberGate(MeshKit kit)
    {
        kit.At(new Vector3(GATE_X, 0f, WALL_Z));
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(WOOD * 0.95f).Bone(new Vector3(side * GATE, 0f, 0f), new Vector3(side * GATE * 0.98f, 4.7f, 0f), 0.24f, 0.19f, 6);
            kit.Paint(WOOD * 0.8f).Bone(new Vector3(side * GATE, 0f, -1.3f), new Vector3(side * GATE, 2.6f, -0.1f), 0.12f, 0.1f, 4);
            kit.Paint(HOT_GLASS, 0.9f).Slab(side * GATE, 3.2f, -0.42f, 0.28f, 0.38f, 0.28f).Paint(DARK * 1.6f).Slab(side * GATE, 3.45f, -0.42f, 0.4f, 0.08f, 0.4f);
        }
        kit.Paint(WOOD).Bone(new Vector3(-GATE - 0.5f, 4.15f, 0f), new Vector3(GATE + 0.5f, 4.3f, 0f), 0.18f, 0.16f, 6);
        Name(kit, 3.95f, PLANK * 0.7f, CREAM * 1.25f, 0f);
        for (int side = -1; side <= 1; side += 2)
        {
            // Two doors of planks, held shut by a beam.
            kit.At(new Vector3(GATE_X + side * GATE * 0.5f, 0f, WALL_Z), new Vector3(0f, 0f, side * -1.5f));
            for (int i = 0; i < 5; i++) kit.Paint(kit.Vary(PLANK * 1.05f, 0.1f)).Slab((i - 2) * 0.43f, 1.55f, 0f, 0.41f, 2.9f + kit.Range(-0.12f, 0.12f), 0.12f);
            kit.Paint(WOOD * 0.75f).Slab(0f, 0.6f, -0.12f, 2.1f, 0.2f, 0.1f).Slab(0f, 2.5f, -0.12f, 2.1f, 0.2f, 0.1f).Slab(new Vector3(0f, 1.55f, -0.11f), new Vector3(2.7f, 0.18f, 0.08f), new Vector3(0f, 0f, side * 42f));
        }
        kit.At(new Vector3(GATE_X, 0f, WALL_Z)).Paint(WOOD * 1.1f).Slab(new Vector3(0f, 1.35f, -0.28f), new Vector3(3.6f, 0.26f, 0.2f), new Vector3(0f, 0f, 2f));

        // Somebody keeps watch from a crooked platform.
        kit.At(new Vector3(GATE_X + GATE + 1.9f, 0f, WALL_Z - 1.1f), new Vector3(0f, 4f, 0f));
        for (int i = 0; i < 4; i++) kit.Paint(WOOD * 0.85f).Slab((i & 1) * 1.7f - 0.85f, 2.1f, (i >> 1) * 1.4f - 0.7f, 0.16f, 4.2f, 0.16f);
        kit.Paint(PLANK * 0.85f).Slab(0f, 2.5f, 0f, 2.1f, 0.14f, 1.8f).Slab(0f, 3.2f, -0.72f, 1.9f, 0.14f, 0.08f);
        kit.Paint(TARP * 1.1f).Slab(new Vector3(0f, 4.3f, 0f), new Vector3(2.3f, 0.08f, 2f), new Vector3(-7f, 0f, 3f));
        for (int i = 0; i < 5; i++) kit.Paint(WOOD * 0.9f).Slab(1.35f, 0.35f + i * 0.5f, -0.4f, 0.06f, 0.08f, 0.6f);
    }

    private static void SteelGate(MeshKit kit)
    {
        kit.At(new Vector3(GATE_X, 0f, WALL_Z));
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(SectorArt.CONCRETE * 1.05f).Slab(side * (GATE + 0.1f), 2.5f, 0f, 0.8f, 5f, 0.9f);
            kit.Paint(OCHRE).Panel(new Vector3(side * (GATE + 0.1f), 0.8f, -0.46f), Vector3.back, 0.8f, 0.35f).Panel(new Vector3(side * (GATE + 0.1f), 1.6f, -0.46f), Vector3.back, 0.8f, 0.35f);
            kit.Paint(HOT_GLASS, 0.9f).Slab(side * (GATE + 0.1f), 3.6f, -0.55f, 0.55f, 0.35f, 0.25f);
            for (int i = 0; i < 4; i++) kit.Paint(kit.Vary(STEEL * 0.85f, 0.05f)).Slab(side * (0.29f + i * 0.54f), 1.75f, 0f, 0.52f, 3.3f, 0.2f);
            for (int bar = 0; bar < 3; bar++) kit.Paint(STEEL * 0.55f).Slab(side * 1.1f, 0.5f + bar * 1.2f, -0.16f, 2.1f, 0.22f, 0.12f);
            kit.Paint(OCHRE * 1.1f).Panel(new Vector3(side * 1.1f, 1.1f, -0.24f), Vector3.back, 1.9f, 0.3f);
        }
        kit.Paint(STEEL * 0.6f).Slab(0f, 4.7f, 0f, GATE * 2f + 1f, 0.5f, 0.7f);
        Name(kit, 4.3f, TEAL * 1.1f, CREAM * 1.5f, 0f);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.At(new Vector3(GATE_X + side * (GATE + 2f), 0f, WALL_Z - 0.4f), new Vector3(0f, 180f, 0f));
            Watchtower(kit, 4.4f, TEAL, 0.65f);
        }
    }

    // Beyond the wall: a country road that somebody blocked, the first houses of a dead suburb, and the woods.
    private static void Outside(MeshKit kit, bool isStrong)
    {
        const float CELL = 3f, HALF = 2.3f;
        const int STEPS = 18;
        Color ground = Color.Lerp(EARTH, SectorArt.GRASS, 0.45f) * 0.62f;
        Vector3 Road(float t)
        {
            // Out of the gate, and in a wide bend to the right.
            Vector3 a = new Vector3(GATE_X, 0f, WALL_Z), b = new Vector3(GATE_X - 0.5f, 0f, 34f), c = new Vector3(1f, 0f, 42f), d = new Vector3(13f, 0f, 62f);
            float u = 1f - t;
            return a * (u * u * u) + b * (3f * u * u * t) + c * (3f * u * t * t) + d * (t * t * t);
        }
        float Beside(Vector3 at)
        {
            float nearest = float.MaxValue;
            for (int i = 0; i <= STEPS; i++) nearest = Mathf.Min(nearest, (Road(i / (float)STEPS) - at).magnitude);
            return nearest;
        }

        for (float x = -30f; x < 30f; x += CELL)
        {
            for (float z = WALL_Z; z < 70f; z += CELL) kit.Paint(kit.Vary(ground, 0.07f)).Patch(Vector3.up, new Vector3(x, -0.04f, z), new Vector3(x, -0.04f, z + CELL), new Vector3(x + CELL, -0.04f, z + CELL), new Vector3(x + CELL, -0.04f, z));
        }
        for (int i = 0; i < STEPS; i++)
        {
            Vector3 from = Road(i / (float)STEPS), to = Road((i + 1f) / STEPS), next = Road(Mathf.Min(1f, (i + 2f) / STEPS));
            Vector3 a = Vector3.Cross(Vector3.up, to - from).normalized, b = i + 1 < STEPS ? Vector3.Cross(Vector3.up, next - to).normalized : a;
            Vector3 lift = Vector3.up * 0.01f;
            kit.Paint(kit.Vary(EARTH * 0.85f, 0.06f)).Patch(Vector3.up, from - a * (HALF + 0.8f), to - b * (HALF + 0.8f), to + b * (HALF + 0.8f), from + a * (HALF + 0.8f));
            for (int lane = 0; lane < 2; lane++)
            {
                float l = lane * HALF - HALF, r = lane * HALF;
                kit.Paint(kit.Vary(SectorArt.ASPHALT * 0.8f, 0.07f)).Patch(Vector3.up, from + a * l + lift, to + b * l + lift, to + b * r + lift, from + a * r + lift);
            }
            if (i % 2 == 0 && i != 6) kit.Paint(OCHRE * 1.1f).Patch(Vector3.up, from - a * 0.07f + lift * 2f, to - b * 0.07f + lift * 2f, to + b * 0.07f + lift * 2f, from + a * 0.07f + lift * 2f);
        }

        // In front of the gate, everything that slows a horde down.
        for (int side = -1; side <= 1; side += 2)
        {
            if (isStrong)
            {
                for (int i = 0; i < 2; i++) kit.At(new Vector3(GATE_X + side * (1.5f - i * 0.7f), 0f, 25.4f + (side > 0 ? 2.2f : 0f) + i * 0.1f)).Paint(kit.Vary(SectorArt.CONCRETE, 0.06f)).Box(new Vector3(side * i * 1.6f, 0.45f, 0f), new Vector3(1.9f, 0.9f, 0.6f), 0.05f, default, 1f, 0.45f);
            }
            for (int i = 0; i < 6; i++)
            {
                var foot = new Vector3(GATE_X + side * (3.4f + i * 0.95f), 0f, 23.6f + i % 2 * 0.5f);
                kit.At(Vector3.zero).Paint(kit.Vary(WOOD, 0.12f)).Bone(foot, foot + new Vector3(kit.Range(-0.2f, 0.2f), 1.5f, 1.3f), 0.12f, 0.02f, 5);
            }
        }
        kit.At(new Vector3(-8.6f, 0f, 28.5f), new Vector3(0f, 63f, 0f));
        Car(kit, SectorArt.CARS[2], 2);
        kit.At(new Vector3(-1.2f, 0f, 33f), new Vector3(0f, 128f, 0f));
        Car(kit, SectorArt.CARS[0], 1);
        kit.At(new Vector3(7.5f, 0f, 30.5f), new Vector3(0f, 196f, 0f));
        House(kit, 7.5f, 6f, SectorArt.WALLS[0] * 0.8f, SectorArt.ROOFS[1], 2);
        kit.At(new Vector3(-14.5f, 0f, 36f), new Vector3(0f, 158f, 0f));
        House(kit, 8f, 6.4f, SectorArt.WALLS[1] * 0.75f, SectorArt.ROOFS[0], 1);
        kit.At(new Vector3(16.5f, 0f, 41f), new Vector3(0f, 214f, 0f));
        House(kit, 8f, 6.4f, SectorArt.WALLS[4] * 0.75f, SectorArt.ROOFS[2], 2);
        for (int i = 0; i < 46; i++)
        {
            // Bare trees close by, woods farther out.
            var at = new Vector3(kit.Range(-22f, 24f), 0f, kit.Range(26f, 66f));
            bool isHouse = new[] { new Vector3(7.5f, 0f, 30.5f), new Vector3(-14.5f, 0f, 36f), new Vector3(16.5f, 0f, 41f) }.Any(house => (house - at).magnitude < 6.5f);
            if (Beside(at) < 4.5f || isHouse) continue;
            kit.At(at, new Vector3(0f, kit.Range(0f, 360f), 0f));
            if (at.z < 38f && i % 3 != 0) DeadTree(kit, kit.Range(3f, 4.6f));
            else Tree(kit, kit.Range(4f, 6.5f), SectorArt.LEAVES * 0.7f);
        }
        for (int i = 0; i < 60; i++)
        {
            var at = new Vector3(kit.Range(-16f, 16f), 0f, kit.Range(23f, 45f));
            kit.At(Vector3.zero);
            if (Beside(at) > 3.6f) Tuft(kit, at, 0.55f, SectorArt.DRY * 0.6f);
        }
        // Trees up against the outside of the wall, along both sides.
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = 0; i < 7; i++)
            {
                float z = 1f + i * 3.2f;
                kit.At(new Vector3(side * (Mathf.Lerp(CORNERS[2].x, CORNERS[1].x, Mathf.InverseLerp(-13.5f, WALL_Z, z)) + kit.Range(1.6f, 2.4f)), 0f, z));
                if (i % 2 == 0) DeadTree(kit, kit.Range(2.6f, 3.4f));
                else Bush(kit, Vector3.zero, kit.Range(0.7f, 1f), SectorArt.LEAVES * 0.75f);
            }
        }
    }

    private static void Crate(MeshKit kit, float x, float y, float z, float size, float yaw)
    {
        kit.Paint(kit.Vary(PLANK * 0.85f, 0.12f)).Brick(new Vector3(x, y + size * 0.5f, z), Vector3.one * size, 0.04f, new Vector3(0f, yaw, 0f));
        kit.Paint(WOOD * 0.8f).Slab(new Vector3(x, y + size * 0.5f, z), new Vector3(size * 1.04f, size * 0.16f, size * 1.04f), new Vector3(0f, yaw, 0f));
    }

    // Rifles upright against a board.
    private static void Rack(MeshKit kit, Vector3 at, float yaw, int guns)
    {
        kit.At(at, new Vector3(0f, yaw, 0f)).Paint(WOOD).Slab(new Vector3(0f, 0.75f, 0.12f), new Vector3(guns * 0.28f + 0.2f, 1.5f, 0.08f));
        for (int i = 0; i < guns; i++)
        {
            float x = (i - (guns - 1) * 0.5f) * 0.28f;
            kit.Paint(DARK * 2.6f).Slab(x, 0.95f, 0f, 0.07f, 1f, 0.09f);
            kit.Paint(SurvivorArt.WOOD * 0.8f).Slab(x, 0.36f, 0f, 0.09f, 0.42f, 0.14f);
        }
    }

    // Where the lid of the Armory turns, measured inside the building: the back edge of the tarp, or the top of the hatch.
    private static Vector3 ArmoryHinge(bool isStrong) => isStrong ? new Vector3(0.35f, 2.62f, -0.68f) : new Vector3(0f, 2.97f, 1.65f);

    private static void Armory(MeshKit kit, bool isStrong)
    {
        if (isStrong)
        {
            // A container with its front cut open, so there is a real room behind the counter.
            const float LONG = 4.6f, HIGH = 2.6f, DEEP = 2.44f, LEFT = -1.35f, RIGHT = 1.85f, SILL = 0.84f, TOP = 2.2f;
            Color steel = GRAY_TEAL;
            kit.At(new Vector3(-0.1f, 0f, 0.6f), new Vector3(0f, 7f, 0f));
            kit.Paint(steel).Slab(0f, HIGH - 0.05f, 0f, LONG, 0.1f, DEEP).Slab(0f, HIGH * 0.5f, DEEP * 0.5f - 0.05f, LONG, HIGH, 0.1f);
            for (int side = -1; side <= 1; side += 2) kit.Paint(steel * 0.95f).Slab(side * (LONG * 0.5f - 0.05f), HIGH * 0.5f, 0f, 0.1f, HIGH, DEEP);
            kit.Paint(steel * 0.5f).Slab(0f, 0.04f, 0f, LONG - 0.1f, 0.08f, DEEP - 0.1f);
            float front = -DEEP * 0.5f + 0.05f;
            kit.Paint(steel).Slab((LEFT - LONG * 0.5f) * 0.5f, HIGH * 0.5f, front, LONG * 0.5f + LEFT, HIGH, 0.1f).Slab((RIGHT + LONG * 0.5f) * 0.5f, HIGH * 0.5f, front, LONG * 0.5f - RIGHT, HIGH, 0.1f);
            kit.Paint(steel).Slab((LEFT + RIGHT) * 0.5f, SILL * 0.5f, front, RIGHT - LEFT, SILL, 0.1f).Slab((LEFT + RIGHT) * 0.5f, (TOP + HIGH) * 0.5f, front, RIGHT - LEFT, HIGH - TOP, 0.1f);
            for (int i = 0; i < 7; i++)
            {
                float x = -LONG * 0.5f + (i + 0.5f) * LONG / 7f;
                bool isOpen = x > LEFT && x < RIGHT;
                kit.Paint(kit.Vary(steel * 0.76f, 0.05f)).Panel(new Vector3(x, isOpen ? SILL * 0.5f : HIGH * 0.5f, front - 0.07f), Vector3.back, 0.3f, (isOpen ? SILL : HIGH) * 0.8f);
            }
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 0; i < 3; i++) kit.Paint(kit.Vary(steel * 0.76f, 0.05f)).Panel(new Vector3(side * (LONG * 0.5f + 0.02f), HIGH * 0.5f, (i - 1) * 0.75f), Vector3.right * side, 0.3f, HIGH * 0.85f);
            }
            kit.Paint(RUST).Panel(new Vector3(-1.95f, 0.5f, front - 0.09f), Vector3.back, 0.5f, 0.45f);
            // The room glows warm behind the counter, also from far above.
            kit.Paint(HOT_GLASS, 0.3f).Panel(new Vector3((LEFT + RIGHT) * 0.5f, 1.35f, DEEP * 0.5f - 0.11f), Vector3.back, RIGHT - LEFT, 2.2f);
            kit.Paint(HOT_GLASS, 0.22f).Panel(new Vector3((LEFT + RIGHT) * 0.5f, 0.1f, 0f), Vector3.up, RIGHT - LEFT, DEEP - 0.3f);
            kit.Paint(PLANK * 0.85f).Slab((LEFT + RIGHT) * 0.5f, SILL + 0.06f, front - 0.18f, RIGHT - LEFT + 0.2f, 0.12f, 0.75f);
            for (int i = -1; i <= 1; i += 2) kit.Paint(STEEL * 0.5f).Bone(new Vector3((LEFT + RIGHT) * 0.5f + i * 1.4f, 0.4f, front - 0.08f), new Vector3((LEFT + RIGHT) * 0.5f + i * 1.4f, SILL, front - 0.5f), 0.04f, 0.04f, 4);

            kit.Paint(STEEL * 0.75f).Slab(-1.2f, 2.8f, 0.1f, 0.9f, 0.4f, 0.9f).Slab(1.2f, 2.7f, 0.2f, 1.3f, 0.2f, 1f);
            Rack(kit, new Vector3(2.2f, 0f, -1.2f), 14f, 3);
            kit.At(new Vector3(-1.2f, 0f, 2.6f), new Vector3(0f, 160f, 0f));
            FloodMast(kit, 5f, 0.6f);
            kit.At(new Vector3(-1.7f, 0f, -2f));
            Sandbags(kit, 1.5f, 3);
            return;
        }

        // Three crates under a plank are the counter, and more of them the store.
        kit.At(Vector3.zero, new Vector3(0f, 3f, 0f));
        Crate(kit, -1.1f, 0f, -0.35f, 0.9f, 4f);
        Crate(kit, 0f, 0f, -0.3f, 0.86f, -7f);
        Crate(kit, 1.05f, 0f, -0.35f, 0.88f, 11f);
        kit.Paint(PLANK * 1.05f).Slab(0f, 0.95f, -0.52f, 3.1f, 0.08f, 0.34f).Slab(new Vector3(0.05f, 0.95f, -0.17f), new Vector3(3f, 0.08f, 0.32f), new Vector3(0f, 1.2f, 0f));
        Crate(kit, -1.45f, 0f, 1.05f, 0.85f, 12f);
        Crate(kit, -1.4f, 0.85f, 1.1f, 0.7f, -8f);
        Crate(kit, 1.5f, 0f, 1.15f, 0.8f, -15f);
        kit.At(Vector3.zero);
        // The tarp slides up along its poles, so the front ones are far too long for it.
        Vector3[] feet = { new Vector3(-2.08f, 0f, -0.95f), new Vector3(1.98f, 0f, -0.85f), new Vector3(1.87f, 0f, 1.78f), new Vector3(-1.98f, 0f, 1.68f) };
        for (int i = 0; i < 4; i++) kit.Paint(WOOD).Bone(feet[i], feet[i] * 0.97f + Vector3.up * (i < 2 ? 3.2f : i == 2 ? 3.22f : 2.97f), 0.06f, 0.05f, 4);
        Rack(kit, new Vector3(2.35f, 0f, -0.75f), 12f, 2);
        kit.At(new Vector3(-0.7f, 0f, -1.9f), new Vector3(0f, -6f, 0f));
        Sandbags(kit, 2.5f, 1);
    }

    // The part that lifts. Built around its hinge, and hanging down from it toward the front.
    private static void ArmoryLid(MeshKit kit, bool isStrong)
    {
        kit.At(Vector3.zero);
        if (isStrong)
        {
            kit.At(Vector3.zero, new Vector3(0f, 7f, 0f)).Paint(STEEL * 0.62f).Slab(0f, 0f, -0.78f, 3.4f, 0.09f, 1.5f);
            for (int i = 0; i < 6; i++) kit.Paint(kit.Vary(STEEL * 0.5f, 0.05f)).Slab(-1.4f + i * 0.56f, 0.05f, -0.78f, 0.08f, 0.05f, 1.46f);
            kit.Paint(OCHRE * 0.9f).Panel(new Vector3(0f, 0f, -1.54f), Vector3.back, 3.3f, 0.09f);
            // Seen from below, with a strip of lamps for the counter.
            kit.Paint(STEEL * 0.45f, 0.06f).Panel(new Vector3(0f, -0.046f, -0.78f), Vector3.down, 3.4f, 1.5f);
            kit.Paint(HOT_GLASS, 0.9f).Panel(new Vector3(0f, -0.06f, -0.5f), Vector3.down, 2.2f, 0.1f);
            for (int side = -1; side <= 1; side += 2) kit.Paint(STEEL * 0.45f).Bone(new Vector3(side * 1.6f, -0.03f, -1.3f), new Vector3(side * 1.6f, -0.62f, -0.06f), 0.035f, 0.035f, 4);
            return;
        }
        Vector3 hinge = ArmoryHinge(false);
        Vector3 a = new Vector3(-2f, 1.95f, -0.9f) - hinge, b = new Vector3(1.9f, 2.1f, -0.8f) - hinge, c = new Vector3(1.8f, 3.1f, 1.7f) - hinge, d = new Vector3(-1.9f, 2.85f, 1.6f) - hinge, sag = new Vector3(0f, 2.2f, 0.4f) - hinge;
        Vector3[] edge = { a, b, c, d };
        for (int i = 0; i < 4; i++)
        {
            Vector3 next = edge[(i + 1) % 4];
            kit.Paint(kit.Vary(TARP, 0.08f)).Patch(Vector3.up, edge[i], next, sag);
            kit.Paint(TARP * 0.7f, 0.03f).Patch(Vector3.down, edge[i], next, sag);
        }
        for (int i = 0; i < 2; i++) kit.Paint(CLOTH * 0.8f).Bone(edge[i], edge[i] + Vector3.down * 0.28f, 0.03f, 0.012f, 4); // Loose ends of the rope.
    }

    // Only there while somebody looks in: what lies on the counter, what hangs behind it, and the light over both.
    private static void ArmoryInside(MeshKit kit, bool isStrong)
    {
        Color brass = new Color(0.85f, 0.62f, 0.26f), can = new Color(0.36f, 0.43f, 0.33f);
        void Gun(Vector3 at, float turn, float size, bool isWood)
        {
            // On the wall, muzzle to the left.
            kit.At(at, new Vector3(0f, 0f, turn));
            kit.Paint(DARK * 3.2f).Slab(new Vector3(-0.3f, 0.02f, 0f) * size, new Vector3(0.75f, 0.04f, 0.04f) * size, default).Slab(new Vector3(0.12f, 0f, 0f) * size, new Vector3(0.34f, 0.1f, 0.06f) * size, default);
            kit.Paint(isWood ? SurvivorArt.WOOD : DARK * 2.6f).Slab(new Vector3(0.42f, -0.03f, 0f) * size, new Vector3(0.3f, 0.11f, 0.055f) * size, new Vector3(0f, 0f, -8f)).Slab(new Vector3(-0.18f, 0f, -0.005f) * size, new Vector3(0.28f, 0.07f, 0.06f) * size, default);
            kit.Paint(DARK * 2.6f).Slab(new Vector3(0.08f, -0.12f, 0f) * size, new Vector3(0.07f, 0.17f, 0.045f) * size, new Vector3(0f, 0f, 14f));
        }
        void Can(float x, float y, float z, float yaw) => kit.At(new Vector3(x, y, z), new Vector3(0f, yaw, 0f)).Paint(kit.Vary(can, 0.08f)).Slab(0f, 0.11f, 0f, 0.3f, 0.22f, 0.16f).Paint(can * 0.7f).Slab(0f, 0.23f, 0f, 0.32f, 0.03f, 0.18f).Paint(OCHRE).Panel(new Vector3(0f, 0.12f, -0.085f), Vector3.back, 0.18f, 0.06f);
        void Rounds(float x, float y, float z, int count)
        {
            for (int i = 0; i < count; i++) kit.At(new Vector3(x + i % 5 * 0.055f, y, z + i / 5 * 0.06f)).Paint(brass).Bone(Vector3.zero, Vector3.up * 0.09f, 0.02f, 0.02f, 5).Paint(brass * 0.7f).Bone(Vector3.up * 0.09f, Vector3.up * 0.13f, 0.018f, 0.005f, 5);
        }
        void Lantern(Vector3 at)
        {
            kit.At(at).Paint(new Color(0.95f, 0.56f, 0.24f), 1f).Slab(0f, 0f, 0f, 0.13f, 0.2f, 0.13f).Paint(DARK * 2f).Slab(0f, 0.12f, 0f, 0.18f, 0.04f, 0.18f).Slab(0f, -0.12f, 0f, 0.18f, 0.04f, 0.18f).Bone(Vector3.up * 0.13f, Vector3.up * 0.34f, 0.01f, 0.01f, 3);
        }

        if (isStrong)
        {
            // In the room of the container, which stands turned by seven degrees.
            kit.Origin = Vector3.zero;
            Vector3 In(float x, float y, float z) => new Vector3(-0.1f, 0f, 0.6f) + Quaternion.Euler(0f, 7f, 0f) * new Vector3(x, y, z);
            kit.At(new Vector3(-0.1f, 0f, 0.6f), new Vector3(0f, 7f, 0f));
            kit.Paint(new Color(0.34f, 0.36f, 0.38f)).Panel(new Vector3(0.25f, 1.35f, 1.08f), Vector3.back, 4.2f, 2.3f);
            for (int i = 0; i < 6; i++) kit.Paint(new Color(0.26f, 0.28f, 0.3f)).Slab(0.25f, 0.55f + i * 0.36f, 1.07f, 4.1f, 0.03f, 0.03f);
            kit.Paint(PLANK * 0.7f).Panel(new Vector3(0.25f, 0.11f, 0f), Vector3.up, 4.2f, 2.2f).Panel(new Vector3(0.25f, 2.48f, 0f), Vector3.down, 4.2f, 2.2f);
            // Shelves of ammunition on both sides of the wall of guns.
            for (int side = -1; side <= 1; side += 2)
            {
                kit.At(In(side * 1.45f + 0.25f, 0f, 0.88f), new Vector3(0f, 7f, 0f));
                for (int shelf = 0; shelf < 4; shelf++) kit.Paint(STEEL * 0.6f).Slab(0f, 0.5f + shelf * 0.5f, 0f, 1f, 0.05f, 0.36f);
            }
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 0; i < 9; i++)
                {
                    Vector3 at = In(side * 1.45f - 0.08f + i % 3 * 0.33f, 0.53f + i / 3 * 0.5f, 0.84f);
                    Can(at.x, at.y, at.z, 7f + kit.Range(-7f, 7f));
                }
            }
            for (int i = 0; i < 5; i++) Gun(In(0.25f, 0.98f + i * 0.3f, 1.0f), i % 2 == 0 ? 2f : -2f, 0.95f, i % 2 == 0);
            // On the counter.
            Vector3 left = In(-1f, 0.9f, -1.3f), right = In(1.35f, 0.9f, -1.32f);
            Can(left.x, left.y, left.z, 22f);
            Rounds(left.x + 0.28f, left.y, left.z - 0.05f, 10);
            Can(right.x, right.y, right.z, -8f);
            Can(right.x - 0.02f, right.y + 0.25f, right.z, 12f);
            // A vise.
            kit.At(In(0.98f, 0.9f, -1.35f), new Vector3(0f, 20f, 0f)).Paint(STEEL * 0.7f).Slab(0f, 0.05f, 0f, 0.18f, 0.1f, 0.14f).Slab(-0.05f, 0.15f, 0f, 0.05f, 0.14f, 0.13f).Slab(0.05f, 0.15f, 0f, 0.05f, 0.14f, 0.13f).Paint(OCHRE).Bone(new Vector3(0.06f, 0.13f, 0f), new Vector3(0.24f, 0.13f, 0f), 0.014f, 0.014f, 4);
            Lantern(In(-0.75f, 2.25f, -0.3f));
            Lantern(In(1.1f, 2.25f, -0.3f));
            kit.LampLit(In(0.1f, 2.2f, -0.65f), 4.5f, 1.1f);
            return;
        }

        // A wall of old boards for the guns, with nothing behind it but the camp.
        kit.At(new Vector3(0.05f, 0f, 1.5f));
        for (int i = 0; i < 4; i++) kit.Paint(kit.Vary(PLANK * 0.75f, 0.14f)).Slab(new Vector3(kit.Range(-0.06f, 0.06f), 0.95f + i * 0.36f, 0f), new Vector3(2.1f, 0.33f, 0.06f), new Vector3(0f, 0f, kit.Range(-1.5f, 1.5f)));
        for (int side = -1; side <= 1; side += 2) kit.Paint(WOOD * 0.7f).Slab(side * 0.9f, 1.1f, 0.06f, 0.1f, 2.2f, 0.08f);
        Gun(new Vector3(0.05f, 1.95f, 1.42f), 3f, 1f, true);
        Gun(new Vector3(0f, 1.6f, 1.42f), -4f, 0.9f, true);
        Can(-1.2f, 0.99f, -0.4f, 14f);
        Rounds(-0.86f, 0.99f, -0.45f, 7);
        Can(1.2f, 0.99f, -0.36f, -20f);
        // A tin of oil and a rag.
        kit.At(new Vector3(0.86f, 0.99f, -0.5f)).Paint(FADED_RED).Bone(Vector3.zero, Vector3.up * 0.13f, 0.05f, 0.05f, 7).Paint(STEEL).Bone(Vector3.up * 0.13f, new Vector3(0.05f, 0.22f, 0f), 0.02f, 0.008f, 5);
        Lantern(new Vector3(-0.6f, 1.12f + 0.99f - 1f, -0.3f));
        Lantern(new Vector3(0.75f, 2.2f, 0.75f));
        kit.LampLit(new Vector3(-0.5f, 1.35f, -0.35f), 2.4f, 0.7f).LampLit(new Vector3(0.7f, 2.1f, 0.55f), 3.4f, 0.9f);
    }

    private static void ArmoryShop(StringBuilder log, Transform root, SerializedProperty shops, Transform armory, bool isStrong, Material scenery, Material people)
    {
        string rank = isStrong ? "Camp4_" : "Camp1_";
        int seed = isStrong ? 4000 : 1000;
        // Lit by lamps that are painted on, in the colors of whatever they shine on.
        Material inside = SectorArt.Scenery("CampInside", new Color(1.5f, 1.12f, 0.72f)), vendorLook = CombatArt.Make("CampVendor", CombatArt.STYLIZED);
        inside.SetFloat("_GlowPaint", 1f);
        vendorLook.CopyPropertiesFromMaterial(people);
        vendorLook.SetColor("_GlowColor", new Color(1.5f, 1.12f, 0.72f));
        vendorLook.SetFloat("_GlowPaint", 1f);

        Transform Pivot(Transform parent, string name, Vector3 at)
        {
            Transform pivot = new GameObject(name).transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = at;
            return pivot;
        }
        MeshKit Kit(int part, Action<MeshKit, bool> build)
        {
            var kit = new MeshKit(seed + part) { ShadeReach = 0.5f, Wear = 0.07f };
            build(kit, isStrong);
            return kit;
        }

        Transform hinge = Pivot(armory, "Lid hinge", ArmoryHinge(isStrong));
        Transform lid = Show(hinge, "Lid", SectorArt.Save(log, MESHES, rank + "ArmoryLid", Kit(12, ArmoryLid), Matrix4x4.identity, false, true), scenery).transform;
        MeshRenderer room = Show(armory, "Inside", SectorArt.Save(log, MESHES, rank + "ArmoryInside", Kit(13, ArmoryInside), Matrix4x4.identity, false, true), inside);

        // Behind the counter, facing whoever comes in.
        Vector3 stand = isStrong ? new Vector3(0f, 0.08f, -0.05f) : new Vector3(0f, 0f, 0.3f);
        Transform spot = Pivot(room.transform, "Vendor spot", stand);
        spot.localRotation = Quaternion.Euler(0f, isStrong ? 187f : 180f, 0f);
        spot.localScale = Vector3.one * (FIGURE_SCALE / ARMORY_SCALE);
        MeshKit smith = VendorArt.Gunsmith(isStrong);
        smith.LampLit(isStrong ? new Vector3(0.3f, 2.2f, 1f) : new Vector3(0.45f, 1.3f, 0.9f), 2.8f, isStrong ? 0.9f : 0.7f);
        Transform vendor = Show(spot, "Vendor", SectorArt.Save(log, MESHES, rank + "Gunsmith", smith, Matrix4x4.identity, true, false), vendorLook).transform;
        room.gameObject.SetActive(false);

        shops.arraySize = 1;
        SerializedProperty shop = shops.GetArrayElementAtIndex(0);
        Quaternion turn = Quaternion.Euler(0f, ARMORY_YAW, 0f);
        Vector3 focus = ARMORY + turn * (stand * ARMORY_SCALE) + Vector3.up * 1.6f;
        shop.FindPropertyRelative("building").intValue = (int)SanctuaryBuilding.Armory;
        shop.FindPropertyRelative("focus").vector3Value = focus;
        shop.FindPropertyRelative("tallEye").vector3Value = focus + turn * new Vector3(0f, 1.15f, -6.5f);
        shop.FindPropertyRelative("wideEye").vector3Value = focus + turn * new Vector3(0f, 1.2f, -7.6f);
        shop.FindPropertyRelative("tilt").floatValue = 11f;
        shop.FindPropertyRelative("tallView").floatValue = 30f;
        shop.FindPropertyRelative("wideView").floatValue = 40f;
        shop.FindPropertyRelative("lid").objectReferenceValue = lid;
        shop.FindPropertyRelative("shut").floatValue = isStrong ? HATCH : 0f;
        shop.FindPropertyRelative("open").floatValue = isStrong ? 16f : 24f;
        shop.FindPropertyRelative("inside").objectReferenceValue = room.gameObject;
        shop.FindPropertyRelative("vendor").objectReferenceValue = vendor;
        List(shop.FindPropertyRelative("shades"), new List<UnityEngine.Object> { armory.GetComponent<MeshRenderer>(), lid.GetComponent<MeshRenderer>(), root.Find("Signs").GetComponent<MeshRenderer>() });
        room.shadowCastingMode = vendor.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        lid.localRotation = Quaternion.Euler(isStrong ? HATCH : 0f, 0f, 0f);
    }

    private static void Hospital(MeshKit kit, bool isStrong)
    {
        kit.At(Vector3.zero, new Vector3(0f, 186f, 0f));
        Tent(kit, 4f, 4.4f, isStrong ? LINEN * 0.95f : CANVAS * 0.85f, isStrong, isStrong ? 0f : 0.28f, isStrong ? 0.55f : 0.16f);
        if (isStrong)
        {
            kit.At(new Vector3(1.6f, 0f, -2.7f), new Vector3(0f, 170f, 0f));
            MedStack(kit, 1.2f, 2);
        }
        else
        {
            kit.At(Vector3.zero);
            MedCrate(kit, new Vector3(1.5f, 0f, -2.7f), 24f, 0.7f, true);
            kit.Paint(CREAM * 0.8f).Panel(new Vector3(-0.4f, 1.35f, -2.38f), Vector3.back, 0.75f, 0.75f, 5f);
            Cross(kit, new Vector3(-0.4f, 1.35f, -2.42f), Vector3.back, 0.55f, TEAL);
        }
        // One lamp on a pole is all there is at first.
        kit.At(new Vector3(-1.85f, 0f, -2.6f)).Paint(WOOD * 0.8f).Bone(Vector3.zero, new Vector3(0.05f, 2.3f, 0f), 0.06f, 0.045f, 4).Bone(new Vector3(0.05f, 2.25f, 0f), new Vector3(-0.35f, 2.3f, -0.1f), 0.035f, 0.03f, 4);
        kit.Paint(HOT_GLASS, 0.85f).Slab(-0.35f, 2.08f, -0.1f, 0.2f, 0.28f, 0.2f);
    }

    private static readonly Color HOT_GLASS = new Color(0.62f, 0.45f, 0.24f);

    private static void Workshop(MeshKit kit, bool isStrong)
    {
        kit.At(Vector3.zero, new Vector3(0f, 180f, 0f));
        if (isStrong)
        {
            SceneryKit.Warehouse(kit, 6.4f, 3.7f, 4.6f, new Color(0.6f, 0.49f, 0.32f), 2, 0);
            // Skylights: from above the roof is most of what shows.
            for (int i = -1; i <= 1; i++) kit.Paint(HOT_GLASS, 0.35f).Slab(i * 1.9f, 4.05f, 0.9f, 0.9f, 0.5f, 0.9f);
            kit.Paint(HOT_GLASS, 0.55f).Panel(new Vector3(-1.6f, 0.95f, 2.42f), Vector3.forward, 2.1f, 1.7f);
            Panes(kit, new Vector3(0f, 3.1f, 2.36f), Vector3.forward, 4.6f, 0.55f, 7, 0.6f);
            kit.At(new Vector3(3.2f, 0f, -3.4f), new Vector3(0f, 184f, 0f));
            Generator(kit, FADED_RED);
            // A small crane that reaches over the yard, clear of the sign.
            Vector3 foot = new Vector3(-3.9f, 0f, -1.4f), top = foot + Vector3.up * 5.2f, tip = top + new Vector3(0.5f, 0.5f, -2.6f);
            kit.At(Vector3.zero).Paint(OCHRE).Bone(foot, top, 0.17f, 0.13f, 4).Bone(top - Vector3.up * 0.3f, tip, 0.12f, 0.08f, 4);
            kit.Paint(DARK * 2f).Bone(tip, tip + Vector3.down * 2.3f, 0.03f, 0.03f, 3).Slab(tip + Vector3.down * 2.5f, new Vector3(0.75f, 0.5f, 0.55f));
            return;
        }

        Color wall = SectorArt.WALLS[2] * 0.7f;
        kit.Paint(wall).Slab(0f, 1.5f, -1.9f, 5.8f, 3f, 0.25f).Slab(-2.8f, 1.5f, 0f, 0.25f, 3f, 4f).Slab(2.8f, 1.1f, 0.1f, 0.25f, 2.2f, 3.6f);
        // Half of the roof came down.
        kit.Paint(RUST * 0.9f).Slab(new Vector3(-1.4f, 3.05f, 0f), new Vector3(3f, 0.14f, 4.3f), new Vector3(0f, 0f, 3f));
        kit.Paint(RUST * 0.75f).Slab(new Vector3(1.5f, 1.9f, -0.3f), new Vector3(3.1f, 0.14f, 3.6f), new Vector3(0f, 0f, -36f));
        kit.Paint(wall * 1.1f).Slab(-2.3f, 1.5f, 2f, 1.1f, 3f, 0.25f);
        kit.Paint(WOOD).Slab(new Vector3(0.1f, 2.9f, 2f), new Vector3(4f, 0.22f, 0.22f), new Vector3(0f, 0f, -5f)).Slab(1.9f, 1.35f, 2f, 0.2f, 2.7f, 0.2f);
        kit.Paint(DARK).Panel(new Vector3(-0.2f, 1.2f, -1.72f), Vector3.forward, 5f, 2.4f);
        kit.At(new Vector3(0.7f, 0f, -0.9f), new Vector3(0f, 196f, 0f));
        Car(kit, SectorArt.CARS[1], 1, true);
        kit.At(new Vector3(-2.6f, 0f, -2.9f));
        Drum(kit, Vector3.zero, RUST);
        Drum(kit, new Vector3(0.8f, 0f, 0.1f), GRAY_TEAL, true);
        for (int i = 0; i < 9; i++) kit.At(Vector3.zero).Paint(kit.Vary(wall, 0.15f)).Slab(new Vector3(kit.Range(-3.4f, 3.4f), 0.12f, kit.Range(-3.4f, -2.2f)), new Vector3(kit.Range(0.25f, 0.7f), 0.28f, 0.4f), new Vector3(kit.Range(-14f, 14f), kit.Range(0f, 180f), 0f));
    }

    private static void Campfire(MeshKit kit, bool isStrong)
    {
        kit.At(Vector3.zero);
        if (!isStrong)
        {
            Drum(kit, Vector3.zero, RUST * 0.8f);
            kit.Paint(HOT_GLASS, 0.6f).Lathe(new Vector3(0f, 0.93f, 0f), Vector3.zero, Vector3.one, 8, false, new Vector2(0.27f, 0f), new Vector2(0.1f, 0.03f));
            for (int i = 0; i < 7; i++)
            {
                // Holes punched into the drum, all over it: a tidy row looks like a face.
                Vector3 way = Quaternion.Euler(0f, 22.5f + Mathf.Floor(i * 2.6f % 8f) * 45f, 0f) * Vector3.forward;
                kit.Paint(HOT_GLASS, 0.8f).Panel(way * 0.305f + Vector3.up * (0.14f + i * 0.09f), way, 0.06f, 0.06f, 45f);
            }
            for (int i = 0; i < 10; i++)
            {
                float angle = i * 36f + kit.Range(-14f, 14f);
                Vector3 at = Quaternion.Euler(0f, angle, 0f) * Vector3.forward * kit.Range(2.7f, 3.5f);
                kit.Paint(kit.Vary(SectorArt.CONCRETE * 0.75f, 0.14f)).Slab(at + Vector3.up * 0.12f, new Vector3(kit.Range(0.3f, 0.8f), kit.Range(0.2f, 0.4f), 0.45f), new Vector3(kit.Range(-12f, 12f), kit.Range(0f, 180f), 0f));
            }
            return;
        }

        for (int i = 0; i < 11; i++)
        {
            float angle = i * 360f / 11f;
            kit.Paint(kit.Vary(SectorArt.CONCRETE * 0.8f, 0.12f)).Brick(Quaternion.Euler(0f, angle, 0f) * Vector3.forward * 0.85f + Vector3.up * 0.17f, new Vector3(0.5f, 0.36f, 0.32f), 0.07f, new Vector3(0f, angle, 0f));
        }
        kit.Paint(HOT_GLASS * 0.7f, 0.5f).Spot(Vector3.up * 0.1f, 0.68f);
        for (int i = 0; i < 4; i++) kit.Paint(kit.Vary(WOOD * 0.7f, 0.15f)).Bone(Quaternion.Euler(0f, i * 90f + 20f, 0f) * Vector3.forward * 0.62f + Vector3.up * 0.12f, Vector3.up * 0.62f, 0.09f, 0.06f, 5);
        foreach (float angle in new[] { -62f, 0f, 62f })
        {
            kit.At(Quaternion.Euler(0f, angle, 0f) * Vector3.forward * 2.85f, new Vector3(0f, angle, 0f));
            kit.Paint(PLANK * 0.9f).Brick(new Vector3(0f, 0.45f, 0f), new Vector3(1.7f, 0.12f, 0.45f), 0.03f);
            for (int side = -1; side <= 1; side += 2) kit.Paint(WOOD * 0.8f).Slab(side * 0.65f, 0.2f, 0f, 0.16f, 0.4f, 0.4f);
        }
    }

    private static void Tank(MeshKit kit, Vector3 at, Color color)
    {
        kit.At(at);
        for (int i = 0; i < 4; i++) kit.Paint(WOOD * 0.8f).Slab((i & 1) * 1.3f - 0.65f, 0.75f, (i >> 1) * 1.3f - 0.65f, 0.14f, 1.5f, 0.14f);
        kit.Paint(PLANK * 0.7f).Slab(0f, 1.5f, 0f, 1.7f, 0.12f, 1.7f);
        kit.Paint(color).Lathe(new Vector3(0f, 1.56f, 0f), Vector3.zero, Vector3.one, 10, false, new Vector2(0.8f, 0f), new Vector2(0.8f, 1.3f), new Vector2(0.15f, 1.6f));
    }

    private static void WashingLine(MeshKit kit, Vector3 from, Vector3 to)
    {
        Vector3 along = (to - from) / 5f;
        kit.At(Vector3.zero).Paint(WOOD * 0.8f).Bone(from, from + Vector3.up * 2f, 0.06f, 0.05f, 4).Bone(to, to + Vector3.up * 2f, 0.06f, 0.05f, 4);
        kit.Paint(LINEN * 0.6f).Bone(from + Vector3.up * 1.9f, to + Vector3.up * 1.9f, 0.02f, 0.02f, 3);
        Color[] cloths = { LINEN * 0.9f, CLOTH, TARP * 1.3f, LINEN * 0.75f };
        for (int i = 0; i < 4; i++)
        {
            Vector3 left = from + along * (i + 0.6f) + Vector3.up * 1.88f, right = left + along * 0.75f, down = Vector3.down * kit.Range(0.7f, 1.05f);
            foreach (Vector3 face in new[] { Vector3.back, Vector3.forward }) kit.Paint(cloths[i]).Patch(face, left, right, right + down, left + down);
        }
    }

    private static void Bed(MeshKit kit, Vector3 at, float yaw)
    {
        kit.At(at, new Vector3(0f, yaw, 0f)).Paint(PLANK * 0.7f).Slab(0f, 0.18f, 0f, 2.1f, 0.36f, 0.95f).Paint(EARTH * 0.6f).Slab(0f, 0.2f, 0f, 1.9f, 0.38f, 0.75f);
        for (int i = 0; i < 8; i++) Tuft(kit, new Vector3(-0.8f + i % 4 * 0.52f, 0.38f, i / 4 * 0.4f - 0.2f), 0.6f, SectorArt.GRASS * 2f);
    }

    private static void Lamp(MeshKit kit, Vector3 at)
    {
        kit.At(at).Paint(WOOD * 0.7f).Bone(Vector3.zero, Vector3.up * 2.5f, 0.07f, 0.05f, 4).Paint(HOT_GLASS, 0.9f).Slab(0f, 2.6f, 0f, 0.26f, 0.34f, 0.26f).Paint(DARK * 1.6f).Slab(0f, 2.82f, 0f, 0.4f, 0.08f, 0.4f);
    }

    // What fills the ground between the buildings, and frames the fire from below.
    private static void Yard(MeshKit kit, bool isStrong)
    {
        if (isStrong)
        {
            kit.At(new Vector3(-5f, 0f, -9.6f), new Vector3(0f, 72f, 0f));
            Tent(kit, 2.3f, 2.7f, CANVAS, false, 0f, 0.3f);
            kit.At(new Vector3(5f, 0f, -9.6f), new Vector3(0f, -72f, 0f));
            Tent(kit, 2.3f, 2.7f, CANVAS * 0.9f, false, 0f, 0.3f);
            Tank(kit, new Vector3(-6.5f, 0f, 0.6f), GRAY_TEAL);
            Bed(kit, new Vector3(-3.4f, 0f, 1.6f), 6f);
            Bed(kit, new Vector3(-3.6f, 0f, 0f), 6f);
            WashingLine(kit, new Vector3(4.2f, 0f, -6.2f), new Vector3(6.6f, 0f, -5.4f));
            foreach (Vector3 at in LAMPS) Lamp(kit, at);
            for (int side = -1; side <= 1; side += 2)
            {
                kit.At(new Vector3(0.4f + side * 1.5f, 0f, 9.4f)).Paint(WOOD * 0.7f).Bone(Vector3.zero, Vector3.up * 3.3f, 0.07f, 0.05f, 5).Slab(0f, 3.1f, -0.05f, 0.95f, 0.08f, 0.08f);
                kit.Paint(CLOTH).Patch(Vector3.back, new Vector3(-0.42f, 3.08f, -0.1f), new Vector3(0.42f, 3.08f, -0.1f), new Vector3(0.4f, 1.5f, -0.14f), new Vector3(0f, 1.75f, -0.16f), new Vector3(-0.4f, 1.45f, -0.14f));
                kit.Paint(CREAM * 0.9f).Panel(new Vector3(0f, 2.5f, -0.15f), Vector3.back, 0.36f, 0.36f, 45f);
            }
            kit.At(new Vector3(7.7f, 0f, 9.4f), new Vector3(0f, 170f, 0f));
            MedStack(kit, 1.4f, 2);
            kit.At(new Vector3(-7.9f, 0f, 15.4f), new Vector3(0f, 172f, 0f));
            Car(kit, SectorArt.CARS[1], 0, true);
            kit.At(new Vector3(-5.6f, 0f, 13.2f));
            Crate(kit, 0f, 0f, 0f, 1f, 8f);
            Crate(kit, 1.05f, 0f, 0.1f, 0.9f, -5f);
            Crate(kit, 0.4f, 1f, 0f, 0.8f, 20f);
            return;
        }

        kit.At(new Vector3(-5f, 0f, -9.6f), new Vector3(0f, 72f, 0f));
        Tent(kit, 2.2f, 2.6f, CANVAS * 0.75f, false, 0.4f, 0.08f);
        // A bedroll in the open, for whoever has no tent.
        kit.At(new Vector3(4.2f, 0f, -8.2f), new Vector3(0f, 24f, 0f)).Paint(TARP).Brick(new Vector3(0f, 0.09f, 0f), new Vector3(0.9f, 0.16f, 2f), 0.05f).Paint(LINEN * 0.6f).Brick(new Vector3(0f, 0.24f, 0.75f), new Vector3(0.65f, 0.18f, 0.35f), 0.05f);
        WashingLine(kit, new Vector3(4.2f, 0f, -6.2f), new Vector3(6.6f, 0f, -5.4f));
        kit.At(new Vector3(-6f, 0f, -1.8f));
        Drum(kit, Vector3.zero, GRAY_TEAL * 0.8f);
        Drum(kit, new Vector3(0.75f, 0f, 0.25f), RUST);
        kit.At(new Vector3(-5.6f, 0f, 1.6f), new Vector3(0f, 62f, 0f));
        Car(kit, SectorArt.CARS[3 % SectorArt.CARS.Length], 1);
        kit.At(new Vector3(7.4f, 0f, 9.4f), new Vector3(0f, 118f, 0f));
        Car(kit, SectorArt.CARS[0], 2);
        kit.At(new Vector3(-7.9f, 0f, 15.4f), new Vector3(0f, 160f, 0f));
        Car(kit, SectorArt.CARS[1], 1, true);
        for (int i = 0; i < 34; i++)
        {
            Vector3 at = new Vector3(kit.Range(-8f, 8f), 0.1f, kit.Range(-10f, 18f));
            if (Trodden(at) < 1.5f || (at - FIRE).magnitude < 4f) continue;
            kit.At(Vector3.zero).Paint(kit.Vary(i % 3 == 0 ? RUST * 0.8f : SectorArt.CONCRETE * 0.7f, 0.14f)).Slab(at, new Vector3(kit.Range(0.3f, 0.9f), kit.Range(0.15f, 0.4f), kit.Range(0.3f, 0.6f)), new Vector3(kit.Range(-14f, 14f), kit.Range(0f, 180f), 0f));
        }
    }
    #endregion
}
