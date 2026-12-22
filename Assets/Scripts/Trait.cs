using UnityEngine;

/// <summary>
/// One Specialist trait and what it changes on the highway. All modifiers are fractions: 0.15 is 15%.
/// The asset name is the trait's save id, so renaming an asset breaks existing saves.
/// </summary>
[CreateAssetMenu(fileName = "NewTrait", menuName = "The Last Mile/Trait")]
public class Trait : ScriptableObject
{
    public string traitName;
    [Tooltip("The effect in a few words, shown on the roster card. Keep it in step with the numbers below.")]
    [TextArea(2, 4)]
    public string description;
    [Tooltip("Shown as a drawback on the roster card.")]
    public bool isFlaw;

    [Header("Whole Run")]
    [Tooltip("Extra Scrap from kills and Vaults.")]
    public float scrapBonus;
    [Tooltip("Extra Shamblers and Runners.")]
    public float extraZombies;

    [Header("All Deployed Specialists")]
    public float cooldownReduction;

    [Header("This Specialist Only")]
    public float ownCooldownPenalty;
}
