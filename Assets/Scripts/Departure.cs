using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The end of a won run. Weapons go down and the squad falls into a walk. The camera comes down behind them, the vehicle rolls
/// past, and all of them go on into a bank of mist that stands across the road: first the vehicle, then the squad, then the camera. Once it sees nothing but mist, the
/// results come out of it, so nothing ever freezes. A tap brings them at once. Only for show: the run is settled and saved
/// before it starts. A swarm build never makes one.
/// </summary>
public class Departure : MonoBehaviour
{
#if !SWARM_SIM
    private const float SKIP_AFTER = 0.4f; // So the last swipe of the run does not skip it.
    private const float GLIDE_SECONDS = 1.15f; // The camera, down from where it was.
    private const float WALK = 0.33f, SLOWS_IN = 1.1f; // The share of its speed the squad walks at once nothing is after it.
    private const float LOWERS_AFTER = 0.25f, LOWERS_IN = 0.9f;
    private const float CLOSER_AFTER = 1f, CLOSER_IN = 3.2f, CLOSER = 7.5f; // The camera catches up with them in the mist.
    private const float BANK_SECONDS = 1.3f, BANK_AFTER_STOP = 13f; // How long the squad walks until it is there, or how far it is from where the vehicle stops for them.
    private const float SLOWER = 0.66f; // The camera, compared with the vehicle that takes the squad along.
    private const float CLOSES_BEFORE = 9f, CLOSED_AFTER = 1f, CLOSED_END = 4f; // The fog around the camera, in meters from the front of the bank.
    private const float LONGEST = 8f, REST_AFTER = 1.2f;

    private PlayerMovement movement;
    private PlayerVisuals visuals;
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
        departure.visuals = squad.playerVisuals;
        departure.convoy = convoy;
        departure.isPickingUp = isPickingUp && convoy != null;
        departure.onDone = whenDone;
        departure.SetOut();
    }

    private void SetOut()
    {
        squadFrom = movement.transform.position.z;
        if (convoy != null) convoy.Arrive(isPickingUp);
        bankAt = isPickingUp ? convoy.StopsAt + BANK_AFTER_STOP : squadFrom + movement.moveSpeed * (SLOWS_IN * (1f + WALK) * 0.5f + WALK * (BANK_SECONDS - SLOWS_IN));
        convoyFrom = isPickingUp ? convoy.StopsAt : 0f;
        clear = new Vector2(RenderSettings.fogStartDistance, RenderSettings.fogEndDistance);
        MistBank.Create(bankAt);
        view = FindAnyObjectByType<CameraFollow>();
        if (view != null) view.Chase(movement.LaneX, GLIDE_SECONDS);
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        visuals.Lowered = Mathf.Clamp01((elapsed - LOWERS_AFTER) / LOWERS_IN);
        if (!isPickingUp) movement.Pace = Mathf.Lerp(1f, WALK, elapsed / SLOWS_IN);
        float ahead = movement.transform.position.z;
        if (isPickingUp && convoy.IsLeaving) ahead += Mathf.Max(0f, convoy.transform.position.z - convoyFrom) * SLOWER;
        else if (!isPickingUp) ahead += CLOSER * Mathf.SmoothStep(0f, 1f, (elapsed - CLOSER_AFTER) / CLOSER_IN);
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
