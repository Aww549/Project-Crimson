/// <summary>
/// Chance for everything in the camp that is only for show. Has its own dice, so nothing here can ever change what the rules
/// roll with UnityEngine.Random.
/// </summary>
public static class CampDice
{
    private static readonly System.Random random = new System.Random();

    public static float Range(float from, float to) => from + (to - from) * (float)random.NextDouble();

    /// <summary>From 0 up to, but not including, the count.</summary>
    public static int Pick(int count) => random.Next(count);

    public static bool Chance(float share) => random.NextDouble() < share;
}
