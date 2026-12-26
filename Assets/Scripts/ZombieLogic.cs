using System;
using UnityEngine;

/// <summary>Append only: prefabs store these as numbers.</summary>
public enum ZombieArchetype { Shambler, Runner, Heavy, Spitter }

/// <summary>
/// Every zombie on the highway. Archetypes differ only by the values on their prefab.
/// Whichever lane it is in, a zombie that gets close enough breaks lane and lunges at the squad.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class ZombieLogic : EnemyTarget
{
    private enum State { Idle, Advancing, Lunging, Gone }

    private const float LUNGE_CUE_DURATION = 0.2f;
    private const float WOUND_HEIGHT = 0.3f;
    private const float HEAVY_SIZE = 1.5f;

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
    [SerializeField] private HitPunch hitPunch;
    [Tooltip("Heavies only.")]
    [SerializeField] private EnemyHealthBar healthBar;

    private Rigidbody rb;
    private State state;
    private float currentHealth;
    private float fullHealth;
    private float squadSpeed;
    private float wakeDistance;
    private HelplessSurvivorPickup guardedRescue;
    private bool isCrossing; // Its lunge began in the lane the squad was not in.

    /// <summary>Raised when a zombie from the other lane reaches the squad.</summary>
    public static event Action CrossedOver;

    public override float Health => currentHealth;
    public override bool IsLunging => state == State.Lunging;
    /// <summary>Awake, and not yet close enough to lunge.</summary>
    public bool IsAdvancing => state == State.Advancing;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Runs on every spawn, because zombies are pooled.
    protected override void OnEnable()
    {
        base.OnEnable();
        SetHealthMultiplier(1f);
        wakeDistance = activationDistance;
        state = State.Idle;
        guardedRescue = null;
        isCrossing = false;
        rb.linearVelocity = Vector3.zero;
    }

    public void SetHealthMultiplier(float multiplier)
    {
        currentHealth = fullHealth = health * multiplier;
        if (healthBar != null) healthBar.Show(1f);
    }

    /// <summary>Lets this one sleep longer than its kind, because something stands in its way.</summary>
    public void WakeAt(float distance) => wakeDistance = distance;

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

        if (state == State.Idle && distanceAhead < wakeDistance)
        {
            state = State.Advancing;
            rb.linearVelocity = Vector3.back * moveSpeed;
        }

        if (state == State.Advancing && distanceAhead < lungeDistance)
        {
            state = State.Lunging;
            var squad = PlayerManager.Instance.GetComponent<PlayerMovement>();
            squadSpeed = squad.moveSpeed;
            isCrossing = Mathf.Abs(rb.position.x - squad.LaneX) > squad.laneDistance * 0.5f;
            hitFlash.Flash(FlashState.Lunge, LUNGE_CUE_DURATION);
        }

        if (state == State.Lunging)
        {
            if (PlayerManager.Instance.shieldCount > 0 && ShieldWall.Stops(-toSquad))
            {
                Reach(PlayerManager.Instance);
                return;
            }

            // Matching the squad's own speed first means every lane switch is chased down.
            toSquad.y = 0f;
            rb.linearVelocity = Vector3.forward * squadSpeed + toSquad.normalized * lungeSpeed;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (state != State.Gone && other.TryGetComponent(out PlayerManager player)) Reach(player);
    }

    // The squad itself, or the shield ahead of it.
    private void Reach(PlayerManager player)
    {
        // Reaching the squad is a leak, not a kill, so it earns nothing.
        Despawn();
        if (guardedRescue != null) guardedRescue.OnGuardLeaked();
#if SWARM_SIM
        SwarmTelemetry.NextHit = SwarmTelemetry.SourceOf(archetype);
#endif
        player.TakeHit(contactDamage);
        if (isCrossing) CrossedOver?.Invoke();
    }

    public override void TakeDamage(float amount, bool isBigHit = false)
    {
        if (state == State.Gone) return;

        currentHealth -= amount;
        bool isHeavy = archetype == ZombieArchetype.Heavy;
        if (isHeavy) CombatFx.HeavyHit(this, amount, isBigHit);
        CombatFx.Blood(transform.position + Vector3.up * WOUND_HEIGHT, isHeavy ? HEAVY_SIZE : 1f, isBigHit, currentHealth <= 0f);
        if (currentHealth <= 0f)
        {
            PlayerManager.Instance.zombiesKilled++;
            AudioManager.Play(SoundId.ZombieDeath);
            Despawn();
            if (guardedRescue != null) guardedRescue.OnGuardKilled();
        }
        else
        {
            if (healthBar != null) healthBar.Show(currentHealth / fullHealth);
#if !SWARM_SIM
            if (hitPunch != null) hitPunch.Punch();
#endif
            AudioManager.Play(isHeavy ? SoundId.HeavyThud : SoundId.ZombieHit);
        }
    }

#if !SWARM_SIM
    /// <summary>Goes down with the end of the run. Earns nothing: the run is already paid.</summary>
    public void Collapse()
    {
        if (state == State.Gone) return;
        CombatFx.Blood(transform.position + Vector3.up * WOUND_HEIGHT, archetype == ZombieArchetype.Heavy ? HEAVY_SIZE : 1f, false, true);
        Despawn();
    }
#endif

    private void Despawn()
    {
        state = State.Gone;
        PoolManager.Release(gameObject);
    }
}
