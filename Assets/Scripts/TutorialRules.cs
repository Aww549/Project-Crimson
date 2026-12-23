using System;
using UnityEngine;

/// <summary>What one player has seen of one beat.</summary>
[Serializable]
public class TutorialProgress
{
    public string beat;
    public int timesShown;
    public bool isDone;
}

/// <summary>Every rule about which tutorial beats a player still needs. Changes data only; the caller saves.</summary>
public static class TutorialRules
{
    /// <summary>Set by the debug tools. Shows every beat again, however far the save has come, until the app closes.</summary>
    public static bool IsReplaying { get; private set; }

    // Statics outlive Play Mode when the Editor skips its domain reload.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void StopReplaying() => IsReplaying = false;

    /// <summary>True while the player has not learned this, and is not too experienced to be told.</summary>
    public static bool IsNeeded(GameData data, TutorialBeat beat)
    {
        TutorialStep step = TutorialConfig.Loaded.Step(beat);
        if (step == null || !step.isOn) return false;
        TutorialProgress progress = Find(data, beat);
        if (progress != null && progress.isDone) return false;
        if (IsReplaying) return true;
        if (beat == TutorialBeat.FirstSpend && HasBoughtAnything(data)) return false;
        return step.lastStage == 0 || data.currentStage <= step.lastStage;
    }

    /// <summary>True if it may be put on screen now: needed, not too early, and not already shown often enough.</summary>
    public static bool MayShow(GameData data, TutorialBeat beat)
    {
        if (!IsNeeded(data, beat)) return false;
        TutorialStep step = TutorialConfig.Loaded.Step(beat);
        if (!IsReplaying && data.currentStage < step.firstStage) return false;
        TutorialProgress progress = Find(data, beat);
        return step.repeats == 0 || progress == null || progress.timesShown < step.repeats;
    }

    public static void MarkShown(GameData data, TutorialBeat beat) => FindOrAdd(data, beat).timesShown++;

    public static void MarkDone(GameData data, TutorialBeat beat) => FindOrAdd(data, beat).isDone = true;

    /// <summary>True while Sanctuary should point at the first upgrade: nothing bought yet, and enough Scrap for it.</summary>
    public static bool PointsAt(GameData data, SanctuaryUpgrade upgrade, SanctuaryConfig config)
    {
        return upgrade == SanctuaryUpgrade.FortifyAmmo && IsNeeded(data, TutorialBeat.FirstSpend)
            && SanctuaryRules.Status(data, upgrade, config) == PurchaseStatus.Available;
    }

    /// <summary>For the debug tools.</summary>
    public static void Replay(GameData data)
    {
        data.tutorial.Clear();
        IsReplaying = true;
    }

    // Saves from before the tutorial do not say so themselves.
    private static bool HasBoughtAnything(GameData data)
    {
        return data.fortifyAmmoLevel > 1 || data.combatTrainingLevel > 1 || data.firstAidKitLevel > 0
            || data.scrapScavengingLevel > 1 || data.squadSlots > 1;
    }

    private static TutorialProgress Find(GameData data, TutorialBeat beat)
    {
        string name = beat.ToString();
        return data.tutorial.Find(progress => progress.beat == name);
    }

    private static TutorialProgress FindOrAdd(GameData data, TutorialBeat beat)
    {
        TutorialProgress progress = Find(data, beat);
        if (progress != null) return progress;
        progress = new TutorialProgress { beat = beat.ToString() };
        data.tutorial.Add(progress);
        return progress;
    }
}
