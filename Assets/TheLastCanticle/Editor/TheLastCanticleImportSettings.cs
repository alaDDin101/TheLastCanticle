using UnityEditor;
using UnityEngine;

/// <summary>
/// FB-B00 import defaults for Assets/TheLastCanticle.
/// Art is smooth hand-painted: PPU 128, Bilinear.
/// Tiled collision tiles stay at tile-size PPU so 1 tile = 1 Unity unit.
/// </summary>
public class TheLastCanticleImportSettings : AssetPostprocessor
{
    private const string Root = "Assets/TheLastCanticle/";
    private const string ArtRoot = "Assets/TheLastCanticle/Art/";
    private const string TiledRoot = "Assets/TheLastCanticle/TiledMaps/";
    private const string CollisionTileset = "Assets/TheLastCanticle/TiledMaps/first-breach-tileset.png";
    private const string MusicRoot = "Assets/TheLastCanticle/Audio/Music/";
    private const string AmbienceRoot = "Assets/TheLastCanticle/Audio/Ambience/";
    private const string SfxRoot = "Assets/TheLastCanticle/Audio/SFX/";

    public override int GetPostprocessOrder()
    {
        // Run after SuperTiled2Unity's first-import texture defaults.
        return 1000;
    }

    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(Root))
        {
            return;
        }

        var importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.textureCompression = TextureImporterCompression.Uncompressed;

        if (assetPath == CollisionTileset)
        {
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = 32f;
            importer.filterMode = FilterMode.Point;
            importer.wrapMode = TextureWrapMode.Clamp;
            return;
        }

        importer.spritePixelsPerUnit = 128f;
        importer.filterMode = FilterMode.Bilinear;
        importer.wrapMode = TextureWrapMode.Clamp;

        if (assetPath.StartsWith(ArtRoot) || assetPath.StartsWith(TiledRoot))
        {
            importer.spriteImportMode = SpriteImportMode.Single;
        }
    }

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

        if (assetPath.StartsWith(SfxRoot) || assetPath.StartsWith("Assets/TheLastCanticle/Docs/06-Audio/"))
        {
            settings.loadType = AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = AudioCompressionFormat.PCM;
            importer.defaultSampleSettings = settings;
            importer.loadInBackground = false;
        }
    }
}
