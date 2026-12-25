using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Confirms a purchase on the card it was made on: the card lights up and settles, and its level text jumps.</summary>
public class PurchaseFlash : MonoBehaviour
{
    private const float SECONDS = 0.45f;
    private const float MAX_STEP = 1f / 30f;
    private const float BRIGHTNESS = 0.6f;
    private const float CARD_KICK = 0.03f;
    private const float TEXT_KICK = 0.4f;
    private static readonly Color COLOR = new Color32(250, 204, 21, 255);

    private Image glow;
    private Transform text;
    private float left;

    /// <summary>Call before the card's buttons are added, so the glow lies under them.</summary>
    public static PurchaseFlash Create(Transform card, Vector2 size)
    {
        var flash = card.gameObject.AddComponent<PurchaseFlash>();
        flash.glow = MenuFactory.Card(card, Vector2.zero, size);
        flash.glow.name = "Glow";
        flash.glow.color = COLOR;
        flash.glow.enabled = false;
        return flash;
    }

    /// <summary>For a card that changes its size.</summary>
    public void FillParent()
    {
        glow.rectTransform.anchorMin = Vector2.zero;
        glow.rectTransform.anchorMax = Vector2.one;
        glow.rectTransform.offsetMin = glow.rectTransform.offsetMax = Vector2.zero;
    }

    /// <summary>The text that jumps. Scaled from its left edge, so it grows into free space.</summary>
    public void SetText(TextMeshProUGUI label)
    {
        RectTransform rect = label.rectTransform;
        if (rect.anchorMin.x == rect.anchorMax.x) rect.anchoredPosition -= new Vector2(rect.sizeDelta.x * rect.pivot.x, 0f); // One that fills its place stays put anyway.
        rect.pivot = new Vector2(0f, rect.pivot.y);
        text = rect;
    }

    public void Play()
    {
        left = 1f;
        glow.enabled = true;
        Place();
    }

    void Update()
    {
        if (left <= 0f) return;
        left = Mathf.Max(0f, left - Mathf.Min(Time.unscaledDeltaTime, MAX_STEP) / SECONDS);
        Place();
    }

    void OnDisable()
    {
        if (glow == null) return;
        left = 0f;
        Place();
    }

    private void Place()
    {
        float strength = left * left;
        glow.enabled = left > 0f;
        glow.canvasRenderer.SetAlpha(BRIGHTNESS * strength);
        transform.localScale = Vector3.one * (1f + CARD_KICK * strength);
        if (text != null) text.localScale = Vector3.one * (1f + TEXT_KICK * strength);
    }
}