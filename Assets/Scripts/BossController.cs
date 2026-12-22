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
    private const float SUPPORT_DISTANCE = 45f;
    private const float SUPPORT_HEALTH_PER_CYCLE = 0.2f;

    private const float WARNING_SCALE_PER_CYCLE = 0.88f;
    private const float MIN_WARNING_TIME = 0.7f;

    private const float ARMORED_DAMAGE = 0.3f;
    private const float VULNERABLE_DAMAGE = 1.5f;
    private static readonly Color VULNERABLE_COLOR = new Color(1f, 0.9f, 0.25f);
    private static readonly Color BARRICADED_COLOR = new Color(0.4f, 0.5f, 0.6f);

    public string displayName = "BOSS";
    [SerializeField] private float maxHealth = 2000f;
    [SerializeField] private float vulnerableTime = 5f;
    [SerializeField] private BossAttack attack;
    [Tooltip("Sent down the lane the boss is not in. The last entry grows by one every cycle.")]
    [SerializeField] private List<LaneSpawn> support = new List<LaneSpawn>();

    [Header("References")]
    [SerializeField] private HitFlash hitFlash;
    [SerializeField] private HitPunch hitPunch;
    [Tooltip("Only for a boss with a barricade.")]
    [SerializeField] private GameObject barricadeVisual;

    private State state;
    private float stateTime;
    private float stateDuration;
    private int batchesSent;
    private int lane;
    private float currentHealth;
    private float barricadeHealth;
    private float barricadeMaxHealth;
    private float supportHealth;
    private Spawner spawner;
    private UIManager ui;

    /// <summary>How many full cycles are behind it. Starts at 0.</summary>
    public int Cycle { get; private set; }
    public Transform Squad { get; private set; }
    public float LaneWidth { get; private set; }
    public int SquadLane => Squad.position.x < 0f ? 0 : 1;
    public bool HasBarricade => barricadeHealth > 0f;
    public bool IsVulnerable => state == State.Vulnerable;
    public override float Health => currentHealth;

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
        SetState(State.Entering, ENTRY_TIME);
        transform.position = new Vector3(LaneX(lane), transform.position.y, Squad.position.z + ENTRY_DISTANCE);
        ui.ShowBoss(displayName);
        ShowCondition();
    }

    /// <summary>Clears the attack in progress. Called by the RunManager however the run ends.</summary>
    public void StopFight()
    {
        attack.Cancel();
    }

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
                if (attack.Tick(this)) StartVulnerable();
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
        ShowCondition();
    }

    // Always the lane it is not in: zombies never walk through it, and the squad must choose what to shoot.
    private void SendBatch()
    {
        batchesSent++;
        lane = 1 - lane;
        float health = supportHealth * (1f + Cycle * SUPPORT_HEALTH_PER_CYCLE);
        spawner.SpawnSupport(support, Cycle, 1 - lane, SUPPORT_DISTANCE, health);
    }

    private void StartAttack()
    {
        SetState(State.Attacking, 0f);
        attack.Begin(this);
        ShowCondition();
    }

    private void StartVulnerable()
    {
        SetState(State.Vulnerable, vulnerableTime * attack.VulnerableScale);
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

    /// <summary>A barricade takes full damage and soaks up everything until it breaks.</summary>
    public override void TakeDamage(float amount, bool isBigHit = false)
    {
        if (state == State.Dead) return;

        hitFlash.Flash();
        hitPunch.Punch();
        AudioManager.Play(HasBarricade ? SoundId.GateHit : SoundId.HeavyThud);
        if (HasBarricade)
        {
            CombatFx.BossHit(this, amount, isBigHit);
            barricadeHealth -= amount;
            if (HasBarricade) ShowCondition();
            else
            {
                AudioManager.Play(SoundId.GateBreak);
                DropBarricade();
            }
            return;
        }

        float dealt = amount * (IsVulnerable ? VULNERABLE_DAMAGE : ARMORED_DAMAGE);
        currentHealth -= dealt;
        CombatFx.BossHit(this, dealt, isBigHit || IsVulnerable);
        ShowCondition();
        if (currentHealth <= 0f) Die();
    }

    private void Die()
    {
        state = State.Dead;
        gameObject.SetActive(false);
        AudioManager.Play(SoundId.GrenadeBlast);
        RunManager.Instance.EndRun(true);
    }

    // The body and the bar always show the same thing. HitFlash returns to this color after every hit.
    private void ShowCondition()
    {
        if (HasBarricade) hitFlash.SetRestColor(BARRICADED_COLOR);
        else if (IsVulnerable) hitFlash.SetRestColor(VULNERABLE_COLOR);
        else hitFlash.SetRestColor(null);

        BossBarState bar = HasBarricade ? BossBarState.Barricaded : IsVulnerable ? BossBarState.Vulnerable : BossBarState.Armored;
        // While the barricade stands, the bar shows that instead, so breaking it reads as progress.
        ui.UpdateBoss(HasBarricade ? barricadeHealth / barricadeMaxHealth : currentHealth / maxHealth, bar);
    }
    #endregion
}