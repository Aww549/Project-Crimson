using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Builds every finished figure, lists the people in the FigureLibrary and puts the figures into their prefabs. Only meshes
/// and materials under the visual ever change, so roots, colliders and component order stay exactly as combat knows them.
/// </summary>
public static class ModelArt
{
    private const string PREFABS = "Assets/Prefabs/", MESHES = "Assets/Prefabs/GreyboxMeshes/", FIGURES = "Assets/Prefabs/Figures/", LIBRARY = "Assets/Resources/FigureLibrary.asset", HORDES = "Assets/Resources/Hordes/";
    private const string HIGHWAY = "Assets/Scenes/SampleScene.unity";

    // A little wider than life, so everyone fills about as much of the lane as their hitbox.
    private static readonly Vector3 SQUAD_BUILD = new Vector3(1.16f, 1.08f, 1.12f), ZOMBIE_BUILD = new Vector3(1.28f, 1.14f, 1.2f);
    private static readonly Vector3 RUNNER_BUILD = new Vector3(1.3f, 1.3f, 1.25f), HEAVY_BUILD = new Vector3(1.72f, 2.05f, 1.75f), SPITTER_BUILD = new Vector3(1.25f, 1.1f, 1.2f);
    private static readonly Vector3 SNIPER_BUILD = new Vector3(1.14f, 1.17f, 1.12f), STRANDED_BUILD = new Vector3(1.24f, 1.16f, 1.2f);

    // Whose horde holds which stretch, in the order of the bosses.
    private static readonly string[] BIOMES = { "Outskirts", "Industrial", "IndustrialDusk", "CheckpointRow", "Wards", "GroundZero" };

    // Under a rifleman's root, at scale 0.8 and half a meter above the road, this puts the feet on the ground.
    private const float SQUAD_SCALE = 0.8f, SQUAD_ROOT = 0.5f;
    private const float RECOIL = 22f, HEAVY_RECOIL = 7f, HEAVY_HOLD = 0.06f, HEAVY_BAR = 1.25f, LUNGE_DISTANCE = 9f; // The second is also written in Stylized.hlsl.
    private static readonly Color ACID = new Color(0.68f, 0.9f, 0.07f), GLOW = new Color(1.6f, 1.6f, 1.6f);

    [MenuItem("The Last Mile/Art/Generate Models")]
    private static void Menu() => Debug.Log(Generate());

    /// <summary>Figures and the plain road tile. Scenery belongs to its sector, such as OutskirtsArt.</summary>
    public static string Generate()
    {
        var log = new StringBuilder();
        CombatArt.Generate();
        Directory.CreateDirectory(FIGURES);
        AssetDatabase.Refresh();

        Material squad = CombatArt.Walking(Body("Squad", 0.5f, 1f), 1), still = Body("Stranded", 0.3f, 1f);
        FigureLibrary library = People(log);

        SectorArt.Save(log, MESHES, "Barrier", RoadsideArt.Barrier(), Matrix4x4.identity, true, true);
        SectorArt.Save(log, MESHES, "RoadTile", RoadsideArt.Road(), Matrix4x4.identity, false, true);

        Dress("Survivor_Prefab_New", "Visual", library.riflemen[0].people[0], squad);
        foreach (FigureLibrary.ClassLooks looks in library.specialists) Dress("Specialist_" + looks.specialistClass, 0, looks.men[0], squad);
        Dress("HelplessSurvivor_Prefab", string.Empty, library.strandedMan, still);
        Dress("Road", string.Empty, AssetDatabase.LoadAssetAtPath<Mesh>(MESHES + "RoadTile.asset"), null);
        AssetDatabase.SaveAssets();
        return log + GenerateZombies();
    }

    /// <summary>Only the enemies, or only one horde of them, which is much quicker while working on them.</summary>
    public static string GenerateZombies(Horde? only = null)
    {
        var log = new StringBuilder();
        foreach (Horde horde in Enum.GetValues(typeof(Horde)))
        {
            if (only == null || only == horde) Bodies(log, horde);
        }
        if (only == null || only == Horde.Roadblock) Zombies(log, CombatArt.Walking(Body("Zombie", 0.3f, 1.15f), 2));
        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    // Everyone alive
    #region
    private static FigureLibrary People(StringBuilder log)
    {
        var library = AssetDatabase.LoadAssetAtPath<FigureLibrary>(LIBRARY);
        if (library == null)
        {
            library = ScriptableObject.CreateInstance<FigureLibrary>();
            AssetDatabase.CreateAsset(library, LIBRARY);
        }

        // The leader's root stands as high as a rifleman's, but at full scale.
        Matrix4x4 leader = Matrix4x4.TRS(Vector3.down * SQUAD_ROOT, Quaternion.identity, HeroArms.BUILD);
        Matrix4x4 rifleman = Matrix4x4.TRS(Vector3.down * (SQUAD_ROOT / SQUAD_SCALE), Quaternion.identity, SQUAD_BUILD / SQUAD_SCALE);
        library.leaderWomen = new Mesh[SoldierArt.LOOKS.Length];
        library.leaderMen = new Mesh[SoldierArt.LOOKS.Length];
        library.riflemen = new FigureLibrary.RankLooks[SoldierArt.LOOKS.Length];
        Heroes(log, library, leader);
        for (int rank = 1; rank <= library.riflemen.Length; rank++)
        {
            library.leaderWomen[rank - 1] = Figure(log, $"Leader{rank}_F", LeaderArt.Leader(rank, true), leader);
            library.leaderMen[rank - 1] = Figure(log, $"Leader{rank}_M", LeaderArt.Leader(rank, false), leader);
            var people = new Mesh[SoldierArt.LOOKS[rank - 1]];
            for (int look = 0; look < people.Length; look++) people[look] = Figure(log, $"Rifleman{rank}_{look}", SoldierArt.Rifleman(rank, look), rifleman);
            library.riflemen[rank - 1].people = people;
        }

        var classes = (SpecialistClass[])Enum.GetValues(typeof(SpecialistClass));
        library.specialists = new FigureLibrary.ClassLooks[classes.Length];
        for (int i = 0; i < classes.Length; i++)
        {
            Mesh[] Tiers(bool isFemale)
            {
                var tiers = new Mesh[SpecialistRules.TOP_TIER];
                Matrix4x4 build = Matrix4x4.Scale(SpecialistBuild(classes[i]));
                for (int tier = 1; tier <= tiers.Length; tier++) tiers[tier - 1] = Figure(log, $"{classes[i]}{tier}_{(isFemale ? "F" : "M")}", SpecialistArt.Build(classes[i], tier, isFemale), build);
                return tiers;
            }
            library.specialists[i] = new FigureLibrary.ClassLooks { specialistClass = classes[i], men = Tiers(false), women = Tiers(true) };
        }

        // Faces the squad.
        Matrix4x4 stranded = Matrix4x4.TRS(Vector3.down, Quaternion.Euler(0f, 180f, 0f), STRANDED_BUILD);
        library.strandedMan = Figure(log, "Stranded_M", LeaderArt.Stranded(false), stranded);
        library.strandedWoman = Figure(log, "Stranded_F", LeaderArt.Stranded(true), stranded);
        EditorUtility.SetDirty(library);
        return library;
    }

    public static Vector3 SpecialistBuild(SpecialistClass kind) => kind == SpecialistClass.Sniper ? SNIPER_BUILD : SQUAD_BUILD;

    private static Mesh Figure(StringBuilder log, string name, MeshKit kit, Matrix4x4 toLocal) => SectorArt.Save(log, FIGURES, name, kit, toLocal, true, false);

    /// <summary>The hero in pieces, for the end of a won run and the main menu. In the space of a standing body, but for the standing one, which takes the leader's place.</summary>
    public static void Heroes(StringBuilder log, FigureLibrary library, Matrix4x4 leader)
    {
        library.heroWomen = new FigureLibrary.HeroPieces[SoldierArt.LOOKS.Length];
        library.heroMen = new FigureLibrary.HeroPieces[SoldierArt.LOOKS.Length];
        library.heroMaterial = CombatArt.Load("CampFigure");
        foreach (bool isFemale in new[] { true, false })
        for (int rank = 1; rank <= SoldierArt.LOOKS.Length; rank++)
        {
            Mesh Piece(LeaderArt.Piece piece, bool isStanding = false) => SectorArt.Save(log, FIGURES, $"Hero{rank}_{(isFemale ? "F" : "M")}_{piece}", LeaderArt.Resting(rank, isFemale, piece), isStanding ? leader : Matrix4x4.identity, isStanding, false);
            (isFemale ? library.heroWomen : library.heroMen)[rank - 1] = new FigureLibrary.HeroPieces
            {
                standing = Piece(LeaderArt.Piece.Standing, true), seated = Piece(LeaderArt.Piece.Body), head = Piece(LeaderArt.Piece.Head),
                rightUpper = Piece(LeaderArt.Piece.RightUpper), rightLower = Piece(LeaderArt.Piece.RightLower), leftUpper = Piece(LeaderArt.Piece.LeftUpper), leftLower = Piece(LeaderArt.Piece.LeftLower),
                pistol = Piece(LeaderArt.Piece.Sidearm), shoulder = LeaderArt.Shoulder(isFemale, 1)
            };
        }
        EditorUtility.SetDirty(library);
    }

    /// <summary>The leader has no prefab, so this changes the mesh and material of their visual in the highway scene, and saves it.</summary>
    public static string DressLeader()
    {
        Scene scene = SceneManager.GetSceneByPath(HIGHWAY);
        if (!scene.isLoaded || scene.isDirty) return "Open SampleScene first, with no unsaved changes.";

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (!root.TryGetComponent(out PlayerVisuals _)) continue;
            Transform visual = root.transform.Find("Visual");
            visual.GetComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<FigureLibrary>(LIBRARY).Leader(1, PlayerVisuals.IS_LEADER_FEMALE);
            visual.GetComponent<MeshRenderer>().sharedMaterial = CombatArt.Load("Squad");
            EditorSceneManager.MarkSceneDirty(scene);
            return EditorSceneManager.SaveScene(scene) ? "Leader dressed." : "Could not save SampleScene.";
        }
        return "No leader found.";
    }
    #endregion

    // The dead
    #region
    private static void Zombies(StringBuilder log, Material material)
    {
        // Eyes, embers and throats glow in their own paint, also while the whole body flashes.
        foreach (Material shown in new[] { material, CombatArt.Load("Flash_Lunge"), CombatArt.Load("Flash_Lunge_Soft"), CombatArt.Load("Flash_Hit_Walking"), CombatArt.Load("Flash_Hit_Walking_Soft") })
        {
            shown.SetColor("_GlowColor", GLOW);
            shown.SetFloat("_GlowPaint", 1f);
            EditorUtility.SetDirty(shown);
        }

        // The first horde is also what the prefabs show in the Editor. The plain Spitter belongs to no horde.
        HordeData first = Load(Horde.Roadblock);
        DressZombie("Zombie", RECOIL, material, first.shamblers);
        DressZombie("RunnerZombie_Prefab", RECOIL, material, first.runners);
        DressZombie("HeavyZombie_Prefab", HEAVY_RECOIL, material, first.heavies);
        DressZombie("SpitterZombie_Prefab", RECOIL, material, new[] { Figure(log, "Spitter", ZombieArt.Spitter(Horde.Roadblock), Standing("SpitterZombie_Prefab", SPITTER_BUILD)) });
        ColorAcid();
    }

    public static HordeData Load(Horde horde) => AssetDatabase.LoadAssetAtPath<HordeData>($"{HORDES}Horde_{horde}.asset");

    // Every body of one horde, listed in its asset, and the biomes that it holds.
    private static void Bodies(StringBuilder log, Horde horde)
    {
        Directory.CreateDirectory(HORDES);
        HordeData data = Load(horde);
        if (data == null)
        {
            AssetDatabase.Refresh();
            data = ScriptableObject.CreateInstance<HordeData>();
            AssetDatabase.CreateAsset(data, $"{HORDES}Horde_{horde}.asset");
        }

        string owner = horde == Horde.Roadblock ? string.Empty : horde + "_";
        Matrix4x4 place = Standing("Zombie", ZOMBIE_BUILD);
        data.shamblers = new Mesh[ZombieArt.SHAMBLERS];
        for (int i = 0; i < data.shamblers.Length; i++) data.shamblers[i] = Figure(log, $"{owner}Shambler_{i}", ZombieArt.Shambler(horde, i), place);
        place = Standing("RunnerZombie_Prefab", RUNNER_BUILD);
        data.runners = new Mesh[ZombieArt.RUNNERS];
        for (int i = 0; i < data.runners.Length; i++) data.runners[i] = Figure(log, $"{owner}Runner_{i}", ZombieArt.Runner(horde, i), place);
        data.heavies = new[] { Figure(log, owner + "Heavy", ZombieArt.Heavy(horde), Standing("HeavyZombie_Prefab", HEAVY_BUILD)) };
        data.spitters = horde < Horde.Siren ? new Mesh[0] : new[] { Figure(log, owner + "Spitter", ZombieArt.Spitter(horde), Standing("SpitterZombie_Prefab", SPITTER_BUILD)) };
        EditorUtility.SetDirty(data);

        BiomeData biome = ArtReview.Biome(BIOMES[(int)horde]);
        if (biome.horde == horde) return;
        biome.horde = horde;
        EditorUtility.SetDirty(biome);
    }

    // Feet on the road under the root of the prefab, facing the squad.
    private static Matrix4x4 Standing(string prefab, Vector3 build)
    {
        float height = AssetDatabase.LoadAssetAtPath<GameObject>(PREFABS + prefab + ".prefab").transform.localPosition.y;
        return Matrix4x4.TRS(Vector3.down * height, Quaternion.Euler(0f, 180f, 0f), build);
    }

    private static void DressZombie(string prefab, float recoil, Material material, Mesh[] looks)
    {
        string path = PREFABS + prefab + ".prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        var logic = root.GetComponent<ZombieLogic>();
        if (logic.lungeDistance != LUNGE_DISTANCE) throw new InvalidOperationException($"{prefab} lunges from {logic.lungeDistance} m, but its walk in Stylized.hlsl expects {LUNGE_DISTANCE}.");

        // Undoes the stretch of the root above the visual, because a visual that turns inside a stretched parent is skewed.
        Transform visual = root.transform.Find("Visual") ?? root.transform.Find("Unstretch/Visual");
        Vector3 stretch = root.transform.localScale;
        if (stretch != Vector3.one && visual.parent == root.transform)
        {
            var between = new GameObject("Unstretch") { layer = root.layer };
            between.transform.SetParent(root.transform, false);
            between.transform.SetAsFirstSibling();
            between.transform.localScale = new Vector3(1f / stretch.x, 1f / stretch.y, 1f / stretch.z);
            visual.SetParent(between.transform, false);
        }
        visual.localPosition = Vector3.zero;
        visual.localRotation = Quaternion.identity;
        visual.localScale = Vector3.one;
        Transform sac = visual.Find("Sac");
        if (sac != null) UnityEngine.Object.DestroyImmediate(sac.gameObject);
        visual.GetComponent<MeshFilter>().sharedMesh = looks[0];
        visual.GetComponent<MeshRenderer>().sharedMaterials = new[] { material };

        var flash = new SerializedObject(root.GetComponent<HitFlash>());
        flash.FindProperty("extraRenderers").arraySize = 0;
        flash.ApplyModifiedPropertiesWithoutUndo();

        // New components go last, so the order combat knows stays the same.
        if (!root.TryGetComponent(out HitPunch punch)) punch = root.AddComponent<HitPunch>();
        punch.enabled = false;
        var saved = new SerializedObject(punch);
        saved.FindProperty("visual").objectReferenceValue = visual;
        saved.FindProperty("recoil").floatValue = recoil;
        saved.FindProperty("hold").floatValue = logic.archetype == ZombieArchetype.Heavy ? HEAVY_HOLD : 0f;
        saved.ApplyModifiedPropertiesWithoutUndo();
        saved = new SerializedObject(logic);
        saved.FindProperty("hitPunch").objectReferenceValue = punch;
        saved.ApplyModifiedPropertiesWithoutUndo();

        // The Heavy carries its weight in its walk now. Only switched off, so the order of components stays.
        if (root.TryGetComponent(out LumberSway sway)) sway.enabled = false;
        Transform bar = root.transform.Find("HealthBar");
        if (bar != null) bar.localPosition = new Vector3(0f, HEAVY_BAR, bar.localPosition.z);

        if (!root.TryGetComponent(out ZombieLook look)) look = root.AddComponent<ZombieLook>();
        look.looks = looks;
        saved = new SerializedObject(look);
        saved.FindProperty("figure").objectReferenceValue = visual.GetComponent<MeshFilter>();
        saved.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
    }

    // The color of what Spitters throw. BossArt builds the canister and the pool.
    private static void ColorAcid()
    {
        const string ACID_PATH = "Assets/Materials/Acid.mat";
        var acid = AssetDatabase.LoadAssetAtPath<Material>(ACID_PATH);
        if (acid == null)
        {
            AssetDatabase.CopyAsset("Assets/Materials/Infected_Mat.mat", ACID_PATH);
            acid = AssetDatabase.LoadAssetAtPath<Material>(ACID_PATH);
        }
        acid.SetColor("_BaseColor", ACID);
        acid.SetColor("_Color", ACID);
        EditorUtility.SetDirty(acid);
    }
    #endregion

    private static Material Body(string name, float gradient, float lift)
    {
        Material material = CombatArt.Make(name, CombatArt.STYLIZED);
        material.SetFloat("_Gradient", gradient);
        material.SetColor("_BaseColor", new Color(lift, lift, lift)); // Above 1 brightens cloth and shade; the shader holds back the skin.
        return material;
    }

    private static void Dress(string prefab, string child, Mesh mesh, Material material) => Dress(prefab, root => child.Length == 0 ? root : root.Find(child), mesh, material);

    // A Specialist's only child was a stretched primitive, so it goes back to its natural size first.
    private static void Dress(string prefab, int child, Mesh mesh, Material material) => Dress(prefab, root =>
    {
        Transform figure = root.GetChild(child);
        figure.name = "Figure";
        figure.localPosition = Vector3.zero;
        figure.localRotation = Quaternion.identity;
        figure.localScale = Vector3.one;
        return figure;
    }, mesh, material);

    private static void Dress(string prefab, Func<Transform, Transform> find, Mesh mesh, Material material)
    {
        string path = PREFABS + prefab + ".prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        Transform visual = find(root.transform);
        visual.GetComponent<MeshFilter>().sharedMesh = mesh;
        if (material != null) visual.GetComponent<MeshRenderer>().sharedMaterial = material;
        if (root.TryGetComponent(out HelplessSurvivorPickup pickup))
        {
            var saved = new SerializedObject(pickup);
            saved.FindProperty("figure").objectReferenceValue = visual.GetComponent<MeshFilter>();
            saved.ApplyModifiedPropertiesWithoutUndo();
        }
        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
    }
}
