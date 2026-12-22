using System.Collections.Generic;

/// <summary>What a finished run did to the roster.</summary>
public class RosterOutcome
{
    public readonly List<Survivor> downed = new List<Survivor>();
    public readonly List<Survivor> lostForever = new List<Survivor>();
    public Survivor rescued;
    public Survivor rescueLost;
}

/// <summary>
/// Every rule about the roster: who can deploy, and how Specialists are hurt, saved and lost.
/// Changes data only; the caller saves.
/// </summary>
public static class RosterRules
{
    public const int MAX_SLOTS = 3;
    public const string SLOT_OVERRIDE_KEY = "TheLastMile.SquadSlotOverride";

    private static readonly int[] MEDEVAC_COST_BY_TIER = { 75, 150, 250 };

    // Deployment
    #region
    /// <summary>How many Specialists can deploy at once.</summary>
    public static int SquadSlots(GameData data)
    {
#if UNITY_EDITOR
        // Set from the debug menu. Kept out of the save, so testing never unlocks slots for real.
        int slotOverride = UnityEditor.EditorPrefs.GetInt(SLOT_OVERRIDE_KEY, 0);
        if (slotOverride > 0) return slotOverride;
#endif
        return data.squadSlots;
    }

    public static bool IsDeployed(GameData data, Survivor specialist)
    {
        return data.deployedIds.Contains(specialist.survivorId);
    }

    /// <summary>
    /// Deploys a Ready Specialist. Replaces a deployed one of the same class, or the
    /// longest-deployed one if every slot is taken.
    /// </summary>
    public static bool Deploy(GameData data, Survivor specialist)
    {
        if (specialist.status != SurvivorStatus.Ready || IsDeployed(data, specialist)) return false;

        data.deployedIds.RemoveAll(id => Find(data, id)?.archetypeName == specialist.archetypeName);
        while (data.deployedIds.Count >= SquadSlots(data)) data.deployedIds.RemoveAt(0);
        data.deployedIds.Add(specialist.survivorId);
        return true;
    }

    public static void Undeploy(GameData data, Survivor specialist)
    {
        data.deployedIds.Remove(specialist.survivorId);
    }

    public static List<Survivor> GetDeployed(GameData data)
    {
        RemoveInvalidDeployments(data);
        return data.deployedIds.ConvertAll(id => Find(data, id));
    }

    /// <summary>Drops anyone who is gone, not Ready, or over the slot limit.</summary>
    public static void RemoveInvalidDeployments(GameData data)
    {
        data.deployedIds.RemoveAll(id => Find(data, id)?.status != SurvivorStatus.Ready);
        int extra = data.deployedIds.Count - SquadSlots(data);
        if (extra > 0) data.deployedIds.RemoveRange(0, extra);
    }

    private static Survivor Find(GameData data, string id)
    {
        return data.specialistRoster.Find(specialist => specialist.survivorId == id);
    }
    #endregion

    // Injury and loss
    #region
    /// <summary>Applies one finished run. A defeat counts as a run for anyone recovering.</summary>
    public static RosterOutcome ResolveRun(GameData data, bool victory, Survivor pendingRescue)
    {
        var outcome = new RosterOutcome();
        List<Survivor> deployed = GetDeployed(data);

        // Before the new rescue joins, so a rescue always sits out one full run.
        foreach (Survivor specialist in data.specialistRoster)
        {
            if (specialist.status == SurvivorStatus.Recovering) specialist.status = SurvivorStatus.Ready;
        }

        if (victory)
        {
            if (pendingRescue == null) return outcome;
            pendingRescue.status = SurvivorStatus.Recovering;
            data.specialistRoster.Add(pendingRescue);
            outcome.rescued = pendingRescue;
            return outcome;
        }

        outcome.rescueLost = pendingRescue;
        foreach (Survivor specialist in deployed)
        {
            if (specialist.isScarred)
            {
                data.specialistRoster.Remove(specialist);
                outcome.lostForever.Add(specialist);
            }
            else
            {
                specialist.status = SurvivorStatus.Downed;
                outcome.downed.Add(specialist);
            }
        }
        data.deployedIds.Clear();
        return outcome;
    }

    public static int MedevacCost(Survivor specialist) => MEDEVAC_COST_BY_TIER[specialist.tier - 1];

    public static bool CanMedevac(GameData data, Survivor specialist)
    {
        return specialist.status == SurvivorStatus.Downed && data.totalScrap >= MedevacCost(specialist);
    }

    /// <summary>The one-time save: Ready again, but Scarred for good.</summary>
    public static bool Medevac(GameData data, Survivor specialist)
    {
        if (!CanMedevac(data, specialist)) return false;

        data.totalScrap -= MedevacCost(specialist);
        specialist.status = SurvivorStatus.Ready;
        specialist.isScarred = true;
        return true;
    }
    #endregion
}
