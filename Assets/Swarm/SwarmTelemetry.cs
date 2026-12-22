#if SWARM_SIM
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

/// <summary>Counters that shipping scripts add to in a swarm build. Reset before every run.</summary>
public static class SwarmTelemetry
{
    public static int VaultScrap;
    public static int Shots;

    public static void Reset()
    {
        VaultScrap = 0;
        Shots = 0;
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
