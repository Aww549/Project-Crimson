using TMPro;
using UnityEngine;

/// <summary>Append only: gate prefabs store these as numbers.</summary>
public enum GateType { Riflemen, BurstDamage, ScrapVault, Shield, Overdrive, CooldownReset }

/// <summary>
/// A gate on the road. Power gates fall apart over a number of hits and then give their reward.
/// A Scrap Vault pays out as damage goes in, until it is empty.
/// Run-through gates ignore bullets and are claimed when the squad passes through them.
/// </summary>
public class Gate : MonoBehaviour
{
    private const float PUNCH_DURATION = 0.1f;
    private const float PUNCH_SCALE = 0.12f;
    private const float SHUTTER_SECONDS = 0.24f;
    private const float SHUTTER_LANDS = 0.65f; // The share of that time it takes to come down. The rest is the bounce.
    private const float SHUTTER_BOUNCE = 0.07f;
    private const string LONGEST_VAULT = "+000";
    private const float FULL_VAULT_SCALE = 1.6f;
    private const float PAYOUT_KICK = 0.25f;
    private const float FULL_GLOW = 0.75f;
    private static readonly Color VAULT_COLOR = new Color(1f, 0.82f, 0.35f);
    private static readonly Color FULL_VAULT_COLOR = new Color(1f, 0.97f, 0.7f);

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

    [Header("Claimed")]
    [Tooltip("The color of the words that say what the squad got.")]
    [SerializeField] private Color effectColor = Color.white;
    [Tooltip("The rings when it is claimed. Unused by the Vault.")]
    [SerializeField] private Material ringMaterial;

    [Header("References")]
    [SerializeField] private Transform visual;
    [SerializeField] private HitFlash hitFlash;
    [SerializeField] private Collider hitCollider;
    [SerializeField] private GameObject labels;
    [Tooltip("Labels ignore fog, so they stay hidden until the squad is this close.")]
    [SerializeField] private float labelDistance = 80f;
    [Tooltip("What it gives, as an icon. Covered by the shutter once it is locked.")]
    [SerializeField] private GameObject reward;
    [Tooltip("Closes a locked gate. Hangs from its top edge, so it unrolls downward as it grows.")]
    [SerializeField] private Transform shutter;
    [Tooltip("Only on run-through gates: the arrows on the road.")]
    [SerializeField] private GameObject chevrons;
    [Tooltip("Only on power gates: the whole barricade, then each worse version of it. One is shown at a time.")]
    [SerializeField] private GameObject[] damageStages;
    [Tooltip("Only on the Vault: what it has paid. Grows as it fills.")]
    [SerializeField] private TextMeshPro vaultText;
    [SerializeField] private SpriteRenderer vaultGlow;
    [SerializeField] private VaultDoors vaultDoors;
    [Tooltip("Goes dark with the rest when the gate locks, but does not flash.")]
    [SerializeField] private Renderer[] alsoLocked = new Renderer[0];

    public bool BlocksBullets => !isRunThrough;
    /// <summary>False once it is claimed or locked, when it has nothing left to give.</summary>
    public bool IsOpen => !isClosed;
    public bool IsShootable => !isRunThrough && !isClosed;

    private Vector3 visualScale;
    private Vector3 shutterScale;
    private float? shutterStartTime;
    private int damageStage;
    private float punchEndTime;
    private Gate partner;
    private bool isClosed; // Claimed or locked.
    private int hits;
    private float vaultDamage;
    private int vaultPaid;
    private bool isBankShown;
    private bool isLabelReady;
    private float payoutEndTime;

    void Awake()
    {
        visualScale = visual.localScale;
        shutterScale = shutter.localScale;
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
        hitFlash.SetRest(FlashState.None);
        if (isLabelReady) labels.SetActive(false);
        reward.SetActive(true);
        shutter.gameObject.SetActive(false);
        shutterStartTime = null;
        if (chevrons != null) chevrons.SetActive(true);
        ShowDamage(0);
        ShowVault();
#if !SWARM_SIM
        ShowLocked(false);
        if (vaultDoors != null) vaultDoors.Close();
#endif
    }

    // The pool switches every gate on and off once before the run. That is when the text gets its memory, not on the road.
    void OnDisable()
    {
        if (isLabelReady) return;
        isLabelReady = true;
        if (vaultText != null) vaultText.SetText(LONGEST_VAULT);
        foreach (TextMeshPro text in labels.GetComponentsInChildren<TextMeshPro>(true)) text.ForceMeshUpdate(true);
    }

    /// <summary>Makes two side-by-side gates a choice: claiming one locks the other.</summary>
    public static void LinkAsChoice(Gate a, Gate b)
    {
        a.partner = b;
        b.partner = a;
    }

    void Update()
    {
        if (PlayerManager.Instance != null)
        {
            bool isNear = transform.position.z - PlayerManager.Instance.transform.position.z < labelDistance;
            if (labels.activeSelf != isNear) labels.SetActive(isNear);
        }

        // A Vault that was not emptied still says what it paid, as the squad goes by.
        if (vaultPaid > 0 && !isBankShown && PlayerManager.Instance != null
            && transform.position.z < PlayerManager.Instance.transform.position.z) ShowBanked();

        float punch = Mathf.Clamp01((punchEndTime - Time.time) / PUNCH_DURATION);
        visual.localScale = visualScale * (1f + PUNCH_SCALE * punch);
        if (vaultPaid > 0) ScaleVaultText();
        if (shutterStartTime.HasValue) MoveShutter();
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
#if !SWARM_SIM
        if (vaultDoors != null)
        {
            vaultDoors.Hit(progress);
            CombatFx.VaultHit(this);
        }
#endif
        if (progress >= 1f) Claim();
        else if (damageStages.Length > 0) WearDown();
    }

    // Pays immediately, so Scrap already earned survives a defeat. Returns how empty the Vault is, 0 to 1.
    private float FillVault(float damage)
    {
        float maxDamage = vaultCapacity * damagePerScrap;
        vaultDamage = Mathf.Min(vaultDamage + damage, maxDamage);

        int earned = VaultScrap(vaultDamage);
        if (earned > vaultPaid)
        {
            PlayerManager.Instance.AddScrap(earned - vaultPaid);
#if SWARM_SIM
            SwarmTelemetry.VaultScrap += earned - vaultPaid;
#endif
            vaultPaid = earned;
            AudioManager.Play(SoundId.VaultPayout);
            HapticsManager.Play(HapticCue.VaultPayout);
            payoutEndTime = Time.time + PUNCH_DURATION;
            ShowVault();
            LockPartner(); // The first payout claims it.
        }
        return vaultDamage / maxDamage;
    }

    private int VaultScrap(float damage)
    {
        float squadMultiplier = SpecialistSquad.Instance != null ? SpecialistSquad.Instance.ScrapMultiplier : 1f;
        float multiplier = ScavengingMultiplier() * squadMultiplier;
        return Mathf.FloorToInt(damage / damagePerScrap * multiplier);
    }

    private static float ScavengingMultiplier()
    {
        if (GameDataManager.Instance == null) return 1f;
        return SanctuaryRules.VaultMultiplier(GameDataManager.Instance.gameData.scrapScavengingLevel);
    }

    private void Claim()
    {
        isClosed = true;
        if (type == GateType.ScrapVault)
        {
            ShowBanked();
            CombatFx.VaultEmptied(this);
        }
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

#if !SWARM_SIM
    /// <summary>Out of the way once the run is over, and gives nothing.</summary>
    public void Clear()
    {
        if (!isClosed && damageStages.Length > 0) CombatFx.GateBroken(this);
        isClosed = true;
        partner = null;
        PoolManager.Release(gameObject);
    }
#endif

    private void ShowClaimed()
    {
        if (damageStages.Length > 0) CombatFx.GateBroken(this);
        AudioManager.Play(SoundId.GateBreak);
        HapticsManager.Play(HapticCue.GateClaimed);
        CombatFx.GateClaimed(this, effectColor, ringMaterial);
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
        hitFlash.SetRest(FlashState.GateLocked);
        reward.SetActive(false);
        if (chevrons != null) chevrons.SetActive(false);
        shutterStartTime = Time.time;
        MoveShutter();
        shutter.gameObject.SetActive(true);
#if !SWARM_SIM
        ShowLocked(true);
#endif
    }

#if !SWARM_SIM
    /// <summary>For everything that HitFlash leaves alone.</summary>
    public void ShowLocked(bool isLocked)
    {
        FlashPalette palette = FlashPalette.Instance;
        Material material = isLocked ? palette.MaterialFor(FlashState.GateLocked, false) : palette.gateMaterial;
        foreach (Renderer part in alsoLocked) part.sharedMaterial = material;
        if (isLocked && vaultDoors != null) vaultDoors.PutOutLight();
    }
#endif

    // Slams down, lifts a little, and stays.
    private void MoveShutter()
    {
        float progress = Mathf.Clamp01((Time.time - shutterStartTime.Value) / SHUTTER_SECONDS);
        float falling = Mathf.Clamp01(progress / SHUTTER_LANDS);
        float bounce = Mathf.Sin(Mathf.Clamp01((progress - SHUTTER_LANDS) / (1f - SHUTTER_LANDS)) * Mathf.PI);
        shutter.localScale = new Vector3(shutterScale.x, shutterScale.y * Mathf.Max(0.05f, falling * falling - SHUTTER_BOUNCE * bounce), shutterScale.z);
        if (progress >= 1f) shutterStartTime = null;
    }

    // Every stage lasts for an equal share of its hits. The end of the last one breaks it.
    private void WearDown()
    {
        int stage = hits * damageStages.Length / hitsToBreak;
        if (stage == damageStage) return;
        ShowDamage(stage);
        CombatFx.GateDamaged(this);
    }

    private void ShowDamage(int stage)
    {
        damageStage = stage;
        for (int i = 0; i < damageStages.Length; i++) damageStages[i].SetActive(i == stage);
    }

    // One number that grows and brightens. Empty until the first payout.
    private void ShowVault()
    {
        if (vaultText == null) return;
        float filled = vaultDamage / (vaultCapacity * damagePerScrap);
        vaultText.gameObject.SetActive(vaultPaid > 0);
        vaultGlow.gameObject.SetActive(vaultPaid > 0);
        if (vaultPaid == 0) return;
        vaultText.SetText("+{0}", vaultPaid);
        vaultText.color = Color.Lerp(VAULT_COLOR, FULL_VAULT_COLOR, filled);
        vaultGlow.color = new Color(VAULT_COLOR.r, VAULT_COLOR.g, VAULT_COLOR.b, filled * FULL_GLOW);
        ScaleVaultText();
    }

    private void ScaleVaultText()
    {
        float filled = vaultDamage / (vaultCapacity * damagePerScrap);
        float kick = Mathf.Clamp01((payoutEndTime - Time.time) / PUNCH_DURATION);
        vaultText.transform.localScale = Vector3.one * (Mathf.Lerp(1f, FULL_VAULT_SCALE, filled) * (1f + PAYOUT_KICK * kick));
    }
}