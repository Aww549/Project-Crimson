using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    private static readonly Color VICTORY_COLOR = new Color(0.35f, 0.9f, 0.4f);
    private static readonly Color DEFEAT_COLOR = new Color(0.95f, 0.3f, 0.25f);

    [Header("In-Game UI")]
    public TextMeshProUGUI survivorCountText;
    public TextMeshProUGUI scrapCountText;
    public TextMeshProUGUI timerText;

    [Header("Run End UI")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI runEndTitle;
    public Button returnButton;

    private int shownSeconds = -1;

    void Start()
    {
        Time.timeScale = 1f;
        if (returnButton != null) returnButton.onClick.AddListener(ReturnToSanctuary);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    public void ShowRunEnd(RunResult result)
    {
        runEndTitle.text = result.victory ? "STAGE CLEARED" : "SQUAD OVERRUN";
        runEndTitle.color = result.victory ? VICTORY_COLOR : DEFEAT_COLOR;
        gameOverPanel.SetActive(true);
    }

    private void ReturnToSanctuary()
    {
        Time.timeScale = 1f;
        SceneTransitionManager.Instance.LoadCampScene();
    }

    /// <summary>Shows the time as Minutes:Seconds.</summary>
    public void UpdateTimerDisplay(float time)
    {
        // Rebuilds the text once a second, not every frame.
        int seconds = Mathf.CeilToInt(time);
        if (timerText == null || seconds == shownSeconds) return;

        shownSeconds = seconds;
        timerText.SetText("{0:00}:{1:00}", seconds / 60, seconds % 60);
    }

    public void UpdateSquad(int squadSize, int health)
    {
        if (survivorCountText != null) survivorCountText.SetText("Squad {0}  HP {1}", squadSize, health);
    }

    public void UpdateScrapCount(int newCount)
    {
        if (scrapCountText != null) scrapCountText.SetText("Scrap: {0}", newCount);
    }
}
