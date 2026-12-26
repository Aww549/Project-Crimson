using UnityEngine;
using UnityEngine.UI;

/// <summary>The look of the highway HUD: paper with an ink edge, and what is written on it. HudArt draws the pictures.</summary>
public static class HudPaper
{
    public const string PAPER = "UI/Hud/Paper", TAG = "UI/Hud/Tag", PAINT = "UI/Hud/Paint", CROSS = "UI/Hud/Cross";
    public static readonly Color INK = new Color32(44, 31, 23, 255), PENCIL = new Color32(178, 38, 26, 255), LIGHT = new Color32(250, 243, 224, 255), GOLD = new Color32(255, 200, 58, 255);
    /// <summary>How round its corners are, and how wide its edge.</summary>
    public const float ROUND = 13f, LINE = 5f;

    /// <summary>A sheet, or a tag with a hole in it.</summary>
    public static Image Sheet(RectTransform rect, string path = PAPER)
    {
        Image image = rect.TryGetComponent(out Image old) ? old : rect.gameObject.AddComponent<Image>();
        image.sprite = Resources.Load<Sprite>(path);
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = 2f; // Two pixels to a unit.
        image.color = Color.white;
        image.raycastTarget = false;
        return image;
    }

    /// <summary>Plain color with the same corners as a sheet, or rounder ones.</summary>
    public static Image Shape(RectTransform rect, Color color, float round = ROUND)
    {
        Image image = MenuFactory.Plate(rect, "UI/Rounded", color);
        image.pixelsPerUnitMultiplier = 32f / round;
        return image;
    }
}
