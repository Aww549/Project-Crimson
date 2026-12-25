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
    private const string PREFABS = "Assets/Prefabs/", MESHES = "Assets/Prefabs/GreyboxMeshes/", FIGURES = "Assets/Prefabs/Figures/", LIBRARY = "Assets/Resources/FigureLibrary.asset";
    private const string HIGHWAY = "Assets/Scenes/SampleScene.unity";

    // A little wider than life, so everyone fills about as much of the lane as their hitbox.
    private static readonly Vector3 SQUAD_BUILD = new Vector3(1.16f, 1.08f, 1.12f), ZOMBIE_BUILD = new Vector3(1.3f, 1.09f, 1.2f);
    private static readonly Vector3 RUNNER_BUILD = new Vector3(1.25f, 1.06f, 1.12f), HEAVY_BUILD = new Vector3(1.42f, 1.4f, 1.3f), SPITTER_BUILD = new Vector3(1.22f, 1.06f, 1.2f);
    private static readonly Vector3 LEADER_BUILD = new Vector3(1.18f, 1.14f, 1.15f), SNIPER_BUILD = new Vector3(1.14f, 1.17f, 1.12f), STRANDED_BUILD = new Vector3(1.24f, 1.16f, 1.2f);

    // Under a rifleman's root, at scale 0.8 and half a meter above the road, this puts the feet on the ground.
    private const float SQUAD_SCALE = 0.8f, SQUAD_ROOT = 0.5f;
    private const float RECOIL = 10f, LUNGE_DISTANCE = 9f; // The second is also written in Stylized.hlsl.
    private static readonly Color ACID = new Color(0.68f, 0.9f, 0.07f), ACID_GLOW = new Color(0.62f, 1.15f, 0.05f);

    [MenuItem("The Last Mile/Art/Generate Models")]
    private static void Menu() => Debug.Log(Generate());

    /// <summary>Figures and the plain road tile. Scenery belongs to its sector, such as OutskirtsArt.</summary>
    public static string Generate()
    {
        var log = new StringBuilder();
        CombatArt.Generate();
        Directory.CreateDirectory(FIGURES);
        AssetDatabase.Refresh();

        Material squad = CombatArt.Walking(Body("Squad", 0.5f, 1f), 1), zombie = CombatArt.Walking(Body("Zombie", 0.15f, 1.22f), 2), still = Body("Stranded", 0.3f, 1f);
        FigureLibrary library = People(log);

        SectorArt.Save(log, MESHES, "Barrier", RoadsideArt.Barrier(), Matrix4x4.identity, true, true);
        SectorArt.Save(log, MESHES, "RoadTile", RoadsideArt.Road(), Matrix4x4.identity, false, true);

        Dress("Survivor_Prefab_New", "Visual", library.riflemen[0].people[0], squad);
        foreach (FigureLibrary.ClassLooks looks in library.specialists) Dress("Specialist_" + looks.specialistClass, 0, looks.men[0], squad);
        Dress("HelplessSurvivor_Prefab", string.Empty, library.strandedMan, still);
        Zombies(log, zombie);
        Dress("Road", string.Empty, AssetDatabase.LoadAssetAtPath<Mesh>(MESHES + "RoadTile.asset"), null);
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
        Matrix4x4 leader = Matrix4x4.TRS(Vector3.down * SQUAD_ROOT, Quaternion.identity, LEADER_BUILD);
        Matrix4x4 rifleman = Matrix4x4.TRS(Vector3.down * (SQUAD_ROOT / SQUAD_SCALE), Quaternion.identity, SQUAD_BUILD / SQUAD_SCALE);
        library.leaderWomen = new Mesh[SoldierArt.LOOKS.Length];
        library.leaderMen = new Mesh[SoldierArt.LOOKS.Length];
        library.riflemen = new FigureLibrary.RankLooks[SoldierArt.LOOKS.Length];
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
                Matrix4x4 build = Matrix4x4.Scale(classes[i] == SpecialistClass.Sniper ? SNIPER_BUILD : SQUAD_BUILD);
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

    private static Mesh Figure(StringBuilder log, string name, MeshKit kit, Matrix4x4 toLocal) => SectorArt.Save(log, FIGURES, name, kit, toLocal, true, false);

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
        // Only the Spitter's throat has a glow mask. The lunge cue keeps it lit.
        foreach (Material shown in new[] { material, CombatArt.Load("Flash_Lunge"), CombatArt.Load("Flash_Lunge_Soft") })
        {
            shown.SetColor("_GlowColor", ACID_GLOW);
            EditorUtility.SetDirty(shown);
        }

        var shamblers = new MeshKit[ZombieArt.SHAMBLERS];
        for (int i = 0; i < shamblers.Length; i++) shamblers[i] = ZombieArt.Shambler(i);
        var runners = new MeshKit[ZombieArt.RUNNERS];
        for (int i = 0; i < runners.Length; i++) runners[i] = ZombieArt.Runner(i);
        DressZombie(log, "Zombie", "Shambler", ZOMBIE_BUILD, RECOIL, material, shamblers);
        DressZombie(log, "RunnerZombie_Prefab", "Runner", RUNNER_BUILD, RECOIL, material, runners);
        DressZombie(log, "HeavyZombie_Prefab", "Heavy", HEAVY_BUILD, 0f, material, ZombieArt.Heavy());
        DressZombie(log, "SpitterZombie_Prefab", "Spitter", SPITTER_BUILD, RECOIL, material, ZombieArt.Spitter());
        ColorAcid();
    }

    private static void DressZombie(StringBuilder log, string prefab, string name, Vector3 build, float recoil, Material material, params MeshKit[] kits)
    {
        string path = PREFABS + prefab + ".prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        var logic = root.GetComponent<ZombieLogic>();
        if (logic.lungeDistance != LUNGE_DISTANCE) throw new InvalidOperationException($"{prefab} lunges from {logic.lungeDistance} m, but its walk in Stylized.hlsl expects {LUNGE_DISTANCE}.");

        var looks = new Mesh[kits.Length];
        Matrix4x4 place = Matrix4x4.TRS(Vector3.down * root.transform.localPosition.y, Quaternion.Euler(0f, 180f, 0f), build);
        for (int i = 0; i < kits.Length; i++) looks[i] = Figure(log, kits.Length > 1 ? $"{name}_{i}" : name, kits[i], place);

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
        saved.ApplyModifiedPropertiesWithoutUndo();
        saved = new SerializedObject(logic);
        saved.FindProperty("hitPunch").objectReferenceValue = punch;
        saved.ApplyModifiedPropertiesWithoutUndo();

        if (looks.Length > 1)
        {
            if (!root.TryGetComponent(out ZombieLook look)) look = root.AddComponent<ZombieLook>();
            look.looks = looks;
            saved = new SerializedObject(look);
            saved.FindProperty("figure").objectReferenceValue = visual.GetComponent<MeshFilter>();
            saved.ApplyModifiedPropertiesWithoutUndo();
        }
        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
    }

    // What Spitters and Patient Zero throw, in the air and on the road. The magenta stays with the infected bosses themselves.
    private static void ColorAcid()
    {
        const string ACID_PATH = "Assets/Materials/Acid.mat", POOL = PREFABS + "InfectedPool.prefab";
        var acid = AssetDatabase.LoadAssetAtPath<Material>(ACID_PATH);
        if (acid == null)
        {
            AssetDatabase.CopyAsset("Assets/Materials/Infected_Mat.mat", ACID_PATH);
            acid = AssetDatabase.LoadAssetAtPath<Material>(ACID_PATH);
        }
        acid.SetColor("_BaseColor", ACID);
        acid.SetColor("_Color", ACID);
        EditorUtility.SetDirty(acid);

        GameObject root = PrefabUtility.LoadPrefabContents(POOL);
        foreach (string part in new[] { "Canister", "Pool" }) root.transform.Find(part).GetComponent<MeshRenderer>().sharedMaterial = acid;
        PrefabUtility.SaveAsPrefabAsset(root, POOL);
        PrefabUtility.UnloadPrefabContents(root);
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
