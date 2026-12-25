using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One upgrade on the panel of an open building: what it is, how far it has come, what the next level brings and what it
/// costs. As wide as its place allows. Keeps itself up to date while it is showing.
/// </summary>
public class UpgradeCardUI : MonoBehaviour
{
    public const float HEIGHT = 452f;

    private const float PAD = 26f;
    private const float ICON = 104f;
    private const float NOTCH_GAP = 5f;
    private const float PRICE_SIZE = 54f;
    private const float DIGIT_WIDTH = 0.3f; // Half of a digit's width, as a share of its size.
    private static readonly Color PLATE_COLOR = new Color32(66, 80, 108, 255);
    private static readonly Color WELL_COLOR = new Color32(12, 17, 30, 255);
    private static readonly Color LEVEL_COLOR = new Color32(251, 191, 36, 255);
    private static readonly Color EMPTY_COLOR = new Color32(21, 28, 45, 255);
    private static readonly Color NEXT_COLOR = new Color32(134, 239, 172, 255);

    private SanctuaryUpgrade upgrade;
    private RectTransform notchArea;
    private Image[] notches;
    private TextMeshProUGUI levelText, nowText, nextText, captionText;
    private Image arrow, priceIcon;
    private Button buyButton;
    private PurchaseFlash flash;
    private ButtonGlow buyGlow;

    /// <summary>Fills its parent from left to right. The panel decides where it goes.</summary>
    public static UpgradeCardUI Create(MenuFactory factory, Transform parent, SanctuaryUpgrade upgrade)
    {
        RectTransform rect = MenuFactory.TopStrip(parent, upgrade + " Card", 0f, HEIGHT);
        var card = rect.gameObject.AddComponent<UpgradeCardUI>();
        card.Build(factory, upgrade);
        return card;
    }

    private void Build(MenuFactory factory, SanctuaryUpgrade sold)
    {
        upgrade = sold;
        MenuFactory.Plate(MenuFactory.FullScreen(transform, "Plate"), "UI/Plate", PLATE_COLOR);
        flash = PurchaseFlash.Create(transform, Vector2.zero);
        flash.FillParent();

        RectTransform well = Area("Icon", new Vector2(PAD, -PAD - ICON), new Vector2(PAD + ICON, -PAD), false);
        MenuFactory.Plate(well, "UI/Rounded", WELL_COLOR);
        MenuFactory.Icon(well, "UI/Icon_" + sold, LEVEL_COLOR, 14f);

        float beside = PAD + ICON + 20f;
        TextMeshProUGUI title = Text(factory, Area("Title", new Vector2(beside, -84f), new Vector2(-PAD, -22f), true), 46f, TextAlignmentOptions.Left);
        title.font = factory.TitleFont;
        title.characterSpacing = 2f;
        title.text = UpgradeRowUI.Title(sold);
        levelText = Text(factory, Area("Level", new Vector2(beside, -128f), new Vector2(-PAD, -86f), true), 32f, TextAlignmentOptions.Left);
        levelText.color = MenuFactory.MUTED_COLOR;
        flash.SetText(levelText);

        notchArea = Area("Notches", new Vector2(PAD, -170f), new Vector2(-PAD, -150f), true);

        RectTransform effect = Area("Effect", new Vector2(PAD, -262f), new Vector2(-PAD, -178f), true);
        nowText = Text(factory, Part(effect, 0f, 0.42f), 84f, TextAlignmentOptions.Right);
        nextText = Text(factory, Part(effect, 0.58f, 1f), 84f, TextAlignmentOptions.Left);
        nextText.color = NEXT_COLOR;
        nowText.font = nextText.font = factory.TitleFont;
        arrow = MenuFactory.Icon(Part(effect, 0.44f, 0.56f), "UI/Back", MenuFactory.MUTED_COLOR, 0f);
        arrow.rectTransform.localScale = new Vector3(-1f, 1f, 1f); // The Back arrow, the other way around.
        captionText = Text(factory, Area("Caption", new Vector2(PAD, -302f), new Vector2(-PAD, -264f), true), 30f, TextAlignmentOptions.Center);
        captionText.color = MenuFactory.MUTED_COLOR;

        buyButton = factory.Button(transform, "Buy " + sold, Vector2.zero, Vector2.zero, Buy);
        Stretch((RectTransform)buyButton.transform, new Vector2(PAD, -HEIGHT + PAD), new Vector2(-PAD, -318f), true);
        priceIcon = MenuFactory.Icon(buyButton.transform, "UI/Scrap", Color.white, 0f);
        priceIcon.rectTransform.anchorMin = priceIcon.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        priceIcon.rectTransform.sizeDelta = new Vector2(62f, 62f);
        buyGlow = ButtonGlow.Behind((RectTransform)buyButton.transform);
    }

    // Measured from the top left corner, and from the top right one for the right edge if it stretches.
    private RectTransform Area(string name, Vector2 low, Vector2 high, bool isStretched)
    {
        RectTransform rect = MenuFactory.FullScreen(transform, name);
        Stretch(rect, low, high, isStretched);
        return rect;
    }

    private static void Stretch(RectTransform rect, Vector2 low, Vector2 high, bool isStretched)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(isStretched ? 1f : 0f, 1f);
        rect.offsetMin = low;
        rect.offsetMax = high;
    }

    private static RectTransform Part(RectTransform parent, float from, float to)
    {
        RectTransform rect = MenuFactory.FullScreen(parent, "Part");
        rect.anchorMin = new Vector2(from, 0f);
        rect.anchorMax = new Vector2(to, 1f);
        return rect;
    }

    private static TextMeshProUGUI Text(MenuFactory factory, RectTransform place, float size, TextAlignmentOptions alignment)
    {
        TextMeshProUGUI label = factory.Label(place, place.name, Vector2.zero, Vector2.zero, size);
        label.rectTransform.anchorMin = Vector2.zero;
        label.rectTransform.anchorMax = Vector2.one;
        label.alignment = alignment;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.fontSizeMin = 28f;
        return label;
    }

    void OnEnable()
    {
        if (GameDataManager.Instance == null) return;
        GameDataManager.Instance.Saved += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        if (GameDataManager.Instance != null) GameDataManager.Instance.Saved -= Refresh;
    }

    // A purchase saves, and that refreshes every open screen.
    private void Buy()
    {
        if (!GameDataManager.Instance.TryBuyUpgrade(upgrade)) return;
        AudioManager.Play(SoundId.UpgradeChime);
        flash.Play();
    }

    private void Refresh()
    {
        GameData data = GameDataManager.Instance.gameData;
        SanctuaryConfig config = GameDataManager.Instance.SanctuaryConfig;
        int level = SanctuaryRules.Level(data, upgrade), cap = SanctuaryRules.LevelCap(data, upgrade, config);
        PurchaseStatus status = SanctuaryRules.Status(data, upgrade, config);

        // Above the cap only in a save from before caps existed.
        levelText.text = level > cap ? $"LEVEL {level} (CAP {cap})" : $"LEVEL {level}/{cap}";
        ShowNotches(level, cap);

        bool hasNext = status != PurchaseStatus.Maxed;
        nowText.text = Effect(level);
        nextText.text = hasNext ? Effect(level + 1) : "";
        arrow.enabled = hasNext;
        nowText.alignment = hasNext ? TextAlignmentOptions.Right : TextAlignmentOptions.Center;
        ((RectTransform)nowText.transform.parent).anchorMax = new Vector2(hasNext ? 0.42f : 1f, 1f);
        captionText.text = upgrade == SanctuaryUpgrade.FortifyAmmo ? "BULLET DAMAGE" : "RIFLEMEN AT THE START";

        buyGlow.IsOn = TutorialRules.PointsAt(data, upgrade, config);
        ShowPrice(data, status, config);
    }

    private void ShowNotches(int level, int cap)
    {
        if (notches == null || notches.Length != cap)
        {
            if (notches != null) foreach (Image old in notches) Destroy(old.gameObject);
            notches = new Image[cap];
            for (int i = 0; i < cap; i++)
            {
                RectTransform notch = Part(notchArea, i / (float)cap, (i + 1f) / cap);
                notch.offsetMin = new Vector2(i == 0 ? 0f : NOTCH_GAP * 0.5f, 0f);
                notch.offsetMax = new Vector2(i == cap - 1 ? 0f : -NOTCH_GAP * 0.5f, 0f);
                notches[i] = notch.gameObject.AddComponent<Image>();
                notches[i].raycastTarget = false;
            }
        }
        for (int i = 0; i < cap; i++) notches[i].color = i < level ? LEVEL_COLOR : EMPTY_COLOR;
    }

    private void ShowPrice(GameData data, PurchaseStatus status, SanctuaryConfig config)
    {
        int cost = SanctuaryRules.Cost(data, upgrade, config);
        bool hasPrice = status == PurchaseStatus.Available || status == PurchaseStatus.TooExpensive;
        string text = status == PurchaseStatus.Available ? $"<size={PRICE_SIZE}>{cost}</size>"
            : status == PurchaseStatus.TooExpensive ? $"<size=46>{cost}</size>\n<size=30>NEED {cost - data.totalScrap} MORE</size>"
            : status == PurchaseStatus.TierCapped ? $"CLEAR STAGE {SanctuaryRules.UnlockStage(data, upgrade, config)}"
            : "MAX LEVEL";
        MenuFactory.SetMainButton(buyButton, text, status == PurchaseStatus.Available);

        priceIcon.enabled = hasPrice;
        if (!hasPrice) return;
        bool isShort = status == PurchaseStatus.TooExpensive;
        priceIcon.color = isShort ? new Color(1f, 1f, 1f, 0.5f) : Color.white;
        priceIcon.rectTransform.sizeDelta = Vector2.one * (isShort ? 44f : 62f);
        priceIcon.rectTransform.anchoredPosition = new Vector2(-cost.ToString().Length * DIGIT_WIDTH * PRICE_SIZE - 42f, isShort ? 18f : 0f);
    }

    private string Effect(int level) => upgrade == SanctuaryUpgrade.FortifyAmmo ? $"+{SanctuaryRules.BonusDamage(level)}" : SanctuaryRules.StartingRiflemen(level).ToString();
}
