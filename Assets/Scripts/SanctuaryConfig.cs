using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>The price and tier caps of one upgrade.</summary>
[Serializable]
public class UpgradeTuning
{
    [Tooltip("Price of the first level.")]
    [SerializeField, Min(0)] private int baseCost;
    [Tooltip("Added to the price with every level bought.")]
    [SerializeField, Min(0)] private int costPerLevel;
    [Tooltip("Highest level at Sanctuary Tier 1, 2, 3 and so on. Tiers past the end use the last one, which is also the maximum.")]
    [SerializeField] private int[] levelCaps;

    public UpgradeTuning(int baseCost, int costPerLevel, params int[] levelCaps)
    {
        this.baseCost = baseCost;
        this.costPerLevel = costPerLevel;
        this.levelCaps = levelCaps;
    }

    public int MaxLevel => levelCaps[levelCaps.Length - 1];

    public int LevelCap(int tier) => levelCaps[Mathf.Clamp(tier, 1, levelCaps.Length) - 1];

    public int Cost(int levelsBought) => baseCost + levelsBought * costPerLevel;
}

/// <summary>The price of one Squad Slot, and the Sanctuary Tier that sells it.</summary>
[Serializable]
public class SlotTuning
{
    [SerializeField, Min(0)] private int cost;
    [SerializeField, Min(1)] private int requiredTier;

    public SlotTuning(int cost, int requiredTier)
    {
        this.cost = cost;
        this.requiredTier = requiredTier;
    }

    public int Cost => cost;
    public int RequiredTier => requiredTier;
}

/// <summary>
/// Sanctuary's economy tuning. Read-only at runtime. The values written here are the defaults
/// that SanctuaryRules uses when it is given no config.
/// </summary>
[CreateAssetMenu(fileName = "SanctuaryConfig", menuName = "The Last Mile/Sanctuary Config")]
public class SanctuaryConfig : ScriptableObject
{
    [Tooltip("Clearing these stages unlocks Tier 2, Tier 3 and so on. Must be in rising order. Add to the end for new Locations.")]
    [SerializeField] private List<int> tierUnlockStages = new List<int> { 5, 15, 30 };

    [Header("Upgrades")]
    [SerializeField] private UpgradeTuning fortifyAmmo = new UpgradeTuning(50, 25, 5, 10, 15, 20);
    [SerializeField] private UpgradeTuning combatTraining = new UpgradeTuning(50, 25, 5, 10, 15, 20);
    [SerializeField] private UpgradeTuning firstAidKit = new UpgradeTuning(150, 100, 2, 3, 4, 5);
    [SerializeField] private UpgradeTuning scrapScavenging = new UpgradeTuning(50, 25, 5, 10, 15, 20);
    [Tooltip("Extra Scrap from kills for every Scrap Scavenging level bought. 0.05 is 5%.")]
    [SerializeField, Min(0f)] private float killScrapPerScavengingLevel = 0.05f;

    [Tooltip("Multiplies the price of every level above the Tier 2 cap, where income is much higher.")]
    [SerializeField, Min(1f)] private float lateCostScale = 1.6f;

    [Header("Squad Slots")]
    [Tooltip("Slot 2, then Slot 3. The first slot is free.")]
    [SerializeField] private List<SlotTuning> squadSlots = new List<SlotTuning> { new SlotTuning(300, 1), new SlotTuning(800, 2) };

    public IReadOnlyList<int> TierUnlockStages => tierUnlockStages;
    public IReadOnlyList<SlotTuning> SquadSlots => squadSlots;
    public float KillScrapPerScavengingLevel => killScrapPerScavengingLevel;
    public float LateCostScale => lateCostScale;

    public UpgradeTuning Upgrade(SanctuaryUpgrade upgrade)
    {
        switch (upgrade)
        {
            case SanctuaryUpgrade.FortifyAmmo: return fortifyAmmo;
            case SanctuaryUpgrade.CombatTraining: return combatTraining;
            case SanctuaryUpgrade.FirstAidKit: return firstAidKit;
            case SanctuaryUpgrade.ScrapScavenging: return scrapScavenging;
            default: throw new ArgumentOutOfRangeException(nameof(upgrade));
        }
    }
}
