using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Every rule about what a new Specialist is like: class, tier, name and traits. Changes data only; the caller saves.
/// Randomness is passed in as a function that returns a new 0-1 roll on every call.
/// </summary>
public static class SpecialistRules
{
    private const string STARTER_ARCHETYPE = "Grenadier";
    private const string STARTER_TRAIT = "Optimist";

    /// <summary>The best a Specialist can roll.</summary>
    public const int TOP_TIER = 3;

    private const float TIER_3_CHANCE = 0.05f;
    private const float TIER_2_CHANCE = 0.25f;
    private const float TIER_1_FLAW_CHANCE = 0.6f;
    private const float TIER_2_FLAW_CHANCE = 0.2f;

    // Trait ids, which are asset names in Resources/Traits.
    private static readonly string[] TIER_1_PERKS = { "Packrat", "Optimist" };
    private static readonly string[] TIER_2_PERKS = { "Packrat II", "Optimist II" };
    private static readonly string[] TIER_3_PERKS = { "Packrat III", "Optimist II" }; // Always both.
    private static readonly string[] FLAWS = { "Clumsy", "Loud" };

    private static readonly string[] NAMES =
    {
        "Alvarez", "Boone", "Carver", "Dasha", "Ellis", "Finch", "Grady", "Hollis", "Imani", "Jonah",
        "Kessler", "Lena", "Mercer", "Nadia", "Okafor", "Price", "Quinn", "Reyes", "Sato", "Tamsin",
        "Ulrich", "Vance", "Wren", "Yusuf", "Zoya"
    };

    /// <summary>Creates a stranded Specialist: any class, with a rolled tier.</summary>
    public static Survivor CreateRescue(IReadOnlyList<string> archetypeIds, Func<float> roll)
    {
        string archetypeId = Pick(archetypeIds, roll());
        return Create(archetypeId, RollTier(roll()), roll);
    }

    /// <summary>Creates a Specialist with a random name and traits rolled for their tier.</summary>
    public static Survivor Create(string archetypeId, int tier, Func<float> roll)
    {
        return new Survivor
        {
            survivorName = Pick(NAMES, roll()),
            archetypeName = archetypeId,
            tier = tier,
            traitIds = RollTraits(tier, roll)
        };
    }

    public static int RollTier(float roll)
    {
        if (roll < TIER_3_CHANCE) return 3;
        return roll < TIER_3_CHANCE + TIER_2_CHANCE ? 2 : 1;
    }

    /// <summary>Once per save, so the skill button works from the first run. Returns true if anything changed.</summary>
    public static bool GrantStarter(GameData data, Func<float> roll)
    {
        if (data.starterGranted) return false;

        data.starterGranted = true;
        if (data.specialistRoster.Count == 0)
        {
            Survivor starter = Create(STARTER_ARCHETYPE, 1, roll);
            starter.traitIds = new List<string> { STARTER_TRAIT }; // Everyone starts with the same one.
            data.specialistRoster.Add(starter);
            RosterRules.Deploy(data, starter);
        }
        return true;
    }

    private static List<string> RollTraits(int tier, Func<float> roll)
    {
        if (tier >= 3) return new List<string>(TIER_3_PERKS);

        var traits = new List<string> { Pick(tier == 2 ? TIER_2_PERKS : TIER_1_PERKS, roll()) };
        if (roll() < (tier == 2 ? TIER_2_FLAW_CHANCE : TIER_1_FLAW_CHANCE)) traits.Add(Pick(FLAWS, roll()));
        return traits;
    }

    // A roll can be exactly 1, which must still land on the last option.
    private static string Pick(IReadOnlyList<string> options, float roll)
    {
        return options[Mathf.Min((int)(roll * options.Count), options.Count - 1)];
    }
}
