#if SWARM_SIM
using System;

/// <summary>
/// Ads that are always ready and always pay out at once. Only installed for --ads on.
/// SwarmPolicy.TakeAdRewards decides when they are used.
/// </summary>
public class SwarmAds : IRewardedAdService
{
    // Readiness never changes, so there is nothing to raise.
    public event Action ReadyChanged { add { } remove { } }

    public bool IsReady(AdPlacement placement) => true;

    public void Show(AdPlacement placement, Action onRewarded, Action onClosed)
    {
        onRewarded();
        onClosed();
    }
}
#endif
