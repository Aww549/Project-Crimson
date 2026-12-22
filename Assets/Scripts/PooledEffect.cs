using UnityEngine;

/// <summary>A short visual that returns itself to the pool.</summary>
public class PooledEffect : MonoBehaviour
{
    [SerializeField] private float lifetime = 0.1f;
    [Tooltip("Size at the start, as a fraction of full size.")]
    [Range(0f, 1f)] [SerializeField] private float startScale = 1f;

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
        transform.localScale = fullScale * Mathf.Lerp(startScale, 1f, progress);
        if (progress >= 1f) PoolManager.Release(gameObject);
    }
}
