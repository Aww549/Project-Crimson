using UnityEngine;

/// <summary>
/// The squad's shield: a plain, curved pane of blue light a little ahead of the leader. PlayerManager shows and hides it, and
/// HitSpray throws its slivers when it breaks. CombatArt builds it. Its place and size are only here, and so is the rule for
/// what runs into it.
/// </summary>
public class ShieldWall : MonoBehaviour
{
    /// <summary>From the squad's center to the pane.</summary>
    public const float DISTANCE = 1.9f;
    /// <summary>From its middle to one side.</summary>
    public const float HALF_WIDTH = 0.55f * 6 * 0.5f;
    public const float HEIGHT = 1.42f;

    // From a zombie's center to its front.
    private const float ZOMBIE_REACH = 0.5f;

    private const float CURVE = 0.12f;
    private const float RISE_SECONDS = 0.22f;

    private float risen;

    /// <summary>
    /// True if a zombie this far from the squad's center has run into the shield. One that comes in from the side misses it, and
    /// reaches the squad instead.
    /// </summary>
    public static bool Stops(Vector3 fromSquad) =>
        fromSquad.z > 0f && fromSquad.z < DISTANCE + ZOMBIE_REACH && Mathf.Abs(fromSquad.x) < HALF_WIDTH;

    /// <summary>The sides reach back toward the squad.</summary>
    public static Vector3 Bend(Vector3 point) => new Vector3(point.x, point.y, -CURVE * point.x * point.x);

#if !SWARM_SIM
    void OnEnable()
    {
        risen = 0f;
        Rise();
    }

    void Update()
    {
        if (risen >= 1f) return;
        risen = Mathf.Min(1f, risen + Time.deltaTime / RISE_SECONDS);
        Rise();
    }

    // Fast at first, then it settles. The material fades it in with its height.
    private void Rise() => transform.localScale = new Vector3(1f, Mathf.Max(0.01f, 1f - (1f - risen) * (1f - risen)), 1f);
#endif
}
