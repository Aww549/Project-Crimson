using System;
using UnityEngine;

/// <summary>
/// Somebody who walks through the camp or past it, from stop to stop, and is gone at the end. Its legs move in the shader. How
/// far it has walked goes there as a value of its renderer, so it stays one draw call and shares its material.
/// </summary>
public class CampWalker : MonoBehaviour
{
    [Serializable]
    public struct Stop
    {
        public Vector3 at;
        [Tooltip("Seconds to stay. 0 walks on.")]
        public float wait;
        [Tooltip("Where to look while waiting.")]
        public Vector3 facing;
        [Tooltip("Whether they use what they carry here.")]
        public bool isWorking;
    }

    private const float NEAR = 0.35f, CENTIMETER_STEPS = 256f, TOOL_SPEED = 1.1f, STRIDE_SPEED = 3f;

    [SerializeField] private MeshRenderer view;
    [SerializeField] private Stop[] route;
    [Tooltip("Meters and degrees per second.")]
    [SerializeField] private float speed = 1f, turning = 130f;

    private int next;
    private float waited, walked, stride, tool;

    public bool IsOut => gameObject.activeSelf;

    /// <summary>From the first stop on.</summary>
    public void Go()
    {
        transform.localPosition = route[0].at;
        transform.localRotation = Quaternion.LookRotation(route[1].at - route[0].at);
        (next, waited, walked, stride, tool) = (1, 0f, 0f, 0f, 0f);
        gameObject.SetActive(true);
    }

    void Update()
    {
        float step = Mathf.Min(Time.deltaTime, 0.05f);
        Stop goal = route[next];
        Vector3 way = goal.at - transform.localPosition;
        bool isThere = way.magnitude < NEAR, isWaiting = isThere && waited < goal.wait;
        if (isThere && !isWaiting)
        {
            waited = 0f;
            if (++next < route.Length) return;
            gameObject.SetActive(false);
            return;
        }

        Vector3 toward = isWaiting ? goal.facing - transform.localPosition : way;
        toward.y = 0f;
        Quaternion facing = Quaternion.LookRotation(toward);
        transform.localRotation = Quaternion.RotateTowards(transform.localRotation, facing, turning * step);
        if (isWaiting) waited += step;
        // Slower around corners, so it can never circle a stop it wants to reach.
        float share = isWaiting ? 0f : Mathf.Clamp01(Vector3.Dot(transform.localRotation * Vector3.forward, toward.normalized));
        stride = Mathf.MoveTowards(stride, isWaiting ? 0f : Mathf.Max(0.35f, share), STRIDE_SPEED * step);
        float gone = speed * share * share * step;
        walked += Mathf.Max(gone, isWaiting ? 0f : speed * 0.25f * step); // Small steps while turning on the spot.
        transform.localPosition += transform.localRotation * Vector3.forward * gone;
        bool isWorking = isWaiting && goal.isWorking && waited > 0.6f && waited < goal.wait - 1.2f;
        tool = Mathf.MoveTowards(tool, isWorking ? 1f : 0f, TOOL_SPEED * step);
        view.SetShaderUserValue(Pack(walked, stride, Mathf.SmoothStep(0f, 1f, tool)));
    }

    // As Stylized.hlsl reads it: 16 bits for the way, 8 for the stride, 8 for the tool.
    private static uint Pack(float walked, float stride, float tool) => (uint)(walked * CENTIMETER_STEPS) & 0xFFFF | (uint)(Mathf.Clamp01(stride) * 255f) << 16 | (uint)(Mathf.Clamp01(tool) * 255f) << 24;
}
