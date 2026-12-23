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
    void Start() => PrepareRoster();

    /// <summary>Repairs the loaded roster, and gives a new save its starter.</summary>
    public void PrepareRoster()
    {
        GameDataManager manager = GameDataManager.Instance;
        if (manager == null) return;

        GameData data = manager.gameData;
        int deployed = data.deployedIds.Count;
        RosterRules.RemoveInvalidDeployments(data);
        bool changed = data.deployedIds.Count != deployed;
        changed |= SpecialistRules.MakeNamesUnique(data, ROLL);
        changed |= SpecialistRules.GrantStarter(data, ROLL);
        if (changed) manager.SaveGame();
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

    /// <summary>Creates a stranded Specialist to suit the loaded roster. Needs a GameDataManager.</summary>
    public Survivor CreateRescue()
    {
        GameDataManager manager = GameDataManager.Instance;
        return SpecialistRules.CreateRescue(manager.gameData, archetypeIds, manager.RunConfig, ROLL);
    }

    /// <summary>Creates a Specialist with a free name and traits rolled for their tier. Needs a GameDataManager.</summary>
    public Survivor CreateSpecialist(SurvivorArchetype archetype, int tier)
    {
        return SpecialistRules.Create(GameDataManager.Instance.gameData, archetype.name, tier, ROLL);
    }
}
