using TMPro;
using UnityEngine;

/// <summary>Append only: gate prefabs store these as numbers.</summary>
public enum GateType { Riflemen, BurstDamage, ScrapVault, Shield, Overdrive, CooldownReset }

/// <summary>
/// A gate on the road. Power gates break after a number of hits and then give their reward.
/// A Scrap Vault pays out as damage goes in, until it is empty.
/// Run-through gates ignore bullets and are claimed when the squad passes through them.
/// </summary>
public class Gate : MonoBehaviour
{
    private const float PUNCH_DURATION = 0.1f;
    private const float PUNCH_SCALE = 0.12f;
    private const float ABOUT_TO_BREAK_TINT = 0.35f;
    private static readonly Color LOCKED_COLOR = new Color(0.25f, 0.25f, 0.27f, 0.85f);

    [Header("Gate Settings")]
    public GateType type;
    [Tooltip("Riflemen, damage, or Overdrive seconds. Unused by the Vault and Shield.")]
    public int value = 1;
    [Tooltip("Claimed by squad contact. Bullets pass straight through it.")]
    public bool isRunThrough;
    [Tooltip("Unused by run-through gates and the Vault.")]
    public int hitsToBreak = 6;

    [Header("Scrap Vault")]
    public float damagePerScrap = 25f;
    [Tooltip("Scrap held before the Scavenging bonus.")]
    public int vaultCapacity = 20;

    [Header("References")]
    [SerializeField] private Transform visual;
    [SerializeField] private HitFlash hitFlash;
    [SerializeField] private Collider hitCollider;
    [SerializeField] private GameObject labels;
    [SerializeField] private TextMeshPro counterText;
    [Tooltip("Labels ignore fog, so they stay hidden until the squad is this close.")]
    [SerializeField] private float labelDistance = 80f;

    public bool BlocksBullets => !isRunThrough;
    /// <summary>False once it is claimed or locked, when it has nothing left to give.</summary>
    public bool IsOpen => !isClosed;
    public bool IsShootable => !isRunThrough && !isClosed;

    private Vector3 visualScale;
    private Color materialColor;
    private float punchEndTime;
    private Gate partner;
    private bool isClosed; // Claimed or locked.
    private int hits;
    private float vaultDamage;
    private int vaultPaid;
    private bool isBankShown;

    void Awake()
    {
        visualScale = visual.localScale;
        // Now, because the first read of each material allocates, and would otherwise land on the first claim.
        materialColor = hitFlash.MaterialColor;
    }

    // Runs on every spawn, because gates are pooled.
    void OnEnable()
    {
        partner = null;
        isClosed = false;
        hits = 0;
        vaultDamage = 0f;
        vaultPaid = 0;
        isBankShown = false;
        hitCollider.enabled = true;
        visual.localScale = visualScale;
        hitFlash.SetRestColor(null);
        labels.SetActive(false);
        UpdateCounter();
    }

    /// <summary>Makes two side-by-side gates a choice: claiming one locks the other.</summary>
    public static void LinkAsChoice(Gate a, Gate b)
    {
        a.partner = b;
        b.partner = a;
    }

    void Update()
    {
        if (!labels.activeSelf && PlayerManager.Instance != null)
        {
            float distance = transform.position.z - PlayerManager.Instance.transform.position.z;
            if (distance < labelDistance) labels.SetActive(true);
        }

        // A Vault that was not emptied still says what it paid, as the squad goes by.
        if (vaultPaid > 0 && !isBankShown && PlayerManager.Instance != null
            && transform.position.z < PlayerManager.Instance.transform.position.z) ShowBanked();

        float punch = Mathf.Clamp01((punchEndTime - Time.time) / PUNCH_DURATION);
        visual.localScale = visualScale * (1f + PUNCH_SCALE * punch);
    }

    void OnTriggerEnter(Collider other)
    {
        if (isRunThrough && !isClosed && other.TryGetComponent(out PlayerManager _)) Claim();
    }

    /// <summary>One bullet is one hit. A grenade counts as several.</summary>
    public void TakeHit(float damage, int hitCount = 1)
    {
        // Several bullets can land in one physics step after the gate has closed.
        if (isClosed) return;

        hits = Mathf.Min(hits + hitCount, hitsToBreak);
        punchEndTime = Time.time + PUNCH_DURATION;
        hitFlash.Flash();
        AudioManager.Play(SoundId.GateHit);

        float progress = type == GateType.ScrapVault ? FillVault(damage) : (float)hits / hitsToBreak;
        hitFlash.SetRestColor(Color.Lerp(materialColor, Color.white, progress * ABOUT_TO_BREAK_TINT));
        UpdateCounter();

        if (progress >= 1f) Claim();
    }

    // Pays immediately, so Scrap already earned survives a defeat. Returns how empty the Vault is, 0 to 1.
    private float FillVault(float damage)
    {
        float maxDamage = vaultCapacity * damagePerScrap;
        vaultDamage = Mathf.Min(vaultDamage + damage, maxDamage);

        float multiplier = ScavengingMultiplier() * SpecialistSquad.Instance.ScrapMultiplier;
        int earned = Mathf.FloorToInt(vaultDamage / damagePerScrap * multiplier);
        if (earned > vaultPaid)
        {
            int payoutBefore = vaultPaid;
            PlayerManager.Instance.AddScrap(earned - vaultPaid);
#if SWARM_SIM
            SwarmTelemetry.VaultScrap += earned - vaultPaid;
#endif
            vaultPaid = earned;
            AudioManager.Play(SoundId.VaultPayout);
            HapticsManager.Play(HapticCue.VaultPayout);
            CombatFx.VaultPayout(this, earned - payoutBefore);
            LockPartner(); // The first payout claims it.
        }
        return vaultDamage / maxDamage;
    }

    private static float ScavengingMultiplier()
    {
        if (GameDataManager.Instance == null) return 1f;
        return SanctuaryRules.VaultMultiplier(GameDataManager.Instance.gameData.scrapScavengingLevel);
    }

    private void Claim()
    {
        isClosed = true;
        if (type == GateType.ScrapVault) ShowBanked();
        else ShowClaimed();

        PlayerManager player = PlayerManager.Instance;
        switch (type)
        {
            case GateType.Riflemen: player.AddSurvivors(value); break;
            case GateType.BurstDamage: player.AddDamage(value); break;
            case GateType.Shield: player.RefreshShield(); break;
            case GateType.Overdrive: player.StartOverdrive(value); break;
            case GateType.CooldownReset: SpecialistSquad.Instance.ResetCooldowns(); break;
        }

        LockPartner();
        PoolManager.Release(gameObject);
    }

    private void ShowClaimed()
    {
        AudioManager.Play(SoundId.GateBreak);
        HapticsManager.Play(HapticCue.GateClaimed);
        CombatFx.GateClaimed(this, materialColor);
    }

    private void ShowBanked()
    {
        isBankShown = true;
        AudioManager.Play(SoundId.VaultBanked);
        HapticsManager.Play(HapticCue.VaultBanked);
        CombatFx.VaultBanked(this, vaultPaid);
    }

    private void LockPartner()
    {
        if (partner == null) return;
        partner.Lock();
        partner = null;
    }

    // Stays on the road, greyed out, so the choice is visible. Bullets pass through it.
    private void Lock()
    {
        isClosed = true;
        partner = null;
        hitCollider.enabled = false;
        hitFlash.SetRestColor(LOCKED_COLOR);
        counterText.SetText("LOCKED");
    }

    private void UpdateCounter()
    {
        if (isRunThrough) counterText.SetText("");
        else if (type == GateType.ScrapVault) counterText.SetText("+{0}", vaultPaid);
        else counterText.SetText("{0}", hitsToBreak - hits);
    }
}
