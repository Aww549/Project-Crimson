using UnityEngine;

/// <summary>
/// The front of a Vault: two doors held by three locks. Every quarter of the damage breaks a lock, and the doors are forced
/// further open. Only what is seen; Gate keeps the numbers. Runs only while something moves, so leave it disabled on the prefab.
/// </summary>
public class VaultDoors : MonoBehaviour
{
    private const float RATTLE_SECONDS = 0.16f;
    private const float RATTLE_ANGLE = 1.7f;
    private const float RATTLE_SPEED = 95f;
    private const float OPEN_SPEED = 190f; // Degrees per second.
    private const float DOOR_WIDTH = 1.95f;
    private const float GRAVITY = 18f;
    private const float FALL_FORWARD = 0.5f;
    private const float LIES_AT = 0.09f;
    private const float LOCK_GAP = 0.07f; // Between locks that one big hit breaks together.
    private const float ICON_AHEAD = 0.16f; // In front of its plate.

    private static readonly float[] ANGLES = { 3f, 13f, 26f, 48f }; // Never quite shut, so its light always shows.
    private static readonly float[] LIGHT = { 0.25f, 0.5f, 0.75f, 1f };

    [Tooltip("Turn around their hinges.")]
    public Transform leftDoor;
    public Transform rightDoor;
    [Tooltip("In the order they break. The last one carries the icon.")]
    public Transform[] locks = new Transform[0];
    public Vector3[] lockPlaces = new Vector3[0];
    public Transform icon;
    [Tooltip("The light on the road. Its Y scale is its strength.")]
    public Transform spill;

#if !SWARM_SIM
    private readonly float[] breakTimes = new float[3];
    private int stage;
    private float angle;
    private float rattleEndTime;

    /// <summary>As good as new. Runs on every spawn.</summary>
    public void Close()
    {
        stage = 0;
        angle = ANGLES[0];
        rattleEndTime = 0f;
        Pose(0);
        enabled = false;
    }

    /// <summary>A hit. Progress is how empty the Vault is, 0 to 1, and one hit can break several locks.</summary>
    public void Hit(float progress)
    {
        int reached = Mathf.Min(locks.Length, Mathf.FloorToInt(progress * (locks.Length + 1)));
        for (int i = 0; stage < reached; i++)
        {
            breakTimes[stage] = Time.time + i * LOCK_GAP;
            CombatFx.VaultLockBroken(locks[stage].position);
            stage++;
        }
        ShowLight(stage);
        rattleEndTime = Time.time + RATTLE_SECONDS;
        enabled = true;
    }

    /// <summary>How it looks once it has come to rest with this many locks broken.</summary>
    public void Pose(int broken)
    {
        Turn(ANGLES[broken], 0f);
        for (int i = 0; i < locks.Length; i++) PlaceLock(i, i < broken ? float.MaxValue : -1f, ANGLES[broken]);
        ShowLight(broken);
    }

    void Update()
    {
        angle = Mathf.MoveTowards(angle, ANGLES[stage], OPEN_SPEED * Time.deltaTime);
        float rattle = Mathf.Clamp01((rattleEndTime - Time.time) / RATTLE_SECONDS);
        Turn(angle, Mathf.Sin(Time.time * RATTLE_SPEED) * RATTLE_ANGLE * rattle);

        bool isFalling = false;
        for (int i = 0; i < locks.Length; i++) isFalling |= PlaceLock(i, i < stage ? Time.time - breakTimes[i] : -1f, angle);
        if (rattle <= 0f && !isFalling && angle == ANGLES[stage]) enabled = false;
    }

    private void Turn(float open, float rattle)
    {
        // Never through the frame behind them.
        leftDoor.localRotation = Quaternion.Euler(0f, Mathf.Max(0f, open + rattle), 0f);
        rightDoor.localRotation = Quaternion.Euler(0f, -Mathf.Max(0f, open - rattle), 0f);
    }

    // What still holds is pushed ahead by the doors. What broke drops flat on the road and stays. True while it falls.
    private bool PlaceLock(int index, float fallen, float open)
    {
        Vector3 place = lockPlaces[index];
        place.z -= DOOR_WIDTH * Mathf.Sin(open * Mathf.Deg2Rad);
        float seconds = Mathf.Sqrt(2f * (place.y - LIES_AT) / GRAVITY), share = Mathf.Clamp01(fallen / seconds);
        if (fallen > 0f)
        {
            place = lockPlaces[index];
            place.y = Mathf.Lerp(place.y, LIES_AT, share * share);
            place.z -= FALL_FORWARD + share * (0.4f + index * 0.75f);
        }
        locks[index].localPosition = place;
        locks[index].localRotation = Quaternion.Euler(fallen > 0f ? 90f * share : 0f, fallen > 0f ? (index - 1) * 14f * share : 0f, 0f);
        if (index == locks.Length - 1) icon.SetPositionAndRotation(locks[index].TransformPoint(0f, 0f, -ICON_AHEAD), locks[index].rotation);
        return fallen > -1f && share < 1f;
    }

    public void PutOutLight() => spill.gameObject.SetActive(false);

    private void ShowLight(int broken)
    {
        spill.gameObject.SetActive(true);
        spill.localScale = new Vector3(Mathf.Lerp(0.45f, 1f, LIGHT[broken]), LIGHT[broken], Mathf.Lerp(0.6f, 1f, LIGHT[broken]));
    }
#endif
}
