using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// The corner button for the active skill: a canvas pouch. While the skill recharges it is closed, and the seam around it lights
/// up stitch by stitch. Then the flap opens and the thing is there to grab. Fires on touch down, because waiting for release feels
/// late. Only shows what SpecialistSquad tells it. What lies in the pouch can be changed, so it can stand for any skill.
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
    private const string PATH = "UI/Hud/Pouch";
    private const float MAX_STEP = 1f / 30f;

    private const float NUMBER_SIZE = 96f;
    private const float POUCH = 0.86f; // As a share of the button. The cloth it is sewn to takes the rest.
    // How deep it is pushed in. Below 0 it stands out.
    private const float PRESSED = 1f, KICKED_UP = -1f, KNOCK = 0.55f, DEPTH_SCALE = 0.07f, DEPTH_DROP = 7f, SETTLE_SPEED = 11f;
    private const float GRAB_SECONDS = 0.24f, GRAB_HEIGHT = 120f, RISE_SECONDS = 0.22f, RISE = 46f, CLOSES_AFTER = 0.34f;
    private const float LIGHT_SECONDS = 0.45f, KNOCK_SECONDS = 0.18f, SWEEP_SECONDS = 0.3f, PULSES_PER_SECOND = 0.6f;

    private static readonly Color CHARGING_LIGHT = new Color(0.93f, 0.62f, 0.2f), READY_LIGHT_LOW = new Color(1f, 0.72f, 0.24f), READY_LIGHT_HIGH = new Color(1f, 0.93f, 0.66f), RESET_LIGHT = new Color(0.72f, 0.5f, 1f);
    private static readonly Color CLOSED = new Color(0.78f, 0.76f, 0.74f), REFUSED = new Color(0.92f, 0.52f, 0.42f);

    private RectTransform pouch, thing;
    private GameObject back, front, closed;
    private CanvasRenderer closedLook, thingLook, seamLook, lightLook, labelLook;
    private Image thingImage;
    private Color light = READY_LIGHT_LOW;

    private int shownSeconds = -1;
    private bool isReady = true;
    private float charge = 1f, depth;
    private float sincePressed = 99f, sinceReady = 99f, knockLeft, sweepLeft, sweepFrom, glowTime;

    /// <summary>The light the tutorial puts behind this button. The button's own glow rests while it is on.</summary>
    public ButtonGlow TutorialLight { get; set; }

    void Awake()
    {
        lightLook = MenuFactory.Plate(MenuFactory.FullScreen(transform, "Light"), "UI/ButtonGlowRound", new Color(1f, 0.72f, 0.3f)).canvasRenderer;
        lightLook.transform.SetAsFirstSibling();
        ((RectTransform)lightLook.transform).offsetMin = Vector2.one * -60f;
        ((RectTransform)lightLook.transform).offsetMax = Vector2.one * 60f;
        // The object itself only catches the touch. Its picture is a child, so the light lies behind it.
        background.sprite = null;
        background.color = Color.clear;
        AddLayer(transform, "Patch");
        cooldownFill.sprite = Resources.Load<Sprite>(PATH + "Seam");
        cooldownFill.color = Color.white;
        cooldownFill.fillClockwise = true;
        cooldownFill.fillAmount = 1f;
        cooldownFill.transform.SetAsLastSibling();
        seamLook = cooldownFill.canvasRenderer;

        pouch = MenuFactory.FullScreen(transform, "Pouch");
        pouch.anchorMin = Vector2.one * (0.5f - POUCH * 0.5f);
        pouch.anchorMax = Vector2.one * (0.5f + POUCH * 0.5f);
        back = AddLayer(pouch, "Back").gameObject;
        thingImage = AddLayer(pouch, "Grenade");
        thing = thingImage.rectTransform;
        thingLook = thingImage.canvasRenderer;
        front = AddLayer(pouch, "Front").gameObject;
        Image flap = AddLayer(pouch, "Closed");
        closed = flap.gameObject;
        closedLook = flap.canvasRenderer;

        label.transform.SetParent(pouch, false);
        label.transform.SetAsLastSibling();
        label.enableAutoSizing = false;
        label.fontSize = NUMBER_SIZE;
        label.color = HudPaper.LIGHT;
        labelLook = label.canvasRenderer;
        Draw();
    }

    /// <summary>Puts something else into the pouch. The picture has to be as large as the pouch, and the seam lights up in this color.</summary>
    public void SetSkill(Sprite picture, Color color)
    {
        thingImage.sprite = picture;
        light = color;
    }

    private static Image AddLayer(Transform parent, string name) => MenuFactory.Plate(MenuFactory.FullScreen(parent, name), PATH + name, Color.white);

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

    /// <summary>A gate made the skill ready at once. The seam runs full before the pouch opens.</summary>
    public void ShowReset()
    {
        sweepFrom = isReady ? 0f : charge;
        sweepLeft = SWEEP_SECONDS;
    }

    // It is grabbed out of the pouch, which then falls shut.
    private void ShowPressed()
    {
        depth = PRESSED;
        sincePressed = 0f;
        sinceReady = 99f;
        sweepLeft = knockLeft = 0f;
        HapticsManager.Play(HapticCue.GateClaimed);
    }

    private void ShowReady()
    {
        depth = KICKED_UP;
        sinceReady = glowTime = 0f;
        sincePressed = 99f;
    }

    // On real time, so it also comes to rest while the game stands still.
    void Update()
    {
        float step = Mathf.Min(Time.unscaledDeltaTime, MAX_STEP);
        sincePressed += step;
        sinceReady += step;
        knockLeft = Mathf.Max(0f, knockLeft - step);
        glowTime += step;
        if (sweepLeft > 0f)
        {
            sweepLeft -= step;
            if (sweepLeft <= 0f) ShowReady();
        }
        // Comes to rest without swinging past it.
        depth = Mathf.Lerp(depth, 0f, 1f - Mathf.Exp(-SETTLE_SPEED * step));
        Draw();
    }

    private bool LooksReady => isReady && sweepLeft <= 0f;

    private void Draw()
    {
        bool looksReady = LooksReady, isOpen = looksReady || sincePressed < CLOSES_AFTER;
        if (closed.activeSelf == isOpen)
        {
            back.SetActive(isOpen);
            front.SetActive(isOpen);
            closed.SetActive(!isOpen);
            if (!isOpen) depth = 0.5f; // The flap falls.
        }
        float knock = knockLeft / KNOCK_SECONDS, sunk = depth + KNOCK * knock;
        pouch.localScale = (1f - DEPTH_SCALE * sunk) * Vector3.one;
        pouch.anchoredPosition = new Vector2(Mathf.Sin(knock * Mathf.PI * 3f) * 7f * knock, -DEPTH_DROP * sunk);
        closedLook.SetColor(Color.Lerp(CLOSED, REFUSED, knock));

        // Comes up as the pouch opens, and is pulled out when it is used.
        float grabbed = sincePressed / GRAB_SECONDS, risen = Mathf.Clamp01(sinceReady / RISE_SECONDS);
        thingLook.SetAlpha(looksReady ? 1f : isOpen ? 1f - Mathf.Clamp01(grabbed) : 0f);
        float breath = Mathf.Sin(glowTime * PULSES_PER_SECOND * 2f * Mathf.PI) * 2f;
        thing.anchoredPosition = new Vector2(0f, looksReady ? -RISE * (1f - risen) * (1f - risen) + breath : GRAB_HEIGHT * grabbed);
        labelLook.SetAlpha(isReady || isOpen ? 0f : 1f);

        cooldownFill.fillAmount = sweepLeft > 0f ? Mathf.Lerp(1f, sweepFrom, sweepLeft / SWEEP_SECONDS) : charge;
        seamLook.SetColor(sweepLeft > 0f ? RESET_LIGHT : looksReady ? ReadyLight() : CHARGING_LIGHT);
        float lit = 1f - Mathf.Clamp01(sinceReady / LIGHT_SECONDS);
        lightLook.SetAlpha(looksReady ? Mathf.Max(lit * (GameSettings.IsFlashReduced ? 0.4f : 0.9f), 0.2f) : 0f);
    }

    private Color ReadyLight()
    {
        if (TutorialLight != null && TutorialLight.IsOn) return READY_LIGHT_HIGH;
        return Color.Lerp(light, READY_LIGHT_HIGH, 0.5f + 0.5f * Mathf.Cos(glowTime * PULSES_PER_SECOND * 2f * Mathf.PI));
    }
#endif
}
