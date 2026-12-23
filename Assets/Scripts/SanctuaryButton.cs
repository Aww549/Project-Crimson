using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// The way into Sanctuary from the main menu. Scrap stands where the modes show their progress, with its Rank as a small
/// badge on its corner. The line under the name is only there when someone needs help.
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

    private Button button;
    private TextMeshProUGUI label;
    private TextMeshProUGUI scrapText;
    private RectTransform rankBadge;
    private TextMeshProUGUI rankText;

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
        label = button.GetComponentInChildren<TextMeshProUGUI>(true);
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.NoWrap;

        scrapText = factory.Label(transform, "Scrap", Vector2.zero, new Vector2(300f, 90f), SCRAP_SIZE);
        scrapText.font = label.font;
        scrapText.color = MenuFactory.GOLD_COLOR;
        scrapText.enableAutoSizing = false;
        scrapText.fontSize = SCRAP_SIZE;
        scrapText.alignment = TextAlignmentOptions.Right;
        scrapText.textWrappingMode = TextWrappingModes.NoWrap;
        AnchorRight(scrapText.rectTransform, new Vector2(1f, 0.5f), new Vector2(-RIGHT_MARGIN, SCRAP_Y));

        Image badge = MenuFactory.Card(transform, Vector2.zero, RANK_SIZE);
        badge.color = RANK_COLOR;
        rankBadge = badge.rectTransform;
        rankText = factory.Label(rankBadge, "Rank", Vector2.zero, RANK_SIZE, 30f);
        rankText.font = label.font;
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
        scrapText.text = $"{data.totalScrap}<size=45%> SCRAP</size>";
        rankText.text = "RANK " + SanctuaryRules.Tier(data, GameDataManager.Instance.SanctuaryConfig);
        float width = scrapText.GetPreferredValues(scrapText.text).x;
        AnchorRight(rankBadge, new Vector2(0f, 0.5f), new Vector2(-RIGHT_MARGIN - width, SCRAP_Y + 58f));

        // The most urgent patient, so nobody is lost for want of a look into the Hospital.
        int downed = 0, finalChance = 0;
        foreach (Survivor specialist in data.specialistRoster)
        {
            if (specialist.status != SurvivorStatus.Downed) continue;
            if (specialist.isFinalChance) finalChance++;
            else downed++;
        }
        string alert = finalChance > 0 ? $"\n<size=70%><color=#F87171>{finalChance} FINAL CHANCE</color></size>"
            : downed > 0 ? $"\n<size=70%><color=#FB923C>{downed} DOWNED</color></size>" : "";
        MenuFactory.SetMainButton(button, NAME + alert, true, finalChance > 0 ? ButtonLook.Alert : ButtonLook.Normal);
        AlignLeft();
    }

    // The lines are centered on each other. This moves them together, so the name starts at the margin.
    private void AlignLeft()
    {
        label.ForceMeshUpdate();
        float nameWidth = label.textInfo.lineInfo[0].lineExtents.max.x - label.textInfo.lineInfo[0].lineExtents.min.x;
        label.margin = new Vector4(0f, 0f, label.rectTransform.rect.width - 2f * LEFT_MARGIN - nameWidth, 0f);
    }
}
