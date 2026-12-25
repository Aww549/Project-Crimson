using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>Builds the prefabs of Sanctuary's vehicles, which Convoy loads by name. SceneryKit has their shapes.</summary>
public static class ConvoyArt
{
    private const string PREFABS = "Assets/Resources/Convoy/", MESHES = "Assets/Prefabs/Figures/";
    private const string BEAM = "Headlights";
    private const float BEAM_LENGTH = 9f;

    [MenuItem("The Last Mile/Art/Generate Convoy")]
    private static void Menu() => Debug.Log(Generate());

    public static string Generate()
    {
        Directory.CreateDirectory(PREFABS);
        AssetDatabase.Refresh();
        Material beam = CombatArt.Make(BEAM, "The Last Mile/Effect");
        beam.SetColor("_BaseColor", new Color(1f, 0.85f, 0.6f));
        beam.SetFloat("_DstBlend", 1f);
        beam.SetFloat("_Round", 0f);
        beam.SetFloat("_FadeWithScale", 0f);

        var log = new StringBuilder();
        Vehicle(log, "CampPickup", 610, SceneryKit.CampPickup, 3.1f, new Vector2(2.7f, 0.85f), new Vector3(0.98f, 1.2f, -2.93f), 0.74f);
        Vehicle(log, "FuelTanker", 620, SceneryKit.FuelTanker, 3.25f, new Vector2(3.75f, 1.02f), new Vector3(1.05f, 0.85f, -3.93f), 0.88f);
        Vehicle(log, "WorkTruck", 630, SceneryKit.WorkTruck, 4.35f, new Vector2(3.45f, 1.02f), new Vector3(1.05f, 0.85f, -3.63f), 0.88f);
        Vehicle(log, "MedicineTruck", 640, SceneryKit.MedicineTruck, 3.85f, new Vector2(3.65f, 1f), new Vector3(1.1f, 0.83f, -3.83f), 0.82f);
        Vehicle(log, "ArmoredAmbulance", 650, SceneryKit.ArmoredAmbulance, 3.55f, new Vector2(3.05f, 0.98f), new Vector3(1.08f, 0.81f, -3.23f), 0.86f);
        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    // Door: how far back it is, and how high its floor. Lamp: a brake light. The body hangs on its springs, the beams do not.
    private static void Vehicle(StringBuilder log, string name, int seed, Action<MeshKit> build, float nose, Vector2 door, Vector3 lamp, float headlampX)
    {
        var body = new MeshKit(seed) { Wear = 0.09f, ShadeReach = 1.1f };
        build(body);
        var lamps = new MeshKit(seed + 1);
        SceneryKit.BrakeLights(lamps, lamp.x, lamp.y, lamp.z);
        Mesh hull = SectorArt.Save(log, MESHES, "Convoy_" + name, body, Matrix4x4.identity, false, true);
        Mesh brakes = SectorArt.Save(log, MESHES, "Convoy_" + name + "_Brakes", lamps, Matrix4x4.identity, false, true);
        ReadabilityArtGenerator.SaveMesh("Beams_" + name, Beams(headlampX, nose));
        Mesh light = AssetDatabase.LoadAssetAtPath<Mesh>(ReadabilityArtGenerator.MESH_FOLDER + "Beams_" + name + ".asset");

        var root = new GameObject(name);
        try
        {
            Transform Part(string part, Transform parent, Mesh mesh, string material, bool hasShadow)
            {
                var made = new GameObject(part);
                made.transform.SetParent(parent, false);
                made.AddComponent<MeshFilter>().sharedMesh = mesh;
                var view = made.AddComponent<MeshRenderer>();
                view.sharedMaterial = CombatArt.Load(material);
                if (!hasShadow) view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                return made.transform;
            }
            Transform hanging = Part("Body", root.transform, hull, "Hazard", true), lights = Part("Brakes", hanging, brakes, "Hazard", false);
            Part("Beams", root.transform, light, BEAM, false);
            var saved = new SerializedObject(root.AddComponent<Convoy>());
            saved.FindProperty("body").objectReferenceValue = hanging;
            saved.FindProperty("brakeLights").objectReferenceValue = lights.gameObject;
            saved.FindProperty("nose").floatValue = nose;
            saved.FindProperty("door").vector2Value = door;
            saved.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, PREFABS + name + ".prefab");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(root);
        }
    }

    // Two pools of light on the road that widen and fade out.
    private static Mesh Beams(float x, float nose)
    {
        const int STEPS = 5, ACROSS = 5; // Points across a beam. Its edges are dark.
        const float HEIGHT = 0.05f, STRONGEST = 0.15f;
        var corners = new Vector3[2 * STEPS * ACROSS];
        var colors = new Color[corners.Length];
        var triangles = new int[2 * (STEPS - 1) * (ACROSS - 1) * 6];
        int next = 0;
        for (int beam = 0; beam < 2; beam++)
        for (int i = 0; i < STEPS; i++)
        for (int j = 0; j < ACROSS; j++)
        {
            float along = i / (STEPS - 1f), across = j / (ACROSS - 1f) * 2f - 1f;
            int at = (beam * STEPS + i) * ACROSS + j;
            corners[at] = new Vector3((beam == 0 ? -x : x) * (1f + along * 0.3f) + across * Mathf.Lerp(0.35f, 1.5f, along), HEIGHT, nose + 0.2f + along * BEAM_LENGTH);
            colors[at] = new Color(1f, 1f, 1f, STRONGEST * (1f - across * across) * (1f - along) * Mathf.Min(1f, 0.35f + along * 4f));
            if (i == STEPS - 1 || j == ACROSS - 1) continue;
            foreach (int corner in new[] { at, at + ACROSS, at + 1, at + 1, at + ACROSS, at + ACROSS + 1 }) triangles[next++] = corner;
        }
        return new Mesh { vertices = corners, colors = colors, uv = new Vector2[corners.Length], triangles = triangles };
    }
}
