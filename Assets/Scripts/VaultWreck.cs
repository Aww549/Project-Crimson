using System;
using UnityEngine;

/// <summary>
/// The end of an emptied Vault: its doors are thrown flat onto the road, the walls fold in, the roof slides off behind and Scrap parts burst out. CombatFx owns the only
/// one, because two Vaults never stand close together. It touches nothing, and allocates nothing.
/// </summary>
public class VaultWreck : MonoBehaviour
{
    /// <summary>A plate that goes from one place to another, faster and faster, as things fall.</summary>
    [Serializable]
    public struct Plate
    {
        public Transform part;
        public Vector3 from, to;
        public Vector3 fromAngles, toAngles;
        public float seconds;
    }

    private struct Flight
    {
        public Vector3 velocity;
        public Vector3 spin;
        public float landsAt;
    }

    private const float SECONDS = 1.5f;
    private const float SINK_SECONDS = 0.25f;
    private const float SINK_DEPTH = 0.6f;
    private const float GRAVITY = 16f;
    private const float PART_HEIGHT = 1.2f;
    private const float PART_LIES_AT = 0.12f;
    private const float GONE_BEFORE_SQUAD = 1.5f; // Nobody has to wade through it.

    public Plate[] plates = new Plate[0];
    public Transform[] scrap = new Transform[0];

    private Flight[] flights;
    // Never UnityEngine.Random: spawns share that.
    private readonly System.Random random = new System.Random();
    private Vector3 place;
    private float startTime;

    /// <summary>Breaks open where the Vault stood.</summary>
    public void Play(Vector3 vault)
    {
        place = vault;
        startTime = Time.time;
        ThrowScrap(random);
        gameObject.SetActive(true);
        Show(0f);
    }

    void Update()
    {
        float passed = Time.time - startTime;
        bool isReached = PlayerManager.Instance != null && PlayerManager.Instance.transform.position.z > place.z - GONE_BEFORE_SQUAD;
        if (passed >= SECONDS + SINK_SECONDS || isReached)
        {
            gameObject.SetActive(false);
            return;
        }
        Show(passed);
    }

    /// <summary>For the review sheets: the same burst every time, at one moment.</summary>
    public void Preview(Vector3 vault, float passed)
    {
        place = vault;
        ThrowScrap(new System.Random(4));
        Show(passed);
    }

    private void Show(float passed)
    {
        float sunk = Mathf.Clamp01((passed - SECONDS) / SINK_SECONDS);
        transform.position = place + Vector3.down * (SINK_DEPTH * sunk);
        foreach (Plate plate in plates)
        {
            float share = Mathf.Clamp01(passed / plate.seconds);
            share *= share;
            plate.part.localPosition = Vector3.Lerp(plate.from, plate.to, share);
            plate.part.localRotation = Quaternion.Euler(Vector3.Lerp(plate.fromAngles, plate.toAngles, share));
        }
        for (int i = 0; i < scrap.Length; i++)
        {
            Flight flight = flights[i];
            float air = Mathf.Min(passed, flight.landsAt);
            Vector3 at = Vector3.up * PART_HEIGHT + flight.velocity * air;
            at.y -= 0.5f * GRAVITY * air * air;
            scrap[i].localPosition = at;
            scrap[i].localRotation = Quaternion.Euler(flight.spin * air);
        }
    }

    private void ThrowScrap(System.Random from)
    {
        if (flights == null || flights.Length != scrap.Length) flights = new Flight[scrap.Length];
        for (int i = 0; i < flights.Length; i++)
        {
            float side = Range(from, -1f, 1f), up = Range(from, 4f, 9f);
            flights[i].velocity = new Vector3(side * 2.2f, up, Range(from, -5f, 1f));
            flights[i].spin = new Vector3(Range(from, -400f, 400f), Range(from, -300f, 300f), Range(from, -400f, 400f));
            // When the curve comes down to the road.
            flights[i].landsAt = (up + Mathf.Sqrt(up * up + 2f * GRAVITY * (PART_HEIGHT - PART_LIES_AT))) / GRAVITY;
        }
    }

    private static float Range(System.Random from, float low, float high) => Mathf.Lerp(low, high, (float)from.NextDouble());
}
