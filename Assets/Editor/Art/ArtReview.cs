using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

/// <summary>
/// Photographs a model the way players see it, with the Mobile render settings: close-ups, silhouette, the real 9:16 view,
/// grayscale and three kinds of color vision, and measures how far it stands out from the road of every biome.
/// Writes to ArtReview/ beside Assets, and changes nothing in the project.
/// </summary>
public static class ArtReview
{
    private const string FOLDER = "ArtReview/";
    private const int WIDE = 540, TALL = 960;
    private const float UPPER_SHARE = 0.6f; // Boots are dark on purpose.

    /// <summary>The warm filter on the sun in SampleScene. It tints every look.</summary>
    public const float SUN_KELVIN = 5000f;

    /// <summary>A model on the road: which prefab, how high its root stands, its scale in the game, and which way it faces.</summary>
    public struct Subject
    {
        public string name, prefab;
        public float rootY;
        public bool isSquad;
    }

    public static readonly Subject SHAMBLER = new Subject { name = "Shambler", prefab = "Assets/Prefabs/Zombie.prefab", rootY = 1f };
    public static readonly Subject RIFLEMAN = new Subject { name = "Rifleman", prefab = "Assets/Prefabs/Survivor_Prefab_New.prefab", rootY = 0.5f, isSquad = true };

    private static readonly string[] BIOMES = { "Outskirts", "Industrial", "IndustrialDusk", "CheckpointRow", "Wards", "GroundZero" };

    [MenuItem("The Last Mile/Art/Review Models")]
    private static void ReviewAll() => Debug.Log(Run("now"));

    public static string Run(string label, string pipeline = "Mobile")
    {
        var report = new StringBuilder(pipeline + "\n");
        Directory.CreateDirectory(FOLDER);
        // Not by quality level: while Windows is the build target, Unity ignores the phone levels.
        RenderPipelineAsset own = QualitySettings.renderPipeline;
        QualitySettings.renderPipeline = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>($"Assets/Settings/{pipeline}_RPAsset.asset");
        try
        {
            foreach (Subject subject in new[] { RIFLEMAN, SHAMBLER })
            {
                Sheet(subject, label, report);
                Table(subject, report);
            }
            Sectors(label);
        }
        finally
        {
            QualitySettings.renderPipeline = own;
        }
        File.WriteAllText(FOLDER + label + "_contrast.txt", report.ToString());
        return report.ToString();
    }

    // Sheets
    #region
    private static void Sheet(Subject subject, string label, StringBuilder report)
    {
        BiomeLook biome = Biome("Outskirts").Look(5);
        var tiles = new List<Texture2D>();
        using (var set = new Stage(biome))
        {
            GameObject model = set.Add(subject, Vector3.zero);
            foreach (MeshFilter filter in model.GetComponentsInChildren<MeshFilter>())
            {
                report.AppendLine($"{subject.name}: {filter.sharedMesh.name}, {filter.sharedMesh.triangles.Length / 3} triangles, {filter.GetComponent<Renderer>().sharedMaterials.Length} material(s)");
            }
            float front = subject.isSquad ? 1f : -1f;
            set.Look(new Vector3(1.9f, 1.9f, 2.6f * front), new Vector3(0f, 1f, 0f), 46f);
            tiles.Add(set.Shoot(WIDE, TALL));
            set.Look(new Vector3(-1.6f, 2.6f, -2.8f * front), new Vector3(0f, 1f, 0f), 46f);
            tiles.Add(set.Shoot(WIDE, TALL));
            tiles.Add(set.Silhouette(model));
        }
        Texture2D game = GameView(biome, 5);
        tiles.Add(game);
        tiles.Add(Recolor(game, color => { float grey = Vector3.Dot(color, new Vector3(0.2126f, 0.7152f, 0.0722f)); return new Vector3(grey, grey, grey); }));
        foreach (Matrix4x4 vision in VISIONS) tiles.Add(Recolor(game, color => vision.MultiplyVector(color)));
        Save(tiles, 4, $"{subject.name}_{label}");
    }

    // The squad with a few riflemen, and zombies from 10 to 45 meters ahead in both lanes.
    private static Texture2D GameView(BiomeLook look, int stage)
    {
        using (var set = new Stage(look, stage))
        {
            set.Crowd();
            set.GameCamera();
            return set.Shoot(WIDE, TALL);
        }
    }

    // One sheet of every biome as its first stage looks, and one for each biome that changes from stage to stage.
    private static void Sectors(string label)
    {
        var firsts = new List<Texture2D>();
        foreach (string name in BIOMES)
        {
            BiomeData biome = Biome(name);
            firsts.Add(GameView(biome.looks[0], biome.looks[0].firstStage));
            if (biome.looks.Length > 1) Sector(name, label);
        }
        Save(firsts, 3, "Biomes_" + label);
    }

    /// <summary>The stages of one biome side by side, as the player sees them.</summary>
    public static void Sector(string name, string label)
    {
        var tiles = new List<Texture2D>();
        foreach (BiomeLook look in Biome(name).looks) tiles.Add(GameView(look, look.firstStage));
        Save(tiles, tiles.Count, $"{name}_{label}");
    }

    private static void Save(List<Texture2D> tiles, int columns, string name)
    {
        int rows = (tiles.Count + columns - 1) / columns;
        var sheet = new Texture2D(columns * WIDE, rows * TALL, TextureFormat.RGB24, false);
        for (int i = 0; i < tiles.Count; i++)
        {
            sheet.SetPixels(i % columns * WIDE, (rows - 1 - i / columns) * TALL, WIDE, TALL, tiles[i].GetPixels());
            UnityEngine.Object.DestroyImmediate(tiles[i]);
        }
        File.WriteAllBytes(FOLDER + name + ".png", sheet.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(sheet);
    }
    #endregion

    // Contrast
    #region
    private static void Table(Subject subject, StringBuilder report)
    {
        foreach (string name in BIOMES)
        foreach (BiomeLook look in Biome(name).looks)
        {
            using (var set = new Stage(look, look.firstStage))
            {
                GameObject model = set.Add(subject, new Vector3(-2.5f, 0f, subject.isSquad ? 0f : 14f));
                set.GameCamera();
                Texture2D with = set.Shoot(WIDE, TALL);
                Texture2D mask = set.Mask(model);
                model.SetActive(false);
                Texture2D without = set.Shoot(WIDE, TALL);
                (float figure, float road) = Measure(with, without, mask);
                report.AppendLine($"{subject.name} on {name} {look.firstStage}: L* {figure:0.0}, road {road:0.0}, difference {figure - road:0.0}");
                foreach (Texture2D texture in new[] { with, mask, without }) UnityEngine.Object.DestroyImmediate(texture);
            }
        }
    }

    private static (float, float) Measure(Texture2D with, Texture2D without, Texture2D mask)
    {
        Color[] shape = mask.GetPixels(), figure = with.GetPixels(), road = without.GetPixels();
        int low = TALL, high = 0;
        for (int i = 0; i < shape.Length; i++)
        {
            if (shape[i].r < 0.5f) continue;
            low = Mathf.Min(low, i / WIDE);
            high = Mathf.Max(high, i / WIDE);
        }
        float from = Mathf.Lerp(high, low, UPPER_SHARE), figureSum = 0f, roadSum = 0f;
        int count = 0;
        for (int i = 0; i < shape.Length; i++)
        {
            if (shape[i].r < 0.5f || i / WIDE < from) continue;
            figureSum += Lightness(figure[i]);
            roadSum += Lightness(road[i]);
            count++;
        }
        return count == 0 ? (0f, 0f) : (figureSum / count, roadSum / count);
    }

    private static float Lightness(Color color)
    {
        Color linear = color.linear;
        float y = 0.2126f * linear.r + 0.7152f * linear.g + 0.0722f * linear.b;
        return y > 0.008856f ? 116f * Mathf.Pow(y, 1f / 3f) - 16f : 903.3f * y;
    }

    // Machado 2009, full strength, for linear colors: red-blind, green-blind, blue-blind.
    private static readonly Matrix4x4[] VISIONS =
    {
        Rows(0.152286f, 1.052583f, -0.204868f, 0.114503f, 0.786281f, 0.099216f, -0.003882f, -0.048116f, 1.051998f),
        Rows(0.367322f, 0.860646f, -0.227968f, 0.280085f, 0.672501f, 0.047413f, -0.011820f, 0.042940f, 0.968881f),
        Rows(1.255528f, -0.076749f, -0.178779f, -0.078411f, 0.930809f, 0.147602f, 0.004733f, 0.691367f, 0.303900f)
    };

    private static Matrix4x4 Rows(float a, float b, float c, float d, float e, float f, float g, float h, float i)
    {
        Matrix4x4 matrix = Matrix4x4.identity;
        matrix.SetRow(0, new Vector4(a, b, c, 0f));
        matrix.SetRow(1, new Vector4(d, e, f, 0f));
        matrix.SetRow(2, new Vector4(g, h, i, 0f));
        return matrix;
    }

    private static Texture2D Recolor(Texture2D source, Func<Vector3, Vector3> change)
    {
        Color[] pixels = source.GetPixels();
        for (int i = 0; i < pixels.Length; i++)
        {
            Color linear = pixels[i].linear;
            Vector3 changed = change(new Vector3(linear.r, linear.g, linear.b));
            pixels[i] = new Color(Mathf.Clamp01(changed.x), Mathf.Clamp01(changed.y), Mathf.Clamp01(changed.z)).gamma;
        }
        var result = new Texture2D(source.width, source.height, TextureFormat.RGB24, false);
        result.SetPixels(pixels);
        return result;
    }
    #endregion

    public static BiomeData Biome(string name) => AssetDatabase.LoadAssetAtPath<BiomeData>($"Assets/GameData/Biomes/Biome_{name}.asset");

    // The open scene lends its fog and ambient light, so they are put back afterwards.
    private class SavedLook
    {
        private readonly Color fog = RenderSettings.fogColor, ambient = RenderSettings.ambientLight;
        private readonly float start = RenderSettings.fogStartDistance, end = RenderSettings.fogEndDistance;
        private readonly AmbientMode mode = RenderSettings.ambientMode;

        public void Restore()
        {
            RenderSettings.fogColor = fog;
            RenderSettings.ambientLight = ambient;
            RenderSettings.fogStartDistance = start;
            RenderSettings.fogEndDistance = end;
            RenderSettings.ambientMode = mode;
        }
    }

    /// <summary>A hidden scene with one biome's road, light and fog.</summary>
    public class Stage : IDisposable
    {
        private readonly Scene scene = EditorSceneManager.NewPreviewScene();
        private readonly Camera camera;
        private readonly BiomeLook biome;
        private readonly SavedLook look = new SavedLook();

        public Stage(BiomeLook biome, int stage = 1)
        {
            this.biome = biome;
            RenderSettings.fogColor = biome.fogColor;
            RenderSettings.fogStartDistance = biome.fogStart;
            RenderSettings.fogEndDistance = biome.fogEnd;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = biome.ambientColor;
            Shader.SetGlobalColor("_RimColor", biome.rimColor);
            Shader.SetGlobalFloat("_RoadScrollDist", 0.6f);
            Shader.SetGlobalVector("_SquadPose", new Vector4(1f, 0f, 0f, 0f));

            var sun = Create("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = biome.lightColor;
            sun.intensity = biome.lightIntensity;
            sun.useColorTemperature = true;
            sun.colorTemperature = SUN_KELVIN;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(biome.lightAngles);

            var volume = Create("Volume").AddComponent<Volume>();
            volume.sharedProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Settings/SampleSceneProfile.asset");

            camera = Create("Camera").AddComponent<Camera>();
            camera.scene = scene;
            camera.enabled = false;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = biome.fogColor;
            camera.nearClipPlane = 0.3f;
            camera.farClipPlane = 200f;
            camera.gameObject.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;

            for (int i = 0; i < 4; i++)
            {
                Transform tile = Place("Assets/Prefabs/Road.prefab", new Vector3(0f, 0f, i * 50f)).transform;
                RoadManager.Dress(tile, biome);
            }
            if (biome.roadside.Length == 0) return;
            // The same pieces in the same order as in the game.
            var deck = new RoadsideDeck(biome.roadside.Length, stage);
            for (int i = 0; i < 7; i++)
            {
                RoadsidePiece piece = biome.roadside[deck.Next()];
                GameObject shown = Create("Roadside");
                shown.AddComponent<MeshFilter>().sharedMesh = piece.mesh;
                shown.AddComponent<MeshRenderer>().sharedMaterial = biome.roadsideMaterial;
                shown.transform.SetPositionAndRotation(new Vector3(0f, 0f, -2.5f + i * biome.roadsideLength), Quaternion.Euler(0f, piece.canTurn && deck.FlipCoin() ? 180f : 0f, 0f));
            }
        }

        private GameObject Create(string name)
        {
            var created = new GameObject(name);
            SceneManager.MoveGameObjectToScene(created, scene);
            return created;
        }

        public GameObject Place(string prefab, Vector3 position)
        {
            var placed = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(prefab), scene);
            placed.transform.position = position;
            return placed;
        }

        public GameObject Add(Subject subject, Vector3 road) => Place(subject.prefab, road + Vector3.up * subject.rootY);

        public void Crowd()
        {
            var leader = GameObject.CreatePrimitive(PrimitiveType.Cube);
            SceneManager.MoveGameObjectToScene(leader, scene);
            leader.transform.position = new Vector3(-2.5f, 0.5f, 0f);
            leader.GetComponent<Renderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Navy_Leader_Mat.mat");
            for (int i = 0; i < 10; i++) Add(RIFLEMAN, new Vector3(-2.5f + (i % 5 - 2) * 1.5f, 0f, -(i / 5 + 1) * 2f));
            Vector2[] zombies = { new Vector2(-2.9f, 10f), new Vector2(-1.8f, 13f), new Vector2(2.4f, 12f), new Vector2(2f, 17f), new Vector2(3.1f, 20f), new Vector2(-2.4f, 24f), new Vector2(2.6f, 28f), new Vector2(-2.7f, 35f), new Vector2(2.3f, 45f) };
            foreach (Vector2 at in zombies) Add(SHAMBLER, new Vector3(at.x, 0f, at.y));
        }

        public void Look(Vector3 from, Vector3 at, float fieldOfView)
        {
            camera.fieldOfView = fieldOfView;
            camera.transform.position = from;
            camera.transform.LookAt(at);
        }

        // As CameraFollow sets it up for a small squad.
        public void GameCamera()
        {
            camera.fieldOfView = 60f;
            camera.transform.SetPositionAndRotation(new Vector3(0f, 15f, -11.2f), Quaternion.Euler(32f, 0f, 0f));
        }

        public Texture2D Shoot(int width, int height)
        {
            var target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            target.antiAliasing = ((UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline).msaaSampleCount;
            camera.targetTexture = target;
            camera.Render();
            RenderTexture before = RenderTexture.active;
            RenderTexture.active = target;
            var picture = new Texture2D(width, height, TextureFormat.RGB24, false);
            picture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            picture.Apply();
            RenderTexture.active = before;
            camera.targetTexture = null;
            target.Release();
            UnityEngine.Object.DestroyImmediate(target);
            return picture;
        }

        // Plain black on a pale ground.
        public Texture2D Silhouette(GameObject model) => Flat(model, Color.black, new Color(0.7f, 0.7f, 0.7f));

        public Texture2D Mask(GameObject model) => Flat(model, Color.white, Color.black);

        private Texture2D Flat(GameObject model, Color figure, Color ground)
        {
            var material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            material.SetColor("_BaseColor", figure);
            var hidden = new List<Renderer>();
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (root == model) continue;
                foreach (Renderer other in root.GetComponentsInChildren<Renderer>())
                {
                    if (!other.enabled) continue;
                    other.enabled = false;
                    hidden.Add(other);
                }
            }
            var own = new Dictionary<Renderer, Material[]>();
            foreach (Renderer part in model.GetComponentsInChildren<Renderer>())
            {
                own[part] = part.sharedMaterials;
                part.sharedMaterials = Array.ConvertAll(part.sharedMaterials, _ => material);
            }
            bool hadFog = RenderSettings.fog;
            RenderSettings.fog = false;
            var data = camera.GetComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = false;
            camera.backgroundColor = ground;

            Texture2D picture = Shoot(WIDE, TALL);

            camera.backgroundColor = biome.fogColor;
            data.renderPostProcessing = true;
            RenderSettings.fog = hadFog;
            foreach (KeyValuePair<Renderer, Material[]> part in own) part.Key.sharedMaterials = part.Value;
            foreach (Renderer other in hidden) other.enabled = true;
            UnityEngine.Object.DestroyImmediate(material);
            return picture;
        }

        public void Dispose()
        {
            EditorSceneManager.ClosePreviewScene(scene);
            look.Restore();
        }
    }
}
