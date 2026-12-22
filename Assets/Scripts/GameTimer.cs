using UnityEngine;

/// <summary>
/// Counts down the current stage and tells the RunManager when it reaches zero.
/// In Endless it counts up instead, and opens the extraction windows.
/// </summary>
public class GameTimer : MonoBehaviour
{
    [Header("References")]
    public UIManager uiManager;

    private float elapsed;

    public int ElapsedSeconds => (int)elapsed;

    void Update()
    {
        RunManager run = RunManager.Instance;
        if (run == null || run.State != RunState.Running || run.IsBossFight) return;

        elapsed += Time.deltaTime;

        if (run.IsEndless)
        {
            uiManager.UpdateTimerDisplay(ElapsedSeconds, EndlessRules.ExtractionProgress(elapsed));
            uiManager.UpdateDistance(run.DistanceMeters);
            uiManager.ShowExtraction(EndlessRules.ExtractionTimeLeft(elapsed));
            return;
        }

        float timeLeft = Mathf.Max(0f, run.stage.duration - elapsed);
        uiManager.UpdateTimerDisplay(timeLeft, elapsed / run.stage.duration);
        if (timeLeft <= 0f) run.OnStageTimeUp();
    }
}
