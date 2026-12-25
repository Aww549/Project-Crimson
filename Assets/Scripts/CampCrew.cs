using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The Specialists in the camp: at the fire, or in bed while they recover. Everybody breathes in a rhythm of their own,
/// shifts now and then, and looks around: at the fire, at each other, and at whoever is talking. Small and slow on purpose.
/// Nothing here allocates per frame.
/// </summary>
public class CampCrew : MonoBehaviour
{
    /// <summary>The Specialists of one class, sitting down with their weapon beside them.</summary>
    [Serializable]
    public struct Seated
    {
        public SpecialistClass specialistClass;
        [Tooltip("Tiers 1 to 3.")]
        public Mesh[] men, women;
    }

    /// <summary>Where one person can be: a body, and a head on a neck of its own.</summary>
    [Serializable]
    public struct Place
    {
        [Tooltip("Shown while somebody is here. A bed is a part of it.")]
        public GameObject all;
        public MeshFilter body, head;
        public MeshRenderer skin;
        public Transform neck;
    }

    // How one person moves right now. Angles in degrees.
    private struct Life
    {
        public Survivor who; // Null while nobody is here.
        public Quaternion turn, neckTurn;
        public Vector3 size;
        public float rhythm, nextGlance, nextShift, twitchedAt;
        public float yaw, yawSpeed, goalYaw, pitch, pitchSpeed, goalPitch, lean, leanSpeed, goalLean;
    }

    private const float BREATHS = 1.5f, BREATH = 0.009f, SICK_BREATHS = 1.1f, SICK_BREATH = 0.03f;
    private const float GLANCE = 0.4f, GLANCE_SPEED = 130f, WIDEST = 62f; // How long a head takes to turn, how fast at most, and how far.
    private const float FIRE_PITCH = 13f, SHIFT = 1.1f, LEAN = 2.4f;
    private const float ROLL = 13f, TWITCH = 5f, TWITCH_SECONDS = 0.8f;
    private const float NODS = 7.5f, NOD = 2.6f; // While talking.

    [Tooltip("One place for everyone in the roster, in its order.")]
    [SerializeField] private Place[] fireplaces;
    [Tooltip("Where the same people lie while they recover. Fills up from the first one.")]
    [SerializeField] private Place[] sickbeds;
    [SerializeField] private Mesh patientMan, patientWoman;
    [SerializeField] private Seated[] seated;
    [SerializeField] private Transform fire;

    private readonly List<int> present = new List<int>();
    private Life[] crew, patients;
    private int speaker = -1, listener = -1;

    /// <summary>The places at the fire where somebody sits.</summary>
    public IReadOnlyList<int> Present => present;

    /// <summary>Whoever sat somewhere may be gone now.</summary>
    public event Action Changed;

    public Survivor At(int place) => crew[place].who;

    /// <summary>Just above somebody's head.</summary>
    public Vector3 Above(int place) => fireplaces[place].neck.TransformPoint(new Vector3(0f, 0.42f, 0f));

    /// <summary>Turns the two to each other, and everyone else to the first. Pass -1 when they are done.</summary>
    public void Talk(int speaker, int listener)
    {
        this.speaker = speaker;
        this.listener = listener;
        // A moment later, the others go back to what they looked at.
        if (speaker < 0 && crew != null) for (int i = 0; i < crew.Length; i++) crew[i].nextGlance = Time.time + CampDice.Range(0.4f, 2f);
    }

    // Who is where
    #region
    /// <summary>
    /// Everyone who is Ready sits at the fire, and whoever recovers lies in a bed outside the Hospital. A Downed Specialist is
    /// not shown: their seat at the fire stays empty.
    /// </summary>
    public void Seat(GameData data, Func<string, SurvivorArchetype> find)
    {
        crew ??= Begin(fireplaces);
        patients ??= Begin(sickbeds);
        present.Clear();
        SpecialistLooks looks = SpecialistLooks.Instance;
        int inBed = 0;
        for (int i = 0; i < fireplaces.Length; i++)
        {
            Survivor specialist = i < data.specialistRoster.Count ? data.specialistRoster[i] : null;
            SurvivorArchetype archetype = specialist != null ? find(specialist.archetypeName) : null;
            bool isSeated = archetype != null && specialist.status == SurvivorStatus.Ready;
            fireplaces[i].all.SetActive(isSeated);
            crew[i].who = isSeated ? specialist : null;
            if (archetype == null) continue;

            SpecialistLooks.Person person = looks.Of(specialist);
            if (isSeated)
            {
                present.Add(i);
                // Every class is stretched its own way, and the head goes along.
                Vector3 build = looks.builds[(int)archetype.specialistClass];
                fireplaces[i].neck.localScale = build;
                fireplaces[i].neck.localPosition = Vector3.Scale(build, SpecialistLooks.NECK + Vector3.down * SpecialistLooks.SITTING);
                Put(fireplaces[i], Figure(archetype.specialistClass, TestLooks.Tier(specialist.tier), person.isFemale), person, looks);
            }
            else if (specialist.status == SurvivorStatus.Recovering && inBed < sickbeds.Length)
            {
                sickbeds[inBed].all.SetActive(true);
                patients[inBed].who = specialist;
                Put(sickbeds[inBed++], person.isFemale ? patientWoman : patientMan, person, looks);
            }
        }
        for (int i = inBed; i < sickbeds.Length; i++)
        {
            sickbeds[i].all.SetActive(false);
            patients[i].who = null;
        }
        Changed?.Invoke();
    }

    private static void Put(Place place, Mesh body, SpecialistLooks.Person person, SpecialistLooks looks)
    {
        place.body.sharedMesh = body;
        place.skin.sharedMaterial = looks.campSkins[person.skin];
        place.head.sharedMesh = SpecialistLooks.Head(person, HeadFit.Bare);
    }

    private Mesh Figure(SpecialistClass specialistClass, int tier, bool isFemale)
    {
        foreach (Seated looks in seated)
        {
            if (looks.specialistClass != specialistClass) continue;
            Mesh[] tiers = isFemale ? looks.women : looks.men;
            return tiers[Mathf.Clamp(tier, 1, tiers.Length) - 1];
        }
        return null;
    }

    private static Life[] Begin(Place[] places)
    {
        var lives = new Life[places.Length];
        for (int i = 0; i < lives.Length; i++)
        {
            Transform body = places[i].body.transform;
            lives[i] = new Life
            {
                turn = body.localRotation, neckTurn = places[i].neck.localRotation, size = body.localScale, rhythm = CampDice.Range(0f, 10f), twitchedAt = -10f,
                nextGlance = Time.time + CampDice.Range(0f, 4f), nextShift = Time.time + CampDice.Range(3f, 14f), pitch = FIRE_PITCH, goalPitch = FIRE_PITCH
            };
        }
        return lives;
    }
    #endregion

    // How they move
    #region
    void Update()
    {
        if (crew == null) return;
        float time = Time.time;
        for (int i = 0; i < crew.Length; i++) if (crew[i].who != null) Sit(i, ref crew[i], time);
        for (int i = 0; i < patients.Length; i++) if (patients[i].who != null) Lie(sickbeds[i], ref patients[i], time);
    }

    private void Sit(int place, ref Life life, float time)
    {
        if (speaker >= 0 && speaker != place) LookAt(place, ref life, fireplaces[speaker].neck.position);
        else if (speaker == place && listener >= 0) LookAt(place, ref life, fireplaces[listener].neck.position);
        else if (time >= life.nextGlance)
        {
            life.nextGlance = time + CampDice.Range(3.5f, 9f);
            // Mostly the fire, often a neighbor, sometimes nothing at all.
            if (CampDice.Chance(0.35f) && present.Count > 1) LookAt(place, ref life, fireplaces[present[CampDice.Pick(present.Count)]].neck.position);
            else if (CampDice.Chance(0.3f)) (life.goalYaw, life.goalPitch) = (CampDice.Range(-42f, 42f), CampDice.Range(-8f, 10f));
            else
            {
                LookAt(place, ref life, fire.position);
                life.goalPitch = FIRE_PITCH;
            }
        }
        if (time >= life.nextShift)
        {
            life.nextShift = time + CampDice.Range(9f, 22f);
            life.goalLean = CampDice.Range(-LEAN, LEAN);
        }
        Turn(ref life);
        life.lean = Mathf.SmoothDamp(life.lean, life.goalLean, ref life.leanSpeed, SHIFT);

        float breath = Mathf.Sin((time + life.rhythm) * BREATHS), nod = speaker == place ? Mathf.Sin(time * NODS) * NOD * Mathf.Sin(time * 2.1f) : 0f;
        Transform body = fireplaces[place].body.transform;
        body.localRotation = life.turn * Quaternion.Euler(breath * 0.5f, 0f, life.lean);
        body.localScale = new Vector3(life.size.x, life.size.y * (1f + breath * BREATH), life.size.z);
        fireplaces[place].neck.localRotation = Quaternion.Euler(life.pitch + nod, life.yaw, -life.lean);
    }

    // Slow breaths. Every now and then a turn in their sleep, and rarely a twitch.
    private static void Lie(Place place, ref Life life, float time)
    {
        if (time >= life.nextShift)
        {
            life.nextShift = time + CampDice.Range(9f, 24f);
            if (CampDice.Chance(0.4f)) life.twitchedAt = time;
            else life.goalLean = CampDice.Chance(0.5f) ? 0f : CampDice.Range(-ROLL, ROLL);
        }
        if (time >= life.nextGlance)
        {
            life.nextGlance = time + CampDice.Range(8f, 18f);
            life.goalYaw = CampDice.Range(-34f, 34f);
            life.goalPitch = 0f;
        }
        Turn(ref life);
        life.lean = Mathf.SmoothDamp(life.lean, life.goalLean, ref life.leanSpeed, SHIFT);
        float since = time - life.twitchedAt, twitch = since < TWITCH_SECONDS ? Mathf.Sin(since * 19f) * TWITCH * (1f - since / TWITCH_SECONDS) : 0f;
        Transform body = place.body.transform;
        body.localRotation = life.turn * Quaternion.Euler(0f, 0f, life.lean + twitch);
        body.localScale = new Vector3(life.size.x, life.size.y * (1f + Mathf.Sin((time + life.rhythm) * SICK_BREATHS) * SICK_BREATH), life.size.z);
        place.neck.localRotation = life.neckTurn * Quaternion.Euler(life.pitch, life.yaw + twitch, 0f);
    }

    private static void Turn(ref Life life)
    {
        life.yaw = Mathf.SmoothDamp(life.yaw, life.goalYaw, ref life.yawSpeed, GLANCE, GLANCE_SPEED);
        life.pitch = Mathf.SmoothDamp(life.pitch, life.goalPitch, ref life.pitchSpeed, GLANCE, GLANCE_SPEED);
    }

    // As far as a neck turns.
    private void LookAt(int place, ref Life life, Vector3 point)
    {
        Transform body = fireplaces[place].body.transform, neck = fireplaces[place].neck;
        Vector3 way = body.InverseTransformPoint(point) - neck.localPosition;
        float far = new Vector2(way.x, way.z).magnitude;
        if (far < 0.1f) return; // Themselves.
        life.goalYaw = Mathf.Clamp(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -WIDEST, WIDEST);
        life.goalPitch = Mathf.Clamp(-Mathf.Atan2(way.y, far) * Mathf.Rad2Deg, -20f, 20f);
    }
    #endregion
}
