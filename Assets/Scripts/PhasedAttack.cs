using UnityEngine;

/// <summary>Uses a different attack in every phase of the boss.</summary>
public class PhasedAttack : BossAttack
{
    [Tooltip("One for each phase, so one more than the boss has phaseStarts.")]
    [SerializeField] private BossAttack[] phases;

    private BossAttack current;

    public override float VulnerableScale => current.VulnerableScale;

    public override void Begin(BossController boss)
    {
        current = phases[boss.Phase];
        current.Begin(boss);
    }

    public override bool Tick(BossController boss) => current.Tick(boss);

    public override void Cancel()
    {
        foreach (BossAttack phase in phases) phase.Cancel();
    }
}
