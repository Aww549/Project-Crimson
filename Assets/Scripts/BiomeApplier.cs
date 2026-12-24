using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Sets the highway's fog, background and light for this run. RoadManager handles the road.</summary>
public class BiomeApplier : MonoBehaviour
{
    private static readonly int RIM_COLOR = Shader.PropertyToID("_RimColor");

    [SerializeField] private Camera targetCamera;
    [SerializeField] private Light sun;

    void Start()
    {
        BiomeLook look = RunManager.Instance.Look;
        if (look == null) return;

        RenderSettings.fogColor = look.fogColor;
        RenderSettings.fogStartDistance = look.fogStart;
        RenderSettings.fogEndDistance = look.fogEnd;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = look.ambientColor;

        // The road fades into the background only if both are the same color.
        targetCamera.backgroundColor = look.fogColor;
        sun.color = look.lightColor;
        sun.intensity = look.lightIntensity;
        sun.transform.rotation = Quaternion.Euler(look.lightAngles);
        Shader.SetGlobalColor(RIM_COLOR, look.rimColor);
    }
}
