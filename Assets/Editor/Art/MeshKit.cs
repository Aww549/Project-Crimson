using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Builds one low-poly model from beveled boxes, tapered limbs, turned shapes and torn cloth. Bakes occlusion, height,
/// glow and limb weights into the mesh for the Stylized shader. The same calls always give the same mesh.
/// Build in meters, with the feet at 0 and the face toward +Z, then place it with the matrix given to Bake.
/// </summary>
public class MeshKit
{
    private const int AO_RAYS = 40;
    private const float AO_DARKEST = 0.38f;

    private struct Face
    {
        public Vector3 a, b, c;
        public Vector3 normal;
        public Color color;
        public Vector3 glow; // One per corner.
        public Vector4 limb;
        public Vector4 joint; // Bend, pivot height, pivot depth, out of step.
        public Vector3 habit; // Lift, turn, twitch.
        public bool isKept; // From blood.
        public int ground; // For lamplight: the face it lies on, counted from 1.
    }

    /// <summary>In place of a swing: this is held, and tips down instead.</summary>
    public const float HELD = 4f;

    /// <summary>The glow mask of bare skin. The material gives it its color, so paint it white.</summary>
    public const float SKIN = -0.25f;

    /// <summary>For a piece of something larger: the lowest and highest point of the whole, which decide its shading.</summary>
    public Vector2? Heights { get; set; }

    private readonly List<Face> faces = new List<Face>();
    private readonly System.Random random;
    private Color paint = Color.gray;
    private float glow;
    private Vector4 limb, joint;
    private Vector3 habit;
    private Matrix4x4 place = Matrix4x4.identity;

    /// <summary>How much single facets differ in brightness, so large surfaces look worn instead of flat.</summary>
    public float Wear = 0.05f;

    /// <summary>How far away something can be and still darken a corner. More for buildings than for figures.</summary>
    public float ShadeReach = 0.55f;

    /// <summary>Length of one step, as a multiple of what the material says. Long legs and runners take longer steps.</summary>
    public float Pace = 1f;

    /// <summary>For enemies, which carry joints and habits: how their body moves with each step. Above 0 it sways, in meters, below 0 it rocks back and forth, in radians.</summary>
    public float? Prowl;

    /// <summary>Splash leaves the next shapes alone.</summary>
    public bool StaysClean;

    /// <summary>Moves every group placed with At after this, to reuse a part at another height.</summary>
    public Vector3 Origin;

    public int TriangleCount => faces.Count;

    /// <summary>The color of everything built so far, on average. Large faces count more.</summary>
    public Color Tone
    {
        get
        {
            Color sum = Color.clear;
            float all = 0f;
            foreach (Face face in faces)
            {
                float size = Vector3.Cross(face.b - face.a, face.c - face.a).magnitude;
                sum += face.color * size;
                all += size;
            }
            sum /= Mathf.Max(all, 1e-6f);
            sum.a = 1f;
            return sum;
        }
    }

    public MeshKit(int seed)
    {
        random = new System.Random(seed);
    }

    public float Range(float from, float to) => Mathf.Lerp(from, to, (float)random.NextDouble());

    // What the next shapes get
    #region
    /// <summary>An sRGB color, as in the Inspector.</summary>
    public MeshKit Paint(float r, float g, float b, float glowMask = 0f)
    {
        paint = new Color(r, g, b);
        glow = glowMask;
        return this;
    }

    public MeshKit Paint(Color color, float glowMask = 0f) => Paint(color.r, color.g, color.b, glowMask);

    /// <summary>The next shapes swing around this height while walking. 1 and -1 are opposite legs, 0 stays still.</summary>
    public MeshKit Limb(float swing, float pivotY = 0f, float pivotZ = 0f)
    {
        limb = new Vector4(swing, pivotY, pivotZ, 0f);
        joint = Vector4.zero;
        habit = Vector3.zero;
        return this;
    }

    /// <summary>
    /// Arms and weapon, as everything built since there were this many triangles. The shader lowers them around the shoulders once
    /// the danger is over.
    /// </summary>
    public MeshKit HeldSince(int first)
    {
        for (int i = first; i < faces.Count; i++)
        {
            Face face = faces[i];
            face.limb = new Vector4(HELD, 1.38f, 0.03f, 0f);
            faces[i] = face;
        }
        return this;
    }

    /// <summary>Nobody holds it anymore, so it stays as it is.</summary>
    public MeshKit PutDown()
    {
        for (int i = 0; i < faces.Count; i++)
        {
            Face face = faces[i];
            if (face.limb.x == HELD) face.limb = Vector4.zero;
            faces[i] = face;
        }
        return this;
    }

    /// <summary>
    /// What the limb does beyond swinging: how far out of step it is, how far it lifts forward in a lunge, how far it turns to
    /// the sides, and how much it twitches. All in radians.
    /// </summary>
    public MeshKit Habit(float outOfStep, float lift = 0f, float turn = 0f, float twitch = 0f)
    {
        joint.w = outOfStep;
        habit = new Vector3(lift, turn, twitch);
        return this;
    }

    /// <summary>The next shapes also bend around this second point: a forearm, a shin, a jaw. Above 0 bends forward.</summary>
    public MeshKit Joint(float bend, float pivotY, float pivotZ)
    {
        joint = new Vector4(bend, pivotY, pivotZ, joint.w);
        return this;
    }

    /// <summary>Moves and turns the next shapes as a group.</summary>
    public MeshKit At(Vector3 position, Vector3 angles = default)
    {
        place = Matrix4x4.TRS(Origin + position, Quaternion.Euler(angles), Vector3.one);
        return this;
    }

    /// <summary>Where a point of the group ends up in the model, for Push.</summary>
    public Vector3 ToWorld(Vector3 point) => place.MultiplyPoint3x4(point);

    public Vector3 ToWorldDirection(Vector3 direction) => place.MultiplyVector(direction);
    #endregion

    // Shapes
    #region
    /// <summary>A box with every edge cut. The top can be narrower or wider than the bottom, and pushed off center.</summary>
    public MeshKit Box(Vector3 center, Vector3 size, float bevel, Vector3 angles = default, float topX = 1f, float topZ = 1f, Vector2 lean = default)
    {
        Matrix4x4 turn = Matrix4x4.TRS(center, Quaternion.Euler(angles), Vector3.one);
        Vector3 half = size * 0.5f;
        bevel = Mathf.Min(bevel, Mathf.Min(half.x, Mathf.Min(half.y, half.z)) * 0.9f);

        Vector3[] Ring(float y, float inset)
        {
            float share = Mathf.InverseLerp(-half.y, half.y, y);
            float x = half.x * Mathf.Lerp(1f, topX, share) - inset, z = half.z * Mathf.Lerp(1f, topZ, share) - inset;
            Vector2 shift = lean * share;
            float cut = inset > 0f ? 0f : bevel;
            // Four corners at the caps, eight around the sides, so caps stay cheap.
            if (cut == 0f) return Move(turn, new Vector3(shift.x + x, y, shift.y + z), new Vector3(shift.x + x, y, shift.y + z), new Vector3(shift.x - x, y, shift.y + z), new Vector3(shift.x - x, y, shift.y + z),
                new Vector3(shift.x - x, y, shift.y - z), new Vector3(shift.x - x, y, shift.y - z), new Vector3(shift.x + x, y, shift.y - z), new Vector3(shift.x + x, y, shift.y - z));
            return Move(turn, new Vector3(shift.x + x, y, shift.y + z - cut), new Vector3(shift.x + x - cut, y, shift.y + z), new Vector3(shift.x - x + cut, y, shift.y + z), new Vector3(shift.x - x, y, shift.y + z - cut),
                new Vector3(shift.x - x, y, shift.y - z + cut), new Vector3(shift.x - x + cut, y, shift.y - z), new Vector3(shift.x + x - cut, y, shift.y - z), new Vector3(shift.x + x, y, shift.y - z + cut));
        }
        return Loft(false, Ring(-half.y, bevel), Ring(-half.y + bevel, 0f), Ring(half.y - bevel, 0f), Ring(half.y, bevel));
    }

    /// <summary>A cheap box for small parts: only the top edges are cut, and nobody sees that it has no bottom.</summary>
    public MeshKit Brick(Vector3 center, Vector3 size, float bevel, Vector3 angles = default, float topX = 1f, float topZ = 1f, Vector2 lean = default)
    {
        Matrix4x4 turn = Matrix4x4.TRS(center, Quaternion.Euler(angles), Vector3.one);
        Vector3[] Ring(float y, float share, float inset)
        {
            float x = size.x * 0.5f * Mathf.Lerp(1f, topX, share) - inset, z = size.z * 0.5f * Mathf.Lerp(1f, topZ, share) - inset;
            Vector2 shift = lean * share;
            return Move(turn, new Vector3(shift.x + x, y, shift.y + z), new Vector3(shift.x - x, y, shift.y + z), new Vector3(shift.x - x, y, shift.y - z), new Vector3(shift.x + x, y, shift.y - z));
        }
        float half = size.y * 0.5f;
        bevel = Mathf.Min(bevel, Mathf.Min(size.x, Mathf.Min(size.y, size.z)) * 0.4f);
        return Loft(false, false, true, Ring(-half, 0f, 0f), Ring(half - bevel, 1f, 0f), Ring(half, 1f, bevel));
    }

    /// <summary>A tapered limb whose ends are hidden inside other parts.</summary>
    public MeshKit Bone(Vector3 from, Vector3 to, float fromRadius, float toRadius, int sides = 5)
    {
        Quaternion turn = Quaternion.FromToRotation(Vector3.up, to - from);
        Vector3[] Ring(Vector3 center, float radius)
        {
            var ring = new Vector3[sides];
            for (int i = 0; i < sides; i++)
            {
                float angle = (i + 0.5f) * 2f * Mathf.PI / sides;
                ring[i] = center + turn * new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
            }
            return ring;
        }
        return Loft(false, false, false, Ring(from, fromRadius), Ring(to, toRadius));
    }

    /// <summary>A tapered limb with rounded ends. Flat is how deep it is compared to its width.</summary>
    public MeshKit Tube(Vector3 from, Vector3 to, float fromRadius, float toRadius, int sides = 6, float flat = 1f, bool isSmooth = false, float middle = 0f)
    {
        Quaternion turn = Quaternion.FromToRotation(Vector3.up, to - from);
        float length = (to - from).magnitude;
        Vector3[] Ring(float along, float radius)
        {
            var ring = new Vector3[sides];
            for (int i = 0; i < sides; i++)
            {
                float angle = (i + 0.5f) * 2f * Mathf.PI / sides;
                ring[i] = from + turn * new Vector3(Mathf.Cos(angle) * radius, along, Mathf.Sin(angle) * radius * flat);
            }
            return ring;
        }
        var rings = new List<Vector3[]> { Ring(-fromRadius * 0.25f, fromRadius * 0.6f), Ring(fromRadius * 0.2f, fromRadius) };
        if (middle > 0f) rings.Add(Ring(length * 0.45f, middle));
        rings.Add(Ring(length - toRadius * 0.2f, toRadius));
        rings.Add(Ring(length + toRadius * 0.25f, toRadius * 0.6f));
        return Loft(isSmooth, rings.ToArray());
    }

    /// <summary>Turned around its own Y axis. Each point of the profile is a radius and a height, from the bottom up.</summary>
    public MeshKit Lathe(Vector3 center, Vector3 angles, Vector3 stretch, int sides, bool isSmooth, params Vector2[] profile)
    {
        Matrix4x4 turn = Matrix4x4.TRS(center, Quaternion.Euler(angles), stretch);
        var rings = new Vector3[profile.Length][];
        for (int i = 0; i < profile.Length; i++)
        {
            rings[i] = new Vector3[sides];
            for (int side = 0; side < sides; side++)
            {
                float angle = (side + 0.5f) * 2f * Mathf.PI / sides;
                rings[i][side] = turn.MultiplyPoint3x4(new Vector3(Mathf.Cos(angle) * profile[i].x, profile[i].y, Mathf.Sin(angle) * profile[i].x));
            }
        }
        return Loft(isSmooth, rings);
    }

    /// <summary>A ragged edge of cloth hanging from a ring, seen from both sides.</summary>
    public MeshKit Tatters(Vector3 center, float radiusX, float radiusZ, float drop, int flaps, float flare = 1.12f, float missing = 0.15f)
    {
        for (int i = 0; i < flaps; i++)
        {
            if (Range(0f, 1f) < missing) continue;
            float a = i * 2f * Mathf.PI / flaps, b = (i + 1.08f) * 2f * Mathf.PI / flaps, middle = Mathf.Lerp(a, b, Range(0.25f, 0.75f));
            Vector3 On(float angle, float reach, float down) => center + new Vector3(Mathf.Cos(angle) * radiusX * reach, -down, Mathf.Sin(angle) * radiusZ * reach);
            float length = drop * Range(0.45f, 1.15f);
            Vector3 left = On(a, 1f, 0f), right = On(b, 1f, 0f), tip = On(middle, flare, length), side = On(Mathf.Lerp(b, middle, 0.35f), flare * 0.98f, length * Range(0.35f, 0.7f));
            Vector3 outward = (left + right) * 0.5f - center;
            Triangle(left, right, side, outward, true);
            Triangle(left, side, tip, outward, true);
        }
        return this;
    }

    /// <summary>One flat piece, such as a patch or a wound. Facing decides which side is seen.</summary>
    public MeshKit Patch(Vector3 facing, params Vector3[] corners)
    {
        for (int i = 1; i < corners.Length - 1; i++) Triangle(corners[0], corners[i], corners[i + 1], facing, false);
        return this;
    }

    /// <summary>Joins rings that all have the same number of points, and closes both ends.</summary>
    public MeshKit Loft(bool isSmooth, params Vector3[][] rings) => Loft(isSmooth, true, true, rings);

    private MeshKit Loft(bool isSmooth, bool hasBottom, bool hasTop, params Vector3[][] rings)
    {
        int first = faces.Count, sides = rings[0].Length;
        Vector3 middle = Vector3.zero;
        foreach (Vector3[] ring in rings) middle += Average(ring) / rings.Length;

        for (int r = 0; r < rings.Length - 1; r++)
        {
            Vector3 axis = (Average(rings[r]) + Average(rings[r + 1])) * 0.5f;
            Color shade = paint;
            for (int i = 0; i < sides; i++)
            {
                int next = (i + 1) % sides;
                paint = Worn(shade);
                Vector3 outward = (rings[r][i] + rings[r][next] + rings[r + 1][i] + rings[r + 1][next]) * 0.25f - axis;
                // A nearly flat band faces along the axis, not away from it.
                Vector3 along = Average(rings[r + 1]) - Average(rings[r]);
                float narrower = Radius(rings[r]) - Radius(rings[r + 1]);
                if (along.sqrMagnitude > 1e-8f) outward = outward.normalized * along.magnitude + along.normalized * narrower;
                Triangle(rings[r][i], rings[r][next], rings[r + 1][next], outward, false);
                Triangle(rings[r][i], rings[r + 1][next], rings[r + 1][i], outward, false);
            }
            paint = shade;
        }
        Vector3 down = Average(rings[0]) - Average(rings[1]), up = Average(rings[rings.Length - 1]) - Average(rings[rings.Length - 2]);
        if (hasBottom) Cap(rings[0], down.sqrMagnitude > 1e-8f ? down : Average(rings[0]) - middle);
        if (hasTop) Cap(rings[rings.Length - 1], up.sqrMagnitude > 1e-8f ? up : Average(rings[rings.Length - 1]) - middle);

        if (isSmooth) Smooth(first);
        return this;
    }

    private void Cap(Vector3[] ring, Vector3 facing)
    {
        for (int i = 1; i < ring.Length - 1; i++) Triangle(ring[0], ring[i], ring[i + 1], facing, false);
    }

    // Unity gives up on normalizing the cross of a very small triangle, such as the tip of a curl. A normal of zero breaks the
    // light on it, and the bloom makes a white ball of that.
    private static Vector3 Facing(Vector3 cross) => cross.magnitude > 1e-5f ? cross.normalized : (cross * 1e5f).normalized;

    private void Triangle(Vector3 a, Vector3 b, Vector3 c, Vector3 outward, bool isTwoSided)
    {
        a = place.MultiplyPoint3x4(a);
        b = place.MultiplyPoint3x4(b);
        c = place.MultiplyPoint3x4(c);
        outward = place.MultiplyVector(outward);
        Vector3 cross = Vector3.Cross(b - a, c - a);
        if (cross.sqrMagnitude < 1e-12f) return; // Two corners fell together.
        if (Vector3.Dot(cross, outward) < 0f)
        {
            (b, c) = (c, b);
            cross = -cross;
        }
        var face = new Face { a = a, b = b, c = c, normal = Facing(cross), color = paint, glow = Vector3.one * glow, limb = limb, joint = joint, habit = habit, isKept = StaysClean };
        faces.Add(face);
        if (!isTwoSided) return;
        face.b = c;
        face.c = b;
        face.normal = -face.normal;
        face.color = paint * 0.6f;
        faces.Add(face);
    }

    /// <summary>
    /// Lamplight on the ground that is already built, in world space. It keeps the colors underneath and fades out toward its
    /// edge, so there is no disc to see.
    /// </summary>
    public MeshKit Lamplight(Vector3 center, float radius, float mask)
    {
        const int RINGS = 5, SIDES = 14;
        const float LIFT = 0.02f;
        int built = faces.Count;

        // The highest ground at this spot, up to knee height above the center.
        int Under(Vector3 at, out float height)
        {
            int found = -1;
            height = center.y;
            float best = float.MinValue;
            for (int i = 0; i < built; i++)
            {
                Face face = faces[i];
                if (face.normal.y < 0.7f) continue;
                Vector2 b = new Vector2(face.b.x - face.a.x, face.b.z - face.a.z), c = new Vector2(face.c.x - face.a.x, face.c.z - face.a.z), p = new Vector2(at.x - face.a.x, at.z - face.a.z);
                float area = b.x * c.y - c.x * b.y;
                if (Mathf.Abs(area) < 1e-6f) continue;
                float v = (p.x * c.y - c.x * p.y) / area, w = (b.x * p.y - p.x * b.y) / area;
                if (v < -0.001f || w < -0.001f || v + w > 1.001f) continue;
                float y = face.a.y + v * (face.b.y - face.a.y) + w * (face.c.y - face.a.y);
                if (y > center.y + 0.4f || y < best) continue;
                best = height = y;
                found = i;
            }
            return found;
        }

        Vector3 On(int ring, int side)
        {
            float angle = side * 2f * Mathf.PI / SIDES, reach = radius * ring / RINGS;
            Vector3 at = center + new Vector3(Mathf.Cos(angle) * reach, 0f, Mathf.Sin(angle) * reach);
            Under(at, out float height);
            at.y = height + LIFT;
            return at;
        }

        float Shine(Vector3 at)
        {
            float share = 1f - Mathf.Clamp01(new Vector2(at.x - center.x, at.z - center.z).magnitude / radius);
            return mask * share * share;
        }

        void Add(Vector3 a, Vector3 b, Vector3 c)
        {
            int ground = Under((a + b + c) / 3f, out _);
            if (ground < 0) return;
            if (Vector3.Cross(b - a, c - a).y < 0f) (b, c) = (c, b);
            faces.Add(new Face { a = a, b = b, c = c, normal = faces[ground].normal, color = faces[ground].color, ground = ground + 1, glow = new Vector3(Shine(a), Shine(b), Shine(c)) });
        }

        for (int ring = 0; ring < RINGS; ring++)
        {
            for (int side = 0; side < SIDES; side++)
            {
                Add(On(ring, side), On(ring + 1, side), On(ring + 1, side + 1));
                if (ring > 0) Add(On(ring, side), On(ring + 1, side + 1), On(ring, side + 1));
            }
        }
        return this;
    }

    /// <summary>Moves everything built since there were this many triangles.</summary>
    public MeshKit MoveSince(int first, Matrix4x4 by)
    {
        for (int i = first; i < faces.Count; i++) MoveFace(i, by);
        return this;
    }

    private void MoveFace(int index, Matrix4x4 by)
    {
        Face face = faces[index];
        face.a = by.MultiplyPoint3x4(face.a);
        face.b = by.MultiplyPoint3x4(face.b);
        face.c = by.MultiplyPoint3x4(face.c);
        face.normal = by.MultiplyVector(face.normal).normalized;
        faces[index] = face;
        if (!smoothNormals.TryGetValue(index, out Vector3[] normals)) return;
        for (int i = 0; i < normals.Length; i++) normals[i] = by.MultiplyVector(normals[i]).normalized;
    }

    /// <summary>Drops every triangle whose middle does not pass.</summary>
    public MeshKit Keep(System.Predicate<Vector3> passes)
    {
        var kept = new List<Face>();
        var normals = new Dictionary<int, Vector3[]>();
        for (int i = 0; i < faces.Count; i++)
        {
            if (!passes((faces[i].a + faces[i].b + faces[i].c) / 3f)) continue;
            if (smoothNormals.TryGetValue(i, out Vector3[] own)) normals[kept.Count] = own;
            kept.Add(faces[i]);
        }
        faces.Clear();
        faces.AddRange(kept);
        smoothNormals.Clear();
        foreach (KeyValuePair<int, Vector3[]> entry in normals) smoothNormals[entry.Key] = entry.Value;
        return this;
    }

    /// <summary>Lays a standing person on their back, with the middle of the body at 0 and the head toward -Z.</summary>
    public static readonly Matrix4x4 LYING = Matrix4x4.TRS(new Vector3(0f, 0.12f, 0.92f), Quaternion.Euler(-90f, 0f, 0f), Vector3.one);

    public MeshKit Lie() => MoveSince(0, LYING);

    /// <summary>
    /// Sits a standing person down on something 0.42 meters high: thighs forward, shins straight down. Everything that swings
    /// with a leg goes with it.
    /// </summary>
    public MeshKit Sit()
    {
        const float DOWN = SpecialistLooks.SITTING;
        Vector3 hip = new Vector3(0f, 0.9f, 0f), knee = new Vector3(0f, 0.5f, 0.04f);
        Matrix4x4 lower = Matrix4x4.Translate(Vector3.down * DOWN);
        Matrix4x4 thigh = lower * Matrix4x4.Translate(hip) * Matrix4x4.Rotate(Quaternion.Euler(-82f, 0f, 0f)) * Matrix4x4.Translate(-hip);
        Matrix4x4 shin = Matrix4x4.Translate(thigh.MultiplyPoint3x4(knee) - knee);
        for (int i = 0; i < faces.Count; i++)
        {
            Face face = faces[i];
            float height = (face.a.y + face.b.y + face.c.y) / 3f;
            MoveFace(i, face.limb.x == 0f || face.limb.x == HELD ? lower : height > 0.56f ? thigh : shin);
            face = faces[i];
            face.limb = Vector4.zero;
            faces[i] = face;
        }
        return this;
    }

    /// <summary>
    /// The light of a lamp on everything that is already built, strongest where it faces the lamp. For rooms the sun does not
    /// reach. The material has to glow in the mesh's own color.
    /// </summary>
    public MeshKit LampLit(Vector3 lamp, float reach, float mask)
    {
        for (int i = 0; i < faces.Count; i++)
        {
            Face face = faces[i];
            float Shine(Vector3 at)
            {
                Vector3 way = lamp - at;
                float share = 1f - Mathf.Clamp01(way.magnitude / reach), facing = Mathf.Clamp01(0.25f + 0.75f * Vector3.Dot(face.normal, way.normalized));
                return mask * share * share * facing;
            }
            face.glow += new Vector3(Shine(face.a), Shine(face.b), Shine(face.c));
            faces[i] = face;
        }
        return this;
    }

    /// <summary>Splashes a color over everything near a point that is already built, with a ragged edge. Leaves what glows alone.</summary>
    public MeshKit Splash(Vector3 at, float reach, Color color, float cover = 0.92f)
    {
        for (int i = 0; i < faces.Count; i++)
        {
            Face face = faces[i];
            float distance = ((face.a + face.b + face.c) / 3f - at).magnitude;
            if (face.isKept || face.glow.x > 0f || distance > reach * Range(0.55f, 1.1f)) continue;
            face.color = Color.Lerp(face.color, color * Range(0.75f, 1.15f), cover);
            faces[i] = face;
        }
        return this;
    }

    private Color Worn(Color color)
    {
        float shade = 1f + Range(-Wear, Wear);
        return new Color(color.r * shade, color.g * shade, color.b * shade);
    }

    private readonly Dictionary<int, Vector3[]> smoothNormals = new Dictionary<int, Vector3[]>();

    // Rounds the shading over every face of the last shape. Edges sharper than 50 degrees stay hard.
    private void Smooth(int first)
    {
        for (int i = first; i < faces.Count; i++)
        {
            var corners = new[] { faces[i].a, faces[i].b, faces[i].c };
            var normals = new Vector3[3];
            for (int corner = 0; corner < 3; corner++)
            {
                for (int other = first; other < faces.Count; other++)
                {
                    Face face = faces[other];
                    bool isShared = Near(face.a, corners[corner]) || Near(face.b, corners[corner]) || Near(face.c, corners[corner]);
                    if (isShared && Vector3.Dot(face.normal, faces[i].normal) > 0.64f) normals[corner] += face.normal;
                }
                normals[corner].Normalize();
            }
            smoothNormals[i] = normals;
        }
    }

    private static bool Near(Vector3 a, Vector3 b) => (a - b).sqrMagnitude < 1e-8f;

    private static Vector3 Average(Vector3[] ring)
    {
        Vector3 sum = Vector3.zero;
        foreach (Vector3 point in ring) sum += point;
        return sum / ring.Length;
    }

    private static float Radius(Vector3[] ring)
    {
        Vector3 center = Average(ring);
        float sum = 0f;
        foreach (Vector3 point in ring) sum += (point - center).magnitude;
        return sum / ring.Length;
    }

    private static Vector3[] Move(Matrix4x4 turn, params Vector3[] points)
    {
        for (int i = 0; i < points.Length; i++) points[i] = turn.MultiplyPoint3x4(points[i]);
        return points;
    }
    #endregion

    // Baking
    #region
    /// <summary>Pushes every corner near a point, to chip an edge or dent a surface.</summary>
    public MeshKit Push(Vector3 point, float reach, Vector3 by)
    {
        Vector3 Moved(Vector3 corner)
        {
            float share = 1f - Mathf.Clamp01((corner - point).magnitude / reach);
            return corner + by * share;
        }
        for (int i = 0; i < faces.Count; i++)
        {
            Face face = faces[i];
            face.a = Moved(face.a);
            face.b = Moved(face.b);
            face.c = Moved(face.c);
            face.normal = Facing(Vector3.Cross(face.b - face.a, face.c - face.a));
            faces[i] = face;
        }
        return this;
    }

    /// <summary>
    /// One mesh with one material slot. The matrix takes it from meters to the space of its renderer. The mesh is
    /// packed into 36 bytes per corner, 52 for enemies. Scenery never walks, so it leaves out the limbs and takes 28.
    /// </summary>
    public void Bake(Mesh mesh, Matrix4x4 toLocal, bool hasGround, bool isScenery)
    {
        float low = float.MaxValue, high = float.MinValue;
        foreach (Face face in faces)
        {
            low = Mathf.Min(low, Mathf.Min(face.a.y, Mathf.Min(face.b.y, face.c.y)));
            high = Mathf.Max(high, Mathf.Max(face.a.y, Mathf.Max(face.b.y, face.c.y)));
        }

        if (Heights.HasValue) (low, high) = (Heights.Value.x, Heights.Value.y);

        var points = new List<Vector3>();
        var normals = new List<Vector3>();
        var colors = new List<Color>();
        var details = new List<Vector2>();
        var limbs = new List<Vector4>();
        var joints = new List<Vector4>();
        var habits = new List<Vector4>();
        var triangles = new List<int>();
        var shared = new Dictionary<(Vector3, Vector3, Color, float, Vector4, Vector4, Vector3), int>();
        Matrix4x4 turnNormals = toLocal.inverse.transpose; // Or a stretched figure would be lit from the wrong side.
        Dictionary<(Vector3, Vector3), float> occlusion = Occlusion(hasGround ? low : float.NegativeInfinity);

        // Lamplight takes the shade of the ground it lies on, or its edge would show.
        float OpenOnGround(Vector3 point, int index)
        {
            Face face = faces[index];
            Vector2 b = new Vector2(face.b.x - face.a.x, face.b.z - face.a.z), c = new Vector2(face.c.x - face.a.x, face.c.z - face.a.z), p = new Vector2(point.x - face.a.x, point.z - face.a.z);
            float area = b.x * c.y - c.x * b.y;
            float atB = Mathf.Clamp01((p.x * c.y - c.x * p.y) / area), atC = Mathf.Clamp01((b.x * p.y - p.x * b.y) / area), atA = Mathf.Clamp01(1f - atB - atC);
            return (occlusion[(face.a, NormalAt(index, 0))] * atA + occlusion[(face.b, NormalAt(index, 1))] * atB + occlusion[(face.c, NormalAt(index, 2))] * atC) / (atA + atB + atC);
        }

        void Corner(Vector3 point, Vector3 normal, float shine, in Face face)
        {
            var key = (point, normal, face.color, shine, face.limb, face.joint, face.habit);
            if (!shared.TryGetValue(key, out int index))
            {
                float open = face.ground > 0 ? OpenOnGround(point, face.ground - 1) : occlusion[(point, normal)];
                index = points.Count;
                shared[key] = index;
                points.Add(toLocal.MultiplyPoint3x4(point));
                normals.Add(turnNormals.MultiplyVector(normal).normalized);
                Color color = face.color.linear;
                color.a = Mathf.Lerp(open, 1f, shine);
                colors.Add(color);
                details.Add(new Vector2(Mathf.InverseLerp(low, high, point.y), shine));
                Vector3 pivot = toLocal.MultiplyPoint3x4(new Vector3(0f, face.limb.y, face.limb.z));
                // Turned to face the other way, the same swing runs backward.
                float facing = Mathf.Sign(toLocal.MultiplyVector(Vector3.right).x);
                limbs.Add(new Vector4(face.limb.x * facing, pivot.y, pivot.z, Pace));
                Vector3 second = toLocal.MultiplyPoint3x4(new Vector3(0f, face.joint.y, face.joint.z));
                joints.Add(new Vector4(-face.joint.x * facing, second.y, second.z, face.joint.w));
                habits.Add(new Vector4(-face.habit.x * facing, face.habit.y, face.habit.z, Prowl ?? 0f));
            }
            triangles.Add(index);
        }

        for (int i = 0; i < faces.Count; i++)
        {
            Face face = faces[i];
            Corner(face.a, NormalAt(i, 0), face.glow.x, face);
            Corner(face.b, NormalAt(i, 1), face.glow.y, face);
            Corner(face.c, NormalAt(i, 2), face.glow.z, face);
        }

        mesh.Clear();
        mesh.indexFormat = points.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16;
        if (normals.Exists(normal => normal.sqrMagnitude < 0.5f)) Debug.LogError($"{mesh.name} has corners without a normal. They would glow white.");
        if (isScenery)
        {
            var corners = new SceneryCorner[points.Count];
            for (int i = 0; i < corners.Length; i++) corners[i] = new SceneryCorner(points[i], normals[i], colors[i], details[i]);
            mesh.SetVertexBufferParams(corners.Length, SCENERY_LAYOUT);
            mesh.SetVertexBufferData(corners, 0, 0, corners.Length);
        }
        else
        {
            var corners = new FigureCorner[points.Count];
            for (int i = 0; i < corners.Length; i++) corners[i] = new FigureCorner(new SceneryCorner(points[i], normals[i], colors[i], details[i]), limbs[i]);
            if (Prowl.HasValue)
            {
                var enemies = new EnemyCorner[corners.Length];
                for (int i = 0; i < corners.Length; i++) enemies[i] = new EnemyCorner { corner = corners[i], joint = new Half4(joints[i]), habit = new Half4(habits[i]) };
                mesh.SetVertexBufferParams(corners.Length, ENEMY_LAYOUT);
                mesh.SetVertexBufferData(enemies, 0, 0, corners.Length);
            }
            else
            {
                mesh.SetVertexBufferParams(corners.Length, FIGURE_LAYOUT);
                mesh.SetVertexBufferData(corners, 0, 0, corners.Length);
            }
        }
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();
    }

    private static readonly VertexAttributeDescriptor[] SCENERY_LAYOUT =
    {
        new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
        new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4),
        new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.Float16, 4),
        new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float16, 2)
    };

    private static readonly VertexAttributeDescriptor[] FIGURE_LAYOUT =
    {
        SCENERY_LAYOUT[0], SCENERY_LAYOUT[1], SCENERY_LAYOUT[2], SCENERY_LAYOUT[3],
        new VertexAttributeDescriptor(VertexAttribute.TexCoord2, VertexAttributeFormat.Float16, 4)
    };

    private static readonly VertexAttributeDescriptor[] ENEMY_LAYOUT =
    {
        FIGURE_LAYOUT[0], FIGURE_LAYOUT[1], FIGURE_LAYOUT[2], FIGURE_LAYOUT[3], FIGURE_LAYOUT[4],
        new VertexAttributeDescriptor(VertexAttribute.TexCoord3, VertexAttributeFormat.Float16, 4),
        new VertexAttributeDescriptor(VertexAttribute.TexCoord4, VertexAttributeFormat.Float16, 4)
    };

    [StructLayout(LayoutKind.Sequential)]
    private struct Half4
    {
        public ushort x, y, z, w;

        public Half4(Vector4 value)
        {
            x = Mathf.FloatToHalf(value.x);
            y = Mathf.FloatToHalf(value.y);
            z = Mathf.FloatToHalf(value.z);
            w = Mathf.FloatToHalf(value.w);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct EnemyCorner
    {
        public FigureCorner corner;
        public Half4 joint, habit;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct FigureCorner
    {
        public SceneryCorner corner;
        public ushort swing, pivotY, pivotZ, pace;

        public FigureCorner(SceneryCorner corner, Vector4 limb)
        {
            this.corner = corner;
            swing = Mathf.FloatToHalf(limb.x);
            pivotY = Mathf.FloatToHalf(limb.y);
            pivotZ = Mathf.FloatToHalf(limb.z);
            pace = Mathf.FloatToHalf(limb.w);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SceneryCorner
    {
        public Vector3 position;
        public sbyte normalX, normalY, normalZ, normalW;
        public ushort red, green, blue, open;
        public ushort height, glow;

        public SceneryCorner(Vector3 position, Vector3 normal, Color color, Vector2 detail)
        {
            this.position = position;
            normalX = Pack(normal.x);
            normalY = Pack(normal.y);
            normalZ = Pack(normal.z);
            normalW = 0;
            red = Mathf.FloatToHalf(color.r);
            green = Mathf.FloatToHalf(color.g);
            blue = Mathf.FloatToHalf(color.b);
            open = Mathf.FloatToHalf(color.a);
            height = Mathf.FloatToHalf(detail.x);
            glow = Mathf.FloatToHalf(detail.y);
        }

        private static sbyte Pack(float value) => (sbyte)Mathf.RoundToInt(Mathf.Clamp(value, -1f, 1f) * 127f);
    }

    private Vector3 NormalAt(int face, int corner) => smoothNormals.TryGetValue(face, out Vector3[] round) ? round[corner] : faces[face].normal;

    // Every corner once, on all cores. Corners do not depend on each other, so the result is always the same.
    private Dictionary<(Vector3, Vector3), float> Occlusion(float ground)
    {
        var result = new Dictionary<(Vector3, Vector3), float>();
        for (int i = 0; i < faces.Count; i++)
        {
            result[(faces[i].a, NormalAt(i, 0))] = 1f;
            result[(faces[i].b, NormalAt(i, 1))] = 1f;
            result[(faces[i].c, NormalAt(i, 2))] = 1f;
        }
        var corners = new List<(Vector3 point, Vector3 normal)>(result.Keys);
        var open = new float[corners.Count];
        Vector3[] rays = Rays();
        Parallel.For(0, corners.Count, i => open[i] = Openness(corners[i].point, corners[i].normal, rays, ground));
        for (int i = 0; i < open.Length; i++) result[corners[i]] = open[i];
        return result;
    }

    // Evenly spread over the upper half, in a fixed pattern.
    private static Vector3[] Rays()
    {
        var rays = new Vector3[AO_RAYS];
        for (int i = 0; i < AO_RAYS; i++)
        {
            float up = Mathf.Sqrt((i + 0.5f) / AO_RAYS); // More of them straight up, where most light comes from.
            float around = i * 2.399963f, flat = Mathf.Sqrt(1f - up * up);
            rays[i] = new Vector3(Mathf.Cos(around) * flat, Mathf.Sin(around) * flat, up);
        }
        return rays;
    }

    private float Openness(Vector3 point, Vector3 normal, Vector3[] rays, float ground)
    {
        Quaternion turn = Quaternion.FromToRotation(Vector3.forward, normal);
        Vector3 origin = point + normal * 0.012f;
        var near = new List<Face>();
        foreach (Face face in faces)
        {
            Vector3 center = (face.a + face.b + face.c) / 3f;
            float size = Mathf.Max((face.a - center).magnitude, Mathf.Max((face.b - center).magnitude, (face.c - center).magnitude));
            if ((center - origin).magnitude < ShadeReach + size) near.Add(face);
        }

        float blocked = 0f;
        foreach (Vector3 ray in rays)
        {
            Vector3 direction = turn * ray;
            float closest = ShadeReach;
            if (direction.y < 0f) closest = Mathf.Min(closest, Mathf.Max(0f, (ground - origin.y) / direction.y));
            foreach (Face face in near) closest = Mathf.Min(closest, Hit(origin, direction, face));
            blocked += 1f - closest / ShadeReach;
        }
        return Mathf.Lerp(1f, AO_DARKEST, Mathf.Clamp01(blocked / rays.Length * 1.35f));
    }

    private static float Hit(Vector3 origin, Vector3 direction, in Face face)
    {
        Vector3 edge1 = face.b - face.a, edge2 = face.c - face.a, p = Vector3.Cross(direction, edge2);
        float determinant = Vector3.Dot(edge1, p);
        if (determinant > -1e-7f && determinant < 1e-7f) return float.MaxValue;
        float inverse = 1f / determinant;
        Vector3 t = origin - face.a;
        float u = Vector3.Dot(t, p) * inverse;
        if (u < 0f || u > 1f) return float.MaxValue;
        Vector3 q = Vector3.Cross(t, edge1);
        float v = Vector3.Dot(direction, q) * inverse;
        if (v < 0f || u + v > 1f) return float.MaxValue;
        float distance = Vector3.Dot(edge2, q) * inverse;
        return distance > 0f ? distance : float.MaxValue;
    }
    #endregion
}
