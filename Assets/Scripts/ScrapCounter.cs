#if !SWARM_SIM
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The Scrap of this run, in the middle of its plate. Every gain lights the plate up in gold. Gains in quick succession keep it
/// lit, and a Vault lights it for longer.
/// </summary>
public class ScrapCounter : MonoBehaviour
{
    private const float HOLD = 0.05f, FADE_SECONDS = 0.42f, VAULT_HOLD = 0.7f, GROW = 0.07f, LIGHT = 13f;
    private static readonly Color GOLD = new Color32(251, 196, 40, 255);

    private RectTransform plate;
    private CanvasRenderer gold, around;
    private TextMeshProUGUI amount;
    private Color quiet;
    private float hold, glow;
    private bool wasLit;

    public static ScrapCounter Create(RectTransform plate, TextMeshProUGUI amount, float height)
    {
        var counter = plate.gameObject.AddComponent<ScrapCounter>();
        counter.plate = plate;
        counter.amount = amount;
        counter.quiet = amount.color;
        RectTransform light = MenuFactory.FullScreen(plate, "Light");
        light.offsetMin = Vector2.one * -LIGHT;
        light.offsetMax = Vector2.one * LIGHT;
        counter.around = Pill(light, height + 2f * LIGHT);
        counter.gold = Pill(MenuFactory.FullScreen(plate, "Gold"), height);
        counter.Show();
        return counter;
    }

    private static CanvasRenderer Pill(RectTransform rect, float height)
    {
        Image image = MenuFactory.Plate(rect, "UI/Rounded", GOLD);
        image.pixelsPerUnitMultiplier = 64f / height;
        return image.canvasRenderer;
    }

    public void Gain(bool isVault = false)
    {
        glow = 1f;
        hold = Mathf.Max(hold, isVault ? VAULT_HOLD : HOLD);
        Show();
    }

    void Update()
    {
        if (glow <= 0f && !wasLit) return;
        if (hold > 0f) hold -= Time.deltaTime;
        else glow = Mathf.Max(0f, glow - Time.deltaTime / FADE_SECONDS);
        Show();
    }

    private void Show()
    {
        wasLit = glow > 0f;
        float strength = glow * glow;
        if (GameSettings.IsFlashReduced) strength *= 0.55f;
        gold.SetAlpha(strength);
        around.SetAlpha(strength * 0.32f);
        // Dark on bright gold, as on the buttons.
        amount.color = Color.Lerp(quiet, MenuFactory.ACCENT_TEXT_COLOR, Mathf.InverseLerp(0.3f, 0.6f, strength));
        plate.localScale = Vector3.one * (1f + GROW * strength);
    }
}
#endif
