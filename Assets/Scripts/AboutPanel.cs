using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Who made the game, which version this is, and how to reach them. Opens over Settings.</summary>
public class AboutPanel : ShutterPage
{
    private const string STUDIO = "Hideside Interactive";
    private const string DEVELOPER = "Aws Kamoona";
    private const string WEBSITE = "https://hidesideinteractive.com";
    private const string WEBSITE_LABEL = "hidesideinteractive.com";
    private const string EMAIL = "hideside.interactive@gmail.com";

    private TextMeshProUGUI copyLabel;

    /// <summary>Builds it hidden. Create it last, so it is drawn over everything else.</summary>
    public static AboutPanel Create(MenuFactory factory, Transform parent) => Create<AboutPanel>(factory, parent, "ABOUT");

    protected override void Build()
    {
        RectTransform game = Row(0, "Game", 96f, false);
        TextMeshProUGUI name = Factory.Line(game, 74f, TextAlignmentOptions.Center);
        name.font = Factory.TitleFont;
        name.color = MenuFactory.GOLD_COLOR;
        name.text = "THE LAST MILE";
        AddFact("STUDIO", STUDIO);
        AddFact("DEVELOPER", DEVELOPER);
        AddFact("VERSION", Application.version);

        RectTransform website = AddLink("WEBSITE", WEBSITE_LABEL);
        Fill(website, "OPEN WEBSITE", 0f, 1f, () => Application.OpenURL(WEBSITE));
        // The address stays readable and can be copied, for phones without a mail app.
        RectTransform contact = AddLink("CONTACT", EMAIL);
        Fill(contact, "SEND EMAIL", 0f, 0.66f, () => Application.OpenURL("mailto:" + EMAIL));
        copyLabel = Fill(contact, "COPY", 0.66f, 1f, CopyEmail).GetComponentInChildren<TextMeshProUGUI>(true);

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        AddTestButtons();
#endif
    }

    private void AddFact(string title, string value)
    {
        RectTransform row = Row(0, title, 104f);
        Name(row, title, 0.4f, 40f).color = MenuFactory.MUTED_COLOR;
        RectTransform right = MenuFactory.FullScreen(row, "Value");
        MenuFactory.Fill(right, 0.36f, 1f);
        right.offsetMax = new Vector2(-34f, 0f);
        TextMeshProUGUI label = Factory.Line(right, 50f, TextAlignmentOptions.Right);
        label.font = Factory.TitleFont;
        label.text = value;
    }

    // The address above, and below it what can be done with it.
    private RectTransform AddLink(string title, string address)
    {
        RectTransform row = Row(1, title, 214f);
        RectTransform upper = MenuFactory.TopStrip(row, "Address", 10f, 84f), lower = MenuFactory.BottomStrip(row, "Ways", 120f);
        Name(upper, title, 0.32f, 40f).color = MenuFactory.MUTED_COLOR;
        RectTransform right = MenuFactory.FullScreen(upper, "Value");
        MenuFactory.Fill(right, 0.28f, 1f);
        right.offsetMax = new Vector2(-34f, 0f);
        Factory.Line(right, 38f, TextAlignmentOptions.Right).text = address;
        lower.offsetMin = new Vector2(16f, 14f);
        lower.offsetMax = new Vector2(-16f, lower.offsetMax.y);
        return lower;
    }

    private Button Fill(RectTransform row, string name, float left, float right, UnityEngine.Events.UnityAction onClick)
    {
        Button button = Factory.Button(row, name, Vector2.zero, Vector2.zero, onClick);
        var rect = (RectTransform)button.transform;
        MenuFactory.Fill(rect, left, right);
        rect.offsetMin = new Vector2(6f, 0f);
        rect.offsetMax = new Vector2(-6f, 0f);
        return button;
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    // For testing on a phone. Release builds do not have them.
    private void AddTestButtons()
    {
#if !SWARM_SIM
        // Neither is saved.
        RectTransform upper = Row(1, "Test", 100f, false);
        Button looks = null;
        string UnlockLabel() => CampaignRules.IsAllUnlockedForTest ? "ALL STAGES OPEN" : "UNLOCK STAGES";
        Fill(upper, UnlockLabel(), 0f, 0.5f, () =>
        {
            CampaignRules.IsAllUnlockedForTest = !CampaignRules.IsAllUnlockedForTest;
            // The front of the menu shows what is locked, so it is built again.
            SceneTransitionManager.Instance.LastMenuView = MenuView.Home;
            SceneTransitionManager.Instance.LoadMainMenu();
        });
        looks = Fill(upper, TestLooks.Label, 0.5f, 1f, () =>
        {
            TestLooks.Next();
            MenuFactory.SetButton(looks, TestLooks.Label, true);
        });
#endif
        RectTransform lower = Row(1, "Save", 100f, false);
        Button reset = null, newGame = null;
        reset = Fill(lower, "RESET TUTORIAL", 0f, 0.5f, () =>
        {
            GameDataManager.Instance.ReplayTutorial();
            MenuFactory.SetButton(reset, "TUTORIAL RESET", true);
        });
        bool isArmed = false;
        newGame = Fill(lower, "NEW GAME", 0.5f, 1f, () =>
        {
            if (!isArmed)
            {
                isArmed = true;
                MenuFactory.SetButton(newGame, "<color=#F87171>TAP AGAIN: NEW SAVE</color>", true);
                return;
            }
            GameDataManager.Instance.StartNewGame();
            SceneTransitionManager.Instance.LastMenuView = MenuView.Home;
            SceneTransitionManager.Instance.LoadMainMenu();
        });
    }
#endif

    private void CopyEmail()
    {
        GUIUtility.systemCopyBuffer = EMAIL;
        copyLabel.text = "COPIED";
    }

    void OnDisable()
    {
        if (copyLabel != null) copyLabel.text = "COPY";
    }
}