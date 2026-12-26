#if SWARM_SIM
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

/// <summary>Everything that can hurt the squad. Slam and Hazard are the bosses' own attacks. Spitter covers its pools too.</summary>
public enum HitSource { Unknown, Shambler, Runner, Heavy, Slam, Hazard, Spitter }

/// <summary>Counters that shipping scripts add to in a swarm build. Reset before every run.</summary>
public static class SwarmTelemetry
{
    private static readonly int[] healthLost = new int[Enum.GetValues(typeof(HitSource)).Length];

    public static int VaultScrap;
    public static int Shots;
    /// <summary>Hits that a shield absorbed. They cost no health, so they are not in HealthLost.</summary>
    public static int ShieldBlocks;
    /// <summary>Set by every attacker just before it calls TakeHit.</summary>
    public static HitSource NextHit;
    /// <summary>What landed the last blow, or Unknown if the squad survived.</summary>
    public static HitSource KilledBy { get; private set; }
    /// <summary>Health lost to zombies during a boss fight. Already part of HealthLost.</summary>
    public static int BossZombieHealthLost { get; private set; }

    public static void Reset()
    {
        VaultScrap = 0;
        Shots = 0;
        ShieldBlocks = 0;
        NextHit = KilledBy = HitSource.Unknown;
        BossZombieHealthLost = 0;
        Array.Clear(healthLost, 0, healthLost.Length);
    }

    public static int HealthLost(HitSource source) => healthLost[(int)source];

    public static HitSource SourceOf(ZombieArchetype archetype)
    {
        switch (archetype)
        {
            case ZombieArchetype.Shambler: return HitSource.Shambler;
            case ZombieArchetype.Runner: return HitSource.Runner;
            case ZombieArchetype.Heavy: return HitSource.Heavy;
            case ZombieArchetype.Spitter: return HitSource.Spitter;
            default: throw new ArgumentOutOfRangeException(nameof(archetype));
        }
    }

    /// <summary>Counts only the health really lost, so the sources of a defeat add up to the squad's full health.</summary>
    public static void RecordHit(int lost, bool isFatal)
    {
        // An error fails the worker, so a new attacker cannot go uncounted unnoticed.
        if (NextHit == HitSource.Unknown) Debug.LogError("Swarm: the squad was hit by something that did not set NextHit.");

        healthLost[(int)NextHit] += lost;
        bool isZombie = NextHit != HitSource.Slam && NextHit != HitSource.Hazard;
        if (isZombie && RunManager.Instance.IsBossFight) BossZombieHealthLost += lost;
        if (isFatal) KilledBy = NextHit;
        NextHit = HitSource.Unknown;
    }
}

/// <summary>What one simulated campaign adds up to.</summary>
public class CampaignTally
{
    public readonly int[] upgradesBought = new int[Enum.GetValues(typeof(SanctuaryUpgrade)).Length];
    public int slotsBought;
    public int medevacsByScrap;
    public int medevacsByAd;
    public int adDoubles;
    public int scarredLost;
    public int untreatedLost;
    public int overCapEvents;
    public int dismissed;
    public int farmRuns;
    public float seconds;
}

/// <summary>Writes one CSV file. Every row is flushed at once, so a crash loses nothing already played.</summary>
public class SwarmCsv : IDisposable
{
    private readonly StreamWriter writer;
    private readonly int columns;

    public SwarmCsv(string path, params string[] header)
    {
        writer = new StreamWriter(path, false) { AutoFlush = true };
        columns = header.Length;
        writer.WriteLine(string.Join(",", header));
    }

    public void Write(params object[] values)
    {
        if (values.Length != columns) throw new InvalidOperationException($"Expected {columns} values, got {values.Length}.");
        writer.WriteLine(string.Join(",", Array.ConvertAll(values, Format)));
    }

    // Never in the PC's own number format, which may use decimal commas.
    private static string Format(object value)
    {
        if (value is bool flag) return flag ? "1" : "0";
        if (value is float number) return number.ToString("0.###", CultureInfo.InvariantCulture);
        return Convert.ToString(value, CultureInfo.InvariantCulture);
    }

    public void Dispose() => writer.Dispose();
}

/// <summary>How much of a run nothing was coming at the squad: no zombie on its way, and no boss. Runs every frame.</summary>
public class SwarmQuiet
{
    private float total, quiet, current;

    /// <summary>The longest stretch, in seconds.</summary>
    public float Longest { get; private set; }
    /// <summary>Of the whole run, from 0 to 1.</summary>
    public float Share => total > 0f ? quiet / total : 0f;

    public void Tick()
    {
        total += Time.deltaTime;
        if (IsSomethingComing())
        {
            current = 0f;
            return;
        }
        quiet += Time.deltaTime;
        current += Time.deltaTime;
        Longest = Mathf.Max(Longest, current);
    }

    private static bool IsSomethingComing()
    {
        foreach (EnemyTarget enemy in EnemyTarget.Active)
        {
            if (enemy.IsBoss || enemy.IsLunging || enemy is ZombieLogic zombie && zombie.IsAdvancing) return true;
        }
        return false;
    }
}

/// <summary>Times the things that a wrong frame length would distort, to compare simulation speeds. Runs every frame.</summary>
public class SwarmProbe
{
    /// <summary>The average of some durations, or 0 without any.</summary>
    public struct Average
    {
        private float total;
        private int count;
        public float Value => count > 0 ? total / count : 0f;

        public void Add(float value)
        {
            total += value;
            count++;
        }
    }

    // Close enough to the lane's center to shoot straight down it.
    private const float ARRIVED = 0.25f;

    public Average laneChange;
    public Average lunge;
    public Average telegraph;

    private readonly Dictionary<EnemyTarget, float> lungeStarts = new Dictionary<EnemyTarget, float>();
    private readonly List<EnemyTarget> finished = new List<EnemyTarget>();
    private float shownLaneX = float.NaN;
    private float laneChangeStart = -1f;
    private float telegraphStart = -1f;

    public void Tick(PlayerMovement movement, LaneStrike strike)
    {
        float now = Time.time;

        if (movement.LaneX != shownLaneX)
        {
            if (!float.IsNaN(shownLaneX)) laneChangeStart = now;
            shownLaneX = movement.LaneX;
        }
        if (laneChangeStart >= 0f && Mathf.Abs(movement.transform.position.x - shownLaneX) < ARRIVED)
        {
            laneChange.Add(now - laneChangeStart);
            laneChangeStart = -1f;
        }

        bool isArmed = strike != null && strike.IsArmed;
        if (isArmed && telegraphStart < 0f) telegraphStart = now;
        if (!isArmed && telegraphStart >= 0f)
        {
            telegraph.Add(now - telegraphStart);
            telegraphStart = -1f;
        }

        foreach (EnemyTarget enemy in EnemyTarget.Active)
        {
            if (enemy.IsLunging && !lungeStarts.ContainsKey(enemy)) lungeStarts.Add(enemy, now);
        }
        foreach (KeyValuePair<EnemyTarget, float> entry in lungeStarts)
        {
            if (!entry.Key.IsLunging) finished.Add(entry.Key);
        }
        foreach (EnemyTarget enemy in finished)
        {
            // Still alive means it reached the squad instead of being shot.
            if (enemy.Health > 0f) lunge.Add(now - lungeStarts[enemy]);
            lungeStarts.Remove(enemy);
        }
        finished.Clear();
    }
}
#endif
