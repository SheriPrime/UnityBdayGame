using UnityEditor;
using UnityEngine;

namespace StormRoofRun
{
    public sealed class StormImports : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/StormRoofRun/Art/") &&
                !assetPath.StartsWith("Assets/_Project/Art/Sprites/StormRoofRun/")) return;
            var t = (TextureImporter)assetImporter;
            t.textureType = TextureImporterType.Sprite;
            t.spriteImportMode = SpriteImportMode.Single;
            t.spritePixelsPerUnit = 16;
            t.textureCompression = TextureImporterCompression.Uncompressed;
            t.filterMode = FilterMode.Point;
            t.mipmapEnabled = false;
            t.wrapMode = TextureWrapMode.Clamp;
            t.alphaIsTransparency = true;
        }
    }
}
