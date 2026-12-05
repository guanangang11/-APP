using UnityEditor;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Import settings for the project's own procedurally
    /// generated new-player tutorial art (Assets/Resources/Art/Tutorial):
    /// the tut_* set drawn by hidden_files/gen_tutorial.py (seed
    /// 20261561) - pointing / swiping hands, arrows, highlight ring and
    /// frame, the dimming mask, the step-panel background and the
    /// peng / hu / missing-suit demo cards. Runs on import in the
    /// editor and in CI, so no hand-written .meta files are needed.
    /// Without this postprocessor the PNGs would import as Default
    /// textures and Resources.Load&lt;Sprite&gt; in TutorialArt would
    /// return null for all of them.
    /// NOTE: ti/file are declared once at the top of OnPreprocessTexture
    /// and reused below. Redeclaring them inside a nested block triggers
    /// CS0136 (a local cannot be declared where the same name is used in
    /// an enclosing scope) - that exact bug broke earlier builds in
    /// HallArtPostprocessor.cs.</summary>
    public class TutorialArtPostprocessor : AssetPostprocessor
    {
        private const string TutorialArtDir = "Assets/Resources/Art/Tutorial/";

        void OnPreprocessTexture()
        {
            var ti = (TextureImporter)assetImporter;
            string file = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            if (!assetPath.StartsWith(TutorialArtDir)) return;
            ApplyPlatformSettings(ti);

            // Same UI-sprite settings as PanelArtPostprocessor.
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 100;
            ti.spritePivot = new Vector2(0.5f, 0.5f);
            ti.sRGBTexture = true;
            ti.mipmapEnabled = false;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.filterMode = FilterMode.Bilinear;
            ti.alphaIsTransparency = true;

            // Everything in this set is shown whole (hands, arrows,
            // highlights, mask, demo cards) and stays borderless. The
            // one exception is tut_step_bg, the 1024x512 step-panel
            // background, which is stretched into guide bubbles of
            // varying size, so it gets the same 9-slice border as the
            // panel backgrounds to keep its gold frame from smearing.
            if (file == "tut_step_bg")
                ti.spriteBorder = new Vector4(40, 40, 40, 40);
            else
                ti.spriteBorder = Vector4.zero;
        }

        // Platform texture settings: explicit per-directory override so
        // this art keeps ASTC 6x6 compression on Android and iOS in its
        // own right, instead of relying on HallArtPostprocessor's
        // unconditional platform pass over every texture. Tutorial art
        // is at most 1024x512, so the cap is 1024 and nothing is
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
