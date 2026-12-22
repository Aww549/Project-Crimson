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
        BiomeData biome = RunManager.Instance.Biome;
        for (int i = 0; i < numberOfTiles; i++)
        {
            Transform tile = Instantiate(roadPrefab, transform.position, Quaternion.identity).transform;
            if (biome != null) Paint(tile, biome);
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

    // The road is the root of the prefab, and the dashes are its only child.
    private static void Paint(Transform tile, BiomeData biome)
    {
        tile.GetComponent<MeshRenderer>().sharedMaterial = biome.roadMaterial;
        tile.GetChild(0).GetComponent<MeshRenderer>().sharedMaterial = biome.dashMaterial;
    }

    private void Place(Transform tile)
    {
        tile.position = Vector3.forward * nextTileZ;
        tiles.Enqueue(tile);
        nextTileZ += tileLength;
    }
}
