#if SWARM_SIM
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Runs one worker of the playtest swarm: plays every run its command line asks for in the real highway scene,
/// writes the CSVs and quits. The exit code is 0 only if nothing logged an error.
/// </summary>
[DefaultExecutionOrder(-60)] // Before PlayerMovement, so a lane change counts on the frame it is made.
public class SwarmDriver : MonoBehaviour
{
    // A campaign that needs more than this many runs for each of its stages has stalled.
    private const int MAX_RUNS_PER_STAGE = 4;
    private const int STAGES_PER_MILESTONE = 5;
    private const float MAX_STAGE_SECONDS = 600f;
    private const float MAX_ENDLESS_SECONDS = 1200f;
    private const float MAX_WALL_CLOCK_DELTA = 1f / 30f;
    // Logged when Windows switches its audio device while a worker plays. It changes nothing in the game.
    private const string AUDIO_DEVICE_ERROR = "FMOD failed to initialize the output device";

    /// <summary>Fixed gear for benchmarks.</summary>
    private struct Snapshot
    {
        public string name;
        public int ammo, training, firstAid, scavenging, slots;
        public int grenadierTier, sniperTier, engineerTier;
    }

    private static readonly Snapshot FRESH =
        new Snapshot { name = "Fresh", ammo = 1, training = 1, firstAid = 0, scavenging = 1, slots = 1, grenadierTier = 1 };
    private static readonly Snapshot STAGE_8 =
        new Snapshot { name = "Stage8", ammo = 5, training = 5, firstAid = 1, scavenging = 3, slots = 2, grenadierTier = 1, sniperTier = 1 };
    private static readonly Snapshot STAGE_15 =
        new Snapshot { name = "Stage15", ammo = 8, training = 8, firstAid = 2, scavenging = 4, slots = 2, grenadierTier = 2, sniperTier = 2 };

    private static readonly Snapshot STAGE_22 =
        new Snapshot { name = "Stage22", ammo = 11, training = 11, firstAid = 3, scavenging = 5, slots = 3, grenadierTier = 2, sniperTier = 2, engineerTier = 2 };
    private static readonly Snapshot STAGE_30 =
        new Snapshot { name = "Stage30", ammo = 13, training = 13, firstAid = 4, scavenging = 6, slots = 3, grenadierTier = 3, sniperTier = 2, engineerTier = 2 };

    private static readonly (int stage, Snapshot gear)[] BENCHMARK_STAGES =
    {
        (3, FRESH), (5, STAGE_8), (10, STAGE_8), (15, STAGE_15), (20, STAGE_22), (22, STAGE_22), (25, STAGE_22), (30, STAGE_30)
    };

    private SwarmArgs args;
    // Every boss stage, and every Sanctuary Tier, that a campaign of this length can reach.
    private readonly List<int> milestones = new List<int>();
    private readonly List<int> tiers = new List<int>();
    private SwarmCsv runs;
    private SwarmCsv campaigns;
    private SwarmBot bot;
    private SwarmProbe probe;
    private SwarmQuiet quiet;
    private PlayerMovement movement;
    private LaneStrike strike;
    private float bossStartTime;
    private int bossStartHealth;
    private float lastRunSeconds;
    private int deployedAtStart;
    private string classesAtStart;
    private bool isSceneReady;
    private System.Random frameRandom;
    private int frames;
    private float frameSeconds;
    private float frameSquares;
    private int errors;

    // Startup
    #region
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Install()
    {
        DontDestroyOnLoad(new GameObject("SwarmDriver").AddComponent<SwarmDriver>().gameObject);
    }

    void Awake()
    {
        Application.logMessageReceived += CountErrors;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        try
        {
            args = SwarmArgs.Parse(Environment.GetCommandLineArgs());
            Directory.CreateDirectory(args.outDir);
        }
        catch (Exception exception)
        {
            Debug.LogError($"Swarm: {exception.Message}");
            Quit();
            return;
        }

        SetUpClock();
        IgnoreInput();
        if (args.ads) RewardedAds.SetService(new SwarmAds());
        OpenFiles();
        StartCoroutine(PlayEverything());
    }

    private void SetUpClock()
    {
        Application.runInBackground = true;
        QualitySettings.vSyncCount = 0;
        if (args.IsLockstep)
        {
            // Every frame is one step of game time, and frames run as fast as the CPU allows.
            Application.targetFrameRate = -1;
            Time.captureDeltaTime = args.step;
            return;
        }
        // Real speed is the reference for the other modes, so it runs like a 60 fps phone.
        Application.targetFrameRate = args.timeScale == 1f ? 60 : -1;
        Time.maximumDeltaTime = MAX_WALL_CLOCK_DELTA;
    }

    // Someone may be using this PC while the swarm runs.
    private static void IgnoreInput()
    {
        foreach (InputDevice device in InputSystem.devices) InputSystem.DisableDevice(device);
        InputSystem.onDeviceChange += (device, change) =>
        {
            if (change == InputDeviceChange.Added) InputSystem.DisableDevice(device);
        };
    }

    private void CountErrors(string message, string stackTrace, LogType type)
    {
        if (type == LogType.Warning || type == LogType.Log || message.StartsWith(AUDIO_DEVICE_ERROR, StringComparison.Ordinal)) return;
        errors++;
        // An exception can stop the run loop, which would leave this worker waiting forever.
        if (type == LogType.Exception) Quit();
    }

    private void Quit()
    {
        runs?.Dispose();
        campaigns?.Dispose();
        runs = campaigns = null;
        Application.Quit(errors == 0 ? 0 : 1);
    }
    #endregion

    // Modes
    #region
    private IEnumerator PlayEverything()
    {
        yield return null; // The managers in the first scene are still starting.

        for (int i = 0; i < args.stageRuns; i++)
        {
            foreach ((int stage, Snapshot gear) in BENCHMARK_STAGES) yield return PlayBenchmark("Stage", stage, gear, i);
        }
        for (int i = 0; i < args.endlessRuns; i++)
        {
            foreach (Snapshot gear in new[] { FRESH, STAGE_8, STAGE_15 }) yield return PlayBenchmark("Endless", SceneTransitionManager.ENDLESS, gear, i);
        }
        for (int i = 0; i < args.campaigns; i++) yield return PlayCampaign(i);

        Debug.Log($"Swarm: worker {args.workerId} finished with {errors} errors after {Time.realtimeSinceStartup:0} real and {Time.time:0} simulated seconds.");
        Quit();
    }

    private IEnumerator PlayBenchmark(string mode, int stage, Snapshot gear, int index)
    {
        GameDataManager.Instance.gameData = CreateData(args.squad == null ? gear : WithSquad(gear, args.squad), stage);
        yield return PlayRun(new RunInfo { mode = mode, gear = gear.name, stage = stage, campaign = index, run = 1 });
    }

    private IEnumerator PlayCampaign(int index)
    {
        GameDataManager manager = GameDataManager.Instance;
        CampaignTally tally = new CampaignTally();
        var random = new System.Random(Seed(index, 0));
        GameData data = manager.gameData = new GameData { saveVersion = GameDataManager.SAVE_VERSION };
        SpecialistRules.GrantStarter(data, () => (float)random.NextDouble());
        var policy = new SwarmPolicy(args.profile, random, data, manager.SanctuaryConfig, tally);

        // The run each was reached on, or 0.
        var milestoneRuns = new int[milestones.Count];
        var tierRuns = new int[tiers.Count];
        int maxRuns = MAX_RUNS_PER_STAGE * args.lastStage;
        int losses = 0;
        int run = 0;
        while (run < maxRuns && !CampaignRules.IsCleared(data, args.lastStage))
        {
            run++;
            policy.VisitSanctuary();

            bool isFarming = losses >= args.profile.lossesBeforeFarming;
            int stage = isFarming ? policy.FarmStage() : data.currentStage;
            if (isFarming) tally.farmRuns++;

            yield return PlayRun(new RunInfo { mode = "Campaign", gear = "", stage = stage, campaign = index, run = run, isFarming = isFarming });
            RunManager highway = RunManager.Instance;
            bool isFinished = highway.State != RunState.Running;
            if (isFinished) policy.FinishRun(highway.Result);
            tally.seconds += lastRunSeconds;

            // One farming run, then another try. Losing that means farming again.
            if (isFarming) losses--;
            else losses = isFinished && highway.Result.victory ? 0 : losses + 1;

            for (int i = 0; i < milestones.Count; i++)
            {
                if (milestoneRuns[i] == 0 && CampaignRules.IsCleared(data, milestones[i])) milestoneRuns[i] = run;
            }
            int tier = SanctuaryRules.Tier(data, manager.SanctuaryConfig);
            for (int i = 0; i < tiers.Count; i++)
            {
                if (tierRuns[i] == 0 && tier >= tiers[i]) tierRuns[i] = run;
            }
        }

        var row = new List<object>
        {
            args.workerId, args.seed, args.profile.name, args.ads, index,
            CampaignRules.IsCleared(data, args.lastStage), data.currentStage, run, tally.farmRuns, tally.seconds
        };
        foreach (int milestoneRun in milestoneRuns) row.Add(milestoneRun);
        foreach (int tierRun in tierRuns) row.Add(tierRun);
        row.AddRange(new object[]
        {
            tally.upgradesBought[(int)SanctuaryUpgrade.FortifyAmmo], tally.upgradesBought[(int)SanctuaryUpgrade.CombatTraining],
            tally.upgradesBought[(int)SanctuaryUpgrade.FirstAidKit], tally.upgradesBought[(int)SanctuaryUpgrade.ScrapScavenging],
            tally.slotsBought, tally.medevacsByScrap, tally.medevacsByAd, tally.adDoubles, tally.scarredLost,
            tally.untreatedLost, tally.overCapEvents, tally.dismissed, data.totalScrap
        });
        campaigns.Write(row.ToArray());
    }

    // Everyone gets the best tier the snapshot has, and there is always a slot for each.
    private static Snapshot WithSquad(Snapshot gear, string[] squad)
    {
        int tier = Mathf.Max(gear.grenadierTier, gear.sniperTier, gear.engineerTier);
        gear.grenadierTier = gear.sniperTier = gear.engineerTier = 0;
        gear.slots = Mathf.Max(gear.slots, squad.Length);
        foreach (string specialist in squad)
        {
            switch (specialist)
            {
                case "Grenadier": gear.grenadierTier = tier; break;
                case "Sniper": gear.sniperTier = tier; break;
                case "Engineer": gear.engineerTier = tier; break;
                default: throw new ArgumentException($"Unknown Specialist {specialist}.");
            }
        }
        return gear;
    }

    private static GameData CreateData(Snapshot gear, int stage)
    {
        var data = new GameData
        {
            saveVersion = GameDataManager.SAVE_VERSION,
            currentStage = Mathf.Max(1, stage),
            fortifyAmmoLevel = gear.ammo,
            combatTrainingLevel = gear.training,
            firstAidKitLevel = gear.firstAid,
            scrapScavengingLevel = gear.scavenging,
            squadSlots = gear.slots,
            starterGranted = true
        };
        if (gear.grenadierTier > 0) Enlist(data, "Grenadier", gear.grenadierTier);
        if (gear.sniperTier > 0) Enlist(data, "Sniper", gear.sniperTier);
        if (gear.engineerTier > 0) Enlist(data, "Engineer", gear.engineerTier);
        return data;
    }

    // Without traits, so benchmarks measure the class and nothing else.
    private static void Enlist(GameData data, string archetype, int tier)
    {
        var specialist = new Survivor { survivorName = archetype, archetypeName = archetype, tier = tier };
        data.specialistRoster.Add(specialist);
        RosterRules.Deploy(data, specialist);
    }
    #endregion

    // One run
    #region
    private struct RunInfo
    {
        public string mode;
        public string gear;
        public int stage;
        public int campaign;
        public int run;
        public bool isFarming;
    }

    // Repeatable, and different for every run of every worker with its own seed.
    private int Seed(int campaign, int run)
    {
        unchecked
        {
            uint hash = 2166136261;
            foreach (int part in new[] { args.seed, campaign, run }) hash = (hash ^ (uint)part) * 16777619 ^ (hash >> 13);
            return (int)(hash & 0x7fffffff);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == SceneTransitionManager.HIGHWAY_SCENE) isSceneReady = true;
    }

    private IEnumerator PlayRun(RunInfo info)
    {
        int seed = Seed(info.campaign, info.run);
        UnityEngine.Random.InitState(seed);
        SwarmTelemetry.Reset();
        GameData data = GameDataManager.Instance.gameData;

        // EndRun stopped the clock. Nothing here waits on scaled time, but the next scene needs it running.
        Time.timeScale = 1f;
        isSceneReady = false;
        SceneTransitionManager.Instance.LoadHighwayScene(info.stage);
        while (!isSceneReady) yield return null;
        yield return null; // Everything in the scene has had its Start.

        RunManager run = RunManager.Instance;
        movement = PlayerManager.Instance.GetComponent<PlayerMovement>();
        strike = FindAnyObjectByType<LaneStrike>(FindObjectsInactive.Include);
        bot = new SwarmBot(args.profile, new System.Random(seed), run, FindAnyObjectByType<GameTimer>(), strike,
            FindAnyObjectByType<LaneFlood>(FindObjectsInactive.Include));
        probe = new SwarmProbe();
        quiet = new SwarmQuiet();
        bossStartTime = -1f;
        frameRandom = new System.Random(~seed);
        frames = 0;
        frameSeconds = frameSquares = 0f;
        bossStartHealth = 0;
        // Now, because a defeat clears the squad. Sorted, so the same squad always reads the same.
        List<string> classes = RosterRules.GetDeployed(data).ConvertAll(specialist => specialist.archetypeName);
        classes.Sort(StringComparer.Ordinal);
        deployedAtStart = classes.Count;
        classesAtStart = classes.Count > 0 ? string.Join("+", classes) : "None";

        float startTime = Time.time;
        float limit = run.IsEndless ? MAX_ENDLESS_SECONDS : MAX_STAGE_SECONDS;
        while (run.State == RunState.Running && Time.time - startTime < limit) yield return null;

        lastRunSeconds = Time.time - startTime;
        WriteRun(info, data, run);
        bot = null;
    }

    void Update()
    {
        RunManager run = RunManager.Instance;
        if (bot == null || run == null || run.State != RunState.Running) return;

        // UIManager.Start sets it back to 1 in every scene.
        if (!args.IsLockstep) Time.timeScale = args.timeScale;
        else if (args.jitter > 0f) Time.captureDeltaTime = args.step * (1f + args.jitter * (float)(frameRandom.NextDouble() * 2.0 - 1.0));
        frames++;
        frameSeconds += Time.deltaTime;
        frameSquares += Time.deltaTime * Time.deltaTime;
        if (run.IsBossFight && bossStartTime < 0f)
        {
            bossStartTime = Time.time;
            bossStartHealth = PlayerManager.Instance.CurrentHealth;
        }
        bot.Tick();
        probe.Tick(movement, strike);
        quiet.Tick();
    }
    #endregion

    // Files
    #region
    private void OpenFiles()
    {
        runs = new SwarmCsv(Path.Combine(args.outDir, $"runs_{args.workerId}.csv"),
            "worker", "seed", "profile", "ads", "mode", "gear", "campaign", "run", "stage", "farming", "replay",
            "outcome", "hp", "maxHp", "seconds", "bossSeconds", "kills", "meters",
            "scrapVault", "scrapPickup", "scrapKills", "scrapReward", "rescueSeen", "rescued",
            "ammo", "training", "firstAid", "scavenging", "slots", "deployed", "classes", "roster",
            "lostShambler", "lostRunner", "lostHeavy", "lostSlam", "lostHazard", "lostSpitter", "shieldBlocks", "killedBy", "bossStartHp", "bossLostZombies",
            "shots", "laneChange", "lunge", "telegraph", "frameMs", "frameSpreadMs", "quietLongest", "quietShare");

        for (int stage = STAGES_PER_MILESTONE; stage <= args.lastStage; stage += STAGES_PER_MILESTONE) milestones.Add(stage);
        IReadOnlyList<int> tierStages = GameDataManager.Instance.SanctuaryConfig.TierUnlockStages;
        for (int i = 0; i < tierStages.Count; i++)
        {
            if (tierStages[i] <= args.lastStage) tiers.Add(i + 2); // Everyone starts at Tier 1.
        }

        var header = new List<string> { "worker", "seed", "profile", "ads", "campaign", "cleared", "stoppedAt", "runs", "farmRuns", "seconds" };
        foreach (int milestone in milestones) header.Add($"runsTo{milestone}");
        foreach (int tier in tiers) header.Add($"tier{tier}Run");
        header.AddRange(new[]
        {
            "boughtAmmo", "boughtTraining", "boughtFirstAid", "boughtScavenging", "boughtSlots",
            "medevacsScrap", "medevacsAd", "adDoubles", "scarredLost", "untreatedLost", "overCap", "dismissed", "scrapLeft"
        });
        campaigns = new SwarmCsv(Path.Combine(args.outDir, $"campaigns_{args.workerId}.csv"), header.ToArray());
    }

    private void WriteRun(RunInfo info, GameData data, RunManager run)
    {
        PlayerManager player = PlayerManager.Instance;
        RunResult result = run.Result;
        bool isFinished = run.State != RunState.Running;
        float mean = frameSeconds / Mathf.Max(1, frames);
        string outcome = !isFinished ? "Timeout" : !result.victory ? "Defeat" : result.isEndless ? "Extracted" : "Victory";
        runs.Write(args.workerId, args.seed, args.profile.name, args.ads, info.mode, info.gear, info.campaign, info.run, info.stage,
            info.isFarming, result.isReplay, outcome, player.CurrentHealth, player.maxHealth, lastRunSeconds,
            bossStartTime < 0f ? 0f : Time.time - bossStartTime, player.zombiesKilled, run.DistanceMeters,
            SwarmTelemetry.VaultScrap, player.scrapCount - SwarmTelemetry.VaultScrap, result.killScrap, result.stageReward,
            bot.SawRescue, isFinished && result.roster.rescued != null,
            data.fortifyAmmoLevel, data.combatTrainingLevel, data.firstAidKitLevel, data.scrapScavengingLevel, data.squadSlots,
            deployedAtStart, classesAtStart, data.specialistRoster.Count,
            SwarmTelemetry.HealthLost(HitSource.Shambler), SwarmTelemetry.HealthLost(HitSource.Runner), SwarmTelemetry.HealthLost(HitSource.Heavy),
            SwarmTelemetry.HealthLost(HitSource.Slam), SwarmTelemetry.HealthLost(HitSource.Hazard),
            SwarmTelemetry.HealthLost(HitSource.Spitter), SwarmTelemetry.ShieldBlocks,
            SwarmTelemetry.KilledBy == HitSource.Unknown ? "None" : SwarmTelemetry.KilledBy.ToString(), bossStartHealth, SwarmTelemetry.BossZombieHealthLost,
            SwarmTelemetry.Shots, probe.laneChange.Value, probe.lunge.Value, probe.telegraph.Value,
            1000f * mean, 1000f * Mathf.Sqrt(Mathf.Max(0f, frameSquares / Mathf.Max(1, frames) - mean * mean)), quiet.Longest, quiet.Share);
    }
    #endregion
}
#endif
