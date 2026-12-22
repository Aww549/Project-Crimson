using UnityEngine;
using System.Collections.Generic;
using System.IO;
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
}

public class GameDataManager : MonoBehaviour
{
    public const int SAVE_VERSION = 1;

    public static GameDataManager Instance { get; private set; }
    public GameData gameData;
    private string saveFilePath;

    /// <summary>Raised after every save, so open screens can refresh.</summary>
    public event Action Saved;

    private const int BASE_UPGRADE_COST = 50;
    private const int COST_INCREASE_PER_LEVEL = 25;
    private const int SHIELD_BASE_COST = 250;
    public const int MAX_FIRST_AID_LEVEL = 5;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            saveFilePath = Path.Combine(Application.persistentDataPath, "gameData.json");
            LoadGame();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Persistence
    #region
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

        // Written beside the save and then swapped in, so a crash mid-write cannot corrupt it.
        string tempPath = saveFilePath + ".tmp";
        File.WriteAllText(tempPath, json);
        if (File.Exists(saveFilePath)) File.Replace(tempPath, saveFilePath, null);
        else File.Move(tempPath, saveFilePath);

        Saved?.Invoke();
    }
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

    public int GetUpgradeCost(int currentLevel)
    {
        return BASE_UPGRADE_COST + ((currentLevel - 1) * COST_INCREASE_PER_LEVEL);
    }

    public int GetShieldUpgradeCost()
    {
        if (gameData.firstAidKitLevel >= MAX_FIRST_AID_LEVEL) return 999999;
        return SHIELD_BASE_COST * (gameData.firstAidKitLevel + 1);
    }

    /// <summary>Armory: raises starting bullet damage.</summary>
    public bool TryPurchaseFortifyAmmo()
    {
        return TryPurchase(ref gameData.fortifyAmmoLevel, GetUpgradeCost(gameData.fortifyAmmoLevel));
    }

    /// <summary>Armory: raises starting squad size, which sets the baseline fire rate.</summary>
    public bool TryPurchaseCombatTraining()
    {
        return TryPurchase(ref gameData.combatTrainingLevel, GetUpgradeCost(gameData.combatTrainingLevel));
    }

    /// <summary>Workshop: raises the value of Scrap pickups.</summary>
    public bool TryPurchaseScrapScavenging()
    {
        return TryPurchase(ref gameData.scrapScavengingLevel, GetUpgradeCost(gameData.scrapScavengingLevel));
    }

    /// <summary>Hospital: level 1 grants the starting shield, later levels raise squad HP.</summary>
    public bool TryPurchaseFirstAidKit()
    {
        if (gameData.firstAidKitLevel >= MAX_FIRST_AID_LEVEL) return false;
        return TryPurchase(ref gameData.firstAidKitLevel, GetShieldUpgradeCost());
    }

    private bool TryPurchase(ref int level, int cost)
    {
        if (gameData.totalScrap < cost) return false;

        gameData.totalScrap -= cost;
        level++;
        SaveGame();
        return true;
    }
    #endregion
}
