using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// The corner button for the active skill: a painted face in a steel ring that fills with light as the skill recharges.
/// Fires on touch down, because waiting for release feels late. Only shows what SpecialistSquad tells it. The picture and
/// the paint can be changed, so it can stand for any skill.
/// </summary>
public class SkillButton : MonoBehaviour, IPointerDownHandler
{
    [Tooltip("The steel ring. Also catches the touch.")]
    [SerializeField] private Image background;
    [Tooltip("The light in the ring, which grows as the skill recharges.")]
    [SerializeField] private Image cooldownFill;
    [SerializeField] private TextMeshProUGUI label;

    public event Action Pressed;

    public void OnPointerDown(PointerEventData eventData) => Pressed?.Invoke();

#if SWARM_SIM
    public void ShowCooldown(float secondsLeft, float cooldown) { }
    public void ShowTooEarly() { }
    public void ShowReset() { }
#else
    private const string PATH = "UI/Skill";
    private const float MAX_STEP = 1f / 30f;

    // How deep the face sits. 0 is level with the ring, below 0 stands out.
    private const float PRESSED = 1f;
    private const float WAITING = 0.55f;
    private const float KICKED_UP = -0.75f;
    private const float KNOCK = 0.45f;
    private const float DEPTH_SCALE = 0.09f;
    private const float DEPTH_DROP = 9f;
    private const float SETTLE_SPEED = 13f;

    private const float FLASH_SECONDS = 0.3f;
    private const float FLASH_ALPHA = 0.75f;
    private const float SOFT_FLASH_ALPHA = 0.3f;
    private const float BURST_SECONDS = 0.32f;
    private const float BURST_FROM = 1.15f;
    private const float BURST_TO = 1.9f;
    private const float KNOCK_SECONDS = 0.16f;
    private const float SWEEP_SECONDS = 0.3f;
    private const float PULSES_PER_SECOND = 0.6f;

    private const float ICON_SHARE = 0.46f;
    private const float NUMBER_SIZE = 104f;

    private static readonly Color DEFAULT_PAINT = new Color(0.98f, 0.42f, 0.07f);
    private static readonly Color DARK_PAINT = new Color(0.2f, 0.2f, 0.23f);
    private static readonly Color REFUSED_PAINT = new Color(0.36f, 0.3f, 0.3f);
    private static readonly Color CHARGING_LIGHT = new Color(1f, 0.66f, 0.22f);
    private static readonly Color READY_LIGHT_LOW = new Color(1f, 0.62f, 0.16f);
    private static readonly Color READY_LIGHT_HIGH = new Color(1f, 0.9f, 0.56f);
    private static readonly Color RESET_LIGHT = new Color(0.66f, 0.42f, 1f);
    private static readonly Color DIM_ICON = new Color(1f, 1f, 1f, 0.06f);

    private RectTransform face;
    private CanvasRenderer faceLook;
    private Image icon;
    private CanvasRenderer iconLook;
    private CanvasRenderer lightLook;
    private CanvasRenderer flashLook;
    private RectTransform burst;
    private CanvasRenderer burstLook;
    private CanvasRenderer labelLook;
    private Color paint = DEFAULT_PAINT;

    private int shownSeconds = -1;
    private bool isReady = true;
    private float charge = 1f;
    private float depth;
    private float flashLeft;
    private float burstLeft;
    private float knockLeft;
    private float sweepLeft;
    private float sweepFrom;
    private float glowTime;

    /// <summary>The light the tutorial puts behind this button. The button's own glow rests while it is on.</summary>
    public ButtonGlow TutorialLight { get; set; }

    void Awake()
    {
        background.sprite = Resources.Load<Sprite>(PATH + "Frame");
        background.color = Color.white;
        cooldownFill.sprite = Resources.Load<Sprite>(PATH + "Charge");
        cooldownFill.color = Color.white;
        cooldownFill.fillClockwise = true;
        cooldownFill.fillAmount = 1f;
        lightLook = cooldownFill.canvasRenderer;

        Image faceImage = AddLayer(transform, "Face");
        face = faceImage.rectTransform;
        faceLook = faceImage.canvasRenderer;
        icon = AddLayer(face, "Grenade");
        icon.rectTransform.anchorMin = (0.5f - ICON_SHARE * 0.5f) * Vector2.one;
        icon.rectTransform.anchorMax = (0.5f + ICON_SHARE * 0.5f) * Vector2.one;
        iconLook = icon.canvasRenderer;
        flashLook = AddLayer(face, "Flash").canvasRenderer;
        Image burstImage = AddLayer(transform, "Burst");
        burst = burstImage.rectTransform;
        burstLook = burstImage.canvasRenderer;

        label.transform.SetParent(face, false);
        label.enableAutoSizing = false;
        label.fontSize = NUMBER_SIZE;
        label.color = Color.white;
        labelLook = label.canvasRenderer;
        Draw();
    }

    /// <summary>Makes the button stand for another skill.</summary>
    public void SetSkill(Sprite picture, Color color)
    {
        icon.sprite = picture;
        paint = color;
    }

    private static Image AddLayer(Transform parent, string name)
    {
        var layer = MenuFactory.FullScreen(parent, name).gameObject.AddComponent<Image>();
        layer.sprite = Resources.Load<Sprite>(PATH + name);
        layer.raycastTarget = false;
        return layer;
    }

    /// <summary>Called every frame of the run.</summary>
    public void ShowCooldown(float secondsLeft, float cooldown)
    {
        bool isNowReady = secondsLeft <= 0f;
        charge = 1f - Mathf.Clamp01(secondsLeft / cooldown);
        if (isReady && !isNowReady) ShowPressed();
        else if (!isReady && isNowReady && sweepLeft <= 0f) ShowReady();
        isReady = isNowReady;

        int seconds = Mathf.CeilToInt(secondsLeft);
        if (seconds == shownSeconds) return;
        shownSeconds = seconds;
        if (seconds > 0) label.SetText("{0}", seconds);
    }

    /// <summary>The skill was asked for before it was ready.</summary>
    public void ShowTooEarly()
    {
        if (knockLeft > 0f) return;
        knockLeft = KNOCK_SECONDS;
        AudioManager.Play(SoundId.UIClick);
        HapticsManager.Play(HapticCue.Tap);
    }

    /// <summary>A gate made the skill ready at once. The ring runs full before the face comes up.</summary>
    public void ShowReset()
    {
        sweepFrom = isReady ? 0f : charge;
        sweepLeft = SWEEP_SECONDS;
    }

    private void ShowPressed()
    {
        depth = PRESSED;
        burstLeft = BURST_SECONDS;
        flashLeft = sweepLeft = knockLeft = 0f;
        HapticsManager.Play(HapticCue.GateClaimed);
    }

    private void ShowReady()
    {
        depth = KICKED_UP;
        flashLeft = FLASH_SECONDS;
        glowTime = 0f;
    }

    // On real time, so it also comes to rest while the game stands still.
    void Update()
    {
        float step = Mathf.Min(Time.unscaledDeltaTime, MAX_STEP);
        flashLeft = Mathf.Max(0f, flashLeft - step);
        burstLeft = Mathf.Max(0f, burstLeft - step);
        knockLeft = Mathf.Max(0f, knockLeft - step);
        glowTime += step;
        if (sweepLeft > 0f)
        {
            sweepLeft -= step;
            if (sweepLeft <= 0f) ShowReady();
        }
        // Comes to rest without swinging past it.
        depth = Mathf.Lerp(depth, LooksReady ? 0f : WAITING, 1f - Mathf.Exp(-SETTLE_SPEED * step));
        Draw();
    }

    private bool LooksReady => isReady && sweepLeft <= 0f;

    private void Draw()
    {
        float knock = knockLeft / KNOCK_SECONDS;
        float sunk = depth + KNOCK * knock;
        face.localScale = (1f - DEPTH_SCALE * sunk) * Vector3.one;
        face.anchoredPosition = new Vector2(0f, -DEPTH_DROP * sunk);

        bool looksReady = LooksReady;
        faceLook.SetColor(looksReady ? paint : Color.Lerp(DARK_PAINT, REFUSED_PAINT, knock));
        iconLook.SetColor(looksReady ? Color.white : DIM_ICON);
        labelLook.SetAlpha(isReady ? 0f : 1f);

        cooldownFill.fillAmount = sweepLeft > 0f ? Mathf.Lerp(1f, sweepFrom, sweepLeft / SWEEP_SECONDS) : charge;
        lightLook.SetColor(sweepLeft > 0f ? RESET_LIGHT : looksReady ? ReadyLight() : CHARGING_LIGHT);

        float flash = flashLeft / FLASH_SECONDS;
        flashLook.SetAlpha(flash * flash * (GameSettings.IsFlashReduced ? SOFT_FLASH_ALPHA : FLASH_ALPHA));

        float flown = 1f - burstLeft / BURST_SECONDS;
        burst.localScale = Mathf.Lerp(BURST_FROM, BURST_TO, 1f - (1f - flown) * (1f - flown)) * Vector3.one;
        burstLook.SetColor(new Color(1f, 0.8f, 0.45f, burstLeft > 0f ? 1f - flown * flown : 0f));
    }

    private Color ReadyLight()
    {
        if (TutorialLight != null && TutorialLight.IsOn) return READY_LIGHT_HIGH;
        return Color.Lerp(READY_LIGHT_LOW, READY_LIGHT_HIGH, 0.5f + 0.5f * Mathf.Cos(glowTime * PULSES_PER_SECOND * 2f * Mathf.PI));
    }
#endif
}
