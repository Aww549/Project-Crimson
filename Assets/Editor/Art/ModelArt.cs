using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Builds every finished model and puts it into its prefab: only meshes and materials under the visual ever change, so
/// roots, colliders and component order stay exactly as combat knows them.
/// </summary>
public static class ModelArt
{
    private const string PREFABS = "Assets/Prefabs/";
    private const string MESHES = "Assets/Prefabs/GreyboxMeshes/";

    // A little wider than life, so everyone fills about as much of the lane as their hitbox.
    private static readonly Vector3 SQUAD_BUILD = new Vector3(1.16f, 1.08f, 1.12f), ZOMBIE_BUILD = new Vector3(1.3f, 1.09f, 1.2f);

    // Under a rifleman's root, at scale 0.8 and half a meter above the road, this puts the feet on the ground.
    private const float SQUAD_SCALE = 0.8f, SQUAD_ROOT = 0.5f, ZOMBIE_ROOT = 1f;

    [MenuItem("The Last Mile/Art/Generate Models")]
    private static void Menu() => UnityEngine.Debug.Log(Generate());

    /// <summary>Figures and the plain road tile. Scenery belongs to its sector, such as OutskirtsArt.</summary>
    public static string Generate()
    {
        var log = new StringBuilder();
        CombatArt.Generate();

        Material squad = CombatArt.Walking(Body("Squad", 0.5f, 1f), 1), zombie = CombatArt.Walking(Body("Zombie", 0.15f, 1.22f), 2);

        Save(log, "Rifleman", SoldierArt.Rifleman(), Matrix4x4.TRS(Vector3.down * (SQUAD_ROOT / SQUAD_SCALE), Quaternion.identity, SQUAD_BUILD / SQUAD_SCALE));
        Save(log, "Shambler", ZombieArt.Shambler(), Matrix4x4.TRS(Vector3.down * ZOMBIE_ROOT, Quaternion.Euler(0f, 180f, 0f), ZOMBIE_BUILD));
        Save(log, "Barrier", RoadsideArt.Barrier(), Matrix4x4.identity);
        Save(log, "RoadTile", RoadsideArt.Road(), Matrix4x4.identity, false);
        Dress("Survivor_Prefab_New", "Visual", "Rifleman", squad);
        Dress("Zombie", "Visual", "Shambler", zombie);
        Dress("Road", null, "RoadTile", null);

        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    private static Material Body(string name, float gradient, float lift)
    {
        Material material = CombatArt.Make(name, CombatArt.STYLIZED);
        material.SetFloat("_Gradient", gradient);
        material.SetColor("_BaseColor", new Color(lift, lift, lift)); // Above 1 brightens cloth and shade; the shader holds back the skin.
        return material;
    }

    private static void Save(StringBuilder log, string name, MeshKit kit, Matrix4x4 toLocal, bool hasGround = true)
    {
        var clock = Stopwatch.StartNew();
        string path = MESHES + name + ".asset";
        Mesh mesh = kit.Bake(toLocal, hasGround), existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (existing == null) ReadabilityArtGenerator.SaveMesh(name, mesh);
        else
        {
            // Through the mesh itself: copying the asset's data leaves the old shape on the graphics card.
            var details = new List<Vector2>();
            var limbs = new List<Vector4>();
            mesh.GetUVs(1, details);
            mesh.GetUVs(2, limbs);
            existing.Clear();
            existing.indexFormat = mesh.indexFormat;
            existing.SetVertices(mesh.vertices);
            existing.SetNormals(mesh.normals);
            existing.SetColors(mesh.colors);
            existing.SetUVs(1, details);
            existing.SetUVs(2, limbs);
            existing.SetTriangles(mesh.triangles, 0);
            existing.RecalculateBounds();
            existing.UploadMeshData(false);
            EditorUtility.SetDirty(existing);
            Object.DestroyImmediate(mesh);
        }
        log.AppendLine($"{name}: {kit.TriangleCount} triangles, {clock.ElapsedMilliseconds} ms");
    }

    private static void Dress(string prefab, string child, string mesh, Material material)
    {
        string path = PREFABS + prefab + ".prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        Transform visual = child == null ? root.transform : root.transform.Find(child);
        visual.GetComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(MESHES + mesh + ".asset");
        if (material != null) visual.GetComponent<MeshRenderer>().sharedMaterial = material;
        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
    }
}
