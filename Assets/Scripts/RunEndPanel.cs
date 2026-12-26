using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The results, all on one screen. A torn piece of the road map lies in the mist the run ended in, with the title above it.
/// Below, on a steel shutter as in the campaign view: what the run paid and the ad that doubles it, the squad with whoever was
/// hurt, and the ways on. On a wide screen the shutter stands on the right. Nothing is ever locked. If going on would cost a
/// Specialist, the button says who, and takes a second tap. Built when the run ends, so the run itself pays nothing.
/// </summary>
public class RunEndPanel : MonoBehaviour
{
    private const string TITLE_PAINT = "UI/TitlePaint", COVER = "Mist/Sheet", GROUND = "Mist/Ground", TORN = "Mist/Torn", WISPS = "Mist/Wisps";
    private static readonly Color DEFEAT_DARK = new Color(0.055f, 0.022f, 0.024f);
    private static readonly Color DEFEAT_MIST = new Color(0.27f, 0.085f, 0.075f);
    private const float CLOSE_SECONDS = 0.55f; // The mist comes back before the next run.
    private const float PAPER_SIDE = 14f, PAPER_BELOW = 60f;
    private static readonly VertexGradient VICTORY_TITLE = Gradient(new Color32(255, 243, 218, 255), new Color32(242, 154, 56, 255)); // As on the main menu.
    private static readonly VertexGradient DEFEAT_TITLE = Gradient(new Color32(246, 120, 92, 255), new Color32(172, 26, 22, 255));

    private const float COUNT_SECONDS = 1.5f; // The shutter has to be up first.
    private const float FADE_IN = 0.3f, FADE_IN_DEFEAT = 0.45f;
    private const float WIDEST = 900f, SIDE = 40f;
    private const float TITLE = 140f, TITLE_TOP = 26f, METERS = 84f;
    private const float SHUTTER_TOP = 44f, SHUTTER_BOTTOM = 30f, BELOW = 300f, FOOT = 34f; // It goes on below the safe area.
    private const float PORTRAIT = 104f, NAME = 36f, STATE = 32f;
    private const float SPACING = 14f;
    private const float NEWS_LINE = 48f;
    private const float MOST_NEWS = 4f;
    private const float PAYOUT_LINE = 66f;
    private const float PAYOUT_STATS = 48f;
    private const float PAYOUT_PADDING = 16f;
    private const float PAYOUT_MARGIN = 32f;
    private const float GLOW_DELAY = 1.2f;
    private const float WARNING_HEIGHT = 92f; // Two lines.
    private const float DOUBLE_WIDTH = 236f;
    private const float DOUBLE_TAP_SECONDS = 0.35f; // A second tap this soon was not a decision.

    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private TMP_FontAsset titleFont;

    private RunResult result;
    private RosterOutcome outcome;
    private MenuFactory factory;
    private RectTransform column, root, safeArea, shutter, mapArea;
    private MapStrip strip;
    private bool isLeaving;
    private bool isWide;
    private float width;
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
        isWide = ScreenShape.IsWide;
        root = MenuFactory.FullScreen(transform, "Content");
        // The camera is still in the mist of the sector. After a defeat it is dark and red.
        BiomeLook look = RunManager.Instance.Look;
        Color mist = result.victory && look != null ? look.fogColor : DEFEAT_MIST;
        mist.a = 1f;
        root.gameObject.AddComponent<Image>().color = mist * 0.5f; // Also catches taps meant for the HUD.
        mood = root.gameObject.AddComponent<RunEndMood>();
        Rect screen = ((RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform).rect;
        width = Mathf.Min(WIDEST, isWide ? screen.width * 0.5f - 2f * SIDE : screen.width - 2f * SIDE);

        // From the back to the front: the mist it lies in, the map with its torn edge, wisps that drift over it, blood, and the
        // mist everything comes out of. Then the title and the shutter.
        Sheet(root, "Ground", GROUND, mist);
        mapArea = MenuFactory.FullScreen(root, "Map Area");
        if (BuildMap())
        {
            Sheet(mapArea, "Torn", TORN, mist);
            Sheet(root, "Wisps", WISPS, Color.Lerp(mist, Color.white, result.victory ? 0.12f : 0f));
        }
        if (!result.victory) mood.Bleed(root);
        Image cover = Sheet(root, "Mist", COVER, mist);

        safeArea = MenuFactory.FullScreen(root, "SafeArea");
        safeArea.gameObject.AddComponent<SafeAreaFitter>();
        RectTransform top = MenuFactory.FullScreen(safeArea, "Top");
        if (isWide) top.offsetMax = new Vector2(-width - 2f * SIDE, 0f);
        TextMeshProUGUI title = BuildTitle(top);
        if (result.isEndless) BuildMeters(top);

        BuildShutter();
        BuildPayout();
        BuildSquad();
        BuildCasualties();
        BuildNews();
        BuildButtons();
        mood.Emerge(cover, shutter, isWide);
        if (result.victory) mood.Celebrate(root, title.rectTransform, (RectTransform)amountCounter.transform, COUNT_SECONDS, IsCampaignFinished);
        BuildGlow();
        PanelTransition.Add(root.gameObject, Vector2.zero, 1f, result.victory ? FADE_IN : FADE_IN_DEFEAT);
    }

    private static Image Sheet(Transform parent, string name, string material, Color color)
    {
        Image sheet = MenuFactory.Plate(MenuFactory.FullScreen(parent, name), null, color);
        sheet.material = Resources.Load<Material>(material);
        return sheet;
    }

    private void BuildShutter()
    {
        shutter = MenuFactory.FullScreen(safeArea, "Shutter");
        RectTransform steel = MenuFactory.FullScreen(shutter, "Steel");
        if (isWide)
        {
            shutter.anchorMin = new Vector2(1f, 0f);
            shutter.offsetMin = new Vector2(-width - 2f * SIDE, 0f);
            steel.offsetMin = new Vector2(0f, -BELOW);
            steel.offsetMax = new Vector2(BELOW, BELOW);
        }
        else
        {
            shutter.anchorMax = new Vector2(1f, 0f);
            shutter.pivot = new Vector2(0.5f, 0f);
            steel.offsetMin = new Vector2(0f, -BELOW);
        }
        BuildingPanel.Shutter(steel);
        if (!isWide)
        {
            RectTransform edge = MenuFactory.FullScreen(shutter, "Edge");
            edge.anchorMin = new Vector2(0f, 1f);
            edge.offsetMin = new Vector2(0f, -FOOT * 0.75f);
            edge.offsetMax = new Vector2(0f, FOOT * 0.25f);
            BuildingPanel.FootBar(edge);
        }
        column = MenuFactory.FullScreen(shutter, "Column");
        column.anchorMin = new Vector2(0.5f, isWide ? 0.5f : 1f);
        column.anchorMax = column.anchorMin;
        column.pivot = new Vector2(0.5f, isWide ? 0.5f : 1f);
        column.anchoredPosition = new Vector2(0f, isWide ? 0f : -SHUTTER_TOP);
        column.sizeDelta = new Vector2(width, 0f);
        Stack(column, SPACING, TextAnchor.UpperCenter);
        var fitter = column.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
    }

    // The shutter is as high as what is on it, and the map gets the rest.
    private void Arrange()
    {
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(column);
        Rect safe = safeArea.rect;
        float low = root.InverseTransformPoint(safeArea.TransformPoint(safe.min)).y - root.rect.yMin, high = root.rect.yMax - root.InverseTransformPoint(safeArea.TransformPoint(safe.max)).y;
        float top = high + TitleRoom;
        if (isWide)
        {
            mapArea.offsetMin = new Vector2(PAPER_SIDE, PAPER_SIDE);
            mapArea.offsetMax = new Vector2(-(width + 2f * SIDE + root.rect.xMax - EdgeOf(safeArea, 1f)) + PAPER_BELOW, -top);
            return;
        }
        float height = column.rect.height + SHUTTER_TOP + SHUTTER_BOTTOM;
        shutter.offsetMax = new Vector2(0f, shutter.offsetMin.y + height);
        mapArea.offsetMin = new Vector2(PAPER_SIDE, low + height - PAPER_BELOW);
        mapArea.offsetMax = new Vector2(-PAPER_SIDE, -top);
    }

    // The paper begins below the title.
    private float TitleRoom => TITLE_TOP + TITLE + (result.isEndless ? METERS : 0f) - 6f;

    private float EdgeOf(RectTransform rect, float side) => root.InverseTransformPoint(rect.TransformPoint(new Vector3(Mathf.Lerp(rect.rect.xMin, rect.rect.xMax, side), 0f, 0f))).x;

    // Not without a save, or for a stage that is not on it.
    private bool BuildMap()
    {
        if (Data == null || (!result.isEndless && result.stageNumber == 0)) return false;
        // What has to be seen keeps clear of the torn edge and the shutter.
        const float EDGE = 76f;
        strip = MapStrip.Create(factory, mapArea, result, Data, new Vector4(EDGE, isWide ? EDGE : PAPER_BELOW + 34f, isWide ? PAPER_BELOW + 34f : EDGE, EDGE + 8f));
        return true;
    }

    // How far, and how that compares.
    private void BuildMeters(RectTransform top)
    {
        RectTransform part = MenuFactory.TopStrip(top, "Meters", TITLE_TOP + TITLE - 8f, METERS);
        TextMeshProUGUI meters = factory.Label(part, "Meters", Vector2.zero, new Vector2(width, METERS), 78f);
        meters.font = titleFont;
        int off = result.distanceMeters - result.bestBefore;
        string compared = result.bestBefore <= 0 ? "<color=#FACC15>YOUR FIRST MARK ON THE MAP</color>"
            : off > 0 ? $"<color=#FACC15>{off} M FURTHER THAN EVER</color>"
            : off == 0 ? "<color=#CBD5E1>EXACTLY YOUR BEST</color>" : $"<color=#CBD5E1>{-off} M SHORT OF YOUR BEST</color>";
        meters.text = $"{result.distanceMeters} M  <size=56%>{compared}</size>";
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

    private TextMeshProUGUI BuildTitle(RectTransform top)
    {
        RectTransform part = MenuFactory.TopStrip(top, "Title", TITLE_TOP, TITLE);
        TextMeshProUGUI title = factory.Title(part, TitleText(), 0f);
        title.rectTransform.sizeDelta = new Vector2(width, TITLE);
        title.color = Color.white;
        title.enableVertexGradient = true;
        title.colorGradient = result.victory ? VICTORY_TITLE : DEFEAT_TITLE;
        // The same weathered paint as the title of the game.
        title.fontSharedMaterial = Resources.Load<Material>(TITLE_PAINT);
        title.horizontalMapping = title.verticalMapping = TextureMappingOptions.Line;
        return title;
    }

    // What the squad earned on the road, which the ad beside it doubles, and what the stage paid on top.
    private void BuildPayout()
    {
        const int LINES = 2;
        float linesHeight = LINES * PAYOUT_LINE;
        RectTransform part = AddPart("Payout", linesHeight + (result.isEndless ? PAYOUT_STATS : 0f) + 2f * PAYOUT_PADDING);

        payoutCard = MenuFactory.FullScreen(part, "Scrap");
        Steel(payoutCard);

        namesText = PayoutLabel("Sources", PAYOUT_PADDING, linesHeight, 46f, TextAlignmentOptions.TopLeft);
        TextMeshProUGUI amounts = PayoutLabel("Amounts", PAYOUT_PADDING, linesHeight, 54f, TextAlignmentOptions.TopRight);
        amounts.fontStyle = FontStyles.Bold;
        amounts.color = MenuFactory.GOLD_COLOR;
        // Kicks toward the middle, not off the card. Moving the pivot moves the box, so it is set again.
        amounts.rectTransform.pivot = new Vector2(1f, 0.5f);
        amounts.rectTransform.offsetMin = new Vector2(PAYOUT_MARGIN, 0f);
        amounts.rectTransform.offsetMax = new Vector2(-PAYOUT_MARGIN, 0f);
        amountCounter = CountUpText.On(amounts);
        if (result.isEndless)
        {
            TextMeshProUGUI stats = PayoutLabel("Stats", PAYOUT_PADDING + linesHeight, PAYOUT_STATS, 30f, TextAlignmentOptions.Left);
            stats.color = MenuFactory.MUTED_COLOR;
            stats.text = Record("time", $"{result.seconds / 60}:{result.seconds % 60:00}", result.records.time) + "  " + Record("kills", result.kills.ToString(), result.records.kills);
        }

        doubleButton = AddButton(part, "Double Scrap", 0f, DOUBLE_WIDTH, WatchForDoubleScrap);
        var rect = (RectTransform)doubleButton.transform;
        rect.anchorMin = new Vector2(1f, 0f);
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(1f, 0.5f);
        rect.sizeDelta = new Vector2(DOUBLE_WIDTH, 0f);
        rect.anchoredPosition = Vector2.zero;
    }

    // Everyone who came back in one piece, and whoever joined on the way. The others have a row of their own below.
    private void BuildSquad()
    {
        if (Data == null) return;
        List<Survivor> people = RosterRules.GetDeployed(Data).FindAll(one => !outcome.finalChance.Contains(one) && !outcome.downed.Contains(one));
        if (outcome.rescued != null) people.Add(outcome.rescued);
        if (people.Count == 0) return;
        RectTransform part = AddPart("Squad", PORTRAIT + NAME + STATE + 24f);
        Steel(part);
        float each = width / Mathf.Max(3, people.Count);
        for (int i = 0; i < people.Count; i++)
        {
            Survivor one = people[i];
            float x = (i - (people.Count - 1) * 0.5f) * each;
            Portrait.Create(part, new Vector2(0.5f, 1f), new Vector2(x, -12f - PORTRAIT * 0.5f), PORTRAIT).Show(one);
            TextMeshProUGUI name = factory.Label(part, one.survivorName, new Vector2(x, -(PORTRAIT + 24f) * 0.5f + STATE * 0.5f + 12f), new Vector2(each - 12f, NAME), 34f);
            name.text = $"<b>{one.survivorName}</b>";
            bool isNew = one == outcome.rescued;
            TextMeshProUGUI state = factory.Label(part, one.survivorName + " State", new Vector2(x, name.rectTransform.anchoredPosition.y - (NAME + STATE) * 0.5f), new Vector2(each - 12f, STATE), 28f);
            state.fontSizeMin = 28f;
            state.color = isNew ? new Color32(74, 222, 128, 255) : MenuFactory.MUTED_COLOR;
            state.text = isNew ? "RESCUED" : one.isScarred ? "SCARRED" : "UNHURT";
        }
    }

    // The plates of the cards on every shutter.
    private static void Steel(RectTransform rect) => MenuFactory.Plate(rect, "UI/Plate", MenuFactory.PLATE_COLOR);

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
        newsText = factory.Label(news, "News", Vector2.zero, new Vector2(width, MOST_NEWS * NEWS_LINE), 36f);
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
        Steel(list);
        Stack(list, 0f, TextAnchor.UpperCenter);

        if (isWarning) AddMedevacWarning(list);

        // Says once what every button below it is for.
        RectTransform heading = MenuFactory.FullScreen(list, "Heading");
        heading.gameObject.AddComponent<LayoutElement>().preferredHeight = HEADING;
        const float BUTTONS = 2f * CasualtyRow.BUTTON_WIDTH + CasualtyRow.BUTTON_GAP;
        TextMeshProUGUI medevac = factory.Label(heading, "Medevac", new Vector2((width - BUTTONS) * 0.5f - CasualtyRow.MARGIN, -4f), new Vector2(BUTTONS, HEADING), 28f);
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
        TextMeshProUGUI warning = factory.Label(strip, "Warning", new Vector2(0f, -4f), new Vector2(width - 2f * PAYOUT_MARGIN, WARNING_HEIGHT), 34f);
        warning.color = MenuFactory.GOLD_COLOR;
        warning.fontStyle = FontStyles.Bold;
        warning.fontSizeMin = 30f;
        warning.text = TutorialConfig.Loaded.Step(TutorialBeat.FirstDowned).line;
        NoteShown(TutorialBeat.FirstDowned);
    }

    private void AddRow(Transform list, Survivor specialist)
    {
        rows.Add(CasualtyRow.Create(factory, list, specialist, () => Medevac(specialist), () => WatchForMedevac(specialist)));
    }

    private void BuildButtons()
    {
        continueButton = AddButton(AddPart("Next", ScreenShape.IsWide ? 116f : 140f), "Continue", 0f, width, Continue);
        RectTransform exits = AddPart("Exits", 110f);
        float half = (width - SPACING) * 0.5f;
        sanctuaryButton = AddButton(exits, "SANCTUARY", -(half + SPACING) * 0.5f, half, GoToSanctuary);
        menuButton = AddButton(exits, "MAIN MENU", (half + SPACING) * 0.5f, half, GoToMainMenu);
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
        Arrange();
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
        string offer = "<color=#FACC15><size=130%>2X LOOT</size></color>\n<size=70%>WATCH AD</size>";
        MenuFactory.SetButton(doubleButton, canDouble ? offer : result.isDoubled ? "2X\nCLAIMED" : "NO AD", canDouble && isIdle);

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
        return $"NEXT: STAGE {result.nextStage}" + Note(toBoss == 0 ? "BOSS STAGE" : toBoss == 1 ? "BOSS IN 1 STAGE" : $"BOSS IN {toBoss} STAGES");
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
        // An ad doubles the first line and nothing else, so the 2x stands beside it.
        string mark = result.isDoubled ? "  <color=#FACC15><b>2X</b></color>" : "";
        string second = result.isEndless ? "Extraction" : result.isReplay ? "Replay reward" : "Stage reward";
        namesText.text = $"<line-height={PAYOUT_LINE}>Loot{mark}\n{second}";
        amountCounter.RollAll($"<line-height={PAYOUT_LINE}>+{{0}}\n" + (result.victory ? "+{1}" : "<size=80%><color=#94A3B8>MISSED</color></size>"), COUNT_SECONDS,
            new float[] { result.Lootable * (result.isDoubled ? 2 : 1), result.isEndless ? result.extractionBonus : result.stageReward });
    }

    private static string Record(string name, string value, bool isRecord) => isRecord ? $"<color=#FACC15><b>Best {name} {value}</b></color>" : $"{char.ToUpperInvariant(name[0])}{name.Substring(1)} {value}";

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
        StartCoroutine(GoOn(next.Value));
    }

    // Moves in on the next stage while the mist closes over it.
    private IEnumerator GoOn(int next)
    {
        if (isLeaving) yield break;
        isLeaving = true;
        glow.IsOn = false;
        foreach (Button button in root.GetComponentsInChildren<Button>()) button.interactable = false;
        if (strip != null) strip.Approach(Mathf.Max(0, next), CLOSE_SECONDS);
        mood.Close(CLOSE_SECONDS);
        for (float left = CLOSE_SECONDS; left > 0f; left -= Mathf.Min(Time.unscaledDeltaTime, 1f / 30f)) yield return null;
        Time.timeScale = 1f;
        SceneTransitionManager.Instance.LoadHighwayScene(next);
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