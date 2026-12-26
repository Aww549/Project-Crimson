using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The feeling of the results screen. The mist thins out over the map, and the shutter comes up. A win slams its title in with a burst of embers and kicks the total. A defeat lets
/// blood soak in from the edges.
/// Purely visual, and on real time. The embers have their own canvas, so the text is never rebuilt for them.
/// </summary>
public class RunEndMood : MonoBehaviour
{
    private const string BLOOD_PATH = "UI/RunEndBlood";
    private const float MAX_STEP = 1f / 30f;

    private const float SLAM_SECONDS = 0.2f;
    private const float SLAM_SCALE = 1.6f;
    private const float SHAKE_SECONDS = 0.3f;
    private const float SHAKE_DISTANCE = 16f;
    private const float KICK_SECONDS = 0.25f;
    private const float KICK_SCALE = 0.12f;

    private const float THIN_SECONDS = 1.1f, TITLE_AT = 0.45f; // The title waits until there is something to stand over.
    private const float SHUTTER_AT = 0.4f, SHUTTER_SECONDS = 0.4f, SETTLE_SECONDS = 0.25f, SETTLE = 7f;

    private const int EMBERS_PER_BURST = 30;
    private const float SECOND_BURST = 0.55f;
    private const float EMBER_SECONDS = 1.4f;
    private const float EMBER_GRAVITY = 1500f;
    private static readonly Color HOT_COLOR = new Color(1f, 0.86f, 0.5f);
    private static readonly Color COLD_COLOR = new Color(0.75f, 0.2f, 0.04f);

    private const float SOAK_SECONDS = 0.6f;
    private const float SOAK_SCALE = 1.35f;

    private struct Ember
    {
        public RectTransform rect;
        public Image image;
        public Vector2 velocity;
        public Vector2 size;
        public float startTime;
    }

    private static readonly int CLOCK = Shader.PropertyToID("_MistTime");

    private RectTransform title, shutter;
    private CanvasRenderer cover;
    private float thinned, closing, closeSeconds;
    private Vector2 shutterRest;
    private bool isShutterWide, isUp;
    private RectTransform total;
    private RectTransform emberArea;
    private Image blood;
    private Ember[] embers;
    private float totalKickTime;
    private float elapsed;

    // Building
    #region
    /// <summary>For a defeat. The blood goes behind everything that is added to the root later.</summary>
    public void Bleed(Transform root)
    {
        blood = AddImage(root, "Blood", Resources.Load<Sprite>(BLOOD_PATH), Color.clear);
        blood.rectTransform.anchorMin = Vector2.zero;
        blood.rectTransform.anchorMax = Vector2.one;
        blood.rectTransform.offsetMin = blood.rectTransform.offsetMax = Vector2.zero;
        Soak();
    }

    /// <summary>The mist in front of the map goes, and the shutter slides in from below, or from the right.</summary>
    public void Emerge(Image mist, RectTransform panel, bool isWide)
    {
        cover = mist.canvasRenderer;
        thinned = 1f;
        shutter = panel;
        shutterRest = panel.anchoredPosition;
        isShutterWide = isWide;
    }

    /// <summary>For a win. The title needs a parent of its own to move in.</summary>
    public void Celebrate(Transform root, RectTransform titleText, RectTransform totalText, float kickTime, bool isFinale)
    {
        title = titleText;
        total = totalText;
        totalKickTime = kickTime;
        BuildEmbers(root, isFinale ? 2 * EMBERS_PER_BURST : EMBERS_PER_BURST);
        MoveTitle();
        MoveEmbers();
    }

    private void BuildEmbers(Transform root, int count)
    {
        emberArea = MenuFactory.FullScreen(root, "Embers");
        emberArea.gameObject.AddComponent<Canvas>(); // No raycaster, so it never catches a tap.
        embers = new Ember[count];
        var random = new System.Random(); // Never UnityEngine.Random: spawns share that.
        float Range(float from, float to) => Mathf.Lerp(from, to, (float)random.NextDouble());
        for (int i = 0; i < count; i++)
        {
            Image image = AddImage(emberArea, "Ember", null, HOT_COLOR);
            float angle = Range(15f, 165f) * Mathf.Deg2Rad;
            embers[i] = new Ember
            {
                rect = image.rectTransform,
                image = image,
                velocity = new Vector2(Mathf.Cos(angle) * 1.3f, Mathf.Sin(angle)) * Range(350f, 1150f),
                size = new Vector2(Range(14f, 38f), Range(3f, 6f)),
                startTime = TITLE_AT + SLAM_SECONDS + (i < EMBERS_PER_BURST ? 0f : SECOND_BURST)
            };
        }
    }

    private static Image AddImage(Transform parent, string name, Sprite sprite, Color color)
    {
        var image = new GameObject(name).AddComponent<Image>();
        image.transform.SetParent(parent, false);
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }
    #endregion

    // Moving
    #region
    void Update()
    {
        elapsed += Mathf.Min(Time.unscaledDeltaTime, MAX_STEP);
        Shader.SetGlobalFloat(CLOCK, Time.unscaledTime);
        Thin();
        if (shutter != null && !isUp) RaiseShutter();
        if (blood != null && elapsed < SOAK_SECONDS + MAX_STEP) Soak();
        if (title != null)
        {
            MoveTitle();
            if (emberArea.gameObject.activeSelf) MoveEmbers();
        }
    }

    private void Thin()
    {
        if (closeSeconds > 0f) closing += Mathf.Min(Time.unscaledDeltaTime, MAX_STEP) / closeSeconds;
        float left = Mathf.Max(1f - Mathf.Clamp01(elapsed / THIN_SECONDS), Mathf.Clamp01(closing * 1.15f));
        if (left == thinned) return;
        thinned = left;
        cover.gameObject.SetActive(left > 0f);
        cover.SetAlpha(left);
    }

    /// <summary>The mist closes over everything again.</summary>
    public void Close(float seconds)
    {
        cover.transform.SetAsLastSibling();
        closeSeconds = seconds;
    }

    // Fast, then a hard stop, and it sinks back by a finger's width. Heavy things do not bounce.
    private void RaiseShutter()
    {
        float left = 1f - Mathf.Clamp01((elapsed - SHUTTER_AT) / SHUTTER_SECONDS), settling = Mathf.Clamp01((elapsed - SHUTTER_AT - SHUTTER_SECONDS) / SETTLE_SECONDS);
        float way = (isShutterWide ? shutter.rect.width : shutter.rect.height) + 320f;
        float off = left > 0f ? -way * left * left : SETTLE * Mathf.Sin(settling * Mathf.PI);
        shutter.anchoredPosition = shutterRest + (isShutterWide ? Vector2.left * off : Vector2.up * off);
        isUp = settling >= 1f;
    }

    private void Soak()
    {
        float left = 1f - Mathf.Clamp01(elapsed / SOAK_SECONDS);
        left *= left;
        blood.color = new Color(1f, 1f, 1f, 1f - left);
        blood.rectTransform.localScale = Vector3.one * Mathf.Lerp(1f, SOAK_SCALE, left);
    }

    private void MoveTitle()
    {
        float since = elapsed - TITLE_AT, falling = Mathf.Clamp01(since / SLAM_SECONDS);
        title.localScale = since < 0f ? Vector3.zero : Vector3.one * Mathf.Lerp(SLAM_SCALE, 1f, falling * falling);
        float shake = GameSettings.IsShakeReduced || falling < 1f ? 0f : 1f - Mathf.Clamp01((since - SLAM_SECONDS) / SHAKE_SECONDS);
        title.anchoredPosition = new Vector2(Mathf.Sin(elapsed * 95f), Mathf.Cos(elapsed * 71f)) * (SHAKE_DISTANCE * shake * shake);

        float kick = 1f - Mathf.Clamp01((elapsed - totalKickTime) / KICK_SECONDS);
        total.localScale = Vector3.one * (elapsed < totalKickTime ? 1f : 1f + KICK_SCALE * kick * kick);
    }

    // Each one points along its path, and cools and shrinks as it falls.
    private void MoveEmbers()
    {
        Vector3 origin = emberArea.InverseTransformPoint(title.parent.position);
        bool isAnyAlive = false;
        for (int i = 0; i < embers.Length; i++)
        {
            float age = elapsed - embers[i].startTime;
            float left = age < 0f ? 0f : 1f - Mathf.Clamp01(age / EMBER_SECONDS);
            isAnyAlive |= age < EMBER_SECONDS;
            Vector2 speed = embers[i].velocity + new Vector2(0f, -EMBER_GRAVITY * age);
            Vector2 travelled = embers[i].velocity * age + new Vector2(0f, -0.5f * EMBER_GRAVITY * age * age);
            embers[i].rect.localPosition = origin + (Vector3)travelled;
            embers[i].rect.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(speed.y, speed.x) * Mathf.Rad2Deg);
            embers[i].rect.sizeDelta = embers[i].size * Mathf.Sqrt(left);
            embers[i].image.color = Color.Lerp(COLD_COLOR, HOT_COLOR, left);
        }
        if (!isAnyAlive) emberArea.gameObject.SetActive(false);
    }
    #endregion
}