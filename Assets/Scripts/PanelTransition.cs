using UnityEngine;

/// <summary>
/// Slides or zooms a panel into place and fades it in whenever it is shown. Purely visual: the panel is live from its
/// first frame, so a quick tap always counts. Runs on real time, because the run-end screen stops the game clock.
/// </summary>
public class PanelTransition : MonoBehaviour
{
    private const float SECONDS = 0.2f;
    private float seconds;
    // Opaque well before it stops moving, so text is readable early.
    private const float FADE_SPEED = 2.2f;
    // A slow frame, such as the one that loads a scene, must not skip the whole move.
    private const float MAX_STEP = 1f / 30f;

    private RectTransform rect;
    private CanvasGroup group;
    private Vector2 restPosition;
    private float startScale;
    private float progress = 1f;

    /// <summary>Where the panel comes from, measured from where it rests.</summary>
    public Vector2 Offset { get; set; }

    /// <summary>A panel with its own full-screen backdrop should zoom from above 1 instead of sliding, or its edges would show.</summary>
    public static PanelTransition Add(GameObject panel, Vector2 offset, float startScale = 1f, float seconds = SECONDS)
    {
        var transition = panel.AddComponent<PanelTransition>();
        transition.Offset = offset;
        transition.startScale = startScale;
        transition.seconds = seconds;
        transition.rect = (RectTransform)panel.transform;
        transition.restPosition = transition.rect.anchoredPosition;
        if (!panel.TryGetComponent(out transition.group)) transition.group = panel.AddComponent<CanvasGroup>();
        if (panel.activeInHierarchy) transition.Play();
        return transition;
    }

    void OnEnable()
    {
        if (rect != null) Play();
    }

    void OnDisable()
    {
        if (rect != null) Place(1f);
    }

    void Update()
    {
        if (progress < 1f) Place(progress + Mathf.Min(Time.unscaledDeltaTime, MAX_STEP) / seconds);
    }

    private void Play() => Place(0f);

    private void Place(float newProgress)
    {
        progress = Mathf.Clamp01(newProgress);
        float left = 1f - progress;
        float remaining = left * left * left * left; // Fast at first, then a soft stop.
        group.alpha = Mathf.Clamp01(progress * FADE_SPEED);
        rect.anchoredPosition = restPosition + Offset * remaining;
        float scale = Mathf.Lerp(1f, startScale, remaining);
        rect.localScale = new Vector3(scale, scale, 1f);
    }
}