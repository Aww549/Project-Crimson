using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Fades in from black after every scene load. It only ever starts once the scene is there, so it cannot delay a load,
/// and it never catches taps. SceneTransitionManager adds it, except in a swarm build.
/// </summary>
public class ScreenFade : MonoBehaviour
{
    private const float SECONDS = 0.3f;
    private const float MAX_STEP = 1f / 30f;
    private const int SORTING_ORDER = 1000;
    private static readonly Color COLOR = new Color32(6, 8, 15, 255);

    private Canvas canvas;
    private Image cover;
    private float alpha;

    void Awake()
    {
        canvas = new GameObject("ScreenFade").AddComponent<Canvas>();
        canvas.transform.SetParent(transform, false);
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = SORTING_ORDER;
        cover = MenuFactory.FullScreen(canvas.transform, "Cover").gameObject.AddComponent<Image>();
        cover.color = COLOR;
        cover.raycastTarget = false;

        SceneManager.sceneLoaded += OnSceneLoaded;
        Play(); // The scene it is created in has already loaded.
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // The Sanctuary overlay is additive and brings its own transition.
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Single) Play();
    }

    private void Play()
    {
        alpha = 1f;
        canvas.enabled = true;
        cover.canvasRenderer.SetAlpha(1f);
    }

    void Update()
    {
        if (alpha <= 0f) return;
        alpha -= Mathf.Min(Time.unscaledDeltaTime, MAX_STEP) / SECONDS;
        if (alpha <= 0f) canvas.enabled = false;
        else cover.canvasRenderer.SetAlpha(alpha * alpha * (3f - 2f * alpha));
    }
}