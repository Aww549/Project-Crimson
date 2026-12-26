using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public enum BossBarState { Armored, Barricaded, Vulnerable, Channeling }

/// <summary>
/// The highway HUD: health, how far the stage is and the Scrap, all on one line, so the road stays free. Each of them reacts to
/// what happens on the road. RunEndPanel takes over when the run ends. Text is only rebuilt when its value changes.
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
    private const float WINDOW_BAR = 7f, FOLLOWS = 4.5f; // The progress glides after the clock, this many times a second.
    // Below it
    private const float BELOW = 102f, BOSS_HEIGHT = 56f, BOSS_WIDTH = 900f, UNDER_OFFER = 186f, OVERDRIVE = 160f, BANNER = 330f, BANNER_WIDE = 190f;
    private const string SCRAP_FORMAT = MenuFactory.SCRAP + " {0}";
    private const float SCRAP_SECONDS = 0.25f;

    private CountUpText scrapCounter;
#if !SWARM_SIM
    private bool isWide;
    private RectTransform scrapPlate, distancePlate;
    private HealthBar healthBar;
    private ScrapCounter scrapLight;
    private ProgressRoad road;
    private float middleWidth, windowShown = -1f;
#endif
    private float health = 1f, progress, shownProgress;
    private bool hasShield;
    private int scrap;
    private bool isOffering;
    private int shownMeters = -1;
    private string shownBossName;

    void Start()
    {
        Time.timeScale = 1f;
        timerText.gameObject.SetActive(false);
#if !SWARM_SIM
        BuildLine();
        Arrange();
#endif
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
        // The parts from the scene give their places. What is shown there is built here.
        var place = (RectTransform)healthFill.parent;
        place.GetComponent<Image>().enabled = false;
        healthFill.gameObject.SetActive(false);
        healthBar = HealthBar.Create(place, healthText, new Vector2(END, LINE));
        healthBar.Set(health);
        healthBar.SetShield(hasShield);

        scrapPlate = Under(scrapCountText.rectTransform);
        scrapLight = ScrapCounter.Create(scrapPlate);
        Write(scrapCountText, 45f);
        scrapCountText.margin = new Vector4(26f, 0f, 0f, 0f); // Clear of the hole.
        Write(healthText, 45f);
        HudPaper.Sheet((RectTransform)bossBar.transform);
        bossFill.parent.gameObject.AddComponent<RectMask2D>().padding = Vector4.one * HudPaper.LINE;
        bossFillImage.sprite = Resources.Load<Sprite>(HudPaper.PAINT);
        Write(bossNameText, 44f);

        var bar = (RectTransform)stageProgressFill.parent;
        if (!RunManager.Instance.IsEndless)
        {
            bar.GetComponent<Image>().enabled = false;
            stageProgressFill.gameObject.SetActive(false);
            return;
        }
        Round(bar, WINDOW_BAR).color = new Color(HudPaper.INK.r, HudPaper.INK.g, HudPaper.INK.b, 0.25f);
        Round(stageProgressFill, WINDOW_BAR).color = HudPaper.PENCIL;
        bar.gameObject.AddComponent<Canvas>(); // Moves in every frame, and nothing else has to be drawn again for it.
        distancePlate = Under(distanceText.rectTransform);
        HudPaper.Sheet(distancePlate);
        Write(distanceText, 39f);
        distanceText.margin = new Vector4(0f, 0f, 0f, 8f);
        bar.SetAsLastSibling();
    }

    private static Image Round(RectTransform rect, float height)
    {
        var image = rect.GetComponent<Image>();
        image.sprite = MenuFactory.Rounded;
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = 64f / height;
        return image;
    }

    // Behind a text and as big.
    private static RectTransform Under(RectTransform text)
    {
        RectTransform rect = MenuFactory.FullScreen(text.parent, text.name + " Plate");
        rect.SetSiblingIndex(text.GetSiblingIndex());
        return rect;
    }

    // Ink on paper, in the narrow letters of the titles.
    private void Write(TextMeshProUGUI text, float size)
    {
        text.font = extractButton.Font;
        text.fontSize = size;
        text.color = HudPaper.INK;
        text.fontStyle = FontStyles.Normal;
        text.alignment = TextAlignmentOptions.Center;
    }

    private void Arrange()
    {
        isWide = ScreenShape.IsWide;
        bool isEndless = RunManager.Instance.IsEndless, isBoss = RunManager.Instance.IsBossFight;
        Put((RectTransform)healthFill.parent, 0f, EDGE, END, TOP, LINE);
        healthText.rectTransform.sizeDelta = new Vector2(END, LINE);
        foreach (RectTransform rect in new[] { scrapCountText.rectTransform, scrapPlate })
        {
            Put(rect, 1f, -EDGE - END * 0.5f, END, TOP + LINE * 0.5f, LINE);
            rect.pivot = Vector2.one * 0.5f; // Both grow from their middle.
        }
        float room = ((RectTransform)scrapCountText.transform.parent).rect.width - 2f * (EDGE + END + GAP);
        float middle = Mathf.Min(room, WIDEST);
        Put(distanceText.rectTransform, 0.5f, 0f, middle, TOP, LINE);
        if (distancePlate != null) Put(distancePlate, 0.5f, 0f, middle, TOP, LINE);
        var bar = (RectTransform)stageProgressFill.parent;
        Put(bar, 0.5f, 0f, isEndless ? middle - 36f : middle, isEndless ? TOP + LINE - WINDOW_BAR - 9f : TOP, isEndless ? WINDOW_BAR : LINE);
        if (!isEndless && middle != middleWidth)
        {
            if (road != null) Destroy(road.gameObject);
            road = ProgressRoad.Create(MenuFactory.FullScreen(bar, "Way"), RunManager.Instance.StageNumber, extractButton.Font, middle);
        }
        middleWidth = middle;

        // A wide screen has room for the boss on the line itself, and for the radio beside the road.
        Put((RectTransform)bossBar.transform, 0.5f, 0f, isWide ? Mathf.Min(BOSS_WIDTH, room) : BOSS_WIDTH, isWide ? TOP : BELOW, BOSS_HEIGHT);
        float below = isEndless ? UNDER_OFFER : isBoss && !isWide ? BELOW + BOSS_HEIGHT + 14f : BELOW;
        radio.PlaceAt(isWide, below);
        stageBannerText.rectTransform.anchoredPosition = new Vector2(0f, isWide ? BANNER_WIDE : BANNER);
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
        if (isHudHidden) return;
        if (isWide != ScreenShape.IsWide) Arrange();

        // Glides, and catches up faster the further it is behind. The clock never runs backward, except when a window closes.
        if (progress < shownProgress) shownProgress = progress;
        shownProgress = Mathf.Lerp(shownProgress, progress, 1f - Mathf.Exp(-FOLLOWS * Time.deltaTime));
        if (road != null) road.Show(shownProgress);
        else if (Mathf.Abs(shownProgress - windowShown) > 0.0015f) SetFill(stageProgressFill, windowShown = shownProgress);
    }
    #endregion
#endif

    // Makes room for the longest text now, so the first warning of a fight does not allocate.
    private void PrepareBossBar()
    {
        bossBar.SetActive(true);
        bossNameText.text = BossController.CHANNEL_WARNING;
        bossNameText.ForceMeshUpdate();
        bossBar.SetActive(false);
    }

    /// <summary>Lights up the Scrap counter, to show where the Scrap from a Vault went.</summary>
    public void FlashScrap()
    {
#if !SWARM_SIM
        if (scrapLight != null) scrapLight.Gain(true);
#endif
    }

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

    /// <summary>How far the stage is, or in Endless the wait for the next extraction, from 0 to 1.</summary>
    public void UpdateTimerDisplay(float time, float progress) => this.progress = progress;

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
        healthText.SetText("{0}", health);
        this.health = (float)health / maxHealth;
#if !SWARM_SIM
        if (healthBar != null) healthBar.Set(this.health);
#endif
    }

    /// <summary>The next hit costs no health.</summary>
    public void UpdateShield(bool isUp)
    {
        hasShield = isUp;
#if !SWARM_SIM
        if (healthBar != null) healthBar.SetShield(isUp);
#endif
    }

    public void UpdateScrapCount(int count)
    {
#if !SWARM_SIM
        if (count > scrap && scrapLight != null) scrapLight.Gain();
#endif
        scrap = count;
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
#if !SWARM_SIM
        // Its name stands in the middle: on paint first, then on paper.
        Color ink = healthFraction > 0.5f && state != BossBarState.Vulnerable ? HudPaper.LIGHT : HudPaper.INK;
        if (bossNameText.color != ink) bossNameText.color = ink;
#endif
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
