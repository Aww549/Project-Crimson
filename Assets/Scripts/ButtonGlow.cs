using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A warm light that breathes behind the button the player most likely wants next. Purely visual, on real time, and
/// never catches a tap. At most one should be on at a time.
/// </summary>
public class ButtonGlow : MonoBehaviour
{
    public const float WIDE = 90f;
    public const float NARROW = 45f;

    private const string PATH = "UI/ButtonGlow";
    private const float SPRITE_REACH = 90f; // How far the light in the picture reaches past the button.
    private const float MAX_STEP = 1f / 30f;
    private const float PULSES_PER_SECOND = 0.55f;
    private const float PULSE_SCALE = 0.018f;
    private const float ALPHA = 0.5f;
    // On the road the light competes with daylight and zombies.
    private const float DAYLIGHT_ALPHA = 0.95f;
    private const float DAYLIGHT_PULSES_PER_SECOND = 1.1f;
    private const string ROUND_PATH = "UI/ButtonGlowRound";
    private const float ROUND_REACH = 0.4f; // As a share of the button.
    private const float ROUND_PULSE_SCALE = 0.07f;
    private static readonly Color COLOR = new Color(1f, 0.6f, 0.16f);

    private CanvasRenderer light;
    private RectTransform growing;
    private float delay;
    private float alpha = ALPHA;
    private float pulsesPerSecond = PULSES_PER_SECOND;
    private float pulseScale = PULSE_SCALE;
    private float elapsed;
    private bool isOn;

    /// <summary>Starts dark each time it is switched on.</summary>
    public bool IsOn
    {
        get => isOn;
        set
        {
            if (isOn == value) return;
            isOn = value;
            elapsed = 0f;
            Show(0f);
        }
    }

    /// <summary>
    /// Built switched off. Whatever is passed as growing swells with the light. Leave it out for anything that already
    /// changes its own size, as every menu button does.
    /// </summary>
    public static ButtonGlow Behind(RectTransform button, float reach = NARROW, float delay = 0f, RectTransform growing = null)
    {
        ButtonGlow glow = Build(button, PATH, reach, growing);
        var image = glow.GetComponent<Image>();
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = SPRITE_REACH / reach;
        glow.delay = delay;
        return glow;
    }

    /// <summary>Brighter and quicker, for the highway.</summary>
    public ButtonGlow InDaylight()
    {
        alpha = DAYLIGHT_ALPHA;
        pulsesPerSecond = DAYLIGHT_PULSES_PER_SECOND;
        return this;
    }

    /// <summary>For a round button, which swells with the light.</summary>
    public static ButtonGlow BehindRound(RectTransform button)
    {
        ButtonGlow glow = Build(button, ROUND_PATH, button.rect.width * ROUND_REACH, button);
        glow.pulseScale = ROUND_PULSE_SCALE;
        return glow;
    }

    private static ButtonGlow Build(RectTransform button, string path, float reach, RectTransform growing)
    {
        var image = new GameObject("Glow").AddComponent<Image>();
        image.sprite = Resources.Load<Sprite>(path);
        image.color = COLOR;
        image.raycastTarget = false;

        RectTransform rect = image.rectTransform;
        rect.SetParent(button.parent, false);
        rect.SetSiblingIndex(button.GetSiblingIndex()); // Just before it, so it is drawn behind.
        rect.anchorMin = button.anchorMin;
        rect.anchorMax = button.anchorMax;
        rect.pivot = button.pivot;
        rect.offsetMin = button.offsetMin - reach * Vector2.one;
        rect.offsetMax = button.offsetMax + reach * Vector2.one;

        var glow = image.gameObject.AddComponent<ButtonGlow>();
        glow.light = image.canvasRenderer;
        glow.growing = growing;
        glow.Show(0f);
        return glow;
    }

    void Update()
    {
        if (!isOn) return;
        elapsed += Mathf.Min(Time.unscaledDeltaTime, MAX_STEP);
        float beat = Mathf.Max(0f, elapsed - delay) * pulsesPerSecond * 2f * Mathf.PI;
        Show(0.5f - 0.5f * Mathf.Cos(beat));
    }

    private void Show(float strength)
    {
        light.SetAlpha(alpha * strength);
        if (growing != null) growing.localScale = Vector3.one * (1f + pulseScale * strength);
    }
}
