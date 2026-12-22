#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>What the pretend ad does. Saved as numbers in the Editor's preferences: append only.</summary>
public enum MockAdMode { Normal, AdsOff, NoFill, NoMedevacFill, ShowFails, RewardAfterClose, NoSecondWindFill }

/// <summary>
/// A pretend rewarded ad for testing. Never in a release build, and never in a headless run.
/// Lives outside every scene, so a late reward still arrives after a scene change.
/// </summary>
public class MockRewardedAdService : MonoBehaviour, IRewardedAdService
{
    public const string MODE_KEY = "TheLastMile.MockAdMode";

    private const int AD_SECONDS = 3;
    private const float LATE_REWARD_DELAY = 1.5f;

    private static MockRewardedAdService instance;

    private GameObject screen;
    private TextMeshProUGUI message;
    private TextMeshProUGUI closeText;
    private bool closeTapped;

    public event Action ReadyChanged;

    private static MockAdMode Mode
    {
        get
        {
#if UNITY_EDITOR
            return (MockAdMode)UnityEditor.EditorPrefs.GetInt(MODE_KEY, 0);
#else
            return MockAdMode.Normal;
#endif
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Install()
    {
        if (Application.isBatchMode) return;
        instance = new GameObject("MockRewardedAdService").AddComponent<MockRewardedAdService>();
        DontDestroyOnLoad(instance.gameObject);
        instance.BuildScreen();
        ApplyMode();
    }

    /// <summary>Call after changing the mode while the game runs.</summary>
    public static void ApplyMode()
    {
        if (instance == null) return;
        RewardedAds.SetService(Mode == MockAdMode.AdsOff ? null : instance);
        instance.ReadyChanged?.Invoke();
    }

    public bool IsReady(AdPlacement placement)
    {
        if (Mode == MockAdMode.NoMedevacFill) return placement != AdPlacement.EmergencyMedevac;
        if (Mode == MockAdMode.NoSecondWindFill) return placement != AdPlacement.SecondWind;
        return Mode != MockAdMode.NoFill;
    }

    public void Show(AdPlacement placement, Action onRewarded, Action onClosed)
    {
        StartCoroutine(Play(placement, onRewarded, onClosed));
    }

    // Real time throughout, because the run-end screen stops the game clock.
    private IEnumerator Play(AdPlacement placement, Action onRewarded, Action onClosed)
    {
        yield return null; // A real SDK never answers in the same frame.
        MockAdMode mode = Mode;
        if (mode == MockAdMode.ShowFails)
        {
            Debug.Log($"Mock ad for {placement} failed to show.");
            onClosed();
            yield break;
        }

        closeTapped = false;
        closeText.text = "CLOSE EARLY";
        screen.SetActive(true);

        float end = Time.realtimeSinceStartup + AD_SECONDS;
        while (!closeTapped && Time.realtimeSinceStartup < end)
        {
            message.text = $"TEST AD\n<size=50%>{placement}\nReward in {Mathf.CeilToInt(end - Time.realtimeSinceStartup)}</size>";
            yield return null;
        }

        bool isEarned = !closeTapped;
        if (isEarned)
        {
            message.text = "TEST AD\n<size=50%>Reward earned</size>";
            closeText.text = "CLOSE";
            if (mode != MockAdMode.RewardAfterClose) onRewarded();
            while (!closeTapped) yield return null;
        }

        screen.SetActive(false);
        onClosed();

        if (!isEarned || mode != MockAdMode.RewardAfterClose) yield break;
        yield return new WaitForSecondsRealtime(LATE_REWARD_DELAY);
        onRewarded();
    }

    private void BuildScreen()
    {
        screen = new GameObject("AdScreen", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        screen.transform.SetParent(transform, false);
        var canvas = screen.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000; // Above everything, so nothing underneath can be tapped.
        var scaler = screen.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.matchWidthOrHeight = 0.5f;

        MenuFactory.FullScreen(screen.transform, "Backdrop").gameObject.AddComponent<Image>().color = Color.black;
        message = AddText(screen.transform, new Vector2(0f, 150f), new Vector2(860f, 400f), 110f, Color.white);

        var closeImage = new GameObject("Close").AddComponent<Image>();
        closeImage.transform.SetParent(screen.transform, false);
        closeImage.rectTransform.anchoredPosition = new Vector2(0f, -350f);
        closeImage.rectTransform.sizeDelta = new Vector2(560f, 140f);
        closeImage.gameObject.AddComponent<Button>().onClick.AddListener(() => closeTapped = true);
        closeText = AddText(closeImage.transform, Vector2.zero, new Vector2(520f, 120f), 52f, Color.black);

        screen.SetActive(false);
    }

    private static TextMeshProUGUI AddText(Transform parent, Vector2 position, Vector2 size, float fontSize, Color color)
    {
        var text = new GameObject("Text").AddComponent<TextMeshProUGUI>();
        text.transform.SetParent(parent, false);
        text.rectTransform.anchoredPosition = position;
        text.rectTransform.sizeDelta = size;
        text.fontSize = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.color = color;
        text.raycastTarget = false;
        return text;
    }
}
#endif
