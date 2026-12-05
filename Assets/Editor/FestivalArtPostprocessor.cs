using UnityEditor;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Import settings for the project's own procedurally
    /// generated festival art (Assets/Resources/Art/Festival): three
    /// 2048x2048 festival backgrounds (fest_spring_bg, fest_mid_bg,
    /// fest_boat_bg) and 27 transparent 512x512 props / decorations,
    /// all in one directory. Runs on import in the editor and in CI,
    /// so no hand-written .meta files are needed. Everything becomes a
    /// borderless Sprite shown whole, because FestivalArt loads them
    /// with Resources.Load&lt;Sprite&gt;; the backgrounds additionally
    /// get the platform size / compression caps used by
    /// BackgroundArtPostprocessor so a 2048 texture can never fall back
    /// to uncompressed Truecolor on device.
    /// NOTE: ti/file are declared once at the top of OnPreprocessTexture
    /// and reused below. Redeclaring them inside a nested block triggers
    /// CS0136 (a local cannot be declared where the same name is used in
    /// an enclosing scope) - that exact bug broke earlier builds in
    /// HallArtPostprocessor.cs.</summary>
    public class FestivalArtPostprocessor : AssetPostprocessor
    {
        private const string FestivalArtDir = "Assets/Resources/Art/Festival/";

        void OnPreprocessTexture()
        {
            var ti = (TextureImporter)assetImporter;
            string file = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            if (!assetPath.StartsWith(FestivalArtDir)) return;

            // The three festival backgrounds are 2048x2048 full-bleed
            // images; cap their platform size and force ASTC 6x6 on
            // Android and iOS, same as BackgroundArtPostprocessor.
            if (file.EndsWith("_bg")) ApplyPlatformSettings(ti);

            // Same UI-sprite settings as ProfileArtPostprocessor.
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

        // Platform texture settings (performance audit M6): cap the size
        // at 2048 and force ASTC 6x6 compression on Android and iOS, so a
        // texture can never fall back to uncompressed Truecolor on device
        // (one uncompressed 2048x2048 RGBA texture takes 16 MB of GPU
        // memory). ASTC 6x6 is used on both platforms: a single format
        // covers RGB and RGBA with better gradient quality than ETC2,
        // and every target device supports it (Android GLES 3.1+ /
        // Vulkan, iPhone A8 and later). Standalone keeps the defaults.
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
