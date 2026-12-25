using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The results, all on one screen: what the run paid and the ad that doubles it, who was hurt, and the ways on. Nothing
/// is ever locked. If going on would cost a Specialist, the button says who, and takes a second tap. Built when the run
/// ends, so the run itself pays nothing.
/// </summary>
public class RunEndPanel : MonoBehaviour
{
    private static readonly Color VICTORY_BACKDROP = new Color(0.03f, 0.05f, 0.09f, 0.96f);
    private static readonly Color DEFEAT_BACKDROP = new Color(0.07f, 0.035f, 0.04f, 0.95f);
    private static readonly Color CARD_COLOR = new Color32(15, 23, 42, 235);
    private static readonly Color LINE_COLOR = new Color(1f, 1f, 1f, 0.16f);
    private static readonly VertexGradient VICTORY_TITLE = Gradient(new Color32(255, 246, 214, 255), new Color32(250, 180, 20, 255));
    private static readonly VertexGradient DEFEAT_TITLE = Gradient(new Color32(240, 60, 50, 255), new Color32(150, 16, 20, 255));

    private const float ZOOM = 1.06f;
    private const float COUNT_SECONDS = 0.7f;
    private const float WIDTH = 900f;
    private const float SPACING = 14f;
    private const float OUTER_SPACE = 3f;
    private const float INNER_SPACE = 2f;
    private const float NEWS_LINE = 48f;
    private const float MOST_NEWS = 4f;
    private const float PAYOUT_LINE = 50f;
    private const float PAYOUT_TOTAL = 74f;
    private const float PAYOUT_PADDING = 18f;
    private const float PAYOUT_MARGIN = 32f;
    private const float GLOW_DELAY = 1.2f;
    private const float WARNING_HEIGHT = 58f;
    private const float DOUBLE_WIDTH = 236f;
    private const float DOUBLE_TAP_SECONDS = 0.35f; // A second tap this soon was not a decision.

    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private TMP_FontAsset titleFont;

    private RunResult result;
    private RosterOutcome outcome;
    private MenuFactory factory;
    private RectTransform column;
    private CountUpText totalCounter;
    private CountUpText amountCounter;
    private TextMeshProUGUI namesText;
    private RectTransform payoutCard;
    private RunEndMood mood;
    private ButtonGlow glow;
    private TextMeshProUGUI newsText;
    private LayoutElement newsLayout;
    private Button doubleButton;
    private Button continueButton;
    private Button sanctuaryButton;
    private Button menuButton;
    private readonly List<CasualtyRow> rows = new List<CasualtyRow>();
    private bool wasDoubleOffered;
    private float? armedTime;

    private static GameData Data => GameDataManager.Instance != null ? GameDataManager.Instance.gameData : null;

    /// <summary>Call once, when the run is over.</summary>
    public void Show(RunResult runResult)
    {
        result = runResult;
        outcome = result.roster;
        Build();
        RewardedAds.Changed += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        RewardedAds.Changed -= Refresh;
    }

    // Building
    #region
    private void Build()
    {
        factory = new MenuFactory(buttonPrefab, titleFont);
        RectTransform root = MenuFactory.FullScreen(transform, "Content");
        root.gameObject.AddComponent<Image>().color = result.victory ? VICTORY_BACKDROP : DEFEAT_BACKDROP; // Also catches taps meant for the HUD.
        mood = root.gameObject.AddComponent<RunEndMood>();
        if (!result.victory) mood.Bleed(root);

        RectTransform safeArea = MenuFactory.FullScreen(root, "SafeArea");
        safeArea.gameObject.AddComponent<SafeAreaFitter>();
        column = MenuFactory.FullScreen(safeArea, "Column");
        column.anchorMin = new Vector2(0.5f, 0f);
        column.anchorMax = new Vector2(0.5f, 1f);
        column.sizeDelta = new Vector2(WIDTH, 0f);
        Stack(column, SPACING, TextAnchor.MiddleCenter);

        // Title, content and buttons share whatever height is left.
        AddSpace(OUTER_SPACE);
        TextMeshProUGUI title = BuildTitle();
        AddSpace(INNER_SPACE);
        BuildPayout();
        BuildNews();
        BuildCasualties();
        AddSpace(INNER_SPACE);
        BuildButtons();
        AddSpace(OUTER_SPACE);
        if (result.victory) mood.Celebrate(root, title.rectTransform, (RectTransform)totalCounter.transform, COUNT_SECONDS, IsCampaignFinished);
        BuildGlow();
        PanelTransition.Add(root.gameObject, Vector2.zero, ZOOM);
    }

    // Behind the button that starts the next run. A player who can afford an upgrade and never bought one is shown
    // the way to Sanctuary instead, a few times at most.
    private void BuildGlow()
    {
        if (result.victory && Data != null && TutorialRules.MayShow(Data, TutorialBeat.FirstSpend)
            && SanctuaryRules.CanBuyAnything(Data, GameDataManager.Instance.SanctuaryConfig))
        {
            glow = ButtonGlow.Behind((RectTransform)sanctuaryButton.transform, ButtonGlow.WIDE, TutorialConfig.Loaded.Step(TutorialBeat.FirstSpend).delay);
            NoteShown(TutorialBeat.FirstSpend);
            return;
        }
        glow = ButtonGlow.Behind((RectTransform)continueButton.transform, ButtonGlow.WIDE, GLOW_DELAY, (RectTransform)continueButton.transform.parent);
    }

    private static void NoteShown(TutorialBeat beat)
    {
        TutorialRules.MarkShown(Data, beat);
        GameDataManager.Instance.SaveGame();
    }

    private static VertexGradient Gradient(Color top, Color bottom) => new VertexGradient(top, top, bottom, bottom);

    private static void Stack(RectTransform rect, float spacing, TextAnchor alignment)
    {
        var layout = rect.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.spacing = spacing;
        layout.childAlignment = alignment;
        layout.childControlWidth = layout.childControlHeight = layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
    }

    private RectTransform AddPart(string name, float height)
    {
        RectTransform part = MenuFactory.FullScreen(column, name);
        part.gameObject.AddComponent<LayoutElement>().preferredHeight = height;
        return part;
    }

    private void AddSpace(float share)
    {
        MenuFactory.FullScreen(column, "Space").gameObject.AddComponent<LayoutElement>().flexibleHeight = share;
    }

    private TextMeshProUGUI BuildTitle()
    {
        float height = result.victory ? 200f : 150f;
        RectTransform part = AddPart("Title", height);
        if (result.victory)
        {
            for (int side = -1; side <= 1; side += 2) AddLine(part, side * (height * 0.5f - 14f), 640f, 6f).color = MenuFactory.GOLD_COLOR;
        }
        TextMeshProUGUI title = factory.Title(part, TitleText(), 0f);
        title.rectTransform.sizeDelta = new Vector2(WIDTH, 150f);
        title.color = Color.white;
        title.enableVertexGradient = true;
        title.colorGradient = result.victory ? VICTORY_TITLE : DEFEAT_TITLE;
        return title;
    }

    private static Image AddLine(Transform parent, float y, float width, float height)
    {
        Image line = MenuFactory.Card(parent, new Vector2(0f, y), new Vector2(width, height));
        line.name = "Line";
        line.sprite = null;
        return line;
    }

    // One line for each source of Scrap, and the total under a rule. The ad that doubles it stands right beside it.
    private void BuildPayout()
    {
        int lines = result.isEndless ? 6 : 3;
        float height = lines * PAYOUT_LINE + PAYOUT_TOTAL + 2f * PAYOUT_PADDING;
        RectTransform part = AddPart("Payout", height);

        Image card = MenuFactory.Card(part, Vector2.zero, Vector2.zero);
        card.name = "Scrap";
        card.color = CARD_COLOR;
        payoutCard = card.rectTransform;
        payoutCard.anchorMin = Vector2.zero;
        payoutCard.anchorMax = Vector2.one;

        float top = PAYOUT_PADDING, linesHeight = lines * PAYOUT_LINE;
        namesText = PayoutLabel("Sources", top, linesHeight, 38f, TextAlignmentOptions.TopLeft);
        amountCounter = CountUpText.On(PayoutLabel("Amounts", top, linesHeight, 38f, TextAlignmentOptions.TopRight));
        AddLine(MenuFactory.TopStrip(payoutCard, "Rule", top + linesHeight, 4f), 0f, 0f, 2f).color = LINE_COLOR;
        var rule = (RectTransform)payoutCard.Find("Rule").GetChild(0);
        rule.anchorMin = new Vector2(0f, 0.5f);
        rule.anchorMax = new Vector2(1f, 0.5f);
        rule.sizeDelta = new Vector2(-2f * PAYOUT_MARGIN, 2f);

        TextMeshProUGUI totalName = PayoutLabel("Total", top + linesHeight, PAYOUT_TOTAL, 46f, TextAlignmentOptions.Left);
        totalName.text = "<b>TOTAL SCRAP</b>";
        TextMeshProUGUI total = PayoutLabel("Total Amount", top + linesHeight, PAYOUT_TOTAL, 60f, TextAlignmentOptions.Right);
        total.fontStyle = FontStyles.Bold;
        total.color = MenuFactory.GOLD_COLOR;
        // Kicks toward the middle, not off the card. Moving the pivot moves the box, so it is set again.
        total.rectTransform.pivot = new Vector2(1f, 0.5f);
        total.rectTransform.offsetMin = new Vector2(PAYOUT_MARGIN, 0f);
        total.rectTransform.offsetMax = new Vector2(-PAYOUT_MARGIN, 0f);
        totalCounter = CountUpText.On(total);

        doubleButton = AddButton(part, "Double Scrap", 0f, DOUBLE_WIDTH, WatchForDoubleScrap);
        var rect = (RectTransform)doubleButton.transform;
        rect.anchorMin = new Vector2(1f, 0f);
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(1f, 0.5f);
        rect.sizeDelta = new Vector2(DOUBLE_WIDTH, 0f);
        rect.anchoredPosition = Vector2.zero;
    }

    private TextMeshProUGUI PayoutLabel(string name, float top, float height, float fontSize, TextAlignmentOptions alignment)
    {
        RectTransform strip = MenuFactory.TopStrip(payoutCard, name, top, height);
        TextMeshProUGUI label = factory.Label(strip, name, Vector2.zero, Vector2.zero, fontSize);
        label.rectTransform.anchorMin = Vector2.zero;
        label.rectTransform.anchorMax = Vector2.one;
        label.rectTransform.offsetMin = new Vector2(PAYOUT_MARGIN, 0f);
        label.rectTransform.offsetMax = new Vector2(-PAYOUT_MARGIN, 0f);
        label.enableAutoSizing = false; // Names and amounts have to stay on the same lines.
        label.fontSize = fontSize;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.alignment = alignment;
        return label;
    }

    private void BuildNews()
    {
        RectTransform news = AddPart("News", NEWS_LINE);
        newsLayout = news.GetComponent<LayoutElement>();
        newsText = factory.Label(news, "News", Vector2.zero, new Vector2(WIDTH, MOST_NEWS * NEWS_LINE), 36f);
    }

    private bool IsCampaignFinished => result.victory && !result.isEndless && !result.isReplay && result.stageNumber > 0 && result.nextStage == 0;

    private string TitleText()
    {
        if (!result.victory) return "SQUAD OVERRUN";
        if (result.isEndless) return "EXTRACTED";
        if (IsCampaignFinished) return "CAMPAIGN COMPLETE";
        return result.stageNumber > 0 ? $"STAGE {result.stageNumber} CLEARED" : "STAGE CLEARED";
    }

    private void BuildCasualties()
    {
        int count = outcome.lostForever.Count + outcome.finalChance.Count + outcome.downed.Count;
        if (count == 0) return;

        const float HEADING = 46f, BOTTOM = 8f;
        bool canTreat = outcome.finalChance.Count + outcome.downed.Count > 0;
        bool isWarning = canTreat && Data != null && TutorialRules.MayShow(Data, TutorialBeat.FirstDowned);
        RectTransform list = AddPart("Casualties", (isWarning ? WARNING_HEIGHT : 0f) + HEADING + count * CasualtyRow.HEIGHT + BOTTOM);
        var card = list.gameObject.AddComponent<Image>();
        card.sprite = MenuFactory.Rounded;
        card.type = Image.Type.Sliced;
        card.color = CARD_COLOR;
        card.raycastTarget = false;
        Stack(list, 0f, TextAnchor.UpperCenter);

        if (isWarning) AddMedevacWarning(list);

        // Says once what every button below it is for.
        RectTransform heading = MenuFactory.FullScreen(list, "Heading");
        heading.gameObject.AddComponent<LayoutElement>().preferredHeight = HEADING;
        const float BUTTONS = 2f * CasualtyRow.BUTTON_WIDTH + CasualtyRow.BUTTON_GAP;
        TextMeshProUGUI medevac = factory.Label(heading, "Medevac", new Vector2((WIDTH - BUTTONS) * 0.5f - CasualtyRow.MARGIN, -4f), new Vector2(BUTTONS, HEADING), 28f);
        medevac.color = MenuFactory.MUTED_COLOR;
        medevac.fontStyle = FontStyles.Bold;
        medevac.text = canTreat ? "MEDEVAC" : "";

        // What can still be decided comes first.
        foreach (Survivor specialist in outcome.finalChance) AddRow(list, specialist);
        foreach (Survivor specialist in outcome.downed) AddRow(list, specialist);
        foreach (Survivor specialist in outcome.lostForever) AddRow(list, specialist);
    }

    // Right above the buttons it is about, before the first one can be tapped.
    private void AddMedevacWarning(Transform list)
    {
        RectTransform strip = MenuFactory.FullScreen(list, "Warning");
        strip.gameObject.AddComponent<LayoutElement>().preferredHeight = WARNING_HEIGHT;
        TextMeshProUGUI warning = factory.Label(strip, "Warning", new Vector2(0f, -4f), new Vector2(WIDTH - 2f * PAYOUT_MARGIN, WARNING_HEIGHT), 34f);
        warning.color = MenuFactory.GOLD_COLOR;
        warning.fontStyle = FontStyles.Bold;
        warning.text = TutorialConfig.Loaded.Step(TutorialBeat.FirstDowned).line;
        NoteShown(TutorialBeat.FirstDowned);
    }

    private void AddRow(Transform list, Survivor specialist)
    {
        rows.Add(CasualtyRow.Create(factory, list, specialist, () => Medevac(specialist), () => WatchForMedevac(specialist)));
    }

    private void BuildButtons()
    {
        continueButton = AddButton(AddPart("Next", 140f), "Continue", 0f, WIDTH, Continue);
        RectTransform exits = AddPart("Exits", 110f);
        const float HALF = (WIDTH - SPACING) * 0.5f;
        sanctuaryButton = AddButton(exits, "SANCTUARY", -(HALF + SPACING) * 0.5f, HALF, GoToSanctuary);
        menuButton = AddButton(exits, "MAIN MENU", (HALF + SPACING) * 0.5f, HALF, GoToMainMenu);
    }

    private Button AddButton(RectTransform part, string name, float x, float width, UnityEngine.Events.UnityAction onClick)
    {
        return factory.Button(part, name, new Vector2(x, 0f), new Vector2(width, part.GetComponent<LayoutElement>().preferredHeight), onClick);
    }
    #endregion

    // Showing
    #region
    // Runs again after anything that changes the payout, what can be paid for, or who is saved, at risk and lost.
    private void Refresh()
    {
        armedTime = null; // The warning may no longer be true.
        ShowReport();
        ShowNews();
        foreach (CasualtyRow row in rows) row.Show(StateOf(row.Specialist), Data);
        ShowButtons();
    }

    private CasualtyState StateOf(Survivor specialist)
    {
        if (outcome.saved.Contains(specialist)) return CasualtyState.Saved;
        if (outcome.lostForever.Contains(specialist)) return CasualtyState.Lost;
        return outcome.finalChance.Contains(specialist) ? CasualtyState.FinalChance : CasualtyState.Downed;
    }

    private void ShowButtons()
    {
        // Nobody leaves while an ad is open.
        bool isIdle = !RewardedAds.IsBusy;
        bool canDouble = Data != null && RewardedAds.IsReady(AdPlacement.DoubleScrap) && RunRules.CanDoubleScrap(result);
        wasDoubleOffered |= canDouble;
        // Once offered it keeps its place, so nothing jumps.
        doubleButton.gameObject.SetActive(wasDoubleOffered);
        payoutCard.offsetMin = Vector2.zero;
        payoutCard.offsetMax = new Vector2(wasDoubleOffered ? -DOUBLE_WIDTH - SPACING : 0f, 0f);
        string offer = $"<color=#FACC15><size=130%>2x LOOT</size>\n+{result.Lootable}</color>\n<size=70%>WATCH AD</size>";
        MenuFactory.SetButton(doubleButton, canDouble ? offer : result.isDoubled ? "2x\nCLAIMED" : "NO AD", canDouble && isIdle);

        MenuFactory.SetMainButton(continueButton, ContinueLabel(), isIdle);
        glow.IsOn = isIdle;
        MenuFactory.SetButton(sanctuaryButton, "SANCTUARY" + SanctuaryNote(), isIdle);
        MenuFactory.SetButton(menuButton, "MAIN MENU", isIdle);
    }

    // The run the first button starts, or null if it leads back to the campaign view instead.
    private int? NextRun()
    {
        if (Data == null) return null;
        if (result.isEndless) return SceneTransitionManager.ENDLESS;
        if (result.nextStage > 0) return result.nextStage;
        return !result.victory && result.stageNumber > 0 ? result.stageNumber : (int?)null;
    }

    private string ContinueLabel()
    {
        if (!NextRun().HasValue) return "CONTINUE";
        if (result.isEndless) return (result.victory ? "PLAY AGAIN" : "RETRY") + Note($"BEAT YOUR BEST: {Data.bestEndlessDistanceMeters} M");
        if (!result.victory) return $"RETRY STAGE {result.stageNumber}";
        int toBoss = CampaignRules.StagesToBoss(result.nextStage);
        return "NEXT STAGE" + Note(toBoss == 0 ? "BOSS STAGE" : toBoss == 1 ? "BOSS IN 1 STAGE" : $"BOSS IN {toBoss} STAGES");
    }

    // What is left to spend there, or on a Medevac here, and whether it buys something.
    private string SanctuaryNote()
    {
        if (Data == null) return "";
        bool canBuy = SanctuaryRules.CanBuyAnything(Data, GameDataManager.Instance.SanctuaryConfig);
        return Note($"{MenuFactory.SCRAP} <color=#FACC15>{Data.totalScrap}</color>" + (canBuy ? "  <color=#4ADE80>UPGRADE READY</color>" : ""));
    }

    private static string Note(string text) => $"\n<size=62%>{text}</size>";

    // The names stand still. The amounts are numbered formats, so they count up without building a new text each frame.
    private void ShowReport()
    {
        // An ad doubles these two and nothing else, so the 2x stands beside them.
        int loot = result.isDoubled ? 2 : 1;
        int collected = result.collectedScrap * loot, forKills = result.killScrap * loot;
        string mark = result.isDoubled ? "  <color=#FACC15><b>2x</b></color>" : "";
        var names = new StringBuilder($"<line-height={PAYOUT_LINE}>");
        if (result.isEndless)
        {
            names.AppendLine(Record("Distance", result.records.distance)).AppendLine(Record("Time", result.records.time)).AppendLine(Record("Kills", result.records.kills));
        }
        names.AppendLine("Scrap collected" + mark).AppendLine("Kill bonus" + mark);
        names.Append(result.isEndless ? "Extraction bonus" : result.isReplay ? "Replay reward" : "Stage reward");
        namesText.text = names.ToString();

        string bonus = result.victory ? "+{2}" : "<color=#94A3B8>MISSED</color>";
        string run = result.isEndless ? "{3} m\n{4:00}:{5:00}\n{6}\n" : "";
        amountCounter.RollAll($"<line-height={PAYOUT_LINE}>" + run + "+{0}\n+{1}\n" + bonus, COUNT_SECONDS,
            new float[] { collected, forKills, result.isEndless ? result.extractionBonus : result.stageReward, result.distanceMeters, result.seconds / 60, result.seconds % 60, result.kills });
        totalCounter.RollAll("+{0}", COUNT_SECONDS, new float[] { result.Total });
    }

    private static string Record(string name, bool isRecord) => isRecord ? $"<color=#FACC15><b>{name}  <size=70%>NEW BEST</size></b></color>" : name;

    // One short line each, and no space at all without any.
    private void ShowNews()
    {
        var news = new StringBuilder();
        int lines = 0;
        void Add(string line)
        {
            news.AppendLine(line);
            lines++;
        }
        if (result.unlockedNextStage && result.nextStage > 0) Add($"<color=#FACC15><b>STAGE {result.nextStage} UNLOCKED</b></color>");
        if (result.unlockedNextStage && result.stageNumber == CampaignRules.ENDLESS_STAGE) Add("<color=#C4B5FD><b>ENDLESS UNLOCKED</b></color>");
        if (IsCampaignFinished) Add("<color=#FACC15>The road is clear. More sectors to come.</color>");
        if (result.unlockedTier > 0) Add($"<color=#67E8F9><b>SANCTUARY RANK {result.unlockedTier} UNLOCKED</b></color>");
        if (outcome.rescued != null) Add($"<color=#4ADE80>Rescued {Describe(outcome.rescued)}. Ready after 1 run</color>");
        if (!result.victory && Data != null && RosterRules.IsSquadSpared(Data)) Add("<color=#4ADE80>Your squad made it back.</color>");
        if (outcome.rescueLost != null) Add($"<color=#A1A1AA>{outcome.rescueLost.survivorName} did not make it out</color>");
        newsText.text = news.ToString().TrimEnd();
        newsLayout.gameObject.SetActive(lines > 0);
        newsLayout.preferredHeight = lines * NEWS_LINE;
    }

    private static string Describe(Survivor specialist) => $"{specialist.survivorName}, T{specialist.tier} {specialist.archetypeName}";
    #endregion

    // Saving
    #region
    private void Medevac(Survivor specialist)
    {
        if (!RosterRules.Medevac(Data, specialist)) return;
        AudioManager.Play(SoundId.UpgradeChime);
        MarkSaved(specialist);
        GameDataManager.Instance.SaveGame();
        Refresh();
    }

    // Both rewards can arrive after this screen is gone. The save is always updated; the screen only if it is still here.
    private void WatchForMedevac(Survivor specialist)
    {
        RewardedAds.Show(AdPlacement.EmergencyMedevac, () =>
        {
            if (!GameDataManager.Instance.GrantFreeMedevac(specialist)) return;
            MarkSaved(specialist);
            if (this != null) Refresh();
        });
    }

    private void WatchForDoubleScrap()
    {
        RewardedAds.Show(AdPlacement.DoubleScrap, () =>
        {
            GameDataManager.Instance.GrantDoubleScrap(ref result);
            if (this != null) Refresh();
        });
    }

    private void MarkSaved(Survivor specialist)
    {
        outcome.finalChance.Remove(specialist);
        outcome.downed.Remove(specialist);
        outcome.saved.Add(specialist);
    }
    #endregion

    // Leaving
    #region
    // Only going straight into the next run costs anyone, so only that asks twice.
    private void Continue()
    {
        int? next = NextRun();
        if (!next.HasValue)
        {
            Time.timeScale = 1f;
            SceneTransitionManager.Instance.LoadMainMenu();
            return;
        }

        List<Survivor> untreated = Data.specialistRoster.FindAll(specialist => specialist.isFinalChance);
        List<Survivor> dismissed = RosterRules.NewestOverCap(Data, outcome.rescued);
        if (untreated.Count + dismissed.Count > 0)
        {
            if (!armedTime.HasValue)
            {
                armedTime = Time.unscaledTime;
                glow.IsOn = false;
                MenuFactory.SetMainButton(continueButton, "<color=#F87171>TAP AGAIN: " + Cost(untreated, dismissed) + "</color>", true, ButtonLook.Alert);
                return;
            }
            if (Time.unscaledTime - armedTime.Value < DOUBLE_TAP_SECONDS) return;

            RosterRules.LoseUntreated(Data);
            foreach (Survivor specialist in dismissed) RosterRules.Dismiss(Data, specialist);
            GameDataManager.Instance.SaveGame();
        }
        Time.timeScale = 1f;
        SceneTransitionManager.Instance.LoadHighwayScene(next.Value);
    }

    private static string Cost(List<Survivor> untreated, List<Survivor> dismissed)
    {
        string lose = untreated.Count > 0 ? "LOSE " + Who(untreated) : "";
        string dismiss = dismissed.Count > 0 ? "DISMISS " + Who(dismissed) + " (NEWEST)" : "";
        return lose + (lose != "" && dismiss != "" ? ", " : "") + dismiss;
    }

    private static string Who(List<Survivor> specialists)
    {
        return specialists.Count == 1 ? specialists[0].survivorName.ToUpperInvariant() : $"{specialists.Count} SPECIALISTS";
    }

    // The Hospital can still save anyone on their final chance, so leaving for a menu costs nobody.
    private void GoToSanctuary()
    {
        Time.timeScale = 1f;
        SceneTransitionManager.Instance.LoadCampScene();
    }

    private void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneTransitionManager.Instance.LastMenuView = MenuView.Home;
        SceneTransitionManager.Instance.LoadMainMenu();
    }
    #endregion
}