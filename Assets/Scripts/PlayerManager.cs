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

    private const int MAX_SHIELDS = 1;
    private const float HURT_FLASH_DURATION = 0.15f;
    private static readonly Color HURT_COLOR = new Color(1f, 0.15f, 0.1f);

    private float fireCooldown = 0f;
    private float overdriveTimeLeft = 0f;
    private int shownOverdriveSeconds = 0;
    private GameObject activeShieldVisual;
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

        UpdateShieldVisual();

        if (playerVisuals != null)
        {
            for (int i = 0; i < survivorCount - 1; i++)
            {
                playerVisuals.AddVisualSurvivor();
            }
        }

        if (uiManager != null)
        {
            uiManager.UpdateHealth(CurrentHealth, maxHealth);
            uiManager.UpdateScrapCount(scrapCount);
        }
    }

    void Update()
    {
        TickOverdrive();

        fireCooldown -= Time.deltaTime;
        if (fireCooldown <= 0f)
        {
            Shoot();
            fireCooldown = 1f / CurrentFireRate();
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
        if (CurrentHealth <= 0) return;

        if (shieldCount > 0)
        {
            SetShields(shieldCount - 1);
            AudioManager.Play(SoundId.ShieldBreak);
#if SWARM_SIM
            SwarmTelemetry.ShieldBlocks++;
#endif
            return;
        }

#if SWARM_SIM
        SwarmTelemetry.RecordHit(Mathf.Min(damage, CurrentHealth), damage >= CurrentHealth);
#endif
        CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
        hitFlash.Flash(HURT_COLOR, HURT_FLASH_DURATION);
        AudioManager.Play(SoundId.SquadHurt);
        if (uiManager != null) uiManager.UpdateHealth(CurrentHealth, maxHealth);
        if (CurrentHealth == 0) RunManager.Instance.EndRun(false);
    }

    /// <summary>Restores the shield. Shields never stack, so this does nothing if it is already up.</summary>
    public void RefreshShield()
    {
        SetShields(MAX_SHIELDS);
    }

    private void SetShields(int count)
    {
        shieldCount = count;
        UpdateShieldVisual();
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

    private void UpdateShieldVisual()
    {
        if (shieldCount > 0 && activeShieldVisual == null)
        {
            if (shieldVisualPrefab != null)
            {
                activeShieldVisual = Instantiate(shieldVisualPrefab, transform);
                activeShieldVisual.transform.localPosition = Vector3.zero;
            }
        }
        else if (shieldCount <= 0 && activeShieldVisual != null)
        {
            Destroy(activeShieldVisual);
        }
    }

    void Shoot()
    {
        GameObject bullet = PoolManager.Instance.Spawn(bulletPrefab, firePoint.position, firePoint.rotation);
        bullet.GetComponent<BulletLogic>().Launch(bulletDamage, IsOverdriven);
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
