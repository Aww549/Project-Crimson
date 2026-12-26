using UnityEngine;

/// <summary>
/// A bank of mist that stands across the road at a fixed place, for the end of a won run. One mesh with soft layers behind each
/// other, the farthest first, so it is a single draw call. In the color of the sector's own fog. A swarm build never makes one.
/// </summary>
public class MistBank : MonoBehaviour
{
#if !SWARM_SIM
    private const string PATH = "Mist/Bank";
    private const int LAYERS = 9;
    private const float DEEP = 26f, HALF_WIDTH = 60f, HIGH = 17f, GATHER_SECONDS = 0.9f;
    private static readonly int SHOWN = Shader.PropertyToID("_MistShown");

    private float elapsed;

    /// <summary>It begins here, and goes on up the road.</summary>
    public static MistBank Create(float z)
    {
        var bank = new GameObject("Mist Bank").AddComponent<MistBank>();
        bank.transform.position = new Vector3(0f, 0f, z);
        bank.gameObject.AddComponent<MeshFilter>().sharedMesh = Build();
        var visual = bank.gameObject.AddComponent<MeshRenderer>();
        visual.sharedMaterial = Resources.Load<Material>(PATH);
        visual.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        visual.receiveShadows = false;
        Shader.SetGlobalFloat(SHOWN, 0f);
        return bank;
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        Shader.SetGlobalFloat(SHOWN, Mathf.SmoothStep(0f, 1f, elapsed / GATHER_SECONDS));
        if (elapsed >= GATHER_SECONDS) enabled = false;
    }

    private static Mesh Build()
    {
        var corners = new Vector3[LAYERS * 4];
        var colors = new Color32[corners.Length];
        var uv = new Vector2[corners.Length];
        var order = new int[LAYERS * 6];
        for (int i = 0; i < LAYERS; i++)
        {
            float depth = 1f - i / (LAYERS - 1f); // The farthest first.
            // Thin at the front, dense at the back. Red only keeps the layers apart.
            Color32 color = new Color(i / (float)LAYERS, 0f, 0f, Mathf.Lerp(0.26f, 0.62f, depth));
            for (int corner = 0; corner < 4; corner++)
            {
                bool isRight = corner == 1 || corner == 2, isTop = corner >= 2;
                corners[i * 4 + corner] = new Vector3(isRight ? HALF_WIDTH : -HALF_WIDTH, isTop ? HIGH * Mathf.Lerp(0.65f, 1f, depth) : 0f, depth * DEEP);
                colors[i * 4 + corner] = color;
                uv[i * 4 + corner] = new Vector2(isRight ? 1f : 0f, isTop ? 1f : 0f);
            }
            int first = i * 4, at = i * 6;
            order[at] = first;
            order[at + 1] = first + 2;
            order[at + 2] = first + 1;
            order[at + 3] = first;
            order[at + 4] = first + 3;
            order[at + 5] = first + 2;
        }
        var mesh = new Mesh { name = "Mist", vertices = corners, colors32 = colors, uv = uv, triangles = order };
        mesh.UploadMeshData(true);
        return mesh;
    }
#endif
}
