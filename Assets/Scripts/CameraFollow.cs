using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    private const float PORTRAIT_ASPECT = 9f / 16f;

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

    void Awake()
    {
        cam = GetComponent<Camera>();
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
        Vector3 desiredPosition = cameraTarget.position + desiredOffset;

        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, followSmoothSpeed);
        transform.position = smoothedPosition;

        transform.rotation = Quaternion.Euler(pitch, 0f, 0f);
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
