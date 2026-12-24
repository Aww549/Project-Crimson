// GameInitializer.cs
// This script lives in the Initialization scene (build index 0).
// Its only purpose is to load the MainMenu after the persistent managers
// in this scene have been created.

using UnityEngine;
using UnityEngine.SceneManagement;

public class GameInitializer : MonoBehaviour
{
    private const int MOBILE_FRAME_RATE = 60;

    void Start()
    {
        // This script assumes that GameDataManager, SanctuaryManager, etc.
        // are in the same scene and will be created before this Start() method is called.

#if !SWARM_SIM
        // Phones run at 30 unless told otherwise.
        if (Application.isMobilePlatform) Application.targetFrameRate = MOBILE_FRAME_RATE;
        if (Application.isMobilePlatform) GraphicsPresets.Apply();

        // Immediately load the main menu scene to start the game.
        // In a swarm build, SwarmDriver takes over from here.
        SceneManager.LoadScene("MainMenu");
#endif
    }
}
