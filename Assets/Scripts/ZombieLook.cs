using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Gives a zombie a body from the horde of this stretch every time it spawns, never the same one twice in a row. Only swaps
/// shared meshes, so all of them keep one material, and nothing is allocated after the first of its kind. Filled by ModelArt.
/// </summary>
public class ZombieLook : MonoBehaviour
{
    [SerializeField] private MeshFilter figure;
    [Tooltip("Everyone this zombie can be where its horde has no body for it.")]
    public Mesh[] looks = new Mesh[0];

#if !SWARM_SIM
    // One deck for each kind and number of bodies. Never found by mesh, which would keep every horde in memory. It never
    // touches UnityEngine.Random, which spawns share.
    private static readonly Dictionary<(ZombieArchetype, int), RoadsideDeck> decks = new Dictionary<(ZombieArchetype, int), RoadsideDeck>();

    private ZombieArchetype archetype;
    private Mesh[] bodies;
    private RoadsideDeck deck;

    void Awake()
    {
        archetype = GetComponent<ZombieLogic>().archetype;
    }

    // Runs on every spawn, because zombies are pooled.
    void OnEnable()
    {
        Mesh[] wanted = Bodies();
        if (wanted != bodies)
        {
            bodies = wanted;
            var key = (archetype, bodies.Length);
            if (!decks.TryGetValue(key, out deck)) decks.Add(key, deck = new RoadsideDeck(bodies.Length, bodies.Length));
        }
        figure.sharedMesh = bodies[deck.Next()];
    }

    private Mesh[] Bodies()
    {
        // The pool warms up before the run has started.
        HordeData horde = RunManager.Instance != null ? RunManager.Instance.Horde : null;
        if (horde == null) return looks;
        Mesh[] own = horde.Bodies(archetype);
        return own.Length > 0 ? own : looks;
    }
#endif
}