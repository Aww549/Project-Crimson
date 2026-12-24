/// <summary>
/// Deals roadside pieces in a random order that is the same for every seed. A piece only comes back once half of the
/// others have been dealt. Has its own randomness, because spawns share UnityEngine.Random. Dealing allocates nothing.
/// </summary>
public class RoadsideDeck
{
    private readonly System.Random random;
    private readonly int[] order; // Longest unseen first.

    public RoadsideDeck(int count, int seed)
    {
        random = new System.Random(seed);
        order = new int[count];
        for (int i = 0; i < count; i++) order[i] = i;
    }

    public int Next()
    {
        int resting = order.Length / 2;
        int place = random.Next(order.Length - resting), dealt = order[place];
        for (int i = place; i < order.Length - 1; i++) order[i] = order[i + 1];
        order[order.Length - 1] = dealt;
        return dealt;
    }

    public bool FlipCoin() => random.Next(2) == 0;
}
