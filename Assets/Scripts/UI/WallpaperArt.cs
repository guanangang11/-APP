using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own phone wallpaper art, generated procedurally by
    /// hidden_files/gen_wallpapers.py (seed 20262231). No original
    /// assets are used. Loaded at runtime from
    /// Resources/Art/Wallpapers so no scene holds references,
    /// matching the project's runtime-built architecture and the
    /// FestivalArt style.
    ///
    /// The pack holds 12 portrait 1440x2560 PNGs in three groups of
    /// four: the four seasons, table still-lifes (table mood) and
    /// landscapes. Wallpaper(int) cycles all twelve in group order
    /// (seasons 0-3, table mood 4-7, landscapes 8-11); the group
    /// accessors take 0-3 inside their own group. Out-of-range
    /// indexes and missing files return null.
    ///
    /// NOTE: the PNGs in Art/Wallpapers are marked Sprite
    /// (TextureImporterType.Sprite, Single) on import by
    /// Assets/Editor/WallpaperArtPostprocessor.cs, so
    /// Resources.Load&lt;Sprite&gt; returns them on a fresh
    /// import.</summary>
    public static class WallpaperArt
    {
        private const string Root = "Art/Wallpapers/";

        public const int WallpaperCount = 12;
        public const int SeasonCount = 4;
        public const int TableMoodCount = 4;
        public const int LandscapeCount = 4;

        // Four seasons, index order: spring sakura, summer lotus,
        // autumn maple, winter plum.
        private static readonly string[] SeasonNames = new string[]
        {
            "wallpaper_spring_sakura", "wallpaper_summer_lotus",
            "wallpaper_autumn_maple", "wallpaper_winter_plum"
        };

        // Table mood, index order: green felt tile array, falling
        // ivory tiles, golden bean rain, diamond light.
        private static readonly string[] TableMoodNames = new string[]
        {
            "wallpaper_felt_tiles", "wallpaper_tile_fall",
            "wallpaper_bean_rain", "wallpaper_diamond_light"
        };

        // Landscapes, index order: sea of clouds, bamboo sea, lake
        // light, starry night.
        private static readonly string[] LandscapeNames = new string[]
        {
            "wallpaper_cloud_sea", "wallpaper_bamboo_sea",
            "wallpaper_lake_light", "wallpaper_star_night"
        };

        // All twelve in group order: seasons, table mood, landscapes.
        private static readonly string[] AllNames = new string[]
        {
            "wallpaper_spring_sakura", "wallpaper_summer_lotus",
            "wallpaper_autumn_maple", "wallpaper_winter_plum",
            "wallpaper_felt_tiles", "wallpaper_tile_fall",
            "wallpaper_bean_rain", "wallpaper_diamond_light",
            "wallpaper_cloud_sea", "wallpaper_bamboo_sea",
            "wallpaper_lake_light", "wallpaper_star_night"
        };

        /// <summary>Any wallpaper by index, 0-11, in AllNames order
        /// (0-3 seasons, 4-7 table mood, 8-11 landscapes). Out of
        /// range or a missing file returns null.</summary>
        public static Sprite Wallpaper(int index)
        {
            return ByIndex(AllNames, index);
        }

        /// <summary>Four-season wallpaper by index, 0-3, in
        /// SeasonNames order. Out of range or a missing file returns
        /// null.</summary>
        public static Sprite Season(int index)
        {
            return ByIndex(SeasonNames, index);
        }

        /// <summary>Table-mood wallpaper by index, 0-3, in
        /// TableMoodNames order. Out of range or a missing file
        /// returns null.</summary>
        public static Sprite TableMood(int index)
        {
            return ByIndex(TableMoodNames, index);
        }

        /// <summary>Landscape wallpaper by index, 0-3, in
        /// LandscapeNames order. Out of range or a missing file
        /// returns null.</summary>
        public static Sprite Landscape(int index)
        {
            return ByIndex(LandscapeNames, index);
        }

        private static Sprite ByIndex(string[] names, int index)
        {
            if (index < 0 || index >= names.Length) return null;
            return Sprite(names[index]);
        }

        private static Sprite Sprite(string name)
        {
            // 走 ArtLocalized：整幅壁纸，英文模式优先同名 _en 图，
            // 缺图回退原图。
            return ArtLocalized.LoadSprite(Root + name);
        }
    }
}
