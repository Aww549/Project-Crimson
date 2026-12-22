using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Volume, mute and screen shake. Covers whichever menu opened it.</summary>
public class SettingsPanel : MonoBehaviour
{
    private const float VOLUME_STEP = 0.1f;
    // Reaches past the safe area, so no menu shows around the edges of a phone with a notch.
    private const float BACKDROP_OVERHANG = 400f;
    private static readonly Color BACKDROP_COLOR = new Color32(10, 14, 26, 255);

    private TextMeshProUGUI musicText;
    private TextMeshProUGUI sfxText;
    private Button musicToggle;
    private Button sfxToggle;
    private Button shakeToggle;

    /// <summary>Builds it hidden. Create it last, so it is drawn over everything else.</summary>
    public static SettingsPanel Create(MenuFactory factory, Transform parent)
    {
        RectTransform rect = MenuFactory.FullScreen(parent, "SettingsPanel");
        rect.gameObject.SetActive(false);
        var panel = rect.gameObject.AddComponent<SettingsPanel>();
        panel.Build(factory);
        PanelTransition.Add(rect.gameObject, new Vector2(0f, -50f));
        return panel;
    }

    public void Open() => gameObject.SetActive(true);

    private void Build(MenuFactory factory)
    {
        RectTransform backdrop = MenuFactory.FullScreen(transform, "Backdrop");
        backdrop.offsetMin = new Vector2(-BACKDROP_OVERHANG, -BACKDROP_OVERHANG);
        backdrop.offsetMax = new Vector2(BACKDROP_OVERHANG, BACKDROP_OVERHANG);
        backdrop.gameObject.AddComponent<Image>().color = BACKDROP_COLOR; // Also catches taps meant for the menu below.

        factory.Title(transform, "SETTINGS", 620f);
        (musicText, musicToggle) = AddRow(factory, "MUSIC", 330f, ChangeMusic, () => GameSettings.IsMusicMuted = !GameSettings.IsMusicMuted);
        (sfxText, sfxToggle) = AddRow(factory, "SOUND", 110f, ChangeSfx, () => GameSettings.IsSfxMuted = !GameSettings.IsSfxMuted);
        shakeToggle = AddToggleRow(factory, "SCREEN SHAKE", -110f, () => GameSettings.IsShakeReduced = !GameSettings.IsShakeReduced);
        factory.Button(transform, "BACK", new Vector2(0f, -470f), new Vector2(640f, 130f), () => gameObject.SetActive(false));
    }

    private (TextMeshProUGUI, Button) AddRow(MenuFactory factory, string title, float y, System.Action<float> change, UnityEngine.Events.UnityAction toggle)
    {
        MenuFactory.Card(transform, new Vector2(0f, y), new Vector2(900f, 190f));
        factory.LeftLabel(transform, title, new Vector2(-305f, y), new Vector2(220f, 80f), 52f).text = title;
        factory.Button(transform, "-", new Vector2(-105f, y), new Vector2(120f, 120f), () => change(-VOLUME_STEP));
        TextMeshProUGUI value = factory.Label(transform, title + " Volume", new Vector2(30f, y), new Vector2(140f, 80f), 48f);
        factory.Button(transform, "+", new Vector2(165f, y), new Vector2(120f, 120f), () => change(VOLUME_STEP));
        return (value, factory.Button(transform, title + " Toggle", new Vector2(335f, y), new Vector2(180f, 120f), toggle));
    }

    private Button AddToggleRow(MenuFactory factory, string title, float y, UnityEngine.Events.UnityAction toggle)
    {
        MenuFactory.Card(transform, new Vector2(0f, y), new Vector2(900f, 190f));
        factory.LeftLabel(transform, title, new Vector2(-165f, y), new Vector2(500f, 80f), 52f).text = title;
        return factory.Button(transform, title + " Toggle", new Vector2(275f, y), new Vector2(300f, 120f), toggle);
    }

    void OnEnable()
    {
        GameSettings.Changed += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        GameSettings.Changed -= Refresh;
    }

    // Turning the volume up is also how people expect to unmute.
    private static void ChangeMusic(float step)
    {
        GameSettings.MusicVolume = Step(GameSettings.MusicVolume, step);
        if (step > 0f && GameSettings.IsMusicMuted) GameSettings.IsMusicMuted = false;
    }

    private static void ChangeSfx(float step)
    {
        GameSettings.SfxVolume = Step(GameSettings.SfxVolume, step);
        if (step > 0f && GameSettings.IsSfxMuted) GameSettings.IsSfxMuted = false;
    }

    // Rounded, so ten steps down always end at exactly 0.
    private static float Step(float volume, float step) => Mathf.Round((volume + step) * 10f) / 10f;

    private void Refresh()
    {
        ShowRow(musicText, musicToggle, GameSettings.MusicVolume, GameSettings.IsMusicMuted);
        ShowRow(sfxText, sfxToggle, GameSettings.SfxVolume, GameSettings.IsSfxMuted);
        shakeToggle.GetComponentInChildren<TextMeshProUGUI>(true).text = GameSettings.IsShakeReduced ? "REDUCED" : "FULL";
    }

    private static void ShowRow(TextMeshProUGUI value, Button toggle, float volume, bool isMuted)
    {
        value.text = SquadText.Percent(volume);
        value.color = isMuted ? MenuFactory.DISABLED_COLOR : MenuFactory.TEXT_COLOR;
        toggle.GetComponentInChildren<TextMeshProUGUI>(true).text = isMuted ? "MUTED" : "ON";
    }
}
