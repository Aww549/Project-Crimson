using UnityEngine;

/// <summary>
/// Makes a zombie spit pools into the lane the squad is in, well ahead of it. Holds its fire when a pool would
/// leave no way through, or once the squad is too close to read a new one.
/// </summary>
[RequireComponent(typeof(ZombieLogic))]
public class Spitter : MonoBehaviour
{
    private const float FIRST_SPIT = 0.5f;
    private const float INTERVAL = 2.4f;
    // It walks out of the mist long before it spits.
    private const float RANGE = 60f;
    // At 9.25 units a second, the squad has over two seconds to leave the lane.
    private const float LEAD_DISTANCE = 24f;
    // It never spits at its own feet.
    private const float CLEARANCE = 5f;
    // The same gap a boss leaves between its pools.
    private const float POOL_GAP = 12f;
    private const float MOUTH_HEIGHT = 0.8f;

    [SerializeField] private ZombieLogic zombie;
    [SerializeField] private GameObject poolPrefab;

    private PlayerMovement squad;
    private float cooldown;

    // Runs on every spawn, because zombies are pooled.
    void OnEnable()
    {
        cooldown = FIRST_SPIT;
    }

    void Update()
    {
        if (!zombie.IsAdvancing || RunManager.Instance.State != RunState.Running) return;

        if (squad == null) squad = PlayerManager.Instance.GetComponent<PlayerMovement>();
        if (transform.position.z - squad.transform.position.z > RANGE) return;

        cooldown -= Time.deltaTime;
        if (cooldown > 0f) return;

        float z = squad.transform.position.z + LEAD_DISTANCE;
        if (z > transform.position.z - CLEARANCE || !LaneHazard.HasRoomAt(z, POOL_GAP)) return;

        cooldown = INTERVAL;
        GameObject pool = PoolManager.Instance.Spawn(poolPrefab, new Vector3(squad.LaneX, 0f, z), Quaternion.identity);
        pool.GetComponent<LaneHazard>().Launch(transform.position + Vector3.up * MOUTH_HEIGHT);
        AudioManager.Play(SoundId.Spit);
    }
}
