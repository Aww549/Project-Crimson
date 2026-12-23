using System;
using UnityEngine;

public enum SanctuaryUpgrade { FortifyAmmo, CombatTraining, FirstAidKit, ScrapScavenging }

/// <summary>Whether something can be bought, and if not, why.</summary>
public enum PurchaseStatus { Available, TooExpensive, TierCapped, Maxed }

/// <summary>
/// Every rule about Sanctuary's tier, prices and upgrade effects. Changes data only; the caller saves.
/// Pass a null config to use the default tuning.
/// </summary>
public static class SanctuaryRules
{
    // Levels above this tier's cap cost more.
    private const int LAST_BASE_PRICE_TIER = 2;
    private const int LATE_PRICE_STEP = 5;
    private const float DAMAGE_PER_FORTIFY_LEVEL = 2f;
    private const int HEALTH_PER_FIRST_AID_LEVEL = 20;
    private const float VAULT_BONUS_PER_SCAVENGING_LEVEL = 0.1f;

    private static SanctuaryConfig defaultConfig;

    // Tier
    #region
    /// <summary>Always worked out from campaign progress, so it can never disagree with it.</summary>
    public static int Tier(GameData data, SanctuaryConfig config)
    {
        int tier = 1;
        foreach (int stage in OrDefault(config).TierUnlockStages)
        {
            if (!CampaignRules.IsCleared(data, stage)) break;
            tier++;
        }
        return tier;
    }

    /// <summary>The stage to clear for the next tier, or 0 at the highest one.</summary>
    public static int NextTierStage(GameData data, SanctuaryConfig config)
    {
        return StageForTier(Tier(data, config) + 1, config);
    }

    private static int StageForTier(int tier, SanctuaryConfig config)
    {
        var stages = OrDefault(config).TierUnlockStages;
        return tier >= 2 && tier - 2 < stages.Count ? stages[tier - 2] : 0;
    }
    #endregion

    // Upgrades
    #region
    public static int Level(GameData data, SanctuaryUpgrade upgrade) => LevelField(data, upgrade);

    /// <summary>The highest level sold at the current tier. An older save may already be above it, and keeps its level.</summary>
    public static int LevelCap(GameData data, SanctuaryUpgrade upgrade, SanctuaryConfig config)
    {
        return OrDefault(config).Upgrade(upgrade).LevelCap(Tier(data, config));
    }

    /// <summary>The price of the next level.</summary>
    public static int Cost(GameData data, SanctuaryUpgrade upgrade, SanctuaryConfig config)
    {
        // First Aid starts unbought at 0. The others start at 1.
        int startLevel = upgrade == SanctuaryUpgrade.FirstAidKit ? 0 : 1;
        int level = Level(data, upgrade);
        UpgradeTuning tuning = OrDefault(config).Upgrade(upgrade);
        int cost = tuning.Cost(level - startLevel);
        if (level < tuning.LevelCap(LAST_BASE_PRICE_TIER)) return cost;
        return Mathf.RoundToInt(cost * OrDefault(config).LateCostScale / LATE_PRICE_STEP) * LATE_PRICE_STEP;
    }

    public static PurchaseStatus Status(GameData data, SanctuaryUpgrade upgrade, SanctuaryConfig config)
    {
        int level = Level(data, upgrade);
        if (level >= OrDefault(config).Upgrade(upgrade).MaxLevel) return PurchaseStatus.Maxed;
        if (level >= LevelCap(data, upgrade, config)) return PurchaseStatus.TierCapped;
        return Afford(data, Cost(data, upgrade, config));
    }

    /// <summary>The stage to clear before a tier-capped upgrade can be bought again, or 0 if no tier allows it.</summary>
    public static int UnlockStage(GameData data, SanctuaryUpgrade upgrade, SanctuaryConfig config)
    {
        UpgradeTuning tuning = OrDefault(config).Upgrade(upgrade);
        int highestTier = OrDefault(config).TierUnlockStages.Count + 1;
        for (int tier = Tier(data, config); tier <= highestTier; tier++)
        {
            if (tuning.LevelCap(tier) > Level(data, upgrade)) return StageForTier(tier, config);
        }
        return 0;
    }

    public static bool TryBuy(GameData data, SanctuaryUpgrade upgrade, SanctuaryConfig config)
    {
        if (Status(data, upgrade, config) != PurchaseStatus.Available) return false;

        data.totalScrap -= Cost(data, upgrade, config);
        LevelField(data, upgrade)++;
        return true;
    }

    private static ref int LevelField(GameData data, SanctuaryUpgrade upgrade)
    {
        switch (upgrade)
        {
            case SanctuaryUpgrade.FortifyAmmo: return ref data.fortifyAmmoLevel;
            case SanctuaryUpgrade.CombatTraining: return ref data.combatTrainingLevel;
            case SanctuaryUpgrade.FirstAidKit: return ref data.firstAidKitLevel;
            case SanctuaryUpgrade.ScrapScavenging: return ref data.scrapScavengingLevel;
            default: throw new ArgumentOutOfRangeException(nameof(upgrade));
        }
    }
    #endregion

    // Squad Slots. These use the save, not the debug override, which only changes who can deploy.
    #region
    /// <summary>The price of the next slot, or 0 if every slot is owned.</summary>
    public static int SlotCost(GameData data, SanctuaryConfig config) => NextSlot(data, config)?.Cost ?? 0;

    public static PurchaseStatus SlotStatus(GameData data, SanctuaryConfig config)
    {
        SlotTuning next = NextSlot(data, config);
        if (next == null) return PurchaseStatus.Maxed;
        if (Tier(data, config) < next.RequiredTier) return PurchaseStatus.TierCapped;
        return Afford(data, next.Cost);
    }

    /// <summary>The stage to clear before the next slot goes on sale, or 0 if it already is.</summary>
    public static int SlotUnlockStage(GameData data, SanctuaryConfig config)
    {
        SlotTuning next = NextSlot(data, config);
        return next == null || Tier(data, config) >= next.RequiredTier ? 0 : StageForTier(next.RequiredTier, config);
    }

    public static bool TryBuySlot(GameData data, SanctuaryConfig config)
    {
        if (SlotStatus(data, config) != PurchaseStatus.Available) return false;

        data.totalScrap -= SlotCost(data, config);
        data.squadSlots++;
        return true;
    }

    private static SlotTuning NextSlot(GameData data, SanctuaryConfig config)
    {
        var slots = OrDefault(config).SquadSlots;
        int index = data.squadSlots - 1; // The first slot is free and not in the list.
        return index < slots.Count && data.squadSlots < RosterRules.MAX_SLOTS ? slots[index] : null;
    }
    #endregion

    // Effects on the highway, by upgrade level
    #region
    /// <summary>The leader counts as one. More riflemen fire faster.</summary>
    public static int StartingRiflemen(int level) => level;

    public static float BonusDamage(int level) => (level - 1) * DAMAGE_PER_FORTIFY_LEVEL;

    /// <summary>First Aid level 1 is the starting shield. Every level after that is extra health.</summary>
    public static bool HasStartingShield(int level) => level > 0;

    public static int BonusHealth(int level) => Mathf.Max(0, level - 1) * HEALTH_PER_FIRST_AID_LEVEL;

    /// <summary>Added to the value of every Scrap pickup.</summary>
    public static int PickupBonus(int level) => level - 1;

    public static float VaultMultiplier(int level)
    {
        return 1f + (level - 1) * VAULT_BONUS_PER_SCAVENGING_LEVEL;
    }

    /// <summary>Scrap Scavenging's share of the Scrap paid for kills.</summary>
    public static float KillScrapMultiplier(int level, SanctuaryConfig config)
    {
        return 1f + (level - 1) * OrDefault(config).KillScrapPerScavengingLevel;
    }
    #endregion

    /// <summary>Whether any upgrade or Squad Slot can be bought right now.</summary>
    public static bool CanBuyAnything(GameData data, SanctuaryConfig config)
    {
        if (SlotStatus(data, config) == PurchaseStatus.Available) return true;
        foreach (SanctuaryUpgrade upgrade in Enum.GetValues(typeof(SanctuaryUpgrade)))
        {
            if (Status(data, upgrade, config) == PurchaseStatus.Available) return true;
        }
        return false;
    }

    private static PurchaseStatus Afford(GameData data, int cost)
    {
        return data.totalScrap >= cost ? PurchaseStatus.Available : PurchaseStatus.TooExpensive;
    }

    private static SanctuaryConfig OrDefault(SanctuaryConfig config)
    {
        if (config != null) return config;
        if (defaultConfig == null)
        {
            defaultConfig = ScriptableObject.CreateInstance<SanctuaryConfig>();
            defaultConfig.hideFlags = HideFlags.HideAndDontSave;
        }
        return defaultConfig;
    }
}
