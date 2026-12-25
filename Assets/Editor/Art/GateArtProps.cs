using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

// The small things on the road: Scrap, the grenade with its blast, and the streaks of the Specialists' shots. Their roots,
// colliders and sizes stay as they are.
public static partial class GateArt
{
    private static void Props(StringBuilder log, Material material)
    {
        ScrapPile(log, material);
        Canister(log, material);
        Blast();
        ShotStreaks();
    }

    // The same gears and bolts that lie on the Vault.
    private static void ScrapPile(StringBuilder log, Material material)
    {
        MeshKit kit = Kit(780);
        kit.At(new Vector3(0f, 0.07f, 0f), new Vector3(4f, 20f, 0f));
        Gear(kit, 1.5f, STEEL);
        kit.At(new Vector3(0.1f, 0.2f, -0.05f), new Vector3(-24f, 70f, 8f));
        Gear(kit, 1.15f, BRASS);
        Vector3[] nuts = { new Vector3(-0.27f, 0.08f, -0.17f), new Vector3(0.3f, 0.08f, 0.16f), new Vector3(-0.16f, 0.2f, 0.12f) };
        for (int i = 0; i < nuts.Length; i++)
        {
            kit.At(nuts[i], new Vector3(i == 2 ? -38f : -8f, i * 50f, 12f));
            Ring(kit, BRASS, 0.16f, 0.075f, 0.11f, 6);
        }
        for (int i = 0; i < 2; i++)
        {
            kit.At(new Vector3(i == 0 ? 0.24f : -0.3f, 0.07f, i == 0 ? -0.26f : 0.2f), new Vector3(90f, i == 0 ? 35f : -60f, 0f));
            kit.Paint(STEEL * 1.2f).Lathe(Vector3.zero, Vector3.zero, Vector3.one, 6, false, new Vector2(0.045f, -0.18f), new Vector2(0.05f, 0.06f), new Vector2(0.1f, 0.06f), new Vector2(0.1f, 0.14f));
        }
        kit.At(Vector3.zero);
        // The glint that says it is worth having.
        kit.Lamplight(new Vector3(0.1f, 0.24f, -0.05f), 0.26f, 0.22f);
        Mesh pile = Save(log, "Prop_Scrap", kit);
        Edit("ScrapPickup", root =>
        {
            // The root is squashed for its collider, so the pile hangs below it and undoes that.
            UnityEngine.Object.DestroyImmediate(root.GetComponent<MeshRenderer>());
            UnityEngine.Object.DestroyImmediate(root.GetComponent<MeshFilter>());
            Vector3 squash = root.transform.localScale;
            Transform part = Part(root.transform, "Pile", pile, material, new Vector3(0f, -root.transform.localPosition.y / squash.y, 0f));
            part.localScale = new Vector3(1f / squash.x, 1f / squash.y, 1f / squash.z);
        });
    }

    private static void Canister(StringBuilder log, Material material)
    {
        MeshKit kit = Kit(781);
        kit.At(Vector3.zero, new Vector3(62f, 0f, 14f));
        kit.Paint(OLIVE).Lathe(Vector3.zero, Vector3.zero, Vector3.one, 8, false, new Vector2(0.13f, -0.32f), new Vector2(0.17f, -0.28f), new Vector2(0.17f, 0.2f), new Vector2(0.12f, 0.27f));
        kit.Paint(ORANGE).Lathe(Vector3.zero, Vector3.zero, Vector3.one, 8, false, new Vector2(0.178f, -0.06f), new Vector2(0.178f, 0.06f));
        kit.Paint(STEEL).Lathe(Vector3.zero, Vector3.zero, Vector3.one, 6, false, new Vector2(0.07f, 0.26f), new Vector2(0.07f, 0.36f), new Vector2(0.045f, 0.39f));
        kit.Paint(STEEL * 0.8f).Box(new Vector3(0.12f, 0.2f, 0f), new Vector3(0.035f, 0.36f, 0.07f), 0.01f, new Vector3(0f, 0f, 12f));
        kit.At(Vector3.zero);
        Edit("Grenade", root =>
        {
            Mesh mesh = SectorArt.Save(log, MESHES, "Prop_Grenade", kit, Matrix4x4.Scale(Vector3.one / root.transform.localScale.x), false, true);
            root.GetComponent<MeshFilter>().sharedMesh = mesh;
            root.GetComponent<MeshRenderer>().sharedMaterials = new[] { material };
        });
    }

    private static Material Unlit(string name, Color color, bool fadesWithScale)
    {
        Material material = CombatArt.Make(name, "The Last Mile/Effect");
        material.SetColor("_BaseColor", color);
        material.SetFloat("_DstBlend", 10f);
        material.SetFloat("_Round", 0f);
        material.SetFloat("_FadeWithScale", fadesWithScale ? 1f : 0f);
        return material;
    }

    private static Mesh SaveEffect(string name, List<Vector3> points, List<Color> colors, List<int> triangles)
    {
        var mesh = new Mesh();
        mesh.SetVertices(points);
        mesh.SetColors(colors);
        mesh.SetUVs(0, points.ConvertAll(_ => new Vector2(0.5f, 0.5f)));
        mesh.SetNormals(points.ConvertAll(_ => Vector3.up));
        mesh.SetTriangles(triangles, 0);
        ReadabilityArtGenerator.SaveMesh(name, mesh);
        return AssetDatabase.LoadAssetAtPath<Mesh>(ReadabilityArtGenerator.MESH_FOLDER + name + ".asset");
    }

    private static void DressEffect(GameObject root, Mesh mesh, Material material)
    {
        root.GetComponent<MeshFilter>().sharedMesh = mesh;
        var view = root.GetComponent<MeshRenderer>();
        view.sharedMaterials = new[] { material };
        view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        view.receiveShadows = false;
    }

    // Fills the hit area, 1 wide and 1 long before it is scaled to 4 by 10 meters: dust on the road under a rolling ball of fire.
    private static void Blast()
    {
        var random = new System.Random(782);
        float Range(float from, float to) => Mathf.Lerp(from, to, (float)random.NextDouble());
        var points = new List<Vector3>();
        var colors = new List<Color>();
        var triangles = new List<int>();

        const int AROUND = 18;
        Color dust = new Color(0.42f, 0.33f, 0.24f, 0.7f);
        points.Add(new Vector3(0f, 0.03f, 0f));
        colors.Add(dust);
        for (int i = 0; i < AROUND; i++)
        {
            float angle = i * 2f * Mathf.PI / AROUND, reach = Range(0.42f, 0.5f);
            var way = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            points.Add(way * (reach * 0.7f) + Vector3.up * 0.03f);
            points.Add(way * reach + Vector3.up * 0.03f);
            colors.Add(dust);
            colors.Add(new Color(dust.r, dust.g, dust.b, 0f));
            int a = 1 + i * 2, b = 1 + (i + 1) % AROUND * 2;
            triangles.AddRange(new[] { 0, b, a, a, b, a + 1, a + 1, b, b + 1 });
        }

        // Everything above the road is one list of loose, flat faces, so they can be put in order from far to near.
        var faces = new List<(float depth, Vector3[] corners, Color[] paint)>();
        Vector3 view = new Vector3(0f, -0.5f, 0.86f), size = new Vector3(4f, 2f, 10f);
        void Face(Vector3 a, Vector3 b, Vector3 c, Color colorA, Color colorB, Color colorC) => faces.Add((Vector3.Dot(a + b + c, view), new[] { a, b, c }, new[] { colorA, colorB, colorC }));

        Color hot = new Color(1f, 0.78f, 0.32f), flame = new Color(1f, 0.32f, 0.03f), smoke = new Color(0.17f, 0.12f, 0.1f);
        Color Burning(float height, float light)
        {
            Color color = height < 0.45f ? Color.Lerp(hot, flame, height / 0.45f) : Color.Lerp(flame, smoke, (height - 0.45f) / 0.45f);
            color *= light;
            color.a = 0.96f;
            return color;
        }

        // Lumps of fire that turn to smoke at the top, in meters.
        Vector4[] lumps = { new Vector4(0f, 0.75f, 0.2f, 1.25f), new Vector4(-0.8f, 0.55f, 1.9f, 0.95f), new Vector4(0.75f, 0.6f, 2.3f, 0.9f), new Vector4(0.85f, 0.5f, -0.6f, 0.9f), new Vector4(-0.9f, 0.5f, -1f, 0.9f), new Vector4(0.1f, 0.45f, -2.3f, 0.95f), new Vector4(0f, 0.4f, 3.7f, 0.75f), new Vector4(0.7f, 0.25f, -3.3f, 0.6f), new Vector4(-0.7f, 0.25f, -3.2f, 0.55f) };
        foreach (Vector4 lump in lumps)
        {
            const int SIDES = 8, ROWS = 4;
            Vector3 center = lump;
            var grid = new Vector3[ROWS + 1, SIDES];
            for (int row = 0; row <= ROWS; row++)
            for (int i = 0; i < SIDES; i++)
            {
                float up = Mathf.Lerp(-25f, 90f, row / (float)ROWS) * Mathf.Deg2Rad, turn = (i + row * 0.5f) * 2f * Mathf.PI / SIDES;
                grid[row, i] = center + new Vector3(Mathf.Cos(turn) * Mathf.Cos(up), Mathf.Sin(up), Mathf.Sin(turn) * Mathf.Cos(up)) * (lump.w * (row == ROWS ? 1f : Range(0.86f, 1.14f)));
            }
            void Facet(Vector3 a, Vector3 b, Vector3 c)
            {
                Vector3 normal = Vector3.Cross(b - a, c - a).normalized;
                if (Vector3.Dot(normal, (a + b + c) / 3f - center) < 0f) normal = -normal;
                if (Vector3.Dot(normal, view) > 0.1f) return; // Never seen.
                float light = 0.86f + 0.2f * Vector3.Dot(normal, new Vector3(-0.4f, 0.8f, -0.4f)) + Range(-0.05f, 0.05f);
                Face(a, b, c, Burning(Mathf.Clamp01(a.y / 1.9f), light), Burning(Mathf.Clamp01(b.y / 1.9f), light), Burning(Mathf.Clamp01(c.y / 1.9f), light));
            }
            for (int row = 0; row < ROWS; row++)
            for (int i = 0; i < SIDES; i++)
            {
                int next = (i + 1) % SIDES;
                Facet(grid[row, i], grid[row, next], grid[row + 1, i]);
                Facet(grid[row, next], grid[row + 1, next], grid[row + 1, i]);
            }
        }

        // Shards of flame thrown outward from it.
        for (int i = 0; i < 14; i++)
        {
            float turn = (i + Range(-0.3f, 0.3f)) * 2f * Mathf.PI / 14f;
            var way = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn) * 2.2f);
            Vector3 foot = way * 0.7f + Vector3.up * 0.4f, tip = way * Range(1.6f, 1.95f) + Vector3.up * Range(0.9f, 1.9f);
            Vector3 side = Vector3.Cross((tip - foot).normalized, view).normalized * 0.2f, middle = Vector3.Lerp(foot, tip, 0.35f);
            Color bright = new Color(1f, 0.6f, 0.15f, 1f), end = new Color(1f, 0.25f, 0.02f, 0.2f);
            Face(foot, middle + side, middle - side, bright, bright, bright);
            Face(middle + side, tip, middle - side, bright, end, bright);
        }

        faces.Sort((one, other) => other.depth.CompareTo(one.depth));
        foreach ((float _, Vector3[] corners, Color[] paint) in faces)
        {
            for (int i = 0; i < 3; i++)
            {
                triangles.Add(points.Count);
                points.Add(new Vector3(corners[i].x / size.x, Mathf.Max(0.04f, corners[i].y) / size.y, corners[i].z / size.z));
                colors.Add(paint[i]);
            }
        }
        Mesh mesh = SaveEffect("GrenadeBlast", points, colors, triangles);
        Material material = Unlit("Blast", new Color(1.25f, 1.15f, 1.05f), true);
        Edit("GrenadeBlast", root =>
        {
            DressEffect(root, mesh, material);
            var saved = new SerializedObject(root.GetComponent<PooledEffect>());
            saved.FindProperty("burnsOut").boolValue = true;
            saved.ApplyModifiedPropertiesWithoutUndo();
        });
    }

    // One long, and as wide as before: a pale core in a wider glow that thins out toward the shooter.
    private static void ShotStreaks()
    {
        var points = new List<Vector3>();
        var colors = new List<Color>();
        var triangles = new List<int>();
        for (int layer = 0; layer < 2; layer++)
        for (int i = 0; i < 3; i++)
        {
            Vector3 side = Quaternion.Euler(0f, 0f, i * 60f) * Vector3.right * (layer == 0 ? 0.5f : 0.2f);
            float strength = layer == 0 ? 0.4f : 1f;
            int first = points.Count;
            points.AddRange(new[] { Vector3.back * 0.5f, Vector3.forward * 0.47f + side, Vector3.forward * 0.5f, Vector3.forward * 0.47f - side });
            colors.AddRange(new[] { new Color(1f, 1f, 1f, strength * 0.25f), new Color(1f, 1f, 1f, strength), new Color(1f, 1f, 1f, strength), new Color(1f, 1f, 1f, strength) });
            triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
        }
        Mesh mesh = SaveEffect("ShotStreak", points, colors, triangles);
        Material sniper = Unlit("Tracer_Sniper", new Color(0.75f, 1.1f, 1.35f), false), engineer = Unlit("Tracer_Engineer", new Color(1.35f, 1f, 0.45f), false);
        Edit("ShotTracer", root => DressEffect(root, mesh, sniper));
        foreach ((string name, Material material) in new[] { ("Sniper", sniper), ("Engineer", engineer) })
        {
            var saved = new SerializedObject(AssetDatabase.LoadAssetAtPath<SurvivorArchetype>($"Assets/Resources/SurvivorArchetypes/{name}.asset"));
            saved.FindProperty("tracerMaterial").objectReferenceValue = material;
            saved.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
