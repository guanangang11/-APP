using UnityEditor;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Import settings for the project's own procedurally generated
    /// Hall art (Assets/Resources/Art/Hall) and tile art
    /// (Assets/Resources/Art/Tiles). Runs on import in the editor and
    /// in CI, so no hand-written .meta files are needed: the first import
    /// creates correct ones. UI art becomes Sprites (with 9-slice borders so
    /// buttons keep crisp rounded corners at any size); the floor and sky
    /// stay plain textures for 3D materials. Tile faces become Sprites with
    /// no border (they are shown whole, not sliced); the tile side/top
    /// strips stay plain textures for 3D materials.</summary>
    public class HallArtPostprocessor : AssetPostprocessor
    {
        private const string HallArtDir = "Assets/Resources/Art/Hall/";
        private const string TileArtDir = "Assets/Resources/Art/Tiles/";

        void OnPreprocessTexture()
        {
            if (assetPath.StartsWith(TileArtDir))
            {
                var ti = (TextureImporter)assetImporter;
                string file = System.IO.Path.GetFileNameWithoutExtension(assetPath);
                if (file == "tile_side" || file == "tile_top")
                {
                    ti.textureType = TextureImporterType.Default;
                    ti.sRGBTexture = true;
                    ti.mipmapEnabled = true;
                    ti.wrapMode = TextureWrapMode.Repeat;
                    ti.filterMode = FilterMode.Bilinear;
                    return;
                }
                // Tile faces and back: whole Sprites, no 9-slice border.
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.spritePixelsPerUnit = 100;
                ti.spritePivot = new Vector2(0.5f, 0.5f);
                ti.sRGBTexture = true;
                ti.mipmapEnabled = false;
                ti.wrapMode = TextureWrapMode.Clamp;
                ti.filterMode = FilterMode.Bilinear;
                ti.alphaIsTransparency = true;
                ti.spriteBorder = Vector4.zero;
                return;
            }
            if (!assetPath.StartsWith(HallArtDir)) return;
            var ti = (TextureImporter)assetImporter;
            string file = System.IO.Path.GetFileNameWithoutExtension(assetPath);

            if (file == "marble_floor" || file == "hall_sky")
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

            // 9-slice borders (left, bottom, right, top) keep rounded corners
            // intact when a button is stretched to a different size.
            if (file.StartsWith("btn_card_") || file.StartsWith("card_")) ti.spriteBorder = new Vector4(40, 40, 40, 40);
            else if (file.StartsWith("btn_")) ti.spriteBorder = new Vector4(30, 30, 30, 30);
            else if (file == "panel_bg") ti.spriteBorder = new Vector4(68, 68, 68, 68);
            else if (file == "panel_head") ti.spriteBorder = new Vector4(24, 24, 24, 24);
            else ti.spriteBorder = Vector4.zero;
        }
    }
}
