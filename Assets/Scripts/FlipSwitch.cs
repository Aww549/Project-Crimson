using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A heavy switch in a steel slot. Its handle slides over to the other side, and a lamp shows whether it is on. The word beside it
/// says the same, so nobody has to know what the color means.
/// </summary>
public class FlipSwitch : MonoBehaviour
{
    private const float SECONDS = 0.13f, SLOT = 176f, HANDLE = 82f, HIGH = 78f;
    private static readonly Color SLOT_COLOR = new Color32(13, 17, 27, 255), HANDLE_COLOR = new Color32(126, 138, 160, 255), GRIP_COLOR = new Color32(66, 76, 96, 255);
    private static readonly Color ON = new Color32(250, 190, 48, 255), OFF = new Color32(70, 74, 86, 255);

    private RectTransform handle;
    private Image lamp;
    private TextMeshProUGUI word;
    private float shown;
    private bool isOn;

    /// <summary>Lies on a button, which takes the taps. The word stands to the left of the slot.</summary>
    public static FlipSwitch On(Button button, MenuFactory factory)
    {
        var rect = (RectTransform)button.transform;
        button.GetComponent<MenuButtonAnimator>().SetPlate("UI/Rounded", new Color(1f, 1f, 1f, 0.001f), new Color(1f, 1f, 1f, 0.05f), new Color(1f, 1f, 1f, 0.09f));
        button.GetComponentInChildren<TextMeshProUGUI>(true).text = "";
        var flip = button.gameObject.AddComponent<FlipSwitch>();

        RectTransform slot = Piece(rect, "Slot", new Vector2(1f, 0.5f), new Vector2(-SLOT * 0.5f - 6f, 0f), new Vector2(SLOT, HIGH));
        MenuFactory.Plate(slot, "UI/Rounded", SLOT_COLOR).pixelsPerUnitMultiplier = 32f / 14f;
        flip.lamp = MenuFactory.Plate(Piece(slot, "Lamp", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(30f, 30f)), "UI/Rounded", OFF);
        flip.lamp.pixelsPerUnitMultiplier = 32f / 15f;
        flip.handle = Piece(slot, "Handle", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(HANDLE, HIGH + 12f));
        MenuFactory.Plate(flip.handle, "UI/Rounded", HANDLE_COLOR).pixelsPerUnitMultiplier = 32f / 12f;
        for (int i = -1; i <= 1; i++) MenuFactory.Plate(Piece(flip.handle, "Grip", new Vector2(0.5f, 0.5f), new Vector2(i * 17f, 0f), new Vector2(6f, 46f)), null, GRIP_COLOR);

        RectTransform left = MenuFactory.FullScreen(rect, "State");
        left.offsetMax = new Vector2(-SLOT - 26f, 0f);
        flip.word = factory.Line(left, 44f, TextAlignmentOptions.Right);
        flip.word.font = factory.TitleFont;
        return flip;
    }

    private static RectTransform Piece(Transform parent, string name, Vector2 anchor, Vector2 at, Vector2 size)
    {
        RectTransform rect = MenuFactory.FullScreen(parent, name);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = at;
        rect.sizeDelta = size;
        return rect;
    }

    public void Show(bool isNowOn, string text)
    {
        isOn = isNowOn;
        word.text = text;
        word.color = isOn ? MenuFactory.TEXT_COLOR : MenuFactory.MUTED_COLOR;
        lamp.color = isOn ? ON : OFF;
        if (!gameObject.activeInHierarchy) shown = isOn ? 1f : 0f;
        Place();
    }

    void OnEnable()
    {
        shown = isOn ? 1f : 0f;
        Place();
    }

    void Update()
    {
        float target = isOn ? 1f : 0f;
        if (shown == target) return;
        shown = Mathf.MoveTowards(shown, target, Mathf.Min(Time.unscaledDeltaTime, 1f / 30f) / SECONDS);
        Place();
    }

    // Gets over the middle quickly. The lamp shows in the free half.
    private void Place()
    {
        if (handle == null) return;
        float side = Mathf.SmoothStep(-1f, 1f, shown), reach = (SLOT - HANDLE) * 0.5f - 4f;
        handle.anchoredPosition = new Vector2(side * reach, 0f);
        lamp.rectTransform.anchoredPosition = new Vector2(-side * reach, 0f);
    }
}
