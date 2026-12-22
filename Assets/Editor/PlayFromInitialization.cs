using UnityEditor;
using UnityEditor.SceneManagement;

/// <summary>
/// Makes the Play button always boot through Initialization, whichever scene is open.
/// Without it the save manager never loads, so runs pay nothing and Sanctuary is empty.
/// </summary>
[InitializeOnLoad]
public static class PlayFromInitialization
{
    private const string BOOT_SCENE = "Assets/Scenes/Initialization.unity";

    static PlayFromInitialization()
    {
        // On a cold start the asset may not be loadable yet, so try again once the Editor is running.
        if (!TrySetBootScene()) EditorApplication.delayCall += () => TrySetBootScene();
    }

    private static bool TrySetBootScene()
    {
        var bootScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(BOOT_SCENE);
        if (bootScene == null) return false;

        EditorSceneManager.playModeStartScene = bootScene;
        return true;
    }
}
