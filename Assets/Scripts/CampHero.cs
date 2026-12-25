using System;
using UnityEngine;

/// <summary>
/// The player in their own corner of the camp, never quite idle: checks the pistol, turns it over, puts it down, brushes the
/// hair back, and looks over at the crew. A fixed round of poses with long rests. Head and arms are pieces that turn, so
/// no animation clips are needed.
/// </summary>
public class CampHero : MonoBehaviour
{
    private enum Gaze { Down, Ahead, Fire, Away }

    // Arms as angles around the shoulder, from their place in the lap.
    private struct Pose
    {
        public Vector3 right, left;
        public Gaze look;
        public float seconds; // To get there, and to stay.
        public bool? isHolding; // Whether the pistol is in the hand from here on. Null for no change.
    }

    private const float MOVE = 0.75f; // The time it takes from one pose to the next.
    private const float BREATHS = 1.45f, BREATH = 0.009f, HEAD = 0.35f;

    private static readonly Vector3 LAP = Vector3.zero, UP = new Vector3(-30f, -4f, 0f), OVER = new Vector3(-32f, -2f, 48f), BACK = new Vector3(-30f, 4f, -30f), ASIDE = new Vector3(6f, 62f, 0f), HELP = new Vector3(-20f, 6f, 0f), HAIR = new Vector3(-116f, -6f, 4f), HAIR_BACK = new Vector3(-141f, -10f, 6f), LOOSE = new Vector3(6f, 8f, 0f);

    private static readonly Pose[] ROUND =
    {
        At(LAP, LAP, Gaze.Fire, 5f), At(UP, HELP, Gaze.Down, 1.8f), At(OVER, HELP, Gaze.Down, 1.6f), At(BACK, HELP, Gaze.Down, 1.5f), At(UP, LAP, Gaze.Down, 1f), At(LAP, LAP, Gaze.Ahead, 6f),
        At(LAP, HAIR, Gaze.Away, 0.3f), At(LAP, HAIR_BACK, Gaze.Away, 0.4f), At(LAP, HAIR, Gaze.Away, 0.1f), At(LAP, HAIR_BACK, Gaze.Away, 0.3f), At(LAP, LAP, Gaze.Fire, 7f),
        At(ASIDE, LAP, Gaze.Down, 0.4f), At(LOOSE, LAP, Gaze.Fire, 8f, false), At(LOOSE, LOOSE, Gaze.Away, 6f), At(LOOSE, HAIR, Gaze.Ahead, 0.3f), At(LOOSE, HAIR_BACK, Gaze.Ahead, 0.4f), At(LOOSE, LAP, Gaze.Fire, 6f),
        At(ASIDE, LAP, Gaze.Down, 0.4f), At(UP, HELP, Gaze.Down, 1.4f, true), At(LAP, LAP, Gaze.Away, 5f)
    };

    [SerializeField] private Transform body, neck, rightArm, leftArm;
    [Tooltip("The same pistol in the hand, and beside them.")]
    [SerializeField] private GameObject held, down;
    [Tooltip("Where the crew sits.")]
    [SerializeField] private Transform fire;

    private Quaternion turn;
    private Vector3 size, rightFrom, leftFrom, right, left;
    private int step;
    private float since, yaw, yawSpeed, pitch, pitchSpeed, aside;

    private static Pose At(Vector3 right, Vector3 left, Gaze look, float seconds, bool? isHolding = null) => new Pose { right = right, left = left, look = look, seconds = seconds, isHolding = isHolding };

    /// <summary>The room they take, with some air around them.</summary>
    public Bounds Bounds => new Bounds(body.position + Vector3.up * 0.95f, new Vector3(1.5f, 2f, 1.5f));

    void Awake()
    {
        turn = body.localRotation;
        size = body.localScale;
        aside = 40f;
    }

    void Update()
    {
        since += Time.deltaTime;
        Pose pose = ROUND[step];
        float share = Mathf.SmoothStep(0f, 1f, since / MOVE);
        right = Vector3.Lerp(rightFrom, pose.right, share);
        left = Vector3.Lerp(leftFrom, pose.left, share);
        if (since >= MOVE + pose.seconds) Next();

        float breath = Mathf.Sin(Time.time * BREATHS);
        body.localRotation = turn * Quaternion.Euler(breath * 0.6f, 0f, Mathf.Sin(Time.time * 0.31f) * 1.2f);
        body.localScale = new Vector3(size.x, size.y * (1f + breath * BREATH), size.z);
        rightArm.localRotation = Quaternion.Euler(right);
        leftArm.localRotation = Quaternion.Euler(left);
        Face(pose.look);
    }

    private void Next()
    {
        (rightFrom, leftFrom, since) = (right, left, 0f);
        step = (step + 1) % ROUND.Length;
        if (ROUND[step].isHolding is bool isHolding)
        {
            held.SetActive(isHolding);
            down.SetActive(!isHolding);
        }
        if (ROUND[step].look == Gaze.Away) aside = CampDice.Range(-48f, 48f);
    }

    private void Face(Gaze look)
    {
        Vector3 way = body.InverseTransformPoint(fire.position) - neck.localPosition;
        float goalYaw = look == Gaze.Fire ? Mathf.Clamp(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -60f, 60f) : look == Gaze.Away ? aside : 0f;
        float goalPitch = look == Gaze.Down ? 24f : look == Gaze.Away ? -4f : 6f;
        yaw = Mathf.SmoothDamp(yaw, goalYaw, ref yawSpeed, HEAD);
        pitch = Mathf.SmoothDamp(pitch, goalPitch, ref pitchSpeed, HEAD);
        neck.localRotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    /// <summary>For review pictures: how many poses there are, and one of them held still.</summary>
    public static int Poses => ROUND.Length;

    public void Show(int pose)
    {
        rightArm.localRotation = Quaternion.Euler(ROUND[pose].right);
        leftArm.localRotation = Quaternion.Euler(ROUND[pose].left);
        neck.localRotation = Quaternion.Euler(ROUND[pose].look == Gaze.Down ? 24f : 4f, 0f, 0f);
    }
}
