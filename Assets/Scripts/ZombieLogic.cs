using System.Collections.Generic;
using UnityEngine;

public enum ZombieArchetype { Shambler, Runner, Heavy }

/// <summary>
/// Every zombie on the highway. Archetypes differ only by the values on their prefab.
/// Whichever lane it is in, a zombie that gets close enough breaks lane and lunges at the squad.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class ZombieLogic : MonoBehaviour
{
    private enum State { Idle, Advancing, Lunging, Gone }

    private const float LUNGE_CUE_DURATION = 0.2f;
    private static readonly Color LUNGE_COLOR = new Color(1f, 0.9f, 0.1f);

    /// <summary>Every zombie on the road, for Specialist targeting. Killing one removes it from the list.</summary>
    public static readonly List<ZombieLogic> Active = new List<ZombieLogic>();

    public ZombieArchetype archetype;

    [Header("Stats")]
    [Tooltip("Starting health, before the wave's multiplier.")]
    public float health = 50f;
    public float moveSpeed = 1f;
    [Tooltip("Squad HP lost when this zombie makes contact.")]
    public int contactDamage = 20;

    [Header("Activation")]
    [Tooltip("Stands still until the squad is this close along the road.")]
    public float activationDistance = 40f;

    [Header("Swarm Convergence")]
    [Tooltip("Breaks lane and lunges once the squad is this close along the road.")]
    public float lungeDistance = 9f;
    [Tooltip("Closing speed relative to the squad, so it cannot be outrun.")]
    public float lungeSpeed = 9f;

    [SerializeField] private HitFlash hitFlash;

    private Rigidbody rb;
    private State state;
    private float currentHealth;
    private float squadSpeed;
    private HelplessSurvivorPickup guardedRescue;

    public float Health => currentHealth;
    public bool IsLunging => state == State.Lunging;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Runs on every spawn, because zombies are pooled.
    void OnEnable()
    {
        currentHealth = health;
        state = State.Idle;
        guardedRescue = null;
        rb.linearVelocity = Vector3.zero;
        Active.Add(this);
    }

    void OnDisable()
    {
        Active.Remove(this);
    }

    public void SetHealthMultiplier(float multiplier)
    {
        currentHealth = health * multiplier;
    }

    /// <summary>Killing this zombie helps unlock the rescue. Letting it through loses it.</summary>
    public void Guard(HelplessSurvivorPickup rescue)
    {
        guardedRescue = rescue;
    }

    void FixedUpdate()
    {
        if (PlayerManager.Instance == null) return;

        Vector3 toSquad = PlayerManager.Instance.transform.position - rb.position;
        float distanceAhead = -toSquad.z;

        if (state == State.Idle && distanceAhead < activationDistance)
        {
            state = State.Advancing;
            rb.linearVelocity = Vector3.back * moveSpeed;
        }

        if (state == State.Advancing && distanceAhead < lungeDistance)
        {
            state = State.Lunging;
            squadSpeed = PlayerManager.Instance.GetComponent<PlayerMovement>().moveSpeed;
            hitFlash.Flash(LUNGE_COLOR, LUNGE_CUE_DURATION);
        }

        if (state == State.Lunging)
        {
            // Matching the squad's own speed first means every lane switch is chased down.
            toSquad.y = 0f;
            rb.linearVelocity = Vector3.forward * squadSpeed + toSquad.normalized * lungeSpeed;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (state == State.Gone || !other.TryGetComponent(out PlayerManager player)) return;

        // Reaching the squad is a leak, not a kill, so it earns nothing.
        Despawn();
        if (guardedRescue != null) guardedRescue.OnGuardLeaked();
        player.TakeHit(contactDamage);
    }

    public void TakeDamage(float amount)
    {
        if (state == State.Gone) return;

        currentHealth -= amount;
        if (currentHealth <= 0f)
        {
            PlayerManager.Instance.zombiesKilled++;
            Despawn();
            if (guardedRescue != null) guardedRescue.OnGuardKilled();
        }
        else
        {
            hitFlash.Flash();
        }
    }

    private void Despawn()
    {
        state = State.Gone;
        PoolManager.Release(gameObject);
    }
}
