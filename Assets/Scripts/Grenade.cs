using UnityEngine;

/// <summary>
/// Arcs to a point in one lane, then hits every enemy and shootable gate in a stretch of it.
/// Anything else on the road, such as a stranded Specialist, is unharmed.
/// </summary>
public class Grenade : MonoBehaviour
{
    private const float FLIGHT_TIME = 0.35f;
    private const float ARC_HEIGHT = 3f;
    private const float BLAST_LENGTH = 10f;
    // The blast reaches farther past its target than in front of it, to catch the stack behind.
    private const float BLAST_CENTER_OFFSET = 3f;
    private const float QUERY_HEIGHT = 4f;
    // Slightly narrower than the lane, so it never reaches into the other one.
    private const float LANE_FILL = 0.8f;
    private const int GATE_HITS = 6;

    // Shared: grenades resolve one at a time, and nothing is kept between calls.
    private static readonly Collider[] hits = new Collider[64];

    [SerializeField] private GameObject blastPrefab;

    private Vector3 start;
    private Vector3 end;
    private float laneWidth;
    private float damage;
    private float flightTime;

    public void Throw(Vector3 from, Vector3 target, float laneDistance, float blastDamage)
    {
        start = from;
        end = target;
        laneWidth = laneDistance * LANE_FILL;
        damage = blastDamage;
        flightTime = 0f;
    }

    /// <summary>Finds the nearest enemy or unbroken shootable gate ahead in a lane.</summary>
    public static bool TryFindTarget(float laneX, float squadZ, float range, float laneDistance, out float targetZ)
    {
        targetZ = float.MaxValue;
        int count = Overlap(laneX, squadZ + range * 0.5f, laneDistance * LANE_FILL, range);
        for (int i = 0; i < count; i++)
        {
            bool isTarget = hits[i].TryGetComponent(out EnemyTarget _)
                || (hits[i].TryGetComponent(out Gate gate) && gate.IsShootable);
            if (isTarget) targetZ = Mathf.Min(targetZ, hits[i].transform.position.z);
        }
        return targetZ < float.MaxValue;
    }

    void Update()
    {
        flightTime += Time.deltaTime;
        float progress = flightTime / FLIGHT_TIME;
        if (progress >= 1f)
        {
            Explode();
            return;
        }
        transform.position = Vector3.Lerp(start, end, progress) + Vector3.up * (ARC_HEIGHT * Mathf.Sin(progress * Mathf.PI));
    }

    private void Explode()
    {
        float centerZ = end.z + BLAST_CENTER_OFFSET;
        int count = Overlap(end.x, centerZ, laneWidth, BLAST_LENGTH);
        for (int i = 0; i < count; i++)
        {
            if (hits[i].TryGetComponent(out EnemyTarget enemy)) enemy.TakeDamage(damage, true);
            else if (hits[i].TryGetComponent(out Gate gate) && gate.IsShootable) gate.TakeHit(damage, GATE_HITS);
        }

        GameObject blast = PoolManager.Instance.Spawn(blastPrefab, new Vector3(end.x, 0f, centerZ), Quaternion.identity);
        blast.GetComponent<PooledEffect>().Play(new Vector3(laneWidth, QUERY_HEIGHT * 0.5f, BLAST_LENGTH));
        AudioManager.Play(SoundId.GrenadeBlast);
        CombatFx.GrenadeKick();
        PoolManager.Release(gameObject);
    }

    private static int Overlap(float x, float z, float width, float length)
    {
        var center = new Vector3(x, QUERY_HEIGHT * 0.5f, z);
        var halfExtents = new Vector3(width * 0.5f, QUERY_HEIGHT * 0.5f, length * 0.5f);
        return Physics.OverlapBoxNonAlloc(center, halfExtents, hits, Quaternion.identity, Physics.AllLayers, QueryTriggerInteraction.Collide);
    }
}
