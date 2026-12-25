using UnityEngine;

/// <summary>What breaks off: a timber checkpoint, a steel roadblock, or a lock.</summary>
public enum DebrisKind { Planks, Panels, Bolts }

/// <summary>
/// The pieces that fly off a gate. CombatFx owns the only one. A fixed set that reuses the oldest, moved by code
/// alone: they touch nothing, and allocate nothing once built.
/// </summary>
public class GateDebris : MonoBehaviour
{
    private struct Chunk
    {
        public Transform transform;
        public MeshFilter shape;
        public Vector3 velocity;
        public Vector3 spin;
        public float size;
        public float endTime;
    }

    private const int MAX_CHUNKS = 48;
    private const float SECONDS = 0.8f;
    private const float SHRINK_SECONDS = 0.25f;
    private const float GRAVITY = 16f;
    private const float BOUNCE = 0.35f;
    private const float GROUND = 0.1f;

    private readonly Chunk[] chunks = new Chunk[MAX_CHUNKS];
    // Never UnityEngine.Random: spawns share that.
    private readonly System.Random random = new System.Random();
    private int next;

    public static GateDebris Create(Transform parent)
    {
        var debris = new GameObject("GateDebris").AddComponent<GateDebris>();
        debris.transform.SetParent(parent, false);
        for (int i = 0; i < MAX_CHUNKS; i++)
        {
            var chunk = new GameObject("Chunk");
            chunk.transform.SetParent(debris.transform, false);
            debris.chunks[i].transform = chunk.transform;
            debris.chunks[i].shape = chunk.AddComponent<MeshFilter>();
            var view = chunk.AddComponent<MeshRenderer>();
            view.sharedMaterial = FlashPalette.Instance.gateMaterial;
            view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            chunk.SetActive(false);
        }
        debris.enabled = false;
        return debris;
    }

    /// <summary>Throws pieces toward the squad and to both sides, from anywhere within the spread around a point.</summary>
    public void Throw(DebrisKind kind, Vector3 from, Vector3 spread, int count, float force)
    {
        Mesh[] shapes = ShapesOf(kind);
        for (int i = 0; i < count; i++)
        {
            ref Chunk chunk = ref chunks[next];
            next = (next + 1) % MAX_CHUNKS;

            float side = Range(-1f, 1f);
            chunk.size = Range(0.75f, 1.2f);
            chunk.shape.sharedMesh = shapes[random.Next(shapes.Length)];
            chunk.velocity = new Vector3(side * 3.5f, Range(2f, 5.5f), Range(-2f, 3f)) * force;
            chunk.spin = new Vector3(Range(-500f, 500f), Range(-300f, 300f), Range(-500f, 500f));
            chunk.endTime = Time.time + SECONDS * Range(0.75f, 1f);
            chunk.transform.SetPositionAndRotation(from + new Vector3(side * spread.x, Range(-1f, 1f) * spread.y, 0f), Quaternion.Euler(0f, 0f, Range(0f, 180f)));
            chunk.transform.localScale = Vector3.one * chunk.size;
            chunk.transform.gameObject.SetActive(true);
        }
        enabled = true;
    }

    private static Mesh[] ShapesOf(DebrisKind kind)
    {
        FlashPalette palette = FlashPalette.Instance;
        return kind == DebrisKind.Planks ? palette.plankDebris : kind == DebrisKind.Panels ? palette.panelDebris : palette.boltDebris;
    }

    private float Range(float from, float to) => Mathf.Lerp(from, to, (float)random.NextDouble());

    void Update()
    {
        bool isAnyFlying = false;
        for (int i = 0; i < MAX_CHUNKS; i++)
        {
            ref Chunk chunk = ref chunks[i];
            if (chunk.endTime == 0f) continue;
            float left = chunk.endTime - Time.time;
            if (left <= 0f)
            {
                chunk.endTime = 0f;
                chunk.transform.gameObject.SetActive(false);
                continue;
            }

            isAnyFlying = true;
            chunk.velocity.y -= GRAVITY * Time.deltaTime;
            Vector3 position = chunk.transform.position + chunk.velocity * Time.deltaTime;
            if (position.y < GROUND)
            {
                position.y = GROUND;
                chunk.velocity = new Vector3(chunk.velocity.x * 0.6f, -chunk.velocity.y * BOUNCE, chunk.velocity.z * 0.6f);
                chunk.spin *= 0.5f;
            }
            chunk.transform.position = position;
            chunk.transform.Rotate(chunk.spin * Time.deltaTime);
            chunk.transform.localScale = Vector3.one * (chunk.size * Mathf.Clamp01(left / SHRINK_SECONDS));
        }
        enabled = isAnyFlying;
    }
}
