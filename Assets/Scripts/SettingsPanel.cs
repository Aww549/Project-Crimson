using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Volume, mute, comfort and graphics, and the way to the About page. Covers whichever menu opened it.</summary>
public class SettingsPanel : MonoBehaviour
{
    private const float VOLUME_STEP = 0.1f;
    private const string GEAR_PATH = "UI/Gear";
    private const float ROW_HEIGHT = 140f;
    private const float ROW_SPACING = 152f;
    private const float FIRST_ROW = 470f;

    private TextMeshProUGUI musicText;
    private TextMeshProUGUI sfxText;
    private Button musicToggle;
    private Button sfxToggle;
    private Button shakeToggle;
    private Button flashToggle;
    private Button vibrationToggle;
    private Button graphicsToggle;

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

    /// <summary>The gear in the top right corner that opens this.</summary>
    public void AddGear(MenuFactory factory, Transform parent)
    {
        Button button = factory.CornerButton(parent, "SETTINGS", Open);
        button.GetComponentInChildren<TextMeshProUGUI>(true).text = "";

        var icon = MenuFactory.FullScreen(button.transform, "Icon").gameObject.AddComponent<Image>();
        icon.rectTransform.offsetMin = new Vector2(18f, 18f);
        icon.rectTransform.offsetMax = new Vector2(-18f, -18f);
        icon.sprite = Resources.Load<Sprite>(GEAR_PATH);
        icon.color = MenuFactory.TEXT_COLOR;
        icon.raycastTarget = false;
    }

    private void Build(MenuFactory factory)
    {
        MenuFactory.Backdrop(transform);
        factory.Title(transform, "SETTINGS", 620f);
        (musicText, musicToggle) = AddRow(factory, "MUSIC", RowY(0), ChangeMusic, () => GameSettings.IsMusicMuted = !GameSettings.IsMusicMuted);
        (sfxText, sfxToggle) = AddRow(factory, "SOUND", RowY(1), ChangeSfx, () => GameSettings.IsSfxMuted = !GameSettings.IsSfxMuted);
        shakeToggle = AddToggleRow(factory, "SCREEN SHAKE", RowY(2), () => GameSettings.IsShakeReduced = !GameSettings.IsShakeReduced);
        flashToggle = AddToggleRow(factory, "FLASHES", RowY(3), () => GameSettings.IsFlashReduced = !GameSettings.IsFlashReduced);
        vibrationToggle = AddToggleRow(factory, "VIBRATION", RowY(4), ToggleVibration);
        if (GraphicsPresets.AreAvailable) graphicsToggle = AddToggleRow(factory, "GRAPHICS", RowY(5), NextGraphics);
        AboutPanel about = AboutPanel.Create(factory, transform);
        factory.Button(transform, "ABOUT", new Vector2(0f, -425f), new Vector2(640f, 100f), about.Open);
        factory.Button(transform, "BACK", new Vector2(0f, -560f), new Vector2(640f, 120f), () => gameObject.SetActive(false)).gameObject.AddComponent<OnBackKey>();
        about.transform.SetAsLastSibling(); // Over everything else.
    }

    private static float RowY(int row) => FIRST_ROW - row * ROW_SPACING;

    private (TextMeshProUGUI, Button) AddRow(MenuFactory factory, string title, float y, System.Action<float> change, UnityEngine.Events.UnityAction toggle)
    {
        MenuFactory.Card(transform, new Vector2(0f, y), new Vector2(900f, ROW_HEIGHT));
        factory.LeftLabel(transform, title, new Vector2(-305f, y), new Vector2(220f, 80f), 52f).text = title;
        factory.Button(transform, "-", new Vector2(-105f, y), new Vector2(110f, 110f), () => change(-VOLUME_STEP));
        TextMeshProUGUI value = factory.Label(transform, title + " Volume", new Vector2(30f, y), new Vector2(140f, 80f), 48f);
        factory.Button(transform, "+", new Vector2(165f, y), new Vector2(110f, 110f), () => change(VOLUME_STEP));
        return (value, factory.Button(transform, title + " Toggle", new Vector2(335f, y), new Vector2(180f, 110f), toggle));
    }

    private Button AddToggleRow(MenuFactory factory, string title, float y, UnityEngine.Events.UnityAction toggle)
    {
        MenuFactory.Card(transform, new Vector2(0f, y), new Vector2(900f, ROW_HEIGHT));
        factory.LeftLabel(transform, title, new Vector2(-165f, y), new Vector2(500f, 80f), 52f).text = title;
        return factory.Button(transform, title + " Toggle", new Vector2(275f, y), new Vector2(300f, 110f), toggle);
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

    // Goes around, from the lowest to the highest.
    private static void NextGraphics()
    {
        GameSettings.Graphics = (GameSettings.Graphics + 1) % GraphicsPresets.COUNT;
        GraphicsPresets.Apply();
    }

    // Turning it on answers with one, so the player knows it works.
    private static void ToggleVibration()
    {
        GameSettings.IsVibrationOn = !GameSettings.IsVibrationOn;
        HapticsManager.Play(HapticCue.GateClaimed);
    }

    // Rounded, so ten steps down always end at exactly 0.
    private static float Step(float volume, float step) => Mathf.Round((volume + step) * 10f) / 10f;

    private void Refresh()
    {
        ShowRow(musicText, musicToggle, GameSettings.MusicVolume, GameSettings.IsMusicMuted);
        ShowRow(sfxText, sfxToggle, GameSettings.SfxVolume, GameSettings.IsSfxMuted);
        shakeToggle.GetComponentInChildren<TextMeshProUGUI>(true).text = GameSettings.IsShakeReduced ? "REDUCED" : "FULL";
        flashToggle.GetComponentInChildren<TextMeshProUGUI>(true).text = GameSettings.IsFlashReduced ? "REDUCED" : "FULL";
        if (graphicsToggle != null) graphicsToggle.GetComponentInChildren<TextMeshProUGUI>(true).text = GraphicsPresets.Name(GameSettings.Graphics);
        vibrationToggle.GetComponentInChildren<TextMeshProUGUI>(true).text = GameSettings.IsVibrationOn ? "ON" : "OFF";
    }

    private static void ShowRow(TextMeshProUGUI value, Button toggle, float volume, bool isMuted)
    {
        value.text = SquadText.Percent(volume);
        value.color = isMuted ? MenuFactory.DISABLED_COLOR : MenuFactory.TEXT_COLOR;
        toggle.GetComponentInChildren<TextMeshProUGUI>(true).text = isMuted ? "MUTED" : "ON";
    }
}
