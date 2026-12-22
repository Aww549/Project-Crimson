using UnityEditor;

/// <summary>Chooses how the pretend rewarded ads behave. Works in and out of Play Mode, and never touches the save.</summary>
public static class AdDebugMenu
{
    private const string ROOT = "The Last Mile/Debug/Mock Ads/";
    private const string NORMAL = ROOT + "Normal";
    private const string OFF = ROOT + "Ads Off";
    private const string NO_FILL = ROOT + "No Fill";
    private const string NO_MEDEVAC_FILL = ROOT + "No Fill for Medevac Only";
    private const string SHOW_FAILS = ROOT + "Show Fails";
    private const string LATE_REWARD = ROOT + "Reward After Close";
    private const string NO_SECOND_WIND_FILL = ROOT + "No Fill for Second Wind";

    // In the order of MockAdMode.
    private static readonly string[] ITEMS = { NORMAL, OFF, NO_FILL, NO_MEDEVAC_FILL, SHOW_FAILS, LATE_REWARD, NO_SECOND_WIND_FILL };

    [MenuItem(NORMAL)] private static void Normal() => SetMode(MockAdMode.Normal);
    [MenuItem(OFF)] private static void Off() => SetMode(MockAdMode.AdsOff);
    [MenuItem(NO_FILL)] private static void NoFill() => SetMode(MockAdMode.NoFill);
    [MenuItem(NO_MEDEVAC_FILL)] private static void NoMedevacFill() => SetMode(MockAdMode.NoMedevacFill);
    [MenuItem(SHOW_FAILS)] private static void ShowFails() => SetMode(MockAdMode.ShowFails);
    [MenuItem(LATE_REWARD)] private static void LateReward() => SetMode(MockAdMode.RewardAfterClose);
    [MenuItem(NO_SECOND_WIND_FILL)] private static void NoSecondWindFill() => SetMode(MockAdMode.NoSecondWindFill);

    // Runs whenever the submenu opens, and keeps every check mark up to date.
    [MenuItem(NORMAL, true)]
    private static bool ShowChecks()
    {
        int current = EditorPrefs.GetInt(MockRewardedAdService.MODE_KEY, 0);
        for (int i = 0; i < ITEMS.Length; i++) Menu.SetChecked(ITEMS[i], current == i);
        return true;
    }

    private static void SetMode(MockAdMode mode)
    {
        EditorPrefs.SetInt(MockRewardedAdService.MODE_KEY, (int)mode);
        MockRewardedAdService.ApplyMode();
    }
}
