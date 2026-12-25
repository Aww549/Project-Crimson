using UnityEngine;

/// <summary>
/// Briefly swaps the materials of a visual for one from the FlashPalette, and can keep one as its resting look.
/// Only ever assigns shared materials, so everything stays in the SRP Batcher and nothing is copied.
/// Only runs while a flash is showing, so leave the component disabled on prefabs.
/// </summary>
public class HitFlash : MonoBehaviour
{
    private const float HIT_DURATION = 0.06f;
    private const float REDUCED_HIT_GAP = 0.3f;
    private const float BOSS_STEP = 1.5f; // Only bosses take longer ones.
    private static readonly int WALK = Shader.PropertyToID("_Walk"), STEP_LENGTH = Shader.PropertyToID("_StepLength");

    [Tooltip("The main part.")]
    [SerializeField] private Renderer targetRenderer;
    [Tooltip("Other parts of the same visual, tinted together with the main one.")]
    [SerializeField] private Renderer[] extraRenderers;

    private Renderer[] parts;
    private Material[][] ownMaterials;
    private FlashState hitState; // The shader may move the limbs, and then the flash must move them the same way.
    private Material[][] tintMaterials; // Reused for every tint, one slot per submesh.

    private FlashState restState;
    private FlashState shownState;
    private float endTime;
    private float nextHitTime;

    /// <summary>The main part's own material, whatever is showing now.</summary>
    public Material Material
    {
        get
        {
            Prepare();
            return ownMaterials[0][0];
        }
    }

    void Awake() => Prepare();

    /// <summary>A bullet landed.</summary>
    public void Flash()
    {
        if (GameSettings.IsFlashReduced)
        {
            if (Time.time < nextHitTime) return;
            nextHitTime = Time.time + REDUCED_HIT_GAP;
        }
        Prepare();
        Flash(hitState, HIT_DURATION);
    }

    public void Flash(FlashState state, float duration)
    {
        Show(state);
        endTime = Time.time + duration;
        enabled = true;
    }

    /// <summary>Sets the look to return to after a flash. None means its own materials.</summary>
    public void SetRest(FlashState state)
    {
        restState = state;
        if (!enabled) Show(state);
    }

    void Update()
    {
        if (Time.time >= endTime) enabled = false;
    }

    // After every flash, and also when a pooled object is released mid-flash, so it never respawns white. The gap between
    // reduced flashes must outlast this.
    void OnDisable()
    {
        Show(restState);
    }

    // On first use, because another script on the same object may ask before Awake has run here.
    private void Prepare()
    {
        if (parts != null || targetRenderer == null) return;

        int extras = extraRenderers != null ? extraRenderers.Length : 0;
        parts = new Renderer[extras + 1];
        ownMaterials = new Material[parts.Length][];
        tintMaterials = new Material[parts.Length][];
        for (int i = 0; i < parts.Length; i++)
        {
            parts[i] = i == 0 ? targetRenderer : extraRenderers[i - 1];
            ownMaterials[i] = parts[i].sharedMaterials;
            tintMaterials[i] = new Material[ownMaterials[i].Length];
        }
        Material own = ownMaterials[0][0];
        bool isWalking = own.HasProperty(WALK) && own.GetFloat(WALK) > 1.5f;
        hitState = !isWalking ? FlashState.Hit : own.GetFloat(STEP_LENGTH) > BOSS_STEP ? FlashState.HitBoss : FlashState.HitWalking;
    }

    private void Show(FlashState state)
    {
        Prepare();
        if (parts == null || state == shownState) return;

        Material tint = state == FlashState.None ? null : FlashPalette.Instance.MaterialFor(state, GameSettings.IsFlashReduced);
        shownState = tint != null ? state : FlashState.None;
        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i] == null) continue; // The scene is closing.
            if (tint == null)
            {
                parts[i].sharedMaterials = ownMaterials[i];
                continue;
            }
            for (int slot = 0; slot < tintMaterials[i].Length; slot++) tintMaterials[i][slot] = tint;
            parts[i].sharedMaterials = tintMaterials[i];
        }
    }
}
