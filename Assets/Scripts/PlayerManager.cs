using UnityEngine;

/// <summary>The squad's in-run stats and automatic fire. RunManager handles everything after the run.</summary>
public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance { get; private set; }

    [Header("In-Run Stats")]
    public int survivorCount = 1;
    public float bulletDamage = 10f;
    public int scrapCount = 0;
    public int zombiesKilled = 0;

    [Header("Squad Health")]
    public int maxHealth = 100;

    [Header("Fire Rate")]
    public float baseFireRate = 2f;
    public float fireRateBonusPerSurvivor = 0.2f;
    public float overdriveFireRateMultiplier = 1.75f;

    [Header("References")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public UIManager uiManager;
    public PlayerVisuals playerVisuals;
    public GameObject shieldVisualPrefab;
    [SerializeField] private HitFlash hitFlash;

    /// <summary>Health after a Second Wind, as a fraction of the maximum.</summary>
    public const float REVIVE_HEALTH = 0.5f;
    private const float REVIVE_IMMUNITY = 2.5f;

    private const int MAX_SHIELDS = 1;
    private const float HURT_FLASH_DURATION = 0.15f;

    private float fireCooldown = 0f;
    private float overdriveTimeLeft = 0f;
    private float immuneUntil = 0f;
    private int shownOverdriveSeconds = 0;
    private GameObject shieldVisual;
    public int shieldCount { get; private set; }
    public int CurrentHealth { get; private set; }
    public bool IsOverdriven => overdriveTimeLeft > 0f;

    void Awake()
    {
        if (Instance == null) { Instance = this; } else { Destroy(gameObject); }
        CurrentHealth = maxHealth;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        if (GameDataManager.Instance != null)
        {
            GameData data = GameDataManager.Instance.gameData;
            survivorCount = SanctuaryRules.StartingRiflemen(data.combatTrainingLevel);
            bulletDamage += SanctuaryRules.BonusDamage(data.fortifyAmmoLevel);
            shieldCount = SanctuaryRules.HasStartingShield(data.firstAidKitLevel) ? MAX_SHIELDS : 0;
            maxHealth += SanctuaryRules.BonusHealth(data.firstAidKitLevel);
            CurrentHealth = maxHealth;
        }

        BuildShieldVisual();
        UpdateShieldVisual();

        if (playerVisuals != null)
        {
            playerVisuals.BuildRiflemen();
            for (int i = 0; i < survivorCount - 1; i++)
            {
                playerVisuals.AddVisualSurvivor();
            }
        }

        if (uiManager != null)
        {
            uiManager.UpdateHealth(CurrentHealth, maxHealth);
            uiManager.UpdateShield(shieldCount > 0);
            uiManager.UpdateScrapCount(scrapCount);
        }
    }

    void Update()
    {
        TickOverdrive();
#if !SWARM_SIM
        if (RunManager.Instance.State != RunState.Running) return;
#endif

        fireCooldown -= Time.deltaTime;
        if (fireCooldown <= 0f)
        {
            Shoot();
            // Carries over the part of the frame after the shot was due, so every frame rate fires equally fast.
            // Never below 0, or a long frame would be followed by a burst.
            fireCooldown = Mathf.Max(0f, fireCooldown + 1f / CurrentFireRate());
        }
    }

    // Shots per second.
    private float CurrentFireRate()
    {
        int additionalSurvivors = survivorCount - 1;
        float fireRate = baseFireRate + (additionalSurvivors * fireRateBonusPerSurvivor);
        return IsOverdriven ? fireRate * overdriveFireRateMultiplier : fireRate;
    }

    /// <summary>A shield absorbs one whole hit. Without one, the squad loses health.</summary>
    public void TakeHit(int damage)
    {
        if (CurrentHealth <= 0 || Time.time < immuneUntil) return;
#if !SWARM_SIM
        if (RunManager.Instance.State != RunState.Running) return;
#endif

        if (shieldCount > 0)
        {
            SetShields(shieldCount - 1);
            AudioManager.Play(SoundId.ShieldBreak);
            HapticsManager.Play(HapticCue.ShieldBreak);
            CombatFx.ShieldBlocked(this);
#if SWARM_SIM
            SwarmTelemetry.ShieldBlocks++;
#endif
            return;
        }

#if SWARM_SIM
        SwarmTelemetry.RecordHit(Mathf.Min(damage, CurrentHealth), damage >= CurrentHealth);
#endif
        int lost = Mathf.Min(damage, CurrentHealth);
        CurrentHealth -= lost;
        hitFlash.Flash(FlashState.Hurt, HURT_FLASH_DURATION);
        AudioManager.Play(SoundId.SquadHurt);
        HapticsManager.Play(HapticCue.SquadHit);
        CombatFx.SquadHurt(this, lost);
        if (uiManager != null) uiManager.UpdateHealth(CurrentHealth, maxHealth);
        if (CurrentHealth == 0) RunManager.Instance.OnSquadDown();
    }

    /// <summary>Back up after a Second Wind. Briefly immune, so zombies already lunging cannot end it at once.</summary>
    public void Revive()
    {
        CurrentHealth = Mathf.CeilToInt(maxHealth * REVIVE_HEALTH);
        immuneUntil = Time.time + REVIVE_IMMUNITY;
        RefreshShield();
        hitFlash.Flash(FlashState.Immune, REVIVE_IMMUNITY); // Glows for exactly as long as it lasts.
        AudioManager.Play(SoundId.RescueChime);
        HapticsManager.Play(HapticCue.SecondWind);
        if (uiManager != null) uiManager.UpdateHealth(CurrentHealth, maxHealth);
    }

#if !SWARM_SIM
    /// <summary>The run is won: nothing on the road touches the squad any more.</summary>
    public void StandDown()
    {
        GetComponent<Collider>().enabled = false;
        if (shieldVisual != null) shieldVisual.SetActive(false);
    }
#endif

    /// <summary>Restores the shield. Shields never stack, so this does nothing if it is already up.</summary>
    public void RefreshShield()
    {
        SetShields(MAX_SHIELDS);
    }

    private void SetShields(int count)
    {
        shieldCount = count;
        UpdateShieldVisual();
        if (uiManager != null) uiManager.UpdateShield(count > 0);
    }

    /// <summary>Faster, piercing fire. A second Overdrive restarts the timer instead of stacking.</summary>
    public void StartOverdrive(float seconds)
    {
        overdriveTimeLeft = seconds;
    }

    private void TickOverdrive()
    {
        overdriveTimeLeft = Mathf.Max(0f, overdriveTimeLeft - Time.deltaTime);

        int secondsLeft = Mathf.CeilToInt(overdriveTimeLeft);
        if (secondsLeft == shownOverdriveSeconds) return;
        shownOverdriveSeconds = secondsLeft;
        if (uiManager != null) uiManager.UpdateOverdrive(secondsLeft);
    }

    // Built once and only shown or hidden after that, so nothing is created or destroyed mid-run.
    private void BuildShieldVisual()
    {
        if (shieldVisualPrefab == null) return;
        shieldVisual = Instantiate(shieldVisualPrefab, transform);
        shieldVisual.transform.position = new Vector3(transform.position.x, 0f, transform.position.z + ShieldWall.DISTANCE); // On the road.
    }

    private void UpdateShieldVisual()
    {
        if (shieldVisual != null) shieldVisual.SetActive(shieldCount > 0);
    }

    void Shoot()
    {
        GameObject bullet = PoolManager.Instance.Spawn(bulletPrefab, firePoint.position, firePoint.rotation);
        var logic = bullet.GetComponent<BulletLogic>();
        logic.Launch(bulletDamage, IsOverdriven);
#if !SWARM_SIM
        if (playerVisuals != null) logic.ShowFrom(playerVisuals);
#endif
        AudioManager.PlayGunfire(CurrentFireRate());
#if SWARM_SIM
        SwarmTelemetry.Shots++;
#endif
        if (playerVisuals != null)
        {
            playerVisuals.TriggerMuzzleFlash();
        }
    }

    public void AddSurvivors(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            survivorCount++;
            if (playerVisuals != null)
            {
                playerVisuals.AddVisualSurvivor();
            }
        }
    }

    public void AddDamage(float amount)
    {
        bulletDamage += amount;
    }

    public void AddScrap(int amount)
    {
        scrapCount += amount;
        if (uiManager != null)
        {
            uiManager.UpdateScrapCount(scrapCount);
        }
    }
}
