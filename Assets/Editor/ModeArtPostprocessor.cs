using UnityEditor;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Import settings for the project's own procedurally generated
    /// mode-select art (Assets/Resources/Art/Mode). Runs on import in the
    /// editor and in CI, so no hand-written .meta files are needed: the
    /// first import creates correct ones. Mode cards and the panel become
    /// Sprites with a 40px 9-slice border so rounded corners stay crisp at
    /// any size; buttons get a 30px border; icons, badges, tags and decor
    /// are borderless Sprites shown whole; the full-screen backdrop stays
    /// a plain texture for a 3D / UI quad.
    /// NOTE: ti/file are declared once at the top of OnPreprocessTexture
    /// and reused below. Redeclaring them inside a nested block triggers
    /// CS0136 (a local cannot be declared where the same name is used in
    /// an enclosing scope) - that exact bug broke builds 47323278936,
    /// 47323369207 and 47323467951 in HallArtPostprocessor.cs.</summary>
    public class ModeArtPostprocessor : AssetPostprocessor
    {
        private const string ModeArtDir = "Assets/Resources/Art/Mode/";

        void OnPreprocessTexture()
        {
            var ti = (TextureImporter)assetImporter;
            string file = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            if (!assetPath.StartsWith(ModeArtDir)) return;

            // Full-screen backdrop: plain texture, not a Sprite.
            if (file == "mode_bg")
            {
                ti.textureType = TextureImporterType.Default;
                ti.sRGBTexture = true;
                ti.mipmapEnabled = true;
                ti.wrapMode = TextureWrapMode.Clamp;
                ti.filterMode = FilterMode.Bilinear;
                return;
            }

            // Everything else is a Sprite.
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 100;
            ti.spritePivot = new Vector2(0.5f, 0.5f);
            ti.sRGBTexture = true;
            ti.mipmapEnabled = false;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.filterMode = FilterMode.Bilinear;
            ti.alphaIsTransparency = true;

            // 9-slice borders (left, bottom, right, top) keep rounded
            // corners intact when a card / panel / button is stretched.
            // The thin header strip is borderless (a 40px border would
            // eat half of its 96px height).
            if (file == "mode_panel_head") ti.spriteBorder = Vector4.zero;
            else if (file.StartsWith("mode_")) ti.spriteBorder = new Vector4(40, 40, 40, 40);
            else if (file.StartsWith("btn_")) ti.spriteBorder = new Vector4(30, 30, 30, 30);
            else ti.spriteBorder = Vector4.zero;
        }
    }
}
