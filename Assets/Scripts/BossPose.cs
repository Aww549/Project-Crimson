using System;
using UnityEngine;

/// <summary>What the body of a boss is doing. Append only: prefabs store one pose for each, in this order.</summary>
public enum BossStance { Walk, WindUp, Strike, Open, Throw, Channel, Guard }

/// <summary>
/// Moves the upper body of a boss: it winds up while the lane fills, comes down as the strike lands, and slumps while it is
/// open. The legs walk in the shader. Only for show: it reads the fight and never changes it, only touches parts below the
/// visual, which belongs to HitPunch, and allocates nothing. A swarm build leaves it out.
/// </summary>
public class BossPose : MonoBehaviour
{
    [Serializable]
    public struct Pose
    {
        public Vector3 angles, shift;
        [Tooltip("1 hides the part, such as a fire that only burns while it throws.")]
        public float hide;
    }

    [Serializable]
    public class Part
    {
        public Transform joint;
        [Tooltip("One for each BossStance. Angles are around the joint, shifts in meters from where it rests.")]
        public Pose[] poses;
        [Tooltip("Degrees it swings with every step.")]
        public Vector3 swing;
        [Tooltip("Grows out when the boss reaches this phase. 0 is always there.")]
        public int phase;
        [HideInInspector] public Vector3 rest;
    }

    [SerializeField] private BossController boss;
    [SerializeField] private LaneStrike strike;
    [SerializeField] private HazardAttack hazard;
    [Tooltip("The barricade it plants, or the shield it holds up. It takes cover while this is active.")]
    [SerializeField] private GameObject guard;
    [Tooltip("Meters the guard falls when it is planted. 0 leaves it where it is.")]
    [SerializeField] private float guardDrop;
    [Tooltip("One of a pair: only the body in the lane that is about to be hit winds up.")]
    [SerializeField] private bool isPair;
    [Tooltip("Meters for one step, as in the material and the mesh of the legs.")]
    [SerializeField] private float stride = 4.8f;
    [Tooltip("Meters it sinks between steps.")]
    [SerializeField] private float heave = 0.16f;
    [Tooltip("The first one carries the others.")]
    public Part[] parts = new Part[0];

#if !SWARM_SIM
    // Up for more than half of the warning, held, and down so fast that it lands with the hit.
    private const float RAISE_SHARE = 0.5f, FALL_FROM = 0.84f;
    private const float SETTLE_SECONDS = 0.45f, SLUMP_SECONDS = 0.35f;
    private const float TREMBLE = 1.3f; // Degrees, while it holds the weight up.
    private const float BREATH = 2.5f;
    private const float THROW_SECONDS = 0.12f, THROW_HOLD = 0.3f, KICK = 11f, KICK_SECONDS = 0.18f;
    private const float CHANNEL_SHAKE = 1.6f;
    private const float GUARD_GAP = 0.15f; // A shield that blinks counts as up.
    private const float PLANT_SECONDS = 0.28f;
    private const float WALK_SECONDS = 0.35f, GROW_SECONDS = 0.8f;

    private Pose[] from;
    private Pose[] shown;
    private BossStance stance;
    private float blend = 1f, blendSeconds = 1f;
    private float walking = 1f;
    private float[] grown;
    private int thrown;
    private float thrownTime = -1f, guardTime = -1f, plantedTime = -1f;
    private Vector3 guardRest;

    void Awake()
    {
        from = new Pose[parts.Length];
        shown = new Pose[parts.Length];
        grown = new float[parts.Length];
        for (int i = 0; i < parts.Length; i++)
        {
            shown[i] = parts[i].poses[0];
            grown[i] = parts[i].phase == 0 ? 1f : 0f;
        }
        if (guard != null) guardRest = guard.transform.localPosition;
    }

    void LateUpdate()
    {
        WatchGuard();
        WatchThrows();
        BossStance wanted = Wanted(out float seconds);
        if (wanted != stance)
        {
            stance = wanted;
            blend = 0f;
            blendSeconds = Mathf.Max(seconds, 0.02f);
            for (int i = 0; i < parts.Length; i++) from[i] = shown[i];
        }
        blend = Mathf.Min(1f, blend + Time.deltaTime / blendSeconds);
        // A blow falls faster and faster. Everything else starts and stops with its weight.
        float share = stance == BossStance.Strike ? blend * blend * blend : Mathf.SmoothStep(0f, 1f, blend);

        for (int i = 0; i < parts.Length; i++)
        {
            Pose pose = parts[i].poses[(int)stance];
            shown[i].angles = Vector3.Lerp(from[i].angles, pose.angles, share);
            shown[i].shift = Vector3.Lerp(from[i].shift, pose.shift, share);
            shown[i].hide = Mathf.Lerp(from[i].hide, pose.hide, share);
            if (boss.Phase >= parts[i].phase) grown[i] = Mathf.MoveTowards(grown[i], 1f, Time.deltaTime / GROW_SECONDS);
        }

        float body = -transform.position.z * Mathf.PI / stride, step = Mathf.Sin(body);
        // The same rhythm as the feet: up slowly, down hard.
        float sink = (Mathf.Abs(Mathf.Sin(body * 0.5f + 0.25f * step)) - 1f) * heave;
        walking = Mathf.MoveTowards(walking, stance == BossStance.Walk || stance == BossStance.Guard ? 1f : 0f, Time.deltaTime / WALK_SECONDS);
        float shake = blend < 1f ? 0f : stance == BossStance.WindUp ? Mathf.Sin(Time.time * 47f) * TREMBLE : stance == BossStance.Channel ? Mathf.Sin(Time.time * 39f) * CHANNEL_SHAKE : 0f;
        // It jerks forward with everything it throws.
        float kick = KICK * Mathf.Clamp01(1f - (Time.time - thrownTime) / KICK_SECONDS);
        if (thrownTime < 0f) kick = 0f;
        float breath = stance == BossStance.Open ? Mathf.Sin(Time.time * 5f) * BREATH : 0f;
        for (int i = 0; i < parts.Length; i++)
        {
            Vector3 angles = shown[i].angles + parts[i].swing * (step * walking), shift = shown[i].shift;
            if (i == 0)
            {
                angles.x += breath + shake * 0.4f - kick;
                shift.y += sink * walking;
            }
            else angles.x += shake;
            Place(i, angles, shift, (1f - shown[i].hide) * grown[i]);
        }
    }

    private void WatchGuard()
    {
        if (guard == null) return;
        if (guard.activeSelf)
        {
            if (guardTime < 0f || Time.time - guardTime > GUARD_GAP) plantedTime = Time.time;
            guardTime = Time.time;
        }
        if (guardDrop == 0f) return;
        // Falls like the weight it is, and stays where it lands.
        float fall = Mathf.Clamp01((Time.time - plantedTime) / PLANT_SECONDS);
        guard.transform.localPosition = guardRest + Vector3.up * (guardDrop * (1f - fall * fall));
    }

    private void WatchThrows()
    {
        if (hazard == null || hazard.Thrown == thrown) return;
        // Going back to 0 is a new attack. A cancelled one jumps ahead, which is not a throw either.
        if (hazard.Thrown == thrown + 1 || hazard.Thrown == 1) thrownTime = Time.time;
        thrown = hazard.Thrown;
    }

    private bool IsStriking => strike != null && strike.IsArmed && (!isPair || Mathf.Abs(strike.LaneX - transform.position.x) < 1.5f);

    private BossStance Wanted(out float seconds)
    {
        seconds = SETTLE_SECONDS;
        if (IsStriking)
        {
            if (strike.Progress < FALL_FROM)
            {
                seconds = strike.Duration * RAISE_SHARE;
                return BossStance.WindUp;
            }
            seconds = strike.Duration * (1f - FALL_FROM);
            return BossStance.Strike;
        }
        if (boss.IsVulnerable)
        {
            seconds = SLUMP_SECONDS;
            return BossStance.Open;
        }
        if (boss.IsChanneling) return BossStance.Channel;
        if (hazard != null && (hazard.IsThrowing || thrownTime >= 0f && Time.time - thrownTime < THROW_HOLD))
        {
            seconds = THROW_SECONDS;
            return BossStance.Throw;
        }
        return guard != null && guardTime >= 0f && Time.time - guardTime < GUARD_GAP ? BossStance.Guard : BossStance.Walk;
    }

    private void Place(int part, Vector3 angles, Vector3 shift, float size)
    {
        parts[part].joint.localScale = Vector3.one * size;
        parts[part].joint.localPosition = parts[part].rest + shift;
        parts[part].joint.localRotation = Quaternion.Euler(angles);
    }

    /// <summary>For review sheets: stands like this at once.</summary>
    public void Show(BossStance shownStance, int phase = 0)
    {
        for (int i = 0; i < parts.Length; i++)
        {
            Pose pose = parts[i].poses[(int)shownStance];
            Place(i, pose.angles, pose.shift, phase >= parts[i].phase ? 1f - pose.hide : 0f);
        }
        if (guard != null) guard.SetActive(shownStance == BossStance.Guard || isPair && shownStance == BossStance.WindUp);
    }
#endif
}