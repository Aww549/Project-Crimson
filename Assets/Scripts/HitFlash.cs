using UnityEngine;

/// <summary>
/// Briefly tints a visual without copying its materials.
/// Only runs while a flash is showing, so leave the component disabled on prefabs.
/// </summary>
public class HitFlash : MonoBehaviour
{
    private const float HIT_DURATION = 0.06f;

    // URP's color property. The built-in pipeline's _Color does nothing here.
    private static readonly int BASE_COLOR = Shader.PropertyToID("_BaseColor");
    private static MaterialPropertyBlock block;

    [Tooltip("The main part. Its material is the one the rest of the game reads the color from.")]
    [SerializeField] private Renderer targetRenderer;
    [Tooltip("Other parts of the same visual, tinted together with the main one.")]
    [SerializeField] private Renderer[] extraRenderers;

    private float endTime;
    private Color? restColor;

    /// <summary>The material's own color, before any tint.</summary>
    public Color MaterialColor => targetRenderer.sharedMaterial.GetColor(BASE_COLOR);

    public Material Material => targetRenderer.sharedMaterial;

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
        MaterialPropertyBlock tint = null;
        if (color != null)
        {
            if (block == null) block = new MaterialPropertyBlock();
            block.SetColor(BASE_COLOR, color.Value);
            tint = block;
        }

        targetRenderer.SetPropertyBlock(tint);
        if (extraRenderers == null) return; // Added at runtime, before Unity has filled it in.
        foreach (Renderer part in extraRenderers) part.SetPropertyBlock(tint);
    }
}
