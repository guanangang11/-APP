using UnityEditor;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Import settings for the project's own procedurally
    /// generated panel art (Assets/Resources/Art/Panels): the task /
    /// mail / rank panel backgrounds (panel_task_*, panel_mail_*,
    /// panel_rank_* and the panel2_* second batch) and the small panel
    /// icons (panel_icon_*, panel2_icon_*). Runs on import in the
    /// editor and in CI, so no hand-written .meta files are needed.
    /// Before this postprocessor existed the PNGs imported as Default
    /// textures and Resources.Load&lt;Sprite&gt; returned null for all
    /// of them (Panels.cs worked around it with Load&lt;Texture2D&gt;
    /// + Sprite.Create); now they import as Sprites directly and the
    /// fast path in Panels.PanelArtSprite takes effect.
    /// NOTE: ti/file are declared once at the top of OnPreprocessTexture
    /// and reused below. Redeclaring them inside a nested block triggers
    /// CS0136 (a local cannot be declared where the same name is used in
    /// an enclosing scope) - that exact bug broke earlier builds in
    /// HallArtPostprocessor.cs.</summary>
    public class PanelArtPostprocessor : AssetPostprocessor
    {
        private const string PanelArtDir = "Assets/Resources/Art/Panels/";

        void OnPreprocessTexture()
        {
            var ti = (TextureImporter)assetImporter;
            string file = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            if (!assetPath.StartsWith(PanelArtDir)) return;
            ApplyPlatformSettings(ti);

            // Same UI-sprite settings as HallArtPostprocessor.
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 100;
            ti.spritePivot = new Vector2(0.5f, 0.5f);
            ti.sRGBTexture = true;
            ti.mipmapEnabled = false;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.filterMode = FilterMode.Bilinear;
            ti.alphaIsTransparency = true;

            // The 1024x1536 panel backgrounds are stretched into panel
            // boxes of a different aspect, so a 9-slice border keeps
            // their edges and corners from smearing (same value as the
            // MJCommon popup backgrounds). The 256x256 icons
            // (panel_icon_*, panel2_icon_*, panel3_icon_*, ...) are
            // shown whole and stay borderless.
            if (file.Contains("_icon_"))
                ti.spriteBorder = Vector4.zero;
            else
                ti.spriteBorder = new Vector4(40, 40, 40, 40);
        }

        // Platform texture settings: explicit per-directory override so
        // this art keeps ASTC 6x6 compression on Android and iOS in its
        // own right, instead of relying on HallArtPostprocessor's
        // unconditional platform pass over every texture. The panel
        // backgrounds are 1024x1536, so the cap is 2048 and nothing is
        // downscaled (the 256x256 icons are unaffected). ASTC 6x6
        // covers RGB and RGBA on both platforms; Standalone keeps the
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
