using UnityEngine;

/// <summary>Shrinks a full-screen RectTransform to the part of the screen clear of notches and corners.</summary>
[RequireComponent(typeof(RectTransform))]
public class SafeAreaFitter : MonoBehaviour
{
    private RectTransform rect;
    private Rect applied;

    void Awake()
    {
        rect = (RectTransform)transform;
    }

    void Update()
    {
        Rect safeArea = Screen.safeArea;
        if (safeArea == applied || Screen.width <= 0 || Screen.height <= 0) return;

        applied = safeArea;
        rect.anchorMin = new Vector2(safeArea.xMin / Screen.width, safeArea.yMin / Screen.height);
        rect.anchorMax = new Vector2(safeArea.xMax / Screen.width, safeArea.yMax / Screen.height);
    }
}
