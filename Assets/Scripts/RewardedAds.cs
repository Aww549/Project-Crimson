using System;
using UnityEngine;

/// <summary>
/// The one way to offer a rewarded ad. Shows one at a time, and passes each reward on once.
/// With no service, nothing is ever ready and every ad button stays hidden.
/// </summary>
public static class RewardedAds
{
    private static IRewardedAdService service;

    /// <summary>True from the tap until the ad has closed.</summary>
    public static bool IsBusy { get; private set; }

    /// <summary>False in builds without ads. True does not mean that an ad is ready.</summary>
    public static bool IsEnabled => service != null;

    /// <summary>Raised when an ad becomes ready or stops being ready, opens or closes.</summary>
    public static event Action Changed;

    // Statics outlive Play Mode when the Editor skips its domain reload.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset()
    {
        service = null;
        IsBusy = false;
        Changed = null;
    }

    /// <summary>Pass null to turn ads off.</summary>
    public static void SetService(IRewardedAdService newService)
    {
        if (service != null) service.ReadyChanged -= RaiseChanged;
        service = newService;
        if (service != null) service.ReadyChanged += RaiseChanged;
        RaiseChanged();
    }

    public static bool IsReady(AdPlacement placement) => service != null && service.IsReady(placement);

    /// <summary>
    /// onRewarded can run after the ad has closed, and even after the scene that asked for it is gone.
    /// Grant through GameDataManager, and check that a screen still exists before refreshing it.
    /// </summary>
    public static void Show(AdPlacement placement, Action onRewarded)
    {
        if (IsBusy || !IsReady(placement)) return;

        IsBusy = true;
        RaiseChanged();

        bool isRewarded = false;
        bool isClosed = false;
        service.Show(placement,
            () =>
            {
                if (isRewarded) return;
                isRewarded = true;
                onRewarded();
            },
            () =>
            {
                if (isClosed) return;
                isClosed = true;
                IsBusy = false;
                RaiseChanged();
            });
    }

    private static void RaiseChanged() => Changed?.Invoke();
}
