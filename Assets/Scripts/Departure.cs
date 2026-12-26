using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The end of a won run. The camera comes down behind the squad, the vehicle rolls past, and all of them go on into a bank of
/// mist that stands across the road: first the vehicle, then the squad, then the camera. Once it sees nothing but mist, the
/// results come out of it, so nothing ever freezes. A tap brings them at once. Only for show: the run is settled and saved
/// before it starts. A swarm build never makes one.
/// </summary>
public class Departure : MonoBehaviour
{
#if !SWARM_SIM
    private const float SKIP_AFTER = 0.4f; // So the last swipe of the run does not skip it.
    private const float GLIDE_SECONDS = 1.15f; // The camera, down from where it was.
    private const float HASTE = 1.5f, HASTE_SECONDS = 1f; // The squad breaks into a run.
    private const float BANK_SECONDS = 1.95f, BANK_AFTER_STOP = 15f; // How long the squad runs until it is there, or how far it is from where the vehicle stops for them.
    private const float SLOWER = 0.66f; // The camera, compared with the vehicle that takes the squad along.
    private const float CLOSES_BEFORE = 7f, CLOSED_AFTER = 2.5f, CLOSED_END = 4f; // The fog around the camera, in meters from the front of the bank.
    private const float LONGEST = 8f, REST_AFTER = 1.2f;

    private PlayerMovement movement;
    private CameraFollow view;
    private Convoy convoy;
    private Action onDone;
    private bool isPickingUp, isSkipPressed;
    private float elapsed, bankAt, squadFrom, convoyFrom;
    private float? closedAt;
    private Vector2 clear;

    /// <summary>The vehicle can be null. Says when it is time for the results.</summary>
    public static void Begin(PlayerManager squad, Convoy convoy, bool isPickingUp, Action whenDone)
    {
        int stage = RunManager.Instance.StageNumber;
        RoadMap.Prepare(stage > 0 ? stage : CampaignRules.ENDLESS_STAGE);
        var departure = new GameObject("Departure").AddComponent<Departure>();
        departure.movement = squad.GetComponent<PlayerMovement>();
        departure.convoy = convoy;
        departure.isPickingUp = isPickingUp && convoy != null;
        departure.onDone = whenDone;
        departure.SetOut();
    }

    private void SetOut()
    {
        squadFrom = movement.transform.position.z;
        if (convoy != null) convoy.Arrive(isPickingUp);
        bankAt = isPickingUp ? convoy.StopsAt + BANK_AFTER_STOP : squadFrom + movement.moveSpeed * (HASTE_SECONDS * (1f + HASTE) * 0.5f + HASTE * (BANK_SECONDS - HASTE_SECONDS));
        convoyFrom = isPickingUp ? convoy.StopsAt : 0f;
        clear = new Vector2(RenderSettings.fogStartDistance, RenderSettings.fogEndDistance);
        MistBank.Create(bankAt);
        view = FindAnyObjectByType<CameraFollow>();
        if (view != null) view.Chase(movement.LaneX, GLIDE_SECONDS);
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        if (!isPickingUp) movement.Pace = Mathf.Lerp(1f, HASTE, elapsed / HASTE_SECONDS);
        float ahead = movement.transform.position.z;
        if (isPickingUp && convoy.IsLeaving) ahead += Mathf.Max(0f, convoy.transform.position.z - convoyFrom) * SLOWER;
        if (view != null) view.ChasePoint = ahead;
        CloseIn();
        if (onDone != null) ReadSkip();
    }

    // The fog of the road only moves once the camera is in the bank itself.
    private void CloseIn()
    {
        float into = view != null ? view.transform.position.z - bankAt : 0f;
        float closed = view != null ? Mathf.Clamp01(Mathf.InverseLerp(-CLOSES_BEFORE, CLOSED_AFTER, into)) : 1f;
        RenderSettings.fogEndDistance = clear.y * Mathf.Pow(CLOSED_END / clear.y, closed); // In equal steps to the eye.
        RenderSettings.fogStartDistance = Mathf.Min(clear.x * (1f - closed), RenderSettings.fogEndDistance * 0.5f) * (1f - closed);
        if (!closedAt.HasValue && (closed >= 1f || elapsed >= LONGEST)) closedAt = elapsed;
        if (!closedAt.HasValue) return;
        Finish();
        if (elapsed < closedAt.Value + REST_AFTER) return;
        // Nobody can see them anymore.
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
