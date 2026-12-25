using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BulletLogic : MonoBehaviour
{
    private const int EXPECTED_PIERCES = 16;

    // The streak grows out of the muzzle, then settles onto the path of the bullet it stands for.
    private const float STREAK_LENGTH = 3.2f;
    private const float STREAK_HEAD = 0.5f; // Ahead of the bullet, where its hitbox begins.
    private const float STREAK_HEIGHT = 0.7f; // Chest height, above the bullet.
    private const float SETTLE_DISTANCE = 14f;

    [Header("Stats")]
    [Tooltip("Reach is moveSpeed x lifetime.")]
    public float moveSpeed = 45f;
    public float lifetime = 1.5f;

    [Header("Look")]
    [SerializeField] private Renderer streak;
    [SerializeField] private Material normalMaterial;
    [SerializeField] private Material piercingMaterial;

    // Filled only by piercing bullets. Kept between shots so piercing never allocates.
    private readonly List<EnemyTarget> piercedEnemies = new List<EnemyTarget>(EXPECTED_PIERCES);

    private Rigidbody rb;
    private float damage;
    private bool isPiercing;
    private float despawnTime;

    // One bullet can overlap two targets in the same physics step. Only the first counts.
    private bool isSpent;
#if !SWARM_SIM
    private PlayerVisuals shooter;
    private Vector3 muzzle; // From where the bullet started.
    private float startZ;
#endif

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Runs on every shot, because bullets are pooled.
    void OnEnable()
    {
        isSpent = false;
        isPiercing = false;
        despawnTime = Time.time + lifetime;
        rb.linearVelocity = transform.forward * moveSpeed;
    }

    void OnDisable()
    {
        piercedEnemies.Clear();
    }

    public void Launch(float bulletDamage, bool piercing)
    {
        damage = bulletDamage;
        isPiercing = piercing;
        // Shared materials, so every streak still draws in one batch.
        streak.sharedMaterial = piercing ? piercingMaterial : normalMaterial;
    }

#if !SWARM_SIM
    /// <summary>Shows the shot leaving the leader's gun, wherever the bullet itself began. Only the streak moves.</summary>
    public void ShowFrom(PlayerVisuals squad)
    {
        shooter = squad;
        muzzle = squad.LeaderMuzzle - transform.position;
        startZ = transform.position.z;
        streak.enabled = false; // Until the squad has moved this frame too.
    }

    // Never behind the gun, even when the squad jumps ahead in a long frame. The mesh is one meter long, with its head at 0.
    void LateUpdate()
    {
        if (shooter == null) return;
        float settled = Mathf.SmoothStep(0f, 1f, (transform.position.z - startZ) / SETTLE_DISTANCE);
        float head = Mathf.Lerp(muzzle.z, STREAK_HEAD, settled);
        float length = Mathf.Min(transform.position.z + head - shooter.LeaderMuzzle.z, STREAK_LENGTH);
        streak.enabled = length > 0f;
        if (length <= 0f) return;
        streak.transform.localPosition = new Vector3(muzzle.x * (1f - settled), Mathf.Lerp(muzzle.y, STREAK_HEIGHT, settled), head);
        streak.transform.localScale = new Vector3(1f, 1f, length);
    }
#endif

    void Update()
    {
        if (Time.time >= despawnTime) Despawn();
    }
    void OnTriggerEnter(Collider other)
    {
        if (isSpent) return;

        if (other.TryGetComponent(out EnemyTarget enemy))
        {
            if (isPiercing)
            {
                if (piercedEnemies.Contains(enemy)) return;
                piercedEnemies.Add(enemy);
            }

            enemy.TakeDamage(damage);
            if (!isPiercing) Despawn();
        }
        else if (other.TryGetComponent(out Gate gate) && gate.BlocksBullets)
        {
            // Shootable gates stop every bullet, piercing or not.
            gate.TakeHit(damage);
            Despawn();
        }
    }

    private void Despawn()
    {
        isSpent = true;
        PoolManager.Release(gameObject);
    }
}
