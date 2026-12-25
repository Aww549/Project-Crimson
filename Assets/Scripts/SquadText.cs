using System.Collections.Generic;

/// <summary>Squad summaries shown wherever the player is about to commit to something.</summary>
public static class SquadText
{
    /// <summary>What one Specialist's traits do, one effect to a line, and what a defeat costs if there is no way back.</summary>
    public static string Effects(Survivor specialist)
    {
        var lines = new List<string>();
        foreach (string id in specialist.traitIds)
        {
            Trait trait = SanctuaryManager.Instance.GetTrait(id);
            if (trait == null) continue;
            if (trait.scrapBonus > 0f) lines.Add($"<color=#86EFAC>+{Percent(trait.scrapBonus)} SCRAP</color>");
            if (trait.cooldownReduction > 0f) lines.Add($"<color=#86EFAC>-{Percent(trait.cooldownReduction)} COOLDOWNS</color>");
            if (trait.extraZombies > 0f) lines.Add($"<color=#FB923C>+{Percent(trait.extraZombies)} ZOMBIES</color>");
            if (trait.ownCooldownPenalty > 0f) lines.Add($"<color=#FB923C>+{Percent(trait.ownCooldownPenalty)} OWN COOLDOWN</color>");
        }
        if (specialist.isScarred) lines.Add("<color=#F87171>LOST IF YOU FAIL</color>");
        return string.Join("\n", lines);
    }

    /// <summary>0.15 becomes 15%. The built-in format adds a space in some languages.</summary>
    public static string Percent(float fraction) => $"{fraction * 100f:0}%";
}
