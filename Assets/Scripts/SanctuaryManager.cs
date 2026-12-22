using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>Looks up Specialist classes and traits by their saved ids, and creates new Specialists.</summary>
public class SanctuaryManager : MonoBehaviour
{
    private static readonly Func<float> ROLL = () => Random.value;

    public static SanctuaryManager Instance { get; private set; }

    private readonly Dictionary<string, Trait> traitsById = new Dictionary<string, Trait>();
    private readonly Dictionary<string, SurvivorArchetype> archetypesById = new Dictionary<string, SurvivorArchetype>();
    private string[] archetypeIds;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SurvivorArchetype[] archetypes = Resources.LoadAll<SurvivorArchetype>("SurvivorArchetypes");
        foreach (SurvivorArchetype archetype in archetypes) archetypesById[archetype.name] = archetype;
        archetypeIds = Array.ConvertAll(archetypes, archetype => archetype.name);
        foreach (Trait trait in Resources.LoadAll<Trait>("Traits")) traitsById[trait.name] = trait;
    }

    // Start, because the save is loaded in GameDataManager.Awake.
    void Start()
    {
        GameDataManager manager = GameDataManager.Instance;
        if (manager != null && SpecialistRules.GrantStarter(manager.gameData, ROLL)) manager.SaveGame();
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

    /// <summary>Creates a stranded Specialist of any class and tier.</summary>
    public Survivor CreateRescue() => SpecialistRules.CreateRescue(archetypeIds, ROLL);

    /// <summary>Creates a Specialist with a random name and traits rolled for their tier.</summary>
    public Survivor CreateSpecialist(SurvivorArchetype archetype, int tier)
    {
        return SpecialistRules.Create(archetype.name, tier, ROLL);
    }
}
