using System;

public enum AdPlacement { DoubleScrap, EmergencyMedevac, SecondWind }

/// <summary>
/// A source of rewarded ads. The game only talks to it through RewardedAds, so a real SDK can replace
/// the mock without touching UI or economy code. Every callback must arrive on the main thread.
/// </summary>
public interface IRewardedAdService
{
    /// <summary>Raised whenever IsReady may have changed, because ads load in the background.</summary>
    event Action ReadyChanged;

    bool IsReady(AdPlacement placement);

    /// <summary>
    /// Shows an ad. onRewarded: at most once, and only when the reward was earned. It may come after onClosed.
    /// onClosed: exactly once, also when the ad fails to show.
    /// </summary>
    void Show(AdPlacement placement, Action onRewarded, Action onClosed);
}
