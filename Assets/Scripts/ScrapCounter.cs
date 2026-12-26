#if !SWARM_SIM
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The Scrap of this run, on a paper tag. Every gain lights the tag up in gold. Gains in quick succession keep it
/// lit, and a Vault lights it for longer.
/// </summary>
public class ScrapCounter : MonoBehaviour
{
    private const float HOLD = 0.05f, FADE_SECONDS = 0.42f, VAULT_HOLD = 0.7f, GROW = 0.07f, LIGHT = 13f;

    private RectTransform plate;
    private CanvasRenderer gold, around;
    private float hold, glow;
    private bool wasLit;

    public static ScrapCounter Create(RectTransform plate)
    {
        var counter = plate.gameObject.AddComponent<ScrapCounter>();
        counter.plate = plate;
        RectTransform light = MenuFactory.FullScreen(plate, "Light");
        light.offsetMin = Vector2.one * -LIGHT;
        light.offsetMax = Vector2.one * LIGHT;
        counter.around = HudPaper.Shape(light, HudPaper.GOLD, HudPaper.ROUND + LIGHT).canvasRenderer;
        HudPaper.Sheet(MenuFactory.FullScreen(plate, "Tag"), HudPaper.TAG);
        // The same tag again, in gold.
        Image gold = HudPaper.Sheet(MenuFactory.FullScreen(plate, "Gold"), HudPaper.TAG);
        gold.color = HudPaper.GOLD;
        counter.gold = gold.canvasRenderer;
        counter.Show();
        return counter;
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
        around.SetAlpha(strength * 0.4f);
        plate.localScale = Vector3.one * (1f + GROW * strength);
    }
}
#endif
