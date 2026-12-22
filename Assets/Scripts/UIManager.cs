using System.Collections.Generic;
using System.Text;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public enum BossBarState { Armored, Barricaded, Vulnerable }

/// <summary>The highway HUD and the end-of-run screen. Text is only rebuilt when its value changes.</summary>
public class UIManager : MonoBehaviour
{
    private static readonly Color VICTORY_COLOR = new Color(0.35f, 0.9f, 0.4f);
    private static readonly Color DEFEAT_COLOR = new Color(0.95f, 0.3f, 0.25f);
    private static readonly Color BOSS_ARMORED_COLOR = new Color(0.75f, 0.15f, 0.12f);
    private static readonly Color BOSS_BARRICADED_COLOR = new Color(0.45f, 0.55f, 0.65f);
    private static readonly Color BOSS_VULNERABLE_COLOR = new Color(1f, 0.75f, 0.1f);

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
    [SerializeField] private Button medevacButton;
    [SerializeField] private TextMeshProUGUI medevacText;
    [SerializeField] private Button continueButton;
    [SerializeField] private TextMeshProUGUI continueText;
    [SerializeField] private Button sanctuaryButton;
    [SerializeField] private TextMeshProUGUI sanctuaryText;

    private const string CONTINUE_LABEL = "CONTINUE";
    private const string SANCTUARY_LABEL = "SANCTUARY";

    private int shownSeconds = -1;
    private int shownMeters = -1;
    private RunResult shownResult;
    private Button armedButton;

    void Start()
    {
        Time.timeScale = 1f;
        continueButton.onClick.AddListener(Continue);
        sanctuaryButton.onClick.AddListener(GoToSanctuary);
        medevacButton.onClick.AddListener(Medevac);
        gameOverPanel.SetActive(false);
        UpdateOverdrive(0);
        bossBar.SetActive(false);
        distanceText.gameObject.SetActive(RunManager.Instance.IsEndless);
        extractButton.Show(0f);
    }

    // Run end
    #region
    public void ShowRunEnd(RunResult result)
    {
        extractButton.Show(0f);
        runEndTitle.text = !result.victory ? "SQUAD OVERRUN"
            : result.isEndless ? "EXTRACTED"
            : result.stageNumber > 0 ? $"STAGE {result.stageNumber} CLEARED" : "STAGE CLEARED";
        runEndTitle.color = result.victory ? VICTORY_COLOR : DEFEAT_COLOR;
        runEndBreakdown.text = result.isEndless ? BuildEndlessText(result) : BuildStageText(result);

        shownResult = result;
        RefreshRunEnd();
        gameOverPanel.SetActive(true);
    }

    private static string BuildStageText(RunResult result)
    {
        string reward = result.victory ? $"+{result.stageReward}" : "MISSED";
        string rewardLabel = result.isReplay ? "Replay reward" : "Stage reward";
        return $"Scrap collected<pos=75%>+{result.collectedScrap}\n" +
            $"Kill bonus<pos=75%>+{result.killScrap}\n" +
            $"{rewardLabel}<pos=75%>{reward}\n" +
            $"<b>TOTAL SCRAP<pos=75%>+{result.Total}</b>";
    }

    private static string BuildEndlessText(RunResult result)
    {
        return RecordLine("Distance", $"{result.distanceMeters} m", result.records.distance) +
            RecordLine("Time", $"{result.seconds / 60:00}:{result.seconds % 60:00}", result.records.time) +
            RecordLine("Kills", result.kills.ToString(), result.records.kills) +
            $"Scrap + kill bonus<pos=68%>+{result.collectedScrap} +{result.killScrap}\n" +
            $"<b>TOTAL SCRAP<pos=68%>+{result.Total}</b>";
    }

    private static string RecordLine(string label, string value, bool isRecord)
    {
        return isRecord
            ? $"<color=#FACC15><b>{label}  <size=70%>NEW BEST</size><pos=68%>{value}</b></color>\n"
            : $"{label}<pos=68%>{value}\n";
    }

    // Runs again after a Medevac, which changes who is saved, at risk and lost.
    private void RefreshRunEnd()
    {
        RosterOutcome outcome = shownResult.roster;
        string unlocked = shownResult.unlockedNextStage ? $"<color=#FACC15><b>STAGE {shownResult.stageNumber + 1} UNLOCKED</b></color>\n" : "";
        if (shownResult.unlockedTier > 0)
        {
            unlocked += $"<color=#67E8F9><b>SANCTUARY TIER {shownResult.unlockedTier}: HIGHER UPGRADE CAPS</b></color>\n";
        }
        runEndRoster.text = unlocked + BuildRosterText(outcome);

        bool canMedevac = outcome.finalChance.Count > 0;
        medevacButton.gameObject.SetActive(canMedevac);
        if (canMedevac)
        {
            Survivor next = outcome.finalChance[0];
            int scrap = GameDataManager.Instance.gameData.totalScrap;
            medevacText.text = $"MEDEVAC {next.survivorName.ToUpperInvariant()}\n<size=70%>{RosterRules.MedevacCost(next)} of {scrap} Scrap</size>";
        }

        armedButton = null;
        continueText.text = CONTINUE_LABEL;
        sanctuaryText.text = SANCTUARY_LABEL;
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
        Survivor specialist = outcome.finalChance[0];
        if (!RosterRules.Medevac(data, specialist)) return;

        outcome.finalChance.Remove(specialist);
        outcome.saved.Add(specialist);
        RosterRules.LoseUnaffordable(data, outcome); // This one may have used up the Scrap for the next.
        GameDataManager.Instance.SaveGame();
        RefreshRunEnd();
    }

    private void Continue()
    {
        if (ConfirmLeaving(continueButton, continueText)) SceneTransitionManager.Instance.LoadMainMenu();
    }

    private void GoToSanctuary()
    {
        if (ConfirmLeaving(sanctuaryButton, sanctuaryText)) SceneTransitionManager.Instance.LoadCampScene();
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

    /// <summary>Shows the Extract button with its countdown, or hides it at 0.</summary>
    public void ShowExtraction(float timeLeft) => extractButton.Show(timeLeft);

    public void UpdateHealth(int health, int maxHealth)
    {
        healthText.SetText("{0} HP", health);
        SetFill(healthFill, (float)health / maxHealth);
    }

    public void UpdateScrapCount(int count)
    {
        scrapCountText.SetText("SCRAP {0}", count);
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
        bossNameText.text = bossName;
        bossBar.SetActive(true);
    }

    public void UpdateBoss(float healthFraction, BossBarState state)
    {
        SetFill(bossFill, healthFraction);
        bossFillImage.color = state == BossBarState.Vulnerable ? BOSS_VULNERABLE_COLOR
            : state == BossBarState.Barricaded ? BOSS_BARRICADED_COLOR
            : BOSS_ARMORED_COLOR;
    }

    private static void SetFill(RectTransform fill, float amount)
    {
        fill.anchorMax = new Vector2(Mathf.Clamp01(amount), 1f);
    }
}
