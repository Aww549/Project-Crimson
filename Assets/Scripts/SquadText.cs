using System.Collections.Generic;

/// <summary>Squad summaries shown wherever the player is about to commit to something.</summary>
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

    /// <summary>The combined trait effects of everyone deployed.</summary>
    public static string DescribeModifiers(GameData data)
    {
        SquadModifiers squad = SquadModifiers.Of(data, SanctuaryManager.Instance.GetTrait);
        var parts = new List<string>();
        if (squad.scrapBonus > 0f) parts.Add($"<color=#86EFAC>+{Percent(squad.scrapBonus)} Scrap</color>");
        if (squad.cooldownReduction > 0f) parts.Add($"<color=#86EFAC>-{Percent(squad.cooldownReduction)} cooldowns</color>");
        if (squad.extraZombies > 0f) parts.Add($"<color=#FB923C>+{Percent(squad.extraZombies)} zombies</color>");
        return parts.Count > 0 ? string.Join("   ", parts) : "No squad trait effects";
    }

    /// <summary>0.15 becomes 15%. The built-in format adds a space in some languages.</summary>
    public static string Percent(float fraction) => $"{fraction * 100f:0}%";

    /// <summary>What a defeat would do to everyone deployed.</summary>
    public static string DescribeRisk(GameData data)
    {
        if (RosterRules.IsSquadSpared(data)) return "Nobody is at risk until Stage 1 is cleared.";

        var lost = new List<string>();
        var downed = new List<string>();
        foreach (Survivor specialist in RosterRules.GetDeployed(data))
        {
            (specialist.isScarred ? lost : downed).Add(specialist.survivorName);
        }
        if (lost.Count + downed.Count == 0) return "Nobody is at risk.";

        string text = "If the run fails:";
        if (lost.Count > 0) text += $" <color=#F87171><b>{string.Join(", ", lost)} lost forever</b></color>";
        if (lost.Count > 0 && downed.Count > 0) text += ",";
        if (downed.Count > 0) text += $" <color=#FB923C>{string.Join(", ", downed)} Downed</color>";
        return text;
    }
}
