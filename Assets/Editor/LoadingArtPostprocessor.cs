using UnityEditor;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Import settings for the project's own procedurally
    /// generated loading art (Assets/Resources/Art/Loading): splash
    /// screens and full-screen loading backgrounds. Runs on import in
    /// the editor and in CI, so no hand-written .meta files are needed.
    /// All loading art becomes borderless Sprites shown whole, because
    /// LoadingArt loads them with Resources.Load&lt;Sprite&gt;. The
    /// decorative progress bar baked into each image is artwork only;
    /// real progress is overlaid by the UI.
    /// NOTE: ti/file are declared once at the top of OnPreprocessTexture
    /// and reused below. Redeclaring them inside a nested block triggers
    /// CS0136 (a local cannot be declared where the same name is used in
    /// an enclosing scope) - that exact bug broke earlier builds in
    /// HallArtPostprocessor.cs.</summary>
    public class LoadingArtPostprocessor : AssetPostprocessor
    {
        private const string LoadingArtDir = "Assets/Resources/Art/Loading/";

        void OnPreprocessTexture()
        {
            var ti = (TextureImporter)assetImporter;
            string file = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            if (!assetPath.StartsWith(LoadingArtDir)) return;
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
        // unconditional platform pass over every texture. All loading
        // art is 2048x2048, so the cap is 2048 and nothing is
        // downscaled; without the override one uncompressed 2048x2048
        // RGBA texture would take 16 MB of GPU memory. ASTC 6x6 covers
        // RGB and RGBA on both platforms; Standalone keeps the
        // defaults.
        private static void ApplyPlatformSettings(TextureImporter ti)
        {
            string[] platforms = { "Android", "iPhone" };
            for (int i = 0; i < platforms.Length; i++)
            {
                var ps = ti.GetPlatformTextureSettings(platforms[i]);
                ps.overridden = true;
                ps.maxTextureSize = 2048;
                ps.format = TextureImporterFormat.ASTC_6x6;
                ti.SetPlatformTextureSettings(ps);
            }
        }
    }
}
