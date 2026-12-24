using UnityEngine;
using System.Collections.Generic;

public class PlayerVisuals : MonoBehaviour
{
    private static readonly Vector3 MUZZLE_OFFSET = new Vector3(0.12f, 1.09f, 1.6f);
    private static readonly Vector3 LEADER_MUZZLE_OFFSET = new Vector3(0f, 0.6f, 1f);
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
    private float lean;
    private float stride;
    private float lastZ;

    void Awake()
    {
        AddLeaning(leaderVisual);
    }

    /// <summary>Tilts this visual into lane changes, around its own origin.</summary>
    public void AddLeaning(Transform visual)
    {
        leaning.Add(visual);
    }

#if !SWARM_SIM
    void LateUpdate()
    {
        ShowWalk();
        ShowLean();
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
        Quaternion rotation = Quaternion.Euler(0f, 0f, lean);
        foreach (Transform visual in leaning) visual.localRotation = rotation;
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
        for (int i = 0; i < riflemen.Length; i++)
        {
            riflemen[i] = Instantiate(survivorPrefab, factory.transform);
            riflemen[i].SetActive(false);
            riflemen[i].transform.SetParent(transform, false);
            riflemenVisuals[i] = riflemen[i].transform.Find("Visual");
        }
        Destroy(factory);
    }

    // Simple grid formation behind the player, and behind the Specialists if there are any.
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
        visual.localRotation = Quaternion.Euler(0f, 0f, lean);
        AddLeaning(visual);
        // In this order: where a collider first appears also decides the order of physics callbacks.
        rifleman.SetActive(true);
        rifleman.transform.localPosition = FormationPosition(index);
    }

    public void TriggerMuzzleFlash()
    {
        if (visualSurvivors.Count == 0)
        {
            CombatFx.MuzzleFlash(transform, LEADER_MUZZLE_OFFSET);
            return;
        }

        // Spawns share this generator, so dropping the call would change which game every swarm seed plays.
        Transform shooter = visualSurvivors[Random.Range(0, visualSurvivors.Count)];
        CombatFx.MuzzleFlash(shooter, MUZZLE_OFFSET);
    }
}
