using TMPro;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// The roster needs more width than an upgrade. So on an upright screen it rises from below, and the crew sits at the fire
/// above it. On a wide screen it comes down on the right, like the panel of every other building.
/// </summary>
public class RosterSheet : DropPanel
{
    /// <summary>How much of an upright screen the crew gets.</summary>
    public const float CREW_SHARE = 0.3f;

    private const float SIDE = 12f, HEAD = 116f, EDGE = 34f, PAD = 22f, ABOVE = 400f;

    private RectTransform shutter, foot, head;
    private RectTransform roster;

    /// <summary>Created inactive.</summary>
    public static RosterSheet Create(MenuFactory factory, Transform parent, string name, RectTransform roster, UnityAction close)
    {
        RectTransform rect = MenuFactory.FullScreen(parent, name + " Panel");
        rect.gameObject.SetActive(false);
        var sheet = rect.gameObject.AddComponent<RosterSheet>();
        sheet.rect = rect;
        sheet.roster = roster;
        sheet.shutter = BuildingPanel.Shutter(MenuFactory.FullScreen(rect, "Shutter"));
        sheet.foot = MenuFactory.BottomStrip(rect, "Foot", EDGE);
        BuildingPanel.FootBar(sheet.foot);

        sheet.head = MenuFactory.TopStrip(rect, "Head", 0f, HEAD);
        TextMeshProUGUI title = factory.Title(sheet.head, name, 0f);
        title.rectTransform.sizeDelta = new Vector2(600f, 104f);
        title.fontSizeMax = 96f;
        var back = (RectTransform)factory.BackButton(sheet.head, close).transform;
        back.anchorMin = back.anchorMax = back.pivot = new Vector2(1f, 0.5f);
        back.anchoredPosition = new Vector2(-PAD, 0f);
        back.sizeDelta = new Vector2(96f, 96f);

        roster.SetParent(rect, false);
        roster.gameObject.SetActive(true);
        return sheet;
    }

    protected override void Arrange()
    {
        bool isWide = ScreenShape.IsWide;
        float tabs = SanctuaryOverlayUI.TabBarHeight, left = isWide ? Room.x * CampView.FREE_SHARE : 0f, top = isWide ? 0f : Room.y * CREW_SHARE, right = isWide ? SIDE : 0f;
        float height = Room.y - top - tabs;
        rect.pivot = new Vector2(0.5f, 0f);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = new Vector2(1f, 0f);
        rect.sizeDelta = new Vector2(-left - right, height);
        Rest = new Vector2((left - right) * 0.5f, tabs);
        Away = new Vector2(0f, isWide ? height + tabs + ABOVE * 0.5f : -height - tabs);

        shutter.offsetMax = new Vector2(0f, isWide ? ABOVE : 0f);
        // Its free edge: the lower one on a wide screen, the upper one on a tall one.
        foot.anchorMin = new Vector2(0f, isWide ? 0f : 1f);
        foot.anchorMax = new Vector2(1f, isWide ? 0f : 1f);
        foot.anchoredPosition = new Vector2(0f, isWide ? EDGE * 0.5f : -EDGE * 0.25f);
        float under = isWide ? 0f : EDGE * 0.75f;
        head.offsetMin = new Vector2(0f, -under - HEAD);
        head.offsetMax = new Vector2(0f, -under);
        roster.offsetMin = new Vector2(0f, isWide ? EDGE : 0f);
        roster.offsetMax = new Vector2(0f, -under - HEAD);
    }
}
