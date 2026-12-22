using UnityEngine;

/// <summary>Append only: archetype assets store these as numbers.</summary>
public enum SpecialistClass { Sniper, Engineer, Grenadier }

/// <summary>
/// One Specialist class: how it looks and how it fights.
/// The asset name is saved in Survivor.archetypeName, so renaming an asset breaks existing saves.
/// </summary>
[CreateAssetMenu(fileName = "NewSpecialist", menuName = "The Last Mile/Specialist Archetype")]
public class SurvivorArchetype : ScriptableObject
{
    [Header("Identity")]
    public string archetypeName;
    [Tooltip("One short line for the roster card.")]
    [TextArea(2, 4)]
    public string description;
    public SpecialistClass specialistClass;
    [Tooltip("Stands with the squad. Its origin is at its feet.")]
    public GameObject visualPrefab;
    public Color cardColor = Color.white;

    [Header("Combat")]
    [Min(0.1f)] public float cooldown = 1f;
    [Tooltip("How far up the road it can reach.")]
    public float range = 30f;
    [Tooltip("Damage for tiers 1 to 3, as a multiple of the squad's current bullet damage.")]
    public float[] damageByTier = { 1f, 1f, 1f };

    [Header("Shots")]
    [Tooltip("Unused by the Grenadier, like everything below.")]
    public Material tracerMaterial;
    [Min(0.01f)] public float tracerWidth = 0.18f;
    public SoundId shotSound = SoundId.SniperShot;

    public float DamageForTier(int tier) => damageByTier[Mathf.Clamp(tier, 1, damageByTier.Length) - 1];
}
