using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>
/// Moves the squad forward and snaps it between the two lanes.
/// Lane input: A/D, the arrow keys, a horizontal swipe, or a tap on either half of the screen.
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    private const int LEFT_LANE = 0;
    private const int RIGHT_LANE = 1;

    [Header("Movement Stats")]
    public float moveSpeed = 5f;
    public float laneChangeSpeed = 15f;

    [Header("Lane Info")]
    public float laneDistance = 6f;
    private int targetLane = LEFT_LANE;

    [Header("Touch")]
    [Tooltip("How far a drag must travel to count as a swipe, as a fraction of screen width.")]
    [Range(0.01f, 0.3f)] public float swipeThreshold = 0.06f;

    private bool isTrackingPress;
    private Vector2 pressStart;
    private readonly List<RaycastResult> uiHits = new List<RaycastResult>();

    void Update()
    {
        // Always move forward
        transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);

        ReadKeyboard();
        ReadPointer();

        Vector3 targetPosition = transform.position;
        targetPosition.x = (targetLane - 0.5f) * laneDistance;
        transform.position = Vector3.Lerp(transform.position, targetPosition, laneChangeSpeed * Time.deltaTime);
    }

    private void ReadKeyboard()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame) targetLane = LEFT_LANE;
        if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame) targetLane = RIGHT_LANE;
    }

    // Pointer covers both touch and mouse, so swipes can be tested on desktop.
    private void ReadPointer()
    {
        Pointer pointer = Pointer.current;
        if (pointer == null) return;

        Vector2 position = pointer.position.ReadValue();

        if (pointer.press.wasPressedThisFrame)
        {
            pressStart = position;
            isTrackingPress = !IsOverUI(position);
        }

        if (!isTrackingPress) return;

        // Swipes act as soon as they are long enough, without waiting for the finger to lift.
        float dragX = position.x - pressStart.x;
        float dragY = position.y - pressStart.y;
        if (Mathf.Abs(dragX) >= Screen.width * swipeThreshold && Mathf.Abs(dragX) > Mathf.Abs(dragY))
        {
            targetLane = dragX < 0f ? LEFT_LANE : RIGHT_LANE;
            isTrackingPress = false;
            return;
        }

        if (pointer.press.wasReleasedThisFrame)
        {
            // A long vertical drag is neither a swipe nor a tap.
            if (Mathf.Abs(dragY) < Screen.width * swipeThreshold)
            {
                targetLane = pressStart.x < Screen.width * 0.5f ? LEFT_LANE : RIGHT_LANE;
            }
            isTrackingPress = false;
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
