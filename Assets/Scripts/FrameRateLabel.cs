using UnityEngine;

/// <summary>
/// Frame rate, slowest frame and graphics level in a corner of the screen, for comparing presets on a phone. Only in
/// development builds: it never exists in the Editor, in a swarm build or in a release.
/// </summary>
public class FrameRateLabel : MonoBehaviour
{
#if DEVELOPMENT_BUILD && !UNITY_EDITOR && !SWARM_SIM
    private const float REFRESH = 0.5f;

    private GUIStyle style;
    private string text = "";
    private float elapsed;
    private float slowest;
    private int frames;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create() => DontDestroyOnLoad(new GameObject(nameof(FrameRateLabel), typeof(FrameRateLabel)));

    // Not in a field initializer: Unity forbids changing a style there, and the label would then fail on every frame.
    void Awake()
    {
        useGUILayout = false;
        style = new GUIStyle { alignment = TextAnchor.LowerLeft };
    }

    void Update()
    {
        // Unscaled, because the game stops time on its panels.
        elapsed += Time.unscaledDeltaTime;
        slowest = Mathf.Max(slowest, Time.unscaledDeltaTime);
        frames++;
        if (elapsed < REFRESH) return;

        text = $"{frames / elapsed:0} FPS   slowest {slowest * 1000f:0} ms   {QualitySettings.names[QualitySettings.GetQualityLevel()]}";
        elapsed = slowest = 0f;
        frames = 0;
    }

    void OnGUI()
    {
        Rect safe = Screen.safeArea;
        style.fontSize = Screen.height / 60;
        style.normal.textColor = Color.white;
        GUI.Label(new Rect(safe.x + 12f, Screen.height - safe.y - 60f, safe.width, 48f), text, style);
    }
#endif
}
