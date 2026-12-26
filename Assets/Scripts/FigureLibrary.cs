using System;
using UnityEngine;

/// <summary>
/// The mesh of every person, by Rank, class, Tier and body. There is one asset, in Resources, filled by ModelArt. Only ever
/// swaps shared meshes, so nothing is copied at runtime.
/// </summary>
[CreateAssetMenu(fileName = "FigureLibrary", menuName = "The Last Mile/Figure Library")]
public class FigureLibrary : ScriptableObject
{
    [Serializable]
    public struct RankLooks
    {
        [Tooltip("Everyone who can stand in the squad at this Rank.")]
        public Mesh[] people;
    }

    [Serializable]
    public struct ClassLooks
    {
        public SpecialistClass specialistClass;
        [Tooltip("Tiers 1 to 3.")]
        public Mesh[] men;
        [Tooltip("Tiers 1 to 3.")]
        public Mesh[] women;
    }

    /// <summary>The hero in pieces, for HeroArms. The body has no arms.</summary>
    [Serializable]
    public struct HeroPieces
    {
        public Mesh standing, seated, head, rightUpper, rightLower, leftUpper, leftLower, pistol;
        [Tooltip("The right one, in the space of a standing body.")]
        public Vector3 shoulder;
    }

    private static FigureLibrary instance;

    [Tooltip("Ranks 1 to 4.")]
    public Mesh[] leaderWomen = new Mesh[0];
    [Tooltip("Ranks 1 to 4.")]
    public Mesh[] leaderMen = new Mesh[0];
    [Tooltip("Ranks 1 to 4.")]
    public HeroPieces[] heroWomen = new HeroPieces[0], heroMen = new HeroPieces[0];
    [Tooltip("What the pieces are painted with. It takes no steps of its own.")]
    public Material heroMaterial;
    [Tooltip("Ranks 1 to 4.")]
    public RankLooks[] riflemen = new RankLooks[0];
    public ClassLooks[] specialists = new ClassLooks[0];
    public Mesh strandedMan;
    public Mesh strandedWoman;

    public static FigureLibrary Instance
    {
        get
        {
            if (instance == null) instance = Resources.Load<FigureLibrary>("FigureLibrary");
            return instance;
        }
    }

    public Mesh Leader(int rank, bool isFemale)
    {
        Mesh[] ranks = isFemale ? leaderWomen : leaderMen;
        return ranks[Mathf.Clamp(rank, 1, ranks.Length) - 1];
    }

    /// <summary>The same person in pieces.</summary>
    public HeroPieces Hero(int rank, bool isFemale)
    {
        HeroPieces[] ranks = isFemale ? heroWomen : heroMen;
        return ranks[Mathf.Clamp(rank, 1, ranks.Length) - 1];
    }

    /// <summary>Who stands at this place of the formation. Never the same person beside, in front of or behind them.</summary>
    public Mesh Rifleman(int rank, int row, int column)
    {
        Mesh[] people = riflemen[Mathf.Clamp(rank, 1, riflemen.Length) - 1].people;
        return people[(column + row * 2) % people.Length];
    }

    public Mesh Specialist(SpecialistClass specialistClass, int tier, bool isFemale)
    {
        foreach (ClassLooks looks in specialists)
        {
            if (looks.specialistClass != specialistClass) continue;
            Mesh[] tiers = isFemale ? looks.women : looks.men;
            return tiers[Mathf.Clamp(tier, 1, tiers.Length) - 1];
        }
        return null;
    }

    public Mesh Stranded(bool isFemale) => isFemale ? strandedWoman : strandedMan;
}
