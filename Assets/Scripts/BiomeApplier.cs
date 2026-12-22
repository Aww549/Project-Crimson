using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Sets the highway's fog, background and light for this run. RoadManager handles the road.</summary>
public class BiomeApplier : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private Light sun;

    void Start()
    {
        BiomeData biome = RunManager.Instance.Biome;
        if (biome == null) return;

        RenderSettings.fogColor = biome.fogColor;
        RenderSettings.fogStartDistance = biome.fogStart;
        RenderSettings.fogEndDistance = biome.fogEnd;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = biome.ambientColor;

        // The road fades into the background only if both are the same color.
        targetCamera.backgroundColor = biome.fogColor;
        sun.color = biome.lightColor;
        sun.intensity = biome.lightIntensity;
    }
}