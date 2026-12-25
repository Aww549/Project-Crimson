using UnityEngine;

/// <summary>Lobs canisters that leave burning pools in alternating lanes, so the squad has to weave through.</summary>
public class HazardAttack : BossAttack
{
    // Far enough that the squad always has over two seconds to read the first pool.
    private const float FIRST_POOL_DISTANCE = 26f;
    private const float MIN_SPACING = 12f;
    private const float THROW_INTERVAL = 0.2f;

    [SerializeField] private GameObject hazardPrefab;
    [SerializeField] private int pools = 3;
    [SerializeField] private int maxPools = 6;
    [Tooltip("Road between one pool and the next. Shrinks as the boss enrages.")]
    [SerializeField] private float spacing = 16f;

    private int thrown;
    private int total;
    private int firstLane;
    private float firstZ;
    private float currentSpacing;
    private float nextThrowTime;

    /// <summary>How many it has thrown in this attack.</summary>
    public int Thrown => thrown;
    public bool IsThrowing => thrown < total;

    public override void Begin(BossController boss)
    {
        thrown = 0;
        total = Mathf.Min(pools + boss.Cycle, maxPools);
        firstLane = boss.SquadLane;
        firstZ = boss.Squad.position.z + FIRST_POOL_DISTANCE;
        currentSpacing = Mathf.Max(MIN_SPACING, spacing * boss.WarningTime(1f));
        nextThrowTime = Time.time;
        AudioManager.Play(SoundId.BossAlarm);
    }

    public override bool Tick(BossController boss)
    {
        if (thrown < total)
        {
            if (Time.time >= nextThrowTime) Throw(boss);
            return false;
        }
        return boss.Squad.position.z > PoolZ(total - 1) + LaneHazard.LENGTH * 0.5f;
    }

    public override void Cancel()
    {
        thrown = total;
        LaneHazard.ReleaseAll();
    }

    private void Throw(BossController boss)
    {
        int lane = (firstLane + thrown) % 2;
        var target = new Vector3(boss.LaneX(lane), 0f, PoolZ(thrown));
        GameObject hazard = PoolManager.Instance.Spawn(hazardPrefab, target, Quaternion.identity);
        hazard.GetComponent<LaneHazard>().Launch(boss.transform.position);
        thrown++;
        nextThrowTime = Time.time + THROW_INTERVAL;
    }

    private float PoolZ(int index) => firstZ + index * currentSpacing;
}