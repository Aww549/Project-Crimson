using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>A button that costs Scrap: the icon, the price and, if it is too much, how much is missing.</summary>
public class PriceButton : MonoBehaviour
{
    private const float DIGIT_WIDTH = 0.3f; // Half of a digit's width, as a share of its size.
    private const int LARGE = 54, SMALL = 46, NOTE = 30;
    private const float PAD = 8f;

    private Image icon;
    private float scale;

    public Button Button { get; private set; }

    public static PriceButton Create(MenuFactory factory, Transform parent, string name, UnityAction onClick, float scale = 1f)
    {
        Button button = factory.Button(parent, name, Vector2.zero, Vector2.zero, onClick);
        var price = button.gameObject.AddComponent<PriceButton>();
        price.Button = button;
        price.scale = scale;
        price.icon = MenuFactory.Icon(button.transform, "UI/Scrap", Color.white, 0f);
        price.icon.rectTransform.anchorMin = price.icon.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        return price;
    }

    /// <summary>The word stands over the price. Leave it out where the button's place already says what it does.</summary>
    public void Show(int cost, int scrap, string word = null, ButtonLook look = ButtonLook.Main)
    {
        bool isShort = cost > scrap, isLow = isShort && word == null, hasTwoLines = isShort || word != null;
        int size = Mathf.RoundToInt((hasTwoLines ? SMALL : LARGE) * scale), note = Mathf.RoundToInt(NOTE * scale);
        string price = $"<size={size}>{cost}</size>";
        string text = isLow ? $"{price}\n<size={note}>NEED {cost - scrap} MORE</size>"
            : isShort ? $"<size={note}>NEED {cost - scrap} MORE</size>\n{price}"
            : word != null ? $"<size={note}>{word}</size>\n{price}"
            : price;
        MenuFactory.SetMainButton(Button, text, !isShort, look);

        icon.enabled = true;
        icon.color = isShort ? new Color(1f, 1f, 1f, 0.5f) : Color.white;
        float wide = (hasTwoLines ? 44f : 62f) * scale, gap = 10f * scale;
        icon.rectTransform.sizeDelta = Vector2.one * wide;
        // On a line of its own, the price moves aside, so both together stand in the middle.
        Button.GetComponentInChildren<TextMeshProUGUI>(true).margin = new Vector4(hasTwoLines ? PAD : PAD + wide + gap, 0f, PAD, 0f);
        float digits = cost >= 1000 ? 4f : cost >= 100 ? 3f : cost >= 10 ? 2f : 1f;
        icon.rectTransform.anchoredPosition = new Vector2(-digits * DIGIT_WIDTH * size - (hasTwoLines ? 32f * scale : gap * 0.5f), (!hasTwoLines ? 0f : isLow ? 18f : -17f) * scale);
    }

    /// <summary>Nothing to pay here, and why.</summary>
    public void Refuse(string reason)
    {
        MenuFactory.SetMainButton(Button, reason, false);
        icon.enabled = false;
        Button.GetComponentInChildren<TextMeshProUGUI>(true).margin = new Vector4(PAD, 0f, PAD, 0f);
    }
}
