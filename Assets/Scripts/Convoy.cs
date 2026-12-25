using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The vehicle the squad clears the road for. It drives behind them at the start, then holds back, stays out of sight
/// during the fight and comes up the road after a win. After a boss, or an extraction, it takes the squad with it. Only for
/// show: the run is settled and saved before it arrives. A swarm build never makes one.
/// </summary>
public class Convoy : MonoBehaviour
{
    [Tooltip("Everything that sinks and lifts on the springs.")]
    [SerializeField] private Transform body;
    [SerializeField] private GameObject brakeLights;
    [Tooltip("From the middle of the vehicle to its front.")]
    [SerializeField] private float nose = 3f;
    [Tooltip("From the middle of the vehicle to the door the squad climbs in through, and how high its floor is.")]
    [SerializeField] private Vector2 door = new Vector2(3f, 0.8f);

#if !SWARM_SIM
    private enum State { Waiting, Hidden, Escorting, PickingUp }

    private const string FOLDER = "Convoy/";
    private const int LAST_STAGE = 30, STAGES_PER_ARC = 5;
    // One for every boss arc. The squad goes into the last one alone, and the ambulance only comes when it is over.
    private static readonly string[] VEHICLES = { "CampPickup", "FuelTanker", "WorkTruck", "MedicineTruck", "ArmoredAmbulance" };

    // The start
    private const float WIDE_HOLD = 1f, WIDE_SECONDS = 1.5f, GAP = 1.2f, OUT_OF_SIGHT = 16f;
    private const float FOLLOW_SECONDS = 1.1f, HOLD_BACK_SECONDS = 1.6f; // Behind the squad, then braking to a stand.
    private static readonly Vector3 WIDE = new Vector3(0f, 2.5f, -5.5f);
    // The arrival
    private const float HIDDEN_BEHIND = 13f; // The camera sees about 5 meters behind the squad.
    private const float ESCORT_AHEAD = 7f, CATCH_UP_SECONDS = 1.4f, ESCORT_SECONDS = 2.1f;
    // The pick-up
    private const float HALT_SECONDS = 0.7f, STOP_SECONDS = 1.3f, DOOR_AHEAD = 2.6f, BOARD_AT = 0.8f, DOOR_SHUTS = 0.2f, PULL_AWAY = 9f, LEAVE_SECONDS = 0.9f;
    private const float LONGEST_BOARDING = 2.5f; // Never keeps the results waiting, whatever happens.
    private const float SKIP_AFTER = 0.4f; // So the last swipe of the run does not skip it.
    // On its springs
    private const float RUMBLE = 0.015f, MAX_PITCH = 3f, PITCH_PER_ACCELERATION = 0.16f, PITCH_SPEED = 14f;

    private PlayerManager squad;
    private PlayerMovement movement;
    private State state;
    private Action onDone;
    private float elapsed, from, to, pitch, speed, lastZ, squadSpeed;
    private float? leavingAt;
    private bool isSkipPressed;

    /// <summary>The vehicle of a stage. Null if the squad is on its own there.</summary>
    public static string NameOf(int stageNumber)
    {
        int arc = stageNumber == LAST_STAGE ? VEHICLES.Length - 1 : Mathf.Max(0, stageNumber - 1) / STAGES_PER_ARC;
        return arc < VEHICLES.Length ? VEHICLES[arc] : null;
    }

    private static Convoy PrefabOf(int stageNumber)
    {
        string name = NameOf(stageNumber);
        return name != null ? Resources.Load<Convoy>(FOLDER + name) : null;
    }

    /// <summary>
    /// The same vehicle outside of a run, only to look at, with its lights on. Null if there is none. Once the campaign is won,
    /// the last one stays.
    /// </summary>
    public static Convoy Show(int stageNumber, Transform place)
    {
        Convoy prefab = PrefabOf(Mathf.Min(stageNumber, LAST_STAGE));
        if (prefab == null) return null;
        Convoy shown = Instantiate(prefab, place);
        shown.enabled = false;
        shown.brakeLights.SetActive(true);
        return shown;
    }

    /// <summary>What hangs on its springs.</summary>
    public Transform Body => body;

    /// <summary>The middle of the open back, on the floor.</summary>
    public Vector3 Door => new Vector3(0f, door.y, -door.x);

    /// <summary>The vehicle of this stage, right behind the squad unless a boss is ahead. Null if the squad is on its own.</summary>
    public static Convoy Create(PlayerManager squad, int stageNumber, bool hasBoss)
    {
        Convoy prefab = PrefabOf(stageNumber);
        if (prefab == null) return null;

        Convoy convoy = Instantiate(prefab);
        convoy.squad = squad;
        convoy.movement = squad.GetComponent<PlayerMovement>();
        if (hasBoss) convoy.Hide();
        else convoy.Wait();
        return convoy;
    }

    private void Wait()
    {
        state = State.Waiting;
        float behind = squad.playerVisuals.StartingDepth + GAP;
        MoveTo(0f, squad.transform.position.z - behind - nose);
        from = lastZ = transform.position.z;
        speed = squadSpeed = movement.moveSpeed;
        brakeLights.SetActive(false);
        var view = FindAnyObjectByType<CameraFollow>();
        if (view != null) view.OpenWide(WIDE, WIDE_HOLD, WIDE_SECONDS);
    }

    private void Hide()
    {
        state = State.Hidden;
        gameObject.SetActive(false);
    }

    /// <summary>Comes up the road behind the squad, and says when it is done. A tap ends it early.</summary>
    public void Arrive(bool isPickingUp, Action whenDone)
    {
        onDone = whenDone;
        elapsed = 0f;
        leavingAt = null;
        state = isPickingUp ? State.PickingUp : State.Escorting;
        float z = squad.transform.position.z;
        squadSpeed = movement.moveSpeed;
        from = z - HIDDEN_BEHIND - nose;
        to = z + squadSpeed * HALT_SECONDS * 0.5f + DOOR_AHEAD + door.x; // Where the squad will have stopped.
        brakeLights.SetActive(false);
        gameObject.SetActive(true);
        MoveTo(-movement.LaneX, from); // The lane the squad is not in.
        lastZ = from;
        speed = squadSpeed;
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        switch (state)
        {
            case State.Waiting:
                Follow();
                break;
            case State.Escorting:
                Escort();
                break;
            case State.PickingUp:
                PickUp();
                break;
        }
        if (state == State.Escorting || state == State.PickingUp) ReadSkip();
    }

    void LateUpdate() => Sway();

    // Sets out with the squad, then lets them go ahead and clear the road.
    private void Follow()
    {
        float braking = Mathf.Clamp(elapsed - FOLLOW_SECONDS, 0f, HOLD_BACK_SECONDS), following = Mathf.Min(elapsed, FOLLOW_SECONDS);
        MoveTo(0f, from + squadSpeed * (following + braking - braking * braking / (2f * HOLD_BACK_SECONDS)));
        if (braking > 0f && !brakeLights.activeSelf) brakeLights.SetActive(true);
        if (squad.transform.position.z - transform.position.z > OUT_OF_SIGHT + nose) Hide();
    }

    // Overtakes the squad, then keeps pace with them.
    private void Escort()
    {
        float left = 1f - Mathf.Clamp01(elapsed / CATCH_UP_SECONDS);
        float ahead = Mathf.Lerp(ESCORT_AHEAD, -HIDDEN_BEHIND - nose, left * left);
        MoveTo(transform.position.x, squad.transform.position.z + ahead);
        if (elapsed >= ESCORT_SECONDS) Finish();
    }

    private void PickUp()
    {
        movement.Pace = 1f - Mathf.Clamp01(elapsed / HALT_SECONDS);
        if (elapsed < STOP_SECONDS)
        {
            float left = 1f - elapsed / STOP_SECONDS;
            MoveTo(transform.position.x, Mathf.Lerp(to, from, left * left));
            if (elapsed > STOP_SECONDS * 0.35f && !brakeLights.activeSelf) brakeLights.SetActive(true);
        }
        else if (!leavingAt.HasValue) MoveTo(transform.position.x, to);

        PlayerVisuals visuals = squad.playerVisuals;
        if (elapsed >= BOARD_AT && !visuals.IsBoarding) visuals.Board(transform, new Vector3(0f, door.y, -door.x));
        if (!leavingAt.HasValue)
        {
            if (elapsed >= STOP_SECONDS && (visuals.IsAboard || elapsed > BOARD_AT + LONGEST_BOARDING)) leavingAt = elapsed + DOOR_SHUTS;
            return;
        }

        float gone = elapsed - leavingAt.Value;
        if (gone < 0f) return;
        if (brakeLights.activeSelf) brakeLights.SetActive(false);
        MoveTo(transform.position.x, to + PULL_AWAY * 0.5f * gone * gone);
        if (gone >= LEAVE_SECONDS) Finish();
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

    private void MoveTo(float x, float z) => transform.position = new Vector3(x, 0f, z);

    // The nose sinks under the brakes and lifts as it pulls away.
    private void Sway()
    {
        float step = Time.deltaTime;
        if (step <= 0f) return;
        float newSpeed = (transform.position.z - lastZ) / step;
        lastZ = transform.position.z;
        float target = Mathf.Clamp((speed - newSpeed) / step * PITCH_PER_ACCELERATION, -MAX_PITCH, MAX_PITCH);
        speed = newSpeed;
        pitch = Mathf.MoveTowards(pitch, target, PITCH_SPEED * step);
        body.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        body.localPosition = new Vector3(0f, Mathf.Sin(Time.time * 47f) * RUMBLE, 0f);
    }
#endif
}
