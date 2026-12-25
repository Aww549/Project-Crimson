using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>A button that costs Scrap: the icon, the price and, if it is too much, how much is missing.</summary>
public class PriceButton : MonoBehaviour
{
    private const float DIGIT_WIDTH = 0.3f; // Half of a digit's width, as a share of its size.
    private const int LARGE = 54, SMALL = 46, NOTE = 30;

    private Image icon;

    public Button Button { get; private set; }

    public static PriceButton Create(MenuFactory factory, Transform parent, string name, UnityAction onClick)
    {
        Button button = factory.Button(parent, name, Vector2.zero, Vector2.zero, onClick);
        var price = button.gameObject.AddComponent<PriceButton>();
        price.Button = button;
        price.icon = MenuFactory.Icon(button.transform, "UI/Scrap", Color.white, 0f);
        price.icon.rectTransform.anchorMin = price.icon.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        return price;
    }

    /// <summary>The word stands over the price. Leave it out where the button's place already says what it does.</summary>
    public void Show(int cost, int scrap, string word = null)
    {
        bool isShort = cost > scrap, isLow = isShort && word == null, hasTwoLines = isShort || word != null;
        int size = hasTwoLines ? SMALL : LARGE;
        string price = $"<size={size}>{cost}</size>";
        string text = isLow ? $"{price}\n<size={NOTE}>NEED {cost - scrap} MORE</size>"
            : isShort ? $"<size={NOTE}>NEED {cost - scrap} MORE</size>\n{price}"
            : word != null ? $"<size={NOTE}>{word}</size>\n{price}"
            : price;
        MenuFactory.SetMainButton(Button, text, !isShort);

        icon.enabled = true;
        icon.color = isShort ? new Color(1f, 1f, 1f, 0.5f) : Color.white;
        icon.rectTransform.sizeDelta = Vector2.one * (hasTwoLines ? 44f : 62f);
        float digits = cost >= 1000 ? 4f : cost >= 100 ? 3f : cost >= 10 ? 2f : 1f;
        icon.rectTransform.anchoredPosition = new Vector2(-digits * DIGIT_WIDTH * size - (hasTwoLines ? 32f : 42f), !hasTwoLines ? 0f : isLow ? 18f : -17f);
    }

    /// <summary>Nothing to pay here, and why.</summary>
    public void Refuse(string reason)
    {
        MenuFactory.SetMainButton(Button, reason, false);
        icon.enabled = false;
    }
}
