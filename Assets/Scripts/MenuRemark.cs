using TMPro;
using UnityEngine;

/// <summary>
/// After a win with a remark, one of the Specialists on the way home says it once in the main menu. The bubble stays over the
/// heads of the squad, and clear of the title and the buttons.
/// </summary>
public class MenuRemark : MonoBehaviour
{
    private const float AFTER = 1.5f, SECONDS = 4.6f, GEAR = 150f, ABOVE = 0.012f;

    private CampBubble bubble;
    private MenuBackdrop scene;
    private RectTransform title, screen;
    private float elapsed;
    private int speaker;
    private bool hasSaid;

    public static void Create(GameObject home, Canvas canvas, RectTransform title)
    {
        if (!CampaignRemarks.Waiting.HasValue) return;
        var remark = home.AddComponent<MenuRemark>();
        remark.screen = (RectTransform)canvas.rootCanvas.transform;
        remark.title = title;
        remark.bubble = CampBubble.Create(remark.screen);
        remark.bubble.transform.SetAsFirstSibling(); // Behind everything else, and over the whole screen, as the camera sees it.
    }

    void OnDisable()
    {
        if (bubble != null) bubble.HideNow();
    }

#if !SWARM_SIM
    void LateUpdate()
    {
        elapsed += Mathf.Min(Time.unscaledDeltaTime, 1f / 30f);
        if (elapsed < AFTER) return;
        if (!hasSaid && !Begin()) return;
        if (elapsed > AFTER + SECONDS) bubble.Hide();
        if (elapsed > AFTER + SECONDS + 1f)
        {
            enabled = false;
            return;
        }
        Rect who = scene.Seen(speaker);
        bubble.Follow(new Vector2(who.center.x, who.yMax + ABOVE), Free());
    }

    private bool Begin()
    {
        scene = FindAnyObjectByType<MenuBackdrop>();
        int? stage = CampaignRemarks.Waiting;
        if (scene == null || !stage.HasValue || !CampaignRemarks.TryGet(stage.Value, out CampaignRemarks.Remark remark))
        {
            enabled = false;
            return false;
        }
        CampaignRemarks.Waiting = null;
        hasSaid = true;
        if (scene.Companions == 0)
        {
            enabled = false; // The hero keeps it to themselves.
            return false;
        }
        speaker = 1 + stage.Value % scene.Companions; // 0 is the hero.
        bubble.Say(remark.text.Replace('\n', ' '));
        return true;
    }

    // Over every head, so nobody is covered.
    private Rect Free()
    {
        float low = 0f;
        for (int i = 0; i <= scene.Companions; i++) low = Mathf.Max(low, scene.Seen(i).yMax);
        Vector2 size = screen.rect.size;
        if (ScreenShape.IsWide) return Rect.MinMaxRect(MenuBackdrop.WIDE_MENU / size.x, low, 1f, 1f - GEAR / size.y);
        float top = screen.InverseTransformPoint(title.TransformPoint(new Vector3(0f, title.rect.yMin, 0f))).y / size.y + 0.5f;
        return Rect.MinMaxRect(0f, low, 1f, top);
    }
#endif
}
