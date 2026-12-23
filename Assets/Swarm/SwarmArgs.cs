#if SWARM_SIM
using System;
using System.Globalization;

/// <summary>One worker's command line. Every option takes a value: --seed 42. Anything it does not know is an error.</summary>
public class SwarmArgs
{
    public int workerId;
    public int seed = 1;
    public SwarmProfile profile = SwarmProfile.Find("Balanced");
    public bool ads;
    /// <summary>Full campaigns, each from a new save.</summary>
    public int campaigns;
    /// <summary>The stage a campaign has to clear. RunSwarm.ps1 passes the length of the real campaign unless told otherwise.</summary>
    public int lastStage;
    /// <summary>Endless runs for each gear snapshot.</summary>
    public int endlessRuns;
    /// <summary>Runs of each benchmark stage at fixed gear.</summary>
    public int stageRuns;
    /// <summary>Replaces the Specialists of every gear snapshot, such as Sniper or Engineer+Grenadier. Null keeps them.</summary>
    public string[] squad;
    /// <summary>Game seconds per frame, whatever the real time. 0 follows the wall clock instead, at timeScale.</summary>
    public float step = 1f / 60f;
    /// <summary>
    /// How much a lockstep frame can be shorter or longer than step, as a fraction. With perfectly even frames, a timer
    /// that lasts a whole number of frames always rounds the same way, and every seed repeats the same mistakes.
    /// </summary>
    public float jitter = 0.05f;
    public float timeScale = 1f;
    public string outDir = ".";

    public bool IsLockstep => step > 0f;

    public static SwarmArgs Parse(string[] commandLine)
    {
        var args = new SwarmArgs();
        for (int i = 1; i < commandLine.Length; i++)
        {
            string name = commandLine[i];
            if (!name.StartsWith("--")) continue; // Unity's own options have one dash.
            if (i + 1 >= commandLine.Length) throw new ArgumentException($"{name} needs a value.");
            args.Set(name, commandLine[++i]);
        }

        if (args.campaigns + args.endlessRuns + args.stageRuns == 0) throw new ArgumentException("Nothing to run.");
        if (args.lastStage == 0) throw new ArgumentException("--lastStage is missing.");
        if (args.IsLockstep && args.timeScale != 1f) throw new ArgumentException("--timeScale needs --step 0.");
        return args;
    }

    private void Set(string name, string value)
    {
        switch (name)
        {
            case "--workerId": workerId = Count(name, value); break;
            case "--seed": seed = Count(name, value); break;
            case "--profile": profile = SwarmProfile.Find(value); break;
            case "--ads": ads = Toggle(name, value); break;
            case "--campaigns": campaigns = Count(name, value); break;
            case "--lastStage": lastStage = Count(name, value); break;
            case "--endlessRuns": endlessRuns = Count(name, value); break;
            case "--stageRuns": stageRuns = Count(name, value); break;
            case "--squad": squad = value.Split('+'); break;
            case "--step": step = Number(name, value, 0f, 0.1f); break;
            case "--jitter": jitter = Number(name, value, 0f, 0.5f); break;
            case "--timeScale": timeScale = Number(name, value, 0.1f, 100f); break;
            case "--outDir": outDir = value; break;
            default: throw new ArgumentException($"Unknown option {name}.");
        }
    }

    private static bool Toggle(string name, string value)
    {
        if (value == "on") return true;
        if (value == "off") return false;
        throw new ArgumentException($"{name} must be on or off.");
    }

    private static int Count(string name, string value)
    {
        if (int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int number)) return number;
        throw new ArgumentException($"{name} must be a whole number.");
    }

    private static float Number(string name, string value, float min, float max)
    {
        if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float number) && number >= min && number <= max) return number;
        throw new ArgumentException($"{name} must be from {min} to {max}.");
    }
}
#endif
