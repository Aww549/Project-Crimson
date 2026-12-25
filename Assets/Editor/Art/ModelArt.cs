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
    private static readonly Vector3 LEADER_BUILD = new Vector3(1.18f, 1.14f, 1.15f), SNIPER_BUILD = new Vector3(1.14f, 1.17f, 1.12f), STRANDED_BUILD = new Vector3(1.24f, 1.16f, 1.2f);

    // Under a rifleman's root, at scale 0.8 and half a meter above the road, this puts the feet on the ground.
    private const float SQUAD_SCALE = 0.8f, SQUAD_ROOT = 0.5f, ZOMBIE_ROOT = 1f;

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

        SectorArt.Save(log, MESHES, "Shambler", ZombieArt.Shambler(), Matrix4x4.TRS(Vector3.down * ZOMBIE_ROOT, Quaternion.Euler(0f, 180f, 0f), ZOMBIE_BUILD), true, false);
        SectorArt.Save(log, MESHES, "Barrier", RoadsideArt.Barrier(), Matrix4x4.identity, true, true);
        SectorArt.Save(log, MESHES, "RoadTile", RoadsideArt.Road(), Matrix4x4.identity, false, true);

        Dress("Survivor_Prefab_New", "Visual", library.riflemen[0].people[0], squad);
        foreach (FigureLibrary.ClassLooks looks in library.specialists) Dress("Specialist_" + looks.specialistClass, 0, looks.men[0], squad);
        Dress("HelplessSurvivor_Prefab", string.Empty, library.strandedMan, still);
        Dress("Zombie", "Visual", AssetDatabase.LoadAssetAtPath<Mesh>(MESHES + "Shambler.asset"), zombie);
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
