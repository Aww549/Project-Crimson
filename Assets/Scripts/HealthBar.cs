#if !SWARM_SIM
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The squad's health on the road, painted on a strip of paper beside a cross. A hit flashes and shakes it, and what was lost stays red for a moment before it drains. Below
/// a third it beats. A blue edge means the shield is up, and it breaks with it. On a canvas of its own, and only moves and tints
/// what is there, so it costs the rest of the HUD nothing.
/// </summary>
public class HealthBar : MonoBehaviour
{
    private const float LOW = 0.3f, BEATS = 1.15f;
    private const float FLASH_SECONDS = 0.22f, SHAKE_SECONDS = 0.32f, SHAKE = 9f;
    private const float LOST_WAIT = 0.4f, LOST_SPEED = 0.7f, GAIN_SPEED = 0.9f, SHINE_SECONDS = 0.7f, SHINE = 70f;
    private const float EDGE = 6f, BREAK_SECONDS = 0.45f, CROSS = 34f, LEFT = 58f;
    private const int SHARDS = 8;
    private static readonly Color LOST = new Color32(196, 34, 24, 255), SHIELD = new Color32(62, 164, 236, 255);
    private static readonly Color FULL = new Color32(104, 176, 84, 255), HALF = new Color32(240, 164, 44, 255), EMPTY = new Color32(222, 66, 44, 255);

    private RectTransform body, fillWindow, lostWindow, shine;
    private CanvasRenderer fill, flash, edge, shineLight;
    private readonly CanvasRenderer[] shards = new CanvasRenderer[SHARDS];
    private readonly RectTransform[] shardPlaces = new RectTransform[SHARDS];
    private float width, height;
    private float health = 1f, shown = 1f, lost = 1f;
    private float sinceHit = 99f, sinceGain = 99f, sinceBreak = 99f;
    private bool hasShield, isSet;

    /// <summary>Fills this place. The text that says how much is left moves in with it.</summary>
    public static HealthBar Create(RectTransform place, TextMeshProUGUI value, Vector2 size)
    {
        var bar = place.gameObject.AddComponent<HealthBar>();
        bar.width = size.x;
        bar.height = size.y;
        bar.Build(place, value);
        return bar;
    }

    private void Build(RectTransform place, TextMeshProUGUI value)
    {
        body = MenuFactory.FullScreen(place, "Body");
        body.gameObject.AddComponent<Canvas>(); // No raycaster: nothing here is touched.
        RectTransform around = MenuFactory.FullScreen(body, "Edge");
        around.offsetMin = Vector2.one * -EDGE;
        around.offsetMax = Vector2.one * EDGE;
        edge = HudPaper.Shape(around, Color.white, HudPaper.ROUND + EDGE).canvasRenderer;
        HudPaper.Sheet(MenuFactory.FullScreen(body, "Paper"));
        width -= 2f * HudPaper.LINE;
        height -= 2f * HudPaper.LINE;
        lostWindow = Window("Lost");
        HudPaper.Shape(Inside(lostWindow), LOST, HudPaper.ROUND - 3f);
        fillWindow = Window("Fill");
        Image paint = MenuFactory.Plate(Inside(fillWindow), HudPaper.PAINT, Color.white);
        fill = paint.canvasRenderer;
        shine = Inside(fillWindow);
        shine.name = "Shine";
        shine.sizeDelta = new Vector2(SHINE, height);
        shineLight = MenuFactory.Plate(shine, null, new Color(1f, 1f, 0.9f, 0.45f)).canvasRenderer;
        // The paint has square ends. The edge of the paper lies over them.
        RectTransform cross = MenuFactory.FullScreen(body, "Cross");
        cross.anchorMin = cross.anchorMax = new Vector2(0f, 0.5f);
        cross.anchoredPosition = new Vector2(35f, 0f);
        cross.sizeDelta = Vector2.one * CROSS;
        MenuFactory.Plate(cross, HudPaper.CROSS, Color.white);
        flash = HudPaper.Shape(MenuFactory.FullScreen(body, "Flash"), Color.white).canvasRenderer;
        for (int i = 0; i < SHARDS; i++)
        {
            RectTransform shard = MenuFactory.FullScreen(body, "Shard");
            shard.anchorMin = shard.anchorMax = Vector2.one * 0.5f;
            shard.sizeDelta = new Vector2(26f, 7f);
            shards[i] = HudPaper.Shape(shard, SHIELD, 3f).canvasRenderer;
            shardPlaces[i] = shard;
        }
        value.transform.SetParent(body, false);
        value.transform.SetAsLastSibling();
        value.rectTransform.anchorMin = Vector2.zero;
        value.rectTransform.anchorMax = Vector2.one;
        value.rectTransform.offsetMin = new Vector2(LEFT, 0f);
        value.rectTransform.offsetMax = new Vector2(-14f, 0f);
        Show();
    }

    // Shows only what lies within its width, so the round ends never squeeze.
    private RectTransform Window(string name)
    {
        RectTransform window = MenuFactory.FullScreen(body, name);
        window.anchorMax = new Vector2(0f, 1f);
        window.pivot = new Vector2(0f, 0.5f);
        window.anchoredPosition = new Vector2(HudPaper.LINE, 0f);
        window.gameObject.AddComponent<RectMask2D>();
        return window;
    }

    private RectTransform Inside(RectTransform window)
    {
        RectTransform rect = MenuFactory.FullScreen(window, "Color");
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 0.5f);
        rect.sizeDelta = new Vector2(width, height);
        return rect;
    }

    /// <summary>From 0 to 1. The first time it is simply there.</summary>
    public void Set(float share)
    {
        if (!isSet) shown = lost = share;
        else if (share < health) sinceHit = 0f;
        else if (share > health) sinceGain = 0f;
        if (share < health) shown = Mathf.Min(shown, share); // What is gone is gone at once. Only the red takes its time.
        isSet = true;
        health = share;
        Show();
    }

    public void SetShield(bool isUp)
    {
        if (hasShield && !isUp) sinceBreak = 0f;
        hasShield = isUp;
        Show();
    }

    void Update()
    {
        float step = Time.deltaTime;
        bool isResting = shown == health && lost == health && health >= LOW && sinceHit > 1f && sinceGain > 1f && sinceBreak > 1f;
        if (isResting) return;
        sinceHit += step;
        sinceGain += step;
        sinceBreak += step;
        shown = Mathf.MoveTowards(shown, health, GAIN_SPEED * step);
        if (lost < shown) lost = shown;
        else if (sinceHit > LOST_WAIT) lost = Mathf.MoveTowards(lost, shown, LOST_SPEED * step);
        Show();
    }

    private void Show()
    {
        fillWindow.sizeDelta = new Vector2(width * shown, -2f * HudPaper.LINE);
        lostWindow.sizeDelta = new Vector2(width * lost, -2f * HudPaper.LINE);
        float beat = health < LOW ? Mathf.Pow(0.5f + 0.5f * Mathf.Sin(Time.time * BEATS * 2f * Mathf.PI), 3f) : 0f;
        Color color = shown > 0.5f ? Color.Lerp(HALF, FULL, (shown - 0.5f) * 2.5f) : Color.Lerp(EMPTY, HALF, (shown - 0.2f) / 0.3f);
        fill.SetColor(Color.Lerp(color, new Color(1f, 0.5f, 0.42f), beat * 0.55f));

        float left = 1f - Mathf.Clamp01(sinceHit / FLASH_SECONDS);
        flash.SetAlpha(left * (GameSettings.IsFlashReduced ? 0.35f : 0.85f));
        float shake = 1f - Mathf.Clamp01(sinceHit / SHAKE_SECONDS);
        body.anchoredPosition = shake <= 0f || GameSettings.IsShakeReduced ? Vector2.zero : new Vector2(Mathf.Sin(sinceHit * 88f), Mathf.Cos(sinceHit * 67f) * 0.6f) * (SHAKE * shake * shake);

        float run = sinceGain / SHINE_SECONDS;
        shineLight.SetAlpha(run < 1f ? 1f : 0f);
        shine.anchoredPosition = new Vector2(Mathf.Lerp(-SHINE, width, run), 0f);

        float breaking = Mathf.Clamp01(sinceBreak / BREAK_SECONDS);
        Color around = hasShield ? SHIELD : EMPTY;
        around.a = hasShield ? 1f : beat * 0.9f;
        edge.SetColor(around);
        for (int i = 0; i < SHARDS; i++)
        {
            shards[i].SetAlpha(breaking < 1f ? 1f - breaking : 0f);
            if (breaking >= 1f) continue;
            float across = (i / 2 + 0.5f) / (SHARDS / 2) - 0.5f, up = i % 2 == 0 ? 1f : -1f;
            shardPlaces[i].anchoredPosition = new Vector2(across * width * (1f + breaking * 0.25f), up * (height * 0.5f + breaking * 34f));
            shardPlaces[i].localRotation = Quaternion.Euler(0f, 0f, (i * 53f % 40f - 20f) * breaking * 2.5f);
        }
    }
}
#endif
