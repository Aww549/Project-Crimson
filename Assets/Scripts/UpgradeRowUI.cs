using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>One thing Sanctuary sells: an upgrade, or the next Squad Slot. Keeps itself up to date while it is showing.</summary>
public class UpgradeRowUI : MonoBehaviour
{
    public const float HEIGHT = 240f;
    private static readonly Vector2 CARD_SIZE = new Vector2(900f, 220f);
    private static readonly Color LEVEL_COLOR = new Color32(251, 191, 36, 255);

    private SanctuaryUpgrade? upgrade; // Null sells Squad Slots.
    private TextMeshProUGUI levelText;
    private TextMeshProUGUI nowText;
    private TextMeshProUGUI nextText;
    private Button buyButton;
    private RectTransform levelFill;
    private PurchaseFlash flash;
    private ButtonGlow buyGlow;

    /// <summary>Adds a row to an inactive panel. Pass null to sell Squad Slots.</summary>
    public static void Create(MenuFactory factory, Transform panel, SanctuaryUpgrade? upgrade, float offset)
    {
        string title = Title(upgrade);
        RectTransform strip = MenuFactory.TopStrip(panel, title + " Row", offset, HEIGHT);
        strip.gameObject.AddComponent<UpgradeRowUI>().Build(factory, upgrade, title);
    }

    private void Build(MenuFactory factory, SanctuaryUpgrade? sold, string title)
    {
        upgrade = sold;
        MenuFactory.Card(transform, Vector2.zero, CARD_SIZE);
        flash = PurchaseFlash.Create(transform, CARD_SIZE);
        factory.LeftLabel(transform, "Title", new Vector2(-140f, 68f), new Vector2(580f, 60f), 48f).text = title;
        levelText = factory.LeftLabel(transform, "Level", new Vector2(-140f, 20f), new Vector2(580f, 44f), 34f);
        flash.SetText(levelText);
        levelFill = MenuFactory.Bar(transform, new Vector2(-140f, -98f), new Vector2(580f, 8f), LEVEL_COLOR);
        nowText = factory.LeftLabel(transform, "Now", new Vector2(-140f, -28f), new Vector2(580f, 44f), 34f);
        nextText = factory.LeftLabel(transform, "Next", new Vector2(-140f, -72f), new Vector2(580f, 44f), 34f);
        buyButton = factory.Button(transform, "Buy " + title, new Vector2(310f, 0f), new Vector2(240f, 170f), Buy);
        buyGlow = ButtonGlow.Behind((RectTransform)buyButton.transform);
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
        int level = SanctuaryRules.Level(data, shown);
        int cap = SanctuaryRules.LevelCap(data, shown, config);
        PurchaseStatus status = SanctuaryRules.Status(data, shown, config);

        // Above the cap only in a save from before caps existed.
        levelText.text = level > cap ? $"LEVEL {level} (CAP {cap})" : $"LEVEL {level}/{cap}";
        MenuFactory.SetBar(levelFill, (float)level / cap);
        nowText.text = "Now: " + Effect(shown, level, config);
        nextText.text = status == PurchaseStatus.Maxed ? "" : $"<color=#86EFAC>Next: {Effect(shown, level + 1, config)}</color>";
        buyGlow.IsOn = TutorialRules.PointsAt(data, shown, config);
        ShowPrice(data, status, SanctuaryRules.Cost(data, shown, config), SanctuaryRules.UnlockStage(data, shown, config));
    }

    private void ShowSlots(GameData data, SanctuaryConfig config)
    {
        PurchaseStatus status = SanctuaryRules.SlotStatus(data, config);
        levelText.text = $"SLOTS {data.squadSlots}/{RosterRules.MAX_SLOTS}";
        MenuFactory.SetBar(levelFill, (float)data.squadSlots / RosterRules.MAX_SLOTS);
        nowText.text = $"Now: deploy {data.squadSlots}";
        nextText.text = status == PurchaseStatus.Maxed ? "" : $"<color=#86EFAC>Next: deploy {data.squadSlots + 1}, one per class</color>";
        ShowPrice(data, status, SanctuaryRules.SlotCost(data, config), SanctuaryRules.SlotUnlockStage(data, config));
    }

    private void ShowPrice(GameData data, PurchaseStatus status, int cost, int unlockStage)
    {
        string text = status == PurchaseStatus.Available ? $"BUY\n{cost} SCRAP"
            : status == PurchaseStatus.TooExpensive ? $"{cost} SCRAP\nNEED {cost - data.totalScrap} MORE"
            : status == PurchaseStatus.TierCapped ? $"CLEAR\nSTAGE {unlockStage}"
            : "MAX";
        MenuFactory.SetMainButton(buyButton, text, status == PurchaseStatus.Available);
    }

    private static string Title(SanctuaryUpgrade? upgrade)
    {
        switch (upgrade)
        {
            case SanctuaryUpgrade.FortifyAmmo: return "FORTIFY AMMO";
            case SanctuaryUpgrade.CombatTraining: return "COMBAT TRAINING";
            case SanctuaryUpgrade.FirstAidKit: return "FIRST AID KIT";
            case SanctuaryUpgrade.ScrapScavenging: return "SCRAP SCAVENGING";
            default: return "SQUAD SLOTS";
        }
    }

    private static string Effect(SanctuaryUpgrade upgrade, int level, SanctuaryConfig config)
    {
        switch (upgrade)
        {
            case SanctuaryUpgrade.FortifyAmmo: return $"+{SanctuaryRules.BonusDamage(level)} bullet damage";
            case SanctuaryUpgrade.CombatTraining: return $"start with {SanctuaryRules.StartingRiflemen(level)} in the squad";
            case SanctuaryUpgrade.ScrapScavenging:
                string vaults = SquadText.Percent(SanctuaryRules.VaultMultiplier(level) - 1f);
                string kills = SquadText.Percent(SanctuaryRules.KillScrapMultiplier(level, config) - 1f);
                return $"+{SanctuaryRules.PickupBonus(level)} pickups, +{vaults} Vaults, +{kills} kills";
            default:
                if (!SanctuaryRules.HasStartingShield(level)) return "no protection";
                int health = SanctuaryRules.BonusHealth(level);
                return health > 0 ? $"starting shield, +{health} HP" : "starting shield";
        }
    }
}
