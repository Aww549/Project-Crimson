using System;
using UnityEngine;

/// <summary>Everything a visual can be tinted for. Append only: the palette stores these as numbers.</summary>
public enum FlashState { None, Hit, Lunge, Hurt, Immune, GateLocked, RescueLocked, RescueLost, Vulnerable, Barricaded, Channeling, HitWalking, HitBoss }

/// <summary>
/// The authored materials behind every flash and tint, and those of the blood and sparks. There is one asset, in
/// Resources. Nothing ever copies or changes these materials at runtime.
/// </summary>
[CreateAssetMenu(fileName = "FlashPalette", menuName = "The Last Mile/Flash Palette")]
public class FlashPalette : ScriptableObject
{
    [Serializable]
    private struct Entry
    {
        public FlashState state;
        public Material material;
        [Tooltip("Used with Reduced Flashes. Empty means the same one.")]
        public Material softMaterial;
    }

    private static FlashPalette instance;

    [SerializeField] private Entry[] entries = new Entry[0];
    [Header("Particles")]
    public Material bloodMaterial;
    public Material sparkMaterial;
    [Tooltip("The squad's shield, and the cells it breaks into.")]
    public Material shieldMaterial;
    [Tooltip("What it breaks into. Takes its color from the particles.")]
    public Material shieldPieceMaterial;
    public Mesh shieldCell;
    [Header("Gates, built by GateArt")]
    public Material gateMaterial;
    public Mesh[] plankDebris = new Mesh[0];
    public Mesh[] panelDebris = new Mesh[0];
    public Mesh[] boltDebris = new Mesh[0];
    public VaultWreck vaultWreck;

    public static FlashPalette Instance
    {
        get
        {
            if (instance == null) instance = Resources.Load<FlashPalette>("FlashPalette");
            return instance;
        }
    }

    public Material MaterialFor(FlashState state, bool isReduced)
    {
        foreach (Entry entry in entries)
        {
            if (entry.state != state) continue;
            return isReduced && entry.softMaterial != null ? entry.softMaterial : entry.material;
        }
        return null;
    }
}
