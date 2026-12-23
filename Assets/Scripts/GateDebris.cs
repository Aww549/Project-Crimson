using UnityEngine;

/// <summary>
/// The chunks that fly off a barricade. CombatFx owns the only one. A fixed set that reuses the oldest, moved by code
/// alone: they touch nothing, and allocate nothing once built.
/// </summary>
public class GateDebris : MonoBehaviour
{
    private struct Chunk
    {
        public Transform transform;
        public MeshRenderer renderer;
        public Vector3 velocity;
        public Vector3 spin;
        public Vector3 size;
        public float endTime;
    }

    private const int MAX_CHUNKS = 32;
    private const float SECONDS = 0.8f;
    private const float SHRINK_SECONDS = 0.25f;
    private const float GRAVITY = 16f;
    private const float BOUNCE = 0.35f;
    private const float GROUND = 0.1f;
    private const float HALF_WIDTH = 1.8f;
    private const float LOWEST = 0.5f;
    private const float HIGHEST = 2.2f;

    private readonly Chunk[] chunks = new Chunk[MAX_CHUNKS];
    // Never UnityEngine.Random: spawns share that.
    private readonly System.Random random = new System.Random();
    private int next;

    public static GateDebris Create(Transform parent)
    {
        var debris = new GameObject("GateDebris").AddComponent<GateDebris>();
        debris.transform.SetParent(parent, false);
        Mesh cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        for (int i = 0; i < MAX_CHUNKS; i++)
        {
            var chunk = new GameObject("Chunk");
            chunk.transform.SetParent(debris.transform, false);
            chunk.AddComponent<MeshFilter>().sharedMesh = cube;
            debris.chunks[i].transform = chunk.transform;
            debris.chunks[i].renderer = chunk.AddComponent<MeshRenderer>();
            debris.chunks[i].renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            chunk.SetActive(false);
        }
        debris.enabled = false;
        return debris;
    }

    /// <summary>Throws chunks out of a gate, toward the squad and to both sides.</summary>
    public void Throw(Vector3 gate, Material material, int count, float force)
    {
        for (int i = 0; i < count; i++)
        {
            ref Chunk chunk = ref chunks[next];
            next = (next + 1) % MAX_CHUNKS;

            float side = Range(-1f, 1f);
            chunk.size = new Vector3(Range(0.3f, 0.8f), Range(0.18f, 0.4f), Range(0.12f, 0.25f));
            chunk.velocity = new Vector3(side * 3.5f, Range(2f, 5.5f), Range(-2f, 3f)) * force;
            chunk.spin = new Vector3(Range(-500f, 500f), Range(-300f, 300f), Range(-500f, 500f));
            chunk.endTime = Time.time + SECONDS * Range(0.75f, 1f);
            chunk.renderer.sharedMaterial = material;
            chunk.transform.SetPositionAndRotation(gate + new Vector3(side * HALF_WIDTH, Range(LOWEST, HIGHEST), -0.3f), Quaternion.Euler(0f, 0f, Range(0f, 180f)));
            chunk.transform.localScale = chunk.size;
            chunk.transform.gameObject.SetActive(true);
        }
        enabled = true;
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
            chunk.transform.localScale = chunk.size * Mathf.Clamp01(left / SHRINK_SECONDS);
        }
        enabled = isAnyFlying;
    }
}
