using UnityEngine;

public enum GateType { AddSurvivors, AddDamage }

public class Gate : MonoBehaviour
{
    [Header("Gate Settings")]
    public GateType type;
    public int value;
    public int shotsToActivate = 3;

    private int currentShots;

    // Runs on every spawn, because gates are pooled.
    void OnEnable()
    {
        currentShots = 0;
    }

    public void TakeShot()
    {
        // Several bullets can land in the same physics step. Only one may break the gate.
        if (currentShots >= shotsToActivate) return;

        currentShots++;
        if (currentShots == shotsToActivate) Break();
    }

    private void Break()
    {
        if (type == GateType.AddSurvivors) PlayerManager.Instance.AddSurvivors(value);
        else PlayerManager.Instance.AddDamage(value);

        PoolManager.Release(gameObject);
    }
}
