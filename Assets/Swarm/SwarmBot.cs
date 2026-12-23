#if SWARM_SIM
using UnityEngine;

/// <summary>
/// Drives one highway run the way a player would: looks at both lanes, picks the better one, and acts a moment
/// later. Only uses what is visible on screen, and only the actions a player has.
/// </summary>
public class SwarmBot
{
    private const float THINK_INTERVAL = 0.1f;
    private const float SIGHT = 60f;
    private const float ROAD_HALF_WIDTH = 5f;
    // Keeps it from flickering between two lanes that are about as good.
    private const float STAY_BONUS = 0.3f;
    private const float MISTAKE_SECONDS = 1f;
    private const float DANGER = 100f;
    private const float SPITTER_URGENCY = 0.4f;

    // The nearest edge of a pool, plus the squad's own size.
    private const float POOL_REACH = LaneHazard.LENGTH * 0.5f + 1f;
    // Pools this far ahead decide the lane. Shorter than the gap to the next one in the same lane.
    private const float POOL_LOOKAHEAD = 11f;

    private static readonly Collider[] seen = new Collider[256];

    private readonly SwarmProfile profile;
    private readonly System.Random random;
    private readonly PlayerManager player;
    private readonly PlayerMovement movement;
    private readonly SpecialistSquad squad;
    private readonly RunManager run;
    private readonly GameTimer timer;
    private readonly LaneStrike strike;
    private readonly LaneFlood flood;
    private readonly float grenadeRange;
    private readonly float[] score = new float[2];

    private float nextThinkTime;
    private int plannedLane = -1;
    private float moveTime;
    private float mistakeEndTime;
    private float grenadeTime = -1f;
    private float extractTime = -1f;

    /// <summary>True once a stranded Specialist has been in sight.</summary>
    public bool SawRescue { get; private set; }

    public SwarmBot(SwarmProfile profile, System.Random random, RunManager run, GameTimer timer, LaneStrike strike, LaneFlood flood)
    {
        this.profile = profile;
        this.random = random;
        this.run = run;
        this.timer = timer;
        this.strike = strike;
        this.flood = flood;
        player = PlayerManager.Instance;
        movement = player.GetComponent<PlayerMovement>();
        squad = SpecialistSquad.Instance;
        grenadeRange = SanctuaryManager.Instance.GetArchetype("Grenadier").range;
    }

    private int CurrentLane => movement.LaneX < 0f ? 0 : 1;

    public void Tick()
    {
        float now = Time.time;
        if (now >= nextThinkTime)
        {
            nextThinkTime = now + THINK_INTERVAL;
            Look();
            PlanLane(now);
            PlanGrenade(now);
            PlanExtraction(now);
        }

        if (plannedLane >= 0 && now >= moveTime)
        {
            movement.SnapToLane(plannedLane);
            plannedLane = -1;
        }
        if (grenadeTime >= 0f && now >= grenadeTime)
        {
            squad.UseSkill();
            grenadeTime = -1f;
        }
        if (extractTime >= 0f && now >= extractTime)
        {
            extractTime = -1f;
            if (IsExtractionOpen) run.EndRun(true);
        }
    }

    // Decisions
    #region
    private void PlanLane(float now)
    {
        int current = CurrentLane;
        score[current] += STAY_BONUS;
        int best = score[current] >= score[1 - current] ? current : 1 - current;

        if (best == current)
        {
            plannedLane = -1; // Changed their mind in time.
            return;
        }
        if (plannedLane == best || now < mistakeEndTime) return;

        if (random.NextDouble() < profile.laneErrorRate)
        {
            mistakeEndTime = now + MISTAKE_SECONDS;
            return;
        }
        plannedLane = best;
        moveTime = now + profile.reactionDelay;
    }

    private void PlanGrenade(float now)
    {
        if (!squad.HasGrenadier || grenadeTime >= 0f || !IsWorthGrenade()) return;
        grenadeTime = now + profile.reactionDelay;
    }

    // The grenade lands on the nearest target in this lane, and hits what is close behind it.
    private bool IsWorthGrenade()
    {
        const float BLAST = 8f;
        float squadZ = player.transform.position.z;
        float nearest = float.MaxValue;
        foreach (EnemyTarget enemy in EnemyTarget.Active)
        {
            if (IsInGrenadeRange(enemy, squadZ)) nearest = Mathf.Min(nearest, enemy.transform.position.z);
        }

        int cluster = 0;
        foreach (EnemyTarget enemy in EnemyTarget.Active)
        {
            if (!IsInGrenadeRange(enemy, squadZ) || enemy.transform.position.z > nearest + BLAST) continue;
            if (TryGetBoss(enemy, out BossController boss, out bool isShielded))
            {
                if (isShielded || boss.IsChanneling || boss.IsVulnerable || boss.HasBarricade || profile.grenadeCluster <= 1) return true;
                continue;
            }
            cluster += ((ZombieLogic)enemy).archetype == ZombieArchetype.Heavy ? 3 : 1;
        }
        return cluster >= profile.grenadeCluster || (profile.grenadesVaults && vaultAhead[CurrentLane]);
    }

    private bool IsInGrenadeRange(EnemyTarget enemy, float squadZ)
    {
        float ahead = enemy.transform.position.z - squadZ;
        return ahead > 0f && ahead < grenadeRange && LaneOf(enemy.transform) == CurrentLane;
    }

    private bool IsExtractionOpen => run.IsEndless && EndlessRules.ExtractionTimeLeft(timer.ElapsedSeconds) > 0f;

    private void PlanExtraction(float now)
    {
        if (extractTime >= 0f || !IsExtractionOpen) return;
        if (player.CurrentHealth < player.maxHealth * profile.extractBelowHealth) extractTime = now + profile.reactionDelay;
    }
    #endregion

    // Lane scores
    #region
    private readonly bool[] vaultAhead = new bool[2];

    private static int LaneOf(Transform item) => item.position.x < 0f ? 0 : 1;

    private void Look()
    {
        score[0] = score[1] = 0f;
        vaultAhead[0] = vaultAhead[1] = false;
        float squadZ = player.transform.position.z;

        ScoreEnemies(squadZ);
        ScoreRoad(squadZ);
        AvoidPools(squadZ);
        if (strike != null && strike.IsArmed) score[strike.LaneX < 0f ? 0 : 1] -= DANGER;
        if (flood != null && flood.IsActive) score[flood.LaneX < 0f ? 0 : 1] -= DANGER;
    }

    private void ScoreEnemies(float squadZ)
    {
        float fireRate = player.baseFireRate + (player.survivorCount - 1) * player.fireRateBonusPerSurvivor;
        float damagePerSecond = player.bulletDamage * fireRate;

        foreach (EnemyTarget enemy in EnemyTarget.Active)
        {
            int lane = LaneOf(enemy.transform);
            if (TryGetBoss(enemy, out BossController boss, out bool isShielded))
            {
                if (!isShielded) score[lane] += boss.IsVulnerable || boss.IsChanneling ? 3f : boss.HasBarricade ? 2f : 0.5f;
                continue;
            }

            var zombie = (ZombieLogic)enemy;
            float ahead = enemy.transform.position.z - squadZ;
            // Once it lunges, changing lanes no longer changes where it is shot.
            if (enemy.IsLunging || ahead < 0f || ahead > SIGHT) continue;

            float timeLeft = Mathf.Max(0f, ahead - zombie.lungeDistance) / (movement.moveSpeed + zombie.moveSpeed);
            float urgency = zombie.contactDamage / 20f / (0.6f + timeLeft);
            // Little point in starting on something that cannot be finished in time.
            if (enemy.Health > damagePerSecond * (timeLeft + 0.5f)) urgency *= 0.5f;
            // Every moment it lives is another pool.
            if (zombie.archetype == ZombieArchetype.Spitter) urgency += SPITTER_URGENCY;
            score[lane] += urgency;
        }
    }

    // Either body of a pair counts.
    private static bool TryGetBoss(EnemyTarget enemy, out BossController boss, out bool isShielded)
    {
        boss = enemy as BossController;
        if (enemy is BossPartner partner) boss = partner.Boss;
        isShielded = boss != null && LaneOf(enemy.transform) == boss.ShieldedLane;
        return boss != null;
    }

    private void ScoreRoad(float squadZ)
    {
        var center = new Vector3(0f, 2f, squadZ + SIGHT * 0.5f);
        var halfExtents = new Vector3(ROAD_HALF_WIDTH, 2f, SIGHT * 0.5f);
        int count = Physics.OverlapBoxNonAlloc(center, halfExtents, seen, Quaternion.identity, Physics.AllLayers, QueryTriggerInteraction.Collide);
        for (int i = 0; i < count; i++)
        {
            Transform item = seen[i].transform;
            float ahead = item.position.z - squadZ;
            if (ahead < 0f) continue;

            int lane = LaneOf(item);
            if (item.TryGetComponent(out Gate gate))
            {
                if (gate.IsOpen) score[lane] += GateValue(gate, ahead);
                if (gate.IsShootable && gate.type == GateType.ScrapVault && ahead < grenadeRange) vaultAhead[lane] = true;
            }
            else if (item.TryGetComponent(out ScrapPickup _))
            {
                if (ahead < 15f) score[lane] += 0.3f;
            }
            else if (item.TryGetComponent(out HelplessSurvivorPickup rescue))
            {
                SawRescue = true;
                // Far away this means killing the guards. Close up it means being in the lane.
                if (rescue.CanBeRescued) score[lane] += profile.rescueWeight * (ahead < 18f ? 3f : 0.8f);
            }
        }
    }

    private float GateValue(Gate gate, float ahead)
    {
        float value;
        switch (gate.type)
        {
            case GateType.ScrapVault: value = 0.7f * profile.vaultWeight; break;
            case GateType.Shield: value = player.shieldCount == 0 ? 0.9f : 0.1f; break;
            case GateType.Overdrive: value = 0.6f; break;
            case GateType.CooldownReset: value = 0.4f; break;
            default: value = 0.9f; break;
        }

        // Only the last stretch matters for a gate that is claimed by touch.
        if (gate.isRunThrough) return ahead < 18f ? value * 2f : 0f;
        return ahead < 40f ? value : value * 0.4f;
    }

    // Pools alternate lanes, so only the nearest one decides. Looking ahead makes up for slow hands.
    private void AvoidPools(float squadZ)
    {
        float reach = squadZ + movement.moveSpeed * profile.reactionDelay * profile.anticipation;
        LaneHazard nearest = null;
        foreach (LaneHazard pool in LaneHazard.Active)
        {
            float ahead = pool.transform.position.z - reach;
            if (ahead < -POOL_REACH || ahead > POOL_LOOKAHEAD) continue;
            if (nearest == null || pool.transform.position.z < nearest.transform.position.z) nearest = pool;
        }
        if (nearest != null) score[LaneOf(nearest.transform)] -= DANGER;
    }
    #endregion
}
#endif
