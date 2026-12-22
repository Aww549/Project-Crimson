using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The prompt after the squad goes down on a boss stage: watch an ad to get back up, or give up.
/// Built the first time it opens, so runs that never need it pay nothing.
/// </summary>
public class SecondWindPanel : MonoBehaviour
{
    private static readonly Color BACKDROP_COLOR = new Color(0.04f, 0.05f, 0.1f, 0.88f);
    private const float ZOOM = 1.06f;
    private static readonly Vector2 BUTTON_SIZE = new Vector2(760f, 170f);

    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private TMP_FontAsset titleFont;

    private RunManager run;
    private GameObject content;
    private Button reviveButton;
    private Button giveUpButton;
    private bool isRewarded;

    public void Open(RunManager runManager)
    {
        run = runManager;
        isRewarded = false;
        if (content == null) Build();
        content.SetActive(true);
        RewardedAds.Changed += OnAdsChanged;
        Refresh();
    }

    public void Close()
    {
        RewardedAds.Changed -= OnAdsChanged;
        if (content != null) content.SetActive(false);
    }

    void OnDestroy()
    {
        RewardedAds.Changed -= OnAdsChanged;
    }

    private void Build()
    {
        var factory = new MenuFactory(buttonPrefab, titleFont);
        RectTransform root = MenuFactory.FullScreen(transform, "Content");
        content = root.gameObject;
        content.AddComponent<Image>().color = BACKDROP_COLOR; // Also catches taps meant for the HUD.

        factory.Title(root, "SQUAD DOWN", 380f);
        factory.Label(root, "Offer", new Vector2(0f, 190f), new Vector2(860f, 160f), 52f).text =
            $"One Second Wind per attempt.\nGet up with {SquadText.Percent(PlayerManager.REVIVE_HEALTH)} HP and a shield.";
        reviveButton = factory.Button(root, "SECOND WIND", new Vector2(0f, -60f), BUTTON_SIZE, WatchAd);
        giveUpButton = factory.Button(root, "GIVE UP", new Vector2(0f, -270f), BUTTON_SIZE, () => run.EndRun(false));
        PanelTransition.Add(content, Vector2.zero, ZOOM);
    }

    // A late reward still counts while the prompt is open. After Give Up the run has already been paid out.
    private void WatchAd()
    {
        RewardedAds.Show(AdPlacement.SecondWind, () =>
        {
            if (this == null || run.State != RunState.Downed) return;
            isRewarded = true;
            OnAdsChanged();
        });
    }

    // The reward usually comes while the ad still covers the screen, so the fight waits until that has closed.
    private void OnAdsChanged()
    {
        if (isRewarded && !RewardedAds.IsBusy) run.Revive();
        else Refresh();
    }

    // An ad that was closed early or failed to show leads back here, with both choices open again.
    private void Refresh()
    {
        bool isReady = RewardedAds.IsReady(AdPlacement.SecondWind);
        MenuFactory.SetMainButton(reviveButton, isReady ? "SECOND WIND (WATCH AD)" : "NO AD AVAILABLE", isReady && !RewardedAds.IsBusy);
        MenuFactory.SetButton(giveUpButton, "GIVE UP", !RewardedAds.IsBusy);
    }
}
