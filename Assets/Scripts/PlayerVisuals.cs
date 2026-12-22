using UnityEngine;
using System.Collections.Generic;

public class PlayerVisuals : MonoBehaviour
{
    private static readonly Vector3 MUZZLE_OFFSET = new Vector3(0f, 1.5f, 1f);
    private static readonly Vector3 LEADER_MUZZLE_OFFSET = new Vector3(0f, 0.6f, 1f);
    private const float MAX_LEAN = 12f;
    private const float LEAN_SPEED = 160f;

    [Header("Visual Settings")]
    public GameObject survivorPrefab;
    public int maxVisualSurvivors = 20;
    [SerializeField] private Transform leaderVisual;
    [SerializeField] private PlayerMovement movement;

    [Header("Formation Settings")]
    public int survivorsPerRow = 5;
    public float rowSpacing = 2.0f;
    public float positionSpacing = 1.5f;

    private readonly List<Transform> visualSurvivors = new List<Transform>();

    // Visuals only, because leaning a whole unit would tilt its hitbox and the fire point with it.
    private readonly List<Transform> leaning = new List<Transform>();
    private float lean;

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
    // Most while the other lane is still far away, and upright again on arrival.
    void LateUpdate()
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

    public void AddVisualSurvivor()
    {
        if (visualSurvivors.Count >= maxVisualSurvivors)
        {
            return;
        }

        int currentCount = visualSurvivors.Count;
        int rowIndex = currentCount / survivorsPerRow;
        int columnIndex = currentCount % survivorsPerRow;

        // Simple grid formation behind the player, and behind the Specialists if there are any.
        float xPos = (columnIndex - (survivorsPerRow - 1) * 0.5f) * positionSpacing;
        float zPos = -(rowIndex + 1) * rowSpacing - SpecialistSquad.Instance.FormationDepth;

        // Spawn the survivor as a child of this object.
        GameObject newSurvivor = Instantiate(survivorPrefab, transform);
        newSurvivor.transform.localPosition = new Vector3(xPos, 0, zPos);

        visualSurvivors.Add(newSurvivor.transform);
        Transform visual = newSurvivor.transform.Find("Visual");
        visual.localRotation = Quaternion.Euler(0f, 0f, lean);
        AddLeaning(visual);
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
