using UnityEngine;

/// <summary>One stretch of the campaign, and how it looks from stage to stage.</summary>
[CreateAssetMenu(fileName = "Biome_New", menuName = "The Last Mile/Biome")]
public class BiomeData : ScriptableObject
{
    public string locationName = "New Location";
    [Min(1)] public int locationNumber = 1;

    [Tooltip("Who comes at the squad here. Only a name, so the bodies of a horde load with a run and not with the campaign.")]
    public Horde horde;

    [Tooltip("In order of their first stage.")]
    public BiomeLook[] looks = new BiomeLook[0];
    [Tooltip("Endless looks like this campaign stage.")]
    [Min(1)] public int endlessStage = 1;

    /// <summary>The look of a campaign stage, or of Endless for stage 0.</summary>
    public BiomeLook Look(int stageNumber)
    {
        if (stageNumber <= 0) stageNumber = endlessStage;
        BiomeLook found = looks[0];
        foreach (BiomeLook look in looks)
        {
            if (look.firstStage <= stageNumber) found = look;
        }
        return found;
    }
}
