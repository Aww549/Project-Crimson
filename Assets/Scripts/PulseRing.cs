using UnityEngine;

/// <summary>
/// A flat ring that bursts outward over the road and fades. CombatFx owns a fixed set of them and reuses the oldest.
/// The mesh has a radius of 1, so its scale is its radius in meters.
/// </summary>
public class PulseRing : MonoBehaviour
{
    private const float SECONDS = 0.5f;
    private const float START_SHARE = 0.2f;
    private const float HEIGHT = 0.12f; // Just above the lane warnings.
    private static readonly int BASE_COLOR = Shader.PropertyToID("_BaseColor");
    private static MaterialPropertyBlock block;

    [SerializeField] private MeshRenderer ring;

    private Transform anchor;
    private Vector3 position;
    private Color color;
    private float radius;
    private float startTime;

    /// <summary>With an anchor, the position is measured from it and the ring travels along.</summary>
    public void Show(Transform newAnchor, Vector3 newPosition, Color newColor, float newRadius, float delay)
    {
        anchor = newAnchor;
        position = newPosition;
        color = newColor;
        radius = newRadius;
        startTime = Time.time + delay;
        ring.enabled = false;
        gameObject.SetActive(true);
    }

    // Late, so it stays on a squad that moved this frame.
    void LateUpdate()
    {
        float progress = (Time.time - startTime) / SECONDS;
        if (progress < 0f) return;
        if (progress >= 1f)
        {
            gameObject.SetActive(false);
            return;
        }

        float left = 1f - progress;
        Vector3 center = anchor != null ? anchor.position + position : position;
        center.y = HEIGHT;
        transform.position = center;
        float size = radius * Mathf.Lerp(1f, START_SHARE, left * left * left); // Bursts, then settles.
        transform.localScale = new Vector3(size, 1f, size);

        if (block == null) block = new MaterialPropertyBlock();
        color.a = left;
        block.SetColor(BASE_COLOR, color);
        ring.SetPropertyBlock(block);
        ring.enabled = true;
    }
}