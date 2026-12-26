using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

/// <summary>
/// The pictures of the highway HUD: paper with an ink edge, a tag, paint and a cross by hand, and the pouch that is the skill
/// button. The pouch and what lies in it are real models, shot one by one from the same place, so the pictures fit on each other.
/// </summary>
public static class HudArt
{
    private const string FOLDER = "Assets/Resources/UI/Hud/";
    private static readonly Color INK = new Color(0.2f, 0.14f, 0.105f), PAPER = new Color(0.91f, 0.84f, 0.69f), RED = new Color(0.74f, 0.17f, 0.11f);
    private static readonly Color CANVAS = new Color(0.47f, 0.48f, 0.35f), WEB = new Color(0.3f, 0.31f, 0.22f), BRASS = new Color(0.8f, 0.6f, 0.26f), DARK = new Color(0.12f, 0.1f, 0.08f);

    [MenuItem("The Last Mile/Art/Generate HUD")]
    public static void Generate()
    {
        Directory.CreateDirectory(FOLDER);
        Paper("Paper", 160f, 72f, false, new Vector4(44f, 44f, 44f, 44f));
        Paper("Tag", 200f, 72f, true, new Vector4(108f, 44f, 44f, 44f));
        Vector2 V(float x, float y) => new Vector2(x, y);
        new InkPage(64f, 64f, 2f, 5).Stroke(17f, RED, 1.6f, V(32, 9), V(33, 55)).Stroke(17f, RED, 1.6f, V(9, 31), V(55, 33)).Save(FOLDER + "Cross.png");
        var paint = new InkPage(256f, 64f, 1f, 9);
        // Pulls of a brush from left to right. They cover everything, and streaks stay between them.
        paint.Paper(at => new Color(0.93f, 0.93f, 0.93f, 1f));
        for (int i = 0; i < 13; i++)
        {
            float tone = i % 3 == 0 ? 1f : i % 3 == 1 ? 0.84f : 0.94f;
            paint.Stroke(7f, new Color(tone, tone, tone, 0.85f), 2.4f, V(-10, i * 5.2f), V(90, i * 5.2f + 1f), V(266, i * 5.2f - 1f));
        }
        paint.Save(FOLDER + "Paint.png");
        BackArrow();
        Pouch();
        AssetDatabase.SaveAssets();
    }

    private static float Noise(float x, float y) => Mathf.PerlinNoise(x + 17.3f, y + 5.1f);

    // The border is in pixels, and there are two of them to a unit.
    private static void Paper(string name, float wide, float high, bool isTag, Vector4 border)
    {
        const float ROUND = 13f, LINE = 4.4f;
        var page = new InkPage(wide, high, 2f, 3);
        var hole = new Vector2(25f, high * 0.5f);
        page.Paper(at =>
        {
            Vector2 half = new Vector2(wide, high) * 0.5f, from = new Vector2(Mathf.Abs(at.x - half.x), Mathf.Abs(at.y - half.y)) - half + Vector2.one * (ROUND + 1.5f);
            float edge = Vector2.Max(from, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(from.x, from.y), 0f) - ROUND;
            if (isTag) edge = Mathf.Max(edge, (Mathf.Abs(at.y - half.y) - at.x) * 0.7071f - 9f); // Two corners cut off.
            edge += (Noise(at.x * 0.11f, at.y * 0.11f) - 0.5f) * 2.2f;
            float line = LINE * (0.75f + 0.5f * Noise(at.x * 0.05f, at.y * 0.07f + 9f));
            Color color = PAPER * (0.92f + 0.13f * Noise(at.x * 0.05f, at.y * 0.05f) + 0.05f * Noise(at.x * 0.7f, at.y * 0.7f));
            color = Color.Lerp(color, color * 0.86f, Mathf.Clamp01(1f + (edge + line) / 7f));
            float ink = Mathf.Clamp01(edge + line + 0.5f), through = isTag ? (at - hole).magnitude : 99f;
            if (isTag) ink = Mathf.Max(ink, Mathf.Clamp01(9.5f - through));
            color = Color.Lerp(color, INK, ink);
            color.a = Mathf.Clamp01(0.5f - edge * 2f);
            return color;
        });
        string path = FOLDER + name + ".png";
        page.Save(path);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.spriteBorder = border;
        importer.SaveAndReimport();
    }

    // Bent back, in one pull of a brush and two short ones. White, so it takes any color.
    private static void BackArrow()
    {
        Vector2 V(float x, float y) => new Vector2(x, y);
        var points = new Vector2[17];
        points[0] = V(24, 80);
        points[1] = V(58, 81);
        for (int i = 0; i < 15; i++)
        {
            float angle = Mathf.Lerp(90f, -98f, i / 14f) * Mathf.Deg2Rad;
            points[i + 2] = V(76, 53) + new Vector2(Mathf.Cos(angle) * 31f, Mathf.Sin(angle) * 28f);
        }
        new InkPage(128f, 128f, 2f, 14).Stroke(16f, Color.white, 1.6f, points).Stroke(15f, Color.white, 1.2f, V(51, 108), V(20, 80)).Stroke(15f, Color.white, 1.2f, V(20, 81), V(50, 52)).Save("Assets/Resources/UI/BackBent.png");
    }

    // The pouch
    #region
    private static void Pouch()
    {
        Patch();
        Seam();
        Shoot("PouchBack", kit =>
        {
            kit.Paint(CANVAS * 0.62f).Box(new Vector3(0f, -0.02f, 0.12f), new Vector3(1f, 1.02f, 0.1f), 0.05f);
            // The flap, thrown back, with its lining and the end of the strap.
            kit.Paint(CANVAS * 0.85f).Box(new Vector3(0f, 0.68f, 0.2f), new Vector3(1.02f, 0.42f, 0.06f), 0.05f, new Vector3(-24f, 0f, 0f), 0.94f);
            kit.Paint(WEB * 0.8f).Slab(new Vector3(0f, 0.7f, 0.15f), new Vector3(0.17f, 0.34f, 0.02f), new Vector3(-24f, 0f, 0f));
            kit.Paint(DARK).Slab(new Vector3(0f, 0.28f, 0.06f), new Vector3(0.84f, 0.4f, 0.02f), Vector3.zero);
        });
        Shoot("PouchFront", kit =>
        {
            Pocket(kit);
            kit.Paint(BRASS).Lathe(new Vector3(0f, -0.13f, -0.31f), new Vector3(-90f, 0f, 0f), Vector3.one, 8, false, new Vector2(0.065f, 0f), new Vector2(0.05f, 0.03f));
        });
        Shoot("PouchClosed", kit =>
        {
            Pocket(kit);
            kit.Paint(CANVAS * 0.62f).Box(new Vector3(0f, 0.02f, 0.12f), new Vector3(1f, 1.02f, 0.1f), 0.05f);
            kit.Paint(CANVAS * 1.1f).Box(new Vector3(0f, 0.49f, -0.05f), new Vector3(1.07f, 0.17f, 0.46f), 0.08f);
            kit.Paint(CANVAS * 1.04f).Box(new Vector3(0f, 0.2f, -0.31f), new Vector3(0.98f, 0.66f, 0.12f), 0.055f, new Vector3(5f, 0f, 0f), 1.08f, 1.1f);
            kit.Paint(CANVAS * 0.72f).Slab(new Vector3(0f, -0.07f, -0.39f), new Vector3(0.86f, 0.025f, 0.012f), new Vector3(5f, 0f, 0f));
            // Strap and buckle.
            kit.Paint(WEB).Box(new Vector3(0f, 0.08f, -0.4f), new Vector3(0.2f, 0.78f, 0.035f), 0.012f, new Vector3(4f, 0f, 0f));
            kit.Paint(BRASS).Box(new Vector3(0f, -0.13f, -0.435f), new Vector3(0.28f, 0.17f, 0.04f), 0.015f, new Vector3(4f, 0f, 0f));
            kit.Paint(WEB * 0.6f).Slab(new Vector3(0f, -0.13f, -0.462f), new Vector3(0.17f, 0.075f, 0.012f), new Vector3(4f, 0f, 0f));
            // Sewn on by somebody at home.
            kit.Paint(new Color(0.3f, 0.45f, 0.62f)).Slab(new Vector3(0.31f, 0.3f, -0.385f), new Vector3(0.2f, 0.19f, 0.012f), new Vector3(5f, 0f, -8f));
        });
        Shoot("PouchGrenade", kit =>
        {
            Color olive = new Color(0.3f, 0.37f, 0.17f);
            kit.At(new Vector3(-0.02f, 0.27f, -0.03f), new Vector3(0f, 0f, 9f));
            kit.Paint(olive).Lathe(Vector3.zero, Vector3.zero, Vector3.one, 10, false, new Vector2(0.13f, -0.36f), new Vector2(0.25f, -0.27f), new Vector2(0.3f, -0.1f), new Vector2(0.3f, 0.06f), new Vector2(0.24f, 0.2f), new Vector2(0.12f, 0.28f));
            for (int i = -1; i <= 1; i++) kit.Paint(olive * 0.62f).Lathe(new Vector3(0f, i * 0.13f - 0.02f, 0f), Vector3.zero, Vector3.one, 10, false, new Vector2(i == 0 ? 0.312f : 0.292f, -0.014f), new Vector2(i == 0 ? 0.312f : 0.292f, 0.014f));
            kit.Paint(new Color(0.55f, 0.56f, 0.54f)).Lathe(new Vector3(0f, 0.27f, 0f), Vector3.zero, Vector3.one, 8, false, new Vector2(0.12f, 0f), new Vector2(0.12f, 0.1f), new Vector2(0.08f, 0.15f));
            // The lever down its side, and the ring.
            kit.Paint(new Color(0.66f, 0.67f, 0.62f)).Box(new Vector3(0.1f, 0.41f, -0.05f), new Vector3(0.34f, 0.055f, 0.12f), 0.015f, new Vector3(0f, 0f, -16f));
            kit.Paint(new Color(0.6f, 0.61f, 0.57f)).Box(new Vector3(0.31f, 0.18f, -0.08f), new Vector3(0.05f, 0.42f, 0.12f), 0.015f, new Vector3(0f, 0f, 7f));
            for (int i = 0; i < 9; i++)
            {
                float a = i * 40f * Mathf.Deg2Rad, b = (i + 1) * 40f * Mathf.Deg2Rad;
                kit.Paint(BRASS * 1.15f).Bone(new Vector3(-0.24f + Mathf.Cos(a) * 0.12f, 0.33f + Mathf.Sin(a) * 0.12f, -0.1f), new Vector3(-0.24f + Mathf.Cos(b) * 0.12f, 0.33f + Mathf.Sin(b) * 0.12f, -0.1f), 0.022f, 0.022f, 5);
            }
        });
    }

    private static void Pocket(MeshKit kit)
    {
        kit.Paint(CANVAS).Box(new Vector3(0f, -0.2f, -0.1f), new Vector3(0.92f, 0.74f, 0.4f), 0.14f, default, 1.1f, 0.92f);
        // A hem at the top, two seams and webbing across.
        kit.Paint(CANVAS * 1.12f).Box(new Vector3(0f, 0.12f, -0.11f), new Vector3(1.03f, 0.1f, 0.4f), 0.045f);
        for (int side = -1; side <= 1; side += 2) kit.Paint(CANVAS * 0.7f).Slab(new Vector3(side * 0.36f, -0.2f, -0.294f), new Vector3(0.018f, 0.6f, 0.012f), Vector3.zero);
        kit.Paint(WEB).Slab(new Vector3(0f, -0.34f, -0.298f), new Vector3(0.8f, 0.12f, 0.02f), Vector3.zero);
        for (int i = -2; i <= 2; i++) kit.Paint(WEB * 0.66f).Slab(new Vector3(i * 0.17f, -0.34f, -0.31f), new Vector3(0.018f, 0.12f, 0.01f), Vector3.zero);
        // Wear: a darker, greasy corner.
        kit.Paint(CANVAS * 0.8f).Slab(new Vector3(-0.2f, -0.44f, -0.297f), new Vector3(0.26f, 0.07f, 0.01f), new Vector3(0f, 0f, 5f));
    }

    // A square of old cloth that everything is sewn to. The seam is dark until it lights up.
    private const float SEAM = 0.415f, SEAM_ROUND = 0.13f;

    private static void Patch()
    {
        var page = new InkPage(256f, 256f, 1f, 31);
        page.Paper(at =>
        {
            Vector2 point = at / 256f - Vector2.one * 0.5f, from = new Vector2(Mathf.Abs(point.x), Mathf.Abs(point.y)) - Vector2.one * 0.34f;
            float edge = Vector2.Max(from, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(from.x, from.y), 0f) - 0.135f + (Noise(at.x * 0.09f, at.y * 0.09f) - 0.5f) * 0.02f + (Noise(at.x * 0.45f, at.y * 0.45f) - 0.5f) * 0.014f;
            // Threads one way and the other.
            float weave = 0.93f + 0.07f * Mathf.Sign(Mathf.Sin(at.x * 1.6f) * Mathf.Sin(at.y * 1.6f));
            Color color = new Color(0.31f, 0.27f, 0.2f) * (weave * (0.82f + 0.36f * Noise(at.x * 0.02f, at.y * 0.02f)));
            color = Color.Lerp(color, DARK, Mathf.Clamp01(1f + edge / 0.02f) * 0.75f);
            color.a = Mathf.Clamp01(0.5f - edge * 256f);
            return color;
        });
        Stitches(page, new Color(0.13f, 0.11f, 0.08f, 0.95f), 9f);
        page.Save(FOLDER + "PouchPatch.png");
    }

    private static void Seam()
    {
        var page = new InkPage(256f, 256f, 1f, 32);
        Stitches(page, Color.white, 7.5f);
        page.Save(FOLDER + "PouchSeam.png");
    }

    private static void Stitches(InkPage page, Color color, float width)
    {
        const int COUNT = 28;
        // Once around a rounded square, clockwise from the top.
        Vector2 On(float share)
        {
            float straight = 2f * (SEAM - SEAM_ROUND), arc = Mathf.PI * 0.5f * SEAM_ROUND, all = 4f * (straight + arc), left = Mathf.Repeat(share, 1f) * all + straight * 0.5f;
            int side = Mathf.FloorToInt(left / (straight + arc)) % 4;
            left -= Mathf.Floor(left / (straight + arc)) * (straight + arc);
            Vector2 point = left < straight ? new Vector2(left - straight * 0.5f, SEAM)
                : new Vector2(straight * 0.5f, SEAM - SEAM_ROUND) + new Vector2(Mathf.Sin((left - straight) / SEAM_ROUND), Mathf.Cos((left - straight) / SEAM_ROUND)) * SEAM_ROUND;
            for (int i = 0; i < side; i++) point = new Vector2(point.y, -point.x);
            return (point + Vector2.one * 0.5f) * 256f;
        }
        for (int i = 0; i < COUNT; i++) page.Stroke(width, color, 0.6f, On((i + 0.2f) / COUNT), On((i + 0.5f) / COUNT), On((i + 0.8f) / COUNT));
    }

    // On black and on white, because the pipeline keeps no transparency.
    private static void Shoot(string name, Action<MeshKit> build)
    {
        const int SHOT = 512, PIXELS = 256;
        var kit = new MeshKit(name.Length) { Wear = 0.06f, ShadeReach = 0.35f };
        build(kit);
        var mesh = new Mesh();
        kit.Bake(mesh, Matrix4x4.identity, false, true);
        RenderPipelineAsset own = QualitySettings.renderPipeline;
        QualitySettings.renderPipeline = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
        (Color ambient, AmbientMode mode, bool hadFog) = (RenderSettings.ambientLight, RenderSettings.ambientMode, RenderSettings.fog);
        Scene scene = EditorSceneManager.NewPreviewScene();
        var target = new RenderTexture(SHOT, SHOT, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 };
        var picture = new Texture2D(SHOT, SHOT, TextureFormat.RGB24, false);
        try
        {
            RenderSettings.fog = false;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.62f, 0.6f, 0.62f);
            GameObject Add(string title)
            {
                var made = new GameObject(title);
                SceneManager.MoveGameObjectToScene(made, scene);
                return made;
            }
            GameObject model = Add("Model");
            model.AddComponent<MeshFilter>().sharedMesh = mesh;
            model.AddComponent<MeshRenderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Stylized/Gate.mat");
            var sun = Add("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.93f, 0.8f);
            sun.intensity = 1.7f;
            sun.transform.rotation = Quaternion.Euler(42f, 28f, 0f);
            var camera = Add("Camera").AddComponent<Camera>();
            camera.scene = scene;
            camera.enabled = false;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.targetTexture = target;
            camera.orthographic = true;
            camera.orthographicSize = 0.78f;
            camera.transform.rotation = Quaternion.Euler(16f, 0f, 0f);
            camera.transform.position = new Vector3(0f, 0.14f, 0f) - camera.transform.forward * 10f;
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = false;
            Color[] Read(Color behind)
            {
                camera.backgroundColor = behind;
                camera.Render();
                RenderTexture before = RenderTexture.active;
                RenderTexture.active = target;
                picture.ReadPixels(new Rect(0, 0, SHOT, SHOT), 0, 0);
                RenderTexture.active = before;
                return picture.GetPixels();
            }
            Color[] black = Read(Color.black), white = Read(Color.white);
            var small = new Texture2D(PIXELS, PIXELS, TextureFormat.RGBA32, false);
            for (int y = 0; y < PIXELS; y++)
            {
                for (int x = 0; x < PIXELS; x++)
                {
                    Color sum = Color.clear;
                    for (int i = 0; i < 4; i++)
                    {
                        int at = (y * 2 + (i >> 1)) * SHOT + x * 2 + (i & 1);
                        sum += new Color(black[at].r, black[at].g, black[at].b, Mathf.Clamp01(1f - (white[at].g - black[at].g))) * 0.25f;
                    }
                    Color mixed = sum.a > 0f ? new Color(sum.r, sum.g, sum.b) / sum.a : Color.clear;
                    mixed.a = sum.a;
                    small.SetPixel(x, y, mixed);
                }
            }
            string path = FOLDER + name + ".png";
            File.WriteAllBytes(path, small.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(small);
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
            target.Release();
            UnityEngine.Object.DestroyImmediate(target);
            UnityEngine.Object.DestroyImmediate(picture);
            UnityEngine.Object.DestroyImmediate(mesh);
            QualitySettings.renderPipeline = own;
            (RenderSettings.ambientLight, RenderSettings.ambientMode, RenderSettings.fog) = (ambient, mode, hadFog);
        }
    }
    #endregion
}
