using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The end of a won run. The camera stays where it is, the vehicle picks up speed, and the mist takes it, or the squad if it is
/// on foot. The results come up while that still goes on, so nothing ever freezes. A tap brings them at once. Only for show:
/// the run is settled and saved before it starts. A swarm build never makes one.
/// </summary>
public class Departure : MonoBehaviour
{
#if !SWARM_SIM
    private const float SKIP_AFTER = 0.4f; // So the last swipe of the run does not skip it.
    private const float SECONDS = 2.1f, CAMERA_SECONDS = 0.8f;
    private const float REST_AFTER = 3f; // Nobody can see them anymore.
    private const float HASTE = 1.75f, HASTE_SECONDS = 1.4f;
    private const float MIST_SECONDS = 2.3f, MIST_START = 17f, MIST_END = 56f; // From the camera.

    private PlayerMovement movement;
    private Convoy convoy;
    private Action onDone;
    private bool isLeaving, isPickingUp, isSkipPressed;
    private float elapsed, gone;
    private Vector2 clear;

    /// <summary>The vehicle can be null. Says when it is time for the results.</summary>
    public static void Begin(PlayerManager squad, Convoy convoy, bool isPickingUp, Action whenDone)
    {
        var departure = new GameObject("Departure").AddComponent<Departure>();
        departure.movement = squad.GetComponent<PlayerMovement>();
        departure.convoy = convoy;
        departure.isPickingUp = isPickingUp && convoy != null;
        departure.onDone = whenDone;
        int stage = RunManager.Instance.StageNumber;
        RoadMap.Prepare(stage > 0 ? stage : CampaignRules.ENDLESS_STAGE);
        if (convoy != null) convoy.Arrive(departure.isPickingUp);
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        if (!isLeaving && (convoy == null || convoy.IsLeaving)) Leave();
        if (isLeaving) Go();
        if (onDone != null) ReadSkip();
    }

    private void Leave()
    {
        isLeaving = true;
        clear = new Vector2(RenderSettings.fogStartDistance, RenderSettings.fogEndDistance);
        var view = FindAnyObjectByType<CameraFollow>();
        if (view != null) view.Stay(CAMERA_SECONDS);
        // They move whatever is behind the squad to the front, and from here on the camera still sees that.
        foreach (RoadManager road in FindObjectsByType<RoadManager>()) road.enabled = false;
        foreach (RoadsideManager roadside in FindObjectsByType<RoadsideManager>()) roadside.enabled = false;
    }

    private void Go()
    {
        gone += Time.deltaTime;
        float mist = Mathf.SmoothStep(0f, 1f, gone / MIST_SECONDS);
        RenderSettings.fogStartDistance = Mathf.Lerp(clear.x, Mathf.Min(clear.x, MIST_START), mist);
        RenderSettings.fogEndDistance = Mathf.Lerp(clear.y, Mathf.Min(clear.y, MIST_END), mist);
        if (!isPickingUp) movement.Pace = Mathf.Lerp(1f, HASTE, gone / HASTE_SECONDS);
        if (gone >= SECONDS) Finish();
        if (gone < SECONDS + REST_AFTER) return;
        movement.Pace = 0f;
        if (convoy != null) convoy.gameObject.SetActive(false);
        enabled = false;
    }

    // Counts a press only from its start to its release, so it can never carry on into a button of the results.
    private void ReadSkip()
    {
        Keyboard keyboard = Keyboard.current;
        if (elapsed >= SKIP_AFTER && keyboard != null && (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame))
        {
            Finish();
            return;
        }
        Pointer pointer = Pointer.current;
        if (pointer == null) return;
        if (pointer.press.wasPressedThisFrame) isSkipPressed = elapsed >= SKIP_AFTER;
        if (pointer.press.wasReleasedThisFrame && isSkipPressed) Finish();
    }

    private void Finish()
    {
        Action done = onDone;
        onDone = null;
        done?.Invoke();
    }
#endif
}
