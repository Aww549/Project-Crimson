using System.Collections.Generic;
using UnityEngine;

/// <summary>Looks up Specialist classes and traits by their saved ids, and creates new Specialists.</summary>
public class SanctuaryManager : MonoBehaviour
{
    private const string STARTER_ARCHETYPE = "Grenadier";
    private const string STARTER_TRAIT = "Optimist";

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

    public static SanctuaryManager Instance { get; private set; }

    private readonly Dictionary<string, Trait> traitsById = new Dictionary<string, Trait>();
    private readonly Dictionary<string, SurvivorArchetype> archetypesById = new Dictionary<string, SurvivorArchetype>();
    private SurvivorArchetype[] archetypes;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        archetypes = Resources.LoadAll<SurvivorArchetype>("SurvivorArchetypes");
        foreach (SurvivorArchetype archetype in archetypes) archetypesById[archetype.name] = archetype;
        foreach (Trait trait in Resources.LoadAll<Trait>("Traits")) traitsById[trait.name] = trait;
    }

    // Start, because the save is loaded in GameDataManager.Awake.
    void Start()
    {
        GrantStarter();
    }

    /// <summary>Returns the Trait asset for a saved trait id, or null if there is none.</summary>
    public Trait GetTrait(string traitId)
    {
        return traitsById.TryGetValue(traitId, out Trait trait) ? trait : null;
    }

    /// <summary>Returns a Specialist's class, or null if its asset is gone.</summary>
    public SurvivorArchetype GetArchetype(string archetypeId)
    {
        return archetypesById.TryGetValue(archetypeId, out SurvivorArchetype archetype) ? archetype : null;
    }

    public SurvivorArchetype RandomArchetype() => archetypes[Random.Range(0, archetypes.Length)];

    public static int RollTier()
    {
        float roll = Random.value;
        if (roll < TIER_3_CHANCE) return 3;
        return roll < TIER_3_CHANCE + TIER_2_CHANCE ? 2 : 1;
    }

    /// <summary>Creates a Specialist with a random name and traits rolled for their tier.</summary>
    public Survivor CreateSpecialist(SurvivorArchetype archetype, int tier)
    {
        return new Survivor
        {
            survivorName = PickRandom(NAMES),
            archetypeName = archetype.name,
            tier = tier,
            traitIds = RollTraits(tier)
        };
    }

    private static List<string> RollTraits(int tier)
    {
        if (tier >= 3) return new List<string>(TIER_3_PERKS);

        var traits = new List<string> { PickRandom(tier == 2 ? TIER_2_PERKS : TIER_1_PERKS) };
        if (Random.value < (tier == 2 ? TIER_2_FLAW_CHANCE : TIER_1_FLAW_CHANCE)) traits.Add(PickRandom(FLAWS));
        return traits;
    }

    private static string PickRandom(string[] options) => options[Random.Range(0, options.Length)];

    // Once per save, so the skill button works from the first run.
    private void GrantStarter()
    {
        GameDataManager manager = GameDataManager.Instance;
        if (manager == null || manager.gameData.starterGranted) return;

        GameData data = manager.gameData;
        data.starterGranted = true;
        if (data.specialistRoster.Count == 0)
        {
            Survivor starter = CreateSpecialist(archetypesById[STARTER_ARCHETYPE], 1);
            starter.traitIds = new List<string> { STARTER_TRAIT }; // Everyone starts with the same one.
            data.specialistRoster.Add(starter);
            RosterRules.Deploy(data, starter);
        }
        manager.SaveGame();
    }
}
