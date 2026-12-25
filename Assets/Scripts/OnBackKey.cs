using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Lets the phone's Back button or gesture, and Esc on a PC, press the button this is on. Only the screen that opened last
/// answers. Android reports Back as Esc.
/// </summary>
[RequireComponent(typeof(Button))]
public class OnBackKey : MonoBehaviour
{
    private static readonly List<OnBackKey> open = new List<OnBackKey>();
    private static int usedInFrame = -1; // One press closes one screen, even if that uncovers the next one at once.

    // Statics outlive Play Mode when the Editor skips its domain reload.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset()
    {
        open.Clear();
        usedInFrame = -1;
    }

    private Button button;

    void Awake() => button = GetComponent<Button>();

    void OnEnable() => open.Add(this);

    void OnDisable() => open.Remove(this);

    void Update()
    {
        if (open[open.Count - 1] != this || usedInFrame == Time.frameCount) return;
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame) return;
        // An ad lies over everything, and has its own way out.
        if (!button.interactable || RewardedAds.IsBusy) return;
        usedInFrame = Time.frameCount;
        button.onClick.Invoke();
    }
}
