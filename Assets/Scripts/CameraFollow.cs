using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    private const float PORTRAIT_ASPECT = 9f / 16f;
    private const float KICK_DURATION = 0.35f;
    private const float KICK_SWINGS = 1.5f;

    [Header("Target")]
    public Transform cameraTarget;
    public PlayerManager playerManager;

    [Header("Camera Settings")]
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
    // Without the kick, so shaking never pulls the follow off course.
    private Vector3 followPosition;
    private Vector3 kick;
    private float kickTime = float.NegativeInfinity;
    private Vector3 wide;
    private float wideStart, wideSeconds; // The start of its way back.
    private float staySeconds, stayTime;
    private Vector3 stayAt, lastTarget;

    void Awake()
    {
        cam = GetComponent<Camera>();
        followPosition = transform.position;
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

    /// <summary>Slows down to a stand, and lets the squad go on without it.</summary>
    public void Stay(float seconds)
    {
        staySeconds = seconds;
        stayTime = 0f;
        stayAt = lastTarget = cameraTarget.position;
    }

    // Where the camera follows to: the squad, or less and less of its way.
    private Vector3 Target()
    {
        if (staySeconds <= 0f) return cameraTarget.position;
        stayTime += Time.deltaTime;
        stayAt += (cameraTarget.position - lastTarget) * (1f - Mathf.SmoothStep(0f, 1f, stayTime / staySeconds));
        lastTarget = cameraTarget.position;
        return stayAt;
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

        float targetZoomT = (float)playerManager.survivorCount / survivorCountForMaxOffset;
        targetZoomT = Mathf.Clamp01(targetZoomT);

        currentZoomT = Mathf.Lerp(currentZoomT, targetZoomT, Time.deltaTime * zoomSmoothSpeed);

        Vector3 desiredOffset = Vector3.Lerp(minOffset, maxOffset, currentZoomT);
        Vector3 desiredPosition = Target() + desiredOffset;

        followPosition = Vector3.Lerp(followPosition, desiredPosition, followSmoothSpeed);
        transform.position = followPosition + KickOffset() + WideOffset();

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
