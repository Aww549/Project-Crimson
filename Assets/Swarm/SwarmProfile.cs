#if SWARM_SIM
using System;

public enum MedevacRule { Everyone, ValuableOrLastOfClass, TierThreeOnly, CoinFlip }
public enum DismissRule { ScarredThenLowestTier, LowestTier, LowestTierKeepPackrat, Random }

/// <summary>One kind of player: how well they drive, and what they care about.</summary>
public class SwarmProfile
{
    public string name;

    // Driving
    /// <summary>Seconds between seeing a reason to act and acting.</summary>
    public float reactionDelay;
    /// <summary>Chance that a needed lane change is missed for a moment.</summary>
    public float laneErrorRate;
    /// <summary>How much of their own reaction delay they allow for when weaving through pools they can already see.</summary>
    public float anticipation;
    public float vaultWeight;
    public float rescueWeight;
    /// <summary>Enemies close together that are worth a grenade. A Heavy counts as three.</summary>
    public int grenadeCluster;
    public bool grenadesVaults;
    /// <summary>Leaves Endless at the next extraction once health is below this fraction.</summary>
    public float extractBelowHealth;

    // Sanctuary. Buys whatever has the lowest price divided by weight, and saves up if that is too expensive.
    public float ammoWeight = 1f;
    public float trainingWeight = 1f;
    public float firstAidWeight = 1f;
    public float scavengingWeight = 1f;
    public float slotWeight = 1f;
    public bool choosesRandomly;
    public MedevacRule medevac;
    public DismissRule dismiss;

    /// <summary>Losses in a row on one stage before farming.</summary>
    public int lossesBeforeFarming;
    /// <summary>Farms by replaying a boss stage once one is cleared. Otherwise, and before that, farms Endless.</summary>
    public bool farmsBosses;

    private static readonly SwarmProfile[] ALL =
    {
        new SwarmProfile
        {
            name = "Careful", reactionDelay = 0.25f, laneErrorRate = 0.01f, anticipation = 1f,
            vaultWeight = 0.4f, rescueWeight = 0.8f, grenadeCluster = 4, extractBelowHealth = 0.8f,
            ammoWeight = 2f, trainingWeight = 1.2f, firstAidWeight = 5f, scavengingWeight = 0.5f, slotWeight = 1.5f,
            medevac = MedevacRule.Everyone, dismiss = DismissRule.ScarredThenLowestTier,
            lossesBeforeFarming = 2, farmsBosses = true
        },
        new SwarmProfile
        {
            name = "Balanced", reactionDelay = 0.35f, laneErrorRate = 0.03f, anticipation = 1f,
            vaultWeight = 1f, rescueWeight = 1f, grenadeCluster = 3, extractBelowHealth = 0.5f,
            medevac = MedevacRule.ValuableOrLastOfClass, dismiss = DismissRule.LowestTier,
            lossesBeforeFarming = 3, farmsBosses = true
        },
        new SwarmProfile
        {
            name = "Greedy", reactionDelay = 0.3f, laneErrorRate = 0.03f, anticipation = 1f,
            vaultWeight = 2f, rescueWeight = 1.6f, grenadeCluster = 3, grenadesVaults = true, extractBelowHealth = 0.25f,
            firstAidWeight = 0.5f, scavengingWeight = 3f, slotWeight = 3f,
            medevac = MedevacRule.TierThreeOnly, dismiss = DismissRule.LowestTierKeepPackrat,
            lossesBeforeFarming = 2
        },
        new SwarmProfile
        {
            name = "Sloppy", reactionDelay = 0.6f, laneErrorRate = 0.12f, anticipation = 0.4f,
            vaultWeight = 1f, rescueWeight = 1f, grenadeCluster = 1, extractBelowHealth = 0.4f,
            choosesRandomly = true, medevac = MedevacRule.CoinFlip, dismiss = DismissRule.Random,
            lossesBeforeFarming = 4
        }
    };

    public static SwarmProfile Find(string name)
    {
        return Array.Find(ALL, profile => string.Equals(profile.name, name, StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException($"Unknown profile {name}.");
    }
}
#endif
