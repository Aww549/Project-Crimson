using UnityEngine;

/// <summary>
/// The hero's arms in pieces that bend at the shoulder and the elbow, so both hands really reach what they hold. Used once a
/// run is won and in the main menu. Everything is measured in the space of a standing body, and LeaderArt builds the pieces:
/// each one lies along +Z from its own joint.
/// </summary>
public class HeroArms : MonoBehaviour
{
    /// <summary>The hero is a little larger than life, or they would get lost on the road.</summary>
    public static readonly Vector3 BUILD = new Vector3(1.18f, 1.14f, 1.15f);
    /// <summary>From joint to joint, in meters.</summary>
    public const float UPPER = 0.306f, LOWER = 0.331f;
    // Where the left hand closes around the right one, from the grip.
    private static readonly Vector3 SUPPORT = new Vector3(-0.05f, -0.02f, 0.015f);
    private static readonly Vector3 RIGHT_ELBOW = new Vector3(0.2f, -1f, -0.05f), LEFT_ELBOW = new Vector3(-0.55f, -1f, 0.05f);

    /// <summary>Where the hands are. X is to the right of the hero.</summary>
    public struct Pose
    {
        /// <summary>The right hand, around the grip of the pistol, and where the pistol points.</summary>
        public Vector3 grip, muzzle;
        /// <summary>The left hand, wherever it does not hold the pistol.</summary>
        public Vector3 left;
        /// <summary>1 with the left hand on the pistol as well.</summary>
        public float hold;
        /// <summary>The pistol turned around its barrel, in degrees.</summary>
        public float roll;
        /// <summary>1 with the left elbow out to the side and up.</summary>
        public float elbowUp;
    }

    /// <summary>Both hands on the pistol, as the hero runs.</summary>
    public static readonly Pose AIMED = new Pose { grip = new Vector3(0.05f, 1.22f, 0.53f), muzzle = Vector3.forward, hold = 1f };

    /// <summary>Danger is over: the muzzle beside the head, still in both hands.</summary>
    public static readonly Pose RAISED = new Pose { grip = new Vector3(0.295f, 1.41f, 0.25f), muzzle = new Vector3(0.1f, 0.98f, 0.1f), hold = 1f };

    private Transform rightUpper, rightLower, leftUpper, leftLower, pistol;
    private Vector3 shoulder;

    /// <summary>The parent stands where the body does, with its feet at 0.</summary>
    public static HeroArms Create(Transform parent, FigureLibrary.HeroPieces pieces, Material material)
    {
        var arms = new GameObject("Arms").AddComponent<HeroArms>();
        arms.transform.SetParent(parent, false);
        Transform Part(string name, Mesh mesh)
        {
            var part = new GameObject(name);
            part.transform.SetParent(arms.transform, false);
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
            part.AddComponent<MeshRenderer>().sharedMaterial = material;
            return part.transform;
        }
        arms.rightUpper = Part("Right upper arm", pieces.rightUpper);
        arms.rightLower = Part("Right forearm", pieces.rightLower);
        arms.leftUpper = Part("Left upper arm", pieces.leftUpper);
        arms.leftLower = Part("Left forearm", pieces.leftLower);
        arms.pistol = Part("Pistol", pieces.pistol);
        arms.shoulder = pieces.shoulder;
        arms.Show(AIMED);
        return arms;
    }

    public static Pose Between(in Pose from, in Pose to, float share) => new Pose
    {
        grip = Vector3.Lerp(from.grip, to.grip, share),
        muzzle = Vector3.Slerp(from.muzzle.normalized, to.muzzle.normalized, share),
        left = Vector3.Lerp(LeftHand(from), LeftHand(to), share),
        // Fully off the pistol before it moves away, and back on only once it is there.
        hold = from.hold == to.hold ? to.hold : 0f,
        roll = Mathf.Lerp(from.roll, to.roll, share),
        elbowUp = Mathf.Lerp(from.elbowUp, to.elbowUp, share)
    };

    public void Show(in Pose pose)
    {
        pistol.SetLocalPositionAndRotation(pose.grip, Turn(pose));
        Bend(rightUpper, rightLower, shoulder, pose.grip, RIGHT_ELBOW);
        Bend(leftUpper, leftLower, new Vector3(-shoulder.x, shoulder.y, shoulder.z), LeftHand(pose), Vector3.Lerp(LEFT_ELBOW, new Vector3(-1f, 0.45f, 0.1f), pose.elbowUp));
    }

    private static Vector3 LeftHand(in Pose pose) => pose.hold > 0.5f ? pose.grip + Turn(pose) * SUPPORT : pose.left;

    // The back of the pistol stays toward the hero, whichever way it points.
    private static Quaternion Turn(in Pose pose)
    {
        Vector3 muzzle = pose.muzzle.normalized;
        return Quaternion.LookRotation(muzzle, Vector3.Slerp(Vector3.up, Vector3.back, Mathf.Clamp01(muzzle.y))) * Quaternion.Euler(0f, 0f, pose.roll);
    }

    // From the shoulder to the hand over an elbow that points toward the pole.
    private static void Bend(Transform upper, Transform lower, Vector3 from, Vector3 to, Vector3 pole)
    {
        Vector3 way = to - from;
        float reach = Mathf.Clamp(way.magnitude, LOWER - UPPER + 0.01f, UPPER + LOWER - 0.002f);
        way.Normalize();
        float along = (UPPER * UPPER - LOWER * LOWER + reach * reach) / (2f * reach);
        Vector3 aside = Vector3.ProjectOnPlane(pole, way).normalized * Mathf.Sqrt(Mathf.Max(0f, UPPER * UPPER - along * along));
        Vector3 elbow = from + way * along + aside, hand = from + way * reach;
        upper.SetLocalPositionAndRotation(from, Quaternion.LookRotation(elbow - from, aside));
        lower.SetLocalPositionAndRotation(elbow, Quaternion.LookRotation(hand - elbow, aside));
    }
}
