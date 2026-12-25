using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One thing Sanctuary sells, an upgrade or the next Squad Slot: what it is, how far it has come, what the next level brings
/// and what it costs. Keeps itself up to date while it is showing.
/// </summary>
public class UpgradeCardUI : PanelBlock
{
    private const float PAD = 26f;
    private const float ICON = 104f;
    private const float NOTCH_GAP = 5f;
    private const float CAPTION = 38f, BUTTON = 108f;
    private static readonly Color WELL_COLOR = new Color32(12, 17, 30, 255);
    private static readonly Color LEVEL_COLOR = new Color32(251, 191, 36, 255);
    private static readonly Color EMPTY_COLOR = new Color32(21, 28, 45, 255);
    private static readonly Color NEXT_COLOR = new Color32(134, 239, 172, 255);

    private SanctuaryUpgrade? upgrade; // Null sells Squad Slots.
    private float height;
    private RectTransform notchArea;
    private Image[] notches;
    private TextMeshProUGUI levelText, nowText, nextText, captionText;
    private Image arrow;
    private PriceButton buyButton;
    private PurchaseFlash flash;
    private ButtonGlow buyGlow;

    public override float Height => height;

    /// <summary>Pass null to sell Squad Slots.</summary>
    public static UpgradeCardUI Create(MenuFactory factory, Transform parent, SanctuaryUpgrade? upgrade)
    {
        var card = MenuFactory.FullScreen(parent, Name(upgrade) + " Card").gameObject.AddComponent<UpgradeCardUI>();
        card.Build(factory, upgrade);
        return card;
    }

    private static string Name(SanctuaryUpgrade? upgrade) => upgrade.HasValue ? upgrade.Value.ToString() : "SquadSlots";

    private void Build(MenuFactory factory, SanctuaryUpgrade? sold)
    {
        upgrade = sold;
        // Scavenging raises three things at once, and needs a second line for two of them.
        float caption = sold == SanctuaryUpgrade.ScrapScavenging ? CAPTION * 2f : CAPTION;
        height = 280f + caption + BUTTON + PAD;

        MenuFactory.Plate(MenuFactory.FullScreen(transform, "Plate"), "UI/Plate", MenuFactory.PLATE_COLOR);
        flash = PurchaseFlash.Create(transform, Vector2.zero);
        flash.FillParent();

        RectTransform well = MenuFactory.FromTop(transform, "Icon", PAD, PAD, ICON);
        well.anchorMax = new Vector2(0f, 1f);
        well.offsetMax = new Vector2(PAD + ICON, -PAD);
        MenuFactory.Plate(well, "UI/Rounded", WELL_COLOR);
        MenuFactory.Icon(well, "UI/Icon_" + Name(sold), LEVEL_COLOR, 14f);

        float beside = PAD + ICON + 20f;
        TextMeshProUGUI title = factory.Line(MenuFactory.FromTop(transform, "Title", 22f, PAD, 62f, beside), 46f, TextAlignmentOptions.Left);
        title.font = factory.TitleFont;
        title.characterSpacing = 2f;
        title.text = Title(sold);
        levelText = factory.Line(MenuFactory.FromTop(transform, "Level", 86f, PAD, 42f, beside), 32f, TextAlignmentOptions.Left);
        levelText.color = MenuFactory.MUTED_COLOR;
        flash.SetText(levelText);

        notchArea = MenuFactory.FromTop(transform, "Notches", 150f, PAD, 20f);

        RectTransform effect = MenuFactory.FromTop(transform, "Effect", 178f, PAD, 84f);
        nowText = factory.Line(Part(effect, 0f, 0.42f), 84f, TextAlignmentOptions.Right);
        nextText = factory.Line(Part(effect, 0.58f, 1f), 84f, TextAlignmentOptions.Left);
        nextText.color = NEXT_COLOR;
        nowText.font = nextText.font = factory.TitleFont;
        arrow = MenuFactory.Icon(Part(effect, 0.44f, 0.56f), "UI/Back", MenuFactory.MUTED_COLOR, 0f);
        arrow.rectTransform.localScale = new Vector3(-1f, 1f, 1f); // The Back arrow, the other way around.
        captionText = factory.Line(MenuFactory.FromTop(transform, "Caption", 264f, PAD, caption), 30f, TextAlignmentOptions.Center);
        captionText.color = MenuFactory.MUTED_COLOR;

        buyButton = PriceButton.Create(factory, transform, "Buy " + Name(sold), Buy);
        MenuFactory.PlaceFromTop((RectTransform)buyButton.transform, 280f + caption, PAD, BUTTON);
        buyGlow = ButtonGlow.Behind((RectTransform)buyButton.transform);
    }

    private static RectTransform Part(RectTransform parent, float from, float to)
    {
        RectTransform rect = MenuFactory.FullScreen(parent, "Part");
        rect.anchorMin = new Vector2(from, 0f);
        rect.anchorMax = new Vector2(to, 1f);
        return rect;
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
        bool isBought = upgrade.HasValue ? GameDataManager.Instance.TryBuyUpgrade(upgrade.Value) : GameDataManager.Instance.TryBuySlot();
        if (!isBought) return;
        AudioManager.Play(SoundId.UpgradeChime);
        flash.Play();
    }

    private void Refresh()
    {
        GameData data = GameDataManager.Instance.gameData;
        SanctuaryConfig config = GameDataManager.Instance.SanctuaryConfig;
        if (upgrade.HasValue) ShowUpgrade(data, upgrade.Value, config);
        else ShowSlots(data, config);
    }

    private void ShowUpgrade(GameData data, SanctuaryUpgrade shown, SanctuaryConfig config)
    {
        int level = SanctuaryRules.Level(data, shown), cap = SanctuaryRules.LevelCap(data, shown, config);
        PurchaseStatus status = SanctuaryRules.Status(data, shown, config);
        bool hasNext = status != PurchaseStatus.Maxed;

        // Above the cap only in a save from before caps existed.
        levelText.text = level > cap ? $"LEVEL {level} (CAP {cap})" : $"LEVEL {level}/{cap}";
        ShowNotches(level, cap);
        ShowEffect(Effect(shown, level), hasNext ? Effect(shown, level + 1) : null, Caption(shown, hasNext ? level + 1 : level, config));
        buyGlow.IsOn = TutorialRules.PointsAt(data, shown, config);
        ShowPrice(data, status, SanctuaryRules.Cost(data, shown, config), SanctuaryRules.UnlockStage(data, shown, config));
    }

    private void ShowSlots(GameData data, SanctuaryConfig config)
    {
        PurchaseStatus status = SanctuaryRules.SlotStatus(data, config);
        levelText.text = $"SLOTS {data.squadSlots}/{RosterRules.MAX_SLOTS}";
        ShowNotches(data.squadSlots, RosterRules.MAX_SLOTS);
        ShowEffect(data.squadSlots.ToString(), status != PurchaseStatus.Maxed ? (data.squadSlots + 1).ToString() : null, "DEPLOYED, ONE PER CLASS");
        ShowPrice(data, status, SanctuaryRules.SlotCost(data, config), SanctuaryRules.SlotUnlockStage(data, config));
    }

    // Without a next step the current one stands alone in the middle.
    private void ShowEffect(string now, string next, string caption)
    {
        nowText.text = now;
        nextText.text = next ?? "";
        arrow.enabled = next != null;
        nowText.alignment = next != null ? TextAlignmentOptions.Right : TextAlignmentOptions.Center;
        ((RectTransform)nowText.transform.parent).anchorMax = new Vector2(next != null ? 0.42f : 1f, 1f);
        captionText.text = caption;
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
                notches[i] = MenuFactory.Plate(notch, null, EMPTY_COLOR);
            }
        }
        for (int i = 0; i < cap; i++) notches[i].color = i < level ? LEVEL_COLOR : EMPTY_COLOR;
    }

    private void ShowPrice(GameData data, PurchaseStatus status, int cost, int unlockStage)
    {
        if (status == PurchaseStatus.TierCapped) buyButton.Refuse($"CLEAR STAGE {unlockStage}");
        else if (status == PurchaseStatus.Maxed) buyButton.Refuse("MAX LEVEL");
        else buyButton.Show(cost, data.totalScrap);
    }

    private static string Title(SanctuaryUpgrade? upgrade)
    {
        switch (upgrade)
        {
            case SanctuaryUpgrade.FortifyAmmo: return "FORTIFY AMMO";
            case SanctuaryUpgrade.CombatTraining: return "COMBAT TRAINING";
            case SanctuaryUpgrade.FirstAidKit: return "FIRST AID KIT";
            case SanctuaryUpgrade.ScrapScavenging: return "SCAVENGING";
            default: return "SQUAD SLOTS";
        }
    }

    private static string Effect(SanctuaryUpgrade upgrade, int level)
    {
        switch (upgrade)
        {
            case SanctuaryUpgrade.FortifyAmmo: return $"+{SanctuaryRules.BonusDamage(level)}";
            case SanctuaryUpgrade.CombatTraining: return SanctuaryRules.StartingRiflemen(level).ToString();
            case SanctuaryUpgrade.ScrapScavenging: return $"+{SanctuaryRules.PickupBonus(level)}";
            // The first level is the shield. Every one after it adds health.
            default: return !SanctuaryRules.HasStartingShield(level) ? "NONE" : level == 1 ? "SHIELD" : $"+{SanctuaryRules.BonusHealth(level)}";
        }
    }

    // The level it talks about is the one the player would get.
    private static string Caption(SanctuaryUpgrade upgrade, int level, SanctuaryConfig config)
    {
        switch (upgrade)
        {
            case SanctuaryUpgrade.FortifyAmmo: return "BULLET DAMAGE";
            case SanctuaryUpgrade.CombatTraining: return "RIFLEMEN AT THE START";
            case SanctuaryUpgrade.ScrapScavenging:
                string vaults = SquadText.Percent(SanctuaryRules.VaultMultiplier(level) - 1f), kills = SquadText.Percent(SanctuaryRules.KillScrapMultiplier(level, config) - 1f);
                return $"SCRAP PER PICKUP\nVAULTS +{vaults}, KILLS +{kills}";
            default: return level <= 1 ? "AT THE START OF A RUN" : "HEALTH, AND THE SHIELD";
        }
    }
}
