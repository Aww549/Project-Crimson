using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Volume, mute, comfort and graphics, and the way to the About page. Covers whichever menu opened it.</summary>
public class SettingsPanel : ShutterPage
{
    private const int NOTCHES = 10;
    private const float VOLUME_STEP = 1f / NOTCHES, VOLUME_ROW = 214f;
    private const string GEAR_PATH = "UI/Gear";
    private static readonly Color LIT = new Color32(250, 190, 48, 255), DARK = new Color32(20, 26, 40, 255), MUTED = new Color32(92, 98, 112, 255);

    private Image[] musicNotches, sfxNotches, graphicsNotches;
    private FlipSwitch musicSwitch, sfxSwitch, shakeSwitch, flashSwitch, vibrationSwitch;
    private TextMeshProUGUI graphicsText;

    /// <summary>Builds it hidden. Create it last, so it is drawn over everything else.</summary>
    public static SettingsPanel Create(MenuFactory factory, Transform parent) => Create<SettingsPanel>(factory, parent, "SETTINGS");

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

    protected override void Build()
    {
        (musicNotches, musicSwitch) = AddVolume("MUSIC", ChangeMusic, () => GameSettings.IsMusicMuted = !GameSettings.IsMusicMuted);
        (sfxNotches, sfxSwitch) = AddVolume("SOUND", ChangeSfx, () => GameSettings.IsSfxMuted = !GameSettings.IsSfxMuted);
        vibrationSwitch = AddSwitch(0, "VIBRATION", ToggleVibration);
        shakeSwitch = AddSwitch(1, "SCREEN SHAKE", () => GameSettings.IsShakeReduced = !GameSettings.IsShakeReduced);
        flashSwitch = AddSwitch(1, "FLASHES", () => GameSettings.IsFlashReduced = !GameSettings.IsFlashReduced);
        if (GraphicsPresets.AreAvailable) AddGraphics();
        AboutPanel about = AboutPanel.Create(Factory, transform);
        RectTransform row = Row(1, "About", 116f, false);
        MenuFactory.Fill((RectTransform)Factory.Button(row, "ABOUT", Vector2.zero, Vector2.zero, about.Open).transform, 0f, 1f);
        about.transform.SetAsLastSibling(); // Over everything else.
    }

    // The name and its switch above, ten notches between minus and plus below.
    private (Image[], FlipSwitch) AddVolume(string title, System.Action<float> change, UnityAction toggle)
    {
        RectTransform row = Row(0, title, VOLUME_ROW);
        RectTransform upper = MenuFactory.TopStrip(row, "Upper", 6f, 104f), lower = MenuFactory.BottomStrip(row, "Lower", 104f);
        lower.anchoredPosition += Vector2.up * 2f;
        Name(upper, title);
        FlipSwitch flip = FlipSwitch.On(At(upper, title + " Toggle", 22f, 380f, toggle), Factory);
        Button less = At(lower, title + " -", 0f, 96f, () => change(-VOLUME_STEP)), more = At(lower, title + " +", 22f, 96f, () => change(VOLUME_STEP));
        less.GetComponentInChildren<TextMeshProUGUI>(true).text = "-";
        more.GetComponentInChildren<TextMeshProUGUI>(true).text = "+";
        var left = (RectTransform)less.transform;
        left.anchorMin = Vector2.zero;
        left.anchorMax = new Vector2(0f, 1f);
        left.pivot = new Vector2(0f, 0.5f);
        left.anchoredPosition = new Vector2(22f, 0f);
        RectTransform middle = MenuFactory.FullScreen(lower, "Notches");
        middle.offsetMin = new Vector2(136f, 20f);
        middle.offsetMax = new Vector2(-136f, -20f);
        return (Notches(middle, NOTCHES), flip);
    }

    private static Image[] Notches(RectTransform place, int count)
    {
        var notches = new Image[count];
        for (int i = 0; i < count; i++)
        {
            RectTransform notch = MenuFactory.FullScreen(place, "Notch");
            MenuFactory.Fill(notch, i / (float)count, (i + 1f) / count);
            notch.offsetMin = new Vector2(5f, 0f);
            notch.offsetMax = new Vector2(-5f, 0f);
            notches[i] = MenuFactory.Plate(notch, "UI/Rounded", DARK);
            notches[i].pixelsPerUnitMultiplier = 32f / 7f;
        }
        return notches;
    }

    private FlipSwitch AddSwitch(int column, string title, UnityAction toggle)
    {
        RectTransform row = Row(column, title);
        Name(row, title, 0.52f);
        return FlipSwitch.On(At(row, title + " Toggle", 22f, 400f, toggle), Factory);
    }

    // More than two choices, so the whole plate steps through them.
    private void AddGraphics()
    {
        RectTransform row = Row(1, "GRAPHICS");
        Name(row, "GRAPHICS", 0.4f);
        Button button = At(row, "GRAPHICS Toggle", 22f, 400f, NextGraphics);
        button.GetComponentInChildren<TextMeshProUGUI>(true).text = "";
        RectTransform upper = MenuFactory.FullScreen(button.transform, "State"), lower = MenuFactory.FullScreen(button.transform, "Notches");
        MenuFactory.Fill(upper, 0f, 1f, 0.32f, 1f);
        graphicsText = Factory.Line(upper, 44f, TextAlignmentOptions.Center);
        graphicsText.font = Factory.TitleFont;
        MenuFactory.Fill(lower, 0.08f, 0.92f, 0.14f, 0.32f);
        graphicsNotches = Notches(lower, GraphicsPresets.COUNT);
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
    private static float Step(float volume, float step) => Mathf.Round((volume + step) * NOTCHES) / NOTCHES;

    private void Refresh()
    {
        ShowVolume(musicNotches, musicSwitch, GameSettings.MusicVolume, GameSettings.IsMusicMuted);
        ShowVolume(sfxNotches, sfxSwitch, GameSettings.SfxVolume, GameSettings.IsSfxMuted);
        shakeSwitch.Show(!GameSettings.IsShakeReduced, GameSettings.IsShakeReduced ? "REDUCED" : "FULL");
        flashSwitch.Show(!GameSettings.IsFlashReduced, GameSettings.IsFlashReduced ? "REDUCED" : "FULL");
        vibrationSwitch.Show(GameSettings.IsVibrationOn, GameSettings.IsVibrationOn ? "ON" : "OFF");
        if (graphicsText == null) return;
        graphicsText.text = GraphicsPresets.Name(GameSettings.Graphics);
        for (int i = 0; i < graphicsNotches.Length; i++) graphicsNotches[i].color = i <= GameSettings.Graphics ? LIT : DARK;
    }

    private static void ShowVolume(Image[] notches, FlipSwitch flip, float volume, bool isMuted)
    {
        int lit = Mathf.RoundToInt(volume * NOTCHES);
        for (int i = 0; i < notches.Length; i++) notches[i].color = i >= lit ? DARK : isMuted ? MUTED : LIT;
        flip.Show(!isMuted, isMuted ? "MUTED" : "ON");
    }
}
