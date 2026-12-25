using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// The camp of Sanctuary at one Rank: buildings, light and the people in it. CampArt makes the prefabs. Holds the
/// camera, also on its way into a building and back. Knows nothing about taps: CampUI asks where the buildings are on the
/// screen, and says which halo to change.
/// </summary>
public class CampView : MonoBehaviour
{
    [Serializable]
    public struct Building
    {
        public SanctuaryBuilding building;
        [Tooltip("Where a warning about it goes.")]
        public Vector3 marker;
        [Tooltip("What can be tapped.")]
        public Bounds bounds;
        [Tooltip("The light on the ground around it.")]
        public MeshRenderer halo;
    }

    /// <summary>What it takes to step into a building.</summary>
    [Serializable]
    public struct Shop
    {
        public SanctuaryBuilding building;
        [Tooltip("What the camera looks at. It lands in the middle of the free part of the screen.")]
        public Vector3 focus;
        [Tooltip("Where the camera stands on an upright screen, and on a wide one.")]
        public Vector3 tallEye, wideEye;
        [Tooltip("Degrees down.")]
        public float tilt;
        [Tooltip("Degrees from left to right on an upright screen.")]
        public float tallView;
        [Tooltip("Degrees from top to bottom on a wide screen.")]
        public float wideView;
        [Tooltip("The roof or hatch that lifts. Turns around its own X axis.")]
        public Transform lid;
        public float shut, open;
        [Tooltip("Only there while somebody looks inside.")]
        public GameObject inside;
        public Transform vendor;
        [Tooltip("Casts no shadow while somebody looks inside. Up close its edges would be jagged, and the evening sun reaches in.")]
        public MeshRenderer[] shades;
    }

    /// <summary>The share of the screen that stays free for the open building, on the left.</summary>
    public const float FREE_SHARE = 0.4f;

    private const float ENTER_SECONDS = 0.6f, LEAVE_SECONDS = 0.45f;
    private const float MAX_STEP = 1f / 30f; // Loading the screen on top must not skip the way in.
    private const float LID_FROM = 0.35f; // The lid starts to move this far into the way.
    private const float BREATH = 0.006f, BREATHS = 1.5f, TURN = 2.5f, TURNS = 0.45f;
    private const string FOLDER = "Camp/Camp_Rank";
    private const int FINISHED_RANK = 4, FIRST_FINISHED = 3; // Until E5b, Rank 2 looks like 1 and Rank 3 like 4.
    private const float FAR_PLANE = 160f;
    private const float FLICKER = 0.09f;
    private static readonly int RIM_COLOR = Shader.PropertyToID("_RimColor");

    [SerializeField] private Transform eye;
    [Tooltip("Degrees from left to right. The same on every phone, so nothing falls off the sides.")]
    [SerializeField] private float viewWidth = 27f;
    [Tooltip("The least it shows from top to bottom, for screens that are wider than tall.")]
    [SerializeField] private float leastHeight = 46f;
    [SerializeField] private Color ambient, fog, rim;
    [SerializeField] private Vector2 fogRange;
    [SerializeField] private Building[] buildings;
    [SerializeField] private MeshFilter leader;
    [Tooltip("One place for everyone in the roster, in its order.")]
    [SerializeField] private MeshFilter[] fireplaces;
    [Tooltip("Where the same people stand while they recover.")]
    [SerializeField] private MeshFilter[] hospitalPlaces;
    [SerializeField] private Transform[] flames;
    [Tooltip("Over the gate. One is lit for every Rank.")]
    [SerializeField] private GameObject[] rankLamps;
    [Tooltip("The buildings that open up. All others still have a screen of their own.")]
    [SerializeField] private Shop[] shops;
    [SerializeField] private Material haloIdle, haloCalled, haloHover, haloPressed;

    private int rank;
    private Camera view;
    private int shop = -1; // Which one is open or closing, or -1.
    private bool isEntering;
    private float way = 1f; // From the start of this move to its end.
    private Pose from;
    private float fromView, fromLid;

    /// <summary>The camp of the open scene, or null.</summary>
    public static CampView Current { get; private set; }

    /// <summary>True while the camera shows the whole camp and stands still.</summary>
    public bool IsHome => shop < 0;

    /// <summary>0 at home, 1 inside a building.</summary>
    public float Closeness => shop < 0 ? 0f : isEntering ? Eased(way) : 1f - Eased(way);
    private SanctuaryBuilding? called, hovered, pressed;

    /// <summary>The building the player is sent to, in a stronger light. Null for none.</summary>
    public SanctuaryBuilding? Called
    {
        set
        {
            called = value;
            ShowHalos();
        }
    }

    /// <summary>The building under the mouse. Null for none.</summary>
    public SanctuaryBuilding? Hovered
    {
        get => hovered;
        set
        {
            hovered = value;
            ShowHalos();
        }
    }

    /// <summary>The building being pressed. Null for none.</summary>
    public SanctuaryBuilding? Pressed
    {
        set
        {
            pressed = value;
            ShowHalos();
        }
    }

    public IReadOnlyList<Building> Buildings => buildings;

    public static CampView Create(int rank)
    {
        int look = rank >= FIRST_FINISHED ? FINISHED_RANK : 1;
        CampView view = Instantiate(Resources.Load<CampView>(FOLDER + look));
        view.rank = rank;
        view.LightLamps(rank);
        return view;
    }

    void Awake()
    {
        Current = this;
        foreach (Shop place in shops) Set(place, 0f, false);
    }

    void OnDestroy()
    {
        if (Current == this) Current = null;
    }

    // In and out of a building
    #region
    public bool CanEnter(SanctuaryBuilding building) => Find(building) >= 0;

    /// <summary>Takes the camera into a building and opens it. Does nothing if it is already on its way there.</summary>
    public void Enter(SanctuaryBuilding building)
    {
        gameObject.SetActive(true);
        int next = Find(building);
        if (next < 0 || next == shop && isEntering) return;
        if (shop >= 0 && next != shop) Set(shops[shop], 0f, false);
        shop = next;
        isEntering = true;
        Open(shops[shop], true);
        Begin();
    }

    /// <summary>Back to the whole camp.</summary>
    public void Leave()
    {
        gameObject.SetActive(true);
        Pressed = Hovered = null;
        if (shop < 0 || !isEntering) return;
        isEntering = false;
        Begin();
    }

    /// <summary>Under a screen that covers everything there is nothing to draw.</summary>
    public void Hide()
    {
        if (shop >= 0) Arrive();
        Pressed = Hovered = null;
        gameObject.SetActive(false);
    }

    private int Find(SanctuaryBuilding building) => Array.FindIndex(shops, place => place.building == building);

    private void Begin()
    {
        way = 0f;
        from = new Pose(view.transform.position, view.transform.rotation);
        fromView = view.fieldOfView;
        fromLid = shops[shop].lid.localEulerAngles.x;
        ShowHalos();
    }

    private void Arrive()
    {
        Set(shops[shop], 0f, false);
        shop = -1;
        way = 1f;
        view.transform.SetPositionAndRotation(eye.position, eye.rotation);
        Fit(view);
        ShowHalos();
    }

    private static void Set(Shop place, float opened, bool isInside)
    {
        place.lid.localRotation = Quaternion.Euler(Mathf.Lerp(place.shut, place.open, opened), 0f, 0f);
        Open(place, isInside);
    }

    private static void Open(Shop place, bool isInside)
    {
        place.inside.SetActive(isInside);
        foreach (MeshRenderer shade in place.shades) shade.shadowCastingMode = isInside ? ShadowCastingMode.Off : ShadowCastingMode.On;
    }

    // Sets off softly and slows down for the longest part. It never swings past its goal.
    private static float Eased(float share)
    {
        float left = 1f - share;
        return Mathf.SmoothStep(0f, 1f, 1f - left * left);
    }

    private void Move()
    {
        if (shop < 0) return;
        way = Mathf.Min(1f, way + Mathf.Min(Time.unscaledDeltaTime, MAX_STEP) / (isEntering ? ENTER_SECONDS : LEAVE_SECONDS));
        Shop place = shops[shop];
        if (!isEntering && way >= 1f)
        {
            Arrive();
            return;
        }

        float eased = Eased(way), goalView;
        Vector3 goal;
        Quaternion goalTurn;
        if (isEntering) Look(place, view.aspect, out goal, out goalTurn, out goalView);
        else
        {
            eye.GetPositionAndRotation(out goal, out goalTurn);
            goalView = HomeView(view.aspect);
        }
        view.transform.SetPositionAndRotation(Vector3.Lerp(from.position, goal, eased), Quaternion.Slerp(from.rotation, goalTurn, eased));
        view.fieldOfView = Mathf.Lerp(fromView, goalView, eased);

        float lift = isEntering ? Eased(Mathf.InverseLerp(LID_FROM, 1f, way)) : eased;
        place.lid.localRotation = Quaternion.Euler(Mathf.LerpAngle(fromLid, isEntering ? place.open : place.shut, lift), 0f, 0f);

        // Whoever works there breathes, and looks around a little.
        float time = Time.time;
        place.vendor.localScale = new Vector3(1f, 1f + Mathf.Sin(time * BREATHS) * BREATH, 1f);
        place.vendor.localRotation = Quaternion.Euler(0f, Mathf.Sin(time * TURNS) * TURN, 0f);
    }

    /// <summary>Where the camera ends up inside a building, on a screen of this shape.</summary>
    public static void Look(Shop place, float aspect, out Vector3 position, out Quaternion rotation, out float fieldOfView)
    {
        bool isWide = aspect > 1f;
        position = isWide ? place.wideEye : place.tallEye;
        fieldOfView = isWide ? place.wideView : Camera.HorizontalToVerticalFieldOfView(place.tallView, aspect);
        // Turned to the right, until the building is in the middle of the free part.
        float half = Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad) * aspect, aside = Mathf.Atan((1f - FREE_SHARE) * half) * Mathf.Rad2Deg;
        Vector3 toward = place.focus - position;
        rotation = Quaternion.Euler(place.tilt, Mathf.Atan2(toward.x, toward.z) * Mathf.Rad2Deg + aside, 0f);
    }

    /// <summary>For review pictures: straight into a building, without the way there.</summary>
    public void Show(SanctuaryBuilding building, Camera camera)
    {
        Shop place = shops[Find(building)];
        Set(place, 1f, true);
        Look(place, camera.aspect, out Vector3 position, out Quaternion rotation, out float fieldOfView);
        camera.transform.SetPositionAndRotation(position, rotation);
        camera.fieldOfView = fieldOfView;
        foreach (Building other in buildings) other.halo.enabled = false;
    }
    #endregion

    /// <summary>One lamp over the gate for every Rank.</summary>
    public void LightLamps(int rank)
    {
        for (int i = 0; i < rankLamps.Length; i++) rankLamps[i].SetActive(i < rank);
    }

    // Only ever swaps shared materials.
    private void ShowHalos()
    {
        foreach (Building place in buildings)
        {
            place.halo.sharedMaterial = place.building == pressed ? haloPressed : place.building == hovered ? haloHover : place.building == called ? haloCalled : haloIdle;
            place.halo.enabled = shop < 0 || !isEntering; // Nothing to tap in here.
        }
    }

    void Update()
    {
        Move();
        float time = Time.time;
        for (int i = 0; i < flames.Length; i++)
        {
            // Three rhythms that never line up.
            float own = time + i * 1.7f, flicker = Mathf.Sin(own * 7.3f) * 0.5f + Mathf.Sin(own * 12.1f) * 0.3f + Mathf.Sin(own * 19.7f) * 0.2f;
            flames[i].localScale = new Vector3(1f - flicker * FLICKER * 0.5f, 1f + flicker * FLICKER, 1f - flicker * FLICKER * 0.5f);
        }
    }

    /// <summary>Sets the light and air of the active scene, and puts the camera in its place.</summary>
    public void Apply(Camera camera)
    {
        view = camera;
        camera.backgroundColor = fog; // Where the ground ends, on screens that are wider than the camp.
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear; // As on the highway, so builds have the shader for it.
        RenderSettings.fogColor = fog;
        RenderSettings.fogStartDistance = fogRange.x;
        RenderSettings.fogEndDistance = fogRange.y;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = ambient;
        Shader.SetGlobalColor(RIM_COLOR, rim);

        camera.transform.SetPositionAndRotation(eye.position, eye.rotation);
        camera.farClipPlane = FAR_PLANE;
        camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
        Fit(camera);
    }

    /// <summary>Call again whenever the screen changes its shape. Taller screens see more ground at both ends.</summary>
    public void Fit(Camera camera)
    {
        camera.fieldOfView = HomeView(camera.aspect);
    }

    private float HomeView(float aspect) => Mathf.Max(leastHeight, Camera.HorizontalToVerticalFieldOfView(viewWidth, aspect));

    /// <summary>
    /// Everyone who is Ready stands at the fire, and whoever recovers stands at the Hospital. A Downed Specialist is not
    /// shown: their place at the fire stays empty.
    /// </summary>
    public void Seat(GameData data, Func<string, SurvivorArchetype> find)
    {
        FigureLibrary library = FigureLibrary.Instance;
        leader.sharedMesh = library.Leader(rank, PlayerVisuals.IS_LEADER_FEMALE);
        for (int i = 0; i < fireplaces.Length; i++)
        {
            Survivor specialist = i < data.specialistRoster.Count ? data.specialistRoster[i] : null;
            SurvivorArchetype archetype = specialist != null ? find(specialist.archetypeName) : null;
            Mesh figure = archetype != null ? library.Specialist(archetype.specialistClass, TestLooks.Tier(specialist.tier), SpecialistRules.IsFemale(specialist)) : null;
            Show(fireplaces[i], figure, figure != null && specialist.status == SurvivorStatus.Ready);
            Show(hospitalPlaces[i], figure, figure != null && specialist.status == SurvivorStatus.Recovering);
        }
    }

    private static void Show(MeshFilter place, Mesh figure, bool isHere)
    {
        if (isHere) place.sharedMesh = figure;
        place.gameObject.SetActive(isHere);
    }

    /// <summary>The part of the view a building covers, from 0 to 1 in both directions.</summary>
    public static Rect ViewRect(Camera camera, Bounds bounds)
    {
        Vector2 low = Vector2.one * float.MaxValue, high = Vector2.one * float.MinValue;
        for (int i = 0; i < 8; i++)
        {
            Vector3 corner = bounds.center + Vector3.Scale(bounds.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1));
            Vector2 seen = camera.WorldToViewportPoint(corner);
            low = Vector2.Min(low, seen);
            high = Vector2.Max(high, seen);
        }
        return Rect.MinMaxRect(Mathf.Clamp01(low.x), Mathf.Clamp01(low.y), Mathf.Clamp01(high.x), Mathf.Clamp01(high.y));
    }
}
