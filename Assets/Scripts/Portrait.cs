using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The face of one Specialist: a round picture of their real model, a ring in the color of their Tier, and a small sign of
/// their class. PortraitArt takes the pictures. The only place the Tier colors are defined.
/// </summary>
public class Portrait : MonoBehaviour
{
    private const string FOLDER = "UI/Portraits/";
    private const float CHIP = 0.38f; // The class sign, as a share of the portrait.
    private static readonly Color CHIP_COLOR = new Color32(12, 17, 30, 255), AWAY_COLOR = new Color(0.42f, 0.44f, 0.5f);

    private Image face, ring, sign;
    private GameObject chip;

    public static Portrait Create(Transform parent, Vector2 anchor, Vector2 position, float size)
    {
        var rect = new GameObject("Portrait", typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(size, size);

        var portrait = rect.gameObject.AddComponent<Portrait>();
        portrait.face = MenuFactory.Icon(rect, null, Color.white, size * 0.035f);
        portrait.ring = MenuFactory.Icon(rect, "UI/Ring", Color.white, 0f);
        RectTransform chip = MenuFactory.FullScreen(rect, "Class");
        chip.anchorMin = chip.anchorMax = new Vector2(0.86f, 0.14f);
        chip.sizeDelta = Vector2.one * (size * CHIP);
        MenuFactory.Icon(chip, "UI/Disc", CHIP_COLOR, 0f);
        portrait.sign = MenuFactory.Icon(chip, null, Color.white, size * CHIP * 0.17f);
        portrait.chip = chip.gameObject;
        return portrait;
    }

    public static Color TierColor(int tier)
    {
        switch (tier)
        {
            case 1: return new Color32(160, 174, 192, 255);
            case 2: return new Color32(72, 152, 255, 255);
            default: return new Color32(250, 204, 21, 255);
        }
    }

    /// <summary>Whoever cannot fight now, or never again, is shown darker.</summary>
    public void Show(Survivor specialist, bool isGone = false)
    {
        SurvivorArchetype archetype = SanctuaryManager.Instance.GetArchetype(specialist.archetypeName);
        gameObject.SetActive(archetype != null);
        if (archetype == null) return;
        int tier = TestLooks.Tier(specialist.tier);
        bool isAway = isGone || specialist.status != SurvivorStatus.Ready;
        face.sprite = Resources.Load<Sprite>($"{FOLDER}{archetype.specialistClass}{tier}_{(SpecialistRules.IsFemale(specialist) ? "F" : "M")}");
        face.color = isAway ? AWAY_COLOR : Color.white;
        sign.sprite = Resources.Load<Sprite>("UI/Class_" + archetype.specialistClass);
        Color color = TierColor(tier);
        ring.color = isAway ? Color.Lerp(color, AWAY_COLOR, 0.55f) : color;
        chip.SetActive(true);
    }

    public void Hide() => gameObject.SetActive(false);
}
