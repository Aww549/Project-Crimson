using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System;

/// <summary>
/// The v4.0 save file. Scrap is the only currency.
/// Bump GameDataManager.SAVE_VERSION whenever a change here breaks older saves.
/// </summary>
[Serializable]
public class GameData
{
    // Deliberately has no default: JsonUtility runs field initializers, so a save
    // written before versioning existed must read back as 0.
    public int saveVersion;

    public int totalScrap;

    [Header("Campaign")]
    [Tooltip("The first uncleared stage. One past the last stage once everything is cleared.")]
    public int currentStage = 1;
    public int currentLocation = 1;

    [Header("Endless Bests")]
    public int bestEndlessDistanceMeters;
    public int bestEndlessSeconds;
    public int bestEndlessKills;

    [Header("Sanctuary")]
    [Tooltip("Unused, and kept only so the save format does not change. Use SanctuaryRules.Tier.")]
    public int sanctuaryTier = 1;

    [Header("Armory")]
    public int fortifyAmmoLevel = 1;
    public int combatTrainingLevel = 1;

    [Header("Hospital")]
    public int firstAidKitLevel = 0;

    [Header("Workshop")]
    public int scrapScavengingLevel = 1;
    public int squadSlots = 1;

    [Header("Specialists")]
    public List<Survivor> specialistRoster = new List<Survivor>();
    [Tooltip("survivorIds of the squad, longest-deployed first.")]
    public List<string> deployedIds = new List<string>();
    public bool starterGranted;
    public float survivorPityChance = 0f;

    [Tooltip("What the player has been shown and has learned. Missing from older saves, which then start empty.")]
    public List<TutorialProgress> tutorial = new List<TutorialProgress>();
}

public class GameDataManager : MonoBehaviour
{
    public const int SAVE_VERSION = 1;
    private const int SAVE_TRIES = 5;
    private const int SAVE_RETRY_MILLISECONDS = 20;

    public static GameDataManager Instance { get; private set; }
    public GameData gameData;
#if !SWARM_SIM
    private string saveFilePath;
#endif

    /// <summary>Raised after every save, so open screens can refresh.</summary>
    public event Action Saved;

    [Tooltip("Tiers, caps and prices. The default tuning is used if this is empty.")]
    [SerializeField] private SanctuaryConfig sanctuaryConfig;

    [Tooltip("Kill bonus and rescue chances. The default tuning is used if this is empty.")]
    [SerializeField] private RunConfig runConfig;

    public SanctuaryConfig SanctuaryConfig => sanctuaryConfig;
    public RunConfig RunConfig => runConfig;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
#if !SWARM_SIM
            saveFilePath = Path.Combine(Application.persistentDataPath, "gameData.json");
#endif
            LoadGame();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Persistence
    #region
#if SWARM_SIM
    // Swarm builds keep everything in memory and contain no code that could touch the real save.
    public void LoadGame() => gameData = new GameData { saveVersion = SAVE_VERSION };
    public void SaveGame() => Saved?.Invoke();
#else
    public void LoadGame()
    {
        gameData = null;

        if (File.Exists(saveFilePath))
        {
            gameData = JsonUtility.FromJson<GameData>(File.ReadAllText(saveFilePath));
        }

        // Saves from another schema version are replaced, not migrated.
        if (gameData == null || gameData.saveVersion != SAVE_VERSION)
        {
            gameData = new GameData { saveVersion = SAVE_VERSION };
            SaveGame();
            Debug.Log($"Started a new save (version {SAVE_VERSION}).");
        }
    }

    public void SaveGame()
    {
        string json = JsonUtility.ToJson(gameData, true);

        // A virus scanner can hold the file for a moment. The game must go on, and the next save writes everything again.
        for (int tries = 1; !TryWrite(json); tries++)
        {
            if (tries == SAVE_TRIES)
            {
                Debug.LogWarning("The save file is in use. Trying again at the next save.");
                break;
            }
            Thread.Sleep(SAVE_RETRY_MILLISECONDS);
        }

        Saved?.Invoke();
    }

    private bool TryWrite(string json)
    {
        try
        {
            // Written beside the save and then swapped in, so a crash mid-write cannot corrupt it.
            string tempPath = saveFilePath + ".tmp";
            File.WriteAllText(tempPath, json);
            if (File.Exists(saveFilePath)) File.Replace(tempPath, saveFilePath, null);
            else File.Move(tempPath, saveFilePath);
            return true;
        }
        catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
        {
            return false;
        }
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    /// <summary>For testing. Shows the whole tutorial again on this save.</summary>
    public void ReplayTutorial()
    {
        TutorialRules.Replay(gameData);
        SaveGame();
    }

    /// <summary>For testing the first minutes on a phone. The old save is kept beside the new one, under its own name.</summary>
    public void StartNewGame()
    {
        string folder = Path.GetDirectoryName(saveFilePath);
        if (File.Exists(saveFilePath)) File.Copy(saveFilePath, Path.Combine(folder, $"gameData.{DateTime.Now:yyyyMMdd-HHmmss}.json"));
        gameData = new GameData { saveVersion = SAVE_VERSION };
        SanctuaryManager.Instance.PrepareRoster();
        SaveGame();
    }
#endif
#endif
    #endregion

    // Upgrades and helpers
    #region
    public void AddScrap(int amount)
    {
        gameData.totalScrap += amount;
        SaveGame();
    }

    public void AddSpecialist(Survivor specialist)
    {
        gameData.specialistRoster.Add(specialist);
        SaveGame();
    }

    // Ad rewards. These live here because a reward can arrive after the screen that asked for it is gone.
    public bool GrantFreeMedevac(Survivor specialist)
    {
        if (!RosterRules.MedevacFree(gameData, specialist)) return false;
        SaveGame();
        return true;
    }

    public bool GrantDoubleScrap(ref RunResult result)
    {
        if (!RunRules.DoubleScrap(gameData, ref result)) return false;
        SaveGame();
        return true;
    }

    public bool TryBuyUpgrade(SanctuaryUpgrade upgrade)
    {
        if (!SanctuaryRules.TryBuy(gameData, upgrade, sanctuaryConfig)) return false;
        TutorialRules.MarkDone(gameData, TutorialBeat.FirstSpend);
        SaveGame();
        return true;
    }

    public bool TryBuySlot()
    {
        if (!SanctuaryRules.TryBuySlot(gameData, sanctuaryConfig)) return false;
        TutorialRules.MarkDone(gameData, TutorialBeat.FirstSpend);
        SaveGame();
        return true;
    }
    #endregion
}
