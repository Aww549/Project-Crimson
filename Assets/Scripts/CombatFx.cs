using UnityEngine;

/// <summary>
/// The one way to show muzzle flashes, pop-up numbers and camera kicks. Purely cosmetic: with no CombatFx in the
/// scene every call does nothing, and in a swarm build it removes itself.
/// </summary>
public class CombatFx : MonoBehaviour
{
    private struct Flash
    {
        public Transform visual;
        public Transform shooter;
        public Vector3 offset;
        public float endTime;
    }

    // More than are ever alive at once. The oldest makes room if that is ever wrong.
    private const int MAX_FLASHES = 8;
    private const int MAX_POPUPS = 12;
    private const int MAX_RINGS = 6;

    private const float FLASH_DURATION = 0.06f;
    private const float REDUCED_SHAKE = 0.2f;
    private const float REDUCED_FLASH = 0.55f;
    private const float POPUP_SPREAD = 0.7f;
    private const float POPUP_SECONDS = 0.7f;
    private const float REWARD_SECONDS = 1.3f; // Long enough to read a few words while fighting.

    private const float HIT_SIZE = 1f;
    private const float BIG_HIT_SIZE = 1.4f;
    private const float BLOCKED_SIZE = 0.8f;
    private static readonly Color HIT_COLOR = Color.white;
    private static readonly Color BIG_HIT_COLOR = new Color(1f, 0.9f, 0.15f);
    private static readonly Color SCRAP_COLOR = new Color(1f, 0.75f, 0.2f);
    private static readonly Color BLOCKED_COLOR = new Color(0.45f, 0.9f, 1f);
    private static readonly Color HURT_COLOR = new Color(1f, 0.3f, 0.25f);

    // Beside the leader, clear of the riflemen behind.
    private static readonly Vector3 SQUAD_POPUP_OFFSET = new Vector3(0f, 2.5f, 1.5f);

    private static readonly Vector3 REWARD_POPUP_OFFSET = new Vector3(0f, 3.4f, 2.5f);
    private const string LONGEST_POPUP = "+000 DAMAGE 000";
    private const float REWARD_SIZE = 0.8f; // The longest one still fits beside the edge of the screen.
    private const float SQUAD_RING_RADIUS = 6f;
    private const float GATE_RING_RADIUS = 4f;
    private const float VAULT_RING_RADIUS = 8f;
    private const float RING_GAP = 0.14f;
    private const int DAMAGED_CHUNKS = 5;
    private const int BROKEN_CHUNKS = 14;
    private const int LOCK_CHUNKS = 4;

    // Where chunks come off: anywhere on the front of a barricade, or around one lock.
    private static readonly Vector3 BARRICADE_MIDDLE = new Vector3(0f, 1.35f, -0.3f), BARRICADE_SPREAD = new Vector3(1.8f, 0.85f, 0f);
    private static readonly Vector3 LOCK_SPREAD = new Vector3(1.4f, 0.1f, 0f);
    private const float VAULT_FRONT = 0.7f;
    private const float SCREAM_PULSE_RADIUS = 9f;
    private const float SCREAM_BLAST_RADIUS = 26f;

    // Where a bullet finds a boss: chest height, on the side that faces the squad.
    private const float BOSS_WOUND_SIZE = 2f;
    private const float BOSS_WOUND_HEIGHT = 2.2f;
    private const float BOSS_WOUND_SPREAD = 0.9f;
    private const float BOSS_FRONT = 1.3f;
    private const float ZOMBIE_FRONT = 0.45f;

    // Direction and distance the camera is knocked, in meters.
    private static readonly Vector3 HURT_KICK = new Vector3(0f, 0f, -0.6f);
    private static readonly Vector3 BLOCKED_KICK = new Vector3(0f, 0f, -0.25f);
    private static readonly Vector3 GRENADE_KICK = new Vector3(0f, 0.4f, 0f);
    private const float SLAM_KICK = 0.7f;

    private static CombatFx instance;

    [SerializeField] private CameraFollow cameraFollow;
    [SerializeField] private GameObject muzzleFlashPrefab;
    [SerializeField] private FloatingText popupPrefab;
    [SerializeField] private PulseRing ringPrefab;
    [SerializeField] private Material scrapRingMaterial;
    [SerializeField] private Material screamRingMaterial;
    [SerializeField] private UIManager uiManager;

    private readonly Flash[] flashes = new Flash[MAX_FLASHES];
    private readonly FloatingText[] popups = new FloatingText[MAX_POPUPS];
    private readonly PulseRing[] rings = new PulseRing[MAX_RINGS];
    private GateDebris debris;
    private VaultWreck wreck;
    private HitSpray spray;
    private int nextRing;
    private int nextFlash;
    private int nextPopup;
    private float shakeScale;
    private float flashScale;

    // Never UnityEngine.Random: spawns share that.
    private readonly System.Random random = new System.Random();

    // Setup
    #region
    void Awake()
    {
#if SWARM_SIM
        Destroy(gameObject);
#else
        instance = this;
        for (int i = 0; i < MAX_FLASHES; i++)
        {
            flashes[i].visual = Instantiate(muzzleFlashPrefab, transform).transform;
            flashes[i].visual.gameObject.SetActive(false);
        }
        for (int i = 0; i < MAX_POPUPS; i++)
        {
            // Left on for one frame, because TextMeshPro's first setup is heavy.
            popups[i] = Instantiate(popupPrefab, transform);
            popups[i].Prepare(LONGEST_POPUP);
        }
        for (int i = 0; i < MAX_RINGS; i++)
        {
            rings[i] = Instantiate(ringPrefab, transform);
            rings[i].gameObject.SetActive(false);
        }
        debris = GateDebris.Create(transform);
        wreck = Instantiate(FlashPalette.Instance.vaultWreck, transform);
        wreck.gameObject.SetActive(false);
        spray = HitSpray.Create(transform);
        ReadSettings();
        GameSettings.Changed += ReadSettings;
#endif
    }

    void OnDestroy()
    {
        GameSettings.Changed -= ReadSettings;
        if (instance == this) instance = null;
    }

    private void ReadSettings()
    {
        shakeScale = GameSettings.IsShakeReduced ? REDUCED_SHAKE : 1f;
        flashScale = GameSettings.IsFlashReduced ? REDUCED_FLASH : 1f;
    }
    #endregion

    // For the rest of the game
    #region
    /// <summary>Follows the shooter while it lasts. The offset is in the shooter's own space.</summary>
    public static void MuzzleFlash(Transform shooter, Vector3 offset)
    {
        if (instance != null) instance.ShowFlash(shooter, offset);
    }

    /// <summary>A faint shot from a rifleman in the background, which hurts nobody.</summary>
    public static void Tracer(Transform shooter, Vector3 offset, float distance)
    {
        if (instance != null) instance.spray.Tracer(shooter.TransformPoint(offset), distance);
    }

    /// <summary>Damage to a Heavy. Hits close together add up into one number.</summary>
    public static void HeavyHit(Component target, float damage, bool isBigHit)
    {
        if (instance == null) return;
        instance.ShowHit(target, target.transform.position + Vector3.up * 3.5f, null, damage, isBigHit);
    }

    /// <summary>Damage to a boss, after its armor. The number travels with it.</summary>
    public static void BossHit(Component boss, float damage, bool isBigHit)
    {
        if (instance == null) return;
        instance.ShowHit(boss, Vector3.up * 3.5f, boss.transform, damage, isBigHit);
    }

    /// <summary>A bullet landed in a zombie. Size is 1 for a normal one.</summary>
    public static void Blood(Vector3 wound, float size, bool isBigHit, bool isKill)
    {
        if (instance == null) return;
        wound.z -= ZOMBIE_FRONT * size;
        if (isKill) instance.spray.Kill(wound, size);
        else instance.spray.Blood(wound, size, isBigHit);
    }

    /// <summary>A hit that got through to a boss.</summary>
    public static void BossBlood(Component body, bool isBigHit, bool isKill)
    {
        if (instance == null) return;
        Vector3 wound = instance.BossWound(body);
        if (isKill) instance.spray.Kill(wound, BOSS_WOUND_SIZE);
        else instance.spray.Blood(wound, BOSS_WOUND_SIZE, isBigHit);
    }

    /// <summary>A hit that a barricade or shield took.</summary>
    public static void BossSparks(Component body)
    {
        if (instance != null) instance.spray.Sparks(instance.BossWound(body));
    }

    /// <summary>A hit that a boss's shield stopped.</summary>
    public static void BossBlocked(Component body)
    {
        if (instance == null) return;
        instance.ShowPopup(body, Vector3.up * 3.5f, body.transform, "BLOCKED", 0f, BLOCKED_COLOR, BLOCKED_SIZE);
    }

    /// <summary>A ring around a boss that is building up a scream.</summary>
    public static void ScreamPulse(Transform boss)
    {
        if (instance != null) instance.ShowRing(boss, Vector3.zero, instance.screamRingMaterial, SCREAM_PULSE_RADIUS, 0f);
    }

    /// <summary>The scream itself: rings that reach the squad, and a kick.</summary>
    public static void ScreamBlast(Transform boss)
    {
        if (instance == null) return;
        instance.ShowRing(boss, Vector3.zero, instance.screamRingMaterial, SCREAM_BLAST_RADIUS, 0f);
        instance.ShowRing(boss, Vector3.zero, instance.screamRingMaterial, SCREAM_BLAST_RADIUS, RING_GAP);
        instance.Kick(HURT_KICK);
    }

    /// <summary>A ring in the color of the gate, where it stood and around the squad, and what the squad got.</summary>
    public static void GateClaimed(Gate gate, Color color, Material ring)
    {
        if (instance == null) return;
        Transform squad = PlayerManager.Instance.transform;
        instance.ShowRing(null, gate.transform.position, ring, GATE_RING_RADIUS, 0f);
        instance.ShowRing(squad, Vector3.zero, ring, SQUAD_RING_RADIUS, 0f);
        color = Color.Lerp(color, Color.white, 0.5f); // The gate colors are too dark for text.
        color.a = 1f;
        instance.ShowPopup(gate, REWARD_POPUP_OFFSET, squad, RewardFormat(gate.type), gate.value, color, REWARD_SIZE, REWARD_SECONDS);
    }

    /// <summary>A barricade lost a part of itself.</summary>
    public static void GateDamaged(Gate gate)
    {
        if (instance != null) instance.Shed(gate, DAMAGED_CHUNKS, 0.75f);
    }

    /// <summary>A barricade came down.</summary>
    public static void GateBroken(Gate gate)
    {
        if (instance != null) instance.Shed(gate, BROKEN_CHUNKS, 1.2f);
    }

    private void Shed(Gate gate, int count, float force)
    {
        DebrisKind kind = gate.type == GateType.Riflemen ? DebrisKind.Planks : DebrisKind.Panels;
        debris.Throw(kind, gate.transform.position + BARRICADE_MIDDLE, BARRICADE_SPREAD, count, force);
    }

    /// <summary>A bullet on the armor of a Vault.</summary>
    public static void VaultHit(Component vault)
    {
        if (instance == null) return;
        instance.spray.Sparks(vault.transform.position + new Vector3(instance.Offset() * 1.3f, 1.4f + instance.Offset() * 0.8f, -VAULT_FRONT));
    }

    /// <summary>One of its locks gave way.</summary>
    public static void VaultLockBroken(Vector3 at)
    {
        if (instance == null) return;
        instance.debris.Throw(DebrisKind.Bolts, at, LOCK_SPREAD, LOCK_CHUNKS, 1f);
        instance.spray.Sparks(at + Vector3.left);
        instance.spray.Sparks(at + Vector3.right);
    }

    /// <summary>It breaks open where it stood, while the gate itself goes back to the pool.</summary>
    public static void VaultEmptied(Component vault)
    {
        if (instance != null) instance.wreck.Play(vault.transform.position);
    }

    private static string RewardFormat(GateType type)
    {
        switch (type)
        {
            case GateType.Riflemen: return "+{0} RIFLE";
            case GateType.BurstDamage: return "+{0} DAMAGE";
            case GateType.Shield: return "SHIELD UP";
            case GateType.Overdrive: return "OVERDRIVE";
            default: return "SKILLS READY";
        }
    }

    /// <summary>Two gold rings, everything the Vault paid, and a flash on the Scrap counter it went to.</summary>
    public static void VaultBanked(Component vault, int scrap)
    {
        if (instance == null) return;
        Transform squad = PlayerManager.Instance.transform;
        instance.ShowRing(squad, Vector3.zero, instance.scrapRingMaterial, VAULT_RING_RADIUS, 0f);
        instance.ShowRing(squad, Vector3.zero, instance.scrapRingMaterial, VAULT_RING_RADIUS, RING_GAP);
        instance.ShowPopup(vault, REWARD_POPUP_OFFSET, squad, "VAULT +{0}", scrap, SCRAP_COLOR, REWARD_SIZE, REWARD_SECONDS);
        instance.uiManager.FlashScrap();
    }

    public static void SquadHurt(Component squad, int health)
    {
        if (instance == null) return;
        instance.ShowPopup(squad, SQUAD_POPUP_OFFSET, squad.transform, "-{0}", health, HURT_COLOR, BIG_HIT_SIZE);
        instance.Kick(HURT_KICK);
    }

    public static void ShieldBlocked(Component squad)
    {
        if (instance == null) return;
        instance.ShowPopup(squad, SQUAD_POPUP_OFFSET, squad.transform, "BLOCKED", 0f, BLOCKED_COLOR, BLOCKED_SIZE);
        instance.spray.Shatter(squad.transform.position, squad.GetComponent<PlayerMovement>().moveSpeed);
        instance.Kick(BLOCKED_KICK);
    }

    /// <summary>What a vehicle that drives away throws up behind it.</summary>
    public static void Dust(Vector3 at, float speed)
    {
        if (instance != null) instance.spray.Dust(at, speed);
    }

    public static void GrenadeKick()
    {
        if (instance != null) instance.Kick(GRENADE_KICK);
    }

    /// <summary>Knocks the camera toward the lane that was hit.</summary>
    public static void SlamKick(float laneX)
    {
        if (instance != null) instance.Kick(new Vector3(Mathf.Sign(laneX) * SLAM_KICK, 0f, 0f));
    }
    #endregion

    // Muzzle flashes
    #region
    private void ShowFlash(Transform shooter, Vector3 offset)
    {
        ref Flash flash = ref flashes[nextFlash];
        nextFlash = (nextFlash + 1) % MAX_FLASHES;

        flash.shooter = shooter;
        flash.offset = offset;
        flash.endTime = Time.time + FLASH_DURATION;
        // Along the barrel, rolled and sized differently every time, so no two in a row look alike.
        flash.visual.SetPositionAndRotation(shooter.TransformPoint(offset), Quaternion.Euler(0f, 0f, (float)random.NextDouble() * 360f));
        flash.visual.localScale = Vector3.one * (flashScale * Mathf.Lerp(0.75f, 1.2f, (float)random.NextDouble()));
        flash.visual.gameObject.SetActive(true);
    }

    // Late, so a flash stays on its shooter through a lane change.
    void LateUpdate()
    {
        for (int i = 0; i < MAX_FLASHES; i++)
        {
            if (flashes[i].shooter == null) continue;
            if (Time.time < flashes[i].endTime)
            {
                flashes[i].visual.position = flashes[i].shooter.TransformPoint(flashes[i].offset);
                continue;
            }
            flashes[i].visual.gameObject.SetActive(false);
            flashes[i].shooter = null;
        }
    }
    #endregion

    // Pop-ups and camera
    #region
    private Vector3 BossWound(Component body)
    {
        Vector3 wound = body.transform.position;
        wound.x += Offset() * BOSS_WOUND_SPREAD;
        wound.y = BOSS_WOUND_HEIGHT + Offset() * BOSS_WOUND_SPREAD;
        wound.z -= BOSS_FRONT;
        return wound;
    }

    private float Offset() => (float)random.NextDouble() * 2f - 1f;

    private void ShowHit(Component target, Vector3 position, Transform anchor, float damage, bool isBigHit)
    {
        ShowPopup(target, position, anchor, "{0:0}", damage, isBigHit ? BIG_HIT_COLOR : HIT_COLOR, isBigHit ? BIG_HIT_SIZE : HIT_SIZE);
    }

    private void ShowRing(Transform anchor, Vector3 position, Material material, float radius, float delay)
    {
        rings[nextRing].Show(anchor, position, material, radius, delay);
        nextRing = (nextRing + 1) % MAX_RINGS;
    }

    // With an anchor, the position is measured from it. Formats must be constants, or every hit would allocate.
    private void ShowPopup(Component source, Vector3 position, Transform anchor, string format, float amount, Color color, float size, float seconds = POPUP_SECONDS)
    {
        foreach (FloatingText popup in popups)
        {
            if (popup.TryAdd(source, format, amount, color, size)) return;
        }

        FloatingText oldest = popups[nextPopup];
        nextPopup = (nextPopup + 1) % MAX_POPUPS;
        // Words are too wide to be moved about.
        if (seconds == POPUP_SECONDS) position.x += ((float)random.NextDouble() * 2f - 1f) * POPUP_SPREAD;
        oldest.Show(source, format, amount, color, size, position, anchor, cameraFollow.transform.rotation, seconds);
    }

    private void Kick(Vector3 kick) => cameraFollow.Kick(kick * shakeScale);
    #endregion
}
