using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Builds main menu and Sanctuary elements in the shared style. Positions are measured from the parent's center.</summary>
public class MenuFactory
{
    public static readonly Color TEXT_COLOR = new Color32(226, 232, 240, 255);
    public static readonly Color DISABLED_COLOR = new Color(0.45f, 0.47f, 0.52f);
    public static readonly Color MUTED_COLOR = new Color32(148, 163, 184, 255);
    public static readonly Color ACCENT_TEXT_COLOR = new Color32(28, 25, 23, 255);
    /// <summary>The Scrap icon, for the middle of a text. As high as its line, and in its own colors.</summary>
    public const string SCRAP = "<sprite=\"Scrap\" index=0>";
    /// <summary>Tints the steel plate that cards on a shutter are made of.</summary>
    public static readonly Color PLATE_COLOR = new Color32(66, 80, 108, 255);
    public static readonly Color GOLD_COLOR = new Color32(250, 204, 21, 255);
    private static readonly Color CARD_COLOR = new Color32(15, 23, 42, 250);
    private static readonly Color BACKDROP_COLOR = new Color32(10, 14, 26, 255);
    // Reaches past the safe area, so no menu shows around the edges of a phone with a notch.
    private const float BACKDROP_OVERHANG = 400f;
    private const string ROUNDED_PATH = "UI/Rounded";
    private const float ROUNDED_SIZE = 64f; // The sprite's own height.
    private const float CARD_CORNERS = 1.6f; // Higher is sharper.

    private const float BUTTON_PADDING = 16f;

    private static Sprite rounded;

    /// <summary>A white rounded rectangle, sliced. Full pills when it is not much taller than its corners.</summary>
    public static Sprite Rounded => rounded != null ? rounded : rounded = Resources.Load<Sprite>(ROUNDED_PATH);

    private readonly GameObject buttonPrefab;
    private readonly TMP_FontAsset titleFont;

    public MenuFactory(GameObject buttonPrefab, TMP_FontAsset titleFont)
    {
        this.buttonPrefab = buttonPrefab;
        this.titleFont = titleFont;
    }

    /// <summary>The condensed font of titles and large numbers.</summary>
    public TMP_FontAsset TitleFont => titleFont;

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

    /// <summary>Like TopStrip, with a margin at both sides. The left one can be wider.</summary>
    public static RectTransform FromTop(Transform parent, string name, float top, float margin, float height, float? left = null)
    {
        RectTransform rect = FullScreen(parent, name);
        PlaceFromTop(rect, top, margin, height, left);
        return rect;
    }

    public static void PlaceFromTop(RectTransform rect, float top, float margin, float height, float? left = null)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(left ?? margin, -top - height);
        rect.offsetMax = new Vector2(-margin, -top);
    }

    /// <summary>Takes a share of its parent, and all of its height if nothing else is said.</summary>
    public static void Fill(RectTransform rect, float left, float right, float low = 0f, float high = 1f)
    {
        rect.anchorMin = new Vector2(left, low);
        rect.anchorMax = new Vector2(right, high);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    /// <summary>A full-width strip along the parent's bottom edge.</summary>
    public static RectTransform BottomStrip(Transform parent, string name, float height)
    {
        RectTransform rect = FullScreen(parent, name);
        rect.anchorMax = new Vector2(1f, 0f);
        rect.offsetMax = new Vector2(0f, height);
        return rect;
    }

    /// <summary>Hides whatever is below a full-screen panel, and catches the taps meant for it.</summary>
    public static void Backdrop(Transform panel)
    {
        RectTransform backdrop = FullScreen(panel, "Backdrop");
        backdrop.offsetMin = new Vector2(-BACKDROP_OVERHANG, -BACKDROP_OVERHANG);
        backdrop.offsetMax = new Vector2(BACKDROP_OVERHANG, BACKDROP_OVERHANG);
        backdrop.gameObject.AddComponent<Image>().color = BACKDROP_COLOR;
    }

    /// <summary>Fills a rect with a picture from Resources, or with a plain color. Sliced if the picture has a border.</summary>
    public static Image Plate(RectTransform rect, string path, Color color)
    {
        var image = rect.gameObject.AddComponent<Image>();
        if (path != null) image.sprite = Resources.Load<Sprite>(path);
        if (image.sprite != null && image.sprite.border != Vector4.zero) image.type = Image.Type.Sliced;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    /// <summary>A picture that keeps its shape, centered in its parent.</summary>
    public static Image Icon(Transform parent, string path, Color color, float margin)
    {
        RectTransform rect = FullScreen(parent, "Icon");
        rect.offsetMin = margin * Vector2.one;
        rect.offsetMax = -margin * Vector2.one;
        Image icon = Plate(rect, path, color);
        icon.type = Image.Type.Simple;
        icon.preserveAspect = true;
        return icon;
    }

    public static Image Card(Transform parent, Vector2 position, Vector2 size)
    {
        var image = new GameObject("Card").AddComponent<Image>();
        image.sprite = Rounded;
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = CARD_CORNERS;
        image.color = CARD_COLOR;
        image.raycastTarget = false;
        Place(image.rectTransform, parent, position, size);
        return image;
    }

    /// <summary>A thin progress bar. Returns the fill: move its right anchor between 0 and 1.</summary>
    public static RectTransform Bar(Transform parent, Vector2 position, Vector2 size, Color color)
    {
        Image track = Card(parent, position, size);
        track.name = "Bar";
        track.color = new Color(1f, 1f, 1f, 0.12f);
        track.pixelsPerUnitMultiplier = ROUNDED_SIZE / size.y;
        var fill = FullScreen(track.transform, "Fill");
        var image = fill.gameObject.AddComponent<Image>();
        image.sprite = Rounded;
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = track.pixelsPerUnitMultiplier;
        image.color = color;
        image.raycastTarget = false;
        return fill;
    }

    /// <summary>A square button in the top right corner of a full-screen parent.</summary>
    public Button CornerButton(Transform parent, string name, UnityAction onClick)
    {
        const float SIZE = 110f, MARGIN = 30f;
        Button button = Button(parent, name, Vector2.zero, new Vector2(SIZE, SIZE), onClick);
        var rect = (RectTransform)button.transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one;
        rect.anchoredPosition = new Vector2(-MARGIN, -MARGIN);
        return button;
    }

    /// <summary>The same arrow for every way back. The phone's Back button presses it too.</summary>
    public Button BackButton(Transform parent, UnityAction onClick)
    {
        const float MARGIN = 15f;
        Button button = CornerButton(parent, "BACK", onClick);
        button.GetComponentInChildren<TextMeshProUGUI>(true).text = "";
        Icon(button.transform, "UI/BackBent", TEXT_COLOR, MARGIN);
        button.gameObject.AddComponent<OnBackKey>();
        return button;
    }

    public static void SetBar(RectTransform fill, float amount)
    {
        fill.anchorMax = new Vector2(Mathf.Clamp01(amount), 1f);
        fill.gameObject.SetActive(amount > 0f);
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

    /// <summary>Text that fills a place of its own and never wraps by itself. Shrinks down to what is still easy to read.</summary>
    public TextMeshProUGUI Line(RectTransform place, float size, TextAlignmentOptions alignment)
    {
        TextMeshProUGUI label = Label(place, place.name, Vector2.zero, Vector2.zero, size);
        Fill(label.rectTransform, 0f, 1f);
        label.alignment = alignment;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.fontSizeMin = 28f;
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

    /// <summary>Like SetButton, but bright while it can be used. For the main thing to do on a screen.</summary>
    public static void SetMainButton(Button button, string text, bool isAvailable, ButtonLook look = ButtonLook.Main)
    {
        SetButton(button, text, isAvailable);
        button.GetComponent<MenuButtonAnimator>().SetLook(isAvailable ? look : ButtonLook.Normal);
        if (!isAvailable) return;
        if (look == ButtonLook.Main) button.GetComponentInChildren<TextMeshProUGUI>(true).color = ACCENT_TEXT_COLOR;
        if (look == ButtonLook.Prestige) button.GetComponentInChildren<TextMeshProUGUI>(true).color = GOLD_COLOR;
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