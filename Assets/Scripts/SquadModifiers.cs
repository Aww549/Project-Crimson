using System;

/// <summary>What the deployed squad's traits add up to. Sanctuary shows it and the highway plays by it. Fractions: 0.15 is 15%.</summary>
public struct SquadModifiers
{
    public float scrapBonus;
    /// <summary>Extra Shamblers and Runners.</summary>
    public float extraZombies;
    public float cooldownReduction;

    /// <summary>Pass the lookup from trait id to Trait, which may return null.</summary>
    public static SquadModifiers Of(GameData data, Func<string, Trait> getTrait)
    {
        var total = new SquadModifiers();
        foreach (Survivor specialist in RosterRules.GetDeployed(data))
        {
            foreach (string traitId in specialist.traitIds)
            {
                Trait trait = getTrait(traitId);
                if (trait == null) continue;
                total.scrapBonus += trait.scrapBonus;
                total.extraZombies += trait.extraZombies;
                total.cooldownReduction += trait.cooldownReduction;
            }
        }
        return total;
    }
}
