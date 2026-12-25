using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>An invisible area over a building of the camp. The building is the button: this only says what the finger does.</summary>
public class CampTouch : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
{
    private Action<bool> pressed;
    private Action tapped;

    public SanctuaryBuilding Building { get; private set; }

    /// <summary>Pressed is called with true when a finger comes down, and with false when it leaves again.</summary>
    public static CampTouch Create(Transform parent, SanctuaryBuilding building, Action<bool> pressed, Action tapped)
    {
        var area = new GameObject(building + " Touch").AddComponent<Image>();
        area.color = Color.clear;
        area.rectTransform.SetParent(parent, false);
        area.rectTransform.anchorMin = area.rectTransform.anchorMax = Vector2.zero;
        var touch = area.gameObject.AddComponent<CampTouch>();
        touch.Building = building;
        touch.pressed = pressed;
        touch.tapped = tapped;
        return touch;
    }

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
