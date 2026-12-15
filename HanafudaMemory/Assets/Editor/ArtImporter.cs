using UnityEditor;
using UnityEngine;

namespace Hanafuda.EditorTools
{
    /// <summary>札と背景の画像を UI 用のスプライトとして取り込む。</summary>
    public sealed class ArtImporter : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Resources/Cards/") &&
                !assetPath.StartsWith("Assets/Resources/Textures/")) return;

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = true;
            importer.filterMode = FilterMode.Trilinear;
            importer.anisoLevel = 4;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.maxTextureSize = 2048;
            importer.textureCompression = TextureImporterCompression.Uncompressed;

            switch (System.IO.Path.GetFileNameWithoutExtension(assetPath))
            {
                case "washi_panel":
                case "wood_panel": importer.spriteBorder = Vector4.one * 20; break;
                case "wood_button": importer.spriteBorder = Vector4.one * 18; break;
                case "shadow": importer.spriteBorder = Vector4.one * 40; break;
            }
        }

        // 取り込み設定を変えたら番号を上げる（既存の画像も取り込み直される）
        public override uint GetVersion() => 1;
    }
}
