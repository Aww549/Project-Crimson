using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Offers to end an Endless run on the player's terms. Takes the place of the meters at the top of the screen while the
/// extraction window is open, so it never covers the road. The whole object is inactive outside the window, so it can
/// neither catch a swipe nor react to its hotkey.
/// </summary>
public class ExtractButton : MonoBehaviour, IPointerClickHandler
{
    // As a fraction of screen width, matching the shortest lane swipe.
    private const float MAX_TAP_DRIFT = 0.06f;
    private const float POP_SECONDS = 0.25f;
    private const float POP_SCALE = 0.35f;
    private const float BREATHS_PER_SECOND = 1.2f;
    private const float BREATH_SCALE = 0.025f;

    [Tooltip("The question itself.")]
    [SerializeField] private TextMeshProUGUI label;

    /// <summary>The condensed font of the HUD.</summary>
    public TMP_FontAsset Font => label.font;

    private RectTransform timeFill;
    private float openTime;

    // A swipe that happens to start and end on the button must not end the run.
    public void OnPointerClick(PointerEventData eventData)
    {
        float drift = Vector2.Distance(eventData.position, eventData.pressPosition);
        if (drift < Screen.width * MAX_TAP_DRIFT) Extract();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) Extract();

        float age = Time.time - openTime;
        float pop = 1f - Mathf.Clamp01(age / POP_SECONDS);
        float breath = Mathf.Sin(age * BREATHS_PER_SECOND * 2f * Mathf.PI);
        float scale = 1f + POP_SCALE * pop * pop + BREATH_SCALE * breath;
        transform.localScale = new Vector3(scale, scale, 1f);
    }

    /// <summary>Shows the offer with this many seconds left on it, or hides it at 0. Returns true while it is open.</summary>
    public bool Show(float timeLeft)
    {
        bool isOpen = timeLeft > 0f;
        if (gameObject.activeSelf != isOpen)
        {
            gameObject.SetActive(isOpen);
            if (isOpen) Open();
        }
        if (isOpen) MenuFactory.SetBar(timeFill, timeLeft / EndlessRules.EXTRACTION_WINDOW);
        return isOpen;
    }

    private void Open()
    {
        if (timeFill == null) Build();
        openTime = Time.time;
        AudioManager.Play(SoundId.SkillReady);
        HapticsManager.Play(HapticCue.GateClaimed);
    }

    private void Build()
    {
        RunConfig config = GameDataManager.Instance != null ? GameDataManager.Instance.RunConfig : null;
        string bonus = SquadText.Percent(RunConfig.OrDefault(config).ExtractionBonus);

        Image tag = HudPaper.Sheet((RectTransform)transform);
        tag.color = HudPaper.GOLD;
        tag.raycastTarget = true;
        label.color = HudPaper.INK;
        TextMeshProUGUI hint = new MenuFactory(null, label.font).Label(transform, "Hint", new Vector2(0f, -24f), new Vector2(320f, 40f), 34f);
        hint.font = label.font;
        hint.color = label.color;
        hint.text = $"TAP TO LEAVE: +{bonus} {MenuFactory.SCRAP}";
        timeFill = MenuFactory.Bar(transform, new Vector2(0f, -56f), new Vector2(300f, 12f), HudPaper.PENCIL);
    }

    private static void Extract() => RunManager.Instance.EndRun(true);
}