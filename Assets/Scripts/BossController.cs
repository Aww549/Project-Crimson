using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Every boss. Holds the road ahead of the squad and cycles through three states: an Add Phase that sends
/// zombies, the attack on its prefab, and a Vulnerable Window. Each cycle is harder than the last, so a
/// squad that cannot win will lose instead of stalling.
/// </summary>
public class BossController : EnemyTarget
{
    private enum State { Entering, Adds, Attacking, Vulnerable, Dead }

    // Inside every Specialist's range, and below the HUD.
    private const float HOLD_DISTANCE = 28f;
    private const float ENTRY_DISTANCE = 110f;
    private const float ENTRY_TIME = 2f;
    private const float LANE_CHANGE_SPEED = 9f;

    private const int BATCHES = 2;
    private const float BATCH_INTERVAL = 3.5f;
    private const float SUPPORT_DISTANCE = 51f; // About 3.6 seconds before a Shambler lunges.
    private const float SUPPORT_HEALTH_PER_CYCLE = 0.2f;

    private const float WARNING_SCALE_PER_CYCLE = 0.88f;
    private const float MIN_WARNING_TIME = 0.7f;

    // A staggered shield opens a window this long, as a fraction of a full one.
    private const float STAGGER_WINDOW = 0.6f;
    private const float VULNERABLE_DAMAGE = 1.5f;
    public const string CHANNEL_WARNING = "SHOOT TO STOP THE SCREAM!";
    // A grenade is worth this many times its damage against a channel.
    private const float BLAST_CHANNEL_DAMAGE = 3f;
    private const int NO_LANE = -1;

    public string displayName = "BOSS";
    [SerializeField] private float maxHealth = 2000f;
    [SerializeField] private float vulnerableTime = 5f;
    [Tooltip("Damage taken outside a Vulnerable Window, as a fraction.")]
    [SerializeField] private float armoredDamage = 0.3f;
    [Tooltip("Health fractions, highest first, where the next phase starts. Empty for a boss with one phase.")]
    [SerializeField] private float[] phaseStarts = new float[0];
    [SerializeField] private BossAttack attack;
    [Tooltip("Sent down the lane the boss is not in. The last entry grows by one every cycle.")]
    [SerializeField] private List<LaneSpawn> support = new List<LaneSpawn>();

    [Header("References")]
    [SerializeField] private HitFlash hitFlash;
    [SerializeField] private HitPunch hitPunch;
    [Tooltip("Only for a boss with a barricade.")]
    [SerializeField] private GameObject barricadeVisual;
    [Tooltip("Only for a pair: the second body, which holds the other lane.")]
    [SerializeField] private BossPartner partner;
    [Tooltip("Only for a pair: this body's shield.")]
    [SerializeField] private GameObject shieldVisual;

    private State state;
    private float stateTime;
    private float stateDuration;
    private int batchesSent;
    private int lane;
    private float currentHealth;
    private float barricadeHealth;
    private float barricadeMaxHealth;
    private float channelHealth;
    private float channelMaxHealth;
    private int nextShieldLane;
    private float supportHealth;
    private Spawner spawner;
    private UIManager ui;

    /// <summary>How many full cycles are behind it. Starts at 0.</summary>
    public int Cycle { get; private set; }
    public Transform Squad { get; private set; }
    public float LaneWidth { get; private set; }
    public int SquadLane => Squad.position.x < 0f ? 0 : 1;
    public bool HasBarricade => barricadeHealth > 0f;
    /// <summary>True until enough damage has interrupted it.</summary>
    public bool IsChanneling => channelHealth > 0f;
    public int Lane => lane;
    /// <summary>0 at first, and one more for every phaseStarts it has dropped below.</summary>
    public int Phase { get; private set; }
    /// <summary>The lane whose body takes no damage, or -1. Only a pair ever has one.</summary>
    public int ShieldedLane { get; private set; } = NO_LANE;
    public bool IsVulnerable => state == State.Vulnerable;
    public override float Health => currentHealth;
    public override bool IsBoss => true;

    public float LaneX(int index) => (index - 0.5f) * LaneWidth;

    /// <summary>Shortens a warning as the boss enrages, but never below what a player can react to.</summary>
    public float WarningTime(float baseTime)
    {
        float scale = Mathf.Pow(WARNING_SCALE_PER_CYCLE, Cycle);
        return Mathf.Max(baseTime * scale, Mathf.Min(baseTime, MIN_WARNING_TIME));
    }

    public void MoveToLane(int index)
    {
        lane = index;
    }

    /// <summary>Starts the fight. The boss drives in from the fog.</summary>
    public void BeginFight(Spawner supportSpawner, UIManager uiManager, float zombieHealthMultiplier)
    {
        spawner = supportSpawner;
        ui = uiManager;
        supportHealth = zombieHealthMultiplier;
        Squad = PlayerManager.Instance.transform;
        LaneWidth = Squad.GetComponent<PlayerMovement>().laneDistance;

        currentHealth = maxHealth;
        lane = 1 - SquadLane;
        nextShieldLane = lane;
        if (partner != null) partner.transform.localPosition = new Vector3(LaneX(1 - lane) - LaneX(lane), 0f, 0f);
        SetState(State.Entering, ENTRY_TIME);
        transform.position = new Vector3(LaneX(lane), transform.position.y, Squad.position.z + ENTRY_DISTANCE);
        ui.ShowBoss(displayName);
        ShowCondition();
    }

    /// <summary>Clears the attack in progress. Called by the RunManager however the run ends.</summary>
    public void StopFight() => CancelAttack();

    void Update()
    {
        if (RunManager.Instance.State != RunState.Running) return;

        stateTime += Time.deltaTime;
        switch (state)
        {
            case State.Entering:
                if (stateTime >= stateDuration) StartAdds();
                break;

            case State.Adds:
                if (batchesSent < BATCHES && stateTime >= batchesSent * BATCH_INTERVAL) SendBatch();
                if (stateTime >= stateDuration) StartAttack();
                break;

            case State.Attacking:
                if (attack.Tick(this)) StartVulnerable(attack.VulnerableScale);
                break;

            case State.Vulnerable:
                if (stateTime < stateDuration) break;
                Cycle++;
                StartAdds();
                break;
        }
    }

    // Late, so it holds its distance from where the squad is this frame.
    void LateUpdate()
    {
        float entry = state == State.Entering ? Mathf.SmoothStep(0f, 1f, stateTime / stateDuration) : 1f;
        Vector3 position = transform.position;
        position.x = Mathf.MoveTowards(position.x, LaneX(lane), LANE_CHANGE_SPEED * Time.deltaTime);
        position.z = Squad.position.z + Mathf.Lerp(ENTRY_DISTANCE, HOLD_DISTANCE, entry);
        transform.position = position;
    }

    // States
    #region
    private void SetState(State newState, float duration)
    {
        state = newState;
        stateTime = 0f;
        stateDuration = duration;
    }

    private void StartAdds()
    {
        batchesSent = 0;
        SetState(State.Adds, BATCHES * BATCH_INTERVAL);
        if (partner != null) ShieldLane(nextShieldLane);
        ShowCondition();
    }

    // Always the lane it is not in: zombies never walk through it, and the squad must choose what to shoot.
    // A pair fills both lanes, so theirs come from behind the shield.
    private void SendBatch()
    {
        batchesSent++;
        if (partner == null) lane = 1 - lane;
        SendSupport(support, Cycle, partner == null ? 1 - lane : ShieldedLane);
    }

    /// <summary>Sends zombies down one lane, tougher every cycle. The last entry gets the extras.</summary>
    public void SendSupport(List<LaneSpawn> spawns, int extraOnLast, int supportLane)
    {
        float health = supportHealth * (1f + Cycle * SUPPORT_HEALTH_PER_CYCLE);
        spawner.SpawnSupport(spawns, extraOnLast, supportLane, SUPPORT_DISTANCE, health);
    }

    private void StartAttack()
    {
        SetState(State.Attacking, 0f);
        attack.Begin(this);
        ShowCondition();
    }

    private void CancelAttack()
    {
        attack.Cancel();
        StopChannel();
    }

    private void StartVulnerable(float scale)
    {
        SetState(State.Vulnerable, vulnerableTime * scale);
        if (partner != null) ShieldLane(NO_LANE);
        ShowCondition();
    }
    #endregion

    // Damage
    #region
    public void RaiseBarricade(float health)
    {
        barricadeHealth = barricadeMaxHealth = health;
        barricadeVisual.SetActive(true);
        ShowCondition();
    }

    public void DropBarricade()
    {
        barricadeHealth = 0f;
        barricadeVisual.SetActive(false);
        ShowCondition();
    }

    /// <summary>Starts a cast that this much damage interrupts. The boss bar shows what is left to deal.</summary>
    public void StartChannel(float interruptDamage)
    {
        channelHealth = channelMaxHealth = interruptDamage;
        ui.ShowBossWarning(CHANNEL_WARNING);
        ShowCondition();
    }

    /// <summary>Ends the cast, whether it was interrupted or not.</summary>
    public void StopChannel()
    {
        if (channelMaxHealth == 0f) return;
        channelHealth = channelMaxHealth = 0f;
        ui.ShowBossWarning(null);
        ShowCondition();
    }

    /// <summary>Puts the pair's shield in one lane, or takes it down with -1.</summary>
    public void ShieldLane(int index)
    {
        ShieldedLane = index;
        // It comes back where it last was, which is the lane the squad has learned to leave.
        if (index != NO_LANE) nextShieldLane = index;
        ShowShield(lane, ShieldedLane == lane);
        ShowShield(1 - lane, ShieldedLane == 1 - lane);
        ShowCondition();
    }

    /// <summary>Only for show. ShieldLane decides who is protected.</summary>
    public void ShowShield(int index, bool isShown) => (index == lane ? shieldVisual : partner.ShieldVisual).SetActive(isShown);

    public override void TakeDamage(float amount, bool isBigHit = false) => TakeHit(this, lane, hitFlash, hitPunch, amount, isBigHit, false);

    public override void TakeBlast(float damage) => TakeHit(this, lane, hitFlash, hitPunch, damage, true, true);

    /// <summary>The second body was hit. Both share one health bar.</summary>
    public void TakePartnerHit(HitFlash flash, HitPunch punch, float amount, bool isBigHit, bool isBlast)
    {
        TakeHit(partner, 1 - lane, flash, punch, amount, isBigHit, isBlast);
    }

    // A barricade takes full damage and soaks up everything until it breaks.
    private void TakeHit(EnemyTarget body, int bodyLane, HitFlash flash, HitPunch punch, float amount, bool isBigHit, bool isBlast)
    {
        if (state == State.Dead) return;

        // Steel flashes and sparks. Flesh bleeds, further down.
        if (HasBarricade || bodyLane == ShieldedLane)
        {
            flash.Flash();
            CombatFx.BossSparks(body);
        }
        punch.Punch();
        if (bodyLane == ShieldedLane)
        {
            if (!isBlast)
            {
                AudioManager.Play(SoundId.GateHit);
                CombatFx.BossBlocked(body);
                return;
            }
            Stagger();
        }
        AudioManager.Play(HasBarricade ? SoundId.GateHit : SoundId.HeavyThud);
        if (HasBarricade)
        {
            CombatFx.BossHit(body, amount, isBigHit);
            barricadeHealth -= amount;
            if (HasBarricade) ShowCondition();
            else
            {
                AudioManager.Play(SoundId.GateBreak);
                DropBarricade();
            }
            return;
        }

        if (IsChanneling)
        {
            channelHealth -= isBlast ? amount * BLAST_CHANNEL_DAMAGE : amount;
            if (!IsChanneling) ui.ShowBossWarning(null);
        }

        float dealt = amount * (IsVulnerable ? VULNERABLE_DAMAGE : armoredDamage);
        currentHealth -= dealt;
        CombatFx.BossHit(body, dealt, isBigHit || IsVulnerable);
        CombatFx.BossBlood(body, isBigHit || IsVulnerable, currentHealth <= 0f);
        if (Phase < phaseStarts.Length && currentHealth <= phaseStarts[Phase] * maxHealth) StartNextPhase();
        ShowCondition();
        if (currentHealth <= 0f) Die();
    }

    // A grenade on the shield. Whatever the pair was doing stops, and both are open for a while.
    private void Stagger()
    {
        CancelAttack();
        AudioManager.Play(SoundId.GateBreak);
        StartVulnerable(STAGGER_WINDOW);
    }

    // Health stops at the edge of the phase, so one big hit cannot skip it.
    private void StartNextPhase()
    {
        currentHealth = phaseStarts[Phase] * maxHealth;
        Phase++;
        CancelAttack();
        AudioManager.Play(SoundId.Scream);
        CombatFx.ScreamBlast(transform);
        StartVulnerable(1f);
    }

    private void Die()
    {
        state = State.Dead;
        gameObject.SetActive(false);
        AudioManager.Play(SoundId.GrenadeBlast);
        RunManager.Instance.EndRun(true);
    }

    // The body and the bar always show the same thing. HitFlash returns to this look after every hit.
    private void ShowCondition()
    {
        hitFlash.SetRest(RestState(lane));
        if (partner != null) partner.HitFlash.SetRest(RestState(1 - lane));

        // While a barricade stands or a cast can be stopped, the bar shows that instead, so breaking it reads as progress.
        if (HasBarricade) ui.UpdateBoss(barricadeHealth / barricadeMaxHealth, BossBarState.Barricaded);
        else if (IsChanneling) ui.UpdateBoss(channelHealth / channelMaxHealth, BossBarState.Channeling);
        else ui.UpdateBoss(currentHealth / maxHealth, IsVulnerable ? BossBarState.Vulnerable : BossBarState.Armored);
    }

    private FlashState RestState(int bodyLane)
    {
        if (HasBarricade || bodyLane == ShieldedLane) return FlashState.Barricaded;
        if (IsVulnerable) return FlashState.Vulnerable;
        return IsChanneling ? FlashState.Channeling : FlashState.None;
    }
    #endregion
}