using UnityEngine;

/// <summary>A whole lane that hurts to stand in for a while. Always follows a LaneStrike on the same lane.</summary>
public class LaneFlood : MonoBehaviour
{
    private const float LENGTH = 32f;
    private const float REACH_BEHIND_SQUAD = 5f;
    private const float LANE_FILL = 0.9f;
    private const float THICKNESS = 0.12f;
    private const float HIT_INTERVAL = 1.2f;
    // The strip shrinks away over the last moments, so its end is never a surprise.
    private const float SHRINK_TIME = 1f;

    [SerializeField] private Transform strip;
    [SerializeField] private int damage = 20;

    private Transform squad;
    private float width;
    private float timeLeft;
    private float nextHitTime;

    public bool IsActive => gameObject.activeSelf;
    /// <summary>Center of the lane it covers.</summary>
    public float LaneX { get; private set; }

    public void Begin(Transform target, float x, float laneWidth, float seconds)
    {
        squad = target;
        LaneX = x;
        width = laneWidth;
        timeLeft = seconds;
        nextHitTime = Time.time + HIT_INTERVAL; // The strike before it has just hit.
        gameObject.SetActive(true);
        Place();
    }

    public void Stop()
    {
        gameObject.SetActive(false);
    }

    // Late, so it lines up with where the squad is this frame.
    void LateUpdate()
    {
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            Stop();
            return;
        }

        Place();
        if (Time.time < nextHitTime || Mathf.Abs(squad.position.x - LaneX) >= width * 0.5f) return;
        nextHitTime = Time.time + HIT_INTERVAL;
#if SWARM_SIM
        SwarmTelemetry.NextHit = HitSource.Hazard;
#endif
        PlayerManager.Instance.TakeHit(damage);
    }

    private void Place()
    {
        float shown = Mathf.Clamp01(timeLeft / SHRINK_TIME);
        strip.SetPositionAndRotation(new Vector3(LaneX, 0.06f, squad.position.z - REACH_BEHIND_SQUAD + LENGTH * 0.5f), Quaternion.identity);
        strip.localScale = new Vector3(width * LANE_FILL * shown, THICKNESS, LENGTH);
    }
}
