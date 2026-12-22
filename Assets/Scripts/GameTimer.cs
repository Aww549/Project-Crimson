using UnityEngine;

/// <summary>
/// Counts down the current stage and tells the RunManager when it reaches zero.
/// With no stage (endless), it counts up and never ends the run.
/// </summary>
public class GameTimer : MonoBehaviour
{
    [Header("References")]
    public UIManager uiManager;

    private float elapsed;

    void Update()
    {
        RunManager run = RunManager.Instance;
        if (run == null || run.State != RunState.Running || run.IsBossFight) return;

        elapsed += Time.deltaTime;

        if (run.stage == null)
        {
            uiManager.UpdateTimerDisplay(elapsed, 0f);
            return;
        }

        float timeLeft = Mathf.Max(0f, run.stage.duration - elapsed);
        uiManager.UpdateTimerDisplay(timeLeft, elapsed / run.stage.duration);
        if (timeLeft <= 0f) run.OnStageTimeUp();
    }
}
