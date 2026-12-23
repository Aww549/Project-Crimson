using System.Collections.Generic;
using UnityEngine;

/// <summary>What a finished run did to the roster.</summary>
public class RosterOutcome
{
    public readonly List<Survivor> downed = new List<Survivor>();
    public readonly List<Survivor> lostForever = new List<Survivor>();
    /// <summary>Downed before this run, and lost unless they get a Medevac now.</summary>
    public readonly List<Survivor> finalChance = new List<Survivor>();
    public readonly List<Survivor> saved = new List<Survivor>();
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
    public const int ROSTER_CAP = 6;
    public const string SLOT_OVERRIDE_KEY = "TheLastMile.SquadSlotOverride";

    private static readonly int[] MEDEVAC_COST_BY_TIER = { 75, 150, 250 };

    // Deployment
    #region
    /// <summary>How many Specialists can deploy at once.</summary>
    public static int SquadSlots(GameData data)
    {
#if UNITY_EDITOR
        // Set from the debug menu. Kept out of the save, so testing never unlocks slots for real.
        // Headless runs share these preferences, so they ignore it.
        int slotOverride = Application.isBatchMode ? 0 : UnityEditor.EditorPrefs.GetInt(SLOT_OVERRIDE_KEY, 0);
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

        Survivor replaced = WouldReplace(data, specialist);
        if (replaced != null) Undeploy(data, replaced);
        data.deployedIds.Add(specialist.survivorId);
        return true;
    }

    /// <summary>Who Deploy would send back to make room, or null if nobody has to leave.</summary>
    public static Survivor WouldReplace(GameData data, Survivor specialist)
    {
        List<Survivor> deployed = GetDeployed(data);
        Survivor sameClass = deployed.Find(other => other.archetypeName == specialist.archetypeName);
        if (sameClass != null) return sameClass;
        return deployed.Count >= SquadSlots(data) ? deployed[0] : null;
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

    /// <summary>Drops anyone who is gone, not Ready, over the slot limit, or of the same class as someone deployed later.</summary>
    public static void RemoveInvalidDeployments(GameData data)
    {
        data.deployedIds.RemoveAll(id => Find(data, id)?.status != SurvivorStatus.Ready);
        // Deploy never allows a pair, but a save from before that rule can hold one.
        for (int i = data.deployedIds.Count - 2; i >= 0; i--)
        {
            string archetype = Find(data, data.deployedIds[i]).archetypeName;
            for (int later = i + 1; later < data.deployedIds.Count; later++)
            {
                if (Find(data, data.deployedIds[later]).archetypeName != archetype) continue;
                data.deployedIds.RemoveAt(i);
                break;
            }
        }
        int extra = data.deployedIds.Count - SquadSlots(data);
        if (extra > 0) data.deployedIds.RemoveRange(0, extra);
    }

    /// <summary>A rescue can push the roster over the cap. No run can start until it is back under.</summary>
    public static bool IsOverCap(GameData data) => data.specialistRoster.Count > ROSTER_CAP;

    /// <summary>Sends a Specialist away for good.</summary>
    public static void Dismiss(GameData data, Survivor specialist)
    {
        Undeploy(data, specialist);
        data.specialistRoster.Remove(specialist);
    }

    /// <summary>
    /// Who has to leave to get the roster back under its cap: the newest, so nobody loses a veteran by tapping on.
    /// Leaves out anyone on their final chance, because the next run loses them first and that may already make room.
    /// </summary>
    public static List<Survivor> NewestOverCap(GameData data, Survivor justRescued)
    {
        var leaving = new List<Survivor>();
        List<Survivor> staying = data.specialistRoster.FindAll(specialist => !specialist.isFinalChance);
        while (staying.Count > ROSTER_CAP)
        {
            // Not always the last one: a late ad reward puts someone who was lost back at the end.
            Survivor newest = staying.Contains(justRescued) ? justRescued : staying[staying.Count - 1];
            staying.Remove(newest);
            leaving.Add(newest);
        }
        return leaving;
    }

    private static Survivor Find(GameData data, string id)
    {
        return data.specialistRoster.Find(specialist => specialist.survivorId == id);
    }
    #endregion

    // Injury and loss
    #region
    /// <summary>Until Stage 1 is cleared, a defeat in any mode hurts nobody: a new player is still learning to steer.</summary>
    public static bool IsSquadSpared(GameData data) => !CampaignRules.IsCleared(data, 1);

    /// <summary>Applies one finished run. A defeat counts as a run for anyone recovering or Downed.</summary>
    public static RosterOutcome ResolveRun(GameData data, bool victory, Survivor pendingRescue)
    {
        var outcome = new RosterOutcome();
        List<Survivor> deployed = GetDeployed(data);

        // Before this run changes anyone, so a rescue always sits out one full run and a
        // newly Downed Specialist always gets one.
        foreach (Survivor specialist in data.specialistRoster)
        {
            if (specialist.status == SurvivorStatus.Recovering)
            {
                specialist.status = SurvivorStatus.Ready;
            }
            else if (specialist.status == SurvivorStatus.Downed)
            {
                specialist.isFinalChance = true;
                outcome.finalChance.Add(specialist);
            }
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
        if (IsSquadSpared(data)) return outcome;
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
        Treat(specialist);
        return true;
    }

    /// <summary>
    /// The same one-time save, paid for with an ad. The reward can arrive after the player has moved on
    /// and the Specialist was lost, so it brings them back.
    /// </summary>
    public static bool MedevacFree(GameData data, Survivor specialist)
    {
        if (specialist.status != SurvivorStatus.Downed) return false;

        if (!data.specialistRoster.Contains(specialist)) data.specialistRoster.Add(specialist);
        Treat(specialist);
        return true;
    }

    private static void Treat(Survivor specialist)
    {
        specialist.status = SurvivorStatus.Ready;
        specialist.isScarred = true;
        specialist.isFinalChance = false;
    }

    /// <summary>
    /// Loses everyone on their final chance whose Medevac the player cannot pay for, even with
    /// the extra Scrap still on offer.
    /// </summary>
    public static void LoseUnaffordable(GameData data, RosterOutcome outcome, int extraScrap)
    {
        for (int i = outcome.finalChance.Count - 1; i >= 0; i--)
        {
            Survivor specialist = outcome.finalChance[i];
            if (data.totalScrap + extraScrap >= MedevacCost(specialist)) continue;

            outcome.finalChance.RemoveAt(i);
            outcome.lostForever.Add(specialist);
            data.specialistRoster.Remove(specialist);
        }
    }

    /// <summary>Loses everyone still on their final chance. Returns true if that was anyone.</summary>
    public static bool LoseUntreated(GameData data)
    {
        return data.specialistRoster.RemoveAll(specialist => specialist.isFinalChance) > 0;
    }
    #endregion
}
