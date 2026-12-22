using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum BadgeKind { TopTier, Scarred, Ready, Deployed, Recovering, Downed, FinalChance }

/// <summary>
/// One pill that says what state a Specialist is in. Every state has its own color and its own word, so it reads at a
/// glance and never by color alone. The only place these colors and words are defined.
/// </summary>
public class StatusBadge : MonoBehaviour
{
    private const float TEXT_SHARE = 0.62f;

    private Image pill;
    private TextMeshProUGUI label;
    private float height;

    public float Width { get; private set; }

    /// <summary>Created hidden, with its left edge at the parent's center.</summary>
    public static StatusBadge Create(Transform parent, float height)
    {
        var pill = new GameObject("Badge").AddComponent<Image>();
        pill.sprite = MenuFactory.Rounded;
        pill.type = Image.Type.Sliced;
        pill.raycastTarget = false;
        pill.rectTransform.SetParent(parent, false);
        pill.rectTransform.pivot = new Vector2(0f, 0.5f);

        var badge = pill.gameObject.AddComponent<StatusBadge>();
        badge.pill = pill;
        badge.height = height;
        badge.label = MenuFactory.FullScreen(pill.transform, "Label").gameObject.AddComponent<TextMeshProUGUI>();
        badge.label.font = TMP_Settings.defaultFontAsset;
        badge.label.alignment = TextAlignmentOptions.Center;
        badge.label.textWrappingMode = TextWrappingModes.NoWrap;
        badge.label.fontStyle = FontStyles.Bold;
        badge.label.fontSize = height * TEXT_SHARE;
        badge.label.raycastTarget = false;
        badge.gameObject.SetActive(false);
        return badge;
    }

    /// <summary>Pass a text to say more than the state's own word.</summary>
    public void Show(BadgeKind kind, string text = null)
    {
        label.text = text ?? Word(kind);
        label.color = TextColor(kind);
        pill.color = Color(kind);
        Width = Measure(label.text, label.font, label.fontSize) + height * 0.9f;
        pill.rectTransform.sizeDelta = new Vector2(Width, height);
        gameObject.SetActive(true);
    }

    public void Hide() => gameObject.SetActive(false);

    // TextMeshPro cannot measure a label that has not woken up yet, and panels are filled in while they open.
    private static float Measure(string text, TMP_FontAsset font, float size)
    {
        float width = 0f;
        foreach (char letter in text)
        {
            if (font.characterLookupTable.TryGetValue(letter, out TMP_Character character)) width += character.glyph.metrics.horizontalAdvance;
        }
        float perUnit = size / font.faceInfo.pointSize * font.faceInfo.scale;
        return width * perUnit + text.Length * font.boldSpacing * size * 0.01f;
    }

    /// <summary>How someone who is not deployed is doing.</summary>
    public static BadgeKind Condition(Survivor specialist)
    {
        switch (specialist.status)
        {
            case SurvivorStatus.Recovering: return BadgeKind.Recovering;
            case SurvivorStatus.Downed: return specialist.isFinalChance ? BadgeKind.FinalChance : BadgeKind.Downed;
            default: return BadgeKind.Ready;
        }
    }

    public static string Word(BadgeKind kind)
    {
        switch (kind)
        {
            case BadgeKind.TopTier: return $"TIER {SpecialistRules.TOP_TIER}";
            case BadgeKind.FinalChance: return "FINAL CHANCE";
            default: return kind.ToString().ToUpperInvariant();
        }
    }

    public static Color32 Color(BadgeKind kind)
    {
        switch (kind)
        {
            case BadgeKind.TopTier: return new Color32(250, 204, 21, 255);
            case BadgeKind.Scarred: return new Color32(190, 24, 93, 255);
            case BadgeKind.Ready: return new Color32(22, 101, 52, 255);
            case BadgeKind.Deployed: return new Color32(29, 78, 216, 255);
            case BadgeKind.Recovering: return new Color32(15, 118, 110, 255);
            case BadgeKind.Downed: return new Color32(194, 65, 12, 255);
            default: return new Color32(220, 38, 38, 255);
        }
    }

    // Dark on gold, white on everything else. All are at least 4.5 to 1.
    private static Color32 TextColor(BadgeKind kind)
    {
        return kind == BadgeKind.TopTier ? new Color32(28, 25, 23, 255) : new Color32(255, 255, 255, 255);
    }
}