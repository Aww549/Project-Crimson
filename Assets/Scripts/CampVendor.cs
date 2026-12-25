using UnityEngine;

/// <summary>
/// Whoever runs a building, at work while somebody looks in: the gunsmith wipes a rifle, the nurse winds a bandage, the
/// mechanic turns her wrench. A few seconds of work, then a short rest. Only active while its room is.
/// </summary>
public class CampVendor : MonoBehaviour
{
    private const float BREATHS = 1.5f, BREATH = 0.006f, TURN = 2.5f, TURNS = 0.45f;
    private const float WORK = 0.42f, SOFT = 3.5f; // How long a round of work and rest is, and how softly one becomes the other.

    [SerializeField] private SanctuaryBuilding building;
    [Tooltip("Both turn around the shoulder.")]
    [SerializeField] private Transform rightArm, leftArm;

    void Update()
    {
        float time = Time.time, effort = Mathf.Clamp01(0.75f + Mathf.Sin(time * WORK) * SOFT * 0.5f);
        transform.localScale = new Vector3(1f, 1f + Mathf.Sin(time * BREATHS) * BREATH, 1f);
        transform.localRotation = Quaternion.Euler(0f, Mathf.Sin(time * TURNS) * TURN, 0f);

        Vector3 right, left;
        switch (building)
        {
            case SanctuaryBuilding.Armory:
                // Long strokes along the rifle, while the other hand holds it.
                float stroke = Mathf.Sin(time * 3.1f);
                right = new Vector3(stroke * stroke * -2f, stroke * 11f, 0f);
                left = new Vector3(0f, Mathf.Sin(time * 0.7f) * 1.5f, 0f);
                break;
            case SanctuaryBuilding.Hospital:
                // Round and round the roll.
                right = new Vector3(Mathf.Sin(time * 3.6f) * 5f, Mathf.Cos(time * 3.6f) * 5f, 0f);
                left = new Vector3(Mathf.Sin(time * 3.6f + 2.4f) * 1.8f, 0f, 0f);
                break;
            default:
                // A slow pull and a quick way back, like a ratchet.
                float round = Mathf.Repeat(time * 0.62f, 1f), pull = round < 0.72f ? Mathf.SmoothStep(0f, 1f, round / 0.72f) : Mathf.SmoothStep(1f, 0f, (round - 0.72f) / 0.28f);
                right = new Vector3(pull * 9f - 3f, pull * -5f, pull * 12f);
                left = new Vector3(pull * 1.5f, 0f, 0f);
                break;
        }
        rightArm.localRotation = Quaternion.Euler(right * effort);
        leftArm.localRotation = Quaternion.Euler(left * effort);
    }
}
