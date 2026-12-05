using UnityEditor;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Import settings for the project's own procedurally
    /// generated chat skin art (Assets/Resources/Art/Chat): 10 speech
    /// bubble backgrounds (512x256), 6 avatar pendants (256x256) and
    /// 4 input-bar backgrounds (1024x128), all RGBA. Runs on import in
    /// the editor and in CI, so no hand-written .meta files are needed.
    /// All chat art becomes Sprites with alpha treated as transparency,
    /// because the chat UI loads them with Resources.Load&lt;Sprite&gt;.
    /// Without this postprocessor the PNGs would import as Default
    /// textures and Resources.Load&lt;Sprite&gt; would return null for
    /// all of them. The bubbles and input bars are drawn with
    /// Image.Type.Sliced, so they carry the 9-slice borders measured in
    /// hidden_files/CHAT_ART.md; the pendants are shown whole and stay
    /// borderless.
    /// NOTE: ti/file are declared once at the top of OnPreprocessTexture
    /// and reused below. Redeclaring them inside a nested block triggers
    /// CS0136 (a local cannot be declared where the same name is used in
    /// an enclosing scope) - that exact bug broke earlier builds in
    /// HallArtPostprocessor.cs.</summary>
    public class ChatArtPostprocessor : AssetPostprocessor
    {
        private const string ChatArtDir = "Assets/Resources/Art/Chat/";

        void OnPreprocessTexture()
        {
            var ti = (TextureImporter)assetImporter;
            string file = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            if (!assetPath.StartsWith(ChatArtDir)) return;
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

            // 9-slice borders (x=left, y=bottom, z=right, w=top), from
            // the measurements in hidden_files/CHAT_ART.md. The bubble
            // border keeps the tail (x<=130, y>=188 in the 512x256
            // original) inside the bottom-left corner cell so it never
            // stretches. The bamboo input bar widens the side cells to
            // 160 to keep its end joints and leaves unstretched; the
            // other three input bars use 64.
            if (file.StartsWith("chat_bubble_"))
                ti.spriteBorder = new Vector4(140, 68, 56, 56);
            else if (file == "chat_input_bamboo")
                ti.spriteBorder = new Vector4(160, 32, 160, 32);
            else if (file.StartsWith("chat_input_"))
                ti.spriteBorder = new Vector4(64, 32, 64, 32);
            else
                ti.spriteBorder = Vector4.zero;
        }

        // Platform texture settings (performance audit M6): these are
        // small UI skins (largest is the 1024x128 input bar), so cap
        // the size at 1024 and force ASTC 6x6 compression on Android
        // and iOS, so a texture can never fall back to uncompressed
        // Truecolor on device. ASTC 6x6 is used on both platforms: a
        // single format covers RGB and RGBA with better gradient
        // quality than ETC2, and every target device supports it
        // (Android GLES 3.1+ / Vulkan, iPhone A8 and later). Standalone
        // keeps the defaults.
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
