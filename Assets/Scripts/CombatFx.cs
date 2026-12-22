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

    private const float FLASH_DURATION = 0.06f;
    private const float REDUCED_SHAKE = 0.2f;
    private const float POPUP_SPREAD = 0.7f;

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

    // Direction and distance the camera is knocked, in meters.
    private static readonly Vector3 HURT_KICK = new Vector3(0f, 0f, -0.6f);
    private static readonly Vector3 BLOCKED_KICK = new Vector3(0f, 0f, -0.25f);
    private static readonly Vector3 GRENADE_KICK = new Vector3(0f, 0.4f, 0f);
    private const float SLAM_KICK = 0.7f;

    private static CombatFx instance;

    [SerializeField] private CameraFollow cameraFollow;
    [SerializeField] private GameObject muzzleFlashPrefab;
    [SerializeField] private FloatingText popupPrefab;

    private readonly Flash[] flashes = new Flash[MAX_FLASHES];
    private readonly FloatingText[] popups = new FloatingText[MAX_POPUPS];
    private int nextFlash;
    private int nextPopup;
    private float shakeScale;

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
        }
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
    }
    #endregion

    // For the rest of the game
    #region
    /// <summary>Follows the shooter while it lasts. The offset is in the shooter's own space.</summary>
    public static void MuzzleFlash(Transform shooter, Vector3 offset)
    {
        if (instance != null) instance.ShowFlash(shooter, offset);
    }

    /// <summary>Damage to a Heavy. Hits close together add up into one number.</summary>
    public static void HeavyHit(Component target, float damage, bool isBigHit)
    {
        if (instance == null) return;
        instance.ShowHit(target, target.transform.position + Vector3.up * 2f, null, damage, isBigHit);
    }

    /// <summary>Damage to a boss, after its armor. The number travels with it.</summary>
    public static void BossHit(Component boss, float damage, bool isBigHit)
    {
        if (instance == null) return;
        instance.ShowHit(boss, Vector3.up * 3.5f, boss.transform, damage, isBigHit);
    }

    public static void VaultPayout(Component vault, int scrap)
    {
        if (instance == null) return;
        instance.ShowPopup(vault, vault.transform.position + Vector3.up * 4.4f, null, "+{0}", scrap, SCRAP_COLOR, HIT_SIZE);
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
        instance.Kick(BLOCKED_KICK);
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
        flash.visual.SetPositionAndRotation(shooter.TransformPoint(offset), cameraFollow.transform.rotation * Quaternion.Euler(0f, 0f, (float)random.NextDouble() * 360f));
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
    private void ShowHit(Component target, Vector3 position, Transform anchor, float damage, bool isBigHit)
    {
        ShowPopup(target, position, anchor, "{0:0}", damage, isBigHit ? BIG_HIT_COLOR : HIT_COLOR, isBigHit ? BIG_HIT_SIZE : HIT_SIZE);
    }

    // With an anchor, the position is measured from it. Formats must be constants, or every hit would allocate.
    private void ShowPopup(Component source, Vector3 position, Transform anchor, string format, float amount, Color color, float size)
    {
        foreach (FloatingText popup in popups)
        {
            if (popup.TryAdd(source, format, amount, color, size)) return;
        }

        FloatingText oldest = popups[nextPopup];
        nextPopup = (nextPopup + 1) % MAX_POPUPS;
        position.x += ((float)random.NextDouble() * 2f - 1f) * POPUP_SPREAD;
        oldest.Show(source, format, amount, color, size, position, anchor, cameraFollow.transform.rotation);
    }

    private void Kick(Vector3 kick) => cameraFollow.Kick(kick * shakeScale);
    #endregion
}
