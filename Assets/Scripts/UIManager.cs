using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public enum BossBarState { Armored, Barricaded, Vulnerable, Channeling }

/// <summary>The highway HUD and the end-of-run screen. Text is only rebuilt when its value changes.</summary>
public class UIManager : MonoBehaviour
{
    private static readonly Color VICTORY_COLOR = new Color(0.35f, 0.9f, 0.4f);
    private static readonly Color DEFEAT_COLOR = new Color(0.95f, 0.3f, 0.25f);
    private static readonly Color BOSS_ARMORED_COLOR = new Color(0.75f, 0.15f, 0.12f);
    private static readonly Color BOSS_BARRICADED_COLOR = new Color(0.45f, 0.55f, 0.65f);
    private static readonly Color BOSS_VULNERABLE_COLOR = new Color(1f, 0.75f, 0.1f);
    private static readonly Color BOSS_CHANNELING_COLOR = new Color(1f, 0.1f, 0.6f);

    [Header("HUD")]
    public TextMeshProUGUI scrapCountText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI overdriveText;
    [Tooltip("Resized through its right anchor.")]
    public RectTransform healthFill;
    [Tooltip("Resized through its right anchor.")]
    public RectTransform stageProgressFill;

    [Header("Endless")]
    [SerializeField] private TextMeshProUGUI distanceText;
    [SerializeField] private ExtractButton extractButton;

    [Header("Stage Start")]
    [Tooltip("Must not be a raycast target, or it would block swipes.")]
    [SerializeField] private TextMeshProUGUI stageBannerText;

    [Header("Radio")]
    [SerializeField] private RadioBanner radio;

    [Header("Boss")]
    public GameObject bossBar;
    [Tooltip("Resized through its right anchor.")]
    public RectTransform bossFill;
    public Image bossFillImage;
    public TextMeshProUGUI bossNameText;

    [Header("Run End UI")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI runEndTitle;
    public TextMeshProUGUI runEndBreakdown;
    [Tooltip("What happened to the Specialists.")]
    public TextMeshProUGUI runEndRoster;
    [SerializeField] private Button doubleScrapButton;
    [SerializeField] private TextMeshProUGUI doubleScrapText;
    [SerializeField] private Button adMedevacButton;
    [SerializeField] private TextMeshProUGUI adMedevacText;
    [SerializeField] private Button medevacButton;
    [SerializeField] private TextMeshProUGUI medevacText;
    [SerializeField] private Button continueButton;
    [SerializeField] private TextMeshProUGUI continueText;
    [SerializeField] private Button sanctuaryButton;
    [SerializeField] private TextMeshProUGUI sanctuaryText;

    private const float BANNER_SECONDS = 2f;
    private const string SANCTUARY_LABEL = "SANCTUARY";
    private const string MENU_LABEL = "MAIN MENU";
    private const float FULL_BUTTON_WIDTH = 700f;
    private const float HALF_BUTTON_WIDTH = 426f;
    private const float HALF_BUTTON_OFFSET = 222f;

    // In the campaign, Overdrive leaves the space under the timer to the radio.
    private const float CAMPAIGN_OVERDRIVE_Y = -390f;
    private const float RUN_END_ZOOM = 1.06f;
    private const string SCRAP_FORMAT = "SCRAP {0}";
    private const float SCRAP_SECONDS = 0.25f;
    private const float BREAKDOWN_SECONDS = 0.7f;

    private CountUpText scrapCounter;
    private CountUpText breakdownCounter;
    private int shownSeconds = -1;
    private int shownMeters = -1;
    private string shownBossName;
    private RunResult shownResult;
    private Button armedButton;
    private Button menuButton;
    private TextMeshProUGUI menuText;
    private PurchaseFlash scrapFlash;

    void Start()
    {
        Time.timeScale = 1f;
        BuildMenuButton();
        BuildScrapFlash();
        continueButton.onClick.AddListener(Continue);
        menuButton.onClick.AddListener(GoToMainMenu);
        sanctuaryButton.onClick.AddListener(GoToSanctuary);
        medevacButton.onClick.AddListener(Medevac);
        adMedevacButton.onClick.AddListener(WatchForMedevac);
        doubleScrapButton.onClick.AddListener(WatchForDoubleScrap);
        // These are plain buttons, without the MenuButtonAnimator that clicks everywhere else.
        foreach (Button button in new[] { continueButton, sanctuaryButton, menuButton, medevacButton, adMedevacButton, doubleScrapButton })
        {
            button.onClick.AddListener(PlayClick);
        }
        RewardedAds.Changed += OnAdsChanged;
        breakdownCounter = CountUpText.On(runEndBreakdown);
        PanelTransition.Add(gameOverPanel, Vector2.zero, RUN_END_ZOOM);
        gameOverPanel.SetActive(false);
        UpdateOverdrive(0);
        PrepareBossBar();
        distanceText.gameObject.SetActive(RunManager.Instance.IsEndless);
        ShowExtraction(0f);
        StartCoroutine(ShowStageBanner());

        if (RunManager.Instance.IsEndless) return;
        overdriveText.rectTransform.anchoredPosition = new Vector2(0f, CAMPAIGN_OVERDRIVE_Y);
        radio.Show(RunManager.Instance.stage.radioLine);
    }

    void OnDestroy()
    {
        RewardedAds.Changed -= OnAdsChanged;
    }

    private static void PlayClick()
    {
        AudioManager.Play(SoundId.UIClick);
        HapticsManager.Play(HapticCue.Tap);
    }

    // Shares a row with Sanctuary. A copy, so the two always look alike.
    private void BuildMenuButton()
    {
        menuButton = Instantiate(sanctuaryButton, sanctuaryButton.transform.parent);
        menuButton.name = "MainMenu_Button";
        menuText = menuButton.GetComponentInChildren<TextMeshProUGUI>(true);
        foreach (TextMeshProUGUI label in new[] { sanctuaryText, menuText })
        {
            label.margin = new Vector4(16f, 0f, 16f, 0f);
            label.fontSizeMax = label.fontSize;
            label.fontSizeMin = 24f;
            label.enableAutoSizing = true;
        }
        PlaceButton(sanctuaryButton, -HALF_BUTTON_OFFSET, HALF_BUTTON_WIDTH);
        PlaceButton(menuButton, HALF_BUTTON_OFFSET, HALF_BUTTON_WIDTH);
    }

    // Behind the Scrap counter and exactly as big.
    private void BuildScrapFlash()
    {
        RectTransform source = scrapCountText.rectTransform;
        var rect = new GameObject("ScrapFlash", typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(source.parent, false);
        rect.SetSiblingIndex(source.GetSiblingIndex());
        rect.anchorMin = source.anchorMin;
        rect.anchorMax = source.anchorMax;
        rect.pivot = source.pivot;
        rect.anchoredPosition = source.anchoredPosition;
        rect.sizeDelta = source.sizeDelta;
        scrapFlash = PurchaseFlash.Create(rect, source.sizeDelta + new Vector2(20f, 20f));
    }

    // Makes room for the longest text now, so the first warning of a fight does not allocate.
    private void PrepareBossBar()
    {
        bossBar.SetActive(true);
        bossNameText.text = BossController.CHANNEL_WARNING;
        bossNameText.ForceMeshUpdate();
        bossBar.SetActive(false);
    }

    /// <summary>Lights up the Scrap counter, to show where the Scrap from a Vault went.</summary>
    public void FlashScrap() => scrapFlash.Play();

    private IEnumerator ShowStageBanner()
    {
        RunManager run = RunManager.Instance;
        stageBannerText.gameObject.SetActive(run.StageNumber > 0);
        if (run.StageNumber == 0) yield break;

        string location = run.Biome != null ? $" \u2014 {run.Biome.locationName.ToUpperInvariant()}" : "";
        stageBannerText.text = $"STAGE {run.StageNumber}{location}";
        yield return new WaitForSeconds(BANNER_SECONDS);
        stageBannerText.gameObject.SetActive(false);
    }

    // Run end
    #region
    public void ShowRunEnd(RunResult result)
    {
        ShowExtraction(0f);
        radio.Hide();
        stageBannerText.gameObject.SetActive(false);
        runEndTitle.text = !result.victory ? "SQUAD OVERRUN"
            : result.isEndless ? "EXTRACTED"
            : result.stageNumber > 0 ? $"STAGE {result.stageNumber} CLEARED" : "STAGE CLEARED";
        runEndTitle.color = result.victory ? VICTORY_COLOR : DEFEAT_COLOR;
        shownResult = result;
        RefreshRunEnd();
        gameOverPanel.SetActive(true);
    }

    // Numbered formats, so every line can count up without building a new text each frame.
    private void ShowBreakdown(RunResult result)
    {
        // An ad doubles these two lines and nothing else, so the 2x stands beside them.
        int loot = result.isDoubled ? 2 : 1;
        int collected = result.collectedScrap * loot, forKills = result.killScrap * loot;
        if (result.isEndless)
        {
            breakdownCounter.RollAll(EndlessFormat(result), BREAKDOWN_SECONDS, new float[] { result.distanceMeters, result.seconds / 60, result.seconds % 60,
                result.kills, collected, forKills, result.extractionBonus, result.Total });
            return;
        }
        breakdownCounter.RollAll(StageFormat(result), BREAKDOWN_SECONDS, new float[] { collected, forKills, result.stageReward, result.Total });
    }

    private static string StageFormat(RunResult result)
    {
        string doubled = DoubledMark(result);
        return $"Scrap collected{doubled}<pos=75%>" + "+{0}\n" + $"Kill bonus{doubled}<pos=75%>" + "+{1}\n" +
            (result.isReplay ? "Replay reward" : "Stage reward") + "<pos=75%>" + (result.victory ? "+{2}" : "MISSED") + "\n" +
            "<b>TOTAL SCRAP<pos=75%><color=#FACC15>+{3}</color></b>";
    }

    private static string EndlessFormat(RunResult result)
    {
        return RecordLine("Distance", "{0} m", result.records.distance) +
            RecordLine("Time", "{1:00}:{2:00}", result.records.time) +
            RecordLine("Kills", "{3}", result.records.kills) +
            $"Scrap + kill bonus{DoubledMark(result)}<pos=68%>" + "+{4} +{5}\n" +
            "Extraction bonus<pos=68%>" + (result.victory ? "<color=#4ADE80>+{6}</color>" : "MISSED") + "\n" +
            "<b>TOTAL SCRAP<pos=68%><color=#FACC15>+{7}</color></b>";
    }

    private static string DoubledMark(RunResult result) => result.isDoubled ? " <color=#FACC15><b>2x</b></color>" : "";

    private static string RecordLine(string label, string value, bool isRecord)
    {
        return isRecord
            ? $"<color=#FACC15><b>{label}  <size=70%>NEW BEST</size><pos=68%>{value}</b></color>\n"
            : $"{label}<pos=68%>{value}\n";
    }

    // Runs again after anything that changes the payout, or who is saved, at risk and lost.
    private void RefreshRunEnd()
    {
        RosterOutcome outcome = shownResult.roster;
        ShowBreakdown(shownResult);
        string unlocked = shownResult.unlockedNextStage ? $"<color=#FACC15><b>STAGE {shownResult.stageNumber + 1} UNLOCKED</b></color>\n" : "";
        if (shownResult.unlockedTier > 0)
        {
            unlocked += $"<color=#67E8F9><b>SANCTUARY TIER {shownResult.unlockedTier}: HIGHER UPGRADE CAPS</b></color>\n";
        }
        runEndRoster.text = unlocked + BuildRosterText(outcome);

        ShowMedevacs(outcome.finalChance);

        bool canDouble = GameDataManager.Instance != null && RewardedAds.IsReady(AdPlacement.DoubleScrap) && RunRules.CanDoubleScrap(shownResult);
        doubleScrapButton.gameObject.SetActive(canDouble);
        doubleScrapButton.interactable = !RewardedAds.IsBusy;
        doubleScrapText.text = $"2x LOOT: +{shownResult.Lootable} (WATCH AD)";

        // Nobody leaves while an ad is open.
        bool isBlocked = NextRun().HasValue && RosterRules.IsOverCap(GameDataManager.Instance.gameData);
        continueButton.interactable = !RewardedAds.IsBusy && !isBlocked;
        sanctuaryButton.interactable = !RewardedAds.IsBusy;
        menuButton.interactable = !RewardedAds.IsBusy;

        armedButton = null;
        continueText.text = isBlocked ? "ROSTER FULL" : ContinueLabel();
        sanctuaryText.text = SANCTUARY_LABEL;
        menuText.text = MENU_LABEL;
    }

    // The run the first button starts, or null if it leads back to the campaign view instead.
    private int? NextRun()
    {
        if (GameDataManager.Instance == null) return null;
        if (shownResult.isEndless) return SceneTransitionManager.ENDLESS;
        if (shownResult.nextStage > 0) return shownResult.nextStage;
        return !shownResult.victory && shownResult.stageNumber > 0 ? shownResult.stageNumber : (int?)null;
    }

    private string ContinueLabel()
    {
        if (!NextRun().HasValue) return "CONTINUE";
        if (shownResult.isEndless) return shownResult.victory ? "PLAY AGAIN" : "RETRY";
        return shownResult.victory ? "NEXT STAGE" : $"RETRY STAGE {shownResult.stageNumber}";
    }

    private void ShowMedevacs(List<Survivor> atRisk)
    {
        bool hasAd = atRisk.Count > 0 && RewardedAds.IsReady(AdPlacement.EmergencyMedevac);
        medevacButton.gameObject.SetActive(atRisk.Count > 0);
        adMedevacButton.gameObject.SetActive(hasAd);
        PlaceButton(medevacButton, hasAd ? -HALF_BUTTON_OFFSET : 0f, hasAd ? HALF_BUTTON_WIDTH : FULL_BUTTON_WIDTH);
        PlaceButton(adMedevacButton, HALF_BUTTON_OFFSET, HALF_BUTTON_WIDTH);
        if (atRisk.Count == 0) return;

        GameData data = GameDataManager.Instance.gameData;
        Survivor forScrap = NextForScrap(atRisk);
        int cost = RosterRules.MedevacCost(forScrap);
        bool canPay = RosterRules.CanMedevac(data, forScrap);
        medevacButton.interactable = canPay && !RewardedAds.IsBusy;
        string price = canPay ? $"{cost} of {data.totalScrap} Scrap" : $"{cost} Scrap, need {cost - data.totalScrap} more";
        medevacText.text = $"MEDEVAC {forScrap.survivorName.ToUpperInvariant()}\n<size=70%>{price}</size>";

        adMedevacButton.interactable = !RewardedAds.IsBusy;
        adMedevacText.text = $"SAVE {NextForAd(atRisk).survivorName.ToUpperInvariant()}\n<size=70%>Free, watch ad</size>";
    }

    // Scrap goes to someone it can pay for. An ad is offered first for someone it cannot.
    private static Survivor NextForScrap(List<Survivor> atRisk)
    {
        GameData data = GameDataManager.Instance.gameData;
        return atRisk.Find(specialist => RosterRules.CanMedevac(data, specialist)) ?? atRisk[0];
    }

    private static Survivor NextForAd(List<Survivor> atRisk)
    {
        GameData data = GameDataManager.Instance.gameData;
        return atRisk.Find(specialist => !RosterRules.CanMedevac(data, specialist)) ?? atRisk[0];
    }

    private static void PlaceButton(Button button, float x, float width)
    {
        var rect = (RectTransform)button.transform;
        rect.anchoredPosition = new Vector2(x, rect.anchoredPosition.y);
        rect.sizeDelta = new Vector2(width, rect.sizeDelta.y);
    }

    private void OnAdsChanged()
    {
        if (gameOverPanel.activeSelf) RefreshRunEnd();
    }

    // Both rewards can arrive after this screen is gone. The save is always updated; the screen only if it is still here.
    private void WatchForDoubleScrap()
    {
        RewardedAds.Show(AdPlacement.DoubleScrap, () =>
        {
            GameDataManager.Instance.GrantDoubleScrap(ref shownResult);
            if (this != null) RefreshRunEnd();
        });
    }

    private void WatchForMedevac()
    {
        RosterOutcome outcome = shownResult.roster;
        Survivor specialist = NextForAd(outcome.finalChance);
        RewardedAds.Show(AdPlacement.EmergencyMedevac, () =>
        {
            if (!GameDataManager.Instance.GrantFreeMedevac(specialist)) return;
            outcome.finalChance.Remove(specialist);
            outcome.saved.Add(specialist);
            if (this != null) RefreshRunEnd();
        });
    }

    // The worst news comes first.
    private static string BuildRosterText(RosterOutcome outcome)
    {
        var builder = new StringBuilder();
        foreach (Survivor lost in outcome.lostForever)
        {
            builder.AppendLine($"<color=#F87171><b>LOST FOREVER: {Describe(lost)}</b></color>");
        }
        foreach (Survivor atRisk in outcome.finalChance)
        {
            builder.AppendLine($"<color=#F87171>BLEEDING OUT: {Describe(atRisk)}</color>");
        }
        foreach (Survivor saved in outcome.saved)
        {
            builder.AppendLine($"<color=#4ADE80>SAVED: {Describe(saved)}, now Scarred</color>");
        }
        foreach (Survivor downed in outcome.downed)
        {
            builder.AppendLine($"<color=#FB923C>DOWNED: {Describe(downed)}, 1 run left</color>");
        }
        if (outcome.rescueLost != null)
        {
            builder.AppendLine($"<color=#A1A1AA>RESCUE FAILED: {Describe(outcome.rescueLost)}</color>");
        }
        if (outcome.rescued != null)
        {
            builder.AppendLine($"<color=#4ADE80>RESCUED: {Describe(outcome.rescued)}</color>");
        }
        if (GameDataManager.Instance != null && RosterRules.IsOverCap(GameDataManager.Instance.gameData))
        {
            int count = GameDataManager.Instance.gameData.specialistRoster.Count;
            builder.AppendLine($"<color=#FACC15>ROSTER {count}/{RosterRules.ROSTER_CAP}: dismiss {count - RosterRules.ROSTER_CAP} in Sanctuary</color>");
        }
        return builder.ToString();
    }

    private static string Describe(Survivor specialist)
    {
        return $"{specialist.survivorName}, T{specialist.tier} {specialist.archetypeName}";
    }

    private void Medevac()
    {
        RosterOutcome outcome = shownResult.roster;
        GameData data = GameDataManager.Instance.gameData;
        Survivor specialist = NextForScrap(outcome.finalChance);
        if (!RosterRules.Medevac(data, specialist)) return;
        AudioManager.Play(SoundId.UpgradeChime);

        outcome.finalChance.Remove(specialist);
        outcome.saved.Add(specialist);
        // This one may have used up the Scrap for the next. With ads, an offer may still be loading, so nobody is written off.
        if (!RewardedAds.IsEnabled) RunRules.LoseUnsavable(data, shownResult, false, false);
        GameDataManager.Instance.SaveGame();
        RefreshRunEnd();
    }

    private void Continue()
    {
        if (!ConfirmLeaving(continueButton, continueText)) return;
        int? next = NextRun();
        if (next.HasValue) SceneTransitionManager.Instance.LoadHighwayScene(next.Value);
        else SceneTransitionManager.Instance.LoadMainMenu();
    }

    private void GoToSanctuary()
    {
        if (ConfirmLeaving(sanctuaryButton, sanctuaryText)) SceneTransitionManager.Instance.LoadCampScene();
    }

    private void GoToMainMenu()
    {
        if (!ConfirmLeaving(menuButton, menuText)) return;
        SceneTransitionManager.Instance.LastMenuView = MenuView.Home;
        SceneTransitionManager.Instance.LoadMainMenu();
    }

    // Leaving gives up on anyone still bleeding out, so that takes a second tap on the same button.
    private bool ConfirmLeaving(Button button, TextMeshProUGUI label)
    {
        List<Survivor> atRisk = shownResult.roster.finalChance;
        if (atRisk.Count > 0 && armedButton != button)
        {
            RefreshRunEnd();
            armedButton = button;
            string who = atRisk.Count == 1 ? atRisk[0].survivorName.ToUpperInvariant() : $"{atRisk.Count} SPECIALISTS";
            label.text = $"TAP AGAIN: {who} WILL BE LOST";
            return false;
        }

        GameDataManager manager = GameDataManager.Instance;
        if (manager != null && RosterRules.LoseUntreated(manager.gameData)) manager.SaveGame();
        Time.timeScale = 1f;
        return true;
    }
    #endregion
    /// <summary>Shows time as Minutes:Seconds and fills the stage bar. Progress runs from 0 to 1.</summary>
    public void UpdateTimerDisplay(float time, float progress)
    {
        int seconds = Mathf.CeilToInt(time);
        if (seconds == shownSeconds) return;

        shownSeconds = seconds;
        timerText.SetText("{0:00}:{1:00}", seconds / 60, seconds % 60);
        SetFill(stageProgressFill, progress);
    }

    public void UpdateDistance(int meters)
    {
        if (meters == shownMeters) return;
        shownMeters = meters;
        distanceText.SetText("{0} m", meters);
    }

    /// <summary>Swaps the timer for the offer to extract while it lasts, and back again at 0.</summary>
    public void ShowExtraction(float timeLeft)
    {
        bool isTimerShown = !extractButton.Show(timeLeft);
        if (timerText.gameObject.activeSelf == isTimerShown) return;
        timerText.gameObject.SetActive(isTimerShown);
        stageProgressFill.parent.gameObject.SetActive(isTimerShown);
    }

    public void UpdateHealth(int health, int maxHealth)
    {
        healthText.SetText("{0} HP", health);
        SetFill(healthFill, (float)health / maxHealth);
    }

    public void UpdateScrapCount(int count)
    {
        if (scrapCounter == null) scrapCounter = CountUpText.On(scrapCountText); // The squad reports its Scrap before Start.
        scrapCounter.Roll(SCRAP_FORMAT, SCRAP_SECONDS, count);
    }

    /// <summary>Shows the Overdrive countdown, or hides it at 0.</summary>
    public void UpdateOverdrive(int secondsLeft)
    {
        overdriveText.gameObject.SetActive(secondsLeft > 0);
        if (secondsLeft > 0) overdriveText.SetText("OVERDRIVE {0}", secondsLeft);
    }

    /// <summary>Swaps the stage countdown for the boss health bar.</summary>
    public void ShowBoss(string bossName)
    {
        timerText.SetText("BOSS");
        SetFill(stageProgressFill, 1f);
        bossNameText.text = shownBossName = bossName;
        bossBar.SetActive(true);
        radio.Show(RunManager.Instance.stage.bossRadioLine);
    }

    /// <summary>Shows a call to action in place of the boss's name. Null brings the name back.</summary>
    public void ShowBossWarning(string warning)
    {
        bossNameText.text = warning ?? shownBossName;
    }

    public void UpdateBoss(float healthFraction, BossBarState state)
    {
        SetFill(bossFill, healthFraction);
        bossFillImage.color = state == BossBarState.Vulnerable ? BOSS_VULNERABLE_COLOR
            : state == BossBarState.Barricaded ? BOSS_BARRICADED_COLOR
            : state == BossBarState.Channeling ? BOSS_CHANNELING_COLOR
            : BOSS_ARMORED_COLOR;
    }

    private static void SetFill(RectTransform fill, float amount)
    {
        fill.anchorMax = new Vector2(Mathf.Clamp01(amount), 1f);
    }
}
