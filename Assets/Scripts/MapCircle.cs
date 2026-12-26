using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Somebody circles a place on the map in a hurry: two loops in red pencil that do not quite meet. It is drawn, flashes twice and
/// then stays. On real time.
/// </summary>
public class MapCircle : MonoBehaviour
{
    private const string FOLDER = "UI/Map/";
    private const float LOOP_SECONDS = 0.24f, REST = 0.12f, FLASH_SECONDS = 0.34f, MAX_STEP = 1f / 30f;
    private const int FLASHES = 2;
    private static readonly Color PENCIL = new Color32(196, 34, 22, 255);

    private RectTransform rect;
    private Image[] loops;
    private CanvasGroup group;
    private float elapsed, strength = 1f, wanted = 1f;
    private bool isDrawing;

    public static MapCircle Create(RectTransform rect)
    {
        var circle = rect.gameObject.AddComponent<MapCircle>();
        circle.rect = rect;
        circle.group = rect.gameObject.AddComponent<CanvasGroup>();
        circle.group.blocksRaycasts = false;
        circle.loops = new Image[2];
        for (int i = 0; i < 2; i++)
        {
            Image loop = MenuFactory.Plate(MenuFactory.FullScreen(rect, "Loop"), FOLDER + "Loop" + (i + 1), PENCIL);
            loop.type = Image.Type.Filled;
            loop.fillMethod = Image.FillMethod.Radial360;
            loop.fillOrigin = (int)(i == 0 ? Image.Origin360.Top : Image.Origin360.Bottom); // Where the pencil sets down.
            loop.fillClockwise = true;
            circle.loops[i] = loop;
        }
        rect.gameObject.SetActive(false);
        return circle;
    }

    /// <summary>Which place is circled, or 0.</summary>
    public int Stage { get; private set; }

    /// <summary>Around this place. Drawn anew, or simply there.</summary>
    public void Draw(int stage, Vector2 at, float size, bool isDrawn)
    {
        Stage = stage;
        rect.anchoredPosition = at;
        rect.sizeDelta = Vector2.one * size;
        strength = wanted = 1f;
        isDrawing = isDrawn;
        elapsed = 0f;
        rect.gameObject.SetActive(true);
        Show();
    }

    /// <summary>Another place counts now. This one stays, but faint.</summary>
    public void StepBack() => wanted = 0.32f;

    void Update()
    {
        float step = Mathf.Min(Time.unscaledDeltaTime, MAX_STEP);
        if (strength != wanted) strength = Mathf.MoveTowards(strength, wanted, step * 2.5f);
        else if (!isDrawing) return;
        elapsed += step;
        Show();
        if (elapsed > 2f * LOOP_SECONDS + REST + FLASHES * FLASH_SECONDS) isDrawing = false;
    }

    private void Show()
    {
        for (int i = 0; i < 2; i++) loops[i].fillAmount = isDrawing ? Mathf.Clamp01(elapsed / LOOP_SECONDS - i) : 1f;
        float since = elapsed - 2f * LOOP_SECONDS - REST, flash = isDrawing && since > 0f && since < FLASHES * FLASH_SECONDS ? 0.5f - 0.5f * Mathf.Cos(since / FLASH_SECONDS * 2f * Mathf.PI) : 0f;
        group.alpha = strength * (1f - flash * (GameSettings.IsFlashReduced ? 0.35f : 0.8f));
        rect.localScale = Vector3.one * (1f + 0.07f * flash);
    }
}
