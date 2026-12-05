using UnityEditor;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Import settings for the project's own procedurally
    /// generated pet companion art (Assets/Resources/Art/Pets):
    /// 30 transparent 512x512 flat-style pet portraits (cats, dogs,
    /// birds, small pets and young mythical beasts). Runs on import in
    /// the editor and in CI, so no hand-written .meta files are needed.
    /// All pet art becomes borderless Sprites shown whole, with alpha
    /// treated as transparency, because the pet UI loads them with
    /// Resources.Load&lt;Sprite&gt;. Without this postprocessor the
    /// PNGs would import as Default textures and
    /// Resources.Load&lt;Sprite&gt; would return null for all of them.
    /// NOTE: ti/file are declared once at the top of OnPreprocessTexture
    /// and reused below. Redeclaring them inside a nested block triggers
    /// CS0136 (a local cannot be declared where the same name is used in
    /// an enclosing scope) - that exact bug broke earlier builds in
    /// HallArtPostprocessor.cs.</summary>
    public class PetArtPostprocessor : AssetPostprocessor
    {
        private const string PetArtDir = "Assets/Resources/Art/Pets/";

        void OnPreprocessTexture()
        {
            var ti = (TextureImporter)assetImporter;
            string file = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            if (!assetPath.StartsWith(PetArtDir)) return;
            ApplyPlatformSettings(ti);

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

        // Platform texture settings (performance audit M6): these are
        // small 512x512 UI portraits, so cap the size at 1024 and force
        // ASTC 6x6 compression on Android and iOS, so a texture can
        // never fall back to uncompressed Truecolor on device. ASTC 6x6
        // is used on both platforms: a single format covers RGB and
        // RGBA with better gradient quality than ETC2, and every target
        // device supports it (Android GLES 3.1+ / Vulkan, iPhone A8 and
        // later). Standalone keeps the defaults.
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
