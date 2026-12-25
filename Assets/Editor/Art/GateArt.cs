using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// The gates: arches with emitter pods, the armored Vault and what flies off them. Only what hangs under the visual ever
/// changes, so combat never notices. Unlike figures they are built as they stand, facing the squad toward negative Z.
/// </summary>
public static partial class GateArt
{
    private const string PREFABS = "Assets/Prefabs/", MESHES = "Assets/Prefabs/Gates/", WRECK = PREFABS + "VaultWreck.prefab", PALETTE = "Assets/Resources/FlashPalette.asset";
    private const string GATE = "Gate", LIGHT = "Vault_Light";

    // As far from each other as they get, and from the road, the blood and the warnings.
    public static readonly Color ORANGE = new Color(1f, 0.5f, 0.04f), GOLD = new Color(0.97f, 0.58f, 0.09f), LEAF = new Color(0.27f, 0.58f, 0.2f), COBALT = new Color(0.13f, 0.34f, 0.74f), CYAN = new Color(0.04f, 0.66f, 0.76f), VIOLET = new Color(0.44f, 0.24f, 0.9f);
    private static readonly Color BLACK = new Color(0.055f, 0.055f, 0.065f), GUNMETAL = new Color(0.25f, 0.29f, 0.34f), DARK = new Color(0.13f, 0.145f, 0.17f), STEEL = new Color(0.52f, 0.55f, 0.59f);
    private static readonly Color CONCRETE = new Color(0.5f, 0.49f, 0.46f), DOOR = new Color(0.86f, 0.6f, 0.17f), RUST = new Color(0.36f, 0.21f, 0.14f);

    [MenuItem("The Last Mile/Art/Generate Gates")]
    private static void Menu() => Debug.Log(Generate());

    public static string Generate()
    {
        var log = new StringBuilder();
        System.IO.Directory.CreateDirectory(MESHES);
        AssetDatabase.Refresh();
        Material gate = CombatArt.Make(GATE, CombatArt.STYLIZED);
        gate.SetColor("_GlowColor", new Color(1.6f, 1.6f, 1.6f));
        gate.SetFloat("_GlowPaint", 1f);
        gate.SetFloat("_Gradient", 0.12f);

        Debris(log, gate);
        Vault(log, gate);
        Barricades(log, gate);
        Arch(log, gate, "Gate_Overdrive", ORANGE, AmmoBelt);
        Sprite pierce = ReadabilityArtGenerator.SavePierceIcon();
        Edit("Gate_Overdrive", root => Find(root.transform, "Icon").GetComponent<SpriteRenderer>().sprite = pierce);
        Arch(log, gate, "Gate_Shield", CYAN, Dome);
        Arch(log, gate, "Gate_CooldownReset", VIOLET, BrokenRing);
        Shutter(log, gate);
        Props(log, gate);
        foreach ((string prefab, Color color) in new[] { ("Gate_AddSurvivors", LEAF), ("Gate_AddDamage", COBALT), ("Gate_ScrapVault", GOLD), ("Gate_Shield", CYAN), ("Gate_Overdrive", ORANGE), ("Gate_CooldownReset", VIOLET) })
        {
            Edit(prefab, root =>
            {
                var saved = new SerializedObject(root.GetComponent<Gate>());
                saved.FindProperty("effectColor").colorValue = color;
                saved.ApplyModifiedPropertiesWithoutUndo();
            });
        }
        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    // Shared
    #region
    private static MeshKit Kit(int seed) => new MeshKit(seed) { Wear = 0.07f, ShadeReach = 0.5f };

    private static Mesh Save(StringBuilder log, string name, MeshKit kit, Vector3 pivot = default, bool hasGround = false) => SectorArt.Save(log, MESHES, name, kit, Matrix4x4.Translate(-pivot), hasGround, true);

    private static void Edit(string prefab, Action<GameObject> change)
    {
        string path = PREFABS + prefab + ".prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            change(root);
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    // Finds the part or adds it, so building again changes nothing.
    private static Transform Part(Transform parent, string name, Mesh mesh, Material material, Vector3 at = default, bool hasShadow = true)
    {
        Transform part = parent.Find(name);
        if (part == null)
        {
            part = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer)) { layer = parent.gameObject.layer }.transform;
            part.SetParent(parent, false);
        }
        part.localPosition = at;
        part.GetComponent<MeshFilter>().sharedMesh = mesh;
        var view = part.GetComponent<MeshRenderer>();
        view.sharedMaterials = new[] { material };
        view.shadowCastingMode = hasShadow ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
        return part;
    }

    private static void Flashing(GameObject root, params Renderer[] parts)
    {
        var saved = new SerializedObject(root.GetComponent<HitFlash>());
        saved.FindProperty("targetRenderer").objectReferenceValue = parts[0];
        SerializedProperty extras = saved.FindProperty("extraRenderers");
        extras.arraySize = parts.Length - 1;
        for (int i = 1; i < parts.Length; i++) extras.GetArrayElementAtIndex(i - 1).objectReferenceValue = parts[i];
        saved.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void AlsoLocked(GameObject root, params Renderer[] parts)
    {
        var saved = new SerializedObject(root.GetComponent<Gate>());
        SerializedProperty list = saved.FindProperty("alsoLocked");
        list.arraySize = parts.Length;
        for (int i = 0; i < parts.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = parts[i];
        saved.ApplyModifiedPropertiesWithoutUndo();
    }

    // Where the paint has come off a face toward the squad: a few ragged, flat flakes.
    private static void Chips(MeshKit kit, Color under, Vector3 middle, float wide, float high, int count)
    {
        for (int i = 0; i < count; i++)
        {
            // Mostly along the edges, where things rub.
            float x = kit.Range(-0.5f, 0.5f) * wide, y = (i % 2 == 0 ? -1f : 1f) * kit.Range(0.3f, 0.48f) * high, half = kit.Range(0.05f, 0.13f), tall = kit.Range(0.02f, 0.045f);
            kit.Paint(kit.Vary(under, 0.12f)).Patch(Vector3.back, middle + new Vector3(x - half, y, 0f), middle + new Vector3(x - half * 0.4f, y + tall, 0f), middle + new Vector3(x + half * 0.7f, y + tall * 0.7f, 0f), middle + new Vector3(x + half, y - tall * 0.4f, 0f), middle + new Vector3(x, y - tall, 0f));
        }
    }

    // A hexagonal bolt head on a face that looks at the squad.
    private static void Bolt(MeshKit kit, float x, float y, float z, float radius, Color color)
    {
        kit.Paint(color).Lathe(new Vector3(x, y, z), new Vector3(-90f, 0f, 0f), Vector3.one, 6, false, new Vector2(radius, 0f), new Vector2(radius, radius * 0.6f), new Vector2(radius * 0.7f, radius * 0.85f));
    }

    #endregion

    // Arches
    #region
    private const float POST = 1.95f, BEAM = 3f, ICON = 4.05f;

    // A calm steel frame that everyone runs through. Color only where it says which one it is, and one decoration of its own.
    private static void Arch(StringBuilder log, Material material, string prefab, Color color, Action<MeshKit, Color> decoration)
    {
        MeshKit kit = Kit(700 + prefab.Length);
        Color steel = GUNMETAL * 0.85f;
        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * POST;
            kit.Paint(CONCRETE).Box(new Vector3(x, 0.15f, 0f), new Vector3(0.68f, 0.32f, 0.72f), 0.06f, default, 0.84f, 0.84f);
            kit.Paint(DARK).Box(new Vector3(x, 0.33f, 0f), new Vector3(0.5f, 0.06f, 0.52f), 0.015f);
            for (int corner = 0; corner < 4; corner++) kit.Paint(STEEL).Lathe(new Vector3(x + (corner % 2 * 2 - 1) * 0.19f, 0.35f, (corner / 2 * 2 - 1) * 0.2f), default, Vector3.one, 6, false, new Vector2(0.045f, 0f), new Vector2(0.045f, 0.05f), new Vector2(0.03f, 0.06f));

            // A real steel column: two flanges, a web set back between them, and ribs that stiffen it.
            for (int flange = -1; flange <= 1; flange += 2) kit.Paint(steel * 1.15f).Box(new Vector3(x + flange * 0.15f, 1.62f, 0f), new Vector3(0.07f, 2.56f, 0.32f), 0.02f);
            kit.Paint(steel * 0.7f).Slab(x, 1.62f, 0.02f, 0.24f, 2.56f, 0.07f);
            for (int rib = 0; rib < 5; rib++) kit.Paint(steel).Box(new Vector3(x, 0.62f + rib * 0.52f, -0.02f), new Vector3(0.24f, 0.05f, 0.24f), 0.012f);

            // The painted sleeve, bolted on and worn at its edges.
            kit.Paint(color).Box(new Vector3(x, 2.05f, 0f), new Vector3(0.42f, 0.56f, 0.38f), 0.04f);
            for (int end = -1; end <= 1; end += 2)
            {
                kit.Paint(STEEL * 0.8f).Box(new Vector3(x, 2.05f + end * 0.29f, 0f), new Vector3(0.45f, 0.06f, 0.41f), 0.015f);
                Bolt(kit, x + end * 0.13f, 2.05f, -0.19f, 0.04f, STEEL);
            }
            Chips(kit, STEEL * 0.8f, new Vector3(x, 2.05f, -0.193f), 0.28f, 0.5f, 5);

            // Braced from behind, away from the squad.
            kit.Paint(steel * 0.9f).Bone(new Vector3(x, 0.1f, 1f), new Vector3(x, 1.9f, 0.12f), 0.065f, 0.055f, 4);
            kit.Paint(CONCRETE * 0.9f).Box(new Vector3(x, 0.08f, 1f), new Vector3(0.36f, 0.18f, 0.36f), 0.04f);

            // A gusset plate in the corner carries the beam.
            float inner = x - side * 0.17f;
            Vector3[] Corner(float z) => new[] { new Vector3(inner, 2.34f, z), new Vector3(inner - side * 0.5f, 2.8f, z), new Vector3(inner, 2.8f, z) };
            kit.Paint(steel).Loft(false, Corner(-0.05f), Corner(0.05f));
            Bolt(kit, inner - side * 0.09f, 2.68f, -0.05f, 0.035f, STEEL);
            Bolt(kit, inner - side * 0.27f, 2.72f, -0.05f, 0.035f, STEEL);
            // The end plate where column and beam meet.
            kit.Paint(steel * 1.2f).Box(new Vector3(x, 2.97f, 0f), new Vector3(0.46f, 0.46f, 0.4f), 0.04f);
            for (int corner = 0; corner < 4; corner++) Bolt(kit, x + (corner % 2 * 2 - 1) * 0.14f, 2.97f + (corner / 2 * 2 - 1) * 0.14f, -0.2f, 0.04f, STEEL);
        }

        // An open truss.
        const float LOW = 2.83f, HIGH = 3.1f, REACH = 1.75f;
        const int BAYS = 12;
        kit.Paint(steel * 1.2f).Box(new Vector3(0f, HIGH, 0f), new Vector3(REACH * 2f, 0.09f, 0.34f), 0.02f).Box(new Vector3(0f, LOW, 0f), new Vector3(REACH * 2f, 0.09f, 0.34f), 0.02f);
        for (int i = 0; i < BAYS; i++)
        {
            float from = -REACH + i * REACH * 2f / BAYS, to = from + REACH * 2f / BAYS;
            foreach (float z in new[] { -0.11f, 0.11f }) kit.Paint(steel * (z < 0f ? 1f : 0.75f)).Bone(new Vector3(from, i % 2 == 0 ? LOW : HIGH, z), new Vector3(to, i % 2 == 0 ? HIGH : LOW, z), 0.035f, 0.035f, 4);
        }
        // The light that falls on whoever runs under it, in its housing.
        kit.Paint(DARK).Box(new Vector3(0f, LOW - 0.07f, 0f), new Vector3(2.9f, 0.08f, 0.26f), 0.02f);
        kit.Paint(Color.Lerp(color, Color.white, 0.15f), 0.6f).Box(new Vector3(0f, LOW - 0.12f, -0.03f), new Vector3(2.7f, 0.06f, 0.18f), 0.02f);
        // Brackets that hold the sign.
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(steel * 1.1f).Box(new Vector3(side * 0.7f, 3.5f, 0.17f), new Vector3(0.12f, 0.9f, 0.1f), 0.02f);
            kit.Paint(steel).Bone(new Vector3(side * 1.5f, HIGH, 0.1f), new Vector3(side * 0.9f, 3.75f, 0.12f), 0.045f, 0.045f, 4);
        }
        Recess(kit, color, 1.9f, 1.82f);
        decoration(kit, color);
        Mesh frame = Save(log, prefab + "_Frame", kit, default, true);
        Mesh arrows = Save(log, prefab + "_Chevrons", Chevrons(color));

        Edit(prefab, root =>
        {
            Transform arch = root.transform.Find("Arch");
            for (int i = arch.childCount - 1; i >= 0; i--) if (arch.GetChild(i).name == "Beam") UnityEngine.Object.DestroyImmediate(arch.GetChild(i).gameObject);
            Transform part = Part(arch, "Frame", frame, material);
            Flashing(root, part.GetComponent<Renderer>());

            Transform chevrons = Find(root.transform, "Chevrons");
            chevrons.GetComponent<MeshFilter>().sharedMesh = arrows;
            var view = chevrons.GetComponent<MeshRenderer>();
            view.sharedMaterials = new[] { material };
            view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            Transform icon = Find(root.transform, "Icon");
            icon.SetLocalPositionAndRotation(new Vector3(0f, ICON, -0.24f), Quaternion.identity);
            icon.localScale = Vector3.one * 1.75f;
        });
    }

    private static Transform Find(Transform root, string name)
    {
        foreach (Transform child in root.GetComponentsInChildren<Transform>(true)) if (child.name == name) return child;
        throw new InvalidOperationException($"{root.name} has no {name}.");
    }

    // A dark box behind the icon, so white reads against pale fog and bright paint alike.
    private static void Recess(MeshKit kit, Color color, float wide, float high)
    {
        const float RIM = 0.13f;
        kit.Paint(BLACK).Box(new Vector3(0f, ICON, 0.02f), new Vector3(wide, high, 0.2f), 0.03f);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(color).Box(new Vector3(side * (wide - RIM) * 0.5f, ICON, -0.06f), new Vector3(RIM, high, 0.32f), 0.03f);
            kit.Paint(color).Box(new Vector3(0f, ICON + side * (high - RIM) * 0.5f, -0.06f), new Vector3(wide, RIM, 0.32f), 0.03f);
            Chips(kit, STEEL * 0.8f, new Vector3(0f, ICON + side * (high - RIM) * 0.5f, -0.223f), wide * 0.9f, RIM, 4);
            for (int end = -1; end <= 1; end += 2) Bolt(kit, end * (wide - RIM) * 0.5f, ICON + side * (high - RIM) * 0.5f, -0.22f, 0.042f, STEEL);
        }
    }

    // One belt along the beam, fed from the box it came in, for a gate that makes every gun fire faster.
    private static void AmmoBelt(MeshKit kit, Color color)
    {
        const int ROUNDS = 23;
        const float BOX = 1.72f;
        kit.Paint(OLIVE * 0.9f).Box(new Vector3(BOX, 2.96f, -0.36f), new Vector3(0.5f, 0.44f, 0.32f), 0.03f);
        for (int side = -1; side <= 1; side += 2) kit.Paint(OLIVE * 0.65f).Box(new Vector3(BOX + side * 0.15f, 2.96f, -0.36f), new Vector3(0.05f, 0.46f, 0.35f), 0.01f);
        kit.Paint(OLIVE).Box(new Vector3(BOX + 0.03f, 3.28f, -0.22f), new Vector3(0.52f, 0.06f, 0.34f), 0.015f, new Vector3(-62f, 0f, 0f));
        kit.Paint(color).Slab(BOX, 2.94f, -0.53f, 0.18f, 0.13f, 0.02f);
        for (int i = 0; i < ROUNDS; i++)
        {
            float across = i / (ROUNDS - 1f) * 2f - 1f;
            var at = new Vector3(across * 1.56f - 0.03f, BEAM + 0.2f - 0.42f * (1f - across * across), Mathf.Lerp(-0.27f, -0.36f, Mathf.InverseLerp(0.8f, 1f, across)));
            float roll = across * 26f;
            kit.At(at, new Vector3(0f, 0f, roll));
            Shell(kit, new Vector3(0f, -0.2f, 0f), default, 0.62f, 5);
            kit.Paint(BLACK * 1.8f).Slab(0f, -0.08f, -0.01f, 0.16f, 0.07f, 0.17f);
        }
        kit.At(Vector3.zero);
    }

    // Plated like a row of riot shields, over the heads of whoever runs through, for the gate that shields them.
    private static void Dome(MeshKit kit, Color color)
    {
        const int SIDES = 12, ROWS = 3;
        const float FLOOR = 3.1f, DEEP = 1.02f, STEP = 27f;
        Vector3 On(float side, float climb, float size)
        {
            float turn = side * 2f * Mathf.PI / SIDES, up = climb * Mathf.Deg2Rad;
            return new Vector3(Mathf.Cos(turn) * Mathf.Cos(up) * 1.95f * size, FLOOR + Mathf.Sin(up) * 2.15f * size, DEEP + Mathf.Sin(turn) * Mathf.Cos(up) * 0.85f * size);
        }

        var profile = new Vector2[ROWS + 1];
        for (int row = 0; row <= ROWS; row++) profile[row] = new Vector2(Mathf.Cos(row * STEP * Mathf.Deg2Rad), Mathf.Sin(row * STEP * Mathf.Deg2Rad)) * 0.97f;
        kit.Paint(DARK).Lathe(new Vector3(0f, FLOOR, DEEP), default, new Vector3(1.95f, 2.15f, 0.85f), SIDES, false, profile);
        for (int row = 0; row < ROWS; row++)
        for (int i = 0; i < SIDES; i++)
        {
            float from = i + 0.55f, to = i + 1.45f, low = row * STEP + 1.5f, high = (row + 1) * STEP - 1.5f;
            Vector3 a = On(from, low, 1f), b = On(to, low, 1f), c = On(to, high, 1f), d = On(from, high, 1f);
            kit.Paint(kit.Vary(color, 0.07f)).Patch((a + c) * 0.5f - new Vector3(0f, FLOOR, DEEP), a, b, c, d);
        }
        // The rim, and the two posts it stands on.
        for (int i = 0; i < SIDES; i++) kit.Paint(STEEL * 0.8f).Bone(On(i + 0.5f, 0f, 1.01f), On(i + 1.5f, 0f, 1.01f), 0.055f, 0.055f, 4);
        for (int side = -1; side <= 1; side += 2) kit.Paint(GUNMETAL * 0.85f).Bone(new Vector3(side * 1.92f, 0.1f, DEEP), new Vector3(side * 1.92f, FLOOR, DEEP), 0.06f, 0.06f, 4);
    }

    // Goes around the sign and starts over, for the gate that readies the skill again.
    private static void BrokenRing(MeshKit kit, Color color)
    {
        const float RADIUS = 1.45f, FROM = 62f, TO = 214f, Z = 0.24f;
        const int PARTS = 9;
        Vector3 On(float angle, float radius) => new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad) * radius, ICON + Mathf.Sin(angle * Mathf.Deg2Rad) * radius, Z);
        void Piece(float angle, float step, Color paint) => kit.Paint(paint).Box(On(angle, RADIUS), new Vector3(2f * (RADIUS + 0.12f) * Mathf.Tan(step * 0.5f * Mathf.Deg2Rad), 0.24f, 0.2f), 0.025f, new Vector3(0f, 0f, angle + 90f));
        void Clamp(float angle)
        {
            kit.Paint(STEEL).Box(On(angle, RADIUS), new Vector3(0.12f, 0.32f, 0.28f), 0.02f, new Vector3(0f, 0f, angle + 90f));
        }
        void Head(float angle, float way)
        {
            // The tip points along the ring.
            Vector3 tip = On(angle + way * 21f, RADIUS), outside = On(angle, RADIUS + 0.31f), inside = On(angle, RADIUS - 0.31f), deep = Vector3.forward * 0.12f;
            kit.Paint(color).Loft(false, new[] { tip + deep, outside + deep, inside + deep }, new[] { tip - deep, outside - deep, inside - deep });
        }

        float step = (TO - FROM) / PARTS;
        for (int i = 0; i < PARTS; i++) Piece(FROM + (i + 0.5f) * step, step, kit.Vary(color, 0.06f));
        for (int i = 1; i < 4; i++) Clamp(FROM + i * (TO - FROM) / 4f);
        Head(FROM, -1f);
        // The rest of it, on the other side of the break.
        for (int i = 0; i < 3; i++) Piece(-28f + i * step, step, kit.Vary(color, 0.06f));
        Clamp(-20f);
    }

    // Three arrows on the road, as before, with a dark edge that holds on pale ground and beside yellow lines.
    private static MeshKit Chevrons(Color color)
    {
        const float WIDTH = 1.25f, RISE = 0.85f, THICK = 0.6f, EDGE = 0.13f;
        MeshKit kit = Kit(760);
        for (int i = 0; i < 3; i++)
        {
            float z = -5.6f + i * 1.7f;
            void Arrow(float grow, float y, Color paint)
            {
                float wide = WIDTH + grow;
                for (int side = -1; side <= 1; side += 2) kit.Paint(paint).Patch(Vector3.up, new Vector3(side * wide, y, z - grow * 0.6f), new Vector3(side * wide, y, z + THICK + grow), new Vector3(0f, y, z + RISE + THICK + grow), new Vector3(0f, y, z + RISE - grow));
            }
            Arrow(EDGE, 0f, BLACK);
            Arrow(0f, 0.012f, color);
        }
        return kit;
    }
    #endregion

    // Hangs from its top edge, so growing downward unrolls it. 4 wide and 3 high.
    private static void Shutter(StringBuilder log, Material material)
    {
        const float WIDE = 4f, HIGH = 3f;
        const int SLATS = 9;
        MeshKit kit = Kit(750);
        for (int i = 0; i < SLATS; i++) kit.Paint(kit.Vary(STEEL * 0.85f, 0.05f)).Box(new Vector3(0f, -(i + 0.5f) * HIGH / SLATS, i % 2 * 0.05f), new Vector3(WIDE, HIGH / SLATS, 0.12f), 0.035f);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(DARK).Box(new Vector3(side * (WIDE * 0.5f - 0.1f), -HIGH * 0.5f, -0.05f), new Vector3(0.24f, HIGH, 0.18f), 0.03f);
            kit.Paint(DARK).Box(new Vector3(0f, -HIGH * 0.5f + side * (HIGH * 0.5f - 0.12f), -0.06f), new Vector3(WIDE, 0.24f, 0.18f), 0.03f);
            Bolt(kit, side * 1.75f, -0.26f, -0.15f, 0.12f, STEEL);
            Bolt(kit, side * 1.75f, 0.26f - HIGH, -0.15f, 0.12f, STEEL);
        }
        // What the lock hangs on.
        kit.Paint(DARK).Box(new Vector3(0f, -HIGH * 0.5f, -0.08f), new Vector3(WIDE, 0.28f, 0.12f), 0.03f).Box(new Vector3(0f, -HIGH * 0.5f, -0.12f), new Vector3(1.5f, 1.5f, 0.12f), 0.05f);
        Mesh mesh = Save(log, "Gate_Shutter", kit);
        foreach (string prefab in new[] { "Gate_AddSurvivors", "Gate_AddDamage", "Gate_ScrapVault", "Gate_Shield", "Gate_Overdrive", "Gate_CooldownReset" })
        {
            Edit(prefab, root =>
            {
                Transform shutter = root.transform.Find("Shutter");
                shutter.GetComponent<MeshFilter>().sharedMesh = mesh;
                // In front of whatever hangs or stands there.
                Vector3 at = shutter.localPosition;
                at.z = prefab == "Gate_AddDamage" ? -1.02f : prefab == "Gate_AddSurvivors" ? -0.82f : prefab == "Gate_ScrapVault" ? -0.95f : -0.5f;
                shutter.localPosition = at;
                shutter.GetComponent<MeshRenderer>().sharedMaterials = new[] { material };
            });
        }
    }

    // Vault
    #region
    private const float WALL = 2.07f, FRONT = -0.36f, BACK = 1.3f, MIDDLE = 0.47f, HINGE = 1.94f, DOOR_FRONT = -0.4f;

    // Lit from below by whatever is in there: bright at the floor, dark steel at the top.
    private static void Glow(MeshKit kit, float x, float z, Vector3 normal, float wide)
    {
        const int ROWS = 4;
        const float LOW = 0.27f, HIGH = 2.78f, STEP = (HIGH - LOW) / ROWS;
        for (int i = 0; i < ROWS; i++)
        {
            float share = i / (ROWS - 1f);
            kit.Paint(Color.Lerp(GOLD, new Color(0.3f, 0.17f, 0.08f), share), Mathf.Lerp(0.5f, 0.05f, share)).Panel(new Vector3(x, LOW + STEP * (i + 0.5f), z), normal, wide, STEP);
        }
    }

    // What everyone shoots at it for.
    private static void Loot(MeshKit kit)
    {
        kit.Paint(DARK * 1.3f).Box(new Vector3(-1.15f, 0.62f, 0.85f), new Vector3(1.1f, 0.7f, 0.6f), 0.04f).Box(new Vector3(1.2f, 0.5f, 0.9f), new Vector3(1f, 0.46f, 0.55f), 0.04f, new Vector3(0f, -8f, 0f));
        kit.Paint(BRASS).Slab(-1.15f, 0.66f, 0.54f, 0.5f, 0.2f, 0.03f);
        for (int i = 0; i < 22; i++)
        {
            float across = kit.Range(-1f, 1f), heap = 1f - Mathf.Abs(across);
            float y = i < 4 ? 1.05f : 0.36f + heap * kit.Range(0.2f, 0.85f);
            kit.At(new Vector3(i < 4 ? -1.5f + i * 0.24f : across * 1.3f, y, i < 4 ? 0.85f : kit.Range(0.25f, 0.8f)), new Vector3(kit.Range(-100f, -40f), kit.Range(-40f, 40f), kit.Range(-30f, 30f)));
            if (i % 3 == 0) Gear(kit, 1.5f);
            else Ring(kit, i % 3 == 1 ? BRASS : STEEL * 1.1f, 0.24f, 0.11f, 0.13f, 6);
        }
        kit.At(Vector3.zero);
    }

    private static void Gear(MeshKit kit, float size, Color? metal = null)
    {
        Color color = (metal ?? STEEL) * 1.1f;
        Ring(kit, color, 0.19f * size, 0.08f * size, 0.09f * size, 8);
        for (int i = 0; i < 8; i++) kit.Paint(color).Slab(Quaternion.Euler(0f, i * 45f, 0f) * new Vector3(0f, 0f, 0.21f * size), new Vector3(0.08f, 0.08f, 0.1f) * size, new Vector3(0f, i * 45f, 0f));
    }

    private static void VaultFloor(MeshKit kit)
    {
        kit.Paint(DARK).Box(new Vector3(0f, 0.17f, MIDDLE), new Vector3(4.2f, 0.18f, 1.75f), 0.03f);
        for (int side = -1; side <= 1; side += 2) kit.Paint(BLACK).Slab(side * 1.35f, 0.05f, MIDDLE, 0.4f, 0.1f, 1.8f);
        kit.Paint(GOLD * 0.9f, 0.45f).Panel(new Vector3(0f, 0.275f, MIDDLE), Vector3.up, 3.8f, 1.5f);
    }

    private static void VaultWall(MeshKit kit, int side)
    {
        kit.Paint(GUNMETAL * 0.9f).Box(new Vector3(side * WALL, 1.5f, MIDDLE), new Vector3(0.14f, 2.7f, 1.7f), 0.03f);
        for (int i = 0; i < 4; i++) kit.Paint(GUNMETAL * 1.12f).Brick(new Vector3(side * (WALL + 0.09f), 1.5f, 0.02f + i * 0.36f), new Vector3(0.1f, 2.5f, 0.16f), 0.03f);
        kit.Paint(DARK).Box(new Vector3(side * (WALL + 0.03f), 1.5f, FRONT), new Vector3(0.3f, 3f, 0.26f), 0.05f);
        for (int i = 0; i < 6; i++) Bolt(kit, side * (WALL + 0.03f), 0.35f + i * 0.46f, FRONT - 0.13f, 0.05f, STEEL);
        Glow(kit, side * (WALL - 0.08f), MIDDLE, Vector3.left * side, 1.5f);
    }

    private static void VaultBack(MeshKit kit)
    {
        kit.Paint(GUNMETAL * 0.85f).Box(new Vector3(0f, 1.5f, BACK), new Vector3(4.05f, 2.7f, 0.12f), 0.03f);
        Glow(kit, 0f, BACK - 0.07f, Vector3.back, 3.95f);
    }

    // An open rim, so the camera looks down on what is in there.
    private static void VaultRoof(MeshKit kit)
    {
        for (int end = 0; end < 2; end++) kit.Paint(end == 0 ? STEEL * 0.8f : GUNMETAL).Box(new Vector3(0f, 2.9f, end == 0 ? FRONT - 0.02f : BACK), new Vector3(4.4f, 0.28f, 0.28f), 0.05f);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(GUNMETAL).Box(new Vector3(side * WALL, 2.9f, MIDDLE), new Vector3(0.26f, 0.26f, 1.6f), 0.05f);
            for (int end = 0; end < 2; end++) kit.Paint(STEEL * 0.8f).Box(new Vector3(side * WALL, 3.02f, end == 0 ? FRONT : BACK), new Vector3(0.34f, 0.2f, 0.34f), 0.05f);
        }
        for (int i = 0; i < 7; i++) Bolt(kit, (i - 3) * 0.56f, 2.9f, FRONT - 0.16f, 0.05f, STEEL * 1.2f);
        kit.Paint(DARK * 0.7f).Panel(new Vector3(0f, 2.8f, MIDDLE), Vector3.up, 3.95f, 1.5f);
    }

    // More than fits. This is what makes a new player shoot at it.
    private static void Heap(MeshKit kit)
    {
        kit.Paint(BRASS * 0.5f).Loft(false, HeapRing(2.8f, 1.85f, 0.7f), HeapRing(3.05f, 1.4f, 0.5f), HeapRing(3.22f, 0.6f, 0.2f));
        for (int i = 0; i < 40; i++)
        {
            // Evenly spread, so no bare patch is left.
            float across = (i * 0.618f % 1f * 2f - 1f) * 0.96f, deep = (i + 0.5f) / 40f * 2f - 1f;
            float high = Mathf.Max(0f, 1f - 0.75f * Mathf.Abs(across) - 0.3f * deep * deep);
            kit.At(new Vector3(across * 1.65f, 2.92f + 0.4f * high, MIDDLE + deep * 0.52f), new Vector3(kit.Range(-65f, 25f), kit.Range(-180f, 180f), kit.Range(-30f, 30f)));
            if (i % 4 == 0) Gear(kit, kit.Range(1.3f, 1.8f), i % 8 == 0 ? BRASS * 0.95f : STEEL);
            else if (i % 8 == 2) kit.Paint(STEEL * 1.2f).Lathe(Vector3.zero, new Vector3(70f, 0f, 0f), Vector3.one * 1.6f, 6, false, new Vector2(0.05f, -0.2f), new Vector2(0.055f, 0.06f), new Vector2(0.12f, 0.06f), new Vector2(0.12f, 0.15f));
            else Ring(kit, BRASS, 0.24f, 0.11f, 0.13f, 6);
        }
        kit.At(Vector3.zero);
    }

    private static Vector3[] HeapRing(float y, float wide, float deep)
    {
        var ring = new Vector3[10];
        for (int i = 0; i < ring.Length; i++) ring[i] = new Vector3(Mathf.Cos(i * 0.2f * Mathf.PI) * wide, y, MIDDLE + Mathf.Sin(i * 0.2f * Mathf.PI) * deep);
        return ring;
    }
    // Closed, with its hinge at the wall.
    private static MeshKit VaultDoor(int side)
    {
        MeshKit kit = Kit(720 + side);
        const float WIDE = 1.92f, LOW = 0.29f, HIGH = 2.72f;
        float middle = side * (HINGE - WIDE * 0.5f), tall = HIGH - LOW, center = (HIGH + LOW) * 0.5f;
        Color plate = new Color(0.42f, 0.47f, 0.53f);
        kit.Paint(DOOR).Box(new Vector3(middle, center, DOOR_FRONT), new Vector3(WIDE, tall, 0.12f), 0.03f);
        for (int i = -1; i <= 1; i += 2)
        {
            kit.Paint(plate * 1.12f).Box(new Vector3(middle + i * (WIDE * 0.5f - 0.1f), center, DOOR_FRONT - 0.07f), new Vector3(0.2f, tall, 0.1f), 0.03f);
            kit.Paint(plate * 1.12f).Box(new Vector3(middle, center + i * (tall * 0.5f - 0.1f), DOOR_FRONT - 0.07f), new Vector3(WIDE, 0.2f, 0.1f), 0.03f);
        }
        // Welded over once already.
        kit.Paint(DOOR * 0.82f).Box(new Vector3(middle + side * 0.42f, 0.95f, DOOR_FRONT - 0.075f), new Vector3(0.62f, 0.5f, 0.05f), 0.02f, new Vector3(0f, 0f, side * 7f));
        for (int i = 0; i < 4; i++) Bolt(kit, middle + side * (0.42f + (i % 2 == 0 ? -0.23f : 0.23f)), 0.95f + (i < 2 ? -0.17f : 0.17f), DOOR_FRONT - 0.1f, 0.035f, STEEL);
        for (int i = 0; i < 3; i++)
        {
            float y = LOW + 0.32f + i * (tall - 0.64f) * 0.5f;
            kit.Paint(STEEL * 0.75f).Tube(new Vector3(side * HINGE, y - 0.17f, DOOR_FRONT - 0.06f), new Vector3(side * HINGE, y + 0.17f, DOOR_FRONT - 0.06f), 0.085f, 0.085f, 7);
            kit.Paint(STEEL * 0.7f).Box(new Vector3(side * (HINGE - 0.3f), y, DOOR_FRONT - 0.13f), new Vector3(0.52f, 0.14f, 0.05f), 0.02f);
            Bolt(kit, side * (HINGE - 0.45f), y, DOOR_FRONT - 0.155f, 0.04f, STEEL);
        }
        Chips(kit, plate * 0.8f, new Vector3(middle, center, DOOR_FRONT - 0.063f), 1.4f, 1.9f, 9);
        // Braced on the inside, which shows once it lies on the road.
        for (int i = -1; i <= 1; i += 2) kit.Paint(plate * 0.8f).Slab(new Vector3(middle, center + i * 0.62f, DOOR_FRONT + 0.075f), new Vector3(WIDE * 0.92f, 0.16f, 0.05f));
        // Someone tried a crowbar, and someone else a rifle.
        kit.Splash(new Vector3(side * 0.12f, 1.55f, DOOR_FRONT), 0.3f, plate, 0.5f).Splash(new Vector3(middle, 0.4f, DOOR_FRONT), 0.4f, RUST, 0.45f);
        kit.Push(new Vector3(middle - side * 0.2f, 2.1f, DOOR_FRONT - 0.06f), 0.32f, new Vector3(0f, 0f, 0.07f)).Push(new Vector3(middle + side * 0.35f, 0.6f, DOOR_FRONT - 0.06f), 0.28f, new Vector3(0f, 0f, 0.06f));
        return kit;
    }

    private static MeshKit LockBar(int seed)
    {
        MeshKit kit = Kit(seed);
        kit.Paint(STEEL).Box(Vector3.zero, new Vector3(1f, 0.18f, 0.12f), 0.035f);
        kit.Paint(DARK).Box(new Vector3(0f, 0f, -0.02f), new Vector3(0.36f, 0.32f, 0.2f), 0.05f);
        kit.Paint(BRASS).Box(new Vector3(0f, 0f, -0.1f), new Vector3(0.18f, 0.16f, 0.08f), 0.03f);
        for (int side = -1; side <= 1; side += 2)
        {
            Bolt(kit, side * 0.38f, 0f, -0.06f, 0.08f, STEEL * 1.2f);
        }
        return kit;
    }

    // The sign with the icon, on the lock that goes first.
    private static MeshKit IconPlate()
    {
        const float SIZE = 1.62f, RIM = 0.12f;
        MeshKit kit = Kit(733);
        kit.Paint(STEEL * 0.9f).Box(new Vector3(0f, 0f, 0.05f), new Vector3(2.1f, 0.18f, 0.12f), 0.035f);
        kit.Paint(BLACK).Box(new Vector3(0f, 0f, -0.04f), new Vector3(SIZE, SIZE, 0.08f), 0.02f);
        for (int side = -1; side <= 1; side += 2)
        {
            kit.Paint(STEEL).Box(new Vector3(side * (SIZE - RIM) * 0.5f, 0f, -0.08f), new Vector3(RIM, SIZE, 0.14f), 0.03f);
            kit.Paint(STEEL).Box(new Vector3(0f, side * (SIZE - RIM) * 0.5f, -0.08f), new Vector3(SIZE, RIM, 0.14f), 0.03f);
            Bolt(kit, side * 0.94f, 0f, -0.01f, 0.08f, STEEL * 1.2f);
        }
        return kit;
    }

    // Lies on the road in front of the doors and fades out toward the squad. Drawn by the effect shader: its alpha is its light.
    private static Mesh Spill()
    {
        var points = new List<Vector3>();
        var colors = new List<Color32>();
        var triangles = new List<int>();
        const int COLUMNS = 8, ROWS = 4;
        for (int row = 0; row <= ROWS; row++)
        for (int column = 0; column <= COLUMNS; column++)
        {
            float ahead = row / (float)ROWS, across = column / (float)COLUMNS * 2f - 1f;
            points.Add(new Vector3(across * Mathf.Lerp(1.5f, 2.5f, ahead), 0f, -ahead * 4.2f));
            float strength = (1f - ahead) * (1f - ahead) * (1f - across * across);
            colors.Add(new Color(1f, 1f, 1f, strength));
            if (row == ROWS || column == COLUMNS) continue;
            int first = row * (COLUMNS + 1) + column;
            triangles.AddRange(new[] { first, first + 1, first + COLUMNS + 1, first + 1, first + COLUMNS + 2, first + COLUMNS + 1 });
        }
        var mesh = new Mesh();
        mesh.SetVertices(points);
        mesh.SetColors(colors);
        mesh.SetUVs(0, points.ConvertAll(_ => new Vector2(0.5f, 0.5f)));
        mesh.SetTriangles(triangles, 0);
        return mesh;
    }

    private static void Vault(StringBuilder log, Material material)
    {
        Material light = CombatArt.Make(LIGHT, "The Last Mile/Effect");
        light.SetColor("_BaseColor", new Color(1f, 0.62f, 0.14f, 0.75f));
        light.SetFloat("_DstBlend", 1f);
        light.SetFloat("_FadeWithScale", 1f);

        MeshKit body = Kit(710);
        VaultFloor(body);
        VaultWall(body, -1);
        VaultWall(body, 1);
        VaultBack(body);
        VaultRoof(body);
        Loot(body);
        Mesh shell = Save(log, "Vault_Shell", body, default, true);
        MeshKit pile = Kit(715);
        Heap(pile);
        Mesh heap = Save(log, "Vault_Heap", pile);
        Vector3 leftHinge = new Vector3(-HINGE, 0f, DOOR_FRONT), rightHinge = new Vector3(HINGE, 0f, DOOR_FRONT);
        Mesh left = Save(log, "Vault_DoorLeft", VaultDoor(-1), leftHinge), right = Save(log, "Vault_DoorRight", VaultDoor(1), rightHinge);
        Mesh bar = Save(log, "Vault_Bar", LockBar(731)), plate = Save(log, "Vault_Plate", IconPlate());
        Mesh spill = Spill();
        const string SPILL = "Vault_Spill";
        ReadabilityArtGenerator.SaveMesh(SPILL, spill);
        spill = AssetDatabase.LoadAssetAtPath<Mesh>(ReadabilityArtGenerator.MESH_FOLDER + SPILL + ".asset");

        Edit("Gate_ScrapVault", root =>
        {
            Transform visual = root.transform.Find("Visual");
            visual.localPosition = Vector3.zero;
            visual.localScale = Vector3.one;
            visual.GetComponent<MeshFilter>().sharedMesh = shell;
            visual.GetComponent<MeshRenderer>().sharedMaterials = new[] { material };

            var doors = visual.TryGetComponent(out VaultDoors found) ? found : visual.gameObject.AddComponent<VaultDoors>();
            doors.enabled = false;
            doors.leftDoor = Part(visual, "DoorLeft", left, material, leftHinge);
            doors.rightDoor = Part(visual, "DoorRight", right, material, rightHinge);
            const float LOCKS = -0.6f;
            doors.lockPlaces = new[] { new Vector3(0f, 2.5f, LOCKS), new Vector3(0f, 0.5f, LOCKS), new Vector3(0f, 1.5f, LOCKS) };
            doors.locks = new[] { Part(visual, "LockTop", bar, material, doors.lockPlaces[0]), Part(visual, "LockBottom", bar, material, doors.lockPlaces[1]), Part(visual, "LockPlate", plate, material, doors.lockPlaces[2]) };
            doors.spill = Part(visual, "Spill", spill, light, new Vector3(0f, 0.06f, -0.5f), false);
            Transform treasure = Part(visual, "Heap", heap, material);
            AlsoLocked(root, visual.GetComponent<Renderer>(), treasure.GetComponent<Renderer>(), doors.locks[0].GetComponent<Renderer>(), doors.locks[1].GetComponent<Renderer>(), doors.locks[2].GetComponent<Renderer>());
            Transform icon = Find(root.transform, "Icon");
            icon.localScale = Vector3.one * 1.5f;
            doors.icon = icon;

            Flashing(root, doors.leftDoor.GetComponent<Renderer>(), doors.rightDoor.GetComponent<Renderer>());
            var saved = new SerializedObject(root.GetComponent<Gate>());
            saved.FindProperty("vaultDoors").objectReferenceValue = doors;
            saved.ApplyModifiedPropertiesWithoutUndo();
            doors.Pose(0);
        });
        Wreck(log, material, left, right, leftHinge);
    }

    // The same Vault in loose plates. Every plate turns around the edge it falls over.
    private static void Wreck(StringBuilder log, Material material, Mesh leftDoor, Mesh rightDoor, Vector3 leftHinge)
    {
        var root = new GameObject("VaultWreck");
        try
        {
            var wreck = root.AddComponent<VaultWreck>();
            var plates = new List<VaultWreck.Plate>();
            Transform Fall(string name, Action<MeshKit> build, Vector3 pivot, Vector3 to, Vector3 angles, float seconds)
            {
                MeshKit kit = Kit(740);
                build(kit);
                Transform part = Part(root.transform, name, Save(log, "Vault_" + name, kit, pivot), material, pivot);
                plates.Add(new VaultWreck.Plate { part = part, from = pivot, to = to, toAngles = angles, seconds = seconds });
                return part;
            }

            Fall("Floor", VaultFloor, Vector3.zero, Vector3.zero, Vector3.zero, 0.1f);
            for (int side = -1; side <= 1; side += 2)
            {
                int own = side;
                var foot = new Vector3(side * (WALL + 0.1f), 0.15f, 0f);
                Fall(side < 0 ? "WallLeft" : "WallRight", kit => VaultWall(kit, own), foot, foot, new Vector3(0f, 0f, 84f * side), 0.62f + side * 0.05f);
                // Off its hinges and flat on the road, but never into the other lane.
                var hinge = new Vector3(side * HINGE, 0f, leftHinge.z);
                Transform door = Part(root.transform, side < 0 ? "DoorLeft" : "DoorRight", side < 0 ? leftDoor : rightDoor, material, hinge);
                plates.Add(new VaultWreck.Plate { part = door, from = hinge, to = hinge + new Vector3(0f, 0.12f, -0.5f), fromAngles = new Vector3(0f, -48f * side, 0f), toAngles = new Vector3(-90f, -4f * side, 0f), seconds = 0.36f + side * 0.04f });
            }
            var back = new Vector3(0f, 0.15f, BACK + 0.06f);
            Fall("Back", VaultBack, back, back, new Vector3(90f, 0f, 0f), 0.58f);
            Fall("Roof", VaultRoof, new Vector3(0f, 2.9f, MIDDLE), new Vector3(0.15f, 0.7f, MIDDLE + 2.3f), new Vector3(14f, 6f, 3f), 0.55f);
            wreck.plates = plates.ToArray();

            FlashPalette palette = AssetDatabase.LoadAssetAtPath<FlashPalette>(PALETTE);
            wreck.scrap = new Transform[18];
            for (int i = 0; i < wreck.scrap.Length; i++)
            {
                wreck.scrap[i] = Part(root.transform, "Scrap" + i, palette.boltDebris[i % palette.boltDebris.Length], material, default, false);
                wreck.scrap[i].localScale = Vector3.one * (1.25f + i % 3 * 0.3f);
            }
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, WRECK);
            palette.vaultWreck = saved.GetComponent<VaultWreck>();
            EditorUtility.SetDirty(palette);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(root);
        }
    }
    #endregion

    // What flies off
    #region
    private static readonly Color WOOD = new Color(0.42f, 0.29f, 0.18f), BRASS = new Color(0.86f, 0.6f, 0.2f);

    private static void Debris(StringBuilder log, Material material)
    {
        Mesh Piece(string name, int seed, Action<MeshKit> build)
        {
            MeshKit kit = Kit(seed);
            build(kit);
            return Save(log, "Debris_" + name, kit);
        }

        FlashPalette palette = AssetDatabase.LoadAssetAtPath<FlashPalette>(PALETTE);
        palette.gateMaterial = material;
        palette.plankDebris = new[]
        {
            Piece("Plank", 770, kit =>
            {
                kit.Paint(LEAF).Box(Vector3.zero, new Vector3(0.62f, 0.32f, 0.1f), 0.025f);
                kit.Paint(WOOD).Box(new Vector3(0.4f, 0.05f, 0f), new Vector3(0.34f, 0.12f, 0.07f), 0.015f, new Vector3(0f, 0f, 8f), 0.4f).Box(new Vector3(-0.38f, -0.05f, 0f), new Vector3(0.3f, 0.14f, 0.07f), 0.015f, new Vector3(0f, 0f, -6f));
            }),
            Piece("Splinter", 771, kit => kit.Paint(WOOD).Bone(new Vector3(-0.36f, 0f, 0f), new Vector3(0.05f, 0.02f, 0f), 0.02f, 0.075f, 4).Bone(new Vector3(0.05f, 0.02f, 0f), new Vector3(0.4f, -0.03f, 0f), 0.075f, 0.01f, 4)),
            Piece("PlankEnd", 772, kit =>
            {
                kit.Paint(LEAF * 0.88f).Box(Vector3.zero, new Vector3(0.34f, 0.34f, 0.1f), 0.025f);
                kit.Paint(WOOD).Box(new Vector3(0.24f, 0.07f, 0f), new Vector3(0.26f, 0.13f, 0.07f), 0.015f);
            })
        };
        palette.panelDebris = new[]
        {
            Piece("Panel", 773, kit =>
            {
                kit.Paint(COBALT).Box(Vector3.zero, new Vector3(0.6f, 0.44f, 0.06f), 0.02f).Push(new Vector3(0.3f, 0.22f, 0f), 0.35f, new Vector3(-0.05f, -0.03f, 0.16f));
                kit.Paint(STEEL).Box(new Vector3(0f, -0.2f, -0.01f), new Vector3(0.58f, 0.07f, 0.07f), 0.015f);
            }),
            Piece("Sheet", 774, kit => kit.Paint(COBALT * 0.85f).Box(Vector3.zero, new Vector3(0.36f, 0.3f, 0.05f), 0.015f).Push(new Vector3(-0.18f, 0.15f, 0f), 0.25f, new Vector3(0f, 0f, 0.14f))),
            Piece("Beam", 775, kit => kit.Paint(DARK * 1.4f).Box(Vector3.zero, new Vector3(0.6f, 0.15f, 0.15f), 0.03f)),
            Piece("Shell", 779, kit => Shell(kit, Vector3.down * 0.3f, default, 1f))
        };
        palette.boltDebris = new[]
        {
            Piece("Bolt", 776, kit => kit.Paint(STEEL * 1.15f).Lathe(Vector3.zero, Vector3.zero, Vector3.one, 6, false, new Vector2(0.05f, -0.2f), new Vector2(0.055f, 0.06f), new Vector2(0.12f, 0.06f), new Vector2(0.12f, 0.15f), new Vector2(0.09f, 0.17f))),
            Piece("Nut", 777, kit => Ring(kit, BRASS, 0.17f, 0.085f, 0.11f, 6)),
            Piece("Gear", 778, kit => Gear(kit, 1f))
        };
        EditorUtility.SetDirty(palette);
    }

    // Flat, with a hole through it.
    private static void Ring(MeshKit kit, Color color, float outer, float inner, float high, int sides)
    {
        kit.Paint(color);
        Vector3 On(int i, float radius, float y) => Quaternion.Euler(0f, i * 360f / sides, 0f) * new Vector3(0f, y, radius);
        for (int i = 0; i < sides; i++)
        {
            Vector3 outward = On(i, 1f, 0f) + On(i + 1, 1f, 0f);
            float half = high * 0.5f;
            kit.Patch(outward, On(i, outer, -half), On(i + 1, outer, -half), On(i + 1, outer, half), On(i, outer, half));
            kit.Patch(-outward, On(i, inner, -half), On(i + 1, inner, -half), On(i + 1, inner, half), On(i, inner, half));
            for (int side = -1; side <= 1; side += 2) kit.Patch(Vector3.up * side, On(i, inner, side * half), On(i + 1, inner, side * half), On(i + 1, outer, side * half), On(i, outer, side * half));
        }
    }
    #endregion
}
