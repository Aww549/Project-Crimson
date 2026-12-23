using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The boss warns, slams the squad's lane and keeps it, so everything has to be fought from the other one,
/// where zombies are already on their way.
/// </summary>
public class TakeoverAttack : BossAttack
{
    [SerializeField] private LaneStrike strike;
    [SerializeField] private LaneFlood flood;
    [SerializeField] private float warningTime = 1.8f;
    [SerializeField] private float floodTime = 6f;
    [Tooltip("Sent down the lane that is left. The last entry grows by one every other cycle.")]
    [SerializeField] private List<LaneSpawn> assault = new List<LaneSpawn>();

    private bool isFlooding;

    public override void Begin(BossController boss)
    {
        isFlooding = false;
        int lane = boss.SquadLane;
        boss.MoveToLane(lane);
        strike.Arm(boss.Squad, boss.LaneX(lane), boss.LaneWidth, boss.WarningTime(warningTime));
        boss.SendSupport(assault, 0, 1 - lane);
    }

    public override bool Tick(BossController boss)
    {
        if (strike.IsArmed) return false;
        if (!isFlooding)
        {
            isFlooding = true;
            flood.Begin(boss.Squad, strike.LaneX, boss.LaneWidth, floodTime);
        }
        return !flood.IsActive;
    }

    public override void Cancel()
    {
        strike.Cancel();
        flood.Stop();
    }
}
