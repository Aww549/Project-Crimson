using UnityEngine;
using System.Collections.Generic;

public class SanctuaryManager : MonoBehaviour
{
    public static SanctuaryManager Instance { get; private set; }

    private readonly Dictionary<string, Trait> traitsById = new Dictionary<string, Trait>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadTraits();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Covers every trait used by an archetype, which is every trait a survivor can have today.
    private void LoadTraits()
    {
        foreach (var archetype in Resources.LoadAll<SurvivorArchetype>("SurvivorArchetypes"))
        {
            foreach (var trait in archetype.traits)
            {
                if (trait != null) traitsById[trait.name] = trait;
            }
        }
    }

    /// <summary>Returns the Trait asset for a saved trait id, or null if there is none.</summary>
    public Trait GetTrait(string traitId)
    {
        return traitsById.TryGetValue(traitId, out Trait trait) ? trait : null;
    }

    /// <summary>
    /// Creates a new survivor based on a chosen Archetype, assigning its name and traits.
    /// </summary>
    /// <param name="archetype">The SurvivorArchetype asset to create the survivor from.</param>
    public void CreateAndAddSurvivor(SurvivorArchetype archetype)
    {
        if (archetype == null)
        {
            Debug.LogError("CreateAndAddSurvivor was called with a null archetype!");
            return;
        }

        var newSurvivor = new Survivor
        {
            survivorName = archetype.archetypeName.Trim(),
            archetypeName = archetype.name
        };

        foreach (var trait in archetype.traits)
        {
            if (trait != null) newSurvivor.traitIds.Add(trait.name);
        }

        GameDataManager.Instance.AddSpecialist(newSurvivor);
        Debug.Log($"Added new '{newSurvivor.survivorName}' survivor to Sanctuary.");
    }
}
