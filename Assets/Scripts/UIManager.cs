using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public enum BossBarState { Armored, Barricaded, Vulnerable, Channeling }

/// <summary>The highway HUD. RunEndPanel takes over when the run ends. Text is only rebuilt when its value changes.</summary>
public class UIManager : MonoBehaviour
{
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

    [Header("Run End")]
    [SerializeField] private RunEndPanel runEndPanel;

    private const float BANNER_SECONDS = 2f;

    // Leaves the space under the timer to the radio.
    private const float OVERDRIVE_Y = -390f;
    private const string SCRAP_FORMAT = MenuFactory.SCRAP + " {0}";
    private const float SCRAP_SECONDS = 0.25f;

    private CountUpText scrapCounter;
    private int shownSeconds = -1;
    private int shownMeters = -1;
    private string shownBossName;
    private PurchaseFlash scrapFlash;

    void Start()
    {
        Time.timeScale = 1f;
        BuildScrapFlash();
        UpdateOverdrive(0);
        PrepareBossBar();
        distanceText.gameObject.SetActive(RunManager.Instance.IsEndless);
        ShowExtraction(0f);
        StartCoroutine(ShowStageBanner());

        overdriveText.rectTransform.anchoredPosition = new Vector2(0f, OVERDRIVE_Y);
        if (RunManager.Instance.IsEndless) radio.MoveBelowExtraction();
        else radio.Show(RunManager.Instance.stage.radioLine);
#if !SWARM_SIM
        TutorialDirector.Attach(scrapCountText.transform.parent, radio);
#endif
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

    private bool isHudHidden;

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

    public void ShowRunEnd(RunResult result)
    {
        HideHud();
        runEndPanel.Show(result);
    }

    /// <summary>The run is over. Safe to call twice.</summary>
    public void HideHud()
    {
        if (isHudHidden) return;
        isHudHidden = true;
        ShowExtraction(0f);
        radio.Hide();
        stageBannerText.gameObject.SetActive(false);
        // Only made invisible: the last frame of the run may still update it.
        var hud = scrapCountText.transform.parent.gameObject.AddComponent<CanvasGroup>();
        hud.alpha = 0f;
        hud.blocksRaycasts = false;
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
