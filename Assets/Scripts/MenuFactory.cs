using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Builds main menu and Sanctuary elements in the shared style. Positions are measured from the parent's center.</summary>
public class MenuFactory
{
    public static readonly Color TEXT_COLOR = new Color32(226, 232, 240, 255);
    public static readonly Color DISABLED_COLOR = new Color(0.45f, 0.47f, 0.52f);
    private static readonly Color CARD_COLOR = new Color32(15, 23, 42, 245);

    private const float BUTTON_PADDING = 16f;

    private readonly GameObject buttonPrefab;
    private readonly TMP_FontAsset titleFont;

    public MenuFactory(GameObject buttonPrefab, TMP_FontAsset titleFont)
    {
        this.buttonPrefab = buttonPrefab;
        this.titleFont = titleFont;
    }

    public static RectTransform FullScreen(Transform parent, string name)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return rect;
    }

    /// <summary>A full-width strip a set distance below the parent's top edge, so it stays put on tall screens.</summary>
    public static RectTransform TopStrip(Transform parent, string name, float offset, float height)
    {
        RectTransform rect = FullScreen(parent, name);
        rect.anchorMin = new Vector2(0f, 1f);
        rect.offsetMin = new Vector2(0f, -offset - height);
        rect.offsetMax = new Vector2(0f, -offset);
        return rect;
    }

    /// <summary>A full-width strip along the parent's bottom edge.</summary>
    public static RectTransform BottomStrip(Transform parent, string name, float height)
    {
        RectTransform rect = FullScreen(parent, name);
        rect.anchorMax = new Vector2(1f, 0f);
        rect.offsetMax = new Vector2(0f, height);
        return rect;
    }

    public static void Card(Transform parent, Vector2 position, Vector2 size)
    {
        var image = new GameObject("Card").AddComponent<Image>();
        image.color = CARD_COLOR;
        image.raycastTarget = false;
        Place(image.rectTransform, parent, position, size);
    }

    public TextMeshProUGUI Title(Transform parent, string text, float y)
    {
        TextMeshProUGUI title = Label(parent, text, new Vector2(0f, y), new Vector2(900f, 150f), 130f);
        title.text = text;
        title.font = titleFont;
        return title;
    }

    public TextMeshProUGUI Label(Transform parent, string name, Vector2 position, Vector2 size, float fontSize)
    {
        var label = new GameObject(name + "_Text").AddComponent<TextMeshProUGUI>();
        Place(label.rectTransform, parent, position, size);
        label.alignment = TextAlignmentOptions.Center;
        label.color = TEXT_COLOR;
        label.raycastTarget = false;
        // Shrinks long squads and warnings instead of cutting them off.
        label.enableAutoSizing = true;
        label.fontSizeMax = fontSize;
        label.fontSizeMin = 24f;
        return label;
    }

    public TextMeshProUGUI LeftLabel(Transform parent, string name, Vector2 position, Vector2 size, float fontSize)
    {
        TextMeshProUGUI label = Label(parent, name, position, size, fontSize);
        label.alignment = TextAlignmentOptions.Left;
        return label;
    }

    /// <summary>Changes a button's text, and greys it out when it cannot be used.</summary>
    public static void SetButton(Button button, string text, bool isAvailable)
    {
        var label = button.GetComponentInChildren<TextMeshProUGUI>(true);
        label.text = text;
        label.color = isAvailable ? TEXT_COLOR : DISABLED_COLOR;
        button.interactable = isAvailable;
    }

    public Button Button(Transform parent, string text, Vector2 position, Vector2 size, UnityAction onClick)
    {
        GameObject instance = Object.Instantiate(buttonPrefab, parent);
        instance.name = text + " Button";
        var label = instance.GetComponentInChildren<TextMeshProUGUI>(true);
        label.text = text;
        label.margin = new Vector4(BUTTON_PADDING, 0f, BUTTON_PADDING, 0f);
        Place((RectTransform)instance.transform, parent, position, size);

        var button = instance.GetComponent<Button>();
        button.onClick.AddListener(onClick);
        return button;
    }

    private static void Place(RectTransform rect, Transform parent, Vector2 position, Vector2 size)
    {
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }
}