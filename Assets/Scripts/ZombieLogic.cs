using UnityEngine;

public enum ZombieArchetype { Shambler, Runner, Heavy }

/// <summary>Every zombie on the highway. Archetypes differ only by the values on their prefab.</summary>
[RequireComponent(typeof(Rigidbody))]
public class ZombieLogic : MonoBehaviour
{
    public ZombieArchetype archetype;

    [Header("Stats")]
    [Tooltip("Starting health, before the wave's multiplier.")]
    public float health = 50f;
    public float moveSpeed = 1f;

    [Header("Activation")]
    [Tooltip("Stands still until the squad is this close along the road.")]
    public float activationDistance = 30f;

    private Rigidbody rb;
    private float currentHealth;
    private bool isActivated;
    private bool isDead;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Runs on every spawn, because zombies are pooled.
    void OnEnable()
    {
        currentHealth = health;
        isActivated = false;
        isDead = false;
        rb.linearVelocity = Vector3.zero;
    }

    public void SetHealthMultiplier(float multiplier)
    {
        currentHealth = health * multiplier;
    }

    void FixedUpdate()
    {
        if (isActivated || PlayerManager.Instance == null) return;

        if (transform.position.z - PlayerManager.Instance.transform.position.z < activationDistance)
        {
            isActivated = true;
            rb.linearVelocity = Vector3.back * moveSpeed;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (isDead || !other.TryGetComponent(out PlayerManager player)) return;

        if (player.shieldCount > 0)
        {
            player.UseShield();
            Die();
        }
        else
        {
            RunManager.Instance.EndRun(false);
        }
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        if (currentHealth <= 0f) Die();
    }

    private void Die()
    {
        isDead = true;
        if (PlayerManager.Instance != null) PlayerManager.Instance.zombiesKilled++;
        PoolManager.Release(gameObject);
    }
}
