using System;
using UnityEngine;

/// <summary>25 meters of scenery with both sides of the road, as one mesh.</summary>
[Serializable]
public struct RoadsidePiece
{
    public Mesh mesh;
    [Tooltip("May also stand turned around, with its sides swapped. Off if something must stay on one side.")]
    public bool canTurn;
}

/// <summary>How the highway looks from one stage on: ground, divider, fog, light and roadside.</summary>
[Serializable]
public class BiomeLook
{
    [Tooltip("Used from this campaign stage on, until the next look begins.")]
    [Min(1)] public int firstStage = 1;

    [Header("Road")]
    [Tooltip("Built 10 by 10, because the road tile stretches it to 50 meters. Empty keeps the tile's own mesh.")]
    public Mesh groundMesh;
    public Material groundMaterial;
    [Tooltip("Built in meters, 50 long. Empty keeps the painted dashes.")]
    public Mesh dividerMesh;
    public Material dividerMaterial;

    [Header("Fog (also the background color)")]
    public Color fogColor = Color.gray;
    public float fogStart = 75f;
    [Tooltip("Must stay nearer than the Spawner's spawn distance, or spawns will pop into view.")]
    [Range(20f, 135f)] public float fogEnd = 125f;

    [Header("Light")]
    public Color lightColor = Color.white;
    public float lightIntensity = 2f;
    [Tooltip("The first number is how high the sun stands. Low suns throw long shadows.")]
    public Vector3 lightAngles = new Vector3(50f, 330f, 0f);
    public Color ambientColor = Color.gray;
    [Tooltip("The thin light along the tops of shoulders and heads.")]
    public Color rimColor = new Color(0.3f, 0.35f, 0.4f);

    [Header("Roadside")]
    [Tooltip("Shuffled along the road. Empty means an empty road.")]
    public RoadsidePiece[] roadside = new RoadsidePiece[0];
    public Material roadsideMaterial;
    [Tooltip("Length of every piece along Z.")]
    public float roadsideLength = 25f;
}
