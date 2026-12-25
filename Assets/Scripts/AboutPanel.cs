using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Who made the game, which version this is, and how to reach them. Opens over Settings.</summary>
public class AboutPanel : MonoBehaviour
{
    private const string STUDIO = "Hideside Interactive";
    private const string DEVELOPER = "Aws Kamoona";
    private const string WEBSITE = "https://hidesideinteractive.com";
    private const string WEBSITE_LABEL = "hidesideinteractive.com";
    private const string EMAIL = "hideside.interactive@gmail.com";

    private TextMeshProUGUI copyLabel;

    /// <summary>Builds it hidden. Create it last, so it is drawn over everything else.</summary>
    public static AboutPanel Create(MenuFactory factory, Transform parent)
    {
        RectTransform rect = MenuFactory.FullScreen(parent, "AboutPanel");
        rect.gameObject.SetActive(false);
        var panel = rect.gameObject.AddComponent<AboutPanel>();
        panel.Build(factory);
        PanelTransition.Add(rect.gameObject, new Vector2(0f, -50f));
        return panel;
    }

    public void Open() => gameObject.SetActive(true);

    private void Build(MenuFactory factory)
    {
        MenuFactory.Backdrop(transform);
        factory.Title(transform, "ABOUT", 620f);
        TextMeshProUGUI game = factory.Label(transform, "Game", new Vector2(0f, 510f), new Vector2(860f, 60f), 44f);
        game.text = "<color=#FBBF24>THE LAST MILE</color>";

        MenuFactory.Card(transform, new Vector2(0f, 300f), new Vector2(900f, 300f));
        AddFact(factory, "STUDIO", STUDIO, 390f);
        AddFact(factory, "DEVELOPER", DEVELOPER, 300f);
        AddFact(factory, "VERSION", Application.version, 210f);

        AddLink(factory, "WEBSITE", WEBSITE_LABEL, 20f);
        factory.Button(transform, "OPEN WEBSITE", new Vector2(0f, -30f), new Vector2(840f, 110f), () => Application.OpenURL(WEBSITE));

        // The address stays readable and can be copied, for phones without a mail app.
        AddLink(factory, "CONTACT", EMAIL, -230f);
        factory.Button(transform, "SEND EMAIL", new Vector2(-150f, -280f), new Vector2(540f, 110f), () => Application.OpenURL("mailto:" + EMAIL));
        copyLabel = factory.Button(transform, "COPY", new Vector2(280f, -280f), new Vector2(280f, 110f), CopyEmail).GetComponentInChildren<TextMeshProUGUI>(true);

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        AddTestButtons(factory);
#endif
        factory.Button(transform, "BACK", new Vector2(0f, -540f), new Vector2(640f, 130f), () => gameObject.SetActive(false)).gameObject.AddComponent<OnBackKey>();
    }

    private void AddFact(MenuFactory factory, string title, string value, float y)
    {
        TextMeshProUGUI label = factory.LeftLabel(transform, title, new Vector2(-265f, y), new Vector2(290f, 70f), 36f);
        label.text = title;
        label.color = MenuFactory.MUTED_COLOR;
        factory.LeftLabel(transform, title + " Value", new Vector2(150f, y), new Vector2(520f, 70f), 48f).text = value;
    }

    private void AddLink(MenuFactory factory, string title, string address, float cardTop)
    {
        MenuFactory.Card(transform, new Vector2(0f, cardTop - 10f), new Vector2(900f, 220f));
        factory.Label(transform, title, new Vector2(0f, cardTop + 58f), new Vector2(840f, 56f), 40f).text =
            $"<color=#94A3B8><size=80%>{title}</size></color>  {address}";
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    // For testing on a phone. Release builds do not have them.
    private void AddTestButtons(MenuFactory factory)
    {
#if !SWARM_SIM
        // Below BACK. Neither is saved.
        Button looks = null;
        string UnlockLabel() => CampaignRules.IsAllUnlockedForTest ? "ALL STAGES OPEN" : "UNLOCK STAGES";
        factory.Button(transform, UnlockLabel(), new Vector2(-215f, -690f), new Vector2(410f, 96f), () =>
        {
            CampaignRules.IsAllUnlockedForTest = !CampaignRules.IsAllUnlockedForTest;
            // The front of the menu shows what is locked, so it is built again.
            SceneTransitionManager.Instance.LastMenuView = MenuView.Home;
            SceneTransitionManager.Instance.LoadMainMenu();
        });
        looks = factory.Button(transform, TestLooks.Label, new Vector2(215f, -690f), new Vector2(410f, 96f), () =>
        {
            TestLooks.Next();
            MenuFactory.SetButton(looks, TestLooks.Label, true);
        });
#endif
        Button reset = null, newGame = null;
        reset = factory.Button(transform, "RESET TUTORIAL", new Vector2(-215f, -407f), new Vector2(410f, 96f), () =>
        {
            GameDataManager.Instance.ReplayTutorial();
            MenuFactory.SetButton(reset, "TUTORIAL RESET", true);
        });
        bool isArmed = false;
        newGame = factory.Button(transform, "NEW GAME", new Vector2(215f, -407f), new Vector2(410f, 96f), () =>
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