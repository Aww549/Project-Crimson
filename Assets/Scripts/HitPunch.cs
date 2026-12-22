using UnityEngine;

/// <summary>
/// Hit-stop for one enemy: for a moment its visual swells and stands still, then catches up with its body.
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

    [Tooltip("A child with no collider on it or below it.")]
    [SerializeField] private Transform visual;

    private Vector3 restPosition;
    private Vector3 restScale;
    private Vector3 heldPosition;
    private float startTime = float.NegativeInfinity;

    void Awake()
    {
        restPosition = visual.localPosition;
        restScale = visual.localScale;
    }

    public void Punch()
    {
        if (Time.time < startTime + MIN_INTERVAL) return;

        startTime = Time.time;
        heldPosition = visual.position;
        visual.localScale = restScale * SWELL;
        enabled = true;
    }

    void LateUpdate()
    {
        if (Time.time >= startTime + DURATION) enabled = false;
        else visual.position = heldPosition;
    }

    // Also runs when a pooled object is released mid-punch.
    void OnDisable()
    {
        visual.localPosition = restPosition;
        visual.localScale = restScale;
    }
}
