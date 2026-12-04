using UnityEditor;
using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Import settings for the project's own procedurally
    /// generated character art (Assets/Resources/Art/Characters).
    /// Portraits become Sprites for lobby display / avatars; the albedo
    /// and face textures stay Default textures for 3D materials.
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
            if (file.EndsWith("_portrait_front") || file.EndsWith("_portrait_side")
                || file.EndsWith("_portrait_laugh"))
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
    }
}
