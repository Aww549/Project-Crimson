using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>One thing a new player is told, once. Saved by name, so renaming one shows it again.</summary>
public enum TutorialBeat { SwitchLanes, OtherLane, Blast, FirstRescue, FirstSpend, FirstDowned, FirstExtract }

[Serializable]
public class TutorialStep
{
    public TutorialBeat beat;
    [Tooltip("Off leaves it out of the game.")]
    public bool isOn = true;
    [Tooltip("What the radio or the results screen says. {bonus} becomes the extraction bonus. Unused by beats that only point.")]
    [TextArea(1, 3)] public string line;
    [Tooltip("Seconds between its moment and showing it.")]
    [Min(0f)] public float delay;
    [Tooltip("How many times it may show before it gives up. 0 keeps showing it until the player has done it.")]
    [Min(0)] public int repeats;
    [Tooltip("Not before this is the player's next stage. 0 for no limit.")]
    [Min(0)] public int firstStage;
    [Tooltip("Not once the player's next stage is past this one, so nobody experienced sees it. 0 for no limit.")]
    [Min(0)] public int lastStage;
}

/// <summary>
/// The words and timing of the tutorial. The asset in Resources is the one the game uses. The values written here are
/// only the first draft, for a new asset.
/// </summary>
[CreateAssetMenu(fileName = "TutorialConfig", menuName = "The Last Mile/Tutorial Config")]
public class TutorialConfig : ScriptableObject
{
    private const string PATH = "TutorialConfig";

    [SerializeField] private List<TutorialStep> steps = new List<TutorialStep>
    {
        new TutorialStep { beat = TutorialBeat.SwitchLanes, delay = 0.6f, lastStage = 1 },
        new TutorialStep { beat = TutorialBeat.OtherLane, repeats = 1, lastStage = 3, line = "They will cross over to reach you. Switch lanes and thin them out." },
        new TutorialStep { beat = TutorialBeat.Blast, lastStage = 5 },
        new TutorialStep { beat = TutorialBeat.FirstRescue, repeats = 1, line = "Someone is alive out there! Clear the dead around them, then go get them." },
        new TutorialStep { beat = TutorialBeat.FirstSpend, repeats = 2, delay = 1.2f, firstStage = 3, lastStage = 5 },
        new TutorialStep { beat = TutorialBeat.FirstDowned, repeats = 1, line = "A Medevac works once. After it, the next defeat is permanent." },
        new TutorialStep { beat = TutorialBeat.FirstExtract, repeats = 1, line = "Extraction window open\u2014tap up top to bank +{bonus}, or push your luck." }
    };

    private static TutorialConfig loaded;

    public static TutorialConfig Loaded
    {
        get
        {
            if (loaded == null) loaded = Resources.Load<TutorialConfig>(PATH);
            if (loaded == null) loaded = CreateInstance<TutorialConfig>();
            return loaded;
        }
    }

    /// <summary>Null if the asset has no entry for it, which leaves it out of the game.</summary>
    public TutorialStep Step(TutorialBeat beat)
    {
        foreach (TutorialStep step in steps)
        {
            if (step.beat == beat) return step;
        }
        return null;
    }
}
