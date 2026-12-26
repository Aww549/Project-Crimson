using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

/// <summary>
/// Builds the scene behind the main menu, and the title over it. The road, the houses and the woods are those of the Outskirts,
/// the gate is the player's own, and sky, city, searchlights and mist stay from the first version, which is kept as a copy.
/// </summary>
public static class MenuArt
{
    private const string FOLDER = "Assets/MenuBackdrop/", MESHES = "Assets/Prefabs/Menu/";
    private const string PROFILE = "Assets/Settings/SampleSceneProfile.asset";
    private const int ROAD_STAGE = 2, STRETCHES = 3; // Which stage of the Outskirts it borrows.
    private const float STRETCH = 100f, TILE = 50f, PIECE = 25f;
    private const float GATE_AT = 150f, GATE_SIZE = 2.9f; // Far away and that much larger, so everything beside the road can come out of the mist in front of it.
    private const float STEP = 0.8f;
    private const float EYE = 2.5f, BACK_AT = 15.4f; // High enough to see the camp over the vehicle. Where its open back is.
    private static readonly Color HAZE = new Color(0.478f, 0.251f, 0.157f);

    [MenuItem("The Last Mile/Art/Generate Main Menu")]
    private static void Menu() => Debug.Log(Generate());

    public static string Generate()
    {
        Directory.CreateDirectory(MESHES);
        AssetDatabase.Refresh();
        var log = new StringBuilder();
        Backdrop(log);
        Title();
        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    // The first version is the source of every part that stays, so building again always starts from the same.
    private static string Original(string name)
    {
        string first = $"{FOLDER}{name}_First.prefab";
        if (!File.Exists(first)) AssetDatabase.CopyAsset($"{FOLDER}{name}.prefab", first);
        return first;
    }

    // The scene
    #region
    private static void Backdrop(StringBuilder log)
    {
        string path = FOLDER + "MenuBackdrop.prefab";
        Original("MenuBackdrop");
        GameObject root = PrefabUtility.LoadPrefabContents(path), first = PrefabUtility.LoadPrefabContents(FOLDER + "MenuBackdrop_First.prefab");
        try
        {
            // The root and its camera stay, because the scene knows them.
            Camera view = root.GetComponentInChildren<Camera>(true);
            foreach (Transform child in root.transform.Cast<Transform>().ToArray()) if (child != view.transform) Object.DestroyImmediate(child.gameObject);
            foreach (Transform child in view.transform.Cast<Transform>().ToArray()) Object.DestroyImmediate(child.gameObject);
            Transform Keep(string part, Transform parent, Vector3? at = null, float size = 1f)
            {
                Transform made = Object.Instantiate(first.transform.Find(part).gameObject, parent).transform;
                made.name = part.Substring(part.LastIndexOf('/') + 1);
                if (at.HasValue) made.localPosition = at.Value;
                made.localScale *= size;
                return made;
            }
            Transform Group(string name, Transform parent)
            {
                Transform made = new GameObject(name).transform;
                made.SetParent(parent, false);
                return made;
            }

            view.transform.localPosition = new Vector3(0f, EYE, 0f);
            view.farClipPlane = 1400f;
            view.allowHDR = true;
            UniversalAdditionalCameraData extra = view.GetUniversalAdditionalCameraData();
            extra.renderPostProcessing = true;
            Transform shade = Keep("Camera/Shade", view.transform);
            Transform far = Keep("Far", root.transform), sky = Group("Lights", root.transform), air = Group("Air", root.transform);

            // Two beams from the towers, a red light on the mast, and the glow in the gate.
            Transform left = Keep("Sanctuary/Searchlight L", sky, new Vector3(-18.5f, 20.5f, GATE_AT + 32f), 0.62f), right = Keep("Sanctuary/Searchlight R", sky, new Vector3(18.5f, 20.5f, GATE_AT + 32f), 0.62f);
            Transform beacon = Keep("Sanctuary/Beacon", sky, new Vector3(8.6f * GATE_SIZE, 11.6f * GATE_SIZE, GATE_AT + 27f * GATE_SIZE), 0.5f), glow = Keep("Sanctuary/GateGlow", sky, new Vector3(1.5f, 4.4f, GATE_AT + 22f), 0.3f); // Around the fire inside.
            Transform mistFar = Keep("Air/Mist Far", air, new Vector3(-8f, 2.6f, GATE_AT - 12f), 0.55f), mistMiddle = Keep("Air/Mist Middle", air, new Vector3(9f, 1.4f, 70f), 0.62f), mistNear = Keep("Air/Mist Near", air, new Vector3(-7f, 0.7f, 34f), 0.75f);
            Keep("Air/Embers", air);

            MeshRenderer Show(Transform parent, string name, Mesh mesh, Material material, bool hasShadow)
            {
                var made = new GameObject(name);
                made.transform.SetParent(parent, false);
                made.AddComponent<MeshFilter>().sharedMesh = mesh;
                var part = made.AddComponent<MeshRenderer>();
                part.sharedMaterial = material;
                if (!hasShadow) part.shadowCastingMode = ShadowCastingMode.Off;
                return part;
            }

            // The road, in stretches that all look the same.
            BiomeLook look = AssetDatabase.LoadAssetAtPath<BiomeData>("Assets/GameData/Biomes/Biome_Outskirts.asset").Look(ROAD_STAGE);
            Transform roadside = Group("Roadside", root.transform);
            var extras = new MeshKit(701) { ShadeReach = 1f, Wear = 0.08f };
            Extras(extras);
            Mesh beside = SectorArt.Save(log, MESHES, "Menu_Roadside", extras, Matrix4x4.identity, false, true);
            int[] pieces = { 0, 7, 3, 2 };
            for (int i = 0; i < STRETCHES; i++)
            {
                Transform stretch = Group("Stretch " + i, roadside);
                stretch.localPosition = Vector3.forward * (i * STRETCH);
                for (int tile = 0; tile < 2; tile++)
                {
                    Transform ground = Show(stretch, "Road", look.groundMesh, look.groundMaterial, false).transform;
                    ground.localPosition = Vector3.forward * (tile * TILE + TILE * 0.5f);
                    ground.localScale = new Vector3(1f, 1f, TILE / 10f);
                    Show(stretch, "Lines", look.dividerMesh, look.dividerMaterial, false).transform.localPosition = new Vector3(0f, 0.03f, tile * TILE + TILE * 0.5f);
                }
                for (int piece = 0; piece < 4; piece++) Show(stretch, "Beside " + piece, look.roadside[pieces[piece] % look.roadside.Length].mesh, look.roadsideMaterial, i == 0 || piece < 2).transform.localPosition = Vector3.forward * (piece * PIECE + PIECE * 0.5f);
                Show(stretch, "Extras", beside, look.roadsideMaterial, i < 2);
            }

            // The camp at its end, clearer than its distance would let it be.
            Material camp = SectorArt.Scenery("MenuCamp", new Color(1.9f, 1.35f, 0.85f));
            camp.SetFloat("_GlowPaint", 1f);
            camp.SetFloat("_Fogged", 0.24f);
            var gates = new List<Mesh>();
            for (int rank = 1; rank <= 4; rank++) gates.Add(SectorArt.Save(log, MESHES, "Menu_Gate" + rank, CampArt.Front(rank), Matrix4x4.identity, false, true));
            MeshRenderer gate = Show(root.transform, "Gate", gates[0], camp, false);
            gate.transform.localPosition = Vector3.forward * GATE_AT;
            gate.transform.localScale = Vector3.one * GATE_SIZE;

            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.transform.SetParent(root.transform, false);
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.66f, 0.42f);
            sun.intensity = 1.5f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(24f, -52f, 0f); // Low, from behind the right shoulder.
            var volume = Group("Volume", root.transform).gameObject.AddComponent<Volume>();
            volume.sharedProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(PROFILE);

            var saved = new SerializedObject(root.GetComponent<MenuBackdrop>());
            void Set(string name, Object value) => saved.FindProperty(name).objectReferenceValue = value;
            Set("view", view);
            Set("shade", shade);
            Set("roadside", roadside);
            Set("gate", gate.GetComponent<MeshFilter>());
            Set("squad", Group("Squad", root.transform));
            Transform vehicle = Group("Vehicle", root.transform);
            vehicle.localPosition = new Vector3(0f, 0f, BACK_AT);
            Set("vehiclePlace", vehicle);
            var load = new MeshKit(702) { ShadeReach = 0.4f, Wear = 0.08f };
            Cargo(load);
            Set("cargo", Show(vehicle, "Cargo", SectorArt.Save(log, MESHES, "Menu_Cargo", load, Matrix4x4.identity, false, true), CombatArt.Load("CampInside"), false).transform);
            saved.FindProperty("stretchLength").floatValue = STRETCH;
            saved.FindProperty("speed").floatValue = 1.6f;
            saved.FindProperty("stepLength").floatValue = STEP;
            saved.FindProperty("ambient").colorValue = new Color(0.46f, 0.38f, 0.5f);
            saved.FindProperty("fog").colorValue = HAZE;
            saved.FindProperty("rim").colorValue = new Color(0.75f, 0.42f, 0.24f);
            saved.FindProperty("fogRange").vector2Value = new Vector2(30f, 138f);
            void List(string name, IReadOnlyList<Object> items)
            {
                SerializedProperty list = saved.FindProperty(name);
                list.arraySize = items.Count;
                for (int i = 0; i < items.Count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
            }
            List("gates", gates);
            List("walkerSkins", PeopleArt.SKINS.Select((skin, i) => (Object)Walker("MenuWalker_Skin" + i, skin)).ToList());
            Set("walker", Walker("MenuWalker", Color.white));
            SerializedProperty places = saved.FindProperty("places");
            Vector3[] spots = { new Vector3(-2.3f, 0f, 14.6f), new Vector3(2.15f, 0f, 15.6f), new Vector3(-2.05f, 0f, 19f) };
            places.arraySize = spots.Length;
            for (int i = 0; i < spots.Length; i++) places.GetArrayElementAtIndex(i).vector3Value = spots[i];

            SerializedProperty sways = saved.FindProperty("sways");
            sways.arraySize = 0;
            void Sways(Transform part, Vector3 move, float turn, float swell, float seconds, float phase)
            {
                SerializedProperty sway = sways.GetArrayElementAtIndex(sways.arraySize++);
                sway.FindPropertyRelative("part").objectReferenceValue = part;
                sway.FindPropertyRelative("move").vector3Value = move;
                sway.FindPropertyRelative("turn").vector3Value = new Vector3(0f, 0f, turn);
                sway.FindPropertyRelative("swell").floatValue = swell;
                sway.FindPropertyRelative("seconds").floatValue = seconds;
                sway.FindPropertyRelative("phase").floatValue = phase;
            }
            Sways(left, Vector3.zero, 13f, 0f, 17f, 0f);
            Sways(right, Vector3.zero, 15f, 0f, 23f, 0.3f);
            Sways(far.Find("HorizonGlow"), Vector3.zero, 0f, 0.035f, 7f, 0f);
            Sways(glow, Vector3.zero, 0f, 0.05f, 3.1f, 0.2f);
            Sways(beacon, Vector3.zero, 0f, 0.85f, 2.4f, 0f);
            Sways(mistFar, new Vector3(9f, 0f, 0f), 0f, 0.1f, 31f, 0f);
            Sways(mistMiddle, new Vector3(6f, 0.2f, 0f), 0f, 0.12f, 23f, 0.4f);
            Sways(mistNear, new Vector3(4f, 0.1f, 0f), 0f, 0.15f, 17f, 0.7f);
            saved.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
            PrefabUtility.UnloadPrefabContents(first);
        }
    }

    // Everything stands from the open back at 0 inward along +Z, on the floor. The lantern lights the rest.
    private static void Cargo(MeshKit kit)
    {
        Color wall = SceneryKit.PLANK * 0.55f;
        kit.At(Vector3.zero).Paint(wall).Panel(new Vector3(0f, 0.72f, 1.3f), Vector3.back, 1.7f, 1.4f).Paint(wall * 0.8f).Panel(new Vector3(0f, 0.03f, 0.75f), Vector3.up, 1.7f, 1.2f);
        for (int side = -1; side <= 1; side += 2) kit.Paint(wall * 0.9f).Panel(new Vector3(side * 0.84f, 0.72f, 0.75f), Vector3.left * side, 1.15f, 1.4f);
        void Box(float x, float y, float z, float size, float yaw, Color color) => kit.Paint(kit.Vary(color, 0.08f)).Brick(new Vector3(x, y + size * 0.5f, z), Vector3.one * size, 0.03f, new Vector3(0f, yaw, 0f)).Paint(color * 0.7f).Slab(new Vector3(x, y + size * 0.5f, z), new Vector3(size * 1.03f, size * 0.15f, size * 1.03f), new Vector3(0f, yaw, 0f));
        Box(-0.5f, 0.04f, 0.92f, 0.56f, 7f, SceneryKit.PLANK * 1.2f);
        Box(-0.46f, 0.6f, 0.96f, 0.42f, -12f, SceneryKit.PLANK);
        Box(0.1f, 0.04f, 1f, 0.46f, -8f, SceneryKit.TEAL * 1.3f);
        kit.Paint(new Color(0.5f, 0.26f, 0.16f)).Brick(new Vector3(0.58f, 0.2f, 0.85f), new Vector3(0.4f, 0.34f, 0.6f), 0.1f, new Vector3(0f, 14f, 0f), 0.85f, 0.85f);
        kit.LampLit(new Vector3(0.28f, 1.1f, 0.5f), 1.9f, 0.6f);
        kit.Paint(SceneryKit.DARK * 2f).Bone(new Vector3(0.28f, 1.42f, 0.6f), new Vector3(0.28f, 1.26f, 0.6f), 0.012f, 0.012f, 3).Slab(0.28f, 1.24f, 0.6f, 0.17f, 0.04f, 0.17f).Paint(new Color(1f, 0.62f, 0.3f), 1f).Slab(0.28f, 1.13f, 0.6f, 0.12f, 0.17f, 0.12f);
    }

    // Whoever walks here takes steps of their own, as the gardener does.
    private static Material Walker(string name, Color skin)
    {
        Material walker = CombatArt.Make(name, CombatArt.STYLIZED);
        walker.CopyPropertiesFromMaterial(CombatArt.Load("Squad"));
        walker.SetFloat("_Walk", 3f);
        walker.SetFloat("_StepLength", STEP);
        walker.SetFloat("_Swing", 0.46f);
        walker.SetFloat("_Bob", 0.035f);
        walker.SetColor("_SkinColor", skin);
        return walker;
    }

    // What the Outskirts do not have: rails with gaps, somebody's last car, and signs that count down the way home.
    private static void Extras(MeshKit kit)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            foreach (float from in side < 0 ? new[] { 4f, 58f } : new[] { 22f, 80f })
            {
                for (int i = 0; i < 6; i++)
                {
                    bool isBent = kit.Range(0f, 1f) < 0.18f;
                    kit.At(new Vector3(side * 5.35f, 0f, from + i * 3f), new Vector3(0f, isBent ? side * 9f : 0f, isBent ? side * 12f : 0f));
                    kit.Paint(SceneryKit.STEEL * 0.6f).Slab(0f, 0.36f, -1.4f, 0.12f, 0.72f, 0.12f);
                    kit.Paint(kit.Vary(SceneryKit.STEEL * 1.05f, 0.08f)).Slab(-side * 0.09f, 0.62f, 0f, 0.07f, 0.13f, 3.02f).Slab(-side * 0.06f, 0.48f, 0f, 0.07f, 0.13f, 3.02f);
                }
            }
        }
        kit.At(new Vector3(-6.7f, 0f, 41f), new Vector3(0f, 24f, 2f));
        SceneryKit.Car(kit, SectorArt.CARS[2], 1);
        kit.At(new Vector3(7.2f, 0f, 68f), new Vector3(0f, 171f, 0f));
        SceneryKit.Car(kit, SectorArt.CARS[0], 2);
        SectorArt.Board(kit, 1, 7f, 47f, "SANCTUARY", 5f, 1.25f, 2.1f, new Color(0.16f, 0.33f, 0.28f), SceneryKit.PAPER * 1.3f, 0.62f);
        SectorArt.Board(kit, -1, 6.9f, 88f, "KEEP GOING", 4.4f, 1.1f, 1.4f, SceneryKit.PLANK * 0.8f, SceneryKit.PAPER * 1.25f, 0.5f);
        kit.At(Vector3.zero);
        for (int i = 0; i < 26; i++) kit.Paint(kit.Vary(i % 3 == 0 ? SceneryKit.PAPER * 0.7f : SectorArt.CONCRETE * 0.7f, 0.15f)).Slab(new Vector3((i % 2 == 0 ? -1f : 1f) * kit.Range(3.9f, 5.2f), 0.06f, kit.Range(1f, 99f)), new Vector3(kit.Range(0.1f, 0.34f), kit.Range(0.04f, 0.14f), kit.Range(0.1f, 0.3f)), new Vector3(0f, kit.Range(0f, 180f), 0f));
    }
    #endregion

    // The title
    #region
    private static void Title()
    {
        const float WIDE = 880f;
        string path = FOLDER + "TitleLockup.prefab";
        Original("TitleLockup");
        ReadabilityArtGenerator.SaveSprite(FOLDER + "TitleWear", 1024, 256, Wear);
        var worn = AssetDatabase.LoadAssetAtPath<Material>(FOLDER + "Title_Worn.mat");
        if (worn == null)
        {
            AssetDatabase.CopyAsset(FOLDER + "Title_Mat.mat", FOLDER + "Title_Worn.mat");
            worn = AssetDatabase.LoadAssetAtPath<Material>(FOLDER + "Title_Worn.mat");
        }
        worn.SetTexture("_FaceTex", AssetDatabase.LoadAssetAtPath<Texture2D>(FOLDER + "TitleWear.png"));
        // The results paint their title with it too, and have to find it while the game runs.
        const string PAINT = "Assets/Resources/UI/TitlePaint.mat";
        var paint = AssetDatabase.LoadAssetAtPath<Material>(PAINT);
        if (paint == null)
        {
            AssetDatabase.CopyAsset(FOLDER + "Title_Worn.mat", PAINT);
            paint = AssetDatabase.LoadAssetAtPath<Material>(PAINT);
        }
        paint.CopyPropertiesFromMaterial(worn);
        EditorUtility.SetDirty(paint);

        GameObject root = PrefabUtility.LoadPrefabContents(FOLDER + "TitleLockup_First.prefab");
        try
        {
            var whole = (RectTransform)root.transform;
            whole.anchorMin = whole.anchorMax = new Vector2(0.5f, 1f);
            whole.pivot = new Vector2(0.5f, 1f);
            whole.anchoredPosition = new Vector2(0f, -84f);
            whole.sizeDelta = new Vector2(WIDE, HEIGHT);
            RectTransform Row(string name, float top, float high)
            {
                var row = (RectTransform)root.transform.Find(name);
                row.anchorMin = row.anchorMax = row.pivot = new Vector2(0.5f, 1f);
                row.anchoredPosition = new Vector2(0f, -top);
                row.sizeDelta = new Vector2(WIDE, high);
                return row;
            }
            RectTransform the = Row("The", 0f, 66f), name = Row("Last", 72f, 200f), tagline = Row("Tagline", 284f, 54f);
            foreach (Transform line in the.Cast<Transform>().Where(child => child.name == "Line").ToArray()) Object.DestroyImmediate(line.gameObject);

            var words = name.GetComponentInChildren<TextMeshProUGUI>();
            words.text = "LAST MILE";
            words.fontSharedMaterial = worn;
            words.characterSpacing = 1f;
            words.horizontalMapping = TextureMappingOptions.Line;
            words.verticalMapping = TextureMappingOptions.Line;
            words.fontSize *= WIDE / words.GetPreferredValues("LAST MILE", 9999f, 9999f).x;

            // THE begins where LAST begins.
            Object.DestroyImmediate(root.transform.Find("Mile").gameObject);
            var article = the.GetComponentInChildren<TextMeshProUGUI>();
            article.alignment = TextAlignmentOptions.Left;
            article.fontSharedMaterial = worn; // The same paint, and the same weather.
            article.horizontalMapping = TextureMappingOptions.Line;
            article.verticalMapping = TextureMappingOptions.Line;
            article.margin = Vector4.zero;
            // From where the L really begins, not from where its box does.
            float Begins(TextMeshProUGUI label)
            {
                label.ForceMeshUpdate(true, true);
                return whole.InverseTransformPoint(label.transform.TransformPoint(label.textInfo.characterInfo[0].bottomLeft)).x;
            }
            article.margin = new Vector4(Begins(words) - Begins(article), 0f, 0f, 0f);

            var motto = tagline.GetComponentInChildren<TextMeshProUGUI>();
            motto.color = new Color(1f, 0.87f, 0.7f, 1f);
            motto.fontSize = 46f;
            // As wide as the name.
            motto.characterSpacing = 0f;
            float plain = motto.GetPreferredValues(motto.text, 9999f, 9999f).x;
            motto.characterSpacing = (WIDE - 24f - plain) / (motto.text.Length - 1) / motto.fontSize * 100f;
            // The part that is gone leaves the intro too.
            var intro = new SerializedObject(root.GetComponent<TitleIntro>());
            SerializedProperty parts = intro.FindProperty("parts");
            for (int i = parts.arraySize - 1; i >= 0; i--) if (parts.GetArrayElementAtIndex(i).FindPropertyRelative("group").objectReferenceValue == null) parts.DeleteArrayElementAtIndex(i);
            intro.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    /// <summary>How tall the whole title is.</summary>
    public const float HEIGHT = 338f;

    // Paint that weathered: scratches, chips along the lower edge, and grain.
    private static Color Wear(float x, float y)
    {
        float grain = Mathf.PerlinNoise(x * 210f, y * 52f), blot = Mathf.PerlinNoise(x * 34f + 7f, y * 9f + 3f), scratch = Mathf.PerlinNoise(x * 16f + y * 9f, y * 130f + x * 40f);
        float worn = 1f - 0.1f * grain;
        if (blot * 0.62f + grain * 0.38f > 0.66f + y * 0.1f) worn *= 0.5f;
        if (scratch > 0.8f) worn *= 0.62f;
        return new Color(worn, worn * 0.985f, worn * 0.96f, 1f);
    }
    #endregion
}
