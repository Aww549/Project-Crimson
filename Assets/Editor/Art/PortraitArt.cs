using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

/// <summary>
/// Takes the round pictures of the Specialists that the roster shows: head and shoulders of the real model, for every class,
/// Tier and body. Run it again whenever a model changes.
/// </summary>
public static class PortraitArt
{
    private const string FOLDER = "Assets/Resources/UI/Portraits/";
    private const int PIXELS = 256, SHOT = PIXELS * 2; // Shot twice as large, for smooth edges.
    private static readonly Color GLOW = new Color(0.4f, 0.33f, 0.31f), EDGE = new Color(0.1f, 0.12f, 0.19f);

    [MenuItem("The Last Mile/Art/Generate Portraits")]
    private static void Menu() => Debug.Log(Generate());

    public static string Generate()
    {
        Directory.CreateDirectory(FOLDER);
        var library = AssetDatabase.LoadAssetAtPath<FigureLibrary>("Assets/Resources/FigureLibrary.asset");
        RenderPipelineAsset own = QualitySettings.renderPipeline;
        QualitySettings.renderPipeline = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
        Color ambient = RenderSettings.ambientLight;
        AmbientMode mode = RenderSettings.ambientMode;
        bool hadFog = RenderSettings.fog;
        int count = 0;
        try
        {
            RenderSettings.fog = false;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.44f, 0.43f, 0.5f);
            foreach (SpecialistClass kind in Enum.GetValues(typeof(SpecialistClass)))
            {
                for (int tier = 1; tier <= SpecialistRules.TOP_TIER; tier++)
                {
                    foreach (bool isFemale in new[] { false, true })
                    {
                        Save(Shoot(library.Specialist(kind, tier, isFemale), kind), $"{kind}{tier}_{(isFemale ? "F" : "M")}");
                        count++;
                    }
                }
            }
        }
        finally
        {
            QualitySettings.renderPipeline = own;
            RenderSettings.ambientLight = ambient;
            RenderSettings.ambientMode = mode;
            RenderSettings.fog = hadFog;
        }
        return count + " portraits";
    }

    // On black and on white, because the pipeline keeps no transparency: where both agree, there is something.
    private static Color[] Shoot(Mesh figure, SpecialistClass kind)
    {
        Scene scene = EditorSceneManager.NewPreviewScene();
        var target = new RenderTexture(SHOT, SHOT, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 };
        try
        {
            var model = new GameObject("Model");
            SceneManager.MoveGameObjectToScene(model, scene);
            model.AddComponent<MeshFilter>().sharedMesh = figure;
            model.AddComponent<MeshRenderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Stylized/CampFigure.mat");
            var sun = new GameObject("Sun").AddComponent<Light>();
            SceneManager.MoveGameObjectToScene(sun.gameObject, scene);
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.9f, 0.78f);
            sun.intensity = 1.25f;
            sun.transform.rotation = Quaternion.Euler(34f, 158f, 0f);

            var camera = new GameObject("Camera").AddComponent<Camera>();
            SceneManager.MoveGameObjectToScene(camera.gameObject, scene);
            camera.scene = scene;
            camera.enabled = false;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.targetTexture = target;
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = false;
            // Head and shoulders, a little from the side. The Grenadier is broad, the Sniper tall.
            Vector3 focus = new Vector3(0f, kind == SpecialistClass.Sniper ? 1.72f : kind == SpecialistClass.Engineer ? 1.66f : 1.58f, 0.05f);
            camera.transform.position = focus + Quaternion.Euler(-3f, 24f, 0f) * Vector3.forward * 5f + Vector3.up * 0.2f;
            camera.transform.LookAt(focus);
            camera.fieldOfView = kind == SpecialistClass.Grenadier ? 12.4f : 11.4f;

            Color[] onBlack = Read(camera, target, Color.black), onWhite = Read(camera, target, Color.white);
            for (int i = 0; i < onBlack.Length; i++)
            {
                float seen = Mathf.Clamp01(1f - (onWhite[i].g - onBlack[i].g));
                Color own = seen > 0.01f ? onBlack[i] / seen : Color.clear;
                own.a = seen;
                onBlack[i] = own;
            }
            return onBlack;
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
            target.Release();
            UnityEngine.Object.DestroyImmediate(target);
        }
    }

    private static Color[] Read(Camera camera, RenderTexture target, Color behind)
    {
        camera.backgroundColor = behind;
        camera.Render();
        RenderTexture before = RenderTexture.active;
        RenderTexture.active = target;
        var picture = new Texture2D(SHOT, SHOT, TextureFormat.RGB24, false);
        picture.ReadPixels(new Rect(0, 0, SHOT, SHOT), 0, 0);
        RenderTexture.active = before;
        Color[] pixels = picture.GetPixels();
        UnityEngine.Object.DestroyImmediate(picture);
        return pixels;
    }

    // In a disc of evening light. Four pixels of the shot make one of the picture.
    private static void Save(Color[] shot, string name)
    {
        ReadabilityArtGenerator.SaveSprite(FOLDER + name, PIXELS, PIXELS, (x, y) =>
        {
            int column = Mathf.Min((int)(x * PIXELS), PIXELS - 1) * 2, row = Mathf.Min((int)(y * PIXELS), PIXELS - 1) * 2;
            var point = new Vector2(x - 0.5f, y - 0.5f);
            Color color = Color.Lerp(GLOW, EDGE, Mathf.SmoothStep(0f, 1f, (point - new Vector2(0f, 0.08f)).magnitude / 0.52f)), sum = Color.clear;
            for (int i = 0; i < 4; i++)
            {
                Color seen = shot[(row + (i >> 1)) * SHOT + column + (i & 1)];
                sum += Color.Lerp(color, new Color(seen.r, seen.g, seen.b), seen.a) * 0.25f;
            }
            sum.a = Mathf.Clamp01((0.495f - point.magnitude) * PIXELS);
            return sum;
        });
    }
}
