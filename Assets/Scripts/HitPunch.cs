using UnityEngine;

/// <summary>
/// How one enemy reacts to a hit. Bosses get a hit-stop: for a moment the visual swells and stands still, then catches up
/// with its body. With a recoil it is thrown back and twisted instead, to the other side with every hit, so constant fire
/// still shows each one.
/// Only the visual child moves, so its hitbox and the game clock never notice.
/// Only runs while a punch is showing, so leave the component disabled on prefabs.
/// </summary>
[DefaultExecutionOrder(50)] // After the boss has moved in its own LateUpdate.
public class HitPunch : MonoBehaviour
{
    private const float DURATION = 0.04f;
    // Constant fire must not freeze the visual for good.
    private const float MIN_INTERVAL = 0.12f;
    private const float SWELL = 1.1f;

    private const float RECOIL_RISE = 0.035f;
    private const float RECOIL_SETTLE = 0.24f;
    private const float RECOIL_SHIFT = 0.012f; // Meters away from the squad for each degree.
    private const float RECOIL_TWIST = 0.85f; // Degrees around for each degree back.
    private const float RECOIL_ROLL = 0.4f;

    [Tooltip("A child with no collider on it or below it.")]
    [SerializeField] private Transform visual;
    [Tooltip("How far it is thrown back, in degrees. 0 gives a hit-stop.")]
    [SerializeField] private float recoil;
    [Tooltip("Seconds it stays there before it settles. Makes heavy ones look heavy.")]
    [SerializeField] private float hold;

    private Vector3 restPosition;
    private Vector3 restScale;
    private Quaternion restRotation;
    private Vector3 heldPosition;
    private float startTime = float.NegativeInfinity;
    private float side = 1f;
    // How far back, and how far to one side, as shares of the recoil.
    private Vector2 start;
    private Vector2 pose;

    void Awake()
    {
        restPosition = visual.localPosition;
        restScale = visual.localScale;
        restRotation = visual.localRotation;
    }

    public void Punch()
    {
        if (Time.time < startTime + MIN_INTERVAL) return;

        startTime = Time.time;
        enabled = true;
        if (recoil > 0f)
        {
            start = pose; // Another hit pushes on from here.
            side = -side;
            return;
        }
        heldPosition = visual.position;
        visual.localScale = restScale * SWELL;
    }

    void LateUpdate()
    {
        float elapsed = Time.time - startTime;
        if (elapsed >= (recoil > 0f ? RECOIL_RISE + hold + RECOIL_SETTLE : DURATION)) enabled = false;
        else if (recoil > 0f) ShowRecoil(elapsed);
        else visual.position = heldPosition;
    }

    private void ShowRecoil(float elapsed)
    {
        var peak = new Vector2(1f, side);
        float left = 1f - Mathf.Clamp01((elapsed - RECOIL_RISE - hold) / RECOIL_SETTLE);
        pose = elapsed < RECOIL_RISE ? Vector2.Lerp(start, peak, elapsed / RECOIL_RISE) : peak * (left * left);
        visual.localPosition = restPosition + Vector3.forward * (RECOIL_SHIFT * recoil * pose.x);
        visual.localRotation = Quaternion.Euler(recoil * pose.x, recoil * RECOIL_TWIST * pose.y, recoil * RECOIL_ROLL * pose.y) * restRotation;
    }

    // Also runs when a pooled object is released mid-punch.
    void OnDisable()
    {
        visual.localPosition = restPosition;
        visual.localScale = restScale;
        if (recoil <= 0f) return;
        visual.localRotation = restRotation;
        pose = Vector2.zero;
    }
}
