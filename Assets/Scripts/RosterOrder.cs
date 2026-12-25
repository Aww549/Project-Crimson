using System;

/// <summary>
/// How a roster is listed: the highest Tier first, then the better traits, then by class. Drawbacks count against someone.
/// Only for showing. The save keeps everyone in the order they joined.
/// </summary>
public static class RosterOrder
{
    public static int Compare(Survivor a, Survivor b, Func<string, Trait> trait, Func<string, SurvivorArchetype> archetype)
    {
        if (a.tier != b.tier) return b.tier.CompareTo(a.tier);
        int byTraits = Worth(b, trait).CompareTo(Worth(a, trait));
        if (byTraits != 0) return byTraits;
        int byClass = Class(a, archetype).CompareTo(Class(b, archetype));
        return byClass != 0 ? byClass : string.CompareOrdinal(a.survivorName, b.survivorName);
    }

    /// <summary>What someone's traits add up to. Every effect is a fraction, so they can be compared.</summary>
    private static float Worth(Survivor specialist, Func<string, Trait> find)
    {
        float sum = 0f;
        foreach (string id in specialist.traitIds)
        {
            Trait trait = find(id);
            if (trait != null) sum += trait.scrapBonus + trait.cooldownReduction - trait.extraZombies - trait.ownCooldownPenalty;
        }
        return sum;
    }

    private static int Class(Survivor specialist, Func<string, SurvivorArchetype> find)
    {
        SurvivorArchetype archetype = find(specialist.archetypeName);
        return archetype != null ? (int)archetype.specialistClass : int.MaxValue;
    }
}
