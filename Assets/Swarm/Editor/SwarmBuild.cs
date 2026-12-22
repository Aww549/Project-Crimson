using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Builds the headless playtest player that Tools/RunSwarm.ps1 runs. SWARM_SIM is only defined for this one build,
/// so it never reaches the Editor, the Player Settings or a release build.
/// </summary>
public static class SwarmBuild
{
    private const string PLAYER = "Builds/Swarm/Swarm.exe";
    private static readonly string[] SCENES = { "Assets/Scenes/Initialization.unity", "Assets/Scenes/SampleScene.unity" };

    // Unity rewrites some of these files whenever it builds a player.
    private static readonly string[] SETTINGS_FOLDERS = { "ProjectSettings", "Assets/Settings" };

    /// <summary>Also for the command line: -executeMethod SwarmBuild.Build. Throws if the build fails.</summary>
    [MenuItem("The Last Mile/Swarm/Build Player")]
    public static void Build()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.StandaloneWindows64)
        {
            throw new BuildFailedException("Swarm build: switch the active platform to Windows first. Building from another one would reimport the project.");
        }

        if (EditorApplication.isCompiling || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            throw new BuildFailedException("Swarm build: wait until Unity has finished compiling and Play Mode is off.");
        }

        Dictionary<string, byte[]> settings = ReadSettings();
        DateTime startTime = DateTime.Now;
        BuildReport report;
        try
        {
            report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = SCENES,
                locationPathName = PLAYER,
                target = BuildTarget.StandaloneWindows64,
                targetGroup = BuildTargetGroup.Standalone,
                extraScriptingDefines = new[] { "SWARM_SIM" }
            });
        }
        finally
        {
            RestoreSettings(settings);
        }

        if (report.summary.result != BuildResult.Succeeded) throw new BuildFailedException($"Swarm build: {report.summary.result}.");
        // Unity leaves unchanged files alone, so RunSwarm.ps1 could not tell from them how old the build is.
        File.SetLastWriteTime(PLAYER, startTime);
        Debug.Log($"Swarm player built in {report.summary.totalTime.TotalSeconds:0} seconds: {PLAYER}");
    }

    private static Dictionary<string, byte[]> ReadSettings()
    {
        // Anything the user has changed but not saved yet belongs in the copy.
        AssetDatabase.SaveAssets();

        var files = new Dictionary<string, byte[]>();
        foreach (string folder in SETTINGS_FOLDERS)
        {
            foreach (string path in Directory.GetFiles(folder, "*", SearchOption.AllDirectories)) files.Add(path, File.ReadAllBytes(path));
        }
        return files;
    }

    private static void RestoreSettings(Dictionary<string, byte[]> files)
    {
        // First, so nothing the build left unsaved can overwrite the restored files later.
        AssetDatabase.SaveAssets();

        foreach (KeyValuePair<string, byte[]> file in files)
        {
            if (File.Exists(file.Key) && File.ReadAllBytes(file.Key).AsSpan().SequenceEqual(file.Value)) continue;
            File.WriteAllBytes(file.Key, file.Value);
        }
        AssetDatabase.Refresh();
    }
}
