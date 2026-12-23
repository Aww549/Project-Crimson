using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A see-through hand that presses down on the squad and drags it to the other lane, over and over. Nothing in it
/// catches a touch, so a real finger goes straight through.
/// </summary>
public class GhostHand : MonoBehaviour
{
    private const string PATH = "UI/GhostHand";
    private const float HAND_SIZE = 230f;
    private const float FROM_X = -230f;
    private const float TO_X = 150f;
    private const float TIP_Y = 545f; // High enough for the whole hand to pass above the skill button.
    private const float TRAIL_HEIGHT = 46f;

    private const float PRESS_SECONDS = 0.25f;
    private const float DRAG_SECONDS = 0.6f;
    private const float HOLD_SECONDS = 0.25f;
    private const float FADE_SECONDS = 0.3f;
    private const float REST_SECONDS = 0.35f;
    private const float LIFTED_SCALE = 1.15f;
    private const float HAND_ALPHA = 0.85f;
    private const float TRAIL_ALPHA = 0.35f;
    private static readonly Color HAND_COLOR = new Color(1f, 0.97f, 0.9f);
    private static readonly Color TRAIL_COLOR = new Color(1f, 0.75f, 0.35f);

    private RectTransform hand;
    private RectTransform trail;
    private CanvasRenderer handRenderer;
    private CanvasRenderer trailRenderer;
    private float elapsed;

    public static GhostHand Create(Transform hud)
    {
        RectTransform area = MenuFactory.FullScreen(hud, "GhostHand");
        area.SetAsFirstSibling();
        area.anchorMin = area.anchorMax = new Vector2(0.5f, 0f);
        var ghost = area.gameObject.AddComponent<GhostHand>();

        Image trailImage = MenuFactory.Card(area, Vector2.zero, new Vector2(TRAIL_HEIGHT, TRAIL_HEIGHT));
        trailImage.name = "Trail";
        trailImage.color = TRAIL_COLOR;
        trailImage.pixelsPerUnitMultiplier = 64f / TRAIL_HEIGHT; // Round ends.
        ghost.trail = trailImage.rectTransform;
        ghost.trail.pivot = new Vector2(0f, 0.5f);
        ghost.trail.anchoredPosition = new Vector2(FROM_X - TRAIL_HEIGHT * 0.5f, TIP_Y);
        ghost.trailRenderer = trailImage.canvasRenderer;

        var handImage = new GameObject("Hand").AddComponent<Image>();
        handImage.sprite = Resources.Load<Sprite>(PATH);
        handImage.color = HAND_COLOR;
        handImage.raycastTarget = false;
        ghost.hand = handImage.rectTransform;
        ghost.hand.SetParent(area, false);
        ghost.hand.sizeDelta = new Vector2(HAND_SIZE, HAND_SIZE);
        ghost.hand.pivot = new Vector2(0.36f, 0.9f); // The fingertip.
        ghost.handRenderer = handImage.canvasRenderer;
        ghost.Place();
        return ghost;
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        Place();
    }

    private void Place()
    {
        const float DRAG_START = PRESS_SECONDS, FADE_START = PRESS_SECONDS + DRAG_SECONDS + HOLD_SECONDS;
        float time = Mathf.Repeat(elapsed, FADE_START + FADE_SECONDS + REST_SECONDS);
        float pressed = Mathf.Clamp01(time / PRESS_SECONDS);
        float dragged = Mathf.SmoothStep(0f, 1f, (time - DRAG_START) / DRAG_SECONDS);
        float shown = pressed * (1f - Mathf.Clamp01((time - FADE_START) / FADE_SECONDS));

        hand.anchoredPosition = new Vector2(Mathf.Lerp(FROM_X, TO_X, dragged), TIP_Y);
        hand.localScale = Vector3.one * Mathf.Lerp(LIFTED_SCALE, 1f, pressed);
        trail.sizeDelta = new Vector2(TRAIL_HEIGHT + (TO_X - FROM_X) * dragged, TRAIL_HEIGHT);
        handRenderer.SetAlpha(HAND_ALPHA * shown);
        trailRenderer.SetAlpha(TRAIL_ALPHA * shown);
    }
}
