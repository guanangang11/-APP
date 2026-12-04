using UnityEditor;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Import settings for the project's own procedurally generated
    /// table art (Assets/Resources/Art/Table). Runs on import in the editor
    /// and in CI, so no hand-written .meta files are needed: the first
    /// import creates correct ones. Felt / wood stay plain textures with
    /// Repeat wrap for 3D materials; everything else becomes a Sprite.
    /// Round buttons and rings keep a zero border (full-bleed circles);
    /// panels and chat bubbles get 9-slice borders.</summary>
    public class TableArtPostprocessor : AssetPostprocessor
    {
        private const string TableArtDir = "Assets/Resources/Art/Table/";

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(TableArtDir)) return;
            var ti = (TextureImporter)assetImporter;
            string file = System.IO.Path.GetFileNameWithoutExtension(assetPath);

            if (file == "felt_green" || file == "felt_dark"
                || file == "wood_frame" || file == "wood_frame_dark")
            {
                ti.textureType = TextureImporterType.Default;
                ti.sRGBTexture = true;
                ti.mipmapEnabled = true;
                ti.wrapMode = TextureWrapMode.Repeat;
                ti.filterMode = FilterMode.Bilinear;
                return;
            }

            // UI sprites.
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 100;
            ti.spritePivot = new Vector2(0.5f, 0.5f);
            ti.sRGBTexture = true;
            ti.mipmapEnabled = false;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.filterMode = FilterMode.Bilinear;
            ti.alphaIsTransparency = true;

            // 9-slice borders (left, bottom, right, top). Circles and
            // rings stay borderless so they are never stretched.
            if (file == "settle_panel") ti.spriteBorder = new Vector4(40, 40, 40, 40);
            else if (file == "settle_head") ti.spriteBorder = new Vector4(24, 24, 24, 24);
            else if (file.StartsWith("chat_bubble")) ti.spriteBorder = new Vector4(36, 36, 36, 36);
            else ti.spriteBorder = Vector4.zero;
        }
    }
}
