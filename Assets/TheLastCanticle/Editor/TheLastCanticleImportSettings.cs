using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

/// <summary>
/// FB-B00 import defaults for Assets/TheLastCanticle.
/// Art is smooth hand-painted: PPU 128, Bilinear.
/// Tiled collision tiles stay at tile-size PPU so 1 tile = 1 Unity unit.
/// Sprite slicing is applied only when missing, so reimport does not wipe sheets.
/// </summary>
public class TheLastCanticleImportSettings : AssetPostprocessor
{
    private const string Root = "Assets/TheLastCanticle/";
    private const string ArtRoot = "Assets/TheLastCanticle/Art/";
    private const string TiledRoot = "Assets/TheLastCanticle/TiledMaps/";
    private const string CollisionTileset = "Assets/TheLastCanticle/TiledMaps/first-breach-tileset.png";
    private const string PlayerSheet = "Assets/TheLastCanticle/Art/Player/CrackedPilgrim-M4-Keyframes.png";
    private const string PlayerSheetJson = "Assets/TheLastCanticle/Art/Player/CrackedPilgrim-M4-Keyframes.json";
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

        if (assetPath == PlayerSheet)
        {
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = 512f;
            importer.filterMode = FilterMode.Bilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.maxTextureSize = 4096;
            TextureImporterSettings sheetSettings = new TextureImporterSettings();
            importer.ReadTextureSettings(sheetSettings);
            sheetSettings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            sheetSettings.spritePivot = new Vector2(0.5f, 0f);
            importer.SetTextureSettings(sheetSettings);
            TextureImporterPlatformSettings standalone = importer.GetPlatformTextureSettings("Standalone");
            standalone.maxTextureSize = 4096;
            standalone.overridden = true;
            standalone.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SetPlatformTextureSettings(standalone);
            ApplyPlayerSheetSlice(importer);
            return;
        }

        importer.spritePixelsPerUnit = 128f;
        importer.filterMode = FilterMode.Bilinear;
        importer.wrapMode = TextureWrapMode.Clamp;

        // Only choose Single on first import. Forcing it later destroys manual slicing.
        if (importer.importSettingsMissing
            && (assetPath.StartsWith(ArtRoot) || assetPath.StartsWith(TiledRoot)))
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

        if (assetPath.StartsWith(SfxRoot))
        {
            settings.loadType = AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = AudioCompressionFormat.PCM;
            importer.defaultSampleSettings = settings;
            importer.loadInBackground = false;
        }
    }

    private static void ApplyPlayerSheetSlice(TextureImporter importer)
    {
        string jsonPath = Path.Combine(Directory.GetCurrentDirectory(), PlayerSheetJson.Replace('/', Path.DirectorySeparatorChar));
        if (!File.Exists(jsonPath))
        {
            Debug.LogError("Missing M4 slice JSON: " + PlayerSheetJson);
            return;
        }

        string json = File.ReadAllText(jsonPath);
        MatchCollection frames = Regex.Matches(
            json,
            "\"([^\"]+)\"\\s*:\\s*\\{\\s*\"x\"\\s*:\\s*(\\d+)\\s*,\\s*\"y\"\\s*:\\s*(\\d+)\\s*,\\s*\"w\"\\s*:\\s*(\\d+)\\s*,\\s*\"h\"\\s*:\\s*(\\d+)",
            RegexOptions.Multiline
        );

        if (frames.Count == 0)
        {
            Debug.LogError("M4 slice JSON contained no frames: " + PlayerSheetJson);
            return;
        }

        const int textureHeight = 2048;
        var factory = new SpriteDataProviderFactories();
        factory.Init();
        ISpriteEditorDataProvider dataProvider = factory.GetSpriteEditorDataProviderFromObject(importer);
        if (dataProvider == null)
        {
            Debug.LogError("Could not open sprite data provider for " + PlayerSheet);
            return;
        }

        dataProvider.InitSpriteEditorDataProvider();

        var existingIds = new Dictionary<string, GUID>();
        SpriteRect[] existingRects = dataProvider.GetSpriteRects();
        if (existingRects != null)
        {
            for (int i = 0; i < existingRects.Length; i++)
            {
                if (!string.IsNullOrEmpty(existingRects[i].name))
                {
                    existingIds[existingRects[i].name] = existingRects[i].spriteID;
                }
            }
        }

        var spriteRects = new List<SpriteRect>(frames.Count);
        var nameFileIds = new List<SpriteNameFileIdPair>(frames.Count);
        foreach (Match frame in frames)
        {
            string name = frame.Groups[1].Value;
            int x = int.Parse(frame.Groups[2].Value, CultureInfo.InvariantCulture);
            int yTop = int.Parse(frame.Groups[3].Value, CultureInfo.InvariantCulture);
            int w = int.Parse(frame.Groups[4].Value, CultureInfo.InvariantCulture);
            int h = int.Parse(frame.Groups[5].Value, CultureInfo.InvariantCulture);
            GUID spriteId;
            if (!existingIds.TryGetValue(name, out spriteId))
            {
                spriteId = GUID.Generate();
            }

            spriteRects.Add(new SpriteRect
            {
                name = name,
                spriteID = spriteId,
                rect = new Rect(x, textureHeight - yTop - h, w, h),
                alignment = SpriteAlignment.BottomCenter,
                pivot = new Vector2(0.5f, 0f)
            });
            nameFileIds.Add(new SpriteNameFileIdPair(name, spriteId));
        }

        dataProvider.SetSpriteRects(spriteRects.ToArray());
        ISpriteNameFileIdDataProvider nameFileIdProvider = dataProvider.GetDataProvider<ISpriteNameFileIdDataProvider>();
        if (nameFileIdProvider != null)
        {
            nameFileIdProvider.SetNameFileIdPairs(nameFileIds);
        }

        dataProvider.Apply();
    }
}
