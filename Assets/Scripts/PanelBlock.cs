using UnityEngine;

/// <summary>One thing on a BuildingPanel. As wide as its place allows, and as high as it says.</summary>
public abstract class PanelBlock : MonoBehaviour
{
    public abstract float Height { get; }
}
