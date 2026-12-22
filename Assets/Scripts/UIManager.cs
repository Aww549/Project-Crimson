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
    public TextMeshProUGUI survivorCountText;
    public TextMeshProUGUI scrapCountText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI shieldText;
    public TextMeshProUGUI overdriveText;
    [Tooltip("Resized through its right anchor.")]
    public RectTransform healthFill;
    [Tooltip("Resized through its right anchor.")]
    public RectTransform stageProgressFill;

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
    public Button returnButton;

    private int shownSeconds = -1;

    void Start()
    {
        Time.timeScale = 1f;
        if (returnButton != null) returnButton.onClick.AddListener(ReturnToSanctuary);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        UpdateOverdrive(0);
        bossBar.SetActive(false);
    }

    public void ShowRunEnd(RunResult result)
    {
        string stageName = result.stageNumber > 0 ? $"STAGE {result.stageNumber}" : "STAGE";
        runEndTitle.text = result.victory ? stageName + " CLEARED" : "SQUAD OVERRUN";
        runEndTitle.color = result.victory ? VICTORY_COLOR : DEFEAT_COLOR;

        string reward = result.victory ? $"+{result.stageReward}" : "MISSED";
        string rewardLabel = result.isReplay ? "Replay reward" : "Stage reward";
        runEndBreakdown.text =
            $"Scrap collected<pos=75%>+{result.collectedScrap}\n" +
            $"Kill bonus<pos=75%>+{result.killScrap}\n" +
            $"{rewardLabel}<pos=75%>{reward}\n" +
            $"<b>TOTAL SCRAP<pos=75%>+{result.Total}</b>";
        string unlocked = result.unlockedNextStage ? $"<color=#FACC15><b>STAGE {result.stageNumber + 1} UNLOCKED</b></color>\n" : "";
        runEndRoster.text = unlocked + BuildRosterText(result.roster);

        gameOverPanel.SetActive(true);
    }

    // The worst news comes first.
    private static string BuildRosterText(RosterOutcome outcome)
    {
        var builder = new StringBuilder();
        foreach (Survivor lost in outcome.lostForever)
        {
            builder.AppendLine($"<color=#F87171><b>LOST FOREVER: {Describe(lost)}</b></color>");
        }
        foreach (Survivor downed in outcome.downed)
        {
            builder.AppendLine($"<color=#FB923C>DOWNED: {Describe(downed)}</color>");
        }
        if (outcome.rescueLost != null)
        {
            builder.AppendLine($"<color=#A1A1AA>RESCUE FAILED: {Describe(outcome.rescueLost)}</color>");
        }
        if (outcome.rescued != null)
        {
            builder.AppendLine($"<color=#4ADE80>RESCUED: {Describe(outcome.rescued)}</color>");
        }
        return builder.ToString();
    }

    private static string Describe(Survivor specialist)
    {
        return $"{specialist.survivorName}, T{specialist.tier} {specialist.archetypeName}";
    }

    private void ReturnToSanctuary()
    {
        Time.timeScale = 1f;
        SceneTransitionManager.Instance.LoadCampScene();
    }

    /// <summary>Shows time as Minutes:Seconds and fills the stage bar. Progress runs from 0 to 1.</summary>
    public void UpdateTimerDisplay(float time, float progress)
    {
        int seconds = Mathf.CeilToInt(time);
        if (seconds == shownSeconds) return;

        shownSeconds = seconds;
        timerText.SetText("{0:00}:{1:00}", seconds / 60, seconds % 60);
        SetFill(stageProgressFill, progress);
    }

    public void UpdateSquadCount(int count)
    {
        survivorCountText.SetText("SQUAD {0}", count);
    }

    public void UpdateHealth(int health, int maxHealth)
    {
        healthText.SetText("{0} HP", health);
        SetFill(healthFill, (float)health / maxHealth);
    }

    public void UpdateShields(int count)
    {
        shieldText.SetText("SHIELD {0}", count);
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
