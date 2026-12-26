using UnityEngine;

/// <summary>
/// The hero on the way home, in the open back of the vehicle. Mostly keeps watch with the pistol up, and now and then checks
/// it, brushes the hair back, rests, or looks around for the others and for the camp. Feels every bump of the road. It is the
/// CampHero of the main menu, with arms that reach.
/// </summary>
public class MenuHero : MonoBehaviour
{
    private enum Gaze { Ahead, Down, Around, Home }

    private struct Beat
    {
        public HeroArms.Pose pose;
        public Gaze look;
        public float seconds; // To stay, once there.
    }

    // From the ground under a standing body to the seat of a sitting one, before BUILD.
    private const float SEAT = 0.9f - SpecialistLooks.SITTING - 0.1f, OVER_THE_EDGE = 0.2f, YAW = 172f;
    private const float MOVE = 0.75f, BREATHS = 1.45f, BREATH = 0.008f, HEAD = 0.35f;
    // How stiffly the body follows the vehicle, and how much of it shows in the arms and the head.
    private const float STIFF = 45f, DAMPING = 11f, ARMS = 0.3f, NOD = 55f, MOST = 0.05f; // NOD in degrees per meter.

    // The muzzle never points at anybody, least of all at the hero.
    private static readonly HeroArms.Pose LAP = new HeroArms.Pose { grip = new Vector3(0.11f, 1.12f, 0.35f), muzzle = new Vector3(-0.62f, 0.05f, 0.7f), hold = 1f };
    private static readonly HeroArms.Pose CHECK = new HeroArms.Pose { grip = new Vector3(0.17f, 1.2f, 0.36f), muzzle = new Vector3(-0.8f, 0.2f, 0.5f), left = new Vector3(-0.04f, 1.2f, 0.4f) };
    private static readonly HeroArms.Pose OVER = new HeroArms.Pose { grip = new Vector3(0.16f, 1.23f, 0.37f), muzzle = new Vector3(-0.8f, 0.24f, 0.5f), left = new Vector3(-0.06f, 1.17f, 0.4f), roll = 75f };
    private static readonly HeroArms.Pose SLIDE = new HeroArms.Pose { grip = new Vector3(0.17f, 1.21f, 0.36f), muzzle = new Vector3(-0.8f, 0.2f, 0.5f), left = new Vector3(-0.01f, 1.32f, 0.47f) };
    private static readonly HeroArms.Pose PULLED = new HeroArms.Pose { grip = SLIDE.grip, muzzle = SLIDE.muzzle, left = new Vector3(0.06f, 1.31f, 0.43f) };
    private static readonly HeroArms.Pose HAIR = new HeroArms.Pose { grip = LAP.grip, muzzle = LAP.muzzle, left = new Vector3(-0.13f, 1.68f, 0.15f), elbowUp = 1f };
    private static readonly HeroArms.Pose HAIR_BACK = new HeroArms.Pose { grip = LAP.grip, muzzle = LAP.muzzle, left = new Vector3(-0.17f, 1.6f, -0.02f), elbowUp = 1f };
    private static readonly HeroArms.Pose LEAN = new HeroArms.Pose { grip = LAP.grip, muzzle = LAP.muzzle, left = new Vector3(-0.4f, 1.02f, 0.12f) };

    private static readonly Beat[] ROUND =
    {
        Do(HeroArms.RAISED, Gaze.Ahead, 5f), Do(HeroArms.RAISED, Gaze.Around, 2.6f), Do(HeroArms.RAISED, Gaze.Ahead, 3f),
        Do(CHECK, Gaze.Down, 1.2f), Do(OVER, Gaze.Down, 1.2f), Do(CHECK, Gaze.Down, 0.4f), Do(SLIDE, Gaze.Down, 0.15f), Do(PULLED, Gaze.Down, 0.25f), Do(SLIDE, Gaze.Down, 0.3f),
        Do(HeroArms.RAISED, Gaze.Ahead, 5f), Do(HeroArms.RAISED, Gaze.Home, 2.4f), Do(LAP, Gaze.Ahead, 3f),
        Do(HAIR, Gaze.Around, 0.2f), Do(HAIR_BACK, Gaze.Around, 0.35f), Do(HAIR, Gaze.Around, 0.05f), Do(HAIR_BACK, Gaze.Around, 0.3f), Do(LEAN, Gaze.Ahead, 3.5f), Do(LEAN, Gaze.Around, 3f), Do(LAP, Gaze.Down, 1.2f)
    };

    private Transform upper, head;
    private HeroArms arms;
    private Renderer body, face;
    private HeroArms.Pose from, shown;
    private Vector3 seat;
    private int step;
    private float since, yaw, yawSpeed, pitch, pitchSpeed, aside;
    private float lift, liftSpeed;

    private static Beat Do(HeroArms.Pose pose, Gaze look, float seconds) => new Beat { pose = pose, look = look, seconds = seconds };

    /// <summary>Sits on the floor of an open back, legs over the edge. The place moves with the vehicle.</summary>
    public static MenuHero Create(Transform place, Vector3 door, int rank)
    {
        FigureLibrary library = FigureLibrary.Instance;
        FigureLibrary.HeroPieces pieces = library.Hero(rank, PlayerVisuals.IS_LEADER_FEMALE);
        MeshRenderer Part(string name, Transform parent, Mesh mesh)
        {
            var part = new GameObject(name);
            part.transform.SetParent(parent, false);
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
            var view = part.AddComponent<MeshRenderer>();
            view.sharedMaterial = library.heroMaterial;
            return view;
        }
        MeshRenderer body = Part("Hero", place, pieces.seated);
        var hero = body.gameObject.AddComponent<MenuHero>();
        hero.seat = door + new Vector3(0f, -SEAT * HeroArms.BUILD.y, -OVER_THE_EDGE);
        body.transform.SetLocalPositionAndRotation(hero.seat, Quaternion.Euler(0f, YAW, 0f));
        body.transform.localScale = HeroArms.BUILD;
        hero.upper = new GameObject("Upper").transform;
        hero.upper.SetParent(body.transform, false);
        hero.upper.localPosition = Vector3.down * SpecialistLooks.SITTING;
        MeshRenderer face = Part("Head", hero.upper, pieces.head);
        hero.head = face.transform;
        hero.arms = HeroArms.Create(hero.upper, pieces, library.heroMaterial);
        (hero.body, hero.face) = (body, face);
        hero.from = hero.shown = ROUND[0].pose;
        hero.arms.Show(hero.shown);
        hero.Turn(6f, 0f);
        return hero;
    }

    /// <summary>For the bubble and for checks: all that must never be covered.</summary>
    public Bounds Bounds
    {
        get
        {
            Bounds all = body.bounds;
            all.Encapsulate(face.bounds);
            return all;
        }
    }

    /// <summary>Once per frame, with how far a bump has the vehicle off its rest right now, in meters.</summary>
    public void Ride(float vehicle)
    {
        float time = Mathf.Min(Time.deltaTime, 1f / 30f);
        Beat beat = ROUND[step];
        since += time;
        float share = Mathf.SmoothStep(0f, 1f, since / MOVE);
        shown = HeroArms.Between(from, beat.pose, share);
        if (share >= 1f) shown = beat.pose;
        if (since >= MOVE + beat.seconds) Next();

        // The body wants to stay where it was, so it sinks when the vehicle jumps and leaves the seat a little when it drops.
        liftSpeed += ((vehicle - lift) * STIFF - liftSpeed * DAMPING) * time;
        lift += liftSpeed * time;
        float late = Mathf.Clamp(lift - vehicle, -MOST, MOST);
        float breath = Mathf.Sin(Time.time * BREATHS);
        transform.localPosition = seat + Vector3.up * Mathf.Max(0f, late * 0.35f);
        upper.localScale = new Vector3(1f, 1f + breath * BREATH + Mathf.Min(0f, late) * 0.3f, 1f);
        HeroArms.Pose felt = shown;
        felt.grip.y += late * ARMS;
        if (felt.elbowUp <= 0f) felt.left.y += late * ARMS;
        arms.Show(felt);
        Look(beat.look, time, -late * NOD);
    }

    private void Next()
    {
        from = ROUND[step].pose;
        since = 0f;
        step = (step + 1) % ROUND.Length;
        if (ROUND[step].look == Gaze.Around) aside = CampDice.Range(24f, 44f) * (CampDice.Chance(0.5f) ? 1f : -1f);
        if (ROUND[step].look == Gaze.Home) aside = CampDice.Chance(0.5f) ? 72f : -72f;
    }

    private void Look(Gaze look, float time, float nod)
    {
        float goalYaw = look == Gaze.Around || look == Gaze.Home ? aside : look == Gaze.Down ? -4f : 8f;
        yaw = Mathf.SmoothDamp(yaw, goalYaw, ref yawSpeed, HEAD, float.PositiveInfinity, time);
        pitch = Mathf.SmoothDamp(pitch, look == Gaze.Down ? 26f : look == Gaze.Home ? -3f : 3f, ref pitchSpeed, HEAD, float.PositiveInfinity, time);
        Turn(pitch + nod, yaw);
    }

    // Around the neck.
    private void Turn(float down, float side)
    {
        Quaternion turn = Quaternion.Euler(down, side, 0f);
        head.SetLocalPositionAndRotation(SpecialistLooks.NECK - turn * SpecialistLooks.NECK, turn);
    }

    /// <summary>For review pictures: how many beats there are, and one of them held still.</summary>
    public static int Beats => ROUND.Length;

    public void Hold(int beat)
    {
        arms.Show(ROUND[beat].pose);
        Turn(ROUND[beat].look == Gaze.Down ? 26f : 3f, ROUND[beat].look == Gaze.Around ? 34f : ROUND[beat].look == Gaze.Home ? 72f : ROUND[beat].look == Gaze.Down ? -4f : 8f);
    }
}
