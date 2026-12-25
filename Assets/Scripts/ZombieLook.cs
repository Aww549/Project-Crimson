using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Gives a zombie another body every time it spawns, never the same one twice in a row. Only swaps shared meshes, so all of
/// them keep one material, and nothing is allocated after the first of its kind. Filled by ModelArt.
/// </summary>
public class ZombieLook : MonoBehaviour
{
    [SerializeField] private MeshFilter figure;
    [Tooltip("Everyone this zombie can be.")]
    public Mesh[] looks = new Mesh[0];

#if !SWARM_SIM
    // One deck for each kind, found by its first mesh. It never touches UnityEngine.Random, which spawns share.
    private static readonly Dictionary<Mesh, RoadsideDeck> decks = new Dictionary<Mesh, RoadsideDeck>();

    private RoadsideDeck deck;

    // Runs on every spawn, because zombies are pooled.
    void OnEnable()
    {
        if (deck == null && !decks.TryGetValue(looks[0], out deck)) decks.Add(looks[0], deck = new RoadsideDeck(looks.Length, looks.Length));
        figure.sharedMesh = looks[deck.Next()];
    }
#endif
}
