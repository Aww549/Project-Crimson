using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>The Grenadier's corner button. Fires on touch down, because waiting for release feels late.</summary>
public class SkillButton : MonoBehaviour, IPointerDownHandler
{
    private const string READY_TEXT = "BLAST";
    private static readonly Color READY_COLOR = new Color(0.95f, 0.45f, 0.1f);
    private static readonly Color WAITING_COLOR = new Color(0.3f, 0.3f, 0.32f);

    [SerializeField] private Image background;
    [Tooltip("Radial fill that empties as the skill recharges.")]
    [SerializeField] private Image cooldownFill;
    [SerializeField] private TextMeshProUGUI label;

    private int shownSeconds = -1;

    public event Action Pressed;

    public void OnPointerDown(PointerEventData eventData) => Pressed?.Invoke();

    public void ShowCooldown(float secondsLeft, float cooldown)
    {
        cooldownFill.fillAmount = secondsLeft / cooldown;

        int seconds = Mathf.CeilToInt(secondsLeft);
        if (seconds == shownSeconds) return;

        shownSeconds = seconds;
        background.color = seconds > 0 ? WAITING_COLOR : READY_COLOR;
        if (seconds > 0) label.SetText("{0}", seconds);
        else label.SetText(READY_TEXT);
    }
}
