using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

/// <summary>
/// The camp of Sanctuary at one Rank: buildings, light and the people in it. CampArt makes the prefabs. Knows nothing about
/// taps: CampUI asks where the buildings are on the screen, and says which halo to change.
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
    [SerializeField] private Material haloIdle, haloCalled, haloPressed;

    private int rank;
    private SanctuaryBuilding? called, pressed;

    /// <summary>The building the player is sent to, in a stronger light. Null for none.</summary>
    public SanctuaryBuilding? Called
    {
        set
        {
            called = value;
            ShowHalos();
        }
    }

    /// <summary>The building under a finger. Null for none.</summary>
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
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }

    // An open building covers the whole screen, so there is nothing to draw underneath.
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != SceneTransitionManager.OVERLAY_SCENE) return;
        Pressed = null;
        gameObject.SetActive(false);
    }

    private void OnSceneUnloaded(Scene scene)
    {
        if (scene.name == SceneTransitionManager.OVERLAY_SCENE) gameObject.SetActive(true);
    }

    /// <summary>One lamp over the gate for every Rank.</summary>
    public void LightLamps(int rank)
    {
        for (int i = 0; i < rankLamps.Length; i++) rankLamps[i].SetActive(i < rank);
    }

    // Only ever swaps shared materials.
    private void ShowHalos()
    {
        foreach (Building place in buildings) place.halo.sharedMaterial = place.building == pressed ? haloPressed : place.building == called ? haloCalled : haloIdle;
    }

    void Update()
    {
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
        camera.fieldOfView = Mathf.Max(leastHeight, Camera.HorizontalToVerticalFieldOfView(viewWidth, camera.aspect));
    }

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
