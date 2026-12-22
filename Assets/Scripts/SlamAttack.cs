using UnityEngine;

/// <summary>
/// The boss squares up to the squad's lane, warns, and slams it. Later cycles chain more slams,
/// each aimed at wherever the squad has moved to.
/// </summary>
public class SlamAttack : BossAttack
{
    [SerializeField] private LaneStrike strike;
    [SerializeField] private float warningTime = 1.6f;
    [SerializeField] private int maxSlams = 3;

    private int slamsLeft;

    public override void Begin(BossController boss)
    {
        slamsLeft = Mathf.Min(1 + boss.Cycle, maxSlams);
        Aim(boss);
    }

    public override bool Tick(BossController boss)
    {
        if (strike.IsArmed) return false;
        if (slamsLeft == 0) return true;

        Aim(boss);
        return false;
    }

    public override void Cancel()
    {
        slamsLeft = 0;
        strike.Cancel();
    }

    private void Aim(BossController boss)
    {
        slamsLeft--;
        int lane = boss.SquadLane;
        boss.MoveToLane(lane);
        strike.Arm(boss.Squad, boss.LaneX(lane), boss.LaneWidth, boss.WarningTime(warningTime));
    }
}