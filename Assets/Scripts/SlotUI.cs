using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>One Squad Slot: who is in it, or that it is free or still locked. A tap sends them back, or leads to where it is sold.</summary>
public class SlotUI : MonoBehaviour
{
    public const float HEIGHT = 206f;
    private const float PORTRAIT = 124f, NAME_HEIGHT = 44f;

    private Button button;
    private Portrait portrait;
    private TextMeshProUGUI label;
    private Image sign;
    private GameObject cross;
    private StatusBadge scar;

    public static SlotUI Create(MenuFactory factory, Transform parent, string name, UnityAction tapped)
    {
        Button button = factory.Button(parent, name, Vector2.zero, Vector2.zero, tapped);
        var slot = button.gameObject.AddComponent<SlotUI>();
        slot.button = button;
        slot.label = button.GetComponentInChildren<TextMeshProUGUI>(true);
        slot.label.fontSizeMax = 38f;
        slot.label.fontSizeMin = 28f;
        slot.label.enableAutoSizing = true;
        slot.label.textWrappingMode = TextWrappingModes.NoWrap;
        slot.label.margin = new Vector4(10f, 0f, 10f, 0f);
        RectTransform text = slot.label.rectTransform;
        text.anchorMin = Vector2.zero;
        text.anchorMax = new Vector2(1f, 0f);
        text.offsetMin = new Vector2(0f, 10f);
        text.offsetMax = new Vector2(0f, 10f + NAME_HEIGHT);

        var middle = new Vector2(0.5f, 1f);
        var place = new Vector2(0f, -14f - PORTRAIT * 0.5f);
        slot.portrait = Portrait.Create(button.transform, middle, place, PORTRAIT);
        RectTransform empty = MenuFactory.FullScreen(button.transform, "Sign");
        empty.anchorMin = empty.anchorMax = middle;
        empty.sizeDelta = Vector2.one * 84f;
        empty.anchoredPosition = place;
        slot.sign = MenuFactory.Icon(empty, null, MenuFactory.MUTED_COLOR, 0f);
        TextMeshProUGUI mark = factory.Label(button.transform, "Remove", Vector2.zero, new Vector2(40f, 40f), 34f);
        mark.rectTransform.anchorMin = mark.rectTransform.anchorMax = Vector2.one;
        mark.rectTransform.anchoredPosition = new Vector2(-30f, -28f);
        mark.text = "X";
        mark.color = MenuFactory.MUTED_COLOR;
        slot.cross = mark.gameObject;
        slot.scar = StatusBadge.Create(button.transform, 46f);
        ((RectTransform)slot.scar.transform).anchorMin = ((RectTransform)slot.scar.transform).anchorMax = middle;
        return slot;
    }

    public void ShowSpecialist(Survivor specialist)
    {
        Show(specialist.survivorName, true, null);
        portrait.Show(specialist);
        cross.SetActive(true);
        // The only state someone in a slot can be in that changes what a defeat means.
        if (!specialist.isScarred) return;
        scar.Show(BadgeKind.Scarred);
        ((RectTransform)scar.transform).anchoredPosition = new Vector2(-scar.Width * 0.5f, -PORTRAIT - 2f);
    }

    public void ShowEmpty() => Show("EMPTY SLOT", false, "UI/Icon_CombatTraining");

    /// <summary>The Workshop sells it.</summary>
    public void ShowLocked() => Show("<color=#67E8F9>GO TO WORKSHOP</color>", true, "UI/Padlock");

    private void Show(string text, bool isUsable, string icon)
    {
        MenuFactory.SetButton(button, text, isUsable);
        portrait.Hide();
        cross.SetActive(false);
        scar.Hide();
        sign.gameObject.SetActive(icon != null);
        if (icon != null) sign.sprite = Resources.Load<Sprite>(icon);
    }
}
