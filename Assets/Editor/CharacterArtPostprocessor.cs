using UnityEditor;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Import settings for the project's own procedurally
    /// generated character art (Assets/Resources/Art/Characters).
    /// Portraits become Sprites for lobby display / avatars; the albedo
    /// and face textures stay Default textures for 3D materials.
    /// Emotes (*_emote_*, emote2_* through emote9_*) and costumes
    /// (*_costume_*, costume2_* through costume7_*) also become Sprites,
    /// because CharacterArt / CharacterCostumes load them with
    /// Resources.Load&lt;Sprite&gt;.
    /// Runs on import in the editor and in CI, so no hand-written .meta
    /// files are needed.</summary>
    public class CharacterArtPostprocessor : AssetPostprocessor
    {
        private const string CharArtDir = "Assets/Resources/Art/Characters/";

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(CharArtDir)) return;
            var ti = (TextureImporter)assetImporter;
            string file = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            ApplyPlatformSettings(ti);
            if (file.EndsWith("_portrait_front") || file.EndsWith("_portrait_side")
                || file.EndsWith("_portrait_laugh")
                || file.Contains("_emote_") || file.StartsWith("emote2_")
                || file.StartsWith("emote3_")
                || file.StartsWith("emote4_") || file.StartsWith("emote5_")
                || file.StartsWith("emote6_") || file.StartsWith("emote7_")
                || file.StartsWith("emote8_") || file.StartsWith("emote9_")
                || file.Contains("_costume_") || file.StartsWith("costume2_")
                || file.StartsWith("costume3_")
                || file.StartsWith("costume4_") || file.StartsWith("costume5_")
                || file.StartsWith("costume6_") || file.StartsWith("costume7_"))
            {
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
            ti.textureType = TextureImporterType.Default;
            ti.sRGBTexture = true;
            ti.mipmapEnabled = true;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.filterMode = FilterMode.Bilinear;
        }

        // Platform texture settings (performance audit M6): cap the size
        // at 2048 and force ASTC 6x6 compression on Android and iOS, so a
        // texture can never fall back to uncompressed Truecolor on device
        // (one uncompressed 2048x2048 RGBA texture takes 16 MB of GPU
        // memory). ASTC 6x6 is used on both platforms: a single format
        // covers RGB and RGBA with better gradient quality than ETC2,
        // and every target device supports it (Android GLES 3.1+ /
        // Vulkan, iPhone A8 and later). Standalone keeps the defaults.
        // Every texture in this folder is 1536px or smaller, so the 2048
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
