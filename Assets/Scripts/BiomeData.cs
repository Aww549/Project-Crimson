using UnityEngine;

/// <summary>How one stretch of the campaign looks: road, fog and light only, until Phase 5.</summary>
[CreateAssetMenu(fileName = "Biome_New", menuName = "The Last Mile/Biome")]
public class BiomeData : ScriptableObject
{
    public string locationName = "New Location";
    [Min(1)] public int locationNumber = 1;

    [Header("Road")]
    public Material roadMaterial;
    public Material dashMaterial;

    [Header("Fog (also the background color)")]
    public Color fogColor = Color.gray;
    public float fogStart = 75f;
    [Tooltip("Must stay nearer than the Spawner's spawn distance, or spawns will pop into view.")]
    public float fogEnd = 125f;

    [Header("Light")]
    public Color lightColor = Color.white;
    public float lightIntensity = 2f;
    public Color ambientColor = Color.gray;
}