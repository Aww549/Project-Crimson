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
    // One deck for each kind, found by its first mesh. It never touches UnityEngine.Random, which spawns share.
    private static readonly Dictionary<Mesh, RoadsideDeck> decks = new Dictionary<Mesh, RoadsideDeck>();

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
            if (!decks.TryGetValue(bodies[0], out deck)) decks.Add(bodies[0], deck = new RoadsideDeck(bodies.Length, bodies.Length));
        }
        figure.sharedMesh = bodies[deck.Next()];
    }

    private Mesh[] Bodies()
    {
        // The pool warms up before the run has started.
        BiomeData biome = RunManager.Instance != null ? RunManager.Instance.Biome : null;
        if (biome == null || biome.horde == null) return looks;
        Mesh[] own = biome.horde.Bodies(archetype);
        return own.Length > 0 ? own : looks;
    }
#endif
}