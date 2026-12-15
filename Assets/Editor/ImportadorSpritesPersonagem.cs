using System;
using UnityEditor;
using UnityEngine;

internal sealed class ImportadorSpritesPersonagem : AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Sprites/Fox/", StringComparison.Ordinal) &&
            !assetPath.StartsWith("Assets/Sprites/Luna/", StringComparison.Ordinal))
        {
            return;
        }

        var importador = (TextureImporter)assetImporter;
        if (importador.importSettingsMissing)
        {
            importador.textureType = TextureImporterType.Sprite;
            importador.spriteImportMode = SpriteImportMode.Single;
            importador.spritePixelsPerUnit = 16f;
            importador.alphaIsTransparency = true;
        }

        importador.filterMode = FilterMode.Point;
        importador.mipmapEnabled = false;
        importador.textureCompression = TextureImporterCompression.Uncompressed;
    }
}
