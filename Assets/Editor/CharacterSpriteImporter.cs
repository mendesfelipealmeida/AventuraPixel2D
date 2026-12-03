using System;
using UnityEditor;
using UnityEngine;

internal sealed class CharacterSpriteImporter : AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Sprites/Fox/", StringComparison.Ordinal) &&
            !assetPath.StartsWith("Assets/Sprites/Luna/", StringComparison.Ordinal))
        {
            return;
        }

        var importer = (TextureImporter)assetImporter;
        if (importer.importSettingsMissing)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 16f;
            importer.alphaIsTransparency = true;
        }

        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
    }
}
