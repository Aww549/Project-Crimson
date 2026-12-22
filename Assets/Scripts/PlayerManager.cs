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
    private const float DAMAGE_PER_FORTIFY_LEVEL = 2f;
    private const int HEALTH_PER_FIRST_AID_LEVEL = 20;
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
            survivorCount = data.combatTrainingLevel;
            bulletDamage += (data.fortifyAmmoLevel - 1) * DAMAGE_PER_FORTIFY_LEVEL;

            // First Aid level 1 is the starting shield. Every level after that is extra health.
            shieldCount = Mathf.Min(data.firstAidKitLevel, MAX_SHIELDS);
            maxHealth += Mathf.Max(0, data.firstAidKitLevel - 1) * HEALTH_PER_FIRST_AID_LEVEL;
            CurrentHealth = maxHealth;

            // Clears anything left over from a run that was quit.
            data.survivorsRescuedThisRun = 0;
            data.rescuedSurvivorArchetypeName = null;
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
            uiManager.UpdateSquadCount(survivorCount);
            uiManager.UpdateHealth(CurrentHealth, maxHealth);
            uiManager.UpdateShields(shieldCount);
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
            int additionalSurvivors = survivorCount - 1;
            float currentFireRate = baseFireRate + (additionalSurvivors * fireRateBonusPerSurvivor);
            if (IsOverdriven) currentFireRate *= overdriveFireRateMultiplier;
            fireCooldown = 1f / currentFireRate;
        }
    }

    /// <summary>A shield absorbs one whole hit. Without one, the squad loses health.</summary>
    public void TakeHit(int damage)
    {
        if (CurrentHealth <= 0) return;

        if (shieldCount > 0)
        {
            SetShields(shieldCount - 1);
            return;
        }

        CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
        hitFlash.Flash(HURT_COLOR, HURT_FLASH_DURATION);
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
        if (uiManager != null) uiManager.UpdateShields(shieldCount);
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
        if (uiManager != null)
        {
            uiManager.UpdateSquadCount(survivorCount);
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
