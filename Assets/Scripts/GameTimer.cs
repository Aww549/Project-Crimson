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

        float timeLeft = RunRules.TimeLeft(run.stage.duration, elapsed, run.IsRoadClear);
        elapsed = run.stage.duration - timeLeft; // Keeps the cut, so the clock never jumps back up.
        uiManager.UpdateTimerDisplay(timeLeft, elapsed / run.stage.duration);
        if (timeLeft <= 0f) run.OnStageTimeUp();
    }
}
