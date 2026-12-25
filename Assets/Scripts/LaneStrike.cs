using UnityEngine;

/// <summary>
/// A red strip over one whole lane. It fills from the boss toward the squad, and hits
/// anyone still in the lane when it is full.
/// </summary>
public class LaneStrike : MonoBehaviour
{
    private const float LENGTH = 32f;
    private const float REACH_BEHIND_SQUAD = 5f;
    private const float LANE_FILL = 0.9f;
    private const float THICKNESS = 0.02f;
    private const float IMPACT_HEIGHT = 1.5f;

    [SerializeField] private Transform warning;
    [SerializeField] private Transform fill;
    [SerializeField] private GameObject impactPrefab;
    [SerializeField] private int damage = 40;

    private Transform squad;
    private float laneX;
    private float laneWidth;
    private float duration;
    private float elapsed;

    public bool IsArmed => gameObject.activeSelf;

    /// <summary>How much of the warning has passed, from 0 to 1.</summary>
    public float Progress => Mathf.Clamp01(elapsed / duration);

    /// <summary>Seconds of the whole warning.</summary>
    public float Duration => duration;

    /// <summary>Center of the lane under attack.</summary>
    public float LaneX => laneX;

    public void Arm(Transform target, float x, float width, float warningTime)
    {
        squad = target;
        laneX = x;
        laneWidth = width;
        duration = warningTime;
        elapsed = 0f;
        gameObject.SetActive(true);
        AudioManager.Play(SoundId.BossAlarm);
        UpdateStrip();
    }

    /// <summary>Removes the warning without hitting anyone.</summary>
    public void Cancel()
    {
        gameObject.SetActive(false);
    }

    // Late, so the strip lines up with where the squad and the boss are this frame.
    void LateUpdate()
    {
        elapsed += Time.deltaTime;
        UpdateStrip();
        if (elapsed >= duration) Hit();
    }

    private void UpdateStrip()
    {
        float nearZ = squad.position.z - REACH_BEHIND_SQUAD;
        float filled = LENGTH * Mathf.Clamp01(elapsed / duration);
        float width = laneWidth * LANE_FILL;

        warning.SetPositionAndRotation(new Vector3(laneX, 0.05f, nearZ + LENGTH * 0.5f), Quaternion.identity);
        warning.localScale = new Vector3(width, THICKNESS, LENGTH);
        fill.SetPositionAndRotation(new Vector3(laneX, 0.08f, nearZ + LENGTH - filled * 0.5f), Quaternion.identity);
        fill.localScale = new Vector3(width, THICKNESS, filled);
    }

    private void Hit()
    {
        gameObject.SetActive(false);

        AudioManager.Play(SoundId.BossSlam);
        HapticsManager.Play(HapticCue.BossSlam);
        CombatFx.SlamKick(laneX);
        var center = new Vector3(laneX, 0f, squad.position.z - REACH_BEHIND_SQUAD + LENGTH * 0.5f);
        GameObject impact = PoolManager.Instance.Spawn(impactPrefab, center, Quaternion.identity);
        impact.GetComponent<PooledEffect>().Play(new Vector3(laneWidth * LANE_FILL, IMPACT_HEIGHT, LENGTH));

#if SWARM_SIM
        SwarmTelemetry.NextHit = HitSource.Slam;
#endif
        if (Mathf.Abs(squad.position.x - laneX) < laneWidth * 0.5f) PlayerManager.Instance.TakeHit(damage);
    }
}