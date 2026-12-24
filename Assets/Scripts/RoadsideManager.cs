using UnityEngine;

/// <summary>
/// Keeps scenery along both shoulders. A few fixed slots move from behind the camera to the front, and each time show the
/// next piece of a shuffled deck. Purely for show: there are no colliders, and a swarm build never makes any of it.
/// </summary>
public class RoadsideManager : MonoBehaviour
{
    [SerializeField] private Transform squad;
    [Tooltip("How far behind the squad a piece must end before it is reused. Must be behind the camera.")]
    [SerializeField] private float recycleDistance = 15f;

#if !SWARM_SIM
    private static readonly Quaternion TURNED = Quaternion.Euler(0f, 180f, 0f);

    private BiomeLook look;
    private RoadsideDeck deck;
    private MeshFilter[] slots; // Used as a ring.
    private int rearmost;
    private float nextZ;

    void Start()
    {
        look = RunManager.Instance.Look;
        if (look == null || look.roadside.Length == 0)
        {
            enabled = false;
            return;
        }

        deck = new RoadsideDeck(look.roadside.Length, RunManager.Instance.StageNumber);
        nextZ = squad.position.z - recycleDistance + look.roadsideLength * 0.5f;
        // Enough to reach the end of the fog, and one more for the piece that is being left behind.
        slots = new MeshFilter[Mathf.CeilToInt((look.fogEnd + recycleDistance) / look.roadsideLength) + 1];
        for (int i = 0; i < slots.Length; i++)
        {
            var slot = new GameObject("Roadside");
            slot.transform.SetParent(transform, false);
            slots[i] = slot.AddComponent<MeshFilter>();
            slot.AddComponent<MeshRenderer>().sharedMaterial = look.roadsideMaterial;
            Place(slots[i]);
        }
    }

    void Update()
    {
        if (slots[rearmost].transform.position.z + look.roadsideLength * 0.5f >= squad.position.z - recycleDistance) return;
        Place(slots[rearmost]);
        rearmost = (rearmost + 1) % slots.Length;
    }

    private void Place(MeshFilter slot)
    {
        RoadsidePiece piece = look.roadside[deck.Next()];
        slot.sharedMesh = piece.mesh;
        slot.transform.SetPositionAndRotation(Vector3.forward * nextZ, piece.canTurn && deck.FlipCoin() ? TURNED : Quaternion.identity);
        nextZ += look.roadsideLength;
    }
#endif
}
