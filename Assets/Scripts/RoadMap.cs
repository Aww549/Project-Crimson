using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// The campaign as the hero's own paper map. It scrolls along the road from home to the last stage. Cleared stops are crossed
/// off, bosses are circled in red, and what lies ahead is still faint. The vehicle stands at the next stage, and drives on when
/// one was cleared since the player last looked. MapArt draws the sheet.
/// </summary>
public class RoadMap : MonoBehaviour
{
    private const string FOLDER = "UI/Map/";
    private const float STOP = 104f, BOSS = 148f, TOUCH = 26f; // A finger may miss a stop by this much.
    private const float CENTER = 0.46f; // Where on the screen the chosen stage lands.
    private const float DRIVE_SECONDS = 1.6f, DRIVE_AFTER = 0.45f;
    private const float PULSES = 0.9f, FAINT = 0.55f;
    private static readonly Color INK = new Color32(58, 41, 30, 255), PENCIL = new Color32(184, 46, 30, 225), PAPER = new Color32(204, 181, 140, 255);
    private static readonly Color NEXT = new Color32(255, 196, 72, 255), CLEARED = new Color32(222, 206, 172, 255), OPEN = new Color32(247, 238, 214, 255);
    private static readonly Vector2 BESIDE = new Vector2(92f, 58f); // The vehicle, from its stop.

    private struct Place
    {
        public Image ring, cross;
        public TextMeshProUGUI number;
    }

    // Kept while the game runs, so the vehicle knows where it stood before the run.
    private static int? stoodAt;

    private ScrollRect scroll;
    private RectTransform area, screen, sheet, veil, vehicle;
    private Image[] pictures;
    private Image glow, piece, loop, way;
    private Image[] notes;
    private Button endless;
    private MapLine line;
    private MapCircle circle, before; // Where the player is, and where they came from.
    private Place[] places;
    private int next = 1, chosen = 1, first = 1, last = MapRoute.STAGES;
    private bool isPart;
    private Vector2 shapedFor;
    private float along, driven = -1f; // Not driving while it is below 0.
    private float from;

    /// <summary>Fills its parent. Says which stage was tapped, and when Endless was.</summary>
    public static RoadMap Create(MenuFactory factory, RectTransform parent, Action<int> onStage, Action onEndless)
    {
        RectTransform area = MenuFactory.FullScreen(parent, "Map");
        var map = area.gameObject.AddComponent<RoadMap>();
        map.area = area;
        map.Build(factory, onStage, onEndless);
        return map;
    }

    /// <summary>Only the part around one stage, to look at and not to touch. MapStrip moves it.</summary>
    public static RoadMap CreatePart(MenuFactory factory, RectTransform window, int stage)
    {
        RectTransform area = MenuFactory.FullScreen(window, "Map");
        var map = area.gameObject.AddComponent<RoadMap>();
        map.area = area;
        map.isPart = true;
        map.first = Mathf.Max(1, stage - 6);
        map.last = Mathf.Min(MapRoute.STAGES, stage + 6);
        map.Build(factory, null, null);
        return map;
    }

    // Building
    #region
    private void Build(MenuFactory factory, Action<int> onStage, Action onEndless)
    {
        gameObject.AddComponent<RectMask2D>();
        MenuFactory.Plate(area, null, isPart ? PAPER * 0.8f : PAPER * 0.55f).raycastTarget = !isPart; // Drags may start anywhere.
        sheet = MenuFactory.FullScreen(area, "Sheet");
        sheet.anchorMin = sheet.anchorMax = sheet.pivot = new Vector2(0.5f, 0f);
        sheet.sizeDelta = new Vector2(MapRoute.WIDTH, MapRoute.HEIGHT);

        pictures = new Image[MapRoute.CUTS.Length - 1];
        for (int i = 0; i < pictures.Length; i++)
        {
            RectTransform part = At(sheet, "Part " + i, new Vector2(MapRoute.WIDTH * 0.5f, (MapRoute.CUTS[i] + MapRoute.CUTS[i + 1]) * 0.5f), new Vector2(MapRoute.WIDTH, MapRoute.CUTS[i + 1] - MapRoute.CUTS[i]));
            pictures[i] = MenuFactory.Plate(part, null, Color.white);
        }

        line = MenuFactory.FullScreen(sheet, "Way").gameObject.AddComponent<MapLine>();
        line.rectTransform.pivot = Vector2.zero;
        line.color = PENCIL;
        line.raycastTarget = false;

        // The paper is not opened that far yet.
        veil = MenuFactory.FullScreen(sheet, "Ahead");
        veil.anchorMin = Vector2.zero;
        veil.anchorMax = new Vector2(1f, 0f);
        MenuFactory.Plate(veil, FOLDER + "Veil", new Color(PAPER.r, PAPER.g, PAPER.b, FAINT));

        // The way there is only drawn once it is open.
        (Vector2 at, Vector2 size) = EndlessWay;
        way = MenuFactory.Plate(At(sheet, "Endless Way", at, size), null, Color.white);
        loop = MenuFactory.Plate(At(sheet, "Endless", EndlessAt, ENDLESS_SIZE), null, Color.white);
        loop.raycastTarget = !isPart;
        if (!isPart) endless = Tappable(loop.rectTransform, () => onEndless());

        // What the squad wrote beside the road.
        CampaignRemarks.Remark[] remarks = CampaignRemarks.Loaded != null ? CampaignRemarks.Loaded.remarks : new CampaignRemarks.Remark[0];
        notes = new Image[remarks.Length];
        for (int i = 0; i < notes.Length; i++)
        {
            if (remarks[i].note != null) notes[i] = MenuFactory.Plate(At(sheet, "Remark " + remarks[i].stage, remarks[i].at, remarks[i].note.rect.size / NOTE_PIXELS), null, Color.white);
        }

        glow = MenuFactory.Plate(At(sheet, "Glow", Vector2.zero, Vector2.one * 260f), "UI/ButtonGlowRound", new Color(1f, 0.55f, 0.12f, 0f));
        places = new Place[MapRoute.STAGES + 1];
        for (int i = first; i <= last; i++)
        {
            int number = i;
            bool isBoss = CampaignRules.IsBossStage(number);
            // The number stands over the cross, so a cleared stage can still be found.
            RectTransform stop = At(sheet, "Stage " + number, MapRoute.Stop(number), Vector2.one * (isBoss ? BOSS : STOP));
            Image ring = MenuFactory.Plate(stop, FOLDER + (isBoss ? "Boss" : "Stop"), Color.white);
            if (!isPart)
            {
                ring.raycastTarget = true;
                ring.raycastPadding = -TOUCH * Vector4.one;
                Tappable(stop, () => onStage(number));
            }
            Image cross = MenuFactory.Plate(MenuFactory.FullScreen(stop, "Cross"), FOLDER + "Cross", new Color(1f, 1f, 1f, 0.8f));
            TextMeshProUGUI label = factory.Label(stop, "Number", Vector2.zero, new Vector2(80f, 60f), isBoss ? 60f : 50f);
            label.font = factory.TitleFont;
            label.text = number.ToString();
            places[i] = new Place { ring = ring, number = label, cross = cross };
        }

        before = MapCircle.Create(At(sheet, "Before", Vector2.zero, Vector2.zero));
        circle = MapCircle.Create(At(sheet, "Circle", Vector2.zero, Vector2.zero));
        vehicle = At(sheet, "Vehicle", Vector2.zero, Vector2.one * 176f);
        piece = MenuFactory.Plate(vehicle, null, Color.white);
        if (isPart) return;

        scroll = gameObject.AddComponent<ScrollRect>();
        scroll.viewport = area;
        scroll.content = sheet;
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 60f;
        scroll.decelerationRate = 0.05f;
    }

    /// <summary>Drawn beside the road where it opens, after the first boss.</summary>
    public static Vector2 EndlessAt
    {
        get
        {
            Vector2 road = MapRoute.Point(CampaignRules.ENDLESS_STAGE + 0.5f);
            return new Vector2(road.x < MapRoute.WIDTH * 0.5f ? 850f : 230f, road.y);
        }
    }

    /// <summary>The size of the loop with its name, and how many pixels a unit has on everything written by hand.</summary>
    public static readonly Vector2 ENDLESS_SIZE = new Vector2(300f, 200f);
    public const float NOTE_PIXELS = 1.25f;

    /// <summary>The middle and the size of the drawing that leads from the road to the loop.</summary>
    public static (Vector2 at, Vector2 size) EndlessWay
    {
        get
        {
            Vector2 road = MapRoute.Point(CampaignRules.ENDLESS_STAGE + 0.5f), loop = EndlessAt;
            return (new Vector2((road.x + loop.x) * 0.5f, loop.y + 40f), new Vector2(Mathf.Abs(road.x - loop.x), 240f));
        }
    }

    private static RectTransform At(Transform parent, string name, Vector2 at, Vector2 size)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = Vector2.zero;
        rect.anchoredPosition = at;
        rect.sizeDelta = size;
        return rect;
    }

    private static Button Tappable(RectTransform rect, Action tapped)
    {
        var button = rect.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(() =>
        {
            AudioManager.Play(SoundId.UIClick);
            HapticsManager.Play(HapticCue.Tap);
            tapped();
        });
        return button;
    }
    #endregion

    /// <summary>Everything as the save says. Opens at the chosen stage if it was not open before.</summary>
    public void Show(GameData data, int stage, bool isOpening)
    {
        // Only once somebody looks at it, so the menu itself starts as fast as before.
        Load(0f, MapRoute.HEIGHT);
        Draw(data, stage);
        if (!isOpening) return;

        int before = Mathf.Min(stoodAt ?? next, next);
        stoodAt = next;
        from = before;
        driven = before < next ? 0f : -1f;
        Drive(before);
        screen = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;
        Canvas.ForceUpdateCanvases();
        Fit();
        LookAt(before < next ? before : chosen);
    }

    /// <summary>Reads the part around a stage before it is needed, so nothing stutters when the results come up.</summary>
    public static void Prepare(int stage)
    {
        float y = MapRoute.Stop(stage).y;
        ahead.Clear();
        for (int i = 0; i + 1 < MapRoute.CUTS.Length; i++)
        {
            if (MapRoute.CUTS[i] < y + 900f && MapRoute.CUTS[i + 1] > y - 700f) ahead.Add(Resources.LoadAsync<Sprite>($"{FOLDER}Sheet_{i + 1}"));
        }
    }

    // Keeps them loaded until somebody shows them.
    private static readonly List<ResourceRequest> ahead = new List<ResourceRequest>();

    // The sheets that reach into this part of the map.
    private void Load(float low, float high)
    {
        for (int i = 0; i < pictures.Length; i++)
        {
            bool isSeen = MapRoute.CUTS[i] < high && MapRoute.CUTS[i + 1] > low;
            if (isSeen && pictures[i].sprite == null) pictures[i].sprite = Resources.Load<Sprite>($"{FOLDER}Sheet_{i + 1}");
        }
    }

    private void Draw(GameData data, int stage)
    {
        if (loop.sprite == null)
        {
            loop.sprite = Resources.Load<Sprite>(FOLDER + "EndlessLoop");
            way.sprite = Resources.Load<Sprite>(FOLDER + "EndlessWay");
            for (int i = 0; i < notes.Length; i++) if (notes[i] != null) notes[i].sprite = CampaignRemarks.Loaded.remarks[i].note;
        }
        bool isEndlessOpen = CampaignRules.IsEndlessUnlocked(data);
        way.gameObject.SetActive(isEndlessOpen);
        loop.color = new Color(1f, 1f, 1f, isEndlessOpen ? 1f : 0.4f);
        for (int i = 0; i < notes.Length; i++) if (notes[i] != null) notes[i].gameObject.SetActive(CampaignRules.IsCleared(data, CampaignRemarks.Loaded.remarks[i].stage));

        next = Mathf.Clamp(data.currentStage, 1, MapRoute.STAGES);
        chosen = stage;
        for (int i = first; i <= last; i++)
        {
            bool isCleared = CampaignRules.IsCleared(data, i), isUnlocked = CampaignRules.IsUnlocked(data, i), isNext = i == data.currentStage;
            Color fill = isNext ? NEXT : isCleared ? CLEARED : OPEN;
            fill.a = isUnlocked ? 1f : FAINT + 0.15f;
            places[i].ring.color = fill;
            places[i].cross.gameObject.SetActive(isCleared);
            places[i].number.color = new Color(INK.r, INK.g, INK.b, isCleared ? 0.92f : isUnlocked ? 1f : FAINT);
        }
        veil.gameObject.SetActive(data.currentStage < MapRoute.STAGES);
        float start = MapRoute.Stop(next).y + 110f;
        veil.offsetMin = new Vector2(0f, start);
        veil.offsetMax = new Vector2(0f, MapRoute.HEIGHT);
        if (endless != null) endless.interactable = isEndlessOpen;

        if (!isPart && circle.Stage != chosen) Circle(chosen);
        glow.gameObject.SetActive(data.currentStage <= MapRoute.STAGES);
        glow.rectTransform.anchoredPosition = MapRoute.Stop(next);

        string name = null;
#if !SWARM_SIM
        name = Convoy.NameOf(next);
#endif
        piece.sprite = Resources.Load<Sprite>(FOLDER + (name != null ? "Vehicle_" + name : "Pin"));
    }

    // A part of it
    #region
    /// <summary>As the save says. A stage that was only just cleared still looks as it did before.</summary>
    public void ShowPart(GameData data, int stage, bool isNewClear, bool isDefeat)
    {
        Draw(data, stage);
        stoodAt = next; // Already seen here, so the map itself does not show it again.
        if (isDefeat || !isNewClear)
        {
            // A replay is told where it was played.
            Drive(isDefeat && stage == next ? stage : next);
            return;
        }
        Cross(stage, 0f);
        Write(stage, 0f);
        if (stage < MapRoute.STAGES) DriveOn(stage, 0f);
        else Drive(stage);
    }

    /// <summary>Somebody circles this stage: that is where the player is. The one before steps back.</summary>
    public void Circle(int stage)
    {
        if (circle.Stage > 0 && isPart)
        {
            before.Draw(circle.Stage, MapRoute.Stop(circle.Stage), CircleSize(circle.Stage), false);
            before.StepBack();
        }
        circle.Draw(stage, MapRoute.Stop(stage), CircleSize(stage), true);
    }

    /// <summary>The stage that is circled, or 0.</summary>
    public int Circled => circle.Stage;

    private static float CircleSize(int stage) => (CampaignRules.IsBossStage(stage) ? BOSS : STOP) * 1.62f;

    /// <summary>Draws the cross over a stage, from 0 to 1.</summary>
    public void Cross(int stage, float share)
    {
        Reveal(places[stage].cross, share);
        if (share >= 1f) places[stage].ring.color = CLEARED;
    }

    /// <summary>Writes the remark beside a stage, from 0 to 1.</summary>
    public void Write(int stage, float share)
    {
        for (int i = 0; i < notes.Length; i++) if (notes[i] != null && CampaignRemarks.Loaded.remarks[i].stage == stage) Reveal(notes[i], share);
    }

    /// <summary>Drives from a stage to the next one, from 0 to 1. That one lights up on arrival.</summary>
    public void DriveOn(int stage, float share)
    {
        Drive(stage + Mathf.SmoothStep(0f, 1f, share));
        bool isThere = share >= 1f;
        places[stage + 1].ring.color = isThere ? NEXT : OPEN;
        glow.gameObject.SetActive(isThere);
        glow.rectTransform.anchoredPosition = MapRoute.Stop(stage + 1);
    }

    /// <summary>
    /// Moves this part of the sheet into what is clear of the window, as large as it fits. Clear is measured from the left, lower,
    /// right and upper side. No edge of the paper ever shows.
    /// </summary>
    public void Frame(Rect part, float closest, Vector4 clear)
    {
        Vector2 window = area.rect.size, free = window - new Vector2(clear.x + clear.z, clear.y + clear.w), middle = new Vector2(clear.x, clear.y) + free * 0.5f;
        float least = window.x / MapRoute.WIDTH, scale = Mathf.Clamp(Mathf.Min(free.x / part.width, free.y / part.height), least, Mathf.Max(least, closest));
        sheet.localScale = Vector3.one * scale;
        float aside = Mathf.Max(0f, (MapRoute.WIDTH * scale - window.x) * 0.5f), hidden = Mathf.Max(0f, MapRoute.HEIGHT * scale - window.y);
        float low = Mathf.Clamp(part.center.y * scale - middle.y, 0f, hidden);
        sheet.anchoredPosition = new Vector2(Mathf.Clamp((MapRoute.WIDTH * 0.5f - part.center.x) * scale + middle.x - window.x * 0.5f, -aside, aside), -low);
        Load(low / scale, (low + window.y) / scale);
    }

    // As a pencil goes, from left to right.
    private static void Reveal(Image drawing, float share)
    {
        drawing.gameObject.SetActive(share > 0f);
        drawing.type = share < 1f ? Image.Type.Filled : Image.Type.Simple;
        drawing.fillMethod = Image.FillMethod.Horizontal;
        drawing.fillAmount = share;
    }
    #endregion

    private void Drive(float newAlong)
    {
        along = newAlong;
        line.End = along;
        vehicle.anchoredPosition = MapRoute.Point(along) + BESIDE;
    }

    void LateUpdate()
    {
        if (screen != null && screen.rect.size != shapedFor)
        {
            Fit();
            LookAt(chosen);
        }
        float beat = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * PULSES * 2f * Mathf.PI);
        glow.color = new Color(1f, 0.55f, 0.12f, Mathf.Lerp(0.35f, 0.85f, beat));
        if (driven < 0f) return;

        driven += Mathf.Min(Time.unscaledDeltaTime, 1f / 30f);
        float share = Mathf.SmoothStep(0f, 1f, (driven - DRIVE_AFTER) / DRIVE_SECONDS);
        Drive(Mathf.Lerp(from, next, share));
        // The camera goes along, unless somebody is already looking elsewhere.
        if (!Finger.IsDragging) LookAt(along);
        if (driven >= DRIVE_AFTER + DRIVE_SECONDS) driven = -1f;
    }

    // The paper goes on to the edges of the screen, past the safe area. The sheet is as wide as that.
    private void Fit()
    {
        shapedFor = screen.rect.size;
        var place = (RectTransform)area.parent;
        Vector2 corner = place.InverseTransformPoint(screen.TransformPoint(screen.rect.max)), low = place.InverseTransformPoint(screen.TransformPoint(screen.rect.min));
        area.offsetMax = corner - place.rect.max;
        area.offsetMin = new Vector2(0f, ScreenShape.IsWide ? low.y - place.rect.yMin : 0f);
        sheet.localScale = Vector3.one * (area.rect.width / MapRoute.WIDTH);
    }

    private void LookAt(float stage)
    {
        float scale = sheet.localScale.y, hidden = MapRoute.HEIGHT * scale - area.rect.height;
        sheet.anchoredPosition = new Vector2(0f, -Mathf.Clamp(MapRoute.Point(stage).y * scale - area.rect.height * CENTER, 0f, Mathf.Max(0f, hidden)));
        scroll.velocity = Vector2.zero;
    }

    private MapDrag Finger => drag != null ? drag : drag = gameObject.AddComponent<MapDrag>();
    private MapDrag drag;

    /// <summary>Knows whether a finger moves the map.</summary>
    private class MapDrag : MonoBehaviour, IBeginDragHandler, IEndDragHandler
    {
        public bool IsDragging { get; private set; }

        public void OnBeginDrag(PointerEventData eventData) => IsDragging = true;

        public void OnEndDrag(PointerEventData eventData) => IsDragging = false;

        void OnDisable() => IsDragging = false;
    }
}
