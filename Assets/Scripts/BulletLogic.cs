using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BulletLogic : MonoBehaviour
{
    private const int EXPECTED_PIERCES = 16;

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
