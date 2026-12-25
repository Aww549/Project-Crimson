using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public enum BossBarState { Armored, Barricaded, Vulnerable, Channeling }

/// <summary>
/// The highway HUD: health, how far the stage is and the Scrap, all on one line, so the road stays free. RunEndPanel takes over when the run ends. Text is only rebuilt when its value changes.
/// </summary>
public class UIManager : MonoBehaviour
{
    private static readonly Color BOSS_ARMORED_COLOR = new Color(0.75f, 0.15f, 0.12f);
    private static readonly Color BOSS_BARRICADED_COLOR = new Color(0.45f, 0.55f, 0.65f);
    private static readonly Color BOSS_VULNERABLE_COLOR = new Color(1f, 0.75f, 0.1f);
    private static readonly Color BOSS_CHANNELING_COLOR = new Color(1f, 0.1f, 0.6f);

    [Header("HUD")]
    public TextMeshProUGUI scrapCountText;
    [Tooltip("Not shown: how much of the stage is left can be seen, and nobody counts down.")]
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

    // The line. Both ends are equally wide, so its middle is the middle of the screen.
    private const float EDGE = 30f, TOP = 28f, LINE = 56f, END = 244f, GAP = 24f, WIDEST = 640f;
    private const float PROGRESS = 24f, WINDOW_BAR = 8f, GOAL = 62f;
    // Below it
    private const float BELOW = 102f, BOSS_HEIGHT = 56f, BOSS_WIDTH = 900f, UNDER_OFFER = 186f, OVERDRIVE = 160f;
    private static readonly Color PLATE_COLOR = new Color(0.03f, 0.05f, 0.1f, 0.72f);
    private const string SCRAP_FORMAT = MenuFactory.SCRAP + " {0}";
    private const float SCRAP_SECONDS = 0.25f;

    private CountUpText scrapCounter;
#if !SWARM_SIM
    private bool isWide;
    private RectTransform scrapPlate, distancePlate;
#endif
    private bool isOffering;
    private int shownSeconds = -1;
    private int shownMeters = -1;
    private string shownBossName;
    private PurchaseFlash scrapFlash;

    void Start()
    {
        Time.timeScale = 1f;
        timerText.gameObject.SetActive(false);
#if !SWARM_SIM
        BuildLine();
        Arrange();
#endif
        BuildScrapFlash();
        UpdateOverdrive(0);
        PrepareBossBar();
        distanceText.gameObject.SetActive(RunManager.Instance.IsEndless);
        ShowExtraction(0f);
        StartCoroutine(ShowStageBanner());

        if (!RunManager.Instance.IsEndless) radio.Show(RunManager.Instance.stage.radioLine);
#if !SWARM_SIM
        TutorialDirector.Attach(scrapCountText.transform.parent, radio);
#endif
    }

#if !SWARM_SIM
    // The line
    #region
    private void BuildLine()
    {
        Round((RectTransform)healthFill.parent, LINE).color = PLATE_COLOR;
        Round(healthFill, LINE);
        scrapPlate = Plate(scrapCountText.rectTransform);
        Round((RectTransform)bossBar.transform, BOSS_HEIGHT).color = PLATE_COLOR;
        Round(bossFill, BOSS_HEIGHT);
        scrapCountText.margin = new Vector4(0f, 0f, 16f, 0f);
        var bar = (RectTransform)stageProgressFill.parent;
        bool isEndless = RunManager.Instance.IsEndless;
        float height = isEndless ? WINDOW_BAR : PROGRESS;
        Round(bar, height).color = isEndless ? new Color(1f, 1f, 1f, 0.16f) : PLATE_COLOR;
        Round(stageProgressFill, height).color = MenuFactory.GOLD_COLOR;
        if (isEndless)
        {
            distancePlate = Plate(distanceText.rectTransform);
            distanceText.alignment = TextAlignmentOptions.Center;
            distanceText.fontSize = 42f;
            distanceText.margin = new Vector4(0f, 0f, 0f, 8f);
            bar.SetAsLastSibling();
            return;
        }
        // Where it leads: the stop on the road map, with its red circle if a boss waits there.
        RectTransform end = MenuFactory.FullScreen(bar, "Goal");
        end.anchorMin = end.anchorMax = new Vector2(1f, 0.5f);
        end.sizeDelta = Vector2.one * GOAL;
        MenuFactory.Plate(end, "UI/Map/" + (CampaignRules.IsBossStage(RunManager.Instance.StageNumber) ? "Boss" : "Stop"), new Color32(247, 238, 214, 255));
        TextMeshProUGUI number = MenuFactory.FullScreen(end, "Number").gameObject.AddComponent<TextMeshProUGUI>();
        number.font = extractButton.Font;
        number.fontSize = 34f;
        number.color = new Color32(58, 41, 30, 255);
        number.alignment = TextAlignmentOptions.Center;
        number.raycastTarget = false;
        number.SetText("{0}", RunManager.Instance.StageNumber);
    }

    private static Image Round(RectTransform rect, float height)
    {
        var image = rect.GetComponent<Image>();
        image.sprite = MenuFactory.Rounded;
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = 64f / height;
        return image;
    }

    // Behind a text and as big, so it can be read in front of any sky.
    private static RectTransform Plate(RectTransform text)
    {
        RectTransform rect = MenuFactory.FullScreen(text.parent, text.name + " Plate");
        rect.SetSiblingIndex(text.GetSiblingIndex());
        MenuFactory.Plate(rect, "UI/Rounded", PLATE_COLOR).pixelsPerUnitMultiplier = 64f / LINE;
        return rect;
    }

    private void Arrange()
    {
        isWide = ScreenShape.IsWide;
        bool isEndless = RunManager.Instance.IsEndless, isBoss = RunManager.Instance.IsBossFight;
        Put((RectTransform)healthFill.parent, 0f, EDGE, END, TOP, LINE);
        healthText.rectTransform.sizeDelta = new Vector2(END, LINE);
        Put(scrapCountText.rectTransform, 1f, -EDGE, END, TOP, LINE);
        Put(scrapPlate, 1f, -EDGE, END, TOP, LINE);
        float room = ((RectTransform)scrapCountText.transform.parent).rect.width - 2f * (EDGE + END + GAP);
        float middle = Mathf.Min(room, WIDEST);
        Put(distanceText.rectTransform, 0.5f, 0f, middle, TOP, LINE);
        if (distancePlate != null) Put(distancePlate, 0.5f, 0f, middle, TOP, LINE);
        float bar = isEndless ? middle - 36f : middle - GOAL * 0.5f;
        Put((RectTransform)stageProgressFill.parent, 0.5f, isEndless ? 0f : -GOAL * 0.25f, bar, isEndless ? TOP + LINE - WINDOW_BAR - 5f : TOP + (LINE - PROGRESS) * 0.5f, isEndless ? WINDOW_BAR : PROGRESS);

        // A wide screen has room for the boss on the line itself, and for the radio beside the road.
        Put((RectTransform)bossBar.transform, 0.5f, 0f, isWide ? Mathf.Min(BOSS_WIDTH, room) : BOSS_WIDTH, isWide ? TOP : BELOW, BOSS_HEIGHT);
        float below = isEndless ? UNDER_OFFER : isBoss && !isWide ? BELOW + BOSS_HEIGHT + 14f : BELOW;
        radio.PlaceAt(isWide, below);
        overdriveText.rectTransform.anchoredPosition = new Vector2(0f, -(isWide ? BELOW : below + OVERDRIVE));
    }

    // Measured from the top of the screen, and from its left, its middle or its right.
    private static void Put(RectTransform rect, float side, float x, float width, float top, float height)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(side, 1f);
        rect.anchoredPosition = new Vector2(x, -top);
        rect.sizeDelta = new Vector2(width, height);
    }

    void Update()
    {
        if (isWide != ScreenShape.IsWide && !isHudHidden) Arrange();
    }
    #endregion
#endif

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

    /// <summary>Fills the stage bar, once a second. Progress runs from 0 to 1.</summary>
    public void UpdateTimerDisplay(float time, float progress)
    {
        int seconds = Mathf.CeilToInt(time);
        if (seconds == shownSeconds) return;

        shownSeconds = seconds;
        SetFill(stageProgressFill, progress);
    }

    public void UpdateDistance(int meters)
    {
        if (meters == shownMeters) return;
        shownMeters = meters;
        distanceText.SetText("{0} m", meters);
    }

    /// <summary>Swaps the middle of the line for the offer to extract while it lasts, and back again at 0.</summary>
    public void ShowExtraction(float timeLeft)
    {
        bool isOpen = extractButton.Show(timeLeft);
        if (isOffering == isOpen) return;
        isOffering = isOpen;
        stageProgressFill.parent.gameObject.SetActive(!isOpen);
        distanceText.gameObject.SetActive(!isOpen);
#if !SWARM_SIM
        if (distancePlate != null) distancePlate.gameObject.SetActive(!isOpen);
#endif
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

    /// <summary>The way there is over. From here on only the boss's health counts.</summary>
    public void ShowBoss(string bossName)
    {
        stageProgressFill.parent.gameObject.SetActive(false);
#if !SWARM_SIM
        Arrange();
#endif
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
