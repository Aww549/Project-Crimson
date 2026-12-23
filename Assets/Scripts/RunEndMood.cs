using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The feeling of the results screen. A win slams its title in over turning light rays and a burst of sparks, kicks the
/// total and makes the next button breathe. A defeat lets blood soak in from the edges. Purely visual, and on real time.
/// What keeps moving has its own canvas, so the text is never rebuilt for it.
/// </summary>
public class RunEndMood : MonoBehaviour
{
    private const string RAYS_PATH = "UI/VictoryRays";
    private const string BLOOD_PATH = "UI/RunEndBlood";
    private const float MAX_STEP = 1f / 30f;

    private const float SLAM_SECONDS = 0.2f;
    private const float SLAM_SCALE = 1.6f;
    private const float SHAKE_SECONDS = 0.3f;
    private const float SHAKE_DISTANCE = 16f;
    private const float KICK_SECONDS = 0.25f;
    private const float KICK_SCALE = 0.12f;
    private const float PULSE_START = 1.4f;
    private const float PULSES_PER_SECOND = 0.8f;
    private const float PULSE_SCALE = 0.025f;

    private const float RAYS_SIZE = 2100f;
    private const float RAYS_DEGREES_PER_SECOND = 9f;
    private const float RAYS_ALPHA = 0.3f;
    private const float FINALE_RAYS_ALPHA = 0.5f;
    private static readonly Color RAYS_COLOR = new Color(1f, 0.78f, 0.25f);

    private const int SPARKS_PER_BURST = 24;
    private const float SECOND_BURST = 0.55f;
    private const float SPARK_SECONDS = 1.3f;
    private const float SPARK_GRAVITY = 1700f;
    private static readonly Color SPARK_COLOR = new Color(1f, 0.8f, 0.2f);
    private static readonly Color HOT_SPARK_COLOR = new Color(1f, 0.96f, 0.75f);

    private const float SOAK_SECONDS = 0.6f;
    private const float SOAK_SCALE = 1.35f;

    private struct Spark
    {
        public RectTransform rect;
        public Vector2 velocity;
        public float startTime;
        public float size;
    }

    private RectTransform title;
    private RectTransform total;
    private RectTransform nextButton;
    private RectTransform rays;
    private RectTransform sparkArea;
    private Image blood;
    private Spark[] sparks;
    private float totalKickTime;
    private float elapsed;

    /// <summary>Off while the button is warning about something.</summary>
    public bool IsPulsing { get; set; } = true;

    /// <summary>The blood goes behind everything that is added to the root later.</summary>
    public static RunEndMood Defeat(Transform root)
    {
        var mood = root.gameObject.AddComponent<RunEndMood>();
        mood.blood = AddImage(root, "Blood", Resources.Load<Sprite>(BLOOD_PATH), Color.clear);
        Stretch(mood.blood.rectTransform);
        mood.Place();
        return mood;
    }

    /// <summary>Call once everything is built. The title and the next button each need a parent of their own to move in.</summary>
    public static RunEndMood Victory(Transform root, RectTransform title, RectTransform total, RectTransform nextButton, float totalKickTime, bool isFinale)
    {
        var mood = root.gameObject.AddComponent<RunEndMood>();
        mood.title = title;
        mood.total = total;
        mood.nextButton = nextButton;
        mood.totalKickTime = totalKickTime;
        mood.BuildRays(isFinale);
        mood.BuildSparks(root, isFinale ? 2 * SPARKS_PER_BURST : SPARKS_PER_BURST);
        mood.Place();
        return mood;
    }

    // Building
    #region
    private void BuildRays(bool isFinale)
    {
        RectTransform layer = AddLayer(title.parent, "Rays");
        layer.SetAsFirstSibling();
        Color color = RAYS_COLOR;
        color.a = isFinale ? FINALE_RAYS_ALPHA : RAYS_ALPHA;
        rays = AddImage(layer, "Rays", Resources.Load<Sprite>(RAYS_PATH), color).rectTransform;
        rays.sizeDelta = new Vector2(RAYS_SIZE, RAYS_SIZE);
    }

    private void BuildSparks(Transform root, int count)
    {
        sparkArea = AddLayer(root, "Sparks");
        sparks = new Spark[count];
        var random = new System.Random(); // Never UnityEngine.Random: spawns share that.
        float Range(float from, float to) => Mathf.Lerp(from, to, (float)random.NextDouble());
        for (int i = 0; i < count; i++)
        {
            Image image = AddImage(sparkArea, "Spark", MenuFactory.Rounded, i % 3 == 0 ? HOT_SPARK_COLOR : SPARK_COLOR);
            float angle = Range(15f, 165f) * Mathf.Deg2Rad;
            sparks[i] = new Spark
            {
                rect = image.rectTransform,
                velocity = new Vector2(Mathf.Cos(angle) * 1.2f, Mathf.Sin(angle)) * Range(450f, 1150f),
                startTime = SLAM_SECONDS + (i < SPARKS_PER_BURST ? 0f : SECOND_BURST),
                size = Range(10f, 24f)
            };
        }
    }

    // A canvas of its own. No raycaster, so it never catches a tap.
    private static RectTransform AddLayer(Transform parent, string name)
    {
        RectTransform layer = MenuFactory.FullScreen(parent, name);
        layer.gameObject.AddComponent<Canvas>();
        return layer;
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

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }
    #endregion

    // Moving
    #region
    void Update()
    {
        elapsed += Mathf.Min(Time.unscaledDeltaTime, MAX_STEP);
        Place();
    }

    private void Place()
    {
        if (blood != null)
        {
            Soak();
            return;
        }

        SlamTitle();
        float kick = 1f - Mathf.Clamp01((elapsed - totalKickTime) / KICK_SECONDS);
        total.localScale = Vector3.one * (elapsed < totalKickTime ? 1f : 1f + KICK_SCALE * kick * kick);

        float beat = Mathf.Max(0f, elapsed - PULSE_START) * PULSES_PER_SECOND * 2f * Mathf.PI;
        nextButton.localScale = Vector3.one * (IsPulsing ? 1f + PULSE_SCALE * (0.5f - 0.5f * Mathf.Cos(beat)) : 1f);

        if (!GameSettings.IsShakeReduced) rays.localEulerAngles = new Vector3(0f, 0f, -elapsed * RAYS_DEGREES_PER_SECOND);
        if (sparkArea.gameObject.activeSelf) MoveSparks();
    }

    private void Soak()
    {
        float progress = Mathf.Clamp01(elapsed / SOAK_SECONDS);
        float left = (1f - progress) * (1f - progress);
        blood.color = new Color(1f, 1f, 1f, 1f - left);
        blood.rectTransform.localScale = Vector3.one * Mathf.Lerp(1f, SOAK_SCALE, left);
        if (progress >= 1f) enabled = false;
    }

    private void SlamTitle()
    {
        float falling = Mathf.Clamp01(elapsed / SLAM_SECONDS);
        title.localScale = Vector3.one * Mathf.Lerp(SLAM_SCALE, 1f, falling * falling);
        float shake = GameSettings.IsShakeReduced || falling < 1f ? 0f : 1f - Mathf.Clamp01((elapsed - SLAM_SECONDS) / SHAKE_SECONDS);
        title.anchoredPosition = new Vector2(Mathf.Sin(elapsed * 95f), Mathf.Cos(elapsed * 71f)) * (SHAKE_DISTANCE * shake * shake);
    }

    private void MoveSparks()
    {
        Vector3 origin = sparkArea.InverseTransformPoint(title.parent.position);
        bool isAnyAlive = false;
        for (int i = 0; i < sparks.Length; i++)
        {
            float age = elapsed - sparks[i].startTime;
            float left = age < 0f ? 0f : 1f - Mathf.Clamp01(age / SPARK_SECONDS);
            isAnyAlive |= age < SPARK_SECONDS;
            Vector2 travelled = sparks[i].velocity * age + new Vector2(0f, -0.5f * SPARK_GRAVITY * age * age);
            sparks[i].rect.localPosition = origin + (Vector3)travelled;
            sparks[i].rect.sizeDelta = Vector2.one * (sparks[i].size * Mathf.Sqrt(left));
        }
        if (!isAnyAlive) sparkArea.gameObject.SetActive(false);
    }
    #endregion
}
