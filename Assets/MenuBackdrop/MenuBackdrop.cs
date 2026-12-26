using System;
using UnityEngine;
using UnityEngine.Rendering;
#if !SWARM_SIM
using System.Collections.Generic;
#endif

/// <summary>
/// The scene behind the main menu: the player's own squad on the way home in the evening. The vehicle of the next stage
/// rolls along in the middle of the road, with the hero in its open back in the gear of the current Rank. Exactly the
/// Specialists who are equipped walk around it, toward the gate of the player's own camp. The road moves and they stay in place. MenuArt builds the prefab.
/// </summary>
public class MenuBackdrop : MonoBehaviour
{
    /// <summary>One part that swings or drifts back and forth around where it was placed.</summary>
    [Serializable]
    private struct Sway
    {
        public Transform part;
        public Vector3 move;
        public Vector3 turn;
        [Tooltip("How much it grows at the top of the swing. 0.1 is 10%.")]
        public float swell;
        public float seconds;
        [Tooltip("0 to 1: where in the swing it starts.")]
        public float phase;

        [NonSerialized] public Vector3 position;
        [NonSerialized] public Quaternion rotation;
        [NonSerialized] public Vector3 scale;
    }

    // Half of what an upright phone shows to the sides, one meter ahead. The same on every phone, so nobody walks out of it.
    private const float TALL_SIDE = 0.205f, TALL_HORIZON = 0.612f;
    /// <summary>What the menu takes on the left of a wide screen, in units of its canvas. The road gets the rest.</summary>
    public const float WIDE_MENU = 940f;
    private const float WIDE_VIEW = 31f, WIDE_HORIZON = 0.5f, WIDE_SIDE = 0.225f; // Degrees at least, and the same half to the sides as above.
    private const float CANVAS = 1440f; // How wide the canvas would be on a square screen.
    private static readonly Vector3 HAND = new Vector3(0.05f, 0.02f, 0f), HAND_TURN = new Vector3(0.12f, 0.25f, 0f); // The camera is never quite still.
    private const float HAND_SECONDS = 11f;
    private const float RUMBLE = 0.003f;
    // Now and then a wheel finds a hole: the vehicle heaves up, leans to that side and settles again. Slow, because it is heavy, and rare, because it is a road.
    private const float BUMP = 0.055f, ROCK = 1.3f, BUMP_SPEED = 5.5f, BUMP_FADE = 1.9f, BUMP_OVER = 2.2f;
    private static readonly Vector2 BUMP_EVERY = new Vector2(8f, 18f);

    [SerializeField] private Camera view;
    [Tooltip("Darkens the lower part, so the buttons stand out. A child of the camera, made for a view of 60 degrees.")]
    [SerializeField] private Transform shade;
    [Tooltip("Everything the squad walks past. Built from identical stretches, so jumping back by one of them cannot be seen.")]
    [SerializeField] private Transform roadside;
    [SerializeField] private float stretchLength = 100f;
    [SerializeField] private float speed = 1.6f;
    [SerializeField] private Sway[] sways;
    [Header("Air")]
    [SerializeField] private Color ambient;
    [SerializeField] private Color fog, rim;
    [SerializeField] private Vector2 fogRange;
    [Header("Who comes home")]
    [SerializeField] private MeshFilter gate;
    [Tooltip("The camp from outside, for Ranks 1 to 4.")]
    [SerializeField] private Mesh[] gates;
    [SerializeField] private Transform squad, vehiclePlace;
    [Tooltip("Crates and a lantern in the open back of the vehicle.")]
    [SerializeField] private Transform cargo;
    [Tooltip("Of up to three Specialists.")]
    [SerializeField] private Vector3[] places;
    [SerializeField] private Material walker;
    [Tooltip("One for each skin in SpecialistLooks.")]
    [SerializeField] private Material[] walkerSkins;
    [Tooltip("As in the materials.")]
    [SerializeField] private float stepLength = 0.8f;

    private float shapedFor, walked;
    private Vector3 eye;
    private Quaternion look;

    void Awake()
    {
        eye = view.transform.localPosition;
        for (int i = 0; i < sways.Length; i++)
        {
            Transform part = sways[i].part;
            sways[i].position = part.localPosition;
            sways[i].rotation = part.localRotation;
            sways[i].scale = part.localScale;
        }
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear; // As on the highway, so builds have the shader for it.
        RenderSettings.fogColor = fog;
        RenderSettings.fogStartDistance = fogRange.x;
        RenderSettings.fogEndDistance = fogRange.y;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = ambient;
        Shader.SetGlobalColor("_RimColor", rim);
        Fit();
#if !SWARM_SIM
        Gather();
#endif
    }

    void Update()
    {
        float time = Time.time, step = Time.deltaTime;
        walked += step * speed;
        roadside.localPosition = new Vector3(0f, 0f, -Mathf.Repeat(walked, stretchLength));
        for (int i = 0; i < sways.Length; i++)
        {
            float swing = Mathf.Sin((time / sways[i].seconds + sways[i].phase) * 2f * Mathf.PI);
            sways[i].part.SetLocalPositionAndRotation(sways[i].position + sways[i].move * swing, sways[i].rotation * Quaternion.Euler(sways[i].turn * swing));
            sways[i].part.localScale = sways[i].scale * (1f + sways[i].swell * swing);
        }
        if (view.aspect != shapedFor) Fit();
        float drift = Mathf.Sin(time / HAND_SECONDS * 2f * Mathf.PI);
        view.transform.SetLocalPositionAndRotation(eye + HAND * drift, look * Quaternion.Euler(HAND_TURN * drift));
#if !SWARM_SIM
        Walk(time);
#endif
    }

    // The horizon always lands at the same height, between the title and the buttons.
    private void Fit()
    {
        float aspect = shapedFor = view.aspect;
        bool isWide = aspect > 1f;
        float menu = isWide ? WIDE_MENU / (CANVAS * Mathf.Sqrt(aspect)) : 0f;
        float up = isWide ? Mathf.Max(Mathf.Tan(WIDE_VIEW * 0.5f * Mathf.Deg2Rad), WIDE_SIDE / ((1f - menu) * aspect)) : TALL_SIDE / aspect;
        view.fieldOfView = 2f * Mathf.Atan(up) * Mathf.Rad2Deg;
        float down = Mathf.Atan(((isWide ? WIDE_HORIZON : TALL_HORIZON) - 0.5f) * 2f * up) * Mathf.Rad2Deg;
        float aside = Mathf.Atan(menu * up * aspect) * Mathf.Rad2Deg; // The road leads to the middle of what is left.
        look = Quaternion.Euler(down, -aside, 0f);
        view.transform.localRotation = look;
        shade.gameObject.SetActive(!isWide); // No buttons in front of the road there.
        shade.localScale = Vector3.one * (up / Mathf.Tan(30f * Mathf.Deg2Rad));
    }

#if !SWARM_SIM
    // Somebody on the road: a body and a head that take the same steps.
    private struct Walker
    {
        public MeshRenderer body, head;
        public float ahead; // How far they are out of step with each other.
    }

    private readonly List<Walker> walkers = new List<Walker>();
    private Transform vehicle;
    private MenuHero hero;
    private Vector3 vehicleRest;
    private float nextBump, bumpAt = float.NegativeInfinity, bumpSize, bumpSide;

    private void Gather()
    {
        GameDataManager manager = GameDataManager.Instance;
        GameData data = manager != null ? manager.gameData : null;
        int rank = data != null ? TestLooks.Rank(SanctuaryRules.Tier(data, manager.SanctuaryConfig)) : 1;
        gate.sharedMesh = gates[Mathf.Clamp(rank, 1, gates.Length) - 1];

        // However long the vehicle is, its open back is always in the same place.
        Convoy shown = Convoy.Show(data != null ? data.currentStage : 1, vehiclePlace);
        shown.transform.localPosition = Vector3.back * shown.Door.z;
        vehicle = shown.Body;
        vehicleRest = vehicle.localPosition;
        cargo.SetParent(vehicle, false);
        cargo.localPosition = shown.Door;
        hero = MenuHero.Create(vehicle, shown.Door, rank);
        nextBump = Time.time + BUMP_EVERY.x;
        if (data == null) return;
        int next = 0;
        foreach (Survivor specialist in RosterRules.GetDeployed(data))
        {
            SurvivorArchetype archetype = SanctuaryManager.Instance.GetArchetype(specialist.archetypeName);
            if (archetype == null || next >= places.Length) continue;
            SpecialistLooks looks = SpecialistLooks.Instance;
            SpecialistLooks.Person person = looks.Of(specialist);
            int tier = TestLooks.Tier(specialist.tier);
            MeshRenderer body = Add(specialist.survivorName, FigureLibrary.Instance.Specialist(archetype.specialistClass, tier, person.isFemale), places[next++], walker);
            looks.Dress(body, specialist, archetype.specialistClass, tier);
            body.sharedMaterial = walkerSkins[person.skin];
            Walker last = walkers[walkers.Count - 1];
            last.head = body.transform.GetChild(0).GetComponent<MeshRenderer>();
            last.head.sharedMaterial = walker;
            walkers[walkers.Count - 1] = last;
        }
    }

    /// <summary>How many Specialists walk along.</summary>
    public int Companions => walkers.Count;

    /// <summary>Where somebody is on the screen, from 0 to 1. 0 is the hero.</summary>
    public Rect Seen(int index)
    {
        if (index == 0) return CampView.ViewRect(view, hero.Bounds);
        Walker walker = walkers[index - 1];
        Bounds bounds = walker.body.bounds;
        if (walker.head != null) bounds.Encapsulate(walker.head.bounds);
        return CampView.ViewRect(view, bounds);
    }

    private MeshRenderer Add(string name, Mesh mesh, Vector3 at, Material material)
    {
        var made = new GameObject(name);
        made.transform.SetParent(squad, false);
        made.transform.localPosition = at;
        made.AddComponent<MeshFilter>().sharedMesh = mesh;
        var body = made.AddComponent<MeshRenderer>();
        body.sharedMaterial = material;
        walkers.Add(new Walker { body = body, ahead = walkers.Count * 0.37f });
        return body;
    }

    private void Walk(float time)
    {
        float round = stepLength * 200f; // Whole pairs of steps, so starting over cannot be seen.
        for (int i = 0; i < walkers.Count; i++)
        {
            uint packed = CampWalker.Pack(Mathf.Repeat(walked + walkers[i].ahead * stepLength * 2f, round), 1f, 0f);
            walkers[i].body.SetShaderUserValue(packed);
            if (walkers[i].head != null) walkers[i].head.SetShaderUserValue(packed);
        }
        Drive(time);
    }

    private void Drive(float time)
    {
        if (time >= nextBump)
        {
            bumpAt = time;
            bumpSize = CampDice.Range(0.45f, 1f);
            bumpSide = CampDice.Chance(0.5f) ? 1f : -1f;
            nextBump = time + CampDice.Range(BUMP_EVERY.x, BUMP_EVERY.y);
        }
        float since = time - bumpAt, bump = 0f, rock = Mathf.Sin(time * 1.3f) * 0.25f;
        if (since < BUMP_OVER)
        {
            float left = bumpSize * Mathf.Exp(-since * BUMP_FADE) * (1f - since / BUMP_OVER);
            bump = Mathf.Sin(since * BUMP_SPEED) * BUMP * left;
            rock += Mathf.Sin(since * BUMP_SPEED * 0.7f) * ROCK * bumpSide * left;
        }
        vehicle.SetLocalPositionAndRotation(vehicleRest + Vector3.up * (bump + Mathf.Sin(time * 41f) * RUMBLE), Quaternion.Euler(0f, 0f, rock));
        hero.Ride(bump); // Not the engine: hands that follow it only look as if they shook.
    }
#endif
}
