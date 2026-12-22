using UnityEngine;

/// <summary>
/// Briefly tints a renderer without copying its material.
/// Only runs while a flash is showing, so leave the component disabled on prefabs.
/// </summary>
public class HitFlash : MonoBehaviour
{
    private const float HIT_DURATION = 0.06f;

    // URP's color property. The built-in pipeline's _Color does nothing here.
    private static readonly int BASE_COLOR = Shader.PropertyToID("_BaseColor");
    private static MaterialPropertyBlock block;

    [SerializeField] private Renderer targetRenderer;

    private float endTime;

    public void Flash() => Flash(Color.white, HIT_DURATION);

    public void Flash(Color color, float duration)
    {
        if (block == null) block = new MaterialPropertyBlock();

        block.SetColor(BASE_COLOR, color);
        targetRenderer.SetPropertyBlock(block);
        endTime = Time.time + duration;
        enabled = true;
    }

    void Update()
    {
        if (Time.time >= endTime) enabled = false;
    }

    // Also runs when a pooled object is released mid-flash, so it never respawns tinted.
    void OnDisable()
    {
        targetRenderer.SetPropertyBlock(null);
    }
}
