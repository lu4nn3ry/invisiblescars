using UnityEngine;
using UnityEditor;

public class TextureImportFixer : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        // Configurar import settings para sprites GUI
        if (assetPath.Contains("Resources/GUI") || assetPath.Contains("Resources/Images"))
        {
            TextureImporter textureImporter = (TextureImporter)assetImporter;
            textureImporter.textureType = TextureImporterType.Sprite;
            textureImporter.spriteImportMode = SpriteImportMode.Single;
            textureImporter.spritePixelsPerUnit = 100;
            textureImporter.filterMode = FilterMode.Bilinear;
            textureImporter.maxTextureSize = 4096;
            textureImporter.textureCompression = TextureImporterCompression.Uncompressed;
            textureImporter.mipmapEnabled = false;
            
            Debug.Log($"✓ Configurado sprite: {assetPath}");
        }
    }
}
