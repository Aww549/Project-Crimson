using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// An invisible area over a building of the camp. The building is the button: this only says what the finger or the mouse
/// does.
/// </summary>
public class CampTouch : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
{
    private Action<bool> hovered, pressed;
    private Action tapped;

    public SanctuaryBuilding Building { get; private set; }

    /// <summary>
    /// Pressed is called with true when a finger or a button comes down, and with false when it leaves again. Hovered is the
    /// same for a mouse that is only over it.
    /// </summary>
    public static CampTouch Create(Transform parent, SanctuaryBuilding building, Action<bool> hovered, Action<bool> pressed, Action tapped)
    {
        var area = new GameObject(building + " Touch").AddComponent<Image>();
        area.color = Color.clear;
        area.rectTransform.SetParent(parent, false);
        area.rectTransform.anchorMin = area.rectTransform.anchorMax = Vector2.zero;
        var touch = area.gameObject.AddComponent<CampTouch>();
        touch.Building = building;
        touch.hovered = hovered;
        touch.pressed = pressed;
        touch.tapped = tapped;
        return touch;
    }

    // A finger enters whatever it lands on, but it never hovers.
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (eventData is ExtendedPointerEventData { pointerType: UIPointerType.Touch }) return;
        hovered(true);
    }

    public void OnPointerExit(PointerEventData eventData) => hovered(false);

    public void OnPointerDown(PointerEventData eventData) => pressed(true);

    public void OnPointerUp(PointerEventData eventData) => pressed(false);

    // Comes after the finger has left.
    public void OnPointerClick(PointerEventData eventData)
    {
        AudioManager.Play(SoundId.UIClick);
        HapticsManager.Play(HapticCue.Tap);
        tapped();
    }
}
