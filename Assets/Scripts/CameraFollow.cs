using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    private const float PORTRAIT_ASPECT = 9f / 16f;
    private const float KICK_DURATION = 0.35f;
    private const float KICK_SWINGS = 1.5f;
    // How far it stays behind its place along the road. Fixed, so a change of frame rate never slides the squad on the screen.
    private const float TRAIL = 1.08f;
    private const float SMOOTHED_AT = 60f; // The frame rate followSmoothSpeed is meant for.
    // Behind the squad, where a narrow screen still shows all of it and the other lane.
    private const float CHASE_ASIDE = 0.45f, CHASE_HEIGHT = 6.2f, CHASE_BEHIND = 14.5f, CHASE_PITCH = 13f;

    [Header("Target")]
    public Transform cameraTarget;
    public PlayerManager playerManager;

    [Header("Camera Settings")]
    [Tooltip("The share of the way it settles into a new offset, per frame at 60 frames per second.")]
    public float followSmoothSpeed = 0.125f;
    public float zoomSmoothSpeed = 2.0f;
    [Tooltip("Vertical field of view at 9:16.")]
    public float portraitFieldOfView = 60f;

    [Tooltip("Downward tilt in degrees. The offsets below decide how high the player sits in frame.")]
    public float pitch = 32f;

    [Header("Dynamic Offset (from the road under the player)")]
    public Vector3 minOffset = new Vector3(0, 15, -11.2f);
    public Vector3 maxOffset = new Vector3(0, 18, -14.3f);
    public int survivorCountForMaxOffset = 20;

    private Camera cam;
    private float currentZoomT = 0f;
    // From the target, and without the kick, so shaking never pulls the follow off course.
    private Vector3 followOffset;
    private Vector3 kick;
    private float kickTime = float.NegativeInfinity;
    private Vector3 wide;
    private float wideStart, wideSeconds; // The start of its way back.
    private float chaseSeconds, chaseTime;
    private Vector3 chaseFrom, chaseTo;
    private Quaternion chaseTurn;

    void Awake()
    {
        cam = GetComponent<Camera>();
        followOffset = transform.position - cameraTarget.position;
    }

    /// <summary>Knocks the camera this far, then swings it back. A weaker kick never cuts a stronger one short.</summary>
    public void Kick(Vector3 distance)
    {
        if (distance.magnitude < kick.magnitude * KickStrength()) return;
        kick = distance;
        kickTime = Time.unscaledTime;
    }

    /// <summary>Holds this far from its place, then settles into it. Never moves the follow itself.</summary>
    public void OpenWide(Vector3 offset, float hold, float seconds)
    {
        wide = offset;
        wideStart = Time.time + hold;
        wideSeconds = seconds;
    }

    /// <summary>Glides down behind the squad and closer to it, for the end of a won run. From then on ChasePoint leads.</summary>
    public void Chase(float laneX, float seconds)
    {
        chaseSeconds = seconds;
        chaseTime = 0f;
        ChasePoint = cameraTarget.position.z;
        chaseFrom = transform.position - Vector3.forward * ChasePoint;
        chaseTo = new Vector3(laneX * CHASE_ASIDE, CHASE_HEIGHT, -CHASE_BEHIND);
        chaseTurn = transform.rotation;
    }

    /// <summary>What the camera follows up the road while it chases.</summary>
    public float ChasePoint { get; set; }

    private void MoveBehind()
    {
        chaseTime += Time.deltaTime;
        float progress = Mathf.SmoothStep(0f, 1f, chaseTime / chaseSeconds);
        transform.SetPositionAndRotation(Vector3.Lerp(chaseFrom, chaseTo, progress) + Vector3.forward * ChasePoint + KickOffset(), Quaternion.Slerp(chaseTurn, Quaternion.Euler(CHASE_PITCH, 0f, 0f), progress));
    }

    private Vector3 WideOffset()
    {
        if (wideSeconds <= 0f) return Vector3.zero;
        float progress = (Time.time - wideStart) / wideSeconds;
        if (progress >= 1f) wideSeconds = 0f;
        return wide * (1f - Mathf.SmoothStep(0f, 1f, progress));
    }

    // This is now called manually by the CameraManager.
    public void ManualUpdate()
    {
        FitLanesToScreen();

        if (cameraTarget == null || playerManager == null)
        {
            return;
        }

        if (chaseSeconds > 0f)
        {
            MoveBehind();
            return;
        }

        float targetZoomT = (float)playerManager.playerVisuals.Soldiers / survivorCountForMaxOffset; // Those who are seen, not all the firepower.
        targetZoomT = Mathf.Clamp01(targetZoomT);

        currentZoomT = Mathf.Lerp(currentZoomT, targetZoomT, Time.deltaTime * zoomSmoothSpeed);

        Vector3 desiredOffset = Vector3.Lerp(minOffset, maxOffset, currentZoomT);
        desiredOffset.z -= TRAIL;

        followOffset = Vector3.Lerp(followOffset, desiredOffset, 1f - Mathf.Pow(1f - followSmoothSpeed, Time.deltaTime * SMOOTHED_AT));
        transform.position = cameraTarget.position + followOffset + KickOffset() + WideOffset();

        transform.rotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    // 1 at the hit, falling to 0. Real time, so it still settles once the run-end screen stops the clock.
    private float KickStrength()
    {
        float left = 1f - Mathf.Clamp01((Time.unscaledTime - kickTime) / KICK_DURATION);
        return left * left;
    }

    private Vector3 KickOffset()
    {
        float strength = KickStrength();
        if (strength <= 0f) return Vector3.zero;
        float progress = (Time.unscaledTime - kickTime) / KICK_DURATION;
        return kick * (strength * Mathf.Cos(progress * KICK_SWINGS * 2f * Mathf.PI));
    }

    // On screens taller than 9:16, widen the vertical view so the road keeps the same width on screen.
    private void FitLanesToScreen()
    {
        if (cam.aspect >= PORTRAIT_ASPECT)
        {
            cam.fieldOfView = portraitFieldOfView;
            return;
        }

        float horizontal = Camera.VerticalToHorizontalFieldOfView(portraitFieldOfView, PORTRAIT_ASPECT);
        cam.fieldOfView = Camera.HorizontalToVerticalFieldOfView(horizontal, cam.aspect);
    }
}
