using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Builds the greybox gate models: a timber checkpoint and a steel roadblock, each intact, damaged and wrecked, and the
/// shutter that closes a locked gate. The painted part of a barricade is its own mesh, because it is the part that gets
/// tinted. The plate behind the icon is in every version, so the reward stays readable until the gate breaks.
/// Everything stands on the road and faces the squad, toward negative Z.
/// </summary>
public static class GateMeshes
{
    private const string MATERIAL_FOLDER = "Assets/Materials/";
    public const string SAND = "Gate_Sand_Mat";
    public const string TIMBER = "Gate_Timber_Mat";
    public const string STEEL = "Gate_Steel_Mat";
    public const string DARK_STEEL = "Gate_DarkSteel_Mat";

    public static void Generate()
    {
        SaveMaterial(SAND, new Color(0.62f, 0.52f, 0.34f), 0.1f);
        SaveMaterial(TIMBER, new Color(0.3f, 0.2f, 0.13f), 0.1f);
        SaveMaterial(STEEL, new Color(0.5f, 0.53f, 0.57f), 0.35f);
        SaveMaterial(DARK_STEEL, new Color(0.17f, 0.18f, 0.21f), 0.35f);

        for (int stage = 0; stage < 3; stage++)
        {
            Checkpoint(stage);
            Roadblock(stage);
        }
        Shutter();
    }

    private static void SaveMaterial(string name, Color color, float smoothness)
    {
        string path = MATERIAL_FOLDER + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetColor("_BaseColor", color);
        material.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(material);
    }

    // Sandbags below, painted planks above. Trim: sand, then timber.
    private static void Checkpoint(int stage)
    {
        Shape paint = new Shape(), sand = new Shape(), timber = new Shape();
        paint.Box(0f, 1.45f, -0.2f, 2.3f, 1.6f, 0.14f, stage == 2 ? 4f : 0f); // Behind the icon.
        timber.Box(-0.7f, 1.1f, 0.02f, 0.2f, 2.2f, 0.2f);
        timber.Box(0.7f, 1.1f, 0.02f, 0.2f, 2.2f, 0.2f);

        if (stage == 0)
        {
            timber.Box(-1.85f, 1.25f, 0.05f, 0.3f, 2.5f, 0.36f);
            timber.Box(1.85f, 1.25f, 0.05f, 0.3f, 2.5f, 0.36f);
            paint.Box(0f, 2.15f, -0.08f, 4.2f, 0.4f, 0.14f, 1.2f);
            paint.Box(0f, 1.62f, -0.08f, 4.1f, 0.4f, 0.14f, -1f);
            paint.Box(0f, 1.1f, -0.08f, 4.2f, 0.4f, 0.14f, 0.7f);
            for (int i = 0; i < 5; i++) sand.Bag(-1.68f + i * 0.84f, 0.2f, -0.3f, i % 2 == 0 ? 3f : -3f);
            for (int i = 0; i < 4; i++) sand.Bag(-1.26f + i * 0.84f, 0.54f, -0.26f, i % 2 == 0 ? -3f : 2f);
        }
        else if (stage == 1)
        {
            timber.Box(-1.85f, 1.25f, 0.05f, 0.3f, 2.5f, 0.36f);
            timber.Box(1.88f, 1.2f, 0.05f, 0.3f, 2.4f, 0.36f, -7f);
            paint.Box(-0.8f, 2.17f, -0.08f, 2.5f, 0.4f, 0.14f, 2f);
            paint.Box(1.55f, 1.85f, -0.1f, 1.15f, 0.38f, 0.14f, -38f); // Snapped, and hanging from the post.
            paint.Box(0.55f, 1.62f, -0.08f, 3.1f, 0.4f, 0.14f, -2f);
            paint.Box(0f, 1.1f, -0.08f, 4.1f, 0.4f, 0.14f, 2f);
            paint.Box(-1.75f, 1.42f, -0.12f, 0.7f, 0.34f, 0.14f, 48f);
            for (int i = 0; i < 5; i++) sand.Bag(-1.68f + i * 0.84f, 0.2f, -0.3f, i % 2 == 0 ? 3f : -3f);
            sand.Bag(-1.26f, 0.54f, -0.26f, -3f);
            sand.Bag(-0.42f, 0.54f, -0.26f, 4f);
            sand.Bag(1.35f, 0.17f, -0.95f, 0f, 35f); // Rolled off.
        }
        else
        {
            timber.Box(-1.95f, 0.85f, 0.05f, 0.3f, 1.7f, 0.36f, 16f);
            timber.Box(1.8f, 0.4f, 0.05f, 0.3f, 0.8f, 0.36f, -9f);
            timber.Box(1.7f, 0.12f, -1.05f, 1.3f, 0.2f, 0.26f, 0f, 24f);
            paint.Box(-1.45f, 1.55f, -0.08f, 0.8f, 0.38f, 0.14f, 30f);
            paint.Box(1.4f, 1.15f, -0.08f, 0.7f, 0.38f, 0.14f, -34f);
            paint.Box(-1.5f, 0.09f, -1.1f, 1.4f, 0.12f, 0.38f, 0f, -28f);
            sand.Bag(-1.68f, 0.2f, -0.3f, 4f);
            sand.Bag(-0.5f, 0.2f, -0.34f, -4f);
            sand.Bag(0.5f, 0.2f, -0.3f, 3f);
            sand.Bag(0.3f, 0.17f, -1.05f, 0f, 48f);
            sand.Bag(1.7f, 0.17f, -0.45f, 0f, -30f);
        }
        Save("Checkpoint", stage, paint, sand, timber);
    }

    // Riveted plates between two heavy supports. Trim: dark steel, then bare steel.
    private static void Roadblock(int stage)
    {
        Shape paint = new Shape(), dark = new Shape(), steel = new Shape();
        paint.Box(0f, 1.4f, -0.34f, 2.3f, 1.75f, 0.14f, stage == 2 ? -4f : 0f); // Behind the icon.
        dark.Box(0f, 0.18f, 0f, 4.3f, 0.36f, 1f);
        dark.Box(-0.75f, 1.1f, -0.05f, 0.3f, 1.9f, 0.4f);
        dark.Box(0.75f, 1.1f, -0.05f, 0.3f, 1.9f, 0.4f);
        for (int x = -1; x <= 1; x += 2)
        {
            for (int y = 0; y < 2; y++) steel.Box(x * 1.03f, 0.66f + y * 1.48f, -0.43f, 0.13f, 0.13f, 0.08f, 45f);
        }

        if (stage < 2) dark.Box(-1.9f, 1.25f, 0f, 0.5f, 2.5f, 0.8f);
        else dark.Box(-1.95f, 0.95f, 0f, 0.5f, 1.5f, 0.8f, 8f);
        if (stage == 0) dark.Box(1.9f, 1.25f, 0f, 0.5f, 2.5f, 0.8f);
        else if (stage == 1) dark.Box(1.95f, 1.22f, 0f, 0.5f, 2.45f, 0.8f, -5f);
        else dark.Box(1.9f, 0.62f, 0f, 0.5f, 0.9f, 0.8f, -6f);

        if (stage == 0)
        {
            paint.Box(0f, 2.36f, -0.2f, 4.3f, 0.34f, 0.5f);
            Plate(paint, steel, -1.4f, 1.28f, -0.2f, 0.95f, 1.75f, 0f);
            Plate(paint, steel, 1.4f, 1.28f, -0.2f, 0.95f, 1.75f, 0f);
        }
        else if (stage == 1)
        {
            paint.Box(-0.85f, 2.36f, -0.2f, 2.6f, 0.34f, 0.5f);
            paint.Box(1.25f, 2.16f, -0.22f, 1.75f, 0.34f, 0.5f, -17f); // Bent down.
            Plate(paint, steel, -1.5f, 1.08f, -0.36f, 0.95f, 1.6f, 15f); // Hanging by one corner.
            Plate(paint, steel, 1.4f, 1f, -0.2f, 0.95f, 1.15f, -3f);
            paint.Box(1.45f, 0.1f, -1.05f, 0.95f, 0.1f, 0.6f, 0f, 27f);
        }
        else
        {
            paint.Box(-1.55f, 1.86f, -0.1f, 1f, 0.3f, 0.45f, 26f);
            Plate(paint, steel, 1.5f, 0.75f, -0.4f, 0.85f, 1.1f, -32f);
            paint.Box(-1.45f, 0.1f, -1.1f, 1f, 0.1f, 1f, 0f, -22f); // Fallen flat.
            paint.Box(1.4f, 0.1f, -1.2f, 1.2f, 0.12f, 0.45f, 0f, 33f);
            dark.Box(0.2f, 0.1f, -1.25f, 0.55f, 0.18f, 0.35f, 0f, -40f);
        }
        Save("Roadblock", stage, paint, dark, steel);
    }

    private static void Plate(Shape paint, Shape rivets, float x, float y, float z, float width, float height, float roll)
    {
        paint.Box(x, y, z, width, height, 0.14f, roll);
        Quaternion turn = Quaternion.Euler(0f, 0f, roll);
        for (int i = -1; i <= 1; i++)
        {
            Vector3 at = new Vector3(x, y, z) + turn * new Vector3(Mathf.Sign(x) * (width * 0.5f - 0.14f), i * (height * 0.5f - 0.15f), -0.09f);
            rivets.Box(at.x, at.y, at.z, 0.12f, 0.12f, 0.08f, roll + 45f);
        }
    }

    // Hangs from its top edge, so growing downward unrolls it. 4 wide and 3 tall.
    private static void Shutter()
    {
        const float WIDTH = 4f, HEIGHT = 3f;
        const int SLATS = 9;
        Shape slats = new Shape(), frame = new Shape(), bolts = new Shape();
        float slat = HEIGHT / SLATS;
        for (int i = 0; i < SLATS; i++) slats.Box(0f, -(i + 0.5f) * slat, i % 2 == 0 ? 0f : 0.06f, WIDTH, slat, 0.1f);
        for (int side = -1; side <= 1; side += 2)
        {
            frame.Box(side * (WIDTH * 0.5f - 0.1f), -HEIGHT * 0.5f, -0.05f, 0.24f, HEIGHT, 0.16f);
            frame.Box(0f, -HEIGHT * 0.5f + side * (HEIGHT * 0.5f - 0.11f), -0.05f, WIDTH, 0.24f, 0.17f);
            bolts.Box(side * 1.72f, -0.28f, -0.17f, 0.3f, 0.3f, 0.14f, 45f);
            bolts.Box(side * 1.72f, 0.28f - HEIGHT, -0.17f, 0.3f, 0.3f, 0.14f, 45f);
        }
        frame.Box(0f, -HEIGHT * 0.5f, -0.08f, WIDTH, 0.3f, 0.12f); // The bar the lock hangs on.
        frame.Box(0f, -HEIGHT * 0.5f, -0.12f, 1.5f, 1.5f, 0.12f);
        ReadabilityArtGenerator.SaveMesh("Gate_Shutter", Shape.Join(slats, frame, bolts));
    }

    private static void Save(string name, int stage, Shape paint, params Shape[] trim)
    {
        ReadabilityArtGenerator.SaveMesh($"Gate_{name}{stage}_Paint", Shape.Join(paint));
        ReadabilityArtGenerator.SaveMesh($"Gate_{name}{stage}_Trim", Shape.Join(trim));
    }

    /// <summary>Flat-shaded solids collected into one part of a mesh.</summary>
    private class Shape
    {
        private readonly List<Vector3> points = new List<Vector3>();
        private readonly List<Vector3> normals = new List<Vector3>();

        // Roll tilts it as the squad sees it. Yaw turns it on the ground.
        public void Box(float x, float y, float z, float width, float height, float depth, float roll = 0f, float yaw = 0f)
        {
            Vector3 center = new Vector3(x, y, z), half = new Vector3(width, height, depth) * 0.5f;
            Quaternion turn = Quaternion.Euler(0f, yaw, roll);
            for (int axis = 0; axis < 3; axis++)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 Corner(int u, int v)
                    {
                        Vector3 corner = Vector3.zero;
                        corner[axis] = side * half[axis];
                        corner[(axis + 1) % 3] = u * half[(axis + 1) % 3];
                        corner[(axis + 2) % 3] = v * half[(axis + 2) % 3];
                        return center + turn * corner;
                    }
                    Quad(Corner(-1, -1), Corner(1, -1), Corner(1, 1), Corner(-1, 1), center);
                }
            }
        }

        // A stuffed sack: eight-sided, and narrower at both ends.
        public void Bag(float x, float y, float z, float roll, float yaw = 0f)
        {
            const int SIDES = 8;
            Vector3 center = new Vector3(x, y, z);
            Quaternion turn = Quaternion.Euler(0f, yaw, roll);
            float[] along = { -0.43f, -0.3f, 0.3f, 0.43f }, thickness = { 0.55f, 1f, 1f, 0.55f };
            Vector3 Point(int ring, int side)
            {
                float angle = (side + 0.5f) * 2f * Mathf.PI / SIDES;
                return center + turn * new Vector3(along[ring], Mathf.Sin(angle) * 0.2f * thickness[ring], Mathf.Cos(angle) * 0.3f * thickness[ring]);
            }
            for (int side = 0; side < SIDES; side++)
            {
                for (int ring = 0; ring < 3; ring++) Quad(Point(ring, side), Point(ring + 1, side), Point(ring + 1, side + 1), Point(ring, side + 1), center);
            }
            for (int ring = 0; ring < 4; ring += 3)
            {
                for (int side = 1; side < SIDES - 1; side += 2) Quad(Point(ring, 0), Point(ring, side), Point(ring, side + 1), Point(ring, side + 2), center);
            }
        }

        // Turned so it faces away from the middle of its solid.
        private void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 center)
        {
            Vector3 normal = Vector3.Cross(b - a, c - a).normalized;
            if (Vector3.Dot(normal, (a + b + c + d) * 0.25f - center) < 0f)
            {
                (b, d) = (d, b);
                normal = -normal;
            }
            points.AddRange(new[] { a, b, c, d });
            for (int i = 0; i < 4; i++) normals.Add(normal);
        }

        /// <summary>One mesh, with a material slot for each shape.</summary>
        public static Mesh Join(params Shape[] shapes)
        {
            var allPoints = new List<Vector3>();
            var allNormals = new List<Vector3>();
            var parts = new List<List<int>>();
            foreach (Shape shape in shapes)
            {
                var triangles = new List<int>();
                for (int i = 0; i < shape.points.Count; i += 4)
                {
                    int first = allPoints.Count + i;
                    triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
                }
                allPoints.AddRange(shape.points);
                allNormals.AddRange(shape.normals);
                parts.Add(triangles);
            }
            var mesh = new Mesh();
            mesh.SetVertices(allPoints);
            mesh.SetNormals(allNormals);
            mesh.SetUVs(0, allPoints.ConvertAll(_ => Vector2.zero));
            mesh.subMeshCount = parts.Count;
            for (int i = 0; i < parts.Count; i++) mesh.SetTriangles(parts[i], i);
            return mesh;
        }
    }
}
