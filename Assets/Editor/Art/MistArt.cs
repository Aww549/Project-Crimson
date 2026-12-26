using UnityEditor;
using UnityEngine;

/// <summary>The materials of the mist: the bank a won run drives into, and the sheets the results come out of.</summary>
public static class MistArt
{
    private const string FOLDER = "Assets/Resources/Mist/";

    [MenuItem("The Last Mile/Art/Generate Mist")]
    public static void Generate()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources/Mist")) AssetDatabase.CreateFolder("Assets/Resources", "Mist");
        Save("Bank", "The Last Mile/Mist Bank");
        Save("Sheet", "The Last Mile/Mist Sheet").SetFloat("_Edge", 0f);
        Save("Rim", "The Last Mile/Mist Sheet").SetFloat("_Edge", 0.085f);
        Material shade = Save("Shade", "The Last Mile/Mist Sheet");
        shade.SetFloat("_Edge", 0f);
        shade.SetFloat("_Fall", 1f);
        AssetDatabase.SaveAssets();
    }

    private static Material Save(string name, string shader)
    {
        string path = FOLDER + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find(shader));
            AssetDatabase.CreateAsset(material, path);
        }
        material.shader = Shader.Find(shader);
        EditorUtility.SetDirty(material);
        return material;
    }
}
