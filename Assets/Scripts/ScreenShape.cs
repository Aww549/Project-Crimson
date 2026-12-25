using UnityEngine;

/// <summary>
/// Phones are held upright. Tablets and PCs show the game on its side. Every screen asks here which of the two layouts to
/// use, and never which device it is on.
/// </summary>
public static class ScreenShape
{
    public static bool IsWide => Screen.width > Screen.height;
}
