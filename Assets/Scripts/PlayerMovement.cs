using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

/// <summary>
/// Moves the squad forward and snaps it between the two lanes.
/// Lane input: A/D, the arrow keys, a tap on either half of the screen, or a swipe. A finger that stays down keeps
/// steering, so the squad can slide left and right and back without lifting it.
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    private const int LEFT_LANE = 0;
    private const int RIGHT_LANE = 1;
    private const int MAX_TOUCHES = 10;

    // One finger, or the mouse. Tracked separately, so one thumb can hold the skill button while the other swipes.
    private struct Press
    {
        public bool isTracking;
        /// <summary>True once it has moved too far to be a tap.</summary>
        public bool hasDragged;
        public Vector2 start;
        /// <summary>Where the next swipe is measured from.</summary>
        public Vector2 anchor;
    }

    [Header("Movement Stats")]
    public float moveSpeed = 5f;
    public float laneChangeSpeed = 15f;

    [Header("Lane Info")]
    public float laneDistance = 6f;
    private int targetLane = LEFT_LANE;

    [Header("Touch")]
    [Tooltip("How far a drag must travel to count as a swipe, as a fraction of screen width.")]
    [Range(0.01f, 0.3f)] public float swipeThreshold = 0.06f;

    private readonly Press[] touchPresses = new Press[MAX_TOUCHES];
    private Press mousePress;
    private readonly List<RaycastResult> uiHits = new List<RaycastResult>();

    /// <summary>Center of the lane the squad is in, or snapping to. The other lane is its negative.</summary>
    public float LaneX => (targetLane - 0.5f) * laneDistance;

    /// <summary>0 is the left lane, 1 is the right.</summary>
    public void SnapToLane(int lane)
    {
        targetLane = lane;
    }

#if !SWARM_SIM
    /// <summary>The share of its speed the squad walks at. Only slows once a run is won.</summary>
    public float Pace { get; set; } = 1f;
#endif

    void Update()
    {
        // Always move forward
#if SWARM_SIM
        transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
#else
        transform.Translate(Vector3.forward * moveSpeed * Pace * Time.deltaTime);
        if (RunManager.Instance.State == RunState.Running)
#endif
        {
            ReadKeyboard();
            ReadTouches();
            ReadMouse();
        }

        Vector3 targetPosition = transform.position;
        targetPosition.x = LaneX;
        transform.position = Vector3.Lerp(transform.position, targetPosition, laneChangeSpeed * Time.deltaTime);
    }

    private void ReadKeyboard()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame) SnapToLane(LEFT_LANE);
        if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame) SnapToLane(RIGHT_LANE);
    }

    private void ReadTouches()
    {
        Touchscreen screen = Touchscreen.current;
        if (screen == null) return;

        int count = Mathf.Min(screen.touches.Count, MAX_TOUCHES);
        for (int i = 0; i < count; i++)
        {
            TouchControl touch = screen.touches[i];
            ReadPress(ref touchPresses[i], touch.press, touch.position.ReadValue());
        }
    }

    // Lets swipes and taps be tested on desktop.
    private void ReadMouse()
    {
        Mouse mouse = Mouse.current;
        if (mouse != null) ReadPress(ref mousePress, mouse.leftButton, mouse.position.ReadValue());
    }

    private void ReadPress(ref Press press, ButtonControl button, Vector2 position)
    {
        if (button.wasPressedThisFrame)
        {
            press.start = press.anchor = position;
            press.hasDragged = false;
            press.isTracking = !IsOverUI(position);
        }

        if (!press.isTracking) return;

        ReadDrag(ref press, position);

        if (!button.wasReleasedThisFrame) return;
        if (!press.hasDragged) SnapToLane(press.start.x < Screen.width * 0.5f ? LEFT_LANE : RIGHT_LANE);
        press.isTracking = false;
    }

    // Acts as soon as a drag is long enough, then measures the next one from there.
    private void ReadDrag(ref Press press, Vector2 position)
    {
        Vector2 drag = position - press.anchor;
        float reach = Screen.width * swipeThreshold;
        if (Mathf.Abs(drag.x) >= reach && Mathf.Abs(drag.x) > Mathf.Abs(drag.y))
        {
            SnapToLane(drag.x < 0f ? LEFT_LANE : RIGHT_LANE);
            press.hasDragged = true;
            press.anchor = position;
        }
        else if (Mathf.Abs(drag.y) >= reach)
        {
            // A vertical drag is neither a swipe nor a tap, but the finger can still turn sideways from here.
            press.hasDragged = true;
            press.anchor = position;
        }
        else if (press.hasDragged && drag.x > 0f == (targetLane == RIGHT_LANE))
        {
            // Already in that lane, so follow the finger. Turning back then always takes the same short distance.
            press.anchor.x = position.x;
        }
    }

    // Raycasts directly, because the UI module may not have seen this frame's touch yet.
    private bool IsOverUI(Vector2 screenPosition)
    {
        if (EventSystem.current == null) return false;

        var eventData = new PointerEventData(EventSystem.current) { position = screenPosition };
        EventSystem.current.RaycastAll(eventData, uiHits);
        return uiHits.Count > 0;
    }
}
