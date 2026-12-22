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
    private const float SLIDE = 40f;
    private const float LETTERS_PER_SECOND = 55f;
    // Everyone gets a moment to look down, and longer lines stay longer.
    private const float MIN_SECONDS = 3.2f;
    private const float SECONDS_PER_LETTER = 0.055f;
    private const float BLINKS_PER_SECOND = 2f;
    private static readonly Vector2 SIZE = new Vector2(900f, 132f);
    private static readonly Color BACKGROUND_COLOR = new Color(0.03f, 0.05f, 0.1f, 0.82f);
    private static readonly Color ACCENT_COLOR = new Color32(251, 191, 36, 255);

    [SerializeField] private TMP_FontAsset titleFont;

    private RectTransform panel;
    private CanvasGroup group;
    private TextMeshProUGUI lineText;
    private Image light;
    private float duration;
    private float elapsed;
    private float restY;

    public void Show(string line)
    {
#if !SWARM_SIM
        if (string.IsNullOrEmpty(line)) return;
        if (panel == null) Build();
        lineText.text = line;
        lineText.maxVisibleCharacters = 0;
        elapsed = 0f;
        duration = Mathf.Max(MIN_SECONDS, 1f + line.Length * SECONDS_PER_LETTER);
        panel.gameObject.SetActive(true);
        Place();
        AudioManager.Play(SoundId.RadioCall);
#endif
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
        panel.anchoredPosition = new Vector2(0f, restY + SLIDE * left * left);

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
        panel.sizeDelta = SIZE;
        restY = panel.anchoredPosition.y;
        group = panel.gameObject.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        group.interactable = false;

        MenuFactory.Card(panel, Vector2.zero, SIZE).color = BACKGROUND_COLOR;
        light = MenuFactory.Card(panel, new Vector2(-418f, 38f), new Vector2(18f, 18f));
        light.color = ACCENT_COLOR;

        var factory = new MenuFactory(null, titleFont);
        TextMeshProUGUI heading = factory.LeftLabel(panel, "Heading", new Vector2(-95f, 38f), new Vector2(600f, 40f), 34f);
        heading.font = titleFont;
        heading.color = ACCENT_COLOR;
        heading.characterSpacing = 6f;
        heading.text = "SANCTUARY RADIO";
        lineText = factory.LeftLabel(panel, "Line", new Vector2(0f, -20f), new Vector2(846f, 78f), 34f);
    }
}