using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// The steel shutter that comes down beside an open building, with everything for sale on it. It takes the right part of the
/// screen and leaves the rest to CampView. Upright screens stack its blocks, wide ones put the first beside the others. If
/// they do not fit, they scroll.
/// </summary>
public class BuildingPanel : DropPanel
{
    private const string SCRAP_FORMAT = "{0}";
    private const float SCRAP_SECONDS = 0.4f;
    private const float SIDE = 12f, PAD = 22f, GAP = 20f;
    private const float TOP_ROW = 124f, TITLE = 104f; // On a wide screen the title fits between the two in the top row.
    private const float LEAST_FOR_TWO = 900f;
    private const float FOOT = 34f;
    private const float ABOVE = 400f; // Hangs down from past the edge of the screen, also on a phone with a notch.
    private const float ABOVE_TABS = 26f;

    private RectTransform title, view, content;
    private ScrollRect scroll;
    private PanelBlock[] blocks;
    private CountUpText scrapCounter;
    private float arrangedHeights;

    /// <summary>Created inactive. The top edge of its parent is the top of what the player can see.</summary>
    public static BuildingPanel Create(MenuFactory factory, Transform parent, string name, UnityAction close)
    {
        RectTransform rect = MenuFactory.TopStrip(parent, name + " Panel", 0f, 100f);
        rect.gameObject.SetActive(false);
        var panel = rect.gameObject.AddComponent<BuildingPanel>();
        panel.rect = rect;
        panel.Build(factory, name, close);
        return panel;
    }

    /// <summary>What it shows, from the top down. Their parent is Content.</summary>
    public void Fill(params PanelBlock[] newBlocks) => blocks = newBlocks;

    public Transform Content => content;

    private void Build(MenuFactory factory, string name, UnityAction close)
    {
        rect.anchorMin = new Vector2(CampView.FREE_SHARE, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        Shutter(MenuFactory.FullScreen(transform, "Shutter")).offsetMax = new Vector2(0f, ABOVE);
        FootBar(MenuFactory.BottomStrip(transform, "Foot", FOOT));

        view = MenuFactory.FullScreen(transform, "View");
        MenuFactory.Plate(view, null, Color.clear).raycastTarget = true;
        view.gameObject.AddComponent<RectMask2D>();
        content = MenuFactory.TopStrip(view, "Content", 0f, 0f);
        content.pivot = new Vector2(0.5f, 1f);
        scroll = view.gameObject.AddComponent<ScrollRect>();
        scroll.viewport = view;
        scroll.content = content;
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 40f;

        RectTransform top = MenuFactory.TopStrip(transform, "Top", 0f, TOP_ROW);
        Place(MenuFactory.Icon(top, "UI/Scrap", Color.white, 0f).rectTransform, 0f, new Vector2(PAD + 32f, 0f), new Vector2(68f, 68f));
        TextMeshProUGUI amount = factory.LeftLabel(top, "Scrap", Vector2.zero, Vector2.zero, 60f);
        Place(amount.rectTransform, 0f, new Vector2(PAD + 80f + 130f, 0f), new Vector2(260f, 80f));
        amount.color = MenuFactory.GOLD_COLOR;
        amount.font = factory.TitleFont;
        scrapCounter = CountUpText.On(amount);
        Place((RectTransform)factory.BackButton(top, close).transform, 1f, new Vector2(-PAD - 48f, 0f), new Vector2(96f, 96f));

        title = MenuFactory.FullScreen(transform, "Title");
        TextMeshProUGUI titleText = factory.Title(title, name, 0f);
        titleText.rectTransform.sizeDelta = new Vector2(420f, TITLE);
        titleText.fontSizeMax = 104f;
    }

    /// <summary>A sheet of steel slats that also catches taps.</summary>
    public static RectTransform Shutter(RectTransform place)
    {
        Image slats = MenuFactory.Plate(place, "UI/Shutter", new Color32(31, 38, 55, 255));
        slats.type = Image.Type.Tiled;
        slats.raycastTarget = true;
        return place;
    }

    /// <summary>The bar at the free edge of a shutter, with a strip of paint.</summary>
    public static void FootBar(RectTransform foot)
    {
        foot.offsetMin += new Vector2(-6f, 0f);
        foot.offsetMax += new Vector2(6f, 0f);
        MenuFactory.Plate(foot, "UI/Rounded", new Color32(58, 68, 90, 255));
        RectTransform paint = MenuFactory.BottomStrip(foot, "Paint", 6f);
        paint.anchoredPosition += Vector2.up * 8f;
        MenuFactory.Plate(paint, null, new Color32(251, 191, 36, 255));
    }

    // At the left end of its parent for 0, at the right one for 1.
    private static void Place(RectTransform rect, float side, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(side, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    protected override void OnEnable()
    {
        if (GameDataManager.Instance == null) return;
        GameDataManager.Instance.Saved += RefreshScrap;
        scrapCounter.Snap(SCRAP_FORMAT, GameDataManager.Instance.gameData.totalScrap);
        content.anchoredPosition = Vector2.zero;
        base.OnEnable();
    }

    void OnDisable()
    {
        if (GameDataManager.Instance != null) GameDataManager.Instance.Saved -= RefreshScrap;
    }

    private void RefreshScrap() => scrapCounter.Roll(SCRAP_FORMAT, SCRAP_SECONDS, GameDataManager.Instance.gameData.totalScrap);

    protected override bool IsOutdated => arrangedHeights != Heights();

    private float Heights()
    {
        float sum = 0f;
        foreach (PanelBlock block in blocks) sum += block.Height;
        return sum;
    }

    protected override void Arrange()
    {
        arrangedHeights = Heights();
        bool isSideBySide = ScreenShape.IsWide && Room.x * (1f - CampView.FREE_SHARE) - SIDE >= LEAST_FOR_TWO;
        float header = isSideBySide ? TOP_ROW : TOP_ROW + TITLE - 12f;
        title.anchorMin = new Vector2(0f, 1f);
        title.offsetMin = new Vector2(0f, isSideBySide ? -TOP_ROW : -TOP_ROW - TITLE + 6f);
        title.offsetMax = new Vector2(0f, isSideBySide ? 0f : -TOP_ROW + 6f);

        float left = 0f, right = 0f; // How far down each column is filled.
        for (int i = 0; i < blocks.Length; i++)
        {
            var block = (RectTransform)blocks[i].transform;
            bool isRight = isSideBySide && i > 0;
            float top = 12f + (isRight ? right : left);
            block.anchorMin = new Vector2(isRight ? 0.5f : 0f, 1f);
            block.anchorMax = new Vector2(isSideBySide && !isRight ? 0.5f : 1f, 1f);
            block.offsetMin = new Vector2(isRight ? GAP * 0.5f : PAD, -top - blocks[i].Height);
            block.offsetMax = new Vector2(isSideBySide && !isRight ? -GAP * 0.5f : -PAD, -top);
            if (isRight) right += blocks[i].Height + GAP;
            else left += blocks[i].Height + GAP;
        }
        float needed = 12f + Mathf.Max(left, right) - GAP + PAD, most = Room.y - SanctuaryOverlayUI.TabBarHeight - ABOVE_TABS - header - FOOT;
        content.sizeDelta = new Vector2(0f, needed);
        scroll.vertical = needed > most;
        view.offsetMax = new Vector2(0f, -header);
        view.offsetMin = new Vector2(0f, FOOT);

        float height = header + Mathf.Min(needed, most) + FOOT;
        rect.sizeDelta = new Vector2(-SIDE, height);
        Rest = new Vector2(-SIDE * 0.5f, 0f);
        Away = new Vector2(0f, height + ABOVE * 0.5f);
    }
}
