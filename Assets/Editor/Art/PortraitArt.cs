using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

/// <summary>
/// Takes the pictures the roster shows: head and shoulders of everybody in PeopleArt, off duty, in the outfit of every class
/// and Tier. One sheet for each person, so the game only loads who is in the roster. Run it again whenever a model changes.
/// </summary>
public static class PortraitArt
{
    private const string FOLDER = "Assets/Resources/UI/Portraits/";
    private const int PIXELS = 192, SHOT = PIXELS * 2, TIERS = SpecialistRules.TOP_TIER; // Shot twice as large, for smooth edges.
    private const float CORNER = 0.17f; // As round as the frame around it.
    private static readonly Color GLOW = new Color(0.4f, 0.33f, 0.31f), EDGE = new Color(0.1f, 0.12f, 0.19f);

    [MenuItem("The Last Mile/Art/Generate Portraits")]
    private static void Menu() => Debug.Log(Generate(0, int.MaxValue));

    /// <summary>Some people at a time, because everybody takes a while.</summary>
    public static string Generate(int first, int count)
    {
        Directory.CreateDirectory(FOLDER);
        string[] names = PeopleArt.Names.Skip(first).Take(count).ToArray();
        RenderPipelineAsset own = QualitySettings.renderPipeline;
        QualitySettings.renderPipeline = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
        Color ambient = RenderSettings.ambientLight;
        AmbientMode mode = RenderSettings.ambientMode;
        bool hadFog = RenderSettings.fog;
        var studio = new Studio();
        try
        {
            RenderSettings.fog = false;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.44f, 0.43f, 0.5f);
            foreach (string name in names) Save(name, studio);
        }
        finally
        {
            studio.Close();
            QualitySettings.renderPipeline = own;
            RenderSettings.ambientLight = ambient;
            RenderSettings.ambientMode = mode;
            RenderSettings.fog = hadFog;
        }
        return names.Length + " people";
    }

    private static void Save(string name, Studio studio)
    {
        var sheet = new Texture2D(PIXELS * TIERS, PIXELS * Portrait.CLASSES, TextureFormat.RGBA32, false);
        foreach (SpecialistClass kind in Enum.GetValues(typeof(SpecialistClass)))
        {
            for (int tier = 1; tier <= TIERS; tier++) sheet.SetPixels((tier - 1) * PIXELS, (int)kind * PIXELS, PIXELS, PIXELS, Cut(studio.Shoot(name, kind, tier)));
        }
        string path = FOLDER + name + ".png";
        File.WriteAllBytes(path, sheet.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(sheet);
        AssetDatabase.ImportAsset(path);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer.wrapMode == TextureWrapMode.Clamp && importer.alphaIsTransparency) return; // Set up before.
        importer.textureType = TextureImporterType.Default;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.SaveAndReimport();
    }

    // In a rounded square of evening light. Four pixels of the shot make one of the picture.
    private static Color[] Cut(Color[] shot)
    {
        var picture = new Color[PIXELS * PIXELS];
        for (int row = 0; row < PIXELS; row++)
        {
            for (int column = 0; column < PIXELS; column++)
            {
                var point = new Vector2((column + 0.5f) / PIXELS - 0.5f, (row + 0.5f) / PIXELS - 0.5f);
                Color behind = Color.Lerp(GLOW, EDGE, Mathf.SmoothStep(0f, 1f, (point - new Vector2(0f, 0.08f)).magnitude / 0.6f)), sum = Color.clear;
                for (int i = 0; i < 4; i++)
                {
                    Color seen = shot[(row * 2 + (i >> 1)) * SHOT + column * 2 + (i & 1)];
                    sum += Color.Lerp(behind, new Color(seen.r, seen.g, seen.b), seen.a) * 0.25f;
                }
                const float HALF = 0.475f; // A little inside the frame, which covers the edge.
                Vector2 outside = new Vector2(Mathf.Abs(point.x), Mathf.Abs(point.y)) - Vector2.one * (HALF - CORNER);
                float distance = Vector2.Max(outside, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(outside.x, outside.y), 0f) - CORNER;
                sum.a = Mathf.Clamp01(0.5f - distance * PIXELS);
                picture[row * PIXELS + column] = sum;
            }
        }
        return picture;
    }

    // One room for all pictures.
    private class Studio
    {
        private readonly Scene scene = EditorSceneManager.NewPreviewScene();
        private readonly RenderTexture target = new RenderTexture(SHOT, SHOT, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 };
        private readonly Texture2D picture = new Texture2D(SHOT, SHOT, TextureFormat.RGB24, false);
        private readonly Dictionary<string, Mesh> bodies = new Dictionary<string, Mesh>();
        private readonly SpecialistLooks looks = AssetDatabase.LoadAssetAtPath<SpecialistLooks>("Assets/Resources/SpecialistLooks.asset");
        private readonly MeshRenderer body, head;
        private readonly Camera camera;

        public Studio()
        {
            body = Add("Body").AddComponent<MeshRenderer>();
            head = Add("Head").AddComponent<MeshRenderer>();
            body.gameObject.AddComponent<MeshFilter>();
            head.gameObject.AddComponent<MeshFilter>();
            head.sharedMaterial = looks.campHead;
            var sun = Add("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.9f, 0.78f);
            sun.intensity = 1.25f;
            sun.transform.rotation = Quaternion.Euler(34f, 158f, 0f);
            camera = Add("Camera").AddComponent<Camera>();
            camera.scene = scene;
            camera.enabled = false;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.targetTexture = target;
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = false;
        }

        private GameObject Add(string name)
        {
            var made = new GameObject(name);
            SceneManager.MoveGameObjectToScene(made, scene);
            return made;
        }

        // On black and on white, because the pipeline keeps no transparency: where both agree, there is something.
        public Color[] Shoot(string name, SpecialistClass kind, int tier)
        {
            bool isFemale = PeopleArt.IsFemale(name);
            string key = $"{kind}{tier}{isFemale}";
            Vector3 build = ModelArt.SpecialistBuild(kind);
            if (!bodies.TryGetValue(key, out Mesh mesh))
            {
                mesh = new Mesh();
                SpecialistArt.Build(kind, tier, isFemale, SpecialistArt.Pose.Portrait).Bake(mesh, Matrix4x4.Scale(build), true, false);
                bodies[key] = mesh;
            }
            body.GetComponent<MeshFilter>().sharedMesh = mesh;
            body.sharedMaterial = looks.campSkins[looks.people.First(person => person.name == name).skin];
            head.GetComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>($"Assets/Resources/People/{name}_{HeadFit.Bare}.asset");
            head.transform.localScale = build;

            // Head and shoulders, a little from the side.
            Vector3 focus = new Vector3(0f, 1.6f * build.y, 0.06f);
            camera.transform.position = focus + Quaternion.Euler(-2f, 24f, 0f) * Vector3.forward * 5f + Vector3.up * 0.12f;
            camera.transform.LookAt(focus);
            camera.fieldOfView = 8.2f;

            Color[] onBlack = Read(Color.black), onWhite = Read(Color.white);
            for (int i = 0; i < onBlack.Length; i++)
            {
                float seen = Mathf.Clamp01(1f - (onWhite[i].g - onBlack[i].g));
                Color own = seen > 0.01f ? onBlack[i] / seen : Color.clear;
                own.a = seen;
                onBlack[i] = own;
            }
            return onBlack;
        }

        private Color[] Read(Color behind)
        {
            camera.backgroundColor = behind;
            camera.Render();
            RenderTexture before = RenderTexture.active;
            RenderTexture.active = target;
            picture.ReadPixels(new Rect(0, 0, SHOT, SHOT), 0, 0);
            RenderTexture.active = before;
            return picture.GetPixels();
        }

        public void Close()
        {
            EditorSceneManager.ClosePreviewScene(scene);
            target.Release();
            UnityEngine.Object.DestroyImmediate(target);
            UnityEngine.Object.DestroyImmediate(picture);
            foreach (Mesh mesh in bodies.Values) UnityEngine.Object.DestroyImmediate(mesh);
        }
    }
}
