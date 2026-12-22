using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>
/// Ends an Endless run on the player's terms. The whole object is inactive outside the
/// extraction window, so it can neither catch a swipe nor react to its hotkey.
/// </summary>
public class ExtractButton : MonoBehaviour, IPointerClickHandler
{
    // As a fraction of screen width, matching the shortest lane swipe.
    private const float MAX_TAP_DRIFT = 0.06f;

    [SerializeField] private TextMeshProUGUI label;

    private int shownSeconds = -1;

    // A swipe that happens to start and end on the button must not end the run.
    public void OnPointerClick(PointerEventData eventData)
    {
        float drift = Vector2.Distance(eventData.position, eventData.pressPosition);
        if (drift < Screen.width * MAX_TAP_DRIFT) Extract();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) Extract();
    }

    /// <summary>Shows the countdown, or hides the button at 0.</summary>
    public void Show(float timeLeft)
    {
        bool isOpen = timeLeft > 0f;
        if (gameObject.activeSelf != isOpen) gameObject.SetActive(isOpen);
        if (!isOpen) return;

        int seconds = Mathf.CeilToInt(timeLeft);
        if (seconds == shownSeconds) return;
        shownSeconds = seconds;
        label.SetText("EXTRACT {0}", seconds);
    }

    private static void Extract() => RunManager.Instance.EndRun(true);
}