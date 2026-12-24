using System.Collections.Generic;
using UnityEngine;

/// <summary>Keeps road under the squad by moving tiles from behind the camera to the front.</summary>
public class RoadManager : MonoBehaviour
{
    [Header("References")]
    public GameObject roadPrefab;
    public Transform playerTransform;

    [Header("Road Settings")]
    [Tooltip("Together the tiles must reach past the end of the fog.")]
    public int numberOfTiles = 5;
    [Tooltip("Length of the road prefab along Z.")]
    public float tileLength = 50f;
    [Tooltip("How far behind the squad a tile must end before it is reused. Must be behind the camera.")]
    public float recycleDistance = 15f;

    // Oldest (rearmost) tile first. Tiles are positioned by their center.
    private readonly Queue<Transform> tiles = new Queue<Transform>();
    private float nextTileZ;

    void Start()
    {
        BiomeLook look = RunManager.Instance.Look;
        for (int i = 0; i < numberOfTiles; i++)
        {
            Transform tile = Instantiate(roadPrefab, transform.position, Quaternion.identity).transform;
            if (look != null) Dress(tile, look);
            Place(tile);
        }
    }

    void Update()
    {
        float rearTileEnd = tiles.Peek().position.z + tileLength * 0.5f;
        if (rearTileEnd < playerTransform.position.z - recycleDistance)
        {
            Place(tiles.Dequeue());
        }
    }

    /// <summary>
    /// Gives a road tile its ground and divider. The road is the root of the prefab, and the divider its only child.
    /// The collider has a mesh of its own, so nothing here changes what anyone walks on.
    /// </summary>
    public static void Dress(Transform tile, BiomeLook look)
    {
        Show(tile, look.groundMesh, look.groundMaterial);
        Show(tile.GetChild(0), look.dividerMesh, look.dividerMaterial);
    }

    private static void Show(Transform part, Mesh mesh, Material material)
    {
        if (mesh != null) part.GetComponent<MeshFilter>().sharedMesh = mesh;
        part.GetComponent<MeshRenderer>().sharedMaterial = material;
    }

    private void Place(Transform tile)
    {
        tile.position = Vector3.forward * nextTileZ;
        tiles.Enqueue(tile);
        nextTileZ += tileLength;
    }
}
