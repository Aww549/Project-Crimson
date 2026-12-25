using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The face of one Specialist: a picture of their real head and gear, a frame in the color of their Tier, and a small sign of
/// their class. The frame of whoever is Scarred is broken, and blood runs into the picture. PortraitArt takes the pictures:
/// one sheet for each person, with a column for every Tier and a row for every class. The only place the Tier colors are
/// defined.
/// </summary>
public class Portrait : MonoBehaviour
{
    public const int CLASSES = 3;
    private const string FOLDER = "UI/Portraits/";
    private const float CHIP = 0.34f; // The class sign, as a share of the portrait.
    private static readonly Color CHIP_COLOR = new Color32(12, 17, 30, 255), AWAY_COLOR = new Color(0.42f, 0.44f, 0.5f);

    private RawImage face;
    private Image frame, sign;
    private GameObject blood;
    private Sprite whole, broken;

    public static Portrait Create(Transform parent, Vector2 anchor, Vector2 position, float size)
    {
        var rect = new GameObject("Portrait", typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(size, size);

        var portrait = rect.gameObject.AddComponent<Portrait>();
        portrait.face = MenuFactory.FullScreen(rect, "Face").gameObject.AddComponent<RawImage>();
        portrait.face.raycastTarget = false;
        portrait.blood = MenuFactory.Icon(rect, "UI/FrameBlood", Color.white, 0f).gameObject;
        portrait.frame = MenuFactory.Icon(rect, "UI/Frame", Color.white, 0f);
        portrait.whole = portrait.frame.sprite;
        portrait.broken = Resources.Load<Sprite>("UI/FrameBroken");

        RectTransform chip = MenuFactory.FullScreen(rect, "Class");
        chip.anchorMin = chip.anchorMax = new Vector2(0.9f, 0.1f);
        chip.sizeDelta = Vector2.one * (size * CHIP);
        Image plate = MenuFactory.Plate(chip, "UI/Rounded", CHIP_COLOR);
        plate.pixelsPerUnitMultiplier = 64f / (size * CHIP) * 1.7f;
        portrait.sign = MenuFactory.Icon(chip, null, Color.white, size * CHIP * 0.15f);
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
        face.texture = Resources.Load<Texture2D>(FOLDER + SpecialistLooks.Instance.Of(specialist).name);
        face.uvRect = new Rect((tier - 1f) / SpecialistRules.TOP_TIER, (float)archetype.specialistClass / CLASSES, 1f / SpecialistRules.TOP_TIER, 1f / CLASSES);
        face.color = isAway ? AWAY_COLOR : Color.white;
        sign.sprite = Resources.Load<Sprite>("UI/Class_" + archetype.specialistClass);
        Color color = TierColor(tier);
        frame.sprite = specialist.isScarred ? broken : whole;
        frame.color = isAway ? Color.Lerp(color, AWAY_COLOR, 0.55f) : color;
        blood.SetActive(specialist.isScarred);
    }

    public void Hide() => gameObject.SetActive(false);
}
