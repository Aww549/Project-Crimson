using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// The way into Sanctuary from the main menu. Scrap stands where the modes show their progress, with its Rank as a small
/// badge above it. Beside that, a second badge says when someone needs help.
/// </summary>
public class SanctuaryButton : MonoBehaviour
{
    private const string NAME = "<size=135%>SANCTUARY</size>";
    private const float LEFT_MARGIN = 48f;
    private const float RIGHT_MARGIN = 40f;
    private const float SCRAP_Y = -16f;
    private const float SCRAP_SIZE = 84f;
    private static readonly Vector2 RANK_SIZE = new Vector2(124f, 36f);
    private static readonly Color RANK_COLOR = new Color32(51, 65, 85, 255);
    private const float BADGE_Y = 44f;
    private const float BADGE_GAP = 10f;
    private const float ALERT_PADDING = 32f;
    private static readonly Color DOWNED_COLOR = new Color32(194, 65, 12, 255);
    private static readonly Color FINAL_CHANCE_COLOR = new Color32(220, 38, 38, 255);

    private Button button;
    private TextMeshProUGUI scrapText;
    private TextMeshProUGUI rankText;
    private Image alertBadge;
    private TextMeshProUGUI alertText;

    public static SanctuaryButton Create(MenuFactory factory, Transform parent, Vector2 position, Vector2 size, UnityAction onClick)
    {
        Button button = factory.Button(parent, "SANCTUARY", position, size, onClick);
        button.gameObject.SetActive(false);
        var sanctuary = button.gameObject.AddComponent<SanctuaryButton>();
        sanctuary.button = button;
        sanctuary.Build(factory);
        button.gameObject.SetActive(true);
        return sanctuary;
    }

    private void Build(MenuFactory factory)
    {
        var label = button.GetComponentInChildren<TextMeshProUGUI>(true);
        label.alignment = TextAlignmentOptions.Left;
        label.margin = new Vector4(LEFT_MARGIN, 0f, 0f, 0f);

        scrapText = factory.Label(transform, "Scrap", Vector2.zero, new Vector2(300f, 90f), SCRAP_SIZE);
        scrapText.font = label.font;
        scrapText.color = MenuFactory.GOLD_COLOR;
        scrapText.enableAutoSizing = false;
        scrapText.fontSize = SCRAP_SIZE;
        scrapText.alignment = TextAlignmentOptions.Right;
        scrapText.textWrappingMode = TextWrappingModes.NoWrap;
        AnchorRight(scrapText.rectTransform, new Vector2(1f, 0.5f), new Vector2(-RIGHT_MARGIN, SCRAP_Y));

        rankText = AddBadge(factory, "Rank", RANK_SIZE.x, label.font, out Image rankBadge);
        rankBadge.color = RANK_COLOR;
        AnchorRight(rankBadge.rectTransform, new Vector2(1f, 0.5f), new Vector2(-RIGHT_MARGIN, BADGE_Y));
        alertText = AddBadge(factory, "Alert", RANK_SIZE.x, label.font, out alertBadge);
        AnchorRight(alertBadge.rectTransform, new Vector2(1f, 0.5f), new Vector2(-RIGHT_MARGIN - RANK_SIZE.x - BADGE_GAP, BADGE_Y));
    }

    private TextMeshProUGUI AddBadge(MenuFactory factory, string name, float width, TMP_FontAsset font, out Image badge)
    {
        badge = MenuFactory.Card(transform, Vector2.zero, new Vector2(width, RANK_SIZE.y));
        badge.name = name + " Badge";
        TextMeshProUGUI text = factory.Label(badge.transform, name, Vector2.zero, RANK_SIZE, 30f);
        text.font = font;
        text.enableAutoSizing = false;
        text.fontSize = 30f;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        return text;
    }

    private static void AnchorRight(RectTransform rect, Vector2 pivot, Vector2 position)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(1f, 0.5f);
        rect.pivot = pivot;
        rect.anchoredPosition = position;
    }

    void OnEnable()
    {
        if (button == null || GameDataManager.Instance == null) return;
        GameDataManager.Instance.Saved += Refresh; // A late ad reward can still save someone here.
        Refresh();
    }

    void OnDisable()
    {
        if (GameDataManager.Instance != null) GameDataManager.Instance.Saved -= Refresh;
    }

    private void Refresh()
    {
        GameData data = GameDataManager.Instance.gameData;
        scrapText.text = $"<size=80%>{MenuFactory.SCRAP}</size> {data.totalScrap}";
        rankText.text = "RANK " + SanctuaryRules.Tier(data, GameDataManager.Instance.SanctuaryConfig);

        // The most urgent patient, so nobody is lost for want of a look into the Hospital.
        int downed = 0, finalChance = 0;
        foreach (Survivor specialist in data.specialistRoster)
        {
            if (specialist.status != SurvivorStatus.Downed) continue;
            if (specialist.isFinalChance) finalChance++;
            else downed++;
        }
        alertBadge.gameObject.SetActive(finalChance + downed > 0);
        alertBadge.color = finalChance > 0 ? FINAL_CHANCE_COLOR : DOWNED_COLOR;
        alertText.text = finalChance > 0 ? $"{finalChance} FINAL CHANCE" : $"{downed} DOWNED";
        alertBadge.rectTransform.sizeDelta = new Vector2(alertText.GetPreferredValues(alertText.text).x + ALERT_PADDING, RANK_SIZE.y);
        MenuFactory.SetMainButton(button, NAME, true, finalChance > 0 ? ButtonLook.Alert : ButtonLook.Normal);
    }
}
