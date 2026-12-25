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
        [Tooltip("What the camera looks at.")]
        public Vector3 focus;
        [Tooltip("Where the camera stands on an upright screen, and on a wide one.")]
        public Vector3 tallEye, wideEye;
        [Tooltip("Where on the screen the focus lands, from 0 to 1. The panel leaves that part free.")]
        public Vector2 tallCenter, wideCenter;
        [Tooltip("Degrees from left to right on an upright screen.")]
        public float tallView;
        [Tooltip("Degrees from top to bottom on a wide screen.")]
        public float wideView;
        public Lid[] lids;
        [Tooltip("Only there while somebody looks inside. Empty for a place that is open anyway.")]
        public GameObject inside;
        [Tooltip("Whoever runs the place. Empty if nobody does.")]
        public Transform vendor;
        [Tooltip("Cast no shadow while somebody looks inside. Up close its edges would be jagged, and the evening sun reaches in.")]
        public MeshRenderer[] shades;
    }

    /// <summary>A hatch that lifts, a door that swings, a curtain that is pulled aside. It starts unturned and at full size.</summary>
    [Serializable]
    public struct Lid
    {
        public Transform part;
        public Vector3 shutTurn, openTurn;
        public Vector3 openSize;
    }

    /// <summary>The Specialists of one class, sitting down with their weapon beside them.</summary>
    [Serializable]
    public struct Seated
    {
        public SpecialistClass specialistClass;
        [Tooltip("Tiers 1 to 3.")]
        public Mesh[] men, women;
    }

    /// <summary>Where one person can be: a body, and a head on a neck of its own.</summary>
    [Serializable]
    public struct Place
    {
        public MeshFilter body, head;
        public MeshRenderer skin;
        public Transform neck;
    }

    /// <summary>The share of the screen that stays free for the open building, on the left.</summary>
    public const float FREE_SHARE = 0.4f;

    private const float ENTER_SECONDS = 0.6f, LEAVE_SECONDS = 0.45f;
    private const float MAX_STEP = 1f / 30f; // Loading the screen on top must not skip the way in.
    private const float LID_FROM = 0.35f; // The lid starts to move this far into the way.
    private const float ARC = 0.2f, HIGHEST_ARC = 3f; // From one building to the next, over whatever stands between them.
    private const float BREATH = 0.006f, BREATHS = 1.5f, TURN = 2.5f, TURNS = 0.45f;
    private const string FOLDER = "Camp/Camp_Rank";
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
    [SerializeField] private Place[] fireplaces;
    [Tooltip("Where the same people lie while they recover. Fills up from the first one.")]
    [SerializeField] private Place[] sickbeds;
    [SerializeField] private Mesh patientMan, patientWoman;
    [SerializeField] private Transform[] flames;
    [Tooltip("Over the gate. One is lit for every Rank.")]
    [SerializeField] private GameObject[] rankLamps;
    [SerializeField] private Shop[] shops;
    [SerializeField] private Seated[] seated;
    [SerializeField] private Material haloIdle, haloCalled, haloHover, haloPressed;

    private int rank;
    private Camera view;
    private int shop = -1; // Which one is open or closing, or -1.
    private int last = -1; // The one just left for another, until its lid is shut.
    private bool isEntering;
    private float way = 1f; // From the start of this move to its end.
    private float opened, openedFrom, lastOpened; // How far the lids are up, from 0 to 1.
    private Pose from;
    private float fromView, arc;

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
        CampView view = Instantiate(Resources.Load<CampView>(FOLDER + rank));
        view.SetRank(rank);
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
    /// <summary>Takes the camera into a building and opens it. Does nothing if it is already on its way there.</summary>
    public void Enter(SanctuaryBuilding building)
    {
        int next = Array.FindIndex(shops, place => place.building == building);
        if (next == shop && isEntering) return;
        if (last >= 0) Set(shops[last], 0f, false);
        last = -1;
        if (next != shop)
        {
            last = shop;
            lastOpened = opened;
            opened = 0f;
        }
        arc = shop < 0 ? 0f : Mathf.Min(HIGHEST_ARC, (shops[next].focus - shops[shop].focus).magnitude * ARC);
        shop = next;
        isEntering = true;
        Set(shops[shop], opened, true);
        Begin();
    }

    /// <summary>Back to the whole camp.</summary>
    public void Leave()
    {
        Pressed = Hovered = null;
        if (shop < 0 || !isEntering) return;
        isEntering = false;
        arc = 0f;
        Begin();
    }

    private void Begin()
    {
        way = 0f;
        openedFrom = opened;
        from = new Pose(view.transform.position, view.transform.rotation);
        fromView = view.fieldOfView;
        ShowHalos();
    }

    private void Arrive()
    {
        Set(shops[shop], 0f, false);
        shop = -1;
        way = 1f;
        opened = 0f;
        view.transform.SetPositionAndRotation(eye.position, eye.rotation);
        Fit(view);
        ShowHalos();
    }

    // The room behind the lids, and shadows that would be jagged up close.
    private static void Set(Shop place, float opened, bool isInside)
    {
        MoveLids(place, opened);
        if (place.inside != null) place.inside.SetActive(isInside);
        foreach (MeshRenderer shade in place.shades) shade.shadowCastingMode = isInside ? ShadowCastingMode.Off : ShadowCastingMode.On;
    }

    private static void MoveLids(Shop place, float opened)
    {
        foreach (Lid lid in place.lids)
        {
            lid.part.localRotation = Quaternion.Euler(Vector3.Lerp(lid.shutTurn, lid.openTurn, opened));
            lid.part.localScale = Vector3.Lerp(Vector3.one, lid.openSize, opened);
        }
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
        bool isMoving = way < 1f;
        way = Mathf.Min(1f, way + Mathf.Min(Time.unscaledDeltaTime, MAX_STEP) / (isEntering ? ENTER_SECONDS : LEAVE_SECONDS));
        Shop place = shops[shop];
        if (!isEntering && way >= 1f)
        {
            Arrive();
            if (last >= 0) Set(shops[last], 0f, false);
            last = -1;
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
        Vector3 over = Vector3.up * (4f * eased * (1f - eased) * arc);
        view.transform.SetPositionAndRotation(Vector3.Lerp(from.position, goal, eased) + over, Quaternion.Slerp(from.rotation, goalTurn, eased));
        view.fieldOfView = Mathf.Lerp(fromView, goalView, eased);

        if (isMoving)
        {
            opened = Mathf.Lerp(openedFrom, isEntering ? 1f : 0f, isEntering ? Eased(Mathf.InverseLerp(LID_FROM, 1f, way)) : eased);
            MoveLids(place, opened);
            if (last >= 0)
            {
                MoveLids(shops[last], lastOpened * (1f - eased));
                if (way >= 1f)
                {
                    Set(shops[last], 0f, false);
                    last = -1;
                }
            }
        }

        if (place.vendor == null) return;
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
        // Turned away from the focus, until it lands where the panel leaves the screen free.
        Vector2 center = isWide ? place.wideCenter : place.tallCenter;
        Vector3 toward = place.focus - position;
        float half = Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad), aside = Mathf.Atan((1f - 2f * center.x) * half * aspect) * Mathf.Rad2Deg, below = Mathf.Atan((2f * center.y - 1f) * half) * Mathf.Rad2Deg;
        float down = Mathf.Atan2(-toward.y, new Vector2(toward.x, toward.z).magnitude) * Mathf.Rad2Deg;
        rotation = Quaternion.Euler(down + below, Mathf.Atan2(toward.x, toward.z) * Mathf.Rad2Deg + aside, 0f);
    }

    /// <summary>For review pictures: straight into a building, without the way there.</summary>
    public void Show(SanctuaryBuilding building, Camera camera)
    {
        Shop place = Array.Find(shops, candidate => candidate.building == building);
        Set(place, 1f, true);
        Look(place, camera.aspect, out Vector3 position, out Quaternion rotation, out float fieldOfView);
        camera.transform.SetPositionAndRotation(position, rotation);
        camera.fieldOfView = fieldOfView;
        foreach (Building other in buildings) other.halo.enabled = false;
    }
    #endregion

    /// <summary>One lamp over the gate for every Rank, and the leader dressed for it.</summary>
    public void SetRank(int newRank)
    {
        rank = newRank;
        for (int i = 0; i < rankLamps.Length; i++) rankLamps[i].SetActive(i < rank);
    }

    // Only ever swaps shared materials.
    private void ShowHalos()
    {
        foreach (Building place in buildings)
        {
            if (place.halo == null) return; // The mouse leaves its building when the scene closes, and that can come too late.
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
    /// Everyone who is Ready sits at the fire, and whoever recovers lies in a bed outside the Hospital. A Downed Specialist is
    /// not shown: their seat at the fire stays empty.
    /// </summary>
    public void Seat(GameData data, Func<string, SurvivorArchetype> find)
    {
        leader.sharedMesh = FigureLibrary.Instance.Leader(rank, PlayerVisuals.IS_LEADER_FEMALE);
        SpecialistLooks looks = SpecialistLooks.Instance;
        int patients = 0;
        for (int i = 0; i < fireplaces.Length; i++)
        {
            Survivor specialist = i < data.specialistRoster.Count ? data.specialistRoster[i] : null;
            SurvivorArchetype archetype = specialist != null ? find(specialist.archetypeName) : null;
            bool isSeated = archetype != null && specialist.status == SurvivorStatus.Ready;
            fireplaces[i].body.gameObject.SetActive(isSeated);
            if (archetype == null) continue;

            SpecialistLooks.Person person = looks.Of(specialist);
            if (isSeated)
            {
                // Every class is stretched its own way, and the head goes along.
                Vector3 build = looks.builds[(int)archetype.specialistClass];
                fireplaces[i].neck.localScale = build;
                fireplaces[i].neck.localPosition = Vector3.Scale(build, SpecialistLooks.NECK + Vector3.down * SpecialistLooks.SITTING);
                Put(fireplaces[i], Figure(archetype.specialistClass, TestLooks.Tier(specialist.tier), person.isFemale), person, looks);
            }
            else if (specialist.status == SurvivorStatus.Recovering && patients < sickbeds.Length)
            {
                sickbeds[patients].body.gameObject.SetActive(true);
                Put(sickbeds[patients++], person.isFemale ? patientWoman : patientMan, person, looks);
            }
        }
        for (int i = patients; i < sickbeds.Length; i++) sickbeds[i].body.gameObject.SetActive(false);
    }

    private static void Put(Place place, Mesh body, SpecialistLooks.Person person, SpecialistLooks looks)
    {
        place.body.sharedMesh = body;
        place.skin.sharedMaterial = looks.campSkins[person.skin];
        place.head.sharedMesh = SpecialistLooks.Head(person, HeadFit.Bare);
    }

    private Mesh Figure(SpecialistClass specialistClass, int tier, bool isFemale)
    {
        foreach (Seated looks in seated)
        {
            if (looks.specialistClass != specialistClass) continue;
            Mesh[] tiers = isFemale ? looks.women : looks.men;
            return tiers[Mathf.Clamp(tier, 1, tiers.Length) - 1];
        }
        return null;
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
