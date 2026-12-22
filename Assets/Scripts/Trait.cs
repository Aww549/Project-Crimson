using UnityEngine;

/// <summary>
/// A ScriptableObject that holds the static data for a single Specialist trait.
/// The asset name is the trait's save id, so renaming an asset breaks existing saves.
/// Live highway modifiers are added in Phase 2.
/// </summary>
[CreateAssetMenu(fileName = "NewTrait", menuName = "Dead Ahead/Trait Data", order = 2)]
public class Trait : ScriptableObject
{
    /// <summary>
    /// The display name of the trait (e.g., "Packrat", "Clumsy").
    /// </summary>
    public string traitName;

    /// <summary>
    /// A short description of the trait's effect for UI tooltips.
    /// </summary>
    [TextArea(2, 4)]
    public string description;
}
