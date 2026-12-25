using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A short message from Sanctuary, typed out under the HUD during a run. Nothing in it catches taps, so swipes pass
/// through. Runs on game time, so it waits with everything else. In a swarm build it does nothing.
/// </summary>
public class RadioBanner : MonoBehaviour
{
    private const float MOVE_SECONDS = 0.2f;
    private const float SLIDE = 6f; // Any more would cover the line above on the way in.
    private const float LETTERS_PER_SECOND = 55f;
    // Everyone gets a moment to look down, and longer lines stay longer.
    private const float MIN_SECONDS = 3.2f;
    private const float SECONDS_PER_LETTER = 0.055f;
    private const float BLINKS_PER_SECOND = 2f;
    private const float WIDTH = 900f;
    private const float TEXT_WIDTH = 846f;
    private const float TEXT_TOP = 52f;
    private const float TEXT_HEIGHT = 80f; // Two lines. Longer ones shrink, so the box never reaches the boss bar.
    private const float BOTTOM_PADDING = 14f;
    private const float LEFT = 30f, WIDE_SCALE = 0.84f; // On a wide screen: beside the road, and a little smaller.
    private static readonly Color BACKGROUND_COLOR = new Color(0.03f, 0.05f, 0.1f, 0.82f);
    private static readonly Color ACCENT_COLOR = new Color32(251, 191, 36, 255);

    [SerializeField] private TMP_FontAsset titleFont;

    private RectTransform panel;
    private CanvasGroup group;
    private TextMeshProUGUI lineText;
    private Image light;
    private float duration;
    private float elapsed;

    public void Show(string line)
    {
#if !SWARM_SIM
        if (string.IsNullOrEmpty(line)) return;
        if (panel == null) Build();
        lineText.text = line;
        // Grows downward, and is only as tall as the message.
        float textHeight = Mathf.Min(lineText.GetPreferredValues(line, TEXT_WIDTH, 0f).y, TEXT_HEIGHT);
        panel.sizeDelta = new Vector2(WIDTH, TEXT_TOP + textHeight + BOTTOM_PADDING);
        lineText.maxVisibleCharacters = 0;
        elapsed = 0f;
        duration = Mathf.Max(MIN_SECONDS, 1f + line.Length * SECONDS_PER_LETTER);
        panel.gameObject.SetActive(true);
        Place();
        AudioManager.Play(SoundId.RadioCall);
#endif
    }

    /// <summary>For a line that can wait. Returns false, and does nothing, while another one is up.</summary>
    public bool TryShow(string line)
    {
        if (panel != null && panel.gameObject.activeSelf) return false;
        Show(line);
        return true;
    }

    /// <summary>This far below the top edge. In the middle, or on the left.</summary>
    public void PlaceAt(bool isLeft, float top)
    {
        var rect = (RectTransform)transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(isLeft ? 0f : 0.5f, 1f);
        rect.anchoredPosition = new Vector2(isLeft ? LEFT : 0f, -top);
        rect.localScale = Vector3.one * (isLeft ? WIDE_SCALE : 1f);
    }

    public void Hide()
    {
        if (panel != null) panel.gameObject.SetActive(false);
    }

    void Update()
    {
        if (panel == null || !panel.gameObject.activeSelf) return;
        elapsed += Time.deltaTime;
        if (elapsed >= duration) Hide();
        else Place();
    }

    private void Place()
    {
        float shown = Mathf.Clamp01(Mathf.Min(elapsed, duration - elapsed) / MOVE_SECONDS);
        float left = 1f - shown;
        group.alpha = shown;
        panel.anchoredPosition = new Vector2(0f, SLIDE * left * left);

        int letters = Mathf.Max(0, (int)((elapsed - MOVE_SECONDS) * LETTERS_PER_SECOND));
        if (letters <= lineText.text.Length) lineText.maxVisibleCharacters = letters;
        else lineText.maxVisibleCharacters = int.MaxValue;
        light.enabled = Mathf.Repeat(elapsed * BLINKS_PER_SECOND, 1f) < 0.6f;
    }

    private void Build()
    {
        panel = new GameObject("Panel", typeof(RectTransform)).GetComponent<RectTransform>();
        panel.SetParent(transform, false);
        panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 1f);
        group = panel.gameObject.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        group.interactable = false;

        RectTransform background = MenuFactory.FullScreen(panel, "Background");
        Image card = MenuFactory.Card(background, Vector2.zero, Vector2.zero);
        card.color = BACKGROUND_COLOR;
        card.rectTransform.anchorMin = Vector2.zero;
        card.rectTransform.anchorMax = Vector2.one;
        light = PinToTop(MenuFactory.Card(panel, new Vector2(-414f, 0f), new Vector2(18f, 18f)), 21f);
        light.color = ACCENT_COLOR;

        var factory = new MenuFactory(null, titleFont);
        TextMeshProUGUI heading = PinToTop(factory.LeftLabel(panel, "Heading", new Vector2(-95f, 0f), new Vector2(600f, 40f), 34f), 10f);
        heading.font = titleFont;
        heading.color = ACCENT_COLOR;
        heading.characterSpacing = 6f;
        heading.text = "SANCTUARY RADIO";
        lineText = PinToTop(factory.LeftLabel(panel, "Line", Vector2.zero, new Vector2(TEXT_WIDTH, TEXT_HEIGHT), 34f), TEXT_TOP);
        lineText.alignment = TextAlignmentOptions.TopLeft;
        lineText.fontSize = 34f;
    }

    private static T PinToTop<T>(T graphic, float distance) where T : Graphic
    {
        RectTransform rect = graphic.rectTransform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, -distance);
        return graphic;
    }
}