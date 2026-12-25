using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A canister in flight, then the pool it leaves on the road. The landing spot is marked from the start.
/// Hits the squad once, and is recycled by the CleanupCrew like everything else on the road.
/// </summary>
public class LaneHazard : MonoBehaviour
{
    /// <summary>Length of the pool along the road. Matches the prefab.</summary>
    public const float LENGTH = 6f;

    private const float FLIGHT_TIME = 0.7f;
    private const float ARC_HEIGHT = 5f;

    private static readonly List<LaneHazard> active = new List<LaneHazard>();

    /// <summary>Every canister and pool on the road. Each stands where it lands, even in flight.</summary>
    public static IReadOnlyList<LaneHazard> Active => active;

    [SerializeField] private Transform canister;
    [SerializeField] private GameObject marker;
    [Tooltip("Grows over the marker until it lands. Only for show.")]
    [SerializeField] private Transform closing;
    [SerializeField] private GameObject pool;
    [SerializeField] private Collider hitCollider;
    [SerializeField] private int damage = 30;

    private Vector3 start;
    private float flightTime;
    private bool hasLanded;
    private bool hasHit;

    void OnEnable()
    {
        active.Add(this);
    }

    void OnDisable()
    {
        active.Remove(this);
    }

    /// <summary>Returns every canister and pool on the road to the object pool.</summary>
    public static void ReleaseAll()
    {
        // Backwards, because releasing one takes it off the list.
        for (int i = active.Count - 1; i >= 0; i--) PoolManager.Release(active[i].gameObject);
    }

    /// <summary>False if a pool in either lane is too near this spot for the squad to weave between the two.</summary>
    public static bool HasRoomAt(float z, float gap)
    {
        foreach (LaneHazard hazard in active)
        {
            if (Mathf.Abs(hazard.transform.position.z - z) < gap) return false;
        }
        return true;
    }

    public void Launch(Vector3 from)
    {
        start = from;
        flightTime = 0f;
        hasHit = false;
        SetLanded(false);
        canister.position = from;
#if !SWARM_SIM
        if (closing != null) closing.localScale = new Vector3(0f, 1f, 0f);
#endif
    }

    void Update()
    {
        if (hasLanded) return;

        flightTime += Time.deltaTime;
        float progress = flightTime / FLIGHT_TIME;
        if (progress >= 1f)
        {
            SetLanded(true);
            AudioManager.Play(SoundId.HeavyThud);
            return;
        }
#if !SWARM_SIM
        if (closing != null) closing.localScale = new Vector3(progress, 1f, progress);
#endif
        canister.position = Vector3.Lerp(start, transform.position, progress) + Vector3.up * (ARC_HEIGHT * Mathf.Sin(progress * Mathf.PI));
    }

    // The collider stays on after a hit, because the CleanupCrew needs it.
    void OnTriggerEnter(Collider other)
    {
        if (hasHit || !other.TryGetComponent(out PlayerManager player)) return;
        hasHit = true;
#if SWARM_SIM
        // Before a boss arrives, only Spitters leave pools.
        SwarmTelemetry.NextHit = RunManager.Instance.IsBossFight ? HitSource.Hazard : HitSource.Spitter;
#endif
        player.TakeHit(damage);
    }

    private void SetLanded(bool landed)
    {
        hasLanded = landed;
        hitCollider.enabled = landed;
        canister.gameObject.SetActive(!landed);
        marker.SetActive(!landed);
        pool.SetActive(landed);
    }
}