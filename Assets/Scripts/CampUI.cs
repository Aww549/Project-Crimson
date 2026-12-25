using TMPro;
using UnityEngine;

/// <summary>
/// The Sanctuary hub. The camp itself is the menu: every building is its own button, with its name painted on a sign in the
/// scene. This adds only what the scene cannot show: a marker over a building that needs the player, what the crew says, and
/// the way back. A tap
/// opens the building in the SanctuaryOverlay scene on top. Runs start from the main menu, not from here.
/// </summary>
public class CampUI : MonoBehaviour
{
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private TMP_FontAsset titleFont;

    private const float SMALLEST_TOUCH = 200f;
    private const float MARKER_HEIGHT = 54f, MARGIN = 14f; // Between a marker and the edge of the screen.
    private const float FADE_SPEED = 4f, TAPS_BELOW = 0.5f;
    private const float PULSES_PER_SECOND = 1.1f, FAINTEST = 0.45f;

    // A building on the screen: the invisible area over it, and its marker.
    private struct Spot
    {
        public CampView.Building place;
        public RectTransform touch, holder;
        public StatusBadge marker;
        public CanvasGroup fade;
    }

    private CampView camp;
    private Camera view;
    private RectTransform places;
    private CanvasGroup hub; // All of this. Steps aside while the camera is inside a building.
    private Spot[] spots;
    private CanvasGroup pulsing; // The marker of a final chance, or null.
    private Vector2 arrangedFor;
    private Rect arrangedSafeArea;

    void Start()
    {
        if (GameDataManager.Instance == null) return;

        GameData data = GameDataManager.Instance.gameData;
        view = Camera.main;
        int rank = TestLooks.Rank(SanctuaryRules.Tier(data, GameDataManager.Instance.SanctuaryConfig));
        camp = CampView.Create(rank);
        camp.Apply(view);
        Build(new MenuFactory(buttonPrefab, titleFont));
        CampTalk.Create(transform, camp, view, rank); // Over all of it, because it goes on while the fire is open.
        // The buildings change the save while this screen stays open underneath.
        GameDataManager.Instance.Saved += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        if (GameDataManager.Instance != null) GameDataManager.Instance.Saved -= Refresh;
    }

    // After the canvas and the safe area had their turn.
    void LateUpdate()
    {
        if (spots == null) return;
        // Taps already count while the camera is on its way back.
        hub.alpha = 1f - FADE_SPEED * camp.Closeness;
        hub.blocksRaycasts = camp.Closeness < TAPS_BELOW;
        if (!camp.IsHome) return;
        if (pulsing != null) pulsing.alpha = Mathf.Lerp(FAINTEST, 1f, 0.5f + 0.5f * Mathf.Cos(Time.unscaledTime * PULSES_PER_SECOND * 2f * Mathf.PI));
        if (places.rect.size == arrangedFor && Screen.safeArea == arrangedSafeArea) return;
        arrangedFor = places.rect.size;
        arrangedSafeArea = Screen.safeArea;
        Arrange();
    }

    private void Build(MenuFactory factory)
    {
        RectTransform root = MenuFactory.FullScreen(transform, "Hub");
        hub = root.gameObject.AddComponent<CanvasGroup>();
        places = MenuFactory.FullScreen(root, "Places");
        spots = new Spot[camp.Buildings.Count];
        for (int i = 0; i < spots.Length; i++) spots[i] = AddBuilding(camp.Buildings[i]);
        foreach (Spot spot in spots) spot.holder.SetAsLastSibling(); // Markers over every touch area.

        RectTransform safeArea = MenuFactory.FullScreen(root, "SafeArea");
        safeArea.gameObject.AddComponent<SafeAreaFitter>();
        // Back to wherever the player came from: the front of the main menu, or the view that starts the next run.
        factory.BackButton(safeArea, SceneTransitionManager.Instance.LoadMainMenu);
    }

    private Spot AddBuilding(CampView.Building place)
    {
        SanctuaryBuilding building = place.building;
        CampTouch touch = CampTouch.Create(places, building, isOver => camp.Hovered = isOver ? building : (SanctuaryBuilding?)null, isDown => camp.Pressed = isDown ? building : (SanctuaryBuilding?)null, () => Open(building));

        RectTransform holder = MenuFactory.FullScreen(places, building + " Marker");
        holder.sizeDelta = Vector2.zero;
        var fade = holder.gameObject.AddComponent<CanvasGroup>();
        fade.blocksRaycasts = false;
        return new Spot { place = place, touch = (RectTransform)touch.transform, holder = holder, marker = StatusBadge.Create(holder, MARKER_HEIGHT), fade = fade };
    }

    // Its halo stays lit until the building is there.
    private void Open(SanctuaryBuilding building)
    {
        if (!SceneTransitionManager.Instance.OpenSanctuaryOverlay(building)) return;
        camp.Pressed = building;
        camp.Enter(building); // The way in starts now, and its panel arrives on the way.
    }

    // Puts every touch area and marker where its building is on this screen.
    private void Arrange()
    {
        camp.Fit(view);
        Vector2 size = places.rect.size;
        foreach (Spot spot in spots)
        {
            Rect seen = CampView.ViewRect(view, spot.place.bounds);
            spot.touch.anchoredPosition = Vector2.Scale(seen.center, size);
            spot.touch.sizeDelta = Vector2.Max(Vector2.Scale(seen.size, size), SMALLEST_TOUCH * Vector2.one);
            PlaceMarker(spot);
        }
    }

    // Over its building, but never past the edge of the screen.
    private void PlaceMarker(Spot spot)
    {
        Vector2 size = places.rect.size, unit = new Vector2(size.x / Screen.width, size.y / Screen.height);
        Rect safe = Screen.safeArea;
        float half = spot.marker.Width * 0.5f;
        Vector2 middle = Vector2.Scale(view.WorldToViewportPoint(spot.place.marker), size);
        middle.x = Mathf.Clamp(middle.x, safe.xMin * unit.x + MARGIN + half, safe.xMax * unit.x - MARGIN - half);
        spot.holder.anchorMin = spot.holder.anchorMax = middle / size;
        spot.holder.anchoredPosition = Vector2.zero;
        ((RectTransform)spot.marker.transform).anchoredPosition = new Vector2(-half, 0f); // A badge starts at its left edge.
    }

    private void Refresh()
    {
        GameData data = GameDataManager.Instance.gameData;
        camp.Crew.Seat(data, SanctuaryManager.Instance.GetArchetype);
        camp.Called = TutorialRules.PointsAt(data, SanctuaryUpgrade.FortifyAmmo, GameDataManager.Instance.SanctuaryConfig) ? SanctuaryBuilding.Armory : (SanctuaryBuilding?)null;

        pulsing = null;
        foreach (Spot spot in spots)
        {
            spot.fade.alpha = 1f;
            if (spot.place.building == SanctuaryBuilding.Hospital) ShowPatients(spot, data);
            if (spot.place.building == SanctuaryBuilding.Campfire) ShowCrowd(spot, data);
            PlaceMarker(spot);
        }
    }

    // Whoever recovers stands right there, so only those who are Downed need a word. A final chance is the one thing that pulses.
    private void ShowPatients(Spot spot, GameData data)
    {
        int finalChance = 0, downed = 0;
        foreach (Survivor specialist in data.specialistRoster)
        {
            if (specialist.status != SurvivorStatus.Downed) continue;
            if (specialist.isFinalChance) finalChance++;
            else downed++;
        }
        if (finalChance > 0)
        {
            spot.marker.Show(BadgeKind.FinalChance, $"{finalChance} FINAL CHANCE");
            pulsing = spot.fade;
        }
        else if (downed > 0) spot.marker.Show(BadgeKind.Downed, $"{downed} DOWNED");
        else spot.marker.Hide();
    }

    // No run can start until somebody has gone.
    private static void ShowCrowd(Spot spot, GameData data)
    {
        if (RosterRules.IsOverCap(data)) spot.marker.Show(BadgeKind.FinalChance, $"DISMISS {data.specialistRoster.Count - RosterRules.ROSTER_CAP}");
        else spot.marker.Hide();
    }
}
