using UnityEngine;

/// <summary>Whose horde it is, in the order of the bosses. Each commands five stages.</summary>
public enum Horde { Roadblock, Tanker, Foreman, Siren, Wardens, PatientZero }

/// <summary>The bodies of one boss's horde. Only meshes, so every horde shares one material. Filled by ModelArt.</summary>
public class HordeData : ScriptableObject
{
    public Mesh[] shamblers = new Mesh[0], runners = new Mesh[0], heavies = new Mesh[0];
    [Tooltip("Empty where no Spitter is expected. One that comes anyway keeps the body of its prefab.")]
    public Mesh[] spitters = new Mesh[0];

    public Mesh[] Bodies(ZombieArchetype archetype)
    {
        switch (archetype)
        {
            case ZombieArchetype.Runner: return runners;
            case ZombieArchetype.Heavy: return heavies;
            case ZombieArchetype.Spitter: return spitters;
            default: return shamblers;
        }
    }
}