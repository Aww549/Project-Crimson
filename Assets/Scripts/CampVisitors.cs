using UnityEngine;

/// <summary>
/// What happens in the camp for whoever stays a while, one thing at a time with long pauses: somebody waters the plants, or a
/// zombie shuffles past outside and never gets in. The guard keeps watch, and follows it with their eyes.
/// </summary>
public class CampVisitors : MonoBehaviour
{
    private const float FIRST = 7f, SHORTEST = 18f, LONGEST = 38f;
    private const float GUARD_TURN = 38f, WATCH = 46f; // Degrees per second, and how far they look to both sides.

    [Tooltip("Empty at Rank 1: nothing grows there yet.")]
    [SerializeField] private CampWalker gardener;
    [SerializeField] private CampWalker zombie;
    [Tooltip("Empty at Rank 1.")]
    [SerializeField] private Transform guard;

    private float nextVisit, nextLook, guardYaw;
    private bool wasZombie;

    void Start()
    {
        nextVisit = Time.time + FIRST;
    }

    void Update()
    {
        bool isZombieOut = zombie.IsOut, isBusy = isZombieOut || gardener != null && gardener.IsOut;
        if (isBusy) nextVisit = Time.time + CampDice.Range(SHORTEST, LONGEST);
        else if (Time.time >= nextVisit)
        {
            // Never the same twice, as long as there is something else.
            wasZombie = gardener == null || !wasZombie;
            (wasZombie ? zombie : gardener).Go();
        }
        if (guard != null) Watch(isZombieOut);
    }

    private void Watch(bool isZombieOut)
    {
        if (isZombieOut)
        {
            Vector3 way = zombie.transform.localPosition - guard.localPosition;
            guardYaw = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
            nextLook = Time.time + 2f;
        }
        else if (Time.time >= nextLook)
        {
            // Along the road, and now and then a look back into the camp.
            nextLook = Time.time + CampDice.Range(4f, 10f);
            guardYaw = CampDice.Chance(0.25f) ? CampDice.Range(150f, 210f) : CampDice.Range(-WATCH, WATCH);
        }
        guard.localRotation = Quaternion.RotateTowards(guard.localRotation, Quaternion.Euler(0f, guardYaw, 0f), GUARD_TURN * Time.deltaTime);
    }
}
