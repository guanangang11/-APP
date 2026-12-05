using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own large background / table-cloth art, generated
    /// procedurally by hidden_files/gen_backgrounds.py and
    /// gen_backgrounds2.py (fixed seed 20261205). No original assets
    /// are used. 36 textures at 2048x2048: 8 lobby panoramas, 8 table
    /// cloths, 20 generic backgrounds. Loaded at runtime from
    /// Resources/Art/Backgrounds; every accessor returns null when
    /// its file is missing, callers fall back to a solid colour.
    /// NOTE: the string-array fields are named *Names, never the same
    /// as a method - a field and a method sharing a name is CS0102
    /// (that exact bug broke Build #49 in MJCommonArt.cs).</summary>
    public static class BackgroundArt
    {
        private const string Root = "Art/Backgrounds/";

        private static readonly string[] LobbyPanoramaNames =
        {
            "bg_lobby_sky_ginkgo",
            "bg_lobby_river",
            "bg_lobby_sunset",
            "bg_lobby_night",
            "bg_lobby_spring",
            "bg_lobby_summer_night",
            "bg_lobby_autumn",
            "bg_lobby_winter",
        };

        /// <summary>Lobby panoramas 2048x2048 (sky+ginkgo, river, sunset, night, spring, summer night, autumn, winter) (0-7). Null out of range or when the file is missing.</summary>
        public static Sprite LobbyPanorama(int index)
        {
            if (index < 0 || index >= LobbyPanoramaNames.Length) return null;
            return Sprite(LobbyPanoramaNames[index]);
        }

        private static readonly string[] TableClothNames =
        {
            "bg_table_felt_green",
            "bg_table_felt_red",
            "bg_table_felt_blue",
            "bg_table_wood",
            "bg_table_felt_purple",
            "bg_table_black_gold",
            "bg_table_porcelain",
            "bg_table_bamboo_weave",
        };

        /// <summary>Table cloths 2048x2048 (green felt, red felt, blue felt, wood, purple felt, black-gold, porcelain, bamboo weave) (0-7). Null out of range or when the file is missing.</summary>
        public static Sprite TableCloth(int index)
        {
            if (index < 0 || index >= TableClothNames.Length) return null;
            return Sprite(TableClothNames[index]);
        }

        private static readonly string[] GenericBgNames =
        {
            "bg_cloud",
            "bg_mountain",
            "bg_bamboo",
            "bg_lattice",
            "bg_peony",
            "bg_marble",
            "bg_silk_red",
            "bg_ink",
            "bg_plum",
            "bg_orchid",
            "bg_chrysanthemum",
            "bg_lotus",
            "bg_cloud_sea",
            "bg_starry_sky",
            "bg_lantern",
            "bg_papercut",
            "bg_koi",
            "bg_auspicious_cloud",
            "bg_meander",
            "bg_wan",
        };

        /// <summary>Generic backgrounds 2048x2048 (cloud, mountain, bamboo, lattice, peony, marble, red silk, ink, plum, orchid, chrysanthemum, lotus, cloud sea, starry sky, lantern, papercut, koi, auspicious cloud, meander, wan) (0-19). Null out of range or when the file is missing.</summary>
        public static Sprite GenericBg(int index)
        {
            if (index < 0 || index >= GenericBgNames.Length) return null;
            return Sprite(GenericBgNames[index]);
        }

        private static Sprite Sprite(string name)
        {
            return Resources.Load<Sprite>(Root + name);
        }
    }
}
