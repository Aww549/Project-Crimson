using UnityEngine;

/// <summary>
/// The finale: the boss hides behind a barricade and cycles its other attacks until the squad breaks through.
/// Breaking it opens the full Vulnerable Window. Running out of time opens a short one.
/// </summary>
public class BarricadeAttack : BossAttack
{
    private const float SHORT_WINDOW = 0.5f;

    [SerializeField] private float barricadeHealth = 900f;
    [SerializeField] private float timeLimit = 14f;
    [Tooltip("Used in turn while the barricade stands.")]
    [SerializeField] private BossAttack[] patterns;

    private int patternIndex;
    private float endTime;
    private bool wasBroken;

    public override float VulnerableScale => wasBroken ? 1f : SHORT_WINDOW;

    public override void Begin(BossController boss)
    {
        wasBroken = false;
        endTime = Time.time + timeLimit;
        boss.RaiseBarricade(barricadeHealth);
        patternIndex = 0;
        patterns[patternIndex].Begin(boss);
    }

    public override bool Tick(BossController boss)
    {
        // The pattern in progress always finishes, so a warning on screen is never a lie.
        if (!patterns[patternIndex].Tick(boss)) return false;

        wasBroken = !boss.HasBarricade;
        if (wasBroken || Time.time >= endTime)
        {
            boss.DropBarricade();
            return true;
        }

        patternIndex = (patternIndex + 1) % patterns.Length;
        patterns[patternIndex].Begin(boss);
        return false;
    }

    public override void Cancel()
    {
        foreach (BossAttack pattern in patterns) pattern.Cancel();
    }
}