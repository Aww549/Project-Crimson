using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

/// <summary>
/// Moves the squad forward and snaps it between the two lanes.
/// Lane input: A/D, the arrow keys, a horizontal swipe, or a tap on either half of the screen.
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
        public Vector2 start;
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

    void Update()
    {
        // Always move forward
        transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);

        ReadKeyboard();
        ReadTouches();
        ReadMouse();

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
            press.start = position;
            press.isTracking = !IsOverUI(position);
        }

        if (!press.isTracking) return;

        // Swipes act as soon as they are long enough, without waiting for the finger to lift.
        float dragX = position.x - press.start.x;
        float dragY = position.y - press.start.y;
        if (Mathf.Abs(dragX) >= Screen.width * swipeThreshold && Mathf.Abs(dragX) > Mathf.Abs(dragY))
        {
            SnapToLane(dragX < 0f ? LEFT_LANE : RIGHT_LANE);
            press.isTracking = false;
            return;
        }

        if (button.wasReleasedThisFrame)
        {
            // A long vertical drag is neither a swipe nor a tap.
            if (Mathf.Abs(dragY) < Screen.width * swipeThreshold)
            {
                SnapToLane(press.start.x < Screen.width * 0.5f ? LEFT_LANE : RIGHT_LANE);
            }
            press.isTracking = false;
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
