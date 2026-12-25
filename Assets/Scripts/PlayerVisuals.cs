using UnityEngine;
using System.Collections.Generic;

public class PlayerVisuals : MonoBehaviour
{
    private static readonly Vector3 MUZZLE_OFFSET = new Vector3(0.12f, 1.09f, 1.6f);
    private static readonly Vector3 LEADER_MUZZLE_OFFSET = new Vector3(0.06f, 0.99f, 1.06f);
    // A rifleman's feet, below the origin of the visual.
    private const float RIFLEMAN_FEET = 0.625f;
    /// <summary>Which of the two leaders is played, until players can choose.</summary>
    public const bool IS_LEADER_FEMALE = true;
    // Background shots, from riflemen who are not the one the game shows firing.
    private const float TRACERS_PER_RIFLEMAN = 0.5f;
    private const float MAX_TRACERS_PER_SECOND = 3f;
    private const float TRACER_RANGE = 22f;
    private const float MAX_LEAN = 12f;
    private const float LEAN_SPEED = 160f;
    private const float BRACE_SPEED = 4f; // Settles into a stand in a quarter of a second.
    private static readonly int ROAD_SCROLL_DIST = Shader.PropertyToID("_RoadScrollDist");
    private static readonly int SQUAD_POSE = Shader.PropertyToID("_SquadPose");

    [Header("Visual Settings")]
    public GameObject survivorPrefab;
    public int maxVisualSurvivors = 20;
    [SerializeField] private Transform leaderVisual;
    [SerializeField] private PlayerMovement movement;

    [Header("Formation Settings")]
    public int survivorsPerRow = 5;
    public float rowSpacing = 2.0f;
    public float positionSpacing = 1.5f;

    // Everyone who could ever join, built up front and hidden, so a Riflemen gate creates nothing.
    private GameObject[] riflemen;
    private Transform[] riflemenVisuals; // Looked up in advance, because the first lookup of each one allocates.
    private readonly List<Transform> visualSurvivors = new List<Transform>();

    // Visuals only, because leaning a whole unit would tilt its hitbox and the fire point with it.
    private readonly List<Transform> leaning = new List<Transform>();
    private readonly List<float> yaws = new List<float>(); // Which way each of them is turned.
    private float lean;
    private float stride;
    private float lastZ;
    private float nextTracer;
    private int lastShooter = -1;
    // Never UnityEngine.Random: spawns share that.
    private readonly System.Random random = new System.Random();

    void Awake()
    {
        AddLeaning(leaderVisual);
#if !SWARM_SIM
        leaderVisual.GetComponent<MeshFilter>().sharedMesh = FigureLibrary.Instance.Leader(Rank, IS_LEADER_FEMALE);
        leaderVisual.localPosition = SquadFormation.LEADER;
#endif
    }

    /// <summary>Tilts this visual into lane changes, around its own origin. The yaw is how far it is turned meanwhile.</summary>
    public void AddLeaning(Transform visual, float yaw = 0f)
    {
        leaning.Add(visual);
        yaws.Add(yaw);
        visual.localRotation = Quaternion.Euler(0f, yaw, lean);
    }

#if !SWARM_SIM
    void LateUpdate()
    {
        ShowWalk();
        ShowLean();
        ShowTracers();
    }

    // Everyone's clothes and gear follow Sanctuary's Rank. 1 when the highway is played on its own.
    private static int Rank
    {
        get
        {
            GameDataManager manager = GameDataManager.Instance;
            return TestLooks.Rank(manager != null ? SanctuaryRules.Tier(manager.gameData, manager.SanctuaryConfig) : 1);
        }
    }

    private void ShowTracers()
    {
        int count = visualSurvivors.Count;
        if (count < 2 || RunManager.Instance == null || RunManager.Instance.State != RunState.Running) return;

        nextTracer -= Time.deltaTime;
        if (nextTracer > 0f) return;
        // Uneven gaps, so it never sounds out a rhythm of its own.
        nextTracer = Mathf.Lerp(0.6f, 1.4f, (float)random.NextDouble()) / Mathf.Min(count * TRACERS_PER_RIFLEMAN, MAX_TRACERS_PER_SECOND);

        int index = random.Next(count);
        if (index == lastShooter) index = (index + 1) % count;
        float distance = ClearDistance();
        if (distance > 0f) CombatFx.Tracer(riflemenVisuals[index], MUZZLE_OFFSET, distance);
    }

    // To the nearest enemy in this lane, so no shot passes through one.
    private float ClearDistance()
    {
        float nearest = TRACER_RANGE;
        foreach (EnemyTarget enemy in EnemyTarget.Active)
        {
            Vector3 to = enemy.transform.position - transform.position;
            if (to.z > 0f && to.z < nearest && Mathf.Abs(to.x) < movement.laneDistance * 0.5f) nearest = to.z;
        }
        return nearest;
    }

    // The shader walks everyone from the distance really travelled, and braces them once it stops growing.
    private void ShowWalk()
    {
        if (Time.deltaTime <= 0f) return;
        float z = transform.position.z;
        float share = Mathf.Clamp01((z - lastZ) / (movement.moveSpeed * Time.deltaTime));
        lastZ = z;
        stride = Mathf.MoveTowards(stride, share, BRACE_SPEED * Time.deltaTime);
        Shader.SetGlobalFloat(ROAD_SCROLL_DIST, z);
        Shader.SetGlobalVector(SQUAD_POSE, new Vector4(stride, 0f, 0f, 0f));
    }

    // Most while the other lane is still far away, and upright again on arrival.
    private void ShowLean()
    {
        float toLane = Mathf.Clamp((movement.LaneX - transform.position.x) / (movement.laneDistance * 0.5f), -1f, 1f);
        float newLean = Mathf.MoveTowards(lean, -toLane * MAX_LEAN, LEAN_SPEED * Time.deltaTime);
        if (Mathf.Abs(newLean) < 0.05f) newLean = 0f;
        if (newLean == lean) return;

        lean = newLean;
        for (int i = 0; i < leaning.Count; i++) leaning[i].localRotation = Quaternion.Euler(0f, yaws[i], lean);
    }
#endif

    /// <summary>Call once, before the first AddVisualSurvivor and after the Specialists are in place.</summary>
    public void BuildRiflemen()
    {
        // Built under an inactive parent, so no collider exists before its rifleman is shown. Even one that is
        // switched off again at once changes the order of physics callbacks, and with it the games a swarm seed plays.
        var factory = new GameObject("RiflemenFactory");
        factory.SetActive(false);

        riflemen = new GameObject[maxVisualSurvivors];
        riflemenVisuals = new Transform[maxVisualSurvivors];
        visualSurvivors.Capacity = maxVisualSurvivors;
        leaning.Capacity = leaning.Count + maxVisualSurvivors;
        yaws.Capacity = leaning.Capacity;
#if !SWARM_SIM
        int rank = Rank;
#endif
        for (int i = 0; i < riflemen.Length; i++)
        {
            riflemen[i] = Instantiate(survivorPrefab, factory.transform);
            riflemen[i].SetActive(false);
            riflemen[i].transform.SetParent(transform, false);
            riflemenVisuals[i] = riflemen[i].transform.Find("Visual");
#if !SWARM_SIM
            riflemenVisuals[i].GetComponent<MeshFilter>().sharedMesh = FigureLibrary.Instance.Rifleman(rank, i / survivorsPerRow, SquadFormation.Column(i, survivorsPerRow));
            Place(riflemenVisuals[i], i);
#endif
        }
        Destroy(factory);
    }

#if !SWARM_SIM
    private SquadFormation.Spot SpotOf(int index) => SquadFormation.Rifleman(index, survivorsPerRow, positionSpacing, rowSpacing, SpecialistSquad.Instance.FormationDepth);

    // Moves only what is seen, so the hitbox stays on the grid.
    private void Place(Transform visual, int index)
    {
        SquadFormation.Spot spot = SpotOf(index);
        Vector3 offset = (spot.position - FormationPosition(index)) / visual.parent.localScale.x;
        offset.y = RIFLEMAN_FEET * (spot.height - 1f);
        visual.localPosition = offset;
        visual.localScale = Vector3.one * spot.height;
    }
#endif

    // Where the hitboxes are: a simple grid behind the player, and behind the Specialists if there are any.
    private Vector3 FormationPosition(int index)
    {
        int rowIndex = index / survivorsPerRow;
        int columnIndex = index % survivorsPerRow;
        float xPos = (columnIndex - (survivorsPerRow - 1) * 0.5f) * positionSpacing;
        float zPos = -(rowIndex + 1) * rowSpacing - SpecialistSquad.Instance.FormationDepth;
        return new Vector3(xPos, 0, zPos);
    }

    /// <summary>Shows one more rifleman. Does nothing once everyone is out.</summary>
    public void AddVisualSurvivor()
    {
        if (visualSurvivors.Count >= riflemen.Length) return;

        int index = visualSurvivors.Count;
        GameObject rifleman = riflemen[index];
        visualSurvivors.Add(rifleman.transform);
        Transform visual = riflemenVisuals[index];
#if SWARM_SIM
        AddLeaning(visual);
#else
        AddLeaning(visual, SpotOf(index).yaw);
#endif
        // In this order: where a collider first appears also decides the order of physics callbacks.
        rifleman.SetActive(true);
        rifleman.transform.localPosition = FormationPosition(index);
    }

    /// <summary>The end of the leader's barrel, in the world.</summary>
    public Vector3 LeaderMuzzle => leaderVisual.TransformPoint(LEADER_MUZZLE_OFFSET);

    /// <summary>At the leader, whose shot it is, and at one of the riflemen firing along.</summary>
    public void TriggerMuzzleFlash()
    {
        CombatFx.MuzzleFlash(leaderVisual, LEADER_MUZZLE_OFFSET);
        if (visualSurvivors.Count == 0) return;

        // Spawns share this generator, so dropping the call would change which game every swarm seed plays.
        lastShooter = Random.Range(0, visualSurvivors.Count);
        CombatFx.MuzzleFlash(riflemenVisuals[lastShooter], MUZZLE_OFFSET);
    }
}
