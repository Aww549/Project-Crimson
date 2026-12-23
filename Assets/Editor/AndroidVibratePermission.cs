using System.IO;
using System.Xml;
using UnityEditor.Android;
using UnityEditor.Build;

/// <summary>
/// Puts android.permission.VIBRATE into every Android build. Unity only adds it for its own Handheld.Vibrate, and
/// without it Android refuses HapticsManager. Works on the generated project, so no setting or manifest is kept in Assets.
/// </summary>
public class AndroidVibratePermission : IPostGenerateGradleAndroidProject
{
    private const string ANDROID = "http://schemas.android.com/apk/res/android";
    private const string PERMISSION = "android.permission.VIBRATE";

    public int callbackOrder => 1000; // After anything that might replace the manifest.

    public void OnPostGenerateGradleAndroidProject(string path)
    {
        string manifest = Path.Combine(path, "src", "main", "AndroidManifest.xml");
        if (!File.Exists(manifest)) throw new BuildFailedException($"Cannot add {PERMISSION}: there is no manifest at {manifest}.");
        AddTo(manifest);
    }

    /// <summary>Changes nothing if it is already there.</summary>
    public static void AddTo(string manifestPath)
    {
        var document = new XmlDocument();
        document.Load(manifestPath);
        foreach (XmlElement existing in document.DocumentElement.GetElementsByTagName("uses-permission"))
        {
            if (existing.GetAttribute("name", ANDROID) == PERMISSION) return;
        }

        XmlElement permission = document.CreateElement("uses-permission");
        permission.SetAttribute("name", ANDROID, PERMISSION);
        document.DocumentElement.AppendChild(permission);
        document.Save(manifestPath);
    }
}