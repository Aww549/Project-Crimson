using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The steel shutter that comes down beside an open building, with everything for sale on it. It takes the right part of the
/// screen and leaves the rest to CampView. Upright screens stack its cards, wide ones put them side by side.
/// </summary>
public class BuildingPanel : MonoBehaviour
{
    private const string SCRAP_FORMAT = "{0}";
    private const float SCRAP_SECONDS = 0.4f;
    private const float SIDE = 12f, PAD = 22f, GAP = 20f;
    private const float TOP_ROW = 124f, TITLE = 104f; // On a wide screen the title fits between the two in the top row.
    private const float FOOT = 34f;
    private const float ABOVE = 400f; // Hangs down from past the edge of the screen, also on a phone with a notch.
    private const float SLAT = 64f;
    private const float LEAST_FOR_TWO = 900f;
    private const float WAIT = 0.12f, SECONDS = 0.3f, MAX_STEP = 1f / 30f;
    private static readonly Color SHUTTER_COLOR = new Color32(31, 38, 55, 255), FOOT_COLOR = new Color32(58, 68, 90, 255), EDGE_COLOR = new Color32(251, 191, 36, 255);

    private RectTransform rect;
    private RectTransform title;
    private UpgradeCardUI[] cards;
    private CountUpText scrapCounter;
    private float height;
    private float elapsed;
    private bool isLeaving;
    private Vector2 arrangedFor;

    /// <summary>Created inactive, like every panel. The top edge of its parent is the top of what the player can see.</summary>
    public static BuildingPanel Create(MenuFactory factory, Transform parent, string name, UnityEngine.Events.UnityAction close, params SanctuaryUpgrade[] sold)
    {
        RectTransform rect = MenuFactory.TopStrip(parent, name + " Panel", 0f, 100f);
        rect.gameObject.SetActive(false);
        var panel = rect.gameObject.AddComponent<BuildingPanel>();
        panel.rect = rect;
        panel.Build(factory, name, close, sold);
        return panel;
    }

    private void Build(MenuFactory factory, string name, UnityEngine.Events.UnityAction close, SanctuaryUpgrade[] sold)
    {
        rect.anchorMin = new Vector2(CampView.FREE_SHARE, 1f);
        rect.pivot = new Vector2(0.5f, 1f);

        RectTransform shutter = MenuFactory.FullScreen(transform, "Shutter");
        shutter.offsetMax = new Vector2(0f, ABOVE);
        Image slats = MenuFactory.Plate(shutter, "UI/Shutter", SHUTTER_COLOR);
        slats.type = Image.Type.Tiled;
        slats.raycastTarget = true;
        // The bar at its lower end, with a strip of paint.
        RectTransform foot = MenuFactory.BottomStrip(transform, "Foot", FOOT);
        foot.offsetMin = new Vector2(-6f, 0f);
        foot.offsetMax = new Vector2(6f, FOOT);
        MenuFactory.Plate(foot, "UI/Rounded", FOOT_COLOR);
        RectTransform paint = MenuFactory.BottomStrip(foot, "Paint", 6f);
        paint.anchoredPosition += Vector2.up * 8f;
        MenuFactory.Plate(paint, null, EDGE_COLOR);

        RectTransform top = MenuFactory.TopStrip(transform, "Top", 0f, TOP_ROW);
        Image scrap = MenuFactory.Icon(top, "UI/Scrap", Color.white, 0f);
        Place(scrap.rectTransform, 0f, new Vector2(PAD + 32f, 0f), new Vector2(68f, 68f));
        TextMeshProUGUI amount = factory.LeftLabel(top, "Scrap", Vector2.zero, Vector2.zero, 60f);
        Place(amount.rectTransform, 0f, new Vector2(PAD + 80f + 130f, 0f), new Vector2(260f, 80f));
        amount.color = MenuFactory.GOLD_COLOR;
        amount.font = factory.TitleFont;
        scrapCounter = CountUpText.On(amount);
        Button back = factory.BackButton(top, close);
        Place((RectTransform)back.transform, 1f, new Vector2(-PAD - 48f, 0f), new Vector2(96f, 96f));

        title = MenuFactory.FullScreen(transform, "Title");
        TextMeshProUGUI titleText = factory.Title(title, name.ToUpperInvariant(), 0f);
        titleText.rectTransform.sizeDelta = new Vector2(420f, TITLE);
        titleText.fontSizeMax = 104f;

        cards = new UpgradeCardUI[sold.Length];
        for (int i = 0; i < sold.Length; i++) cards[i] = UpgradeCardUI.Create(factory, transform, sold[i]);
    }

    // At the left end of its parent for 0, at the right one for 1.
    private static void Place(RectTransform rect, float side, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(side, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    void OnEnable()
    {
        if (GameDataManager.Instance == null) return;
        GameDataManager.Instance.Saved += RefreshScrap;
        scrapCounter.Snap(SCRAP_FORMAT, GameDataManager.Instance.gameData.totalScrap);
        elapsed = 0f;
        isLeaving = false;
        Arrange();
    }

    void OnDisable()
    {
        if (GameDataManager.Instance != null) GameDataManager.Instance.Saved -= RefreshScrap;
    }

    private void RefreshScrap() => scrapCounter.Roll(SCRAP_FORMAT, SCRAP_SECONDS, GameDataManager.Instance.gameData.totalScrap);

    /// <summary>Goes back up, much faster than it came. Returns how long that takes.</summary>
    public float Leave()
    {
        isLeaving = true;
        elapsed = 0f;
        return SECONDS * 0.5f;
    }

    void LateUpdate()
    {
        if (((RectTransform)rect.parent).rect.size != arrangedFor) Arrange();
        if (!isLeaving && elapsed >= WAIT + SECONDS) return;
        elapsed += Mathf.Min(Time.unscaledDeltaTime, MAX_STEP);
        Drop();
    }

    private void Arrange()
    {
        arrangedFor = ((RectTransform)rect.parent).rect.size;
        float wide = arrangedFor.x * (1f - CampView.FREE_SHARE) - SIDE;
        bool isSideBySide = ScreenShape.IsWide && wide >= LEAST_FOR_TWO;
        float header = isSideBySide ? TOP_ROW + 12f : TOP_ROW + TITLE;
        title.anchorMin = new Vector2(0f, 1f);
        title.offsetMin = new Vector2(0f, isSideBySide ? -TOP_ROW : -TOP_ROW - TITLE + 6f);
        title.offsetMax = new Vector2(0f, isSideBySide ? 0f : -TOP_ROW + 6f);

        for (int i = 0; i < cards.Length; i++)
        {
            var card = (RectTransform)cards[i].transform;
            float share = isSideBySide ? 1f / cards.Length : 1f, top = header + (isSideBySide ? 0f : i * (UpgradeCardUI.HEIGHT + GAP));
            card.anchorMin = new Vector2(isSideBySide ? i * share : 0f, 1f);
            card.anchorMax = new Vector2(isSideBySide ? (i + 1f) * share : 1f, 1f);
            card.offsetMin = new Vector2(isSideBySide && i > 0 ? GAP * 0.5f : PAD, -top - UpgradeCardUI.HEIGHT);
            card.offsetMax = new Vector2(isSideBySide && i < cards.Length - 1 ? -GAP * 0.5f : -PAD, -top);
        }
        height = header + (isSideBySide ? UpgradeCardUI.HEIGHT : cards.Length * (UpgradeCardUI.HEIGHT + GAP) - GAP) + PAD + FOOT;
        rect.sizeDelta = new Vector2(-SIDE, height);
        Drop();
    }

    // Falls, and stops where it ends. It has weight, so it does not bounce.
    private void Drop()
    {
        float share = Mathf.Clamp01(isLeaving ? 1f - elapsed / (SECONDS * 0.5f) : (elapsed - WAIT) / SECONDS);
        rect.anchoredPosition = new Vector2(-SIDE * 0.5f, (height + ABOVE * 0.5f) * (1f - share * share));
    }
}
