using UnityEngine;

/// <summary>
/// Tuning for run payouts and rescues. Read-only at runtime. The values written here are the defaults
/// that RunRules and RescueRules use when they are given no config.
/// </summary>
[CreateAssetMenu(fileName = "RunConfig", menuName = "The Last Mile/Run Config")]
public class RunConfig : ScriptableObject
{
    [Header("Kill Bonus")]
    [Tooltip("The bonus rises once for every this many kills.")]
    [SerializeField, Min(1)] private int killsPerBonusStep = 10;
    [Tooltip("Added to the Scrap paid per kill at each step.")]
    [SerializeField, Min(0f)] private float bonusPerStep = 0.1f;
    [Tooltip("Most Scrap paid per kill, before traits. Uncapped, the bonus would grow with the square of kills.")]
    [SerializeField, Min(1f)] private float maxKillBonus = 2f;

    [Header("Endless")]
    [Tooltip("Paid on top of a run's Scrap for extracting, as a fraction of it. Dying pays none.")]
    [SerializeField, Min(0f)] private float extractionBonus = 0.2f;

    [Header("Rescues")]
    [Tooltip("Chance that a stage's rescue appears, before pity.")]
    [SerializeField, Range(0f, 1f)] private float stageRescueChance = 0.35f;
    [Tooltip("Chance that each Endless Loot wave has a rescue, before pity.")]
    [SerializeField, Range(0f, 1f)] private float endlessRescueChance = 0.1f;
    [Tooltip("Added to both chances after every run that brings nobody home.")]
    [SerializeField, Range(0f, 1f)] private float pityIncrease = 0.15f;

    private static RunConfig defaults;

    public int KillsPerBonusStep => killsPerBonusStep;
    public float BonusPerStep => bonusPerStep;
    public float MaxKillBonus => maxKillBonus;
    public float ExtractionBonus => extractionBonus;
    public float StageRescueChance =>stageRescueChance;
    public float EndlessRescueChance => endlessRescueChance;
    public float PityIncrease => pityIncrease;

    /// <summary>The given config, or the default tuning if it is null.</summary>
    public static RunConfig OrDefault(RunConfig config)
    {
        if (config != null) return config;
        if (defaults == null)
        {
            defaults = CreateInstance<RunConfig>();
            defaults.hideFlags = HideFlags.HideAndDontSave;
        }
        return defaults;
    }
}
