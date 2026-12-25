using System;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>A head comes bare, cut to fit under a helmet, or as what a hood leaves to see.</summary>
public enum HeadFit { Bare, Hat, Hood }

/// <summary>
/// Which person every name belongs to: their body, their skin, and their head. There is one asset, in Resources, made by
/// PeopleArt. Heads load one by one, so only the ones in the roster are in memory. Only ever hands out shared meshes and
/// materials.
/// </summary>
public class SpecialistLooks : ScriptableObject
{
    [Serializable]
    public struct Person
    {
        public string name;
        public bool isFemale;
        [Tooltip("Which of the skins below.")]
        public int skin;
    }

    /// <summary>Where a head turns, in the space of a standing body.</summary>
    public static readonly Vector3 NECK = new Vector3(0f, 1.47f, 0.07f);
    /// <summary>How much lower everything is on someone who sits.</summary>
    public const float SITTING = 0.384f;

    private static SpecialistLooks instance;

    public Person[] people = new Person[0];
    [Tooltip("For bodies, one for each skin: in a run, and in the camp.")]
    public Material[] roadSkins = new Material[0], campSkins = new Material[0];
    [Tooltip("For heads, which bring their own colors.")]
    public Material roadHead, campHead;
    [Tooltip("How far each class is stretched, in the order of SpecialistClass.")]
    public Vector3[] builds = new Vector3[0];

    public static SpecialistLooks Instance
    {
        get
        {
            if (instance == null) instance = Resources.Load<SpecialistLooks>("SpecialistLooks");
            return instance;
        }
    }

    /// <summary>The name decides. A name nobody knows, from an old save, still always gets the same person.</summary>
    public Person Of(Survivor specialist)
    {
        int index = Array.FindIndex(people, person => person.name == specialist.survivorName);
        if (index >= 0) return people[index];
        Person[] fitting = Array.FindAll(people, person => person.isFemale == SpecialistRules.IsFemale(specialist));
        int sum = 0;
        foreach (char letter in specialist.survivorId ?? string.Empty) sum += letter;
        return fitting[sum % fitting.Length];
    }

    public static Mesh Head(Person person, HeadFit fit) => Resources.Load<Mesh>($"People/{person.name}_{fit}");

    /// <summary>What the headgear of a class leaves to see. In the camp everybody goes without.</summary>
    public static HeadFit OnDuty(SpecialistClass specialistClass, int tier)
    {
        switch (specialistClass)
        {
            case SpecialistClass.Sniper: return HeadFit.Hood;
            case SpecialistClass.Engineer: return HeadFit.Hat;
            default: return tier == SpecialistRules.TOP_TIER ? HeadFit.Hat : HeadFit.Bare; // A bandana hides nothing.
        }
    }

    /// <summary>Puts a person's skin on a body, and their head on its shoulders. For the road.</summary>
    public void Dress(MeshRenderer body, Survivor specialist, SpecialistClass specialistClass, int tier)
    {
        Person person = Of(specialist);
        body.sharedMaterial = roadSkins[person.skin];
        var head = new GameObject("Head");
        head.layer = body.gameObject.layer;
        head.transform.SetParent(body.transform, false);
        head.transform.localScale = builds[(int)specialistClass];
        head.AddComponent<MeshFilter>().sharedMesh = Head(person, OnDuty(specialistClass, tier));
        var view = head.AddComponent<MeshRenderer>();
        view.sharedMaterial = roadHead;
        view.shadowCastingMode = ShadowCastingMode.On;
    }
}
