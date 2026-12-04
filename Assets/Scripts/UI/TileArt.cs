using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own mahjong tile art, generated procedurally by
    /// hidden_files/gen_tiles.py (42 kinds x 4 copies = 168 faces, plus the
    /// tile back and the 3D side/top strips). No original assets are used:
    /// every tile is drawn by that script - ivory-white base, carved relief,
    /// dots / bamboo / characters / winds / dragons / flowers.
    /// Loaded at runtime from Resources/Art/Tiles so no scene holds
    /// references, matching the project's runtime-built architecture.
    /// Game tile codes (ChuanYue.Mahjong.Tile): 0-8 万, 9-17 条, 18-26 筒.</summary>
    public static class TileArt
    {
        private const string Root = "Art/Tiles/";

        /// <summary>Face sprite for a game tile code (0-26). Null if the
        /// code is out of range or the sprite did not import.</summary>
        public static Sprite Face(int tile)
        {
            if (tile < 0 || tile > 26) return null;
            int suit = tile / 9, rank = tile % 9 + 1;
            string s = suit == 0 ? "wan" : suit == 1 ? "tiao" : "tong";
            return Sprite("tile_" + s + rank);
        }

        /// <summary>Face sprite by kind name, e.g. "wan5", "tong1",
        /// "wind_east", "dragon_zhong", "flower_chun".</summary>
        public static Sprite FaceByName(string kind)
        {
            return Sprite("tile_" + kind);
        }

        /// <summary>One of the 4 physical copies of a kind (copy 0 is the
        /// canonical face; 1-3 are slight rotation/brightness variants).</summary>
        public static Sprite FaceVariant(string kind, int copy)
        {
            if (copy <= 0) return FaceByName(kind);
            if (copy > 3) copy = 3;
            return Sprite("tile_" + kind + "_c" + (copy + 1));
        }

        // Winds / dragons / flowers (outside the 27 game kinds, for display).
        public static Sprite WindEast  { get { return FaceByName("wind_east"); } }
        public static Sprite WindSouth { get { return FaceByName("wind_south"); } }
        public static Sprite WindWest  { get { return FaceByName("wind_west"); } }
        public static Sprite WindNorth { get { return FaceByName("wind_north"); } }
        public static Sprite DragonZhong { get { return FaceByName("dragon_zhong"); } }
        public static Sprite DragonFa    { get { return FaceByName("dragon_fa"); } }
        public static Sprite DragonBai   { get { return FaceByName("dragon_bai"); } }

        /// <summary>Uniform tile back (face-down tiles).</summary>
        public static Sprite Back { get { return Sprite("tile_back"); } }

        /// <summary>3D tile edge strips (plain textures for 3D materials).</summary>
        public static Texture2D Side { get { return Tex("tile_side"); } }
        public static Texture2D Top  { get { return Tex("tile_top"); } }

        private static Sprite Sprite(string name)
        {
            return Resources.Load<Sprite>(Root + name);
        }

        private static Texture2D Tex(string name)
        {
            return Resources.Load<Texture2D>(Root + name);
        }
    }
}
