using UnityEditor;
using UnityEngine;

/// <summary>
/// Import settings for new files under Assets/Audio: music streams, sound effects are small and ready at once.
/// Only applies the first time, so changes made in the Inspector afterwards are kept.
/// </summary>
public class AudioImportRules : AssetPostprocessor
{
    private const string ROOT = "Assets/Audio/";
    private const string MUSIC_FOLDER = "/Music/";
    private const float MUSIC_QUALITY = 0.5f;

    void OnPreprocessAudio()
    {
        if (!assetPath.StartsWith(ROOT) || !assetImporter.importSettingsMissing) return;

        var importer = (AudioImporter)assetImporter;
        bool isMusic = assetPath.Contains(MUSIC_FOLDER);
        AudioImporterSampleSettings settings = importer.defaultSampleSettings;
        settings.loadType = isMusic ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
        settings.compressionFormat = isMusic ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.ADPCM;
        if (isMusic) settings.quality = MUSIC_QUALITY;
        importer.defaultSampleSettings = settings;
        importer.forceToMono = !isMusic;
    }
}
