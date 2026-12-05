using UnityEditor;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Import settings for the project's own procedurally
    /// generated prop / gift art (Assets/Resources/Art/Props): currency
    /// icons, gifts, function cards and table-interaction items. Runs on
    /// import in the editor and in CI, so no hand-written .meta files are
    /// needed. All prop art becomes borderless Sprites shown whole, with
    /// alpha treated as transparency (they are RGBA icons with a soft
    /// glow and ground shadow, drawn on top of arbitrary panel
    /// backgrounds), because PropsArt loads them with
    /// Resources.Load&lt;Sprite&gt;.
    /// NOTE: ti/file are declared once at the top of OnPreprocessTexture
    /// and reused below. Redeclaring them inside a nested block triggers
    /// CS0136 (a local cannot be declared where the same name is used in
    /// an enclosing scope) - that exact bug broke earlier builds in
    /// HallArtPostprocessor.cs.</summary>
    public class PropsArtPostprocessor : AssetPostprocessor
    {
        private const string PropsArtDir = "Assets/Resources/Art/Props/";

        void OnPreprocessTexture()
        {
            var ti = (TextureImporter)assetImporter;
            string file = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            if (!assetPath.StartsWith(PropsArtDir)) return;
            ApplyPlatformSettings(ti);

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
        }

        // Platform texture settings: explicit per-directory override so
        // this art keeps ASTC 6x6 compression on Android and iOS in its
        // own right, instead of relying on HallArtPostprocessor's
        // unconditional platform pass over every texture. Prop art is
        // small (512x512), so the cap is 1024 and nothing is
        // downscaled. ASTC 6x6 covers RGB and RGBA on both platforms;
        // Standalone keeps the defaults.
        private static void ApplyPlatformSettings(TextureImporter ti)
        {
            string[] platforms = { "Android", "iPhone" };
            for (int i = 0; i < platforms.Length; i++)
            {
                var ps = ti.GetPlatformTextureSettings(platforms[i]);
                ps.overridden = true;
                ps.maxTextureSize = 1024;
                ps.format = TextureImporterFormat.ASTC_6x6;
                ti.SetPlatformTextureSettings(ps);
            }
        }
    }
}
