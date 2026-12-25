using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One line of talk over somebody's head. Fades in and out, never moves by itself, and never catches a tap.
/// </summary>
public class CampBubble : MonoBehaviour
{
    private const float WIDEST = 430f, SIZE = 32f, SIDE = 26f, TOP = 15f, TAIL = 24f, GAP = 20f, MARGIN = 16f, LEAN = 0.72f, FADE = 5f;
    private const float FACE = 0.062f; // How much of the screen a head takes up close, from top to bottom.
    private static readonly Color PAPER = new Color32(226, 220, 205, 255), INK = new Color32(30, 27, 26, 255);

    private RectTransform area, plate, tail;
    private CanvasGroup group;
    private TextMeshProUGUI label;
    private bool isShown;

    public bool IsVisible => group.alpha > 0f;

    /// <summary>Where it is on the screen of its canvas, for checks.</summary>
    public RectTransform Plate => plate;

    public string Text => label.text;

    public static CampBubble Create(Transform parent)
    {
        RectTransform area = MenuFactory.FullScreen(parent, "Talk");
        var bubble = area.gameObject.AddComponent<CampBubble>();
        bubble.area = area;
        bubble.group = area.gameObject.AddComponent<CanvasGroup>();
        bubble.group.alpha = 0f;
        bubble.group.blocksRaycasts = bubble.group.interactable = false;

        bubble.tail = Piece(area, "Tail");
        bubble.tail.gameObject.AddComponent<Image>().color = PAPER;
        bubble.tail.sizeDelta = Vector2.one * TAIL;
        bubble.tail.localRotation = Quaternion.Euler(0f, 0f, 45f);
        bubble.plate = Piece(area, "Plate");
        MenuFactory.Plate(bubble.plate, "UI/Rounded", PAPER).raycastTarget = false;
        bubble.label = MenuFactory.FullScreen(bubble.plate, "Line").gameObject.AddComponent<TextMeshProUGUI>();
        bubble.label.font = TMP_Settings.defaultFontAsset;
        bubble.label.fontSize = SIZE;
        bubble.label.color = INK;
        bubble.label.text = "";
        bubble.label.alignment = TextAlignmentOptions.Center;
        bubble.label.raycastTarget = false;
        bubble.label.margin = new Vector4(SIDE, TOP, SIDE, TOP);
        return bubble;
    }

    private static RectTransform Piece(Transform parent, string name)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = Vector2.zero;
        return rect;
    }

    public void Say(string line)
    {
        label.text = line;
        Vector2 room = label.GetPreferredValues(line, WIDEST - 2f * SIDE, 0f);
        plate.sizeDelta = new Vector2(Mathf.Min(WIDEST, room.x + 4f) , room.y);
        isShown = true;
    }

    public void Hide() => isShown = false;

    public void HideNow()
    {
        isShown = false;
        group.alpha = 0f;
    }

    /// <summary>
    /// Points at a place just above a head, given from 0 to 1. Stays inside the free part, which is given the same way.
    /// Without room above, it goes below the chin of whoever talks, so it never covers the face of a neighbor.
    /// </summary>
    public void Follow(Vector2 head, Rect free)
    {
        group.alpha = Mathf.MoveTowards(group.alpha, isShown ? 1f : 0f, FADE * Time.unscaledDeltaTime);
        if (group.alpha <= 0f) return;
        Vector2 size = area.rect.size, half = plate.sizeDelta * 0.5f, point = Vector2.Scale(head, size);
        Vector2 low = Vector2.Scale(free.min, size) + half + Vector2.one * MARGIN, high = Vector2.Scale(free.max, size) - half - Vector2.one * MARGIN;
        // Leans away from the middle, where the others sit.
        float aside = Mathf.Clamp((head.x - free.center.x) / free.width * 5f, -1f, 1f);
        Vector2 at = point + new Vector2(aside * half.x * LEAN, half.y + GAP);
        bool isBelow = at.y > high.y;
        if (isBelow) at = point + Vector2.down * (size.y * FACE + GAP + half.y);
        at = new Vector2(Mathf.Clamp(at.x, low.x, Mathf.Max(low.x, high.x)), Mathf.Clamp(at.y, low.y, Mathf.Max(low.y, high.y)));
        plate.anchoredPosition = at;
        tail.anchoredPosition = new Vector2(Mathf.Clamp(point.x, at.x - half.x + TAIL * 1.4f, at.x + half.x - TAIL * 1.4f), at.y + (isBelow ? half.y : -half.y));
    }
}
