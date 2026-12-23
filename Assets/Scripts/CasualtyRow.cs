using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public enum CasualtyState { Lost, FinalChance, Downed, Saved }

/// <summary>One hurt Specialist on the results screen: who, how bad, and the ways to pay for a Medevac.</summary>
public class CasualtyRow : MonoBehaviour
{
    public const float HEIGHT = 112f;
    public const float BUTTON_WIDTH = 168f;
    public const float BUTTON_GAP = 12f;
    public const float MARGIN = 8f;
    private const float TEXT_LEFT = 36f;
    private const float DIVIDER = 2f;
    private static readonly Color DIVIDER_COLOR = new Color(1f, 1f, 1f, 0.12f);

    private Image stripe;
    private TextMeshProUGUI nameText;
    private TextMeshProUGUI statusText;
    private Button medevacButton;
    private Button adButton;

    public Survivor Specialist { get; private set; }

    /// <summary>The parent draws the card behind it, and its layout group sets the width.</summary>
    public static CasualtyRow Create(MenuFactory factory, Transform parent, Survivor specialist, UnityAction medevac, UnityAction watchAd)
    {
        var row = MenuFactory.FullScreen(parent, specialist.survivorName + " Casualty").gameObject.AddComponent<CasualtyRow>();
        row.Specialist = specialist;
        row.Build(factory, medevac, watchAd);
        return row;
    }

    private void Build(MenuFactory factory, UnityAction medevac, UnityAction watchAd)
    {
        gameObject.AddComponent<LayoutElement>().preferredHeight = HEIGHT;
        Image divider = MenuFactory.TopStrip(transform, "Divider", 0f, DIVIDER).gameObject.AddComponent<Image>();
        divider.color = DIVIDER_COLOR;
        divider.raycastTarget = false;
        stripe = MenuFactory.Card(transform, Vector2.zero, Vector2.zero);
        stripe.rectTransform.anchorMin = Vector2.zero;
        stripe.rectTransform.anchorMax = new Vector2(0f, 1f);
        stripe.rectTransform.offsetMin = new Vector2(10f, 16f);
        stripe.rectTransform.offsetMax = new Vector2(18f, -16f);
        stripe.pixelsPerUnitMultiplier = 8f;

        nameText = PlaceLeft(factory.LeftLabel(transform, "Name", Vector2.zero, Vector2.zero, 40f), 21f, 50f);
        nameText.text = $"<b>{Specialist.survivorName}</b>  <size=72%>T{Specialist.tier} {Specialist.archetypeName}</size>";
        statusText = PlaceLeft(factory.LeftLabel(transform, "Status", Vector2.zero, Vector2.zero, 28f), -24f, 36f);
        statusText.fontStyle = FontStyles.Bold;

        adButton = PlaceRight(factory.Button(transform, "Ad Medevac " + Specialist.survivorName, Vector2.zero, Vector2.zero, watchAd), 0);
        medevacButton = PlaceRight(factory.Button(transform, "Medevac " + Specialist.survivorName, Vector2.zero, Vector2.zero, medevac), 1);
    }

    public void Show(CasualtyState state, GameData data)
    {
        Color color = StateColor(state);
        stripe.color = statusText.color = color;
        statusText.text = state == CasualtyState.Lost ? "LOST FOREVER"
            : state == CasualtyState.FinalChance ? "FINAL CHANCE"
            : state == CasualtyState.Saved ? "SAVED, NOW SCARRED" : "DOWNED";

        bool canTreat = state == CasualtyState.FinalChance || state == CasualtyState.Downed;
        bool hasAd = canTreat && RewardedAds.IsReady(AdPlacement.EmergencyMedevac);
        medevacButton.gameObject.SetActive(canTreat);
        adButton.gameObject.SetActive(hasAd);
        PlaceRight(medevacButton, hasAd ? 1 : 0);
        if (!canTreat) return;

        bool canPay = RosterRules.CanMedevac(data, Specialist) && !RewardedAds.IsBusy;
        MenuFactory.SetMainButton(medevacButton, $"{RosterRules.MedevacCost(Specialist)}\n<size=70%>SCRAP</size>", canPay,
            state == CasualtyState.FinalChance ? ButtonLook.Main : ButtonLook.Normal); // Bright only for whoever cannot wait.
        MenuFactory.SetButton(adButton, "FREE\n<size=70%>WATCH AD</size>", !RewardedAds.IsBusy);
    }

    private static Color StateColor(CasualtyState state)
    {
        switch (state)
        {
            case CasualtyState.Saved: return new Color32(74, 222, 128, 255);
            case CasualtyState.Downed: return new Color32(251, 146, 60, 255);
            case CasualtyState.FinalChance: return new Color32(248, 113, 113, 255);
            default: return new Color32(161, 161, 170, 255);
        }
    }

    private static Button PlaceRight(Button button, int index)
    {
        var rect = (RectTransform)button.transform;
        rect.anchorMin = new Vector2(1f, 0f);
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(1f, 0.5f);
        rect.sizeDelta = new Vector2(BUTTON_WIDTH, -2f * MARGIN);
        rect.anchoredPosition = new Vector2(-MARGIN - index * (BUTTON_WIDTH + BUTTON_GAP), 0f);
        return button;
    }

    private static TextMeshProUGUI PlaceLeft(TextMeshProUGUI label, float y, float height)
    {
        label.textWrappingMode = TextWrappingModes.NoWrap;
        RectTransform rect = label.rectTransform;
        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(1f, 0.5f);
        rect.offsetMin = new Vector2(TEXT_LEFT, y - height * 0.5f);
        rect.offsetMax = new Vector2(-2f * (BUTTON_WIDTH + BUTTON_GAP) - MARGIN, y + height * 0.5f);
        return label;
    }
}
