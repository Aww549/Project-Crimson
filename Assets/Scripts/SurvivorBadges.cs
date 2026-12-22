using UnityEngine;

/// <summary>A row of badges for one Specialist: Tier 3, Scarred, and how they are doing.</summary>
public class SurvivorBadges : MonoBehaviour
{
    private const float GAP = 8f;

    private readonly StatusBadge[] badges = new StatusBadge[3];
    private float alignment;
    private int shown;

    /// <summary>The anchor and position are for the row's own end: alignment 0 grows right, 1 grows left and 0.5 stays centered.</summary>
    public static SurvivorBadges Create(Transform parent, Vector2 anchor, Vector2 position, float height, float alignment)
    {
        var rect = new GameObject("Badges", typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.sizeDelta = Vector2.zero;
        rect.anchoredPosition = position;

        var row = rect.gameObject.AddComponent<SurvivorBadges>();
        row.alignment = alignment;
        for (int i = 0; i < row.badges.Length; i++) row.badges[i] = StatusBadge.Create(rect, height);
        return row;
    }

    /// <summary>Leave the condition out where it is already obvious, such as in a Squad Slot.</summary>
    public bool Show(Survivor specialist, BadgeKind? condition)
    {
        shown = 0;
        if (specialist.tier >= SpecialistRules.TOP_TIER) Add(BadgeKind.TopTier);
        if (specialist.isScarred) Add(BadgeKind.Scarred);
        if (condition.HasValue) Add(condition.Value);
        for (int i = shown; i < badges.Length; i++) badges[i].Hide();
        Arrange();
        return shown > 0;
    }

    public void Hide()
    {
        foreach (StatusBadge badge in badges) badge.Hide();
    }

    private void Add(BadgeKind kind) => badges[shown++].Show(kind);

    private void Arrange()
    {
        float width = -GAP;
        for (int i = 0; i < shown; i++) width += badges[i].Width + GAP;
        float x = -width * alignment;
        for (int i = 0; i < shown; i++)
        {
            ((RectTransform)badges[i].transform).anchoredPosition = new Vector2(x, 0f);
            x += badges[i].Width + GAP;
        }
    }
}