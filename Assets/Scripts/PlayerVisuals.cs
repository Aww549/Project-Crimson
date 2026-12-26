using UnityEngine;
using System.Collections.Generic;

public class PlayerVisuals : MonoBehaviour
{
    private static readonly Vector3 MUZZLE_OFFSET = new Vector3(0.12f, 1.09f, 1.6f);
    private static readonly Vector3 LEADER_MUZZLE_OFFSET = new Vector3(0.06f, 0.99f, 1.06f);
    // A rifleman's feet, below the origin of the visual.
    private const float RIFLEMAN_FEET = 0.625f;
    private const float LEADER_FEET = 0.5f;
    /// <summary>Which of the two leaders is played, until players can choose.</summary>
    public const bool IS_LEADER_FEMALE = true;
    // Background shots, from riflemen who are not the one the game shows firing.
    private const float TRACERS_PER_RIFLE = 0.45f;
    private const float MAX_TRACERS_PER_SECOND = 6f;
    // How many extra rifles it takes until the next soldier joins. In between, those who are there fire faster.
    private static readonly int[] JOINS_AT = { 1, 3, 6, 10, 15 };
    private const float TRACER_RANGE = 22f;
    private const float MAX_LEAN = 12f;
    private const float LEAN_SPEED = 160f;
    private const float BRACE_SPEED = 4f; // Settles into a stand in a quarter of a second.
    private static readonly int ROAD_SCROLL_DIST = Shader.PropertyToID("_RoadScrollDist");
    private static readonly int SQUAD_POSE = Shader.PropertyToID("_SquadPose");

    [Header("Visual Settings")]
    public GameObject survivorPrefab;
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
    private int rifles;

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
        BuildArms();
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
        ShowPistol();
        if (IsBoarding) ShowBoarding();
        else ShowLean();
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

    // The ride home
    #region
    private const float RUN_SPEED = 5.6f, CLIMB_FROM = 1.4f, LONGEST_WAIT = 0.35f;
    private HeroArms arms;
    private Mesh armless;
    private float stepLength, bob;
    private Transform vehicle;
    private Vector3 door;
    private float boardingTime;
    private int aboard;

    public bool IsBoarding => vehicle != null;

    /// <summary>From 0, ready to fire, to 1, with every weapon pointed at the road, and the hero's own up beside the head.</summary>
    public float Lowered { get; set; }
    public bool IsAboard => IsBoarding && aboard == leaning.Count;

    /// <summary>How far behind the leader the last row stands.</summary>
    public float StartingDepth
    {
        get
        {
            int count = GameDataManager.Instance != null ? SanctuaryRules.StartingRiflemen(GameDataManager.Instance.gameData.combatTrainingLevel) - 1 : 0;
            int rows = (SoldiersFor(count) + survivorsPerRow - 1) / survivorsPerRow;
            return rows * rowSpacing + SpecialistSquad.Instance.FormationDepth + 0.6f;
        }
    }

    /// <summary>Everyone runs to this door and is gone once inside. The door is measured from the vehicle.</summary>
    public void Board(Transform vehicle, Vector3 door)
    {
        this.vehicle = vehicle;
        this.door = door;
        boardingTime = 0f;
        aboard = 0;
    }

    private void ShowBoarding()
    {
        boardingTime += Time.deltaTime;
        Vector3 goal = vehicle.TransformPoint(door);
        aboard = 0;
        for (int i = 0; i < leaning.Count; i++)
        {
            Transform figure = leaning[i];
            if (!figure.gameObject.activeSelf)
            {
                aboard++;
                continue;
            }
            // Not all in the same instant.
            if (boardingTime < i * 0.618f % 1f * LONGEST_WAIT) continue;

            Vector3 way = goal - figure.position;
            way.y = 0f;
            float left = way.magnitude, step = RUN_SPEED * Time.deltaTime;
            if (left <= step + 0.1f)
            {
                figure.gameObject.SetActive(false);
                aboard++;
                continue;
            }
            Vector3 at = figure.position + way * (step / left);
            // The feet come up onto the floor of the vehicle over the last steps.
            float climbed = Mathf.Clamp01(1f - (left - step) / CLIMB_FROM), before = Mathf.Clamp01(1f - left / CLIMB_FROM);
            at.y = figure.position.y + door.y * (climbed - before);
            figure.SetPositionAndRotation(at, Quaternion.RotateTowards(figure.rotation, Quaternion.LookRotation(way), 720f * Time.deltaTime));
        }
    }
    #endregion

    // The arms that raise the pistol. Built up front and hidden, so the win itself creates nothing.
    private void BuildArms()
    {
        FigureLibrary library = FigureLibrary.Instance;
        FigureLibrary.HeroPieces pieces = library.Hero(Rank, IS_LEADER_FEMALE);
        armless = pieces.standing;
        var body = new GameObject("Hero").transform;
        body.SetParent(leaderVisual, false);
        body.localPosition = Vector3.down * LEADER_FEET;
        body.localScale = HeroArms.BUILD;
        arms = HeroArms.Create(body, pieces, library.heroMaterial);
        arms.gameObject.SetActive(false);
        Material walking = leaderVisual.GetComponent<MeshRenderer>().sharedMaterial;
        stepLength = walking.GetFloat("_StepLength");
        bob = walking.GetFloat("_Bob");
    }

    private void ShowPistol()
    {
        if (Lowered <= 0f) return;
        if (!arms.gameObject.activeSelf)
        {
            arms.gameObject.SetActive(true);
            leaderVisual.GetComponent<MeshFilter>().sharedMesh = armless;
        }
        arms.Show(HeroArms.Between(HeroArms.AIMED, HeroArms.RAISED, Mathf.SmoothStep(0f, 1f, Lowered)));
        // The rise of every step, as ApplyWalk in Stylized.hlsl gives it to the body.
        float road = transform.position.z, travelled = road + (leaderVisual.position.z - road) * 1.3f;
        arms.transform.localPosition = Vector3.up * (Mathf.Abs(Mathf.Cos(travelled * Mathf.PI / stepLength)) * bob * stride / HeroArms.BUILD.y);
    }

    private void ShowTracers()
    {
        int count = visualSurvivors.Count;
        if (count == 0 || RunManager.Instance == null || RunManager.Instance.State != RunState.Running) return;

        nextTracer -= Time.deltaTime;
        if (nextTracer > 0f) return;
        // Uneven gaps, so it never sounds out a rhythm of its own.
        nextTracer = Mathf.Lerp(0.6f, 1.4f, (float)random.NextDouble()) / Mathf.Min(rifles * TRACERS_PER_RIFLE, MAX_TRACERS_PER_SECOND);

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
        if (IsBoarding) share = 1f; // Whoever still stands takes a step in place.
        stride = Mathf.MoveTowards(stride, share, BRACE_SPEED * Time.deltaTime);
        Shader.SetGlobalFloat(ROAD_SCROLL_DIST, z);
        Shader.SetGlobalVector(SQUAD_POSE, new Vector4(stride, Lowered, 0f, 0f));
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
        // Built under an inactive parent, so nobody is seen before they join.
        var factory = new GameObject("RiflemenFactory");
        factory.SetActive(false);

        riflemen = new GameObject[JOINS_AT.Length];
        riflemenVisuals = new Transform[riflemen.Length];
        visualSurvivors.Capacity = riflemen.Length;
        leaning.Capacity = leaning.Count + riflemen.Length;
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

    // Off the grid and a little turned, so nobody stands in a line.
    private void Place(Transform visual, int index)
    {
        SquadFormation.Spot spot = SpotOf(index);
        Vector3 offset = (spot.position - FormationPosition(index)) / visual.parent.localScale.x;
        offset.y = RIFLEMAN_FEET * (spot.height - 1f);
        visual.localPosition = offset;
        visual.localScale = Vector3.one * spot.height;
    }
#endif

    // A simple grid behind the player, and behind the Specialists if there are any.
    private Vector3 FormationPosition(int index)
    {
        int rowIndex = index / survivorsPerRow;
        int columnIndex = index % survivorsPerRow;
        float xPos = (columnIndex - (survivorsPerRow - 1) * 0.5f) * positionSpacing;
        float zPos = -(rowIndex + 1) * rowSpacing - SpecialistSquad.Instance.FormationDepth;
        return new Vector3(xPos, 0, zPos);
    }

    /// <summary>How many soldiers are seen. Firepower counts every rifle, this does not.</summary>
    public int Soldiers => visualSurvivors.Count;

    private static int SoldiersFor(int rifles)
    {
        int soldiers = 0;
        while (soldiers < JOINS_AT.Length && rifles >= JOINS_AT[soldiers]) soldiers++;
        return soldiers;
    }

    /// <summary>One more rifle. Now and then somebody comes with it.</summary>
    public void AddVisualSurvivor()
    {
        rifles++;
        if (SoldiersFor(rifles) <= visualSurvivors.Count) return;

        int index = visualSurvivors.Count;
        GameObject rifleman = riflemen[index];
        visualSurvivors.Add(rifleman.transform);
        Transform visual = riflemenVisuals[index];
#if SWARM_SIM
        AddLeaning(visual);
#else
        AddLeaning(visual, SpotOf(index).yaw);
#endif
        rifleman.transform.localPosition = FormationPosition(index);
        rifleman.SetActive(true);
    }

    /// <summary>The end of the leader's barrel, in the world.</summary>
    public Vector3 LeaderMuzzle => leaderVisual.TransformPoint(LEADER_MUZZLE_OFFSET);

    /// <summary>At the leader, whose shot it is, and at one of the riflemen firing along.</summary>
    public void TriggerMuzzleFlash()
    {
        CombatFx.MuzzleFlash(leaderVisual, LEADER_MUZZLE_OFFSET);
        if (visualSurvivors.Count == 0) return;

        lastShooter = random.Next(visualSurvivors.Count);
        CombatFx.MuzzleFlash(riflemenVisuals[lastShooter], MUZZLE_OFFSET);
    }
}
