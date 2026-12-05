using UnityEditor;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Import settings for the project's own procedurally
    /// generated MJCommon art (Assets/Resources/Art/MJCommon). Runs on
    /// import in the editor and in CI, so no hand-written .meta files
    /// are needed. Button and popup backgrounds become Sprites with a
    /// 9-slice border so rounded corners stay crisp at any size; icons,
    /// decor, frames and loading frames are borderless Sprites shown
    /// whole.
    /// NOTE: ti/file are declared once at the top of OnPreprocessTexture
    /// and reused below. Redeclaring them inside a nested block triggers
    /// CS0136 (a local cannot be declared where the same name is used in
    /// an enclosing scope) - that exact bug broke earlier builds in
    /// HallArtPostprocessor.cs.</summary>
    public class MJCommonArtPostprocessor : AssetPostprocessor
    {
        private const string MJCommonArtDir = "Assets/Resources/Art/MJCommon/";

        void OnPreprocessTexture()
        {
            var ti = (TextureImporter)assetImporter;
            string file = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            if (!assetPath.StartsWith(MJCommonArtDir)) return;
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

            // 9-slice borders keep rounded corners intact when stretched.
            if (file.StartsWith("popup_bg_")) ti.spriteBorder = new Vector4(40, 40, 40, 40);
            else if (file.StartsWith("btn_bg_")) ti.spriteBorder = new Vector4(30, 30, 30, 30);
            else if (file.StartsWith("btn_sm_")) ti.spriteBorder = new Vector4(20, 20, 20, 20);
            else ti.spriteBorder = Vector4.zero;
        }

        // Platform texture settings (performance audit M6): cap the size
        // at 2048 and force ASTC 6x6 compression on Android and iOS, so a
        // texture can never fall back to uncompressed Truecolor on device
        // (one uncompressed 2048x2048 RGBA texture takes 16 MB of GPU
        // memory). ASTC 6x6 is used on both platforms: a single format
        // covers RGB and RGBA with better gradient quality than ETC2,
        // and every target device supports it (Android GLES 3.1+ /
        // Vulkan, iPhone A8 and later). Standalone keeps the defaults.
        // Every texture in this folder is 1024px or smaller, so the 2048
        // cap never downscales anything; it only guards future batches.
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
