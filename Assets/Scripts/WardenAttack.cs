using UnityEngine;

/// <summary>
/// For a pair of bosses, one per lane. The shield passes to the other body after a clear cue, and the shielded one
/// then slams its own lane. Later cycles chain more swaps. Staying in front of the open body is always safe.
/// </summary>
public class WardenAttack : BossAttack
{
    private const float BLINKS_PER_SECOND = 6f;

    [SerializeField] private LaneStrike strike;
    [Tooltip("The new shield blinks for this long before it goes up.")]
    [SerializeField] private float cueTime = 0.9f;
    [SerializeField] private float warningTime = 1.5f;
    [SerializeField] private int swaps = 2;
    [SerializeField] private int maxSwaps = 4;

    private int swapsLeft;
    private int nextLane;
    private float cueDuration;
    private float cueElapsed;
    private bool isCueing;

    public override void Begin(BossController boss)
    {
        swapsLeft = Mathf.Min(swaps + boss.Cycle, maxSwaps);
        StartCue(boss);
    }

    public override bool Tick(BossController boss)
    {
        if (isCueing)
        {
            cueElapsed += Time.deltaTime;
            boss.ShowShield(nextLane, Mathf.Repeat(cueElapsed * BLINKS_PER_SECOND, 1f) < 0.5f);
            if (cueElapsed < cueDuration) return false;

            isCueing = false;
            boss.ShieldLane(nextLane);
            strike.Arm(boss.Squad, boss.LaneX(nextLane), boss.LaneWidth, boss.WarningTime(warningTime));
            return false;
        }

        if (strike.IsArmed) return false;
        if (swapsLeft == 0) return true;
        StartCue(boss);
        return false;
    }

    public override void Cancel()
    {
        swapsLeft = 0;
        isCueing = false;
        strike.Cancel();
    }

    private void StartCue(BossController boss)
    {
        swapsLeft--;
        nextLane = 1 - boss.ShieldedLane;
        cueDuration = boss.WarningTime(cueTime);
        cueElapsed = 0f;
        isCueing = true;
        AudioManager.Play(SoundId.ShieldSwap);
    }
}
