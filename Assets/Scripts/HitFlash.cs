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
    private Color? restColor;

    /// <summary>The material's own color, before any tint.</summary>
    public Color MaterialColor => targetRenderer.sharedMaterial.GetColor(BASE_COLOR);

    public void Flash() => Flash(Color.white, HIT_DURATION);

    public void Flash(Color color, float duration)
    {
        Tint(color);
        endTime = Time.time + duration;
        enabled = true;
    }

    /// <summary>Sets the color to return to after a flash. Null means the material's own color.</summary>
    public void SetRestColor(Color? color)
    {
        restColor = color;
        if (!enabled) Tint(restColor);
    }

    void Update()
    {
        if (Time.time >= endTime) enabled = false;
    }

    // Also runs when a pooled object is released mid-flash, so it never respawns white.
    void OnDisable()
    {
        Tint(restColor);
    }

    private void Tint(Color? color)
    {
        if (color == null)
        {
            targetRenderer.SetPropertyBlock(null);
            return;
        }

        if (block == null) block = new MaterialPropertyBlock();
        block.SetColor(BASE_COLOR, color.Value);
        targetRenderer.SetPropertyBlock(block);
    }
}
