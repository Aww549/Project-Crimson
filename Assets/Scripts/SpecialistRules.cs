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

    // No name may be in both lists: the name alone decides which body a Specialist has.
    private static readonly string[] MALE_NAMES =
    {
        "Amos", "Boone", "Carver", "Diego", "Elias", "Finch", "Grady", "Hollis", "Idris", "Jonah", "Kessler",
        "Leon", "Mercer", "Niko", "Omar", "Price", "Reyes", "Silas", "Tomas", "Ulrich", "Vance", "Yusuf"
    };
    private static readonly string[] FEMALE_NAMES =
    {
        "Alma", "Briar", "Carmen", "Dasha", "Esme", "Freya", "Greta", "Hana", "Imani", "June", "Keiko",
        "Lena", "Maeve", "Nadia", "Odessa", "Petra", "Quinn", "Rosa", "Sadie", "Tamsin", "Wren", "Zoya"
    };

    /// <summary>Creates a stranded Specialist with a rolled tier. Classes the roster has nobody of are likelier.</summary>
    public static Survivor CreateRescue(GameData data, IReadOnlyList<string> archetypeIds, RunConfig config, Func<float> roll)
    {
        string archetypeId = PickRescueClass(data, archetypeIds, RunConfig.OrDefault(config).MissingClassWeight, roll());
        return Create(data, archetypeId, RollTier(roll()), roll);
    }

    private static string PickRescueClass(GameData data, IReadOnlyList<string> archetypeIds, float missingWeight, float roll)
    {
        float total = 0f;
        foreach (string id in archetypeIds) total += Weight(id);

        float left = roll * total;
        foreach (string id in archetypeIds)
        {
            left -= Weight(id);
            if (left < 0f) return id;
        }
        return archetypeIds[archetypeIds.Count - 1]; // A roll can be exactly 1.

        float Weight(string id) => data.specialistRoster.Exists(owned => owned.archetypeName == id) ? 1f : missingWeight;
    }

    /// <summary>Creates a Specialist with traits rolled for their tier, and a name nobody in the roster has.</summary>
    public static Survivor Create(GameData data, string archetypeId, int tier, Func<float> roll)
    {
        return new Survivor
        {
            survivorName = PickName(data, roll(), MALE_NAMES, FEMALE_NAMES),
            archetypeName = archetypeId,
            tier = tier,
            traitIds = RollTraits(tier, roll)
        };
    }

    /// <summary>
    /// Renames anyone who shares a name with an earlier Specialist, which only saves from before that rule can hold.
    /// The new name is from the same list, so they keep their body. Returns true if anything changed.
    /// </summary>
    public static bool MakeNamesUnique(GameData data, Func<float> roll)
    {
        bool changed = false;
        List<Survivor> roster = data.specialistRoster;
        for (int i = 1; i < roster.Count; i++)
        {
            string name = roster[i].survivorName;
            if (roster.FindIndex(other => other.survivorName == name) == i) continue;

            if (Array.IndexOf(MALE_NAMES, name) >= 0) roster[i].survivorName = PickName(data, roll(), MALE_NAMES);
            else if (Array.IndexOf(FEMALE_NAMES, name) >= 0) roster[i].survivorName = PickName(data, roll(), FEMALE_NAMES);
            else roster[i].survivorName = PickName(data, roll(), MALE_NAMES, FEMALE_NAMES);
            changed = true;
        }
        return changed;
    }

    /// <summary>Which body a Specialist has, from the name alone. A name from neither list still always gets the same one.</summary>
    public static bool IsFemale(Survivor specialist)
    {
        if (Array.IndexOf(FEMALE_NAMES, specialist.survivorName) >= 0) return true;
        if (Array.IndexOf(MALE_NAMES, specialist.survivorName) >= 0) return false;
        int sum = 0; // Not GetHashCode, which can differ between devices.
        foreach (char letter in specialist.survivorId ?? string.Empty) sum += letter;
        return sum % 2 == 1;
    }

    // Each list is over three times as long as a full roster, so there is always a free name outside the debug menu.
    private static string PickName(GameData data, float roll, params string[][] lists)
    {
        var free = new List<string>();
        foreach (string[] list in lists)
        {
            foreach (string name in list)
            {
                if (!data.specialistRoster.Exists(other => other.survivorName == name)) free.Add(name);
            }
        }
        return Pick(free.Count > 0 ? free : (IReadOnlyList<string>)lists[0], roll);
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
            Survivor starter = Create(data, STARTER_ARCHETYPE, 1, roll);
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
