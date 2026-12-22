#if SWARM_SIM
using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>Everything one simulated player decides between runs. Every change goes through the shipping rules.</summary>
public class SwarmPolicy
{
    private static readonly SanctuaryUpgrade[] UPGRADES = (SanctuaryUpgrade[])Enum.GetValues(typeof(SanctuaryUpgrade));
    private const int SLOT = -1;

    private readonly SwarmProfile profile;
    private readonly Random random;
    private readonly GameData data;
    private readonly SanctuaryConfig config;
    private readonly CampaignTally tally;

    public SwarmPolicy(SwarmProfile profile, Random random, GameData data, SanctuaryConfig config, CampaignTally tally)
    {
        this.profile = profile;
        this.random = random;
        this.data = data;
        this.config = config;
        this.tally = tally;
    }

    // Results screen
    #region
    /// <summary>Does what the player would on the results screen, then leaves it.</summary>
    public void FinishRun(RunResult result)
    {
        tally.scarredLost += result.roster.lostForever.Count(specialist => specialist.isScarred);
        tally.untreatedLost += result.roster.lostForever.Count(specialist => !specialist.isScarred);
        if (RosterRules.IsOverCap(data)) tally.overCapEvents++;

        TakeAdRewards(ref result);
        PayForMedevacs(result);

        int before = data.specialistRoster.Count;
        RosterRules.LoseUntreated(data);
        tally.untreatedLost += before - data.specialistRoster.Count;
    }

    /// <summary>
    /// The one ad rule, the same for every profile, so that ads off and on differ only by the ads themselves:
    /// 2x Scrap after every victory or extraction, never after a defeat, and a free Medevac for everyone Downed.
    /// </summary>
    private void TakeAdRewards(ref RunResult result)
    {
        if (result.victory && RewardedAds.IsReady(AdPlacement.DoubleScrap) && RunRules.CanDoubleScrap(result))
        {
            RunResult doubled = result;
            RewardedAds.Show(AdPlacement.DoubleScrap, () => RunRules.DoubleScrap(data, ref doubled));
            result = doubled;
            tally.adDoubles++;
        }

        if (!RewardedAds.IsReady(AdPlacement.EmergencyMedevac)) return;
        foreach (Survivor specialist in Downed())
        {
            RewardedAds.Show(AdPlacement.EmergencyMedevac, () => RosterRules.MedevacFree(data, specialist));
            result.roster.finalChance.Remove(specialist);
            tally.medevacsByAd++;
        }
    }

    private void PayForMedevacs(RunResult result)
    {
        // Final chances first, then the most valuable.
        foreach (Survivor specialist in Downed().OrderByDescending(s => s.isFinalChance).ThenByDescending(s => s.tier))
        {
            if (!IsWorthSaving(specialist) || !RosterRules.Medevac(data, specialist)) continue;
            result.roster.finalChance.Remove(specialist);
            tally.medevacsByScrap++;
        }
    }

    private bool IsWorthSaving(Survivor specialist)
    {
        // Nobody plays the next run alone if they can pay to avoid it, whatever their usual rule.
        if (!data.specialistRoster.Exists(other => other.status == SurvivorStatus.Ready)) return true;

        switch (profile.medevac)
        {
            case MedevacRule.Everyone: return true;
            case MedevacRule.TierThreeOnly: return specialist.tier >= 3;
            case MedevacRule.CoinFlip: return random.NextDouble() < 0.5;
            default:
                return specialist.tier >= 2 || !data.specialistRoster.Exists(
                    other => other != specialist && other.archetypeName == specialist.archetypeName);
        }
    }

    private List<Survivor> Downed() => data.specialistRoster.FindAll(specialist => specialist.status == SurvivorStatus.Downed);
    #endregion

    // Sanctuary
    #region
    /// <summary>Gets ready for the next run.</summary>
    public void VisitSanctuary()
    {
        while (RosterRules.IsOverCap(data))
        {
            RosterRules.Dismiss(data, WhoToDismiss());
            tally.dismissed++;
        }
        Shop();
        Deploy();
    }

    private Survivor WhoToDismiss()
    {
        List<Survivor> roster = data.specialistRoster;
        switch (profile.dismiss)
        {
            case DismissRule.Random: return roster[random.Next(roster.Count)];
            case DismissRule.ScarredThenLowestTier: return roster.OrderByDescending(s => s.isScarred).ThenBy(s => s.tier).First();
            case DismissRule.LowestTierKeepPackrat: return roster.OrderBy(HasPackrat).ThenBy(s => s.tier).First();
            default: return roster.OrderBy(s => s.tier).First();
        }
    }

    private static bool HasPackrat(Survivor specialist) => specialist.traitIds.Exists(id => id.StartsWith("Packrat"));

    private void Shop()
    {
        // Before anything else, because comparing prices alone never shows what a second Specialist is worth.
        if (data.squadSlots == 1 && CanFillSecondSlot()) BuySlot();

        while (true)
        {
            int choice = profile.choosesRandomly ? RandomPurchase() : BestPurchase();
            if (choice == SLOT ? !BuySlot() : choice >= UPGRADES.Length || !BuyUpgrade(choice)) return;
        }
    }

    // Only one of each class can deploy, so a second Specialist of the same class would not fill it.
    private bool CanFillSecondSlot()
    {
        return data.specialistRoster.Where(s => s.status == SurvivorStatus.Ready).Select(s => s.archetypeName).Distinct().Count() >= 2;
    }

    private bool BuySlot()
    {
        if (!SanctuaryRules.TryBuySlot(data, config)) return false;
        tally.slotsBought++;
        return true;
    }

    private bool BuyUpgrade(int index)
    {
        if (!SanctuaryRules.TryBuy(data, UPGRADES[index], config)) return false;
        tally.upgradesBought[index]++;
        return true;
    }

    // Returns UPGRADES.Length for nothing.
    private int RandomPurchase()
    {
        var options = new List<int>();
        if (SanctuaryRules.SlotStatus(data, config) == PurchaseStatus.Available) options.Add(SLOT);
        for (int i = 0; i < UPGRADES.Length; i++)
        {
            if (SanctuaryRules.Status(data, UPGRADES[i], config) == PurchaseStatus.Available) options.Add(i);
        }
        return options.Count > 0 ? options[random.Next(options.Count)] : UPGRADES.Length;
    }

    // May be something it cannot pay for yet, which means it saves up.
    private int BestPurchase()
    {
        int best = UPGRADES.Length;
        float bestPrice = float.MaxValue;
        if (IsOnSale(SanctuaryRules.SlotStatus(data, config)))
        {
            best = SLOT;
            bestPrice = SanctuaryRules.SlotCost(data, config) / profile.slotWeight;
        }
        for (int i = 0; i < UPGRADES.Length; i++)
        {
            if (!IsOnSale(SanctuaryRules.Status(data, UPGRADES[i], config))) continue;
            float price = SanctuaryRules.Cost(data, UPGRADES[i], config) / Weight(UPGRADES[i]);
            if (price >= bestPrice) continue;
            best = i;
            bestPrice = price;
        }
        return best;
    }

    private static bool IsOnSale(PurchaseStatus status) => status == PurchaseStatus.Available || status == PurchaseStatus.TooExpensive;

    private float Weight(SanctuaryUpgrade upgrade)
    {
        switch (upgrade)
        {
            case SanctuaryUpgrade.FortifyAmmo: return profile.ammoWeight;
            case SanctuaryUpgrade.CombatTraining: return profile.trainingWeight;
            case SanctuaryUpgrade.FirstAidKit: return profile.firstAidWeight;
            default: return profile.scavengingWeight;
        }
    }

    // The highest tiers, one of each class. Starts empty, because deploying into a full squad replaces someone.
    private void Deploy()
    {
        foreach (Survivor specialist in RosterRules.GetDeployed(data)) RosterRules.Undeploy(data, specialist);

        List<Survivor> ready = data.specialistRoster.FindAll(specialist => specialist.status == SurvivorStatus.Ready);
        IEnumerable<Survivor> ranked = profile.choosesRandomly
            ? ready.OrderBy(_ => random.Next())
            : ready.OrderByDescending(s => s.tier).ThenBy(ClassRank);
        foreach (Survivor specialist in ranked)
        {
            if (data.deployedIds.Count >= RosterRules.SquadSlots(data)) return;
            if (RosterRules.WouldReplace(data, specialist) == null) RosterRules.Deploy(data, specialist);
        }
    }

    private static int ClassRank(Survivor specialist)
    {
        return specialist.archetypeName == "Grenadier" ? 0 : specialist.archetypeName == "Sniper" ? 1 : 2;
    }
    #endregion

    /// <summary>What to play to earn Scrap. Endless whenever no boss stage has been cleared yet.</summary>
    public int FarmStage()
    {
        if (!profile.farmsBosses) return SceneTransitionManager.ENDLESS;
        for (int stage = data.currentStage - 1; stage > 0; stage--)
        {
            if (CampaignRules.IsBossStage(stage)) return stage;
        }
        return SceneTransitionManager.ENDLESS;
    }
}
#endif
