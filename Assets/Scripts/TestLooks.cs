using UnityEngine;

/// <summary>
/// Dresses the squad for another Rank and Tier, from a button in About, to judge every look on a phone. Changes only which
/// meshes are shown, and is forgotten when the game closes. Release and swarm builds always show the real ones.
/// </summary>
public static class TestLooks
{
#if (UNITY_EDITOR || DEVELOPMENT_BUILD) && !SWARM_SIM
    private const int RANKS = 4;

    private static int shownRank; // 0 is off.

    public static string Label => shownRank == 0 ? "LOOKS: REAL" : $"LOOKS: RANK {shownRank}, T{Tier(0)}";

    public static void Next() => shownRank = (shownRank + 1) % (RANKS + 1);

    public static int Rank(int real) => shownRank == 0 ? real : shownRank;

    public static int Tier(int real) => shownRank == 0 ? real : Mathf.Min(shownRank, SpecialistRules.TOP_TIER);
#else
    public static int Rank(int real) => real;

    public static int Tier(int real) => real;
#endif
}
