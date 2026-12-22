using System;
using System.Collections.Generic;

/// <summary>
/// A Specialist in the player's roster. Saved as plain text ids, because direct
/// asset references do not survive a restart.
/// </summary>
[Serializable]
public class Survivor
{
    public string survivorId = Guid.NewGuid().ToString();
    public string survivorName = "Unnamed";

    /// <summary>Asset name of the SurvivorArchetype in Resources/SurvivorArchetypes.</summary>
    public string archetypeName = string.Empty;

    /// <summary>Asset names of this Specialist's Traits. Resolve with SanctuaryManager.GetTrait.</summary>
    public List<string> traitIds = new List<string>();

    /// <summary>1 to 3. Higher tiers hit harder and roll better traits.</summary>
    public int tier = 1;

    public SurvivorStatus status =SurvivorStatus.Ready;

    /// <summary>
    /// True once the one-time Medevac is used. Separate from status, because a
    /// Scarred Specialist can still be Ready, Recovering or Downed.
    /// </summary>
    public bool isScarred;

    /// <summary>
    /// True once a Downed Specialist has lasted their one extra run. They are lost
    /// unless they get a Medevac before the player moves on.
    /// </summary>
    public bool isFinalChance;
}

// Saved as numbers: add new values at the end and never reorder.
public enum SurvivorStatus { Ready, Recovering, Downed }
