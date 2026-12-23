using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Builds the greybox gate models: a timber checkpoint and a steel roadblock, each intact, damaged and wrecked, and the
/// shutter that closes a locked gate. The painted part of a barricade is its own mesh, because it is the part that gets
/// tinted. The planks or panel that carry the icon hold in every version, so the reward stays readable until the gate breaks.
/// Everything stands on the road and faces the squad, toward negative Z.
/// </summary>
public static class GateMeshes
{
    private const string MATERIAL_FOLDER = "Assets/Materials/";
    public const string SAND = "Gate_Sand_Mat";
    public const string TIMBER = "Gate_Timber_Mat";
    public const string STEEL = "Gate_Steel_Mat";
    public const string DARK_STEEL = "Gate_DarkSteel_Mat";

    // Weathered paint. Every plank and panel takes one of the shades.
    private const string PAINT = "GatePaint";
    private static readonly float[] SHADES = { 0.76f, 0.86f, 0.94f, 1f };

    public static void Generate()
    {
        ReadabilityArtGenerator.SaveSprite(MATERIAL_FOLDER + PAINT, 64, 16, (x, y) => Color.white * SHADES[(int)(x * SHADES.Length)] + new Color(0f, 0f, 0f, 1f));
        var paint = AssetDatabase.LoadAssetAtPath<Texture2D>(MATERIAL_FOLDER + PAINT + ".png");
        SaveMaterial("Green_Gate_Mat", new Color(0.3f, 0.68f, 0.27f), 0.12f, paint);
        SaveMaterial("Blue_Power_Mat", new Color(0.15f, 0.42f, 0.74f), 0.2f, paint);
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

    private static void SaveMaterial(string name, Color color, float smoothness, Texture2D texture = null)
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
        material.SetTexture("_BaseMap", texture);
        EditorUtility.SetDirty(material);
    }

    // Sandbags below, painted planks above. Trim: sand, then timber.
    private static void Checkpoint(int stage)
    {
        Shape paint = new Shape(), sand = new Shape(), timber = new Shape();
        const float ROW1 = 0.95f, ROW2 = 1.37f, ROW3 = 1.79f, ROW4 = 2.21f;
        void Plank(float left, float right, float y, int shade, bool isLeftBroken = false, bool isRightBroken = false)
        {
            // Bare wood shows at both ends. A broken end is ragged.
            const float BARE = 0.14f;
            timber.Box((left + right) * 0.5f, y, -0.2f, right - left, 0.36f, 0.12f);
            paint.Shade = shade;
            paint.Box((left + right) * 0.5f, y, -0.2f, right - left - 2f * BARE, 0.4f, 0.14f);
            if (isLeftBroken) Splinters(left, y, -1f);
            if (isRightBroken) Splinters(right, y, 1f);
        }
        void Splinters(float x, float y, float side)
        {
            timber.Box(x + side * 0.1f, y + 0.09f, -0.2f, 0.42f, 0.11f, 0.1f, side * 7f);
            timber.Box(x + side * 0.04f, y - 0.08f, -0.2f, 0.3f, 0.12f, 0.1f, side * -5f);
        }
        void Loose(float x, float y, float z, float length, int shade, float roll, float yaw = 0f, bool isFlat = false)
        {
            float height = isFlat ? 0.12f : 0.38f, depth = isFlat ? 0.38f : 0.12f;
            timber.Box(x, y, z, length, height * 0.9f, depth * 0.9f, roll, yaw);
            paint.Shade = shade;
            paint.Box(x, y, z, length * 0.72f, height, depth, roll, yaw);
        }

        // The planks are nailed to these, so the ones with the icon hold until the end.
        timber.Box(-0.7f, 1.2f, 0f, 0.2f, 2.4f, 0.26f);
        timber.Box(0.7f, 1.2f, 0f, 0.2f, 2.4f, 0.26f);

        if (stage == 0)
        {
            timber.Box(-1.85f, 1.25f, 0.05f, 0.3f, 2.5f, 0.36f);
            timber.Box(1.85f, 1.25f, 0.05f, 0.3f, 2.5f, 0.36f);
            Plank(-2.1f, 2.05f, ROW4, 1);
            Plank(-2.02f, 2.12f, ROW3, 3);
            Plank(-2.12f, 2.02f, ROW2, 0);
            Plank(-2.04f, 2.1f, ROW1, 2);
            for (int i = 0; i < 5; i++) sand.Bag(-1.68f + i * 0.84f, 0.2f, -0.3f, i % 2 == 0 ? 3f : -3f);
            for (int i = 0; i < 4; i++) sand.Bag(-1.26f + i * 0.84f, 0.54f, -0.26f, i % 2 == 0 ? -3f : 2f);
        }
        else if (stage == 1)
        {
            timber.Box(-1.85f, 1.25f, 0.05f, 0.3f, 2.5f, 0.36f);
            timber.Box(1.88f, 1.2f, 0.05f, 0.3f, 2.4f, 0.36f, -7f);
            Plank(-2.1f, 1.1f, ROW4, 1, false, true);
            Plank(-1.3f, 2.12f, ROW3, 3, true);
            Plank(-2.12f, 1.35f, ROW2, 0, false, true);
            Plank(-2.04f, 2.1f, ROW1, 2);
            Loose(1.7f, 2.02f, -0.24f, 1f, 1, -48f); // Snapped, and hanging from the post.
            Loose(-1.8f, 1.6f, -0.3f, 0.8f, 3, 62f);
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
            Plank(-0.8f, 1.05f, ROW4, 1, true, true);
            Plank(-1.25f, 0.95f, ROW3, 3, true, true);
            Plank(-0.85f, 1.3f, ROW2, 0, true, true);
            Plank(-1.15f, 0.8f, ROW1, 2, true, true);
            Loose(-1.7f, 1.45f, -0.16f, 0.7f, 0, 70f);
            Loose(-1.5f, 0.09f, -1.1f, 1.4f, 3, 0f, -28f, true);
            sand.Bag(-1.68f, 0.2f, -0.3f, 4f);
            sand.Bag(-0.5f, 0.2f, -0.34f, -4f);
            sand.Bag(0.5f, 0.2f, -0.3f, 3f);
            sand.Bag(0.3f, 0.17f, -1.05f, 0f, 48f);
            sand.Bag(1.7f, 0.17f, -0.45f, 0f, -30f);
        }
        Save("Checkpoint", stage, paint, sand, timber);
    }

    // Three painted panels that fill a heavy steel frame. Trim: dark steel, then bare steel.
    private static void Roadblock(int stage)
    {
        Shape paint = new Shape(), dark = new Shape(), steel = new Shape();
        const float SIDE_X = 1.35f, SIDE_WIDTH = 0.96f, MIDDLE_WIDTH = 1.7f, MIDDLE_Y = 1.29f, FRONT = -0.2f;
        void Rivet(float x, float y, float z = FRONT) => steel.Box(x, y, z - 0.09f, 0.11f, 0.11f, 0.07f, 45f);

        dark.Box(0f, 0.18f, 0f, 4.3f, 0.36f, 1f);
        dark.Box(-0.55f, 1.2f, 0.02f, 0.28f, 2.1f, 0.3f); // Hold the middle panel until the end.
        dark.Box(0.55f, 1.2f, 0.02f, 0.28f, 2.1f, 0.3f);
        if (stage < 2) dark.Box(-1.99f, 1.25f, 0f, 0.36f, 2.5f, 0.7f);
        else dark.Box(-2f, 0.95f, 0f, 0.36f, 1.5f, 0.7f, 8f);
        if (stage == 0) dark.Box(1.99f, 1.25f, 0f, 0.36f, 2.5f, 0.7f);
        else if (stage == 1) dark.Box(2.02f, 1.22f, 0f, 0.36f, 2.45f, 0.7f, -5f);
        else dark.Box(1.97f, 0.62f, 0f, 0.36f, 0.9f, 0.7f, -6f);

        paint.Shade = 3;
        if (stage == 0)
        {
            dark.Box(0f, 2.32f, -0.06f, 4.3f, 0.24f, 0.4f);
            for (int side = -1; side <= 1; side += 2) dark.Box(side * 0.86f, MIDDLE_Y, FRONT, 0.06f, 1.8f, 0.08f); // Behind the seams.
            paint.Box(0f, MIDDLE_Y, FRONT, MIDDLE_WIDTH, 1.8f, 0.14f);
            steel.Box(0f, 0.46f, FRONT - 0.075f, MIDDLE_WIDTH, 0.14f, 0.03f); // Paint scraped off along the bottom.
            Panel(paint, steel, -SIDE_X, MIDDLE_Y, FRONT, SIDE_WIDTH, 1.8f, 0f, 1);
            Panel(paint, steel, SIDE_X, MIDDLE_Y, FRONT, SIDE_WIDTH, 1.8f, 0f, 0);
        }
        else if (stage == 1)
        {
            dark.Box(-0.85f, 2.32f, -0.06f, 2.6f, 0.24f, 0.4f);
            dark.Box(1.25f, 2.14f, -0.08f, 1.75f, 0.24f, 0.4f, -15f); // Bent down.
            paint.Box(0f, 1.47f, FRONT, MIDDLE_WIDTH, 1.44f, 0.14f);
            paint.Box(-0.22f, 0.57f, FRONT, 1.26f, 0.36f, 0.14f); // A corner is gone.
            paint.Box(0.62f, 0.62f, FRONT - 0.06f, 0.4f, 0.26f, 0.1f, 28f);
            Panel(paint, steel, -1.36f, 1.12f, -0.34f, SIDE_WIDTH, 1.7f, 14f, 1); // Hanging by one corner.
            Panel(paint, steel, 1.3f, 0.95f, FRONT, SIDE_WIDTH, 1.1f, -4f, 0);
            paint.Box(1.45f, 0.1f, -1.05f, 0.95f, 0.1f, 0.6f, 0f, 27f);
        }
        else
        {
            paint.Box(0.1f, 1.97f, FRONT, 1.42f, 0.44f, 0.14f);
            paint.Box(0f, 1.37f, FRONT, MIDDLE_WIDTH, 0.76f, 0.14f);
            paint.Box(-0.2f, 0.72f, FRONT, 1.05f, 0.54f, 0.14f);
            paint.Box(-0.78f, 1.95f, FRONT - 0.05f, 0.42f, 0.3f, 0.1f, 33f); // Peeled back.
            paint.Box(0.5f, 0.86f, FRONT - 0.05f, 0.5f, 0.28f, 0.1f, 24f);
            dark.Box(-1.55f, 1.86f, -0.05f, 1f, 0.24f, 0.4f, 26f);
            Panel(paint, steel, 1.5f, 0.75f, -0.4f, 0.7f, 1.05f, -32f, 0);
            paint.Shade = 1;
            paint.Box(-1.45f, 0.1f, -1.1f, 1f, 0.1f, 1f, 0f, -22f); // Fallen flat.
            dark.Box(1.4f, 0.1f, -1.2f, 1.2f, 0.14f, 0.45f, 0f, 33f);
        }
        for (int side = -1; side <= 1; side += 2)
        {
            Rivet(side * 0.74f, 1.6f);
            Rivet(side * 0.74f, 1.12f);
            if (stage == 0) Rivet(side * 0.74f, 2.06f);
            if (stage == 0) Rivet(side * 0.74f, 0.64f);
        }
        Save("Roadblock", stage, paint, dark, steel);
    }

    private static void Panel(Shape paint, Shape rivets, float x, float y, float z, float width, float height, float roll, int shade)
    {
        paint.Shade = shade;
        paint.Box(x, y, z, width, height, 0.14f, roll);
        Quaternion turn = Quaternion.Euler(0f, 0f, roll);
        for (int i = -1; i <= 1; i++)
        {
            Vector3 at = new Vector3(x, y, z) + turn * new Vector3(Mathf.Sign(x) * (width * 0.5f - 0.13f), i * (height * 0.5f - 0.15f), -0.09f);
            rivets.Box(at.x, at.y, at.z, 0.11f, 0.11f, 0.07f, roll + 45f);
        }
        Vector3 scrape = new Vector3(x, y, z) + turn * new Vector3(0f, 0.07f - height * 0.5f, -0.075f);
        rivets.Box(scrape.x, scrape.y, scrape.z, width, 0.14f, 0.03f, roll);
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
        private readonly List<Vector2> shades = new List<Vector2>();

        /// <summary>Which shade of paint the next solids get.</summary>
        public int Shade { get; set; }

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
            var shade = new Vector2((Shade + 0.5f) / SHADES.Length, 0.5f);
            for (int i = 0; i < 4; i++)
            {
                normals.Add(normal);
                shades.Add(shade);
            }
        }

        /// <summary>One mesh, with a material slot for each shape.</summary>
        public static Mesh Join(params Shape[] shapes)
        {
            var allPoints = new List<Vector3>();
            var allNormals = new List<Vector3>();
            var allShades = new List<Vector2>();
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
                allShades.AddRange(shape.shades);
                parts.Add(triangles);
            }
            var mesh = new Mesh();
            mesh.SetVertices(allPoints);
            mesh.SetNormals(allNormals);
            mesh.SetUVs(0, allShades);
            mesh.subMeshCount = parts.Count;
            for (int i = 0; i < parts.Count; i++) mesh.SetTriangles(parts[i], i);
            return mesh;
        }
    }
}
