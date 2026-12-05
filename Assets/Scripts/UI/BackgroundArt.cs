using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own large background / table-cloth art, generated
    /// procedurally by hidden_files/gen_backgrounds.py,
    /// gen_backgrounds2.py and gen_backgrounds3.py (fixed seed
    /// 20261205). No original assets are used. 56 textures at
    /// 2048x2048: 12 lobby panoramas, 12 table cloths, 32 generic
    /// backgrounds. Loaded at runtime from Resources/Art/Backgrounds;
    /// every accessor returns null when its file is missing, callers
    /// fall back to a solid colour.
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
            "bg_lobby_jiangnan",
            "bg_lobby_shancheng",
            "bg_lobby_dunhuang",
            "bg_lobby_seaside_sunrise",
        };

        /// <summary>Lobby panoramas 2048x2048 (sky+ginkgo, river, sunset, night, spring, summer night, autumn, winter, jiangnan water town, mountain city, dunhuang flying apsaras, seaside sunrise) (0-11). Null out of range or when the file is missing.</summary>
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
            "bg_table_felt_jade",
            "bg_table_felt_darkgreen",
            "bg_table_felt_wine",
            "bg_table_felt_navy",
        };

        /// <summary>Table cloths 2048x2048 (green felt, red felt, blue felt, wood, purple felt, black-gold, porcelain, bamboo weave, jade felt, dark-green felt, wine felt, navy felt) (0-11). Null out of range or when the file is missing.</summary>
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
            "bg_peach_blossom",
            "bg_apricot_blossom",
            "bg_osmanthus",
            "bg_crabapple",
            "bg_pine",
            "bg_cypress",
            "bg_willow",
            "bg_phoenix_tree",
            "bg_goldfish",
            "bg_crane",
            "bg_fu",
            "bg_longevity_peach",
        };

        /// <summary>Generic backgrounds 2048x2048 (cloud, mountain, bamboo, lattice, peony, marble, red silk, ink, plum, orchid, chrysanthemum, lotus, cloud sea, starry sky, lantern, papercut, koi, auspicious cloud, meander, wan, peach blossom, apricot blossom, osmanthus, crabapple, pine, cypress, willow, phoenix tree, goldfish, crane, fu, longevity peach) (0-31). Null out of range or when the file is missing.</summary>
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
