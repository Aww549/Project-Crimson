using UnityEngine;

/// <summary>A short visual that returns itself to the pool.</summary>
public class PooledEffect : MonoBehaviour
{
    [SerializeField] private float lifetime = 0.1f;
    [Tooltip("Size at the start, as a fraction of full size.")]
    [Range(0f, 1f)] [SerializeField] private float startScale = 1f;

    [Tooltip("Sinks back to the ground in its second half, which also fades a material that follows the Y scale.")]
    [SerializeField] private bool burnsOut;

    private const float FLATTEST = 0.01f;

    private Renderer visual;
    private Vector3 fullScale = Vector3.one;
    private float startTime;

    void Awake()
    {
        visual = GetComponent<Renderer>();
    }

    public void Play(Vector3 scale, Material material)
    {
        visual.sharedMaterial = material;
        Play(scale);
    }

    public void Play(Vector3 scale)
    {
        fullScale = scale;
        startTime = Time.time;
        transform.localScale = scale * startScale;
    }

    void Update()
    {
        float progress = (Time.time - startTime) / lifetime;
        Vector3 scale = fullScale * Mathf.Lerp(startScale, 1f, progress);
        if (burnsOut) scale.y *= Mathf.Clamp((1f - progress) * 2f, FLATTEST, 1f);
        transform.localScale = scale;
        if (progress >= 1f) PoolManager.Release(gameObject);
    }
}
