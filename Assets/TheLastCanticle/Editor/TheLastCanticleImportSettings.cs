using UnityEditor;
using UnityEngine;

/// <summary>
/// Import defaults for remaining Assets/TheLastCanticle audio.
/// </summary>
public class TheLastCanticleImportSettings : AssetPostprocessor
{
    private const string Root = "Assets/TheLastCanticle/";
    private const string MusicRoot = "Assets/TheLastCanticle/Audio/Music/";
    private const string AmbienceRoot = "Assets/TheLastCanticle/Audio/Ambience/";
    private const string SfxRoot = "Assets/TheLastCanticle/Audio/SFX/";

    private void OnPreprocessAudio()
    {
        if (!assetPath.StartsWith(Root))
        {
            return;
        }

        var importer = (AudioImporter)assetImporter;
        var settings = importer.defaultSampleSettings;

        if (assetPath.StartsWith(MusicRoot) || assetPath.StartsWith(AmbienceRoot))
        {
            settings.loadType = AudioClipLoadType.Streaming;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            importer.defaultSampleSettings = settings;
            importer.loadInBackground = true;
            importer.ambisonic = false;
            return;
        }

        if (assetPath.StartsWith(SfxRoot))
        {
            settings.loadType = AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = AudioCompressionFormat.PCM;
            importer.defaultSampleSettings = settings;
            importer.loadInBackground = false;
        }
    }
}
