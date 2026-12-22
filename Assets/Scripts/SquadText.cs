using System.Collections.Generic;

/// <summary>The one-line squad summary shown wherever the player is about to commit to something.</summary>
public static class SquadText
{
    public static string Describe(GameData data)
    {
        var names = new List<string>();
        foreach (Survivor specialist in RosterRules.GetDeployed(data))
        {
            SurvivorArchetype archetype = SanctuaryManager.Instance.GetArchetype(specialist.archetypeName);
            if (archetype == null) continue;
            string scarred = specialist.isScarred ? " <color=#F87171>SCARRED</color>" : "";
            names.Add($"{archetype.archetypeName} T{specialist.tier}{scarred}");
        }
        return names.Count > 0 ? "SQUAD: " + string.Join(", ", names) : "SQUAD: no Specialists";
    }
}