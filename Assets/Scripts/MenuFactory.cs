using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Builds main menu elements in the shared style. Positions are measured from the parent's center.</summary>
public class MenuFactory
{
    public static readonly Color TEXT_COLOR = new Color32(226, 232, 240, 255);
    private static readonly Color CARD_COLOR = new Color32(15, 23, 42, 245);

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

    public Button Button(Transform parent, string text, Vector2 position, Vector2 size, UnityAction onClick)
    {
        GameObject instance = Object.Instantiate(buttonPrefab, parent);
        instance.name = text + " Button";
        instance.GetComponentInChildren<TextMeshProUGUI>().text = text;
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