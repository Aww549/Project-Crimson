using UnityEngine;

/// <summary>What a boss does between its Add Phase and its Vulnerable Window. Each boss prefab has its own.</summary>
public abstract class BossAttack : MonoBehaviour
{
    /// <summary>Length of the Vulnerable Window that follows, as a fraction of the full one.</summary>
    public virtual float VulnerableScale => 1f;

    public abstract void Begin(BossController boss);

    /// <summary>Runs every frame after Begin. Returns true once the attack is over.</summary>
    public abstract bool Tick(BossController boss);

    /// <summary>Clears every warning and hazard at once, because the run is over.</summary>
    public abstract void Cancel();
}