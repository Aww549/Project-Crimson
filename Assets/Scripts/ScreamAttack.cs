using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The boss channels a scream in the lane the squad is not in, while zombies rush the squad's lane. Enough damage
/// interrupts it and opens the full Vulnerable Window. If it finishes, a much larger wave comes.
/// The bar over its head fills as the scream builds up, and the wail rises with it.
/// </summary>
public class ScreamAttack : BossAttack
{
    private const float SHORT_WINDOW = 0.4f;
    private const int PULSES = 3;

    [SerializeField] private EnemyHealthBar chargeBar;
    [SerializeField] private float channelTime = 6.5f;
    [Tooltip("Damage that interrupts it, before armor. A grenade counts three times.")]
    [SerializeField] private float interruptDamage = 600f;
    [Tooltip("Sent while it channels.")]
    [SerializeField] private List<LaneSpawn> rush = new List<LaneSpawn>();
    [Tooltip("Sent if the scream finishes. The last entry grows by one every cycle.")]
    [SerializeField] private List<LaneSpawn> wave = new List<LaneSpawn>();

    private float elapsed;
    private int pulses;
    private bool wasInterrupted;

    public override float VulnerableScale => wasInterrupted ? 1f : SHORT_WINDOW;

    public override void Begin(BossController boss)
    {
        elapsed = 0f;
        pulses = 0;
        wasInterrupted = false;

        int lane = 1 - boss.SquadLane;
        boss.MoveToLane(lane);
        boss.StartChannel(interruptDamage);
        boss.SendSupport(rush, 0, 1 - lane);
        chargeBar.gameObject.SetActive(true);
        chargeBar.Show(0f);
    }

    public override bool Tick(BossController boss)
    {
        if (!boss.IsChanneling)
        {
            wasInterrupted = true;
            End(boss);
            AudioManager.Play(SoundId.GateBreak);
            return true;
        }

        elapsed += Time.deltaTime;
        if (elapsed >= pulses * channelTime / PULSES && pulses < PULSES)
        {
            pulses++;
            AudioManager.Play(SoundId.ScreamCharge);
            CombatFx.ScreamPulse(boss.transform);
        }
        chargeBar.Show(elapsed / channelTime);
        if (elapsed < channelTime) return false;

        End(boss);
        AudioManager.Play(SoundId.Scream);
        HapticsManager.Play(HapticCue.BossSlam);
        CombatFx.ScreamBlast(boss.transform);
        boss.SendSupport(wave, boss.Cycle, 1 - boss.Lane);
        return true;
    }

    public override void Cancel()
    {
        chargeBar.gameObject.SetActive(false);
    }

    private void End(BossController boss)
    {
        chargeBar.gameObject.SetActive(false);
        boss.StopChannel();
    }
}
