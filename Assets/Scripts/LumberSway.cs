using UnityEngine;

/// <summary>Rocks an enemy's visual from side to side, like something too heavy to walk straight. Its body and hitbox never move.</summary>
public class LumberSway : MonoBehaviour
{
    private const float STEPS_PER_SECOND = 0.75f;
    private const float ROLL = 5f;
    private const float PITCH = 3f;
    private const float TURN = 6f;

    [Tooltip("A child with no collider on it or below it. Only its rotation changes, so HitPunch can own the rest.")]
    [SerializeField] private Transform visual;

#if !SWARM_SIM
    void Update()
    {
        // Two of them side by side should not march in step.
        float phase = (Time.time + transform.position.x * 0.31f) * STEPS_PER_SECOND * 2f * Mathf.PI;
        float side = Mathf.Sin(phase);
        visual.localRotation = Quaternion.Euler(PITCH * Mathf.Cos(phase * 2f), TURN * side, ROLL * side);
    }
#endif
}