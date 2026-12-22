// MenuButtonAnimator.cs (Final Version)
// This safe, self-contained script handles all button visual effects.

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;

[RequireComponent(typeof(Image), typeof(Button))]
public class MenuButtonAnimator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public enum ButtonType { Normal, StartRun, SurvivorCamp }

    [Header("--- Configuration ---")]
    public ButtonType type = ButtonType.Normal;

    [Header("--- Color Settings ---")]
    public Color normalColor = new Color32(15, 23, 42, 204);
    public Color hoverColor = new Color32(30, 41, 59, 230);
    public Color downColor = new Color32(248, 113, 113, 255);

    [Header("--- Border Color Settings ---")]
    public Color normalBorderColor = new Color32(51, 65, 85, 230);
    public Color startRunHoverBorder = new Color32(248, 113, 113, 255);
    public Color campHoverBorder = new Color32(103, 232, 249, 255);

    private static readonly Color ACCENT_COLOR = new Color32(251, 191, 36, 255);
    private static readonly Color ACCENT_HOVER_COLOR = new Color32(252, 211, 77, 255);
    private static readonly Color ACCENT_BORDER_COLOR = new Color32(120, 53, 15, 255);
    private const float PRESSED_SCALE = 0.96f;

    private bool isAccent;
    private Image buttonImage;
    private Button button;
    private Outline border;
    private TextMeshProUGUI mainText;
    private GameObject glitchTextObject;
    private Coroutine glitchCoroutine;
    private bool isPointerOver = false;

    void Awake()
    {
        buttonImage = GetComponent<Image>();
        button = GetComponent<Button>();
        button.onClick.AddListener(() => AudioManager.Play(SoundId.UIClick));
        mainText = GetComponentInChildren<TextMeshProUGUI>();

        border = GetComponent<Outline>();
        if (border == null) { border = gameObject.AddComponent<Outline>(); }
        border.effectDistance = new Vector2(2, -2);

        ResetLook();

        if (type == ButtonType.StartRun)
        {
            CreateGlitchText();
        }
    }

    /// <summary>The bright look, for the one thing on a screen the player most likely wants.</summary>
    public void SetAccent(bool isOn)
    {
        if (isAccent == isOn) return;
        isAccent = isOn;
        // Panels are filled in before their buttons wake up. Awake applies the look then.
        if (buttonImage != null && !isPointerOver) ResetLook();
    }

    private void CreateGlitchText()
    {
        glitchTextObject = new GameObject("GlitchText");
        glitchTextObject.transform.SetParent(transform, false);

        RectTransform glitchRT = glitchTextObject.AddComponent<RectTransform>();
        glitchRT.anchorMin = Vector2.zero;
        glitchRT.anchorMax = Vector2.one;
        glitchRT.sizeDelta = Vector2.zero;
        glitchTextObject.AddComponent<Mask>().showMaskGraphic = false;
        Image maskImage = glitchTextObject.AddComponent<Image>();
        maskImage.raycastTarget = false;
        maskImage.color = new Color(0, 0, 0, 0);

        GameObject textChild = new GameObject("GlitchTextChild");
        textChild.transform.SetParent(glitchRT, false);

        TextMeshProUGUI glitchText = textChild.AddComponent<TextMeshProUGUI>();
        glitchText.font = mainText.font;
        glitchText.fontSize = mainText.fontSize;
        glitchText.alignment = mainText.alignment;
        glitchText.text = mainText.text;
        glitchText.color = new Color32(103, 232, 249, 255);
        glitchText.raycastTarget = false;

        RectTransform textRT = textChild.GetComponent<RectTransform>();
        textRT.anchorMin = Vector2.zero;
        textRT.anchorMax = Vector2.one;
        textRT.sizeDelta = new Vector2(4, 4);

        glitchTextObject.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!button.interactable) return;
        isPointerOver = true;
        buttonImage.color = isAccent ? ACCENT_HOVER_COLOR : hoverColor;
        transform.localScale = new Vector3(1.02f, 1.02f, 1.02f);

        switch (type)
        {
            case ButtonType.StartRun:
                border.effectColor = isAccent ? ACCENT_BORDER_COLOR : startRunHoverBorder;
                if (glitchCoroutine == null)
                {
                    glitchCoroutine = StartCoroutine(GlitchEffect());
                }
                break;
            case ButtonType.SurvivorCamp:
                border.effectColor = campHoverBorder;
                break;
            default:
                border.effectColor = isAccent ? ACCENT_BORDER_COLOR : startRunHoverBorder;
                break;
        }
    }

    public void OnPointerExit(PointerEventData eventData) => ResetLook();

    private void ResetLook()
    {
        isPointerOver = false;
        buttonImage.color = isAccent ? ACCENT_COLOR : normalColor;
        border.effectColor = isAccent ? ACCENT_BORDER_COLOR : normalBorderColor;
        transform.localScale = Vector3.one;

        if (glitchCoroutine != null)
        {
            StopCoroutine(glitchCoroutine);
            glitchCoroutine = null;
            if (glitchTextObject != null) glitchTextObject.SetActive(false);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!button.interactable) return;
        buttonImage.color = isAccent ? Color.white : downColor;
        transform.localScale = new Vector3(PRESSED_SCALE, PRESSED_SCALE, 1f);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (isPointerOver)
        {
            OnPointerEnter(eventData);
        }
        else
        {
            OnPointerExit(eventData);
        }
    }

    private IEnumerator GlitchEffect()
    {
        if (glitchTextObject == null) yield break;

        glitchTextObject.SetActive(true);
        RectTransform rt = glitchTextObject.GetComponent<RectTransform>();

        while (rt != null)
        {
            float yPos = Random.Range(-rt.rect.height, 0);
            rt.anchoredPosition = new Vector2(0, yPos);
            yield return new WaitForSeconds(Random.Range(0.05f, 0.1f));
        }
    }

    // A button that hides its own view never gets a pointer exit.
    void OnDisable() => ResetLook();
}
