using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// A page on the steel shutter that covers the whole screen, with rows of plates: Settings and About. One column on an upright
/// screen, two on a wide one. The arrow at the top right leads back, and so does the phone's Back button.
/// </summary>
public abstract class ShutterPage : MonoBehaviour
{
    private const float BEYOND = 400f; // Past the safe area, so no menu shows around a notch.
    private const float SIDE = 40f, GAP = 14f, BETWEEN = 36f, WIDEST = 900f, HEAD = 190f, WIDE_HEAD = 150f, TITLE = 130f, LOWER = 0.42f;
    protected const float ROW = 132f;

    protected MenuFactory Factory { get; private set; }

    private readonly List<RectTransform> columns = new List<RectTransform>();
    private bool isWide;

    /// <summary>Created hidden. Create it last, so it is drawn over everything else.</summary>
    protected static T Create<T>(MenuFactory factory, Transform parent, string title) where T : ShutterPage
    {
        RectTransform rect = MenuFactory.FullScreen(parent, typeof(T).Name);
        rect.gameObject.SetActive(false);
        var page = rect.gameObject.AddComponent<T>();
        page.Factory = factory;
        page.isWide = ScreenShape.IsWide;
        RectTransform steel = MenuFactory.FullScreen(rect, "Shutter");
        steel.offsetMin = Vector2.one * -BEYOND;
        steel.offsetMax = Vector2.one * BEYOND;
        BuildingPanel.Shutter(steel);

        TextMeshProUGUI name = factory.Title(MenuFactory.TopStrip(rect, "Head", 24f, TITLE), title, 0f);
        name.rectTransform.sizeDelta = new Vector2(560f, TITLE);
        factory.BackButton(rect, page.Close);

        // Upright, the second column simply goes on below the first.
        for (int i = 0; i < (page.isWide ? 2 : 1); i++)
        {
            RectTransform column = MenuFactory.FullScreen(rect, "Column");
            column.anchorMin = new Vector2(page.isWide ? i * 0.5f : 0f, 1f);
            column.anchorMax = new Vector2(page.isWide ? (i + 1) * 0.5f : 1f, 1f);
            column.pivot = new Vector2(0.5f, 1f);
            column.offsetMin = new Vector2(i == 0 ? SIDE : BETWEEN * 0.5f, 0f);
            column.offsetMax = new Vector2(page.isWide && i == 0 ? -BETWEEN * 0.5f : -SIDE, 0f);
            column.anchoredPosition = new Vector2(column.anchoredPosition.x, -(page.isWide ? WIDE_HEAD : HEAD));
            var layout = column.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = GAP;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = layout.childControlHeight = layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            column.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            page.columns.Add(column);
        }
        page.Build();
        page.Center(((RectTransform)parent).rect.height);
        PanelTransition.Add(rect.gameObject, new Vector2(0f, 70f)); // Comes down like every shutter.
        return page;
    }

    protected abstract void Build();

    // Lower than right below the title if there is room, where a thumb reaches it.
    private void Center(float room)
    {
        float top = isWide ? WIDE_HEAD : HEAD, tallest = 0f;
        foreach (RectTransform column in columns)
        {
            // Added up here, because a page that is still hidden has no layout to ask.
            float high = -GAP;
            foreach (LayoutElement row in column.GetComponentsInChildren<LayoutElement>(true)) if (row.transform.parent == column) high += row.preferredHeight + GAP;
            tallest = Mathf.Max(tallest, high);
        }
        float lower = Mathf.Max(0f, room - top - tallest - SIDE) * LOWER;
        foreach (RectTransform column in columns) column.anchoredPosition = new Vector2(column.anchoredPosition.x, -top - lower);
    }

    public void Open() => gameObject.SetActive(true);

    private void Close() => gameObject.SetActive(false);

    /// <summary>One plate. Column 1 stands beside the first on a wide screen, and goes on below it on an upright one.</summary>
    protected RectTransform Row(int column, string name, float height = ROW, bool hasPlate = true)
    {
        RectTransform row = MenuFactory.FullScreen(columns[Mathf.Min(column, columns.Count - 1)], name);
        row.gameObject.AddComponent<LayoutElement>().preferredHeight = height;
        if (hasPlate) MenuFactory.Plate(row, "UI/Plate", MenuFactory.PLATE_COLOR);
        return row;
    }

    /// <summary>In the narrow letters of the titles, at the left of its row.</summary>
    protected TextMeshProUGUI Name(RectTransform row, string text, float right = 0.5f, float size = 58f)
    {
        RectTransform place = MenuFactory.FullScreen(row, "Name");
        MenuFactory.Fill(place, 0f, right);
        place.offsetMin = new Vector2(36f, 0f);
        TextMeshProUGUI label = Factory.Line(place, size, TextAlignmentOptions.Left);
        label.font = Factory.TitleFont;
        label.characterSpacing = 3f;
        label.text = text;
        return label;
    }

    /// <summary>A button at the right end of a row, this far from it.</summary>
    protected Button At(RectTransform row, string name, float fromRight, float width, UnityAction onClick)
    {
        Button button = Factory.Button(row, name, Vector2.zero, Vector2.zero, onClick);
        var rect = (RectTransform)button.transform;
        rect.anchorMin = new Vector2(1f, 0f);
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(1f, 0.5f);
        rect.sizeDelta = new Vector2(width, -28f);
        rect.anchoredPosition = new Vector2(-fromRight, 0f);
        return button;
    }
}
