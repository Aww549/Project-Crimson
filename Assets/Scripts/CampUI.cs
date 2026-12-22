using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

// This script has been rewritten to match the scene hierarchy provided by the user.
// The variable names for buttons and text fields should now directly correspond
// to the names of the GameObjects in the scene, making them easy to assign.
public class CampUI : MonoBehaviour
{
    // === HIERARCHY: Main Panel ===
    [Header("Main Panel")]
    [SerializeField] private Button StartRunButton;
    [SerializeField] private Button RosterButton;
    [SerializeField] private Button BackButton; // Assuming this is the exit button
    [SerializeField] private TextMeshProUGUI TotalScrap_Text;
    [SerializeField] private TextMeshProUGUI Squad_Text;
    [SerializeField] private StageSelectUI stageSelect;

    // === HIERARCHY: Upgrades Panel -> DamageUpgrade_Row ===
    [Header("Damage Upgrade")]
    [SerializeField] private TextMeshProUGUI DamageLevel_Text;
    [SerializeField] private Button BuyDamage_Button;
    [SerializeField] private TextMeshProUGUI DamageCost_Text;

    // === HIERARCHY: Upgrades Panel -> StartingSurvivorsUpgrade_Row ===
    [Header("Starting Survivors Upgrade")]
    [SerializeField] private TextMeshProUGUI StartingSurvivorsLevel_Text;
    [SerializeField] private Button BuyStartingSurvivors_Button;
    [SerializeField] private TextMeshProUGUI StartingSurvivorsCost_Text;

    // === HIERARCHY: Upgrades Panel -> ScrapValueUpgrade_Row ===
    [Header("Scrap Value Upgrade")]
    [SerializeField] private TextMeshProUGUI ScrapValueLevel_Text;
    [SerializeField] private Button BuyScrapValue_Button;
    [SerializeField] private TextMeshProUGUI ScrapValueCost_Text;

    // === HIERARCHY: Upgrades Panel -> FirstAidKit_Row ===
    [Header("First Aid Kit Upgrade")]
    [SerializeField] private TextMeshProUGUI FirstAidKitLevel_Text;
    [SerializeField] private Button BuyFirstAidKit_Button;
    [SerializeField] private TextMeshProUGUI FirstAidKitCost_Text;


    void Start()
    {
        SetupButtonListeners();
        UpdateAllDisplays();
        // The roster overlay changes the save while this screen stays open underneath.
        if (GameDataManager.Instance != null) GameDataManager.Instance.Saved += UpdateAllDisplays;
    }

    private void SetupButtonListeners()
    {
        // Navigation
        if (StartRunButton != null) StartRunButton.onClick.AddListener(OnStartRun);
        if (RosterButton != null) RosterButton.onClick.AddListener(OnRosterButtonClick);
        if (BackButton != null) BackButton.onClick.AddListener(OnExitToMainMenu);

        // Upgrades
        if (BuyDamage_Button != null) BuyDamage_Button.onClick.AddListener(BuyFortifyAmmo);
        if (BuyFirstAidKit_Button != null) BuyFirstAidKit_Button.onClick.AddListener(BuyFirstAidKit);
        if (BuyScrapValue_Button != null) BuyScrapValue_Button.onClick.AddListener(BuyScrapScavenging);
        if (BuyStartingSurvivors_Button != null) BuyStartingSurvivors_Button.onClick.AddListener(BuyCombatTraining);
    }

    private void UpdateAllDisplays()
    {
        UpdateCurrencyDisplay();
        UpdateUpgradeLevelsAndCosts();
        UpdateSquadDisplay();
    }

    private void UpdateSquadDisplay()
    {
        if (GameDataManager.Instance == null || SanctuaryManager.Instance == null) return;

        var names = new List<string>();
        foreach (Survivor specialist in RosterRules.GetDeployed(GameDataManager.Instance.gameData))
        {
            SurvivorArchetype archetype = SanctuaryManager.Instance.GetArchetype(specialist.archetypeName);
            if (archetype == null) continue;
            string scarred = specialist.isScarred ? " <color=#F87171>SCARRED</color>" : "";
            names.Add($"{archetype.archetypeName} T{specialist.tier}{scarred}");
        }
        Squad_Text.text = names.Count > 0 ? "SQUAD: " + string.Join(", ", names) : "SQUAD: no Specialists";
    }

    private void UpdateUpgradeLevelsAndCosts()
    {
        if (GameDataManager.Instance == null) return;

        GameDataManager manager = GameDataManager.Instance;
        GameData data = manager.gameData;

        ShowUpgrade(DamageLevel_Text, DamageCost_Text, BuyDamage_Button,
            data.fortifyAmmoLevel, manager.GetUpgradeCost(data.fortifyAmmoLevel));
        ShowUpgrade(StartingSurvivorsLevel_Text, StartingSurvivorsCost_Text, BuyStartingSurvivors_Button,
            data.combatTrainingLevel, manager.GetUpgradeCost(data.combatTrainingLevel));
        ShowUpgrade(ScrapValueLevel_Text, ScrapValueCost_Text, BuyScrapValue_Button,
            data.scrapScavengingLevel, manager.GetUpgradeCost(data.scrapScavengingLevel));
        ShowUpgrade(FirstAidKitLevel_Text, FirstAidKitCost_Text, BuyFirstAidKit_Button,
            data.firstAidKitLevel, manager.GetShieldUpgradeCost(), data.firstAidKitLevel >= GameDataManager.MAX_FIRST_AID_LEVEL);
    }

    // The button greys out when the upgrade is maxed or too expensive, so a dead click never looks like a bug.
    private static void ShowUpgrade(TextMeshProUGUI levelText, TextMeshProUGUI costText, Button button, int level, int cost, bool isMaxed = false)
    {
        levelText.text = $"Level {level}";
        costText.text = isMaxed ? "MAX" : $"Cost: {cost}";
        button.interactable = !isMaxed && GameDataManager.Instance.gameData.totalScrap >= cost;
    }
    private void UpdateCurrencyDisplay()
    {
        if (GameDataManager.Instance != null && TotalScrap_Text != null)
        {
            TotalScrap_Text.text = $"Scrap: {GameDataManager.Instance.gameData.totalScrap}";
        }
    }

    // --- Button Handlers ---

    private void OnStartRun()
    {
        stageSelect.StartRun();
    }

    private void OnRosterButtonClick()
    {
        SceneTransitionManager.Instance.OpenSanctuaryOverlay();
    }

    private void OnExitToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    private void BuyFortifyAmmo()
    {
        if (GameDataManager.Instance != null && GameDataManager.Instance.TryPurchaseFortifyAmmo())
        {
            UpdateAllDisplays();
        }
    }

    private void BuyFirstAidKit()
    {
        if (GameDataManager.Instance != null && GameDataManager.Instance.TryPurchaseFirstAidKit())
        {
            UpdateAllDisplays();
        }
    }

    private void BuyScrapScavenging()
    {
        if (GameDataManager.Instance != null && GameDataManager.Instance.TryPurchaseScrapScavenging())
        {
            UpdateAllDisplays();
        }
    }

    private void BuyCombatTraining()
    {
        if (GameDataManager.Instance != null && GameDataManager.Instance.TryPurchaseCombatTraining())
        {
            UpdateAllDisplays();
        }
    }

    private void OnDestroy()
    {
        if (GameDataManager.Instance != null) GameDataManager.Instance.Saved -= UpdateAllDisplays;

        // Clean up listeners
        if (StartRunButton != null) StartRunButton.onClick.RemoveAllListeners();
        if (RosterButton != null) RosterButton.onClick.RemoveAllListeners();
        if (BackButton != null) BackButton.onClick.RemoveAllListeners();
        if (BuyDamage_Button != null) BuyDamage_Button.onClick.RemoveAllListeners();
        if (BuyFirstAidKit_Button != null) BuyFirstAidKit_Button.onClick.RemoveAllListeners();
        if (BuyScrapValue_Button != null) BuyScrapValue_Button.onClick.RemoveAllListeners();
        if (BuyStartingSurvivors_Button != null) BuyStartingSurvivors_Button.onClick.RemoveAllListeners();
    }
}