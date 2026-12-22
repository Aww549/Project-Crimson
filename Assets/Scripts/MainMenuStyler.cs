// MainMenuStyler.cs (Updated)
// This script procedurally generates the main menu UI.
// MainMenu decides which of the views it builds is showing.

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainMenuStyler : MonoBehaviour
{
    [Header("--- Core References ---")]
    [Tooltip("The main canvas to build the UI under.")]
    public Canvas parentCanvas;
    [Tooltip("A prefab for the menu buttons. Must have MenuButtonAnimator attached.")]
    public GameObject buttonPrefab;
    [Tooltip("The font for the main title (e.g., Bebas Neue SDF).")]
    public TMP_FontAsset titleFont;

    [Tooltip("The stages offered in the Campaign view.")]
    [SerializeField] private CampaignData campaign;

    // Optional decorative sprites
    [Tooltip("(Optional) The background image for the menu.")]
    public Sprite backgroundSprite;
    [Tooltip("(Optional) The bloody handprint sprite.")]
    public Sprite handprintSprite;

    private MainMenu mainMenuLogic;

    void Start()
    {
        mainMenuLogic = GetComponent<MainMenu>();
        if (mainMenuLogic == null)
        {
            Debug.LogError("MainMenuStyler requires the MainMenu script on the same GameObject!");
            return;
        }

        CreateBackground();
        CreateViews();
        CreateDecorations();
    }

    void CreateViews()
    {
        var factory = new MenuFactory(buttonPrefab, titleFont);
        RectTransform safeArea = MenuFactory.FullScreen(parentCanvas.transform, "SafeArea");
        safeArea.gameObject.AddComponent<SafeAreaFitter>();

        RectTransform home = MenuFactory.FullScreen(safeArea, "HomeView");
        CreateTitle(home);
        SettingsPanel settings = SettingsPanel.Create(factory, safeArea);
        CreateButtons(home, factory, settings);

        // Built inactive, so each view first refreshes when it is shown.
        RectTransform campaignView = MenuFactory.FullScreen(safeArea, "CampaignView");
        campaignView.gameObject.SetActive(false);
        campaignView.gameObject.AddComponent<CampaignPanel>().Build(factory, mainMenuLogic, campaign);

        RectTransform endlessView = MenuFactory.FullScreen(safeArea, "EndlessView");
        endlessView.gameObject.SetActive(false);
        endlessView.gameObject.AddComponent<EndlessPanel>().Build(factory, mainMenuLogic);

        settings.transform.SetAsLastSibling(); // Over every view.
        mainMenuLogic.SetViews(home.gameObject, campaignView.gameObject, endlessView.gameObject);
    }
    void CreateBackground()
    {
        if (backgroundSprite == null) return;
        GameObject bgObject = new GameObject("BackgroundImage");
        bgObject.transform.SetParent(parentCanvas.transform, false);
        Image bgImage = bgObject.AddComponent<Image>();
        bgImage.sprite = backgroundSprite;
        bgImage.color = new Color(0.5f, 0.5f, 0.5f); // Darken for contrast

        RectTransform rt = bgObject.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.SetAsFirstSibling();
    }

    void CreateTitle(Transform parent)
    {
        GameObject titleContainer = new GameObject("TitleContainer");
        titleContainer.transform.SetParent(parent, false);

        VerticalLayoutGroup layout = titleContainer.AddComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;

        ContentSizeFitter fitter = titleContainer.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        RectTransform titleRT = titleContainer.GetComponent<RectTransform>();
        titleRT.anchorMin = new Vector2(0.5f, 0.75f);
        titleRT.anchorMax = new Vector2(0.5f, 0.75f);
        titleRT.pivot = new Vector2(0.5f, 0.5f);
        titleRT.anchoredPosition = Vector2.zero;
        titleRT.sizeDelta = new Vector2(900, 0); // Fits the 1080-wide canvas on tall phones too.

        GameObject titleObject = new GameObject("TitleText");
        titleObject.transform.SetParent(titleContainer.transform, false);
        TextMeshProUGUI titleText = titleObject.AddComponent<TextMeshProUGUI>();
        titleText.text = "THE LAST MILE";
        titleText.font = titleFont;
        titleText.fontSize = 170;
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.color = new Color32(226, 232, 240, 255);
        titleText.outlineColor = new Color32(220, 38, 38, 255);
        titleText.outlineWidth = 0.1f;
    }

    void CreateButtons(Transform parent, MenuFactory factory, SettingsPanel settings)
    {
        var size = new Vector2(640f, 150f);
        factory.Button(parent, "CAMPAIGN", new Vector2(0f, 110f), size, mainMenuLogic.ShowCampaign);
        factory.Button(parent, "ENDLESS", new Vector2(0f, -70f), size, mainMenuLogic.ShowEndless);
        factory.Button(parent, "SANCTUARY", new Vector2(0f, -250f), size, mainMenuLogic.GoToSanctuary);

        factory.Button(parent, "SETTINGS", new Vector2(0f, -430f), size, settings.Open);

        // Phones close apps themselves.
        if (Application.isMobilePlatform) return;
        var exit = (RectTransform)factory.Button(parent, "EXIT", Vector2.zero, new Vector2(180f, 80f), mainMenuLogic.ExitGame).transform;
        exit.anchorMin = exit.anchorMax = exit.pivot = Vector2.zero;
        exit.anchoredPosition = new Vector2(40f, 40f);
    }
    void CreateDecorations()
    {
        if (handprintSprite == null) return;
        GameObject handprintObject = new GameObject("BloodyHandprint");
        handprintObject.transform.SetParent(parentCanvas.transform, false);
        Image handprintImage = handprintObject.AddComponent<Image>();
        handprintImage.sprite = handprintSprite;
        handprintImage.color = new Color(1, 1, 1, 0.3f);
        handprintImage.raycastTarget = false;

        RectTransform rt = handprintObject.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(1, 0);
        rt.anchorMax = new Vector2(1, 0);
        rt.pivot = new Vector2(1, 0);
        rt.anchoredPosition = new Vector2(-50, 50);
        rt.sizeDelta = new Vector2(150, 150);
        rt.localRotation = Quaternion.Euler(0, 0, -15);
    }
}
