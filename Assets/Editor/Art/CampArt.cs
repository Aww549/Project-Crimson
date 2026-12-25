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
/// the camera looks along +Z, so the front of every building faces -Z. The buildings are in the other half of this class.
/// </summary>
public static partial class CampArt
{
    private const string PREFABS = "Assets/Resources/Camp/", MESHES = "Assets/Prefabs/Camp/";
    private const string PROFILE = "Assets/Settings/SampleSceneProfile.asset";
    private const float GATE_X = -4.6f, WALL_Z = 21.5f, GATE = 2.4f; // Half as wide as the gate is.
    private const float DISTANCE = 34f, FIGURE_SCALE = 1.2f; // A little larger than life, to read from up there.
    private const float TILT = 45f; // How far the camera looks down, in degrees.
    private const float ARMORY_YAW = -12f, ARMORY_SCALE = 1.25f, HOSPITAL_YAW = 9f, HOSPITAL_SCALE = 1.2f, WORKSHOP_YAW = 7f, WORKSHOP_SCALE = 1.15f, FIRE_SCALE = 1.2f;
    private const int RANKS = 4;
    private const int PEOPLE = 7; // A full roster, and the rescue that can push it over its cap.
    private static readonly Vector3 FIRE = new Vector3(0f, 0f, -6.5f), ARMORY = new Vector3(-4.8f, 0f, 8f), HOSPITAL = new Vector3(4.9f, 0f, 3.6f), WORKSHOP = new Vector3(4.3f, 0f, 14.9f), CROSSING = new Vector3(0.2f, 0f, 3f), LOOK_AT = new Vector3(0f, 0f, 5.2f);
    private static int Lamps(int rank) => rank >= 3 ? 1 : 0; // How many of these are up.
    private static readonly Vector3[] LAMPS = { new Vector3(-1.4f, 0f, 13f) };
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
        // Whoever walks alone, a person or a zombie. The shader numbers them 3 and 4.
        Material walker = CombatArt.Make("CampWalker", CombatArt.STYLIZED), prowler = CombatArt.Make("CampProwler", CombatArt.STYLIZED);
        walker.CopyPropertiesFromMaterial(squad);
        walker.SetFloat("_Walk", 3f);
        walker.SetFloat("_StepLength", 0.62f);
        walker.SetFloat("_Swing", 0.42f);
        walker.SetFloat("_Bob", 0.03f);
        prowler.CopyPropertiesFromMaterial(CombatArt.Load("Zombie"));
        prowler.SetFloat("_Walk", 4f);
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
        for (int rank = 1; rank <= RANKS; rank++) Camp(log, rank, camp, people, walker, prowler, halos);
        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    private static void Camp(StringBuilder log, int rank, Material scenery, Material people, Material walker, Material prowler, Material[] halos)
    {
        var root = new GameObject("Camp_Rank" + rank);
        try
        {
            Transform Part(string name, int seed, Action<MeshKit, int> build, Vector3 at = default, float yaw = 0f, float scale = 1f)
            {
                var kit = new MeshKit(rank * 1000 + seed) { ShadeReach = 1.1f, Wear = 0.07f };
                build(kit, rank);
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
            Transform hospital = Part("Hospital", 4, Hospital, HOSPITAL, HOSPITAL_YAW, HOSPITAL_SCALE), workshop = Part("Workshop", 5, Workshop, WORKSHOP, WORKSHOP_YAW, WORKSHOP_SCALE);
            Part("Campfire", 6, Campfire, FIRE, 0f, FIRE_SCALE);

            var fire = new MeshKit(rank * 1000 + 7) { ShadeReach = 0.05f };
            Flames(fire, Vector3.zero, 0.65f + rank * 0.1f, rank >= 3 ? 7 : 5);
            MeshRenderer flame = Show(root.transform, "Flame", SectorArt.Save(log, MESHES, $"Camp{rank}_Flame", fire, Matrix4x4.identity, false, true), scenery);
            flame.shadowCastingMode = ShadowCastingMode.Off;
            flame.transform.localPosition = FIRE + Vector3.up * (rank > 1 ? 0.36f : 1f);

            var lights = new Dictionary<SanctuaryBuilding, MeshRenderer>
            {
                [SanctuaryBuilding.Armory] = Halo(root.transform, halos[0], "Armory", ARMORY + new Vector3(0f, 0f, -0.2f), -12f, new Vector2(3.2f, 2.9f), 0.7f, 0f),
                [SanctuaryBuilding.Hospital] = Halo(root.transform, halos[0], "Hospital", HOSPITAL, 9f, new Vector2(2.75f, 3f), 0.7f, 0.3f),
                [SanctuaryBuilding.Workshop] = Halo(root.transform, halos[0], "Workshop", WORKSHOP, 7f, new Vector2(3.9f, 3.1f), 0.7f, 0.55f),
                [SanctuaryBuilding.Campfire] = Halo(root.transform, halos[0], "Campfire", FIRE, 0f, new Vector2(1.5f, 1.5f), 1.5f, 0.8f)
            };
            BiomeLook look = Light(root.transform, rank);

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
            Shops(log, root.transform, saved.FindProperty("shops"), rank, armory, hospital, workshop, scenery, people);
            List(saved.FindProperty("flames"), new List<UnityEngine.Object> { flame.transform });
            List(saved.FindProperty("rankLamps"), RankLamps(log, root.transform, rank, scenery));
            saved.FindProperty("haloIdle").objectReferenceValue = halos[0];
            saved.FindProperty("haloCalled").objectReferenceValue = halos[1];
            saved.FindProperty("haloPressed").objectReferenceValue = halos[2];
            saved.FindProperty("haloHover").objectReferenceValue = halos[3];
            var bed = new MeshKit(rank * 1000 + 70) { ShadeReach = 0.4f, Wear = 0.07f };
            Cot(bed, rank);
            var crew = new SerializedObject(root.AddComponent<CampCrew>());
            People(root.transform, crew, SectorArt.Save(log, MESHES, $"Camp{rank}_Cot", bed, Matrix4x4.identity, true, true), rank, scenery, people);
            foreach (bool isFemale in new[] { false, true })
            {
                string name = isFemale ? "Patient_F" : "Patient_M";
                crew.FindProperty(isFemale ? "patientWoman" : "patientMan").objectReferenceValue = rank == 1 ? SectorArt.Save(log, MESHES, name, PeopleArt.Patient(isFemale), Matrix4x4.identity, false, false) : AssetDatabase.LoadAssetAtPath<Mesh>(MESHES + name + ".asset");
            }
            SeatedPeople(log, crew.FindProperty("seated"), rank == 1);
            crew.FindProperty("fire").objectReferenceValue = flame.transform;
            crew.ApplyModifiedPropertiesWithoutUndo();
            saved.FindProperty("crew").objectReferenceValue = crew.targetObject;
            saved.FindProperty("hero").objectReferenceValue = Hero(log, root.transform, rank, flame.transform, people);
            Visitors(log, root, rank, walker, prowler);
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

    private static BiomeLook Light(Transform root, int rank)
    {
        float share = (rank - 1f) / (RANKS - 1f);
        BiomeLook look = SectorArt.Look(new Color(1f, 0.74f, 0.55f), Mathf.Lerp(0.95f, 1.15f, share), new Vector3(36f, 38f, 0f), Color.Lerp(new Color(0.27f, 0.27f, 0.35f), new Color(0.34f, 0.31f, 0.37f), share), new Color(0.4f, 0.24f, 0.19f), new Color(0.45f, 0.27f, 0.16f));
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

    // Around the fire with a gap toward the camera, so nobody sits in front of it. The first ones in the roster are in the best places.
    private const float RING = 2.7f, OPENING = 122f;

    private static float FireAngle(int seat) => Mathf.Lerp(-OPENING, OPENING, seat / (PEOPLE - 1f));

    // Whoever recovers lies outside the Hospital: five in a row before its door, two along its wall. The best seen come first.
    private static readonly (Vector3 at, float yaw)[] SICKBEDS =
    {
        (new Vector3(4.35f, 0f, -2.05f), 4f), (new Vector3(5.4f, 0f, -2.15f), -3f), (new Vector3(6.4f, 0f, -2f), 2f), (new Vector3(3.3f, 0f, -2.2f), -5f),
        (new Vector3(1.3f, 0f, 2.3f), 5f), (new Vector3(1.25f, 0f, 4.7f), -2f), (new Vector3(2.3f, 0f, -0.1f), 82f)
    };
    private const int EMPTY_BEDS = 2; // These stand there even when nobody needs them, as a part of the yard.

    private static float CotHigh(int rank) => rank == 1 ? 0.14f : rank == 2 ? 0.42f : rank == 3 ? 0.62f : 0.72f;

    private static void People(Transform root, SerializedObject saved, Mesh cot, int rank, Material scenery, Material people)
    {
        const float PATIENT = 1.08f; // As large as whoever sits at the fire.
        int[] order = { 2, 4, 3, 1, 5, 0, 6 };
        SerializedProperty fire = saved.FindProperty("fireplaces"), beds = saved.FindProperty("sickbeds");
        fire.arraySize = beds.arraySize = PEOPLE;
        void Place(SerializedProperty entry, string name, Transform parent, GameObject all, Vector3 at, float yaw, float scale, Matrix4x4 pose)
        {
            MeshRenderer body = Show(parent, name, null, people);
            body.transform.SetLocalPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
            body.transform.localScale = Vector3.one * scale;
            Transform neck = new GameObject("Neck").transform;
            neck.SetParent(body.transform, false);
            neck.SetLocalPositionAndRotation(pose.MultiplyPoint3x4(SpecialistLooks.NECK), pose.rotation);
            MeshRenderer head = Show(neck, "Head", null, people);
            head.transform.localPosition = -SpecialistLooks.NECK;
            entry.FindPropertyRelative("all").objectReferenceValue = all != null ? all : body.gameObject;
            entry.FindPropertyRelative("body").objectReferenceValue = body.GetComponent<MeshFilter>();
            entry.FindPropertyRelative("skin").objectReferenceValue = body;
            entry.FindPropertyRelative("neck").objectReferenceValue = neck;
            entry.FindPropertyRelative("head").objectReferenceValue = head.GetComponent<MeshFilter>();
        }
        for (int i = 0; i < PEOPLE; i++)
        {
            float angle = FireAngle(order[i]);
            Place(fire.GetArrayElementAtIndex(i), "Fireplace " + i, root, null, FIRE + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * RING, angle + 180f + (i % 2 == 0 ? 9f : -8f), FIGURE_SCALE, Matrix4x4.identity);

            (Vector3 at, float yaw) = SICKBEDS[i];
            var sickbed = new GameObject("Sickbed " + i);
            sickbed.transform.SetParent(root, false);
            Place(beds.GetArrayElementAtIndex(i), "Hospital place " + i, sickbed.transform, sickbed, at + Vector3.up * CotHigh(rank), yaw + 180f, FIGURE_SCALE * PATIENT, MeshKit.LYING);
            // Whoever lies in a bed only has the shadow of the bed.
            var body = (MeshFilter)beds.GetArrayElementAtIndex(i).FindPropertyRelative("body").objectReferenceValue;
            foreach (MeshRenderer part in body.GetComponentsInChildren<MeshRenderer>()) part.shadowCastingMode = ShadowCastingMode.Off;
            if (i < EMPTY_BEDS) continue;
            Transform bed = Show(sickbed.transform, "Cot " + i, cot, scenery).transform;
            bed.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw + 180f, 0f));
        }
    }

    // The player's own corner, left of the fire. Laid out so it can become the way into the hero's own screen later.
    private static readonly Vector3 HERO = new Vector3(-4.15f, 0f, -3.35f); // Out of the shadow of the wall.
    // What stands behind them. Up there a phone sees 6.3 meters to each side, so no roof may reach further.
    private static readonly Vector3 HERO_ROOM = new Vector3(-5.05f, 0f, -1f);
    private const float TANK_X = -5.95f;
    private const float HERO_YAW = 138f;

    private static Vector3 Beside(float right, float forward, float up = 0f) => HERO + Quaternion.Euler(0f, HERO_YAW, 0f) * new Vector3(right, up, forward);

    // The table for the pistol stands at the right hand.
    private static float TableHigh(int rank) => rank == 1 ? 0.62f : rank == 2 ? 0.92f : 0.8f;

    private static CampHero Hero(StringBuilder log, Transform root, int rank, Transform fire, Material people)
    {
        bool isFemale = PlayerVisuals.IS_LEADER_FEMALE;
        MeshRenderer Piece(Transform parent, LeaderArt.Piece piece, Vector3 at, Vector3 pivot)
        {
            MeshRenderer made = Show(parent, "Leader " + piece, SectorArt.Save(log, MESHES, $"Camp{rank}_Leader{piece}", LeaderArt.Resting(rank, isFemale, piece), Matrix4x4.Translate(-pivot), piece == LeaderArt.Piece.Body, false), people);
            made.transform.localPosition = at;
            return made;
        }
        Transform Pivot(Transform parent, string name, Vector3 at)
        {
            Transform pivot = new GameObject(name).transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = at;
            return pivot;
        }
        Vector3 lower = Vector3.down * SpecialistLooks.SITTING, neckAt = SpecialistLooks.NECK, right = LeaderArt.Shoulder(isFemale, 1), left = LeaderArt.Shoulder(isFemale, -1);
        Transform body = Piece(root, LeaderArt.Piece.Body, HERO, Vector3.zero).transform;
        body.localRotation = Quaternion.Euler(0f, HERO_YAW, 0f);
        body.localScale = Vector3.one * FIGURE_SCALE;
        Transform neck = Pivot(body, "Neck", neckAt + lower), rightArm = Pivot(body, "Right shoulder", right + lower), leftArm = Pivot(body, "Left shoulder", left + lower);
        Piece(neck, LeaderArt.Piece.Head, Vector3.zero, neckAt);
        // Their shadows fall on the body anyway.
        Piece(rightArm, LeaderArt.Piece.RightArm, Vector3.zero, right).shadowCastingMode = ShadowCastingMode.Off;
        Piece(leftArm, LeaderArt.Piece.LeftArm, Vector3.zero, left).shadowCastingMode = ShadowCastingMode.Off;
        MeshRenderer held = Piece(rightArm, LeaderArt.Piece.Pistol, LeaderArt.GRIP - right, Vector3.zero), down = Piece(root, LeaderArt.Piece.Pistol, Beside(0.78f, 0.12f, TableHigh(rank) + 0.075f), Vector3.zero);
        held.transform.localRotation = Quaternion.Euler(8f, -12f, 0f);
        down.transform.localRotation = Quaternion.Euler(0f, HERO_YAW - 40f, 90f);
        down.transform.localScale = Vector3.one * FIGURE_SCALE;
        held.shadowCastingMode = down.shadowCastingMode = ShadowCastingMode.Off;
        down.gameObject.SetActive(false);

        CampHero hero = body.gameObject.AddComponent<CampHero>();
        var saved = new SerializedObject(hero);
        saved.FindProperty("body").objectReferenceValue = body;
        saved.FindProperty("neck").objectReferenceValue = neck;
        saved.FindProperty("rightArm").objectReferenceValue = rightArm;
        saved.FindProperty("leftArm").objectReferenceValue = leftArm;
        saved.FindProperty("held").objectReferenceValue = held.gameObject;
        saved.FindProperty("down").objectReferenceValue = down.gameObject;
        saved.FindProperty("fire").objectReferenceValue = fire;
        saved.ApplyModifiedPropertiesWithoutUndo();
        return hero;
    }

    // Where the guard stands: on the platform right of the gate, and later on a walkway behind the wall.
    private static Vector3 GuardPost(int rank) => rank == 2 ? new Vector3(GATE_X + GATE + 1.9f, 2.57f, WALL_Z - 0.95f) : new Vector3(2.3f, 2.1f, WALL_Z - 0.85f);

    private static void Visitors(StringBuilder log, GameObject root, int rank, Material walker, Material prowler)
    {
        const string FIGURES = "Assets/Prefabs/Figures/";
        CampWalker Walker(string name, Mesh mesh, Material material, float feet, float speed, float turning, params CampWalker.Stop[] route)
        {
            var made = new GameObject(name);
            made.transform.SetParent(root.transform, false);
            made.transform.localPosition = route[0].at;
            MeshRenderer view = Show(made.transform, name + " body", mesh, material);
            view.transform.localScale = Vector3.one * FIGURE_SCALE;
            view.transform.localPosition = Vector3.up * (feet * FIGURE_SCALE);
            if (material == prowler) view.transform.localRotation = Quaternion.Euler(0f, 180f, 0f); // Enemies are built to face the squad.
            var saved = new SerializedObject(made.AddComponent<CampWalker>());
            saved.FindProperty("view").objectReferenceValue = view;
            saved.FindProperty("speed").floatValue = speed;
            saved.FindProperty("turning").floatValue = turning;
            SerializedProperty stops = saved.FindProperty("route");
            stops.arraySize = route.Length;
            for (int i = 0; i < route.Length; i++)
            {
                SerializedProperty stop = stops.GetArrayElementAtIndex(i);
                stop.FindPropertyRelative("at").vector3Value = route[i].at;
                stop.FindPropertyRelative("wait").floatValue = route[i].wait;
                stop.FindPropertyRelative("facing").vector3Value = route[i].facing;
                stop.FindPropertyRelative("isWorking").boolValue = route[i].isWorking;
            }
            saved.ApplyModifiedPropertiesWithoutUndo();
            made.SetActive(false);
            return made.GetComponent<CampWalker>();
        }
        CampWalker.Stop By(float x, float z) => new CampWalker.Stop { at = new Vector3(x, 0f, z) };
        CampWalker.Stop Stay(float x, float z, float wait, float lookX, float lookZ, bool isWorking) => new CampWalker.Stop { at = new Vector3(x, 0f, z), wait = wait, facing = new Vector3(lookX, 0f, lookZ), isWorking = isWorking };

        var visitors = new SerializedObject(root.AddComponent<CampVisitors>());
        // From behind one house to behind the other, with a long look at the lights.
        visitors.FindProperty("zombie").objectReferenceValue = Walker("Zombie outside", AssetDatabase.LoadAssetAtPath<Mesh>(FIGURES + "Shambler_1.asset"), prowler, 1f, 0.85f, 60f,
            By(9f, 37.5f), By(3.4f, 35.5f), By(1.9f, 31f), rank <= 2 ? Stay(0.4f, 28.4f, 5.5f, -1.5f, 5f, false) : Stay(2.7f, 26.6f, 6.5f, 2f, 5f, false), By(-3.4f, 30.2f), Stay(-5.2f, 31.4f, 2.4f, GATE_X, 5f, false), By(-9.6f, 33.6f), By(-13f, 41.5f), By(-15.5f, 43f));
        if (rank >= 2)
        {
            Mesh gardener = SectorArt.Save(log, MESHES, $"Camp{rank}_Gardener", CampFolkArt.Gardener(rank), Matrix4x4.identity, true, false);
            // Out from behind the Workshop, down the path to the plants, and back the same way.
            CampWalker.Stop[] way = rank == 2
                ? new[] { By(4.4f, 18.9f), By(0.4f, 18.6f), By(-0.7f, 14f), By(0.3f, 8.5f), By(-0.2f, 4.6f), Stay(-1.9f, 3f, 6f, -3.6f, 2.6f, true), Stay(-2.6f, 1.2f, 5f, -3.3f, 2.5f, true), By(-1.2f, 2.2f), By(0.2f, 5f), By(0.3f, 9f), By(-0.7f, 14f), By(0.4f, 18.4f), By(4.4f, 18.9f) }
                : new[] { By(4.4f, 18.9f), By(0.4f, 18.6f), By(-0.5f, 14.5f), By(0.3f, 8.5f), By(-0.1f, 5f), Stay(-1.8f, 3.2f, 5.5f, -3.4f, 3.1f, true), Stay(-2f, 1.6f, 5.5f, -3.6f, 1.6f, true), By(-0.9f, 2.9f), By(0.2f, 5.4f), By(0.3f, 9f), By(-0.5f, 14.5f), By(0.4f, 18.4f), By(4.4f, 18.9f) };
            visitors.FindProperty("gardener").objectReferenceValue = Walker("Gardener", gardener, walker, 0f, 1.25f, 150f, way);

            MeshRenderer guard = Show(root.transform, "Guard", SectorArt.Save(log, MESHES, $"Camp{rank}_Guard", CampFolkArt.Guard(rank), Matrix4x4.identity, true, false), walker);
            guard.transform.localPosition = GuardPost(rank);
            guard.transform.localScale = Vector3.one * FIGURE_SCALE;
            guard.shadowCastingMode = ShadowCastingMode.Off; // It would fall on the wall, out of sight.
            visitors.FindProperty("guard").objectReferenceValue = guard.transform;
        }
        visitors.ApplyModifiedPropertiesWithoutUndo();
    }

    // Only the camp needs them, so they load with it and not with a run.
    private static void SeatedPeople(StringBuilder log, SerializedProperty list, bool isFirst)
    {
        var classes = (SpecialistClass[])Enum.GetValues(typeof(SpecialistClass));
        list.arraySize = classes.Length;
        for (int i = 0; i < classes.Length; i++)
        {
            SerializedProperty entry = list.GetArrayElementAtIndex(i);
            entry.FindPropertyRelative("specialistClass").intValue = (int)classes[i];
            foreach (bool isFemale in new[] { false, true })
            {
                var tiers = new List<UnityEngine.Object>();
                for (int tier = 1; tier <= SpecialistRules.TOP_TIER; tier++)
                {
                    string name = $"Seated_{classes[i]}{tier}_{(isFemale ? "F" : "M")}";
                    // The same for every Rank, so only the first one builds them.
                    Mesh mesh = isFirst ? SectorArt.Save(log, MESHES, name, SpecialistArt.Build(classes[i], tier, isFemale, SpecialistArt.Pose.Seated), Matrix4x4.Scale(ModelArt.SpecialistBuild(classes[i])), true, false) : AssetDatabase.LoadAssetAtPath<Mesh>(MESHES + name + ".asset");
                    tiers.Add(mesh);
                }
                List(entry.FindPropertyRelative(isFemale ? "women" : "men"), tiers);
            }
        }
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

    private static void Ground(MeshKit kit, int rank)
    {
        bool isStrong = rank >= 3;
        const float CELL = 1.2f;
        for (float x = -14.4f; x < 14.3f; x += CELL)
        {
            for (float z = -18f; z < WALL_Z + 1f; z += CELL)
            {
                var middle = new Vector3(x + CELL * 0.5f, 0f, z + CELL * 0.5f);
                float worn = Mathf.Min(Trodden(middle), (middle - FIRE).magnitude - 2.6f);
                // Trodden bare where people walk, grown over everywhere else.
                Color color = Color.Lerp(EARTH * 1.25f, Color.Lerp(EARTH, SectorArt.GRASS, isStrong ? 0.6f : 0.4f) * 0.8f, Mathf.InverseLerp(0.7f, 2.6f, worn));
                // Swept earth, then gravel, then stone.
                bool isPaved = rank == 4 && worn < 0.95f;
                if (rank == 3 && worn < 1f) color = Color.Lerp(EARTH * 1.25f, PAVING, 0.55f);
                if (isPaved) color = PAVING;
                kit.Paint(kit.Vary(color, 0.035f)).Patch(Vector3.up, new Vector3(x, 0f, z), new Vector3(x, 0f, z + CELL), new Vector3(x + CELL, 0f, z + CELL), new Vector3(x + CELL, 0f, z));
                if (isPaved) kit.Paint(PAVING * 0.75f).Panel(new Vector3(x, 0.006f, middle.z), Vector3.up, 0.05f, CELL).Panel(new Vector3(middle.x, 0.006f, z), Vector3.up, CELL, 0.05f);
            }
        }
        for (int i = 0; i < 100 - rank * 15; i++)
        {
            var at = new Vector3(kit.Range(-9.5f, 9.5f), 0f, kit.Range(-11f, 20f));
            if (Trodden(at) > 1.7f && (at - FIRE).magnitude > 4.2f) Tuft(kit, at, isStrong ? 0.35f : 0.45f, isStrong ? SectorArt.GRASS : SectorArt.DRY * 0.8f);
        }
        if (!isStrong)
        {
            for (int i = 0; i < 9; i++) kit.Paint(EARTH * 0.85f).Spot(new Vector3(kit.Range(-5f, 5f), 0.012f, kit.Range(0f, 12f)), kit.Range(0.3f, 0.8f));
        }

        // Shaders here know no lamps, so their light lies on the ground.
        kit.Lamplight(FIRE, 3.7f + rank * 0.3f, 0.38f + rank * 0.02f);
        kit.Lamplight(new Vector3(-5.1f, 0f, -2.3f), 1.75f, 0.4f + rank * 0.02f);
        // Two pools of light must not touch, or the edge of the second one shows.
        kit.Lamplight(new Vector3(isStrong ? 4.4f : 2.9f, 0f, 0.5f), isStrong ? 2.2f : 1.6f, isStrong ? 0.3f : 0.2f);
        kit.Lamplight(new Vector3(GATE_X, 0f, WALL_Z - 1.6f), isStrong ? 3.6f : 2.6f, isStrong ? 0.36f : 0.28f);
        if (rank == 1) return;
        kit.Lamplight(new Vector3(-4.4f, 0f, 4.6f), 1.7f + rank * 0.3f, 0.18f + rank * 0.03f);
        kit.Lamplight(new Vector3(4.4f, 0f, 11f), 2f + rank * 0.4f, 0.2f + rank * 0.03f);
        for (int i = 0; i < Lamps(rank); i++) kit.Lamplight(LAMPS[i], 1.7f, 0.25f);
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
    private static void Wall(MeshKit kit, int rank)
    {
        bool isStrong = rank >= 3;
        const float LOW = 0.5f;
        Vector3 left = new Vector3(GATE_X - GATE - 0.3f, 0f, WALL_Z), right = new Vector3(GATE_X + GATE + 0.3f, 0f, WALL_Z);
        var rows = new (Vector3 from, Vector3 to, float share)[] { (CORNERS[0], left, 1f), (right, CORNERS[1], 1f), (CORNERS[1], CORNERS[2], 0.85f), (CORNERS[2], CORNERS[3], LOW), (CORNERS[3], CORNERS[0], 0.85f) };
        foreach ((Vector3 from, Vector3 to, float share) in rows)
        {
            if (rank == 4) Row(from, to, 2.5f, (at, yaw, length) => Concrete(kit, at, yaw, length, 3.6f * share));
            else if (rank == 3) Row(from, to, 2f, (at, yaw, length) => Plates(kit, at, yaw, length, 3.3f * share));
            else if (rank == 2) Row(from, to, 2.2f, (at, yaw, length) => Palisade(kit, at, yaw, length, 3f * share));
            else Row(from, to, 1.45f, (at, yaw, length) => Scrap(kit, at, yaw, length, share));
        }
        if (isStrong) SteelGate(kit, rank == 4);
        else TimberGate(kit, rank == 2);
        RankSockets(kit, rank);
        if (rank == 4) Graffiti(kit);
    }

    private static void Concrete(MeshKit kit, Vector3 at, float yaw, float length, float high)
    {
        kit.At(at, new Vector3(0f, yaw, 0f)).Paint(kit.Vary(SectorArt.CONCRETE * 0.9f, 0.06f)).Slab(0f, high * 0.5f, 0f, length - 0.06f, high, 0.45f);
        kit.Paint(SectorArt.CONCRETE * 0.65f).Panel(new Vector3(0f, high * 0.7f, -0.24f), Vector3.back, length * 0.6f, high * 0.09f);
        kit.Paint(SectorArt.CONCRETE * 1.1f).Slab(0f, high + 0.05f, 0f, length, 0.14f, 0.6f);
        for (int wire = 0; wire < 2; wire++) kit.Paint(STEEL * 0.7f, NO_SHADOW).Bone(new Vector3(-length * 0.5f, high + 0.3f + wire * 0.24f, 0f), new Vector3(length * 0.5f, high + 0.3f + wire * 0.24f, 0f), 0.03f, 0.03f, 3);
    }

    // Logs from the woods outside, all of a height and sharpened, with a rail to hold them.
    private static void Palisade(MeshKit kit, Vector3 at, float yaw, float length, float high)
    {
        const int LOGS = 5;
        kit.At(at, new Vector3(0f, yaw, 0f));
        for (int i = 0; i < LOGS; i++)
        {
            float x = (i - (LOGS - 1) * 0.5f) * length / LOGS, tall = high * kit.Range(0.96f, 1.03f), wide = length / LOGS * 0.54f;
            kit.Paint(kit.Vary(WOOD * 1.15f, 0.12f)).Bone(new Vector3(x, 0f, 0f), new Vector3(x, tall, 0f), wide, wide * 0.92f, 6);
            kit.Paint(PLANK * 1.05f).Bone(new Vector3(x, tall, 0f), new Vector3(x, tall + 0.34f, 0f), wide * 0.92f, 0.02f, 6);
        }
        foreach (float rail in new[] { 0.3f, 0.78f }) kit.Paint(WOOD * 0.85f).Slab(0f, high * rail, -0.27f, length, 0.15f, 0.09f);
    }

    // Matching sheets of steel on a low footing, bolted to posts, with wire on top.
    private static void Plates(MeshKit kit, Vector3 at, float yaw, float length, float high)
    {
        Color sheet = kit.Vary(GRAY_TEAL * 0.95f, 0.05f);
        kit.At(at, new Vector3(0f, yaw, 0f)).Paint(SectorArt.CONCRETE * 0.8f).Slab(0f, 0.3f, 0f, length, 0.6f, 0.6f);
        kit.Paint(sheet).Slab(0f, 0.55f + (high - 0.55f) * 0.5f, 0f, length, high - 0.55f, 0.12f);
        for (int i = -1; i <= 1; i++) kit.Paint(sheet * 0.8f).Panel(new Vector3(i * length * 0.3f, high * 0.6f, -0.075f), Vector3.back, 0.12f, (high - 0.55f) * 0.92f);
        kit.Paint(STEEL * 0.55f).Slab(length * 0.5f, high * 0.54f, -0.05f, 0.2f, high * 1.08f, 0.24f).Slab(0f, high, -0.02f, length, 0.12f, 0.2f);
        for (int wire = 0; wire < 2; wire++) kit.Paint(STEEL * 0.7f, NO_SHADOW).Bone(new Vector3(-length * 0.5f, high + 0.24f + wire * 0.2f, 0f), new Vector3(length * 0.5f, high + 0.24f + wire * 0.2f, 0f), 0.03f, 0.03f, 3);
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
    // The boards themselves are pieces of their own, because they make way when somebody steps in.
    private static void Signs(MeshKit kit, int rank)
    {
        // The Armory has its board on two posts at the back of the roof, so nothing hides what it sells.
        Board board = BoardOf(SanctuaryBuilding.Armory, rank);
        float roof = rank == 2 ? 2.4f : 2.6f;
        kit.At(ARMORY, new Vector3(0f, ARMORY_YAW, 0f)).Paint(rank >= 3 ? STEEL * 0.5f : WOOD * 0.8f);
        for (int side = -1; side <= 1; side += 2) kit.Bone(new Vector3(board.at.x + side * 0.9f, roof, board.at.z + 0.25f) * ARMORY_SCALE, new Vector3(board.at.x + side * 0.9f, board.at.y - 0.25f, board.at.z) * ARMORY_SCALE, 0.08f, 0.07f, 5);
    }

    private struct Board
    {
        public Vector3 at; // Its middle, inside its building.
        public Color board, ink;
        public float letters;
    }

    // On the roof at the back, over the door, over the gates.
    private static Board BoardOf(SanctuaryBuilding building, int rank)
    {
        bool isStrong = rank >= 3;
        switch (building)
        {
            case SanctuaryBuilding.Armory: return new Board { at = isStrong ? new Vector3(-0.1f, 3.35f, 1.3f) : rank == 2 ? new Vector3(0f, 3.4f, 1.2f) : new Vector3(0f, 3.6f, 1.45f), board = isStrong ? GRAY_TEAL * 0.7f : PLANK * 0.7f, ink = CREAM * 1.3f, letters = 0.75f };
            case SanctuaryBuilding.Hospital: return new Board { at = new Vector3(-0.25f, 3.05f, -2.4f), board = isStrong ? CREAM * 0.95f : LINEN * (rank == 2 ? 0.85f : 0.75f), ink = TEAL * (isStrong ? 0.8f : 0.7f), letters = 0.64f };
            default: return new Board { at = new Vector3(-0.1f, isStrong ? 3.75f : 3.35f, -2.35f), board = RUST * (isStrong ? 0.75f : 0.6f), ink = CREAM * 1.3f, letters = 0.78f };
        }
    }

    private const float TIP = 35f; // How far the boards lean back, in degrees.

    private static void Sign(MeshKit kit, Vector3 at, float yaw, string text, float high, Color board, Color ink, int rank)
    {
        bool isSteel = rank >= 3;
        float wide = (text.Length * 4 - 1) * high / 5f + high * 0.75f, tall = high * 1.6f;
        Vector3 facing = Quaternion.Euler(TIP, 0f, 0f) * Vector3.back, up = Quaternion.Euler(TIP, 0f, 0f) * Vector3.up;
        kit.At(at, new Vector3(0f, yaw, rank >= 2 ? 0f : kit.Range(-1.6f, 1.6f)));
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
        bool isStrong = rank >= 3;
        for (int count = 1; count <= RANKS; count++)
        {
            var kit = new MeshKit(rank * 1000 + 11) { ShadeReach = 0.05f };
            for (int i = 0; i < count; i++) kit.Paint(new Color(0.85f, 0.6f, 0.28f), 1f).Slab(RankLamp(i, isStrong), new Vector3(0.36f, 0.44f, 0.36f));
            MeshRenderer lit = Show(root, "Rank lamps " + count, SectorArt.Save(log, MESHES, $"RankLamps{(isStrong ? "High" : "Low")}{count}", kit, Matrix4x4.identity, false, true), material);
            lit.shadowCastingMode = ShadowCastingMode.Off;
            lamps.Add(lit.gameObject);
        }
        return lamps;
    }

    private static Vector3 RankLamp(int index, bool isStrong) => new Vector3(GATE_X + (index - (RANKS - 1) * 0.5f) * 1.1f, isStrong ? 5.35f : 4.85f, WALL_Z - 0.5f);

    // Dark glass under a small roof. The light is a little larger, and covers it.
    private static void RankSockets(MeshKit kit, int rank)
    {
        bool isStrong = rank >= 3;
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

    // Four letters the crew built from what the road left them, bolted to the old board on two rails, with light behind them.
    private static void Home(MeshKit kit, float high)
    {
        const float TALL = 0.84f, HALF = TALL * 0.5f, DEEP = 0.13f;
        Quaternion lean = Quaternion.Euler(TIP, 0f, 0f);
        // From here X runs along the board, Y up its slope, and -Z toward whoever reads it.
        kit.At(new Vector3(GATE_X, 0f, WALL_Z) + new Vector3(0f, high, -0.85f) + lean * new Vector3(0f, 0f, -0.27f), new Vector3(TIP, 0f, 0f));
        foreach (float rail in new[] { -0.24f, 0.24f }) kit.Paint(STEEL * 0.5f).Slab(0f, rail, 0.1f, 4.62f, 0.07f, 0.07f);
        for (int side = -1; side <= 1; side += 2) foreach (float rail in new[] { -0.24f, 0.24f }) kit.Paint(STEEL * 0.6f).Slab(side * 2.15f, rail, 0.17f, 0.12f, 0.12f, 0.12f);

        // A bar between two points of a letter, with the glow that shows around its edges.
        void Bar(Vector2 from, Vector2 to, float wide, Color color, float deep = DEEP, float front = 0f)
        {
            Vector2 way = to - from, middle = (from + to) * 0.5f;
            float angle = Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg;
            kit.Paint(color).Slab(new Vector3(middle.x, middle.y, -front), new Vector3(way.magnitude, wide, deep), new Vector3(0f, 0f, angle));
        }
        void Glow(Vector2 from, Vector2 to, float wide)
        {
            Vector2 way = to - from, middle = (from + to) * 0.5f;
            kit.Paint(HOT_GLASS, 0.85f).Slab(new Vector3(middle.x, middle.y, 0.13f), new Vector3(way.magnitude + 0.1f, wide + 0.12f, 0.02f), new Vector3(0f, 0f, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg));
        }
        void Bolt(float x, float y, float front = DEEP * 0.5f) => kit.Paint(STEEL * 0.35f).Slab(x, y, -front - 0.012f, 0.05f, 0.05f, 0.03f);

        // H: planks from three different fences.
        float left = -1.98f, right = -1.28f;
        foreach (float x in new[] { left, right }) Glow(new Vector2(x, -HALF), new Vector2(x, HALF), 0.24f);
        Glow(new Vector2(left, 0f), new Vector2(right, 0.02f), 0.2f);
        Color wood = new Color(0.82f, 0.62f, 0.38f);
        Bar(new Vector2(left - 0.06f, -HALF), new Vector2(left - 0.055f, HALF + 0.04f), 0.12f, wood);
        Bar(new Vector2(left + 0.065f, -HALF - 0.03f), new Vector2(left + 0.06f, HALF - 0.03f), 0.115f, wood * 0.86f);
        Bar(new Vector2(right - 0.06f, -HALF + 0.02f), new Vector2(right - 0.065f, HALF), 0.115f, wood * 0.92f);
        Bar(new Vector2(right + 0.065f, -HALF - 0.02f), new Vector2(right + 0.06f, HALF + 0.03f), 0.12f, wood * 1.06f);
        Bar(new Vector2(left - 0.1f, -0.03f), new Vector2(right + 0.1f, 0.03f), 0.18f, new Color(0.62f, 0.72f, 0.7f), 0.07f, 0.09f);
        foreach (float x in new[] { left, right }) Bolt(x, x < -1.6f ? -0.02f : 0.02f, 0.125f);

        // O: a pipe somebody bent, with the flange where it closes.
        const int SIDES = 12;
        const float ROUND = 0.36f;
        var center = new Vector2(-0.52f, 0f);
        for (int i = 0; i < SIDES; i++)
        {
            float a = (i + 0.5f) * Mathf.PI * 2f / SIDES, b = (i + 1.5f) * Mathf.PI * 2f / SIDES;
            Vector2 from = center + new Vector2(Mathf.Cos(a), Mathf.Sin(a) * 1.06f) * ROUND, to = center + new Vector2(Mathf.Cos(b), Mathf.Sin(b) * 1.06f) * ROUND;
            Glow(from, to, 0.18f);
            kit.Paint(i % 5 == 2 ? new Color(0.62f, 0.34f, 0.2f) : new Color(0.86f, 0.5f, 0.22f)).Bone(new Vector3(from.x, from.y, 0f), new Vector3(to.x, to.y, 0f), 0.092f, 0.092f, 6);
        }
        kit.Paint(STEEL * 1.2f).Slab(new Vector3(center.x + 0.02f, -ROUND * 1.06f, 0f), new Vector3(0.07f, 0.26f, 0.26f), Vector3.zero).Slab(new Vector3(center.x + 0.11f, -ROUND * 1.06f, 0f), new Vector3(0.05f, 0.26f, 0.26f), Vector3.zero);

        // M: the doors and the hood of two cars, with a number plate nobody took off.
        float first = 0.2f, last = 1.04f, tip = 0.62f;
        Color white = new Color(0.86f, 0.84f, 0.76f), teal = new Color(0.38f, 0.62f, 0.62f);
        foreach (float x in new[] { first, last }) Glow(new Vector2(x, -HALF), new Vector2(x, HALF), 0.17f);
        Glow(new Vector2(first, HALF - 0.05f), new Vector2(tip, -0.1f), 0.17f);
        Glow(new Vector2(last, HALF - 0.05f), new Vector2(tip, -0.1f), 0.17f);
        Bar(new Vector2(first, -HALF), new Vector2(first, HALF), 0.18f, white, 0.06f);
        Bar(new Vector2(last, -HALF - 0.02f), new Vector2(last - 0.01f, HALF + 0.01f), 0.18f, teal, 0.06f);
        Bar(new Vector2(first - 0.02f, HALF - 0.04f), new Vector2(tip + 0.03f, -0.13f), 0.17f, teal * 1.05f, 0.05f, 0.05f);
        Bar(new Vector2(last + 0.02f, HALF - 0.04f), new Vector2(tip - 0.03f, -0.13f), 0.17f, white * 0.92f, 0.05f, 0.08f);
        kit.Paint(new Color(0.9f, 0.74f, 0.3f)).Slab(new Vector3(first, -0.24f, -0.045f), new Vector3(0.24f, 0.1f, 0.02f), new Vector3(0f, 0f, 6f)).Paint(DARK).Slab(new Vector3(first, -0.24f, -0.056f), new Vector3(0.17f, 0.03f, 0.01f), new Vector3(0f, 0f, 6f));
        foreach (Vector2 bolt in new[] { new Vector2(first, HALF - 0.1f), new Vector2(last, HALF - 0.1f), new Vector2(tip, -0.08f), new Vector2(last, -HALF + 0.08f) }) Bolt(bolt.x, bolt.y, 0.1f);

        // E: steel beams, cut and welded. The lowest one is still in warning paint.
        float spine = 1.5f, reach = 2.06f;
        Color steel = new Color(0.68f, 0.72f, 0.76f);
        Glow(new Vector2(spine, -HALF), new Vector2(spine, HALF), 0.18f);
        foreach (float y in new[] { -HALF + 0.08f, 0f, HALF - 0.08f }) Glow(new Vector2(spine, y), new Vector2(reach - (y == 0f ? 0.1f : 0f), y), 0.15f);
        void Beam(Vector2 from, Vector2 to, Color color)
        {
            Bar(from, to, 0.17f, color, 0.05f, 0.05f);
            Bar(from, to, 0.07f, color * 0.62f, 0.1f);
            Bar(from, to, 0.17f, color * 0.85f, 0.04f, -0.05f);
        }
        Beam(new Vector2(spine, -HALF), new Vector2(spine, HALF), steel);
        Beam(new Vector2(spine, HALF - 0.085f), new Vector2(reach, HALF - 0.075f), steel * 1.06f);
        Beam(new Vector2(spine, 0f), new Vector2(reach - 0.1f, 0.01f), steel * 0.95f);
        for (int i = 0; i < 4; i++) Beam(new Vector2(Mathf.Lerp(spine, reach, i / 4f), -HALF + 0.085f), new Vector2(Mathf.Lerp(spine, reach, (i + 1) / 4f), -HALF + 0.085f), i % 2 == 0 ? new Color(0.92f, 0.7f, 0.22f) : DARK * 3.4f);
        kit.At(Vector3.zero);
    }

    // One pull of a brush through some points on a flat surface, uneven in width.
    private static void Brush(MeshKit kit, Vector3 middle, Vector3 across, Vector3 up, Vector3 facing, Vector2[] points, float wide, Color color)
    {
        kit.Paint(color);
        for (int i = 1; i < points.Length; i++)
        {
            Vector2 way = (points[i] - points[i - 1]).normalized, side = new Vector2(-way.y, way.x) * wide * 0.5f, from = points[i - 1] - way * wide * 0.3f, to = points[i] + way * wide * 0.3f;
            float start = kit.Range(0.85f, 1.1f), end = kit.Range(0.8f, 1.05f);
            Vector3 On(Vector2 point) => middle + across * point.x + up * point.y + facing * (0.004f * i);
            kit.Patch(facing, On(from + side * start), On(to + side * end), On(to - side * end), On(from - side * start));
        }
    }

    // What people leave on a wall once they mean to stay: their hands, a road that leads to a house, a tally of days.
    private static void Graffiti(MeshKit kit)
    {
        kit.At(new Vector3(0f, 0f, WALL_Z - 0.26f));
        Vector3 across = Vector3.right, up = Vector3.up, facing = Vector3.back;
        Color[] paints = { RUST * 1.6f, TEAL * 1.7f, OCHRE * 1.25f, CREAM * 1.4f, new Color(0.35f, 0.5f, 0.75f) };
        for (int i = 0; i < 7; i++)
        {
            Vector3 palm = new Vector3(3.9f + i * 0.36f, 2.72f + kit.Range(-0.16f, 0.2f), 0f);
            float size = kit.Range(0.8f, 1.15f);
            Color paint = paints[i % paints.Length];
            Brush(kit, palm, across, up, facing, new[] { new Vector2(0f, -0.05f) * size, new Vector2(0f, 0.04f) * size }, 0.15f * size, paint);
            for (int finger = 0; finger < 5; finger++)
            {
                float angle = (finger == 0 ? 62f : 30f - finger * 16f) * Mathf.Deg2Rad;
                var tip = new Vector2(-Mathf.Sin(angle), Mathf.Cos(angle)) * (finger == 0 ? 0.15f : 0.21f) * size;
                Brush(kit, palm, across, up, facing, new[] { tip * 0.45f, tip }, 0.042f * size, paint);
            }
        }
        // The road, and the house at its end.
        var road = new Vector3(7.6f, 2.45f, 0f);
        Brush(kit, road, across, up, facing, new[] { new Vector2(-0.95f, -0.55f), new Vector2(-0.45f, -0.3f), new Vector2(-0.5f, 0f), new Vector2(0f, 0.12f) }, 0.12f, paints[3]);
        Brush(kit, road, across, up, facing, new[] { new Vector2(0.05f, 0.02f), new Vector2(0.05f, 0.5f), new Vector2(0.72f, 0.5f), new Vector2(0.72f, 0f), new Vector2(0.05f, 0.02f) }, 0.08f, paints[2]);
        Brush(kit, road, across, up, facing, new[] { new Vector2(-0.06f, 0.48f), new Vector2(0.38f, 0.88f), new Vector2(0.84f, 0.48f) }, 0.09f, paints[0]);
        Brush(kit, road, across, up, facing, new[] { new Vector2(0.38f, 0.1f), new Vector2(0.38f, 0.28f) }, 0.15f, paints[2] * 1.15f);
        // Four and a stroke, four and a stroke.
        for (int week = 0; week < 5; week++)
        {
            var at = new Vector3(4f + week * 0.52f, 2.05f, 0f);
            for (int day = 0; day < 4; day++) Brush(kit, at, across, up, facing, new[] { new Vector2(day * 0.09f, kit.Range(-0.02f, 0.02f)), new Vector2(day * 0.09f + 0.01f, 0.27f) }, 0.035f, CREAM * 1.2f);
            if (week < 4) Brush(kit, at, across, up, facing, new[] { new Vector2(-0.06f, 0.02f), new Vector2(0.34f, 0.25f) }, 0.035f, CREAM * 1.2f);
        }
    }

    private static void TimberGate(MeshKit kit, bool isTidy, bool isOpen = false)
    {
        kit.At(new Vector3(GATE_X, 0f, WALL_Z));
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(WOOD * 0.95f).Bone(new Vector3(side * GATE, 0f, 0f), new Vector3(side * GATE * 0.98f, 4.7f, 0f), 0.24f, 0.19f, 6);
            kit.Paint(WOOD * 0.8f).Bone(new Vector3(side * GATE, 0f, -1.3f), new Vector3(side * GATE, 2.6f, -0.1f), 0.12f, 0.1f, 4);
            kit.Paint(HOT_GLASS, 0.9f).Slab(side * GATE, 3.2f, -0.42f, 0.28f, 0.38f, 0.28f).Paint(DARK * 1.6f).Slab(side * GATE, 3.45f, -0.42f, 0.4f, 0.08f, 0.4f);
        }
        kit.Paint(WOOD).Bone(new Vector3(-GATE - 0.5f, 4.15f, 0f), new Vector3(GATE + 0.5f, 4.3f, 0f), 0.18f, 0.16f, 6);
        Name(kit, 3.95f, isTidy ? new Color(0.3f, 0.36f, 0.35f) : PLANK * 0.7f, CREAM * 1.25f, 0f);
        for (int side = -1; side <= 1; side += 2)
        {
            // Two doors of planks, held shut by a beam. Open, they swing inward.
            if (isOpen) kit.At(new Vector3(GATE_X + side * GATE * 0.98f, 0f, WALL_Z + GATE * 0.5f), new Vector3(0f, side * 84f, 0f));
            else kit.At(new Vector3(GATE_X + side * GATE * 0.5f, 0f, WALL_Z), new Vector3(0f, 0f, side * -1.5f));
            for (int i = 0; i < 5; i++) kit.Paint(kit.Vary(PLANK * 1.05f, 0.1f)).Slab((i - 2) * 0.43f, 1.55f, 0f, 0.41f, 2.9f + kit.Range(-0.12f, 0.12f), 0.12f);
            kit.Paint(WOOD * 0.75f).Slab(0f, 0.6f, -0.12f, 2.1f, 0.2f, 0.1f).Slab(0f, 2.5f, -0.12f, 2.1f, 0.2f, 0.1f).Slab(new Vector3(0f, 1.55f, -0.11f), new Vector3(2.7f, 0.18f, 0.08f), new Vector3(0f, 0f, side * 42f));
        }
        if (!isOpen) kit.At(new Vector3(GATE_X, 0f, WALL_Z)).Paint(WOOD * 1.1f).Slab(new Vector3(0f, 1.35f, -0.28f), new Vector3(3.6f, 0.26f, 0.2f), new Vector3(0f, 0f, 2f));

        // Somebody keeps watch from a crooked platform, and later from two good ones.
        Lookout(kit, GATE_X + GATE + 1.9f, isTidy ? 0f : 1f, !isTidy); // No roof over the guard, or nobody would see them.
        if (isTidy) Lookout(kit, GATE_X - GATE - 1.7f, 0f);
    }

    private static void Lookout(MeshKit kit, float x, float crooked, bool hasRoof = true)
    {
        kit.At(new Vector3(x, 0f, WALL_Z - 1.1f), new Vector3(0f, 4f * crooked, 0f));
        for (int i = 0; i < 4; i++) kit.Paint(WOOD * 0.85f).Slab((i & 1) * 1.7f - 0.85f, hasRoof ? 2.1f : 1.65f, (i >> 1) * 1.4f - 0.7f, 0.16f, hasRoof ? 4.2f : 3.3f, 0.16f);
        kit.Paint(PLANK * 0.85f).Slab(0f, 2.5f, 0f, 2.1f, 0.14f, 1.8f).Slab(0f, 3.2f, -0.72f, 1.9f, 0.14f, 0.08f);
        if (crooked == 0f) kit.Paint(PLANK * 0.75f).Slab(0f, 2.9f, -0.76f, 1.9f, 0.55f, 0.07f);
        if (hasRoof) kit.Paint(TARP * 1.1f).Slab(new Vector3(0f, 4.3f, 0f), new Vector3(2.3f, 0.08f, 2f), new Vector3(-7f, 0f, 3f * crooked));
        for (int i = 0; i < 5; i++) kit.Paint(WOOD * 0.9f).Slab(1.35f, 0.35f + i * 0.5f, -0.4f, 0.06f, 0.08f, 0.6f);
    }

    private static void SteelGate(MeshKit kit, bool isStrongest, bool isOpen = false)
    {
        kit.At(new Vector3(GATE_X, 0f, WALL_Z));
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(SectorArt.CONCRETE * 1.05f).Slab(side * (GATE + 0.1f), 2.5f, 0f, 0.8f, 5f, 0.9f);
            kit.Paint(OCHRE).Panel(new Vector3(side * (GATE + 0.1f), 0.8f, -0.46f), Vector3.back, 0.8f, 0.35f).Panel(new Vector3(side * (GATE + 0.1f), 1.6f, -0.46f), Vector3.back, 0.8f, 0.35f);
            kit.Paint(HOT_GLASS, 0.9f).Slab(side * (GATE + 0.1f), 3.6f, -0.55f, 0.55f, 0.35f, 0.25f);
            if (isOpen) continue; // Rolled aside, behind the wall.
            for (int i = 0; i < 4; i++) kit.Paint(kit.Vary(STEEL * 0.85f, 0.05f)).Slab(side * (0.29f + i * 0.54f), 1.75f, 0f, 0.52f, 3.3f, 0.2f);
            for (int bar = 0; bar < 3; bar++) kit.Paint(STEEL * 0.55f).Slab(side * 1.1f, 0.5f + bar * 1.2f, -0.16f, 2.1f, 0.22f, 0.12f);
            kit.Paint(OCHRE * 1.1f).Panel(new Vector3(side * 1.1f, 1.1f, -0.24f), Vector3.back, 1.9f, 0.3f);
        }
        kit.Paint(STEEL * 0.6f).Slab(0f, 4.7f, 0f, GATE * 2f + 1f, 0.5f, 0.7f);
        // Somebody no longer thinks of it as a shelter.
        Color board = isStrongest ? TEAL * 0.8f : new Color(0.33f, 0.4f, 0.42f);
        Name(kit, 4.3f, board, isStrongest ? Color.Lerp(board, CREAM, 0.42f) : CREAM * 1.5f, isStrongest ? 0.3f : 0f);
        if (isStrongest) Home(kit, 4.3f);
        for (int side = isStrongest ? -1 : 1; side <= 1; side += 2)
        {
            kit.At(new Vector3(GATE_X + side * (GATE + 2f), 0f, WALL_Z - 0.4f), new Vector3(0f, 180f, 0f));
            Watchtower(kit, 4.4f, TEAL, 0.65f);
        }
        // A walkway behind the wall, for whoever is on guard.
        Vector3 post = GuardPost(3);
        kit.At(new Vector3(post.x, 0f, post.z)).Paint(STEEL * 0.75f).Slab(0f, post.y - 0.06f, 0f, 2.3f, 0.12f, 1f);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(STEEL * 0.55f).Slab(side * 1.05f, post.y * 0.5f, -0.4f, 0.12f, post.y, 0.12f).Slab(side * 1.05f, post.y + 0.45f, -0.46f, 0.07f, 0.9f, 0.07f);
            kit.Paint(OCHRE * 0.9f).Slab(0f, post.y + (side > 0 ? 0.88f : 0.48f), -0.46f, 2.2f, 0.07f, 0.05f);
        }
    }

    // Beyond the wall: a country road that somebody blocked, the first houses of a dead suburb, and the woods.
    private static void Outside(MeshKit kit, int rank)
    {
        bool isStrong = rank >= 3;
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

    // A crate and a bedroll. Two barrels with a map. A workbench under a tarp. A small shed with a light on.
    private static void HeroCorner(MeshKit kit, int rank)
    {
        Vector3 turn = new Vector3(0f, HERO_YAW, 0f);
        float table = TableHigh(rank);
        kit.At(HERO, turn);
        if (rank <= 2) Crate(kit, 0f, 0f, -0.05f, 0.5f, 6f);
        else
        {
            // A bench with a back, mended and later new.
            kit.Paint(PLANK * (rank == 4 ? 1.05f : 0.85f)).Slab(0f, 0.46f, -0.04f, 1.15f, 0.08f, 0.5f).Slab(new Vector3(0f, 0.86f, -0.31f), new Vector3(1.15f, 0.3f, 0.07f), new Vector3(-8f, 0f, 0f));
            for (int side = -1; side <= 1; side += 2) kit.Paint(WOOD * 0.85f).Slab(side * 0.48f, 0.23f, -0.04f, 0.09f, 0.46f, 0.42f).Slab(side * 0.48f, 0.7f, -0.29f, 0.08f, 0.6f, 0.07f);
            if (rank == 4) kit.Paint(new Color(0.24f, 0.4f, 0.62f)).Brick(new Vector3(-0.36f, 0.55f, -0.08f), new Vector3(0.36f, 0.14f, 0.36f), 0.05f, new Vector3(-14f, 0f, 0f));
        }

        // At the right hand, where the pistol goes.
        kit.At(Beside(0.82f, 0.1f), turn);
        if (rank == 1) Crate(kit, 0f, 0f, 0f, table, -11f);
        else if (rank == 2)
        {
            Drum(kit, Vector3.zero, GRAY_TEAL);
            Drum(kit, new Vector3(0.05f, 0f, -0.82f), GRAY_TEAL * 0.85f);
            // The road ahead, held down by a stone.
            kit.Paint(CREAM * 0.95f).Slab(new Vector3(0.05f, table + 0.02f, -0.82f), new Vector3(0.62f, 0.015f, 0.46f), new Vector3(0f, 14f, 0f)).Paint(RUST * 1.2f).Slab(new Vector3(0.02f, table + 0.032f, -0.8f), new Vector3(0.4f, 0.01f, 0.03f), new Vector3(0f, 38f, 0f)).Slab(new Vector3(0.14f, table + 0.032f, -0.92f), new Vector3(0.22f, 0.01f, 0.03f), new Vector3(0f, -22f, 0f)).Paint(STEEL * 0.7f).Brick(new Vector3(0.28f, table + 0.05f, -0.72f), Vector3.one * 0.09f, 0.03f);
        }
        else
        {
            kit.Paint(PLANK).Slab(0f, table - 0.04f, 0f, 0.6f, 0.08f, 0.6f);
            for (int i = 0; i < 4; i++) kit.Paint(WOOD * 0.8f).Slab((i & 1) * 0.46f - 0.23f, table * 0.5f - 0.04f, (i >> 1) * 0.46f - 0.23f, 0.07f, table - 0.08f, 0.07f);
        }
        Vector3 light = rank == 1 ? Beside(-0.75f, 0.35f) : rank == 2 ? Beside(0.72f, -0.55f, table) : Beside(0.98f, -0.08f, table);
        kit.At(Vector3.zero);
        Lantern(kit, light, LAMP);

        if (rank <= 2)
        {
            // Somewhere to sleep: in the open, then under a lean-to.
            kit.At(HERO_ROOM + new Vector3(0f, 0f, -0.2f), new Vector3(0f, HERO_YAW + 74f, 0f)).Paint(new Color(0.24f, 0.36f, 0.52f)).Brick(new Vector3(0f, 0.1f, 0f), new Vector3(0.85f, 0.17f, 1.9f), 0.06f).Paint(LINEN * 0.65f).Brick(new Vector3(0f, 0.25f, 0.68f), new Vector3(0.6f, 0.17f, 0.34f), 0.05f);
            kit.Paint(CLOTH).Brick(new Vector3(0.62f, 0.18f, 0.5f), new Vector3(0.36f, 0.36f, 0.42f), 0.08f, new Vector3(0f, 20f, 0f), 0.8f, 0.8f);
            if (rank == 1) return;
            for (int side = -1; side <= 1; side += 2) kit.Paint(WOOD * 0.9f).Bone(new Vector3(side * 0.8f, 0f, 1.15f), new Vector3(side * 0.8f, 1.75f, 1.15f), 0.06f, 0.05f, 5).Bone(new Vector3(side * 0.8f, 0f, -1.15f), new Vector3(side * 0.8f, 0.95f, -1.15f), 0.06f, 0.05f, 5);
            foreach (Vector3 face in new[] { Vector3.up, Vector3.down }) kit.Paint(TARP * (face.y > 0f ? 1.35f : 0.8f)).Patch(face, new Vector3(-0.95f, 0.95f, -1.3f), new Vector3(-0.95f, 1.78f, 1.3f), new Vector3(0.95f, 1.78f, 1.3f), new Vector3(0.95f, 0.95f, -1.3f));
            return;
        }

        if (rank == 3)
        {
            // Gear laid out for the next run, and a roof of canvas over it.
            kit.At(HERO_ROOM, new Vector3(0f, 8f, 0f)).Paint(PLANK * 0.95f).Slab(0f, 0.9f, 0f, 1.7f, 0.1f, 0.75f).Paint(WOOD * 0.75f).Slab(0f, 0.35f, 0f, 1.55f, 0.07f, 0.65f);
            for (int i = 0; i < 4; i++) kit.Paint(WOOD * 0.85f).Slab((i & 1) * 1.5f - 0.75f, 0.44f, (i >> 1) * 0.6f - 0.3f, 0.1f, 0.88f, 0.1f);
            kit.Paint(CREAM * 0.95f).Slab(new Vector3(-0.35f, 0.96f, -0.05f), new Vector3(0.6f, 0.015f, 0.45f), new Vector3(0f, 9f, 0f)).Paint(RUST * 1.2f).Slab(new Vector3(-0.38f, 0.972f, -0.04f), new Vector3(0.42f, 0.01f, 0.03f), new Vector3(0f, 34f, 0f));
            kit.Paint(CLOTH).Brick(new Vector3(0.45f, 1.1f, 0.05f), new Vector3(0.4f, 0.34f, 0.32f), 0.08f, new Vector3(0f, -12f, 0f), 0.8f, 0.85f).Paint(DARK * 3f).Slab(0.02f, 0.98f, 0.22f, 0.34f, 0.07f, 0.16f);
            Crate(kit, -0.4f, 0.38f, 0f, 0.4f, 6f);
            for (int i = 0; i < 4; i++) kit.Paint(WOOD * 0.8f).Bone(new Vector3((i & 1) * 2f - 1f, 0f, (i >> 1) * 1.5f - 0.75f), new Vector3((i & 1) * 2f - 1f, (i >> 1) == 0 ? 1.95f : 2.3f, (i >> 1) * 1.5f - 0.75f), 0.06f, 0.05f, 5);
            foreach (Vector3 face in new[] { Vector3.up, Vector3.down }) kit.Paint(CANVAS * (face.y > 0f ? 0.9f : 0.55f)).Patch(face, new Vector3(-1.15f, 1.9f, -0.95f), new Vector3(-1.15f, 2.38f, 0.95f), new Vector3(1.15f, 2.38f, 0.95f), new Vector3(1.15f, 1.9f, -0.95f));
            return;
        }
        // A room of their own.
        const float WIDE = 1.75f, DEEP = 1.35f, HIGH = 2.05f;
        kit.At(HERO_ROOM, new Vector3(0f, 6f, 0f));
        for (int i = 0; i < 6; i++) kit.Paint(kit.Vary(PLANK * 0.95f, 0.1f)).Slab((i - 2.5f) * WIDE / 6f, HIGH * 0.5f, 0f, WIDE / 6f - 0.015f, HIGH, DEEP);
        for (int side = -1; side <= 1; side += 2) kit.Paint(WOOD * 0.75f).Slab(side * WIDE * 0.5f, HIGH * 0.5f, -DEEP * 0.5f, 0.12f, HIGH, 0.12f);
        kit.Paint(new Color(0.24f, 0.4f, 0.62f)).Slab(-0.42f, 0.9f, -DEEP * 0.5f - 0.03f, 0.66f, 1.74f, 0.06f).Paint(BRASS).Slab(-0.18f, 0.9f, -DEEP * 0.5f - 0.08f, 0.06f, 0.06f, 0.05f);
        kit.Paint(WOOD * 0.7f).Slab(0.42f, 1.3f, -DEEP * 0.5f - 0.02f, 0.66f, 0.62f, 0.05f).Paint(HOT_GLASS, 0.8f).Panel(new Vector3(0.42f, 1.3f, -DEEP * 0.5f - 0.055f), Vector3.back, 0.52f, 0.48f).Paint(WOOD * 0.7f).Slab(0.42f, 1.3f, -DEEP * 0.5f - 0.065f, 0.045f, 0.5f, 0.02f).Slab(0.42f, 1.3f, -DEEP * 0.5f - 0.065f, 0.54f, 0.045f, 0.02f);
        kit.Paint(PLANK * 0.6f).Slab(0.42f, 0.93f, -DEEP * 0.5f - 0.14f, 0.7f, 0.16f, 0.2f);
        Tuft(kit, new Vector3(0.3f, 1f, -DEEP * 0.5f - 0.14f), 0.24f, SectorArt.GRASS * 2f);
        Tuft(kit, new Vector3(0.55f, 1f, -DEEP * 0.5f - 0.14f), 0.22f, SectorArt.GRASS * 2.2f);
        // Tin roof, high in front, with a pipe.
        kit.Paint(GRAY_TEAL * 0.95f).Slab(new Vector3(0f, HIGH + 0.14f, -0.08f), new Vector3(WIDE + 0.4f, 0.08f, DEEP + 0.55f), new Vector3(9f, 0f, 0f));
        for (int i = -2; i <= 2; i++) kit.Paint(GRAY_TEAL * 0.75f).Slab(new Vector3(i * 0.42f, HIGH + 0.19f, -0.08f), new Vector3(0.05f, 0.05f, DEEP + 0.53f), new Vector3(9f, 0f, 0f));
        kit.Paint(DARK * 2f).Bone(new Vector3(0.55f, HIGH, 0.35f), new Vector3(0.55f, HIGH + 0.75f, 0.35f), 0.08f, 0.08f, 6).Bone(new Vector3(0.55f, HIGH + 0.72f, 0.35f), new Vector3(0.55f, HIGH + 0.8f, 0.35f), 0.14f, 0.12f, 6);
    }

    // What fills the ground between the buildings, and frames the fire from below.
    private static void Yard(MeshKit kit, int rank)
    {
        bool isStrong = rank >= 3;
        for (int i = 0; i < EMPTY_BEDS; i++)
        {
            int first = kit.TriangleCount;
            Cot(kit, rank);
            kit.MoveSince(first, Matrix4x4.TRS(SICKBEDS[i].at, Quaternion.Euler(0f, SICKBEDS[i].yaw + 180f, 0f), Vector3.one));
        }
        HeroCorner(kit, rank);
        Signs(kit, rank);
        if (rank == 2)
        {
            // Order comes first: two good tents, stacked wood, a bed of vegetables. The wrecks are on their way out.
            kit.At(new Vector3(-5f, 0f, -9.6f), new Vector3(0f, 72f, 0f));
            Tent(kit, 2.3f, 2.7f, CANVAS * 0.85f, false, 0.08f, 0.2f);
            kit.At(new Vector3(5f, 0f, -9.6f), new Vector3(0f, -72f, 0f));
            Tent(kit, 2.2f, 2.6f, CANVAS * 0.75f, false, 0.1f, 0.12f);
            Bed(kit, new Vector3(-3.5f, 0f, 2.5f), 6f);
            WashingLine(kit, new Vector3(4.2f, 0f, -6.2f), new Vector3(6.6f, 0f, -5.4f));
            for (int i = 0; i < 9; i++) kit.At(new Vector3(-5.9f, 0f, 1.5f)).Paint(kit.Vary(WOOD * 1.1f, 0.14f)).Bone(new Vector3(-0.1f + i % 3 * 0.3f, 0.15f + i / 3 * 0.26f, -0.7f), new Vector3(-0.1f + i % 3 * 0.3f, 0.15f + i / 3 * 0.26f, 0.7f), 0.14f, 0.13f, 6);
            kit.At(new Vector3(-7.9f, 0f, 15.4f), new Vector3(0f, 166f, 0f));
            Car(kit, SectorArt.CARS[1], 1, true);
            kit.At(new Vector3(-5.6f, 0f, 13.2f));
            Crate(kit, 0f, 0f, 0f, 0.9f, 8f);
            Crate(kit, 1f, 0f, 0.1f, 0.8f, -12f);
            return;
        }
        if (isStrong)
        {
            kit.At(new Vector3(-5f, 0f, -9.6f), new Vector3(0f, 72f, 0f));
            Tent(kit, 2.3f, 2.7f, CANVAS, false, 0f, 0.3f);
            kit.At(new Vector3(5f, 0f, -9.6f), new Vector3(0f, -72f, 0f));
            Tent(kit, 2.3f, 2.7f, CANVAS * 0.9f, false, 0f, 0.3f);
            Tank(kit, new Vector3(TANK_X, 0f, 1.9f), GRAY_TEAL);
            Bed(kit, new Vector3(-3.4f, 0f, 3.1f), 6f);
            Bed(kit, new Vector3(-3.6f, 0f, 1.6f), 6f);
            WashingLine(kit, new Vector3(4.2f, 0f, -6.2f), new Vector3(6.6f, 0f, -5.4f));
            for (int i = 0; i < Lamps(rank); i++) Lamp(kit, LAMPS[i]);
            // Banners on both sides of the way to the gate, once there is a Guard to carry them.
            for (int side = -1; side <= 1 && rank == 4; side += 2)
            {
                kit.At(new Vector3(-3.2f + side * 1.5f, 0f, 17.2f)).Paint(WOOD * 0.7f).Bone(Vector3.zero, Vector3.up * 3.3f, 0.07f, 0.05f, 5).Slab(0f, 3.1f, -0.05f, 0.95f, 0.08f, 0.08f);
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
