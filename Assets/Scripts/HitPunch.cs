using UnityEngine;

/// <summary>
/// How one enemy reacts to a hit. The heavy ones get a hit-stop: for a moment the visual swells and stands still, then
/// catches up with its body. With a recoil it tips back instead, and settles.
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

    private const float RECOIL_RISE = 0.03f;
    private const float RECOIL_SETTLE = 0.13f;
    private const float RECOIL_SHIFT = 0.12f; // Away from the squad, so the feet stay about where they were.

    [Tooltip("A child with no collider on it or below it.")]
    [SerializeField] private Transform visual;
    [Tooltip("How far it tips back, in degrees. 0 gives a hit-stop, and leaves the rotation to LumberSway.")]
    [SerializeField] private float recoil;

    private Vector3 restPosition;
    private Vector3 restScale;
    private Quaternion restRotation;
    private Vector3 heldPosition;
    private float startTime = float.NegativeInfinity;
    private float startLean; // Both from 0, upright, to 1.
    private float lean;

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
            startLean = lean; // Another hit pushes on from here.
            return;
        }
        heldPosition = visual.position;
        visual.localScale = restScale * SWELL;
    }

    void LateUpdate()
    {
        float elapsed = Time.time - startTime;
        if (elapsed >= (recoil > 0f ? RECOIL_RISE + RECOIL_SETTLE : DURATION)) enabled = false;
        else if (recoil > 0f) ShowRecoil(elapsed);
        else visual.position = heldPosition;
    }

    private void ShowRecoil(float elapsed)
    {
        float left = 1f - Mathf.Clamp01((elapsed - RECOIL_RISE) / RECOIL_SETTLE);
        lean = elapsed < RECOIL_RISE ? Mathf.Lerp(startLean, 1f, elapsed / RECOIL_RISE) : left * left;
        visual.localPosition = restPosition + Vector3.forward * (RECOIL_SHIFT * lean);
        visual.localRotation = Quaternion.Euler(recoil * lean, 0f, 0f) * restRotation;
    }

    // Also runs when a pooled object is released mid-punch.
    void OnDisable()
    {
        visual.localPosition = restPosition;
        visual.localScale = restScale;
        if (recoil <= 0f) return;
        visual.localRotation = restRotation;
        lean = 0f;
    }
}
