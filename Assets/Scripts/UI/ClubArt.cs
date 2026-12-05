using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own club art, generated procedurally by
    /// hidden_files/gen_club.py (seed 20261601). No original assets are
    /// used. Loaded at runtime from Resources/Art/Club so no scene holds
    /// references, matching the project's runtime-built architecture and
    /// the ProfileArt style.
    ///
    /// NOTE: the PNGs in Art/Club are marked Sprite
    /// (TextureImporterType.Sprite, Single) on import by
    /// Assets/Editor/ClubArtPostprocessor.cs, so
    /// Resources.Load&lt;Sprite&gt; returns them on a fresh import.</summary>
    public static class ClubArt
    {
        private const string Root = "Art/Club/";

        public const int BackgroundCount = 6;
        public const int EmblemCount = 6;
        public const int MemberFrameCount = 4;
        public const int ItemCount = 4;

        public const int Background2Count = 6;
        public const int Emblem2Count = 6;
        public const int MemberFrame2Count = 4;
        public const int Item2Count = 4;

        // Club backgrounds, index order: 0 lobby (red-gold hall),
        // 1 room (private room with bamboo screen), 2 tea (tea room),
        // 3 garden (courtyard), 4 night (night scene with string
        // lights), 5 festival (red-gold celebration).
        private static readonly string[] BackgroundSlugs = new string[]
        {
            "club_bg_lobby", "club_bg_room", "club_bg_tea",
            "club_bg_garden", "club_bg_night", "club_bg_festival"
        };

        // Club emblems, index order: 0 gold, 1 silver, 2 bronze,
        // 3 jade, 4 star, 5 dragon.
        private static readonly string[] EmblemSlugs = new string[]
        {
            "club_emblem_gold", "club_emblem_silver", "club_emblem_bronze",
            "club_emblem_jade", "club_emblem_star", "club_emblem_dragon"
        };

        // Member frames, index order: 0 owner, 1 admin, 2 member,
        // 3 guest.
        private static readonly string[] MemberFrameSlugs = new string[]
        {
            "club_frame_owner", "club_frame_admin",
            "club_frame_member", "club_frame_guest"
        };

        // Club items, index order: 0 table token, 1 invite letter,
        // 2 trophy, 3 banner.
        private static readonly string[] ItemSlugs = new string[]
        {
            "club_table_token", "club_invite",
            "club_trophy", "club_banner2"
        };

        // Second club backgrounds (gen_club2.py, seed 20262181),
        // index order: 0 mountain, 1 water, 2 bamboo, 3 snow,
        // 4 stars, 5 sakura.
        private static readonly string[] Background2Slugs = new string[]
        {
            "club2_bg_mountain", "club2_bg_water", "club2_bg_bamboo",
            "club2_bg_snow", "club2_bg_stars", "club2_bg_sakura"
        };

        // Second club emblems, index order: 0 bamboo, 1 plum,
        // 2 orchid, 3 chrysanthemum, 4 pine, 5 crane.
        private static readonly string[] Emblem2Slugs = new string[]
        {
            "club2_emblem_bamboo", "club2_emblem_plum", "club2_emblem_orchid",
            "club2_emblem_chrysanthemum", "club2_emblem_pine", "club2_emblem_crane"
        };

        // Second member frames, index order: 0 diamond, 1 gold2,
        // 2 silver2, 3 bronze2.
        private static readonly string[] MemberFrame2Slugs = new string[]
        {
            "club2_frame_diamond", "club2_frame_gold2",
            "club2_frame_silver2", "club2_frame_bronze2"
        };

        // Second club items, index order: 0 teacup, 1 chessboard,
        // 2 fan2, 3 lantern2.
        private static readonly string[] Item2Slugs = new string[]
        {
            "club2_item_teacup", "club2_item_chessboard",
            "club2_item_fan2", "club2_item_lantern2"
        };

        /// <summary>Club background by index, 0-5. Out of range is
        /// clamped to the nearest end; the file is loaded from Resources
        /// and null is returned when it is missing.</summary>
        public static Sprite Background(int index)
        {
            if (index < 0) index = 0;
            if (index >= BackgroundSlugs.Length) index = BackgroundSlugs.Length - 1;
            return Sprite(BackgroundSlugs[index]);
        }

        /// <summary>Club emblem by index, 0-5. Out of range is clamped
        /// to the nearest end; null when the file is missing.</summary>
        public static Sprite Emblem(int index)
        {
            if (index < 0) index = 0;
            if (index >= EmblemSlugs.Length) index = EmblemSlugs.Length - 1;
            return Sprite(EmblemSlugs[index]);
        }

        /// <summary>Member frame by index, 0-3: 0 owner, 1 admin,
        /// 2 member, 3 guest. Out of range is clamped to the nearest
        /// end; null when the file is missing.</summary>
        public static Sprite MemberFrame(int index)
        {
            if (index < 0) index = 0;
            if (index >= MemberFrameSlugs.Length) index = MemberFrameSlugs.Length - 1;
            return Sprite(MemberFrameSlugs[index]);
        }

        /// <summary>Club item by index, 0-3: 0 table token, 1 invite
        /// letter, 2 trophy, 3 banner. Out of range is clamped to the
        /// nearest end; null when the file is missing.</summary>
        public static Sprite Item(int index)
        {
            if (index < 0) index = 0;
            if (index >= ItemSlugs.Length) index = ItemSlugs.Length - 1;
            return Sprite(ItemSlugs[index]);
        }

        /// <summary>Second club background by index, 0-5. Out of
        /// range is clamped to the nearest end; null when the file
        /// is missing.</summary>
        public static Sprite Background2(int index)
        {
            if (index < 0) index = 0;
            if (index >= Background2Slugs.Length) index = Background2Slugs.Length - 1;
            return Sprite(Background2Slugs[index]);
        }

        /// <summary>Second club emblem by index, 0-5. Out of range
        /// is clamped to the nearest end; null when the file is
        /// missing.</summary>
        public static Sprite Emblem2(int index)
        {
            if (index < 0) index = 0;
            if (index >= Emblem2Slugs.Length) index = Emblem2Slugs.Length - 1;
            return Sprite(Emblem2Slugs[index]);
        }

        /// <summary>Second member frame by index, 0-3. Out of range
        /// is clamped to the nearest end; null when the file is
        /// missing.</summary>
        public static Sprite MemberFrame2(int index)
        {
            if (index < 0) index = 0;
            if (index >= MemberFrame2Slugs.Length) index = MemberFrame2Slugs.Length - 1;
            return Sprite(MemberFrame2Slugs[index]);
        }

        /// <summary>Second club item by index, 0-3. Out of range is
        /// clamped to the nearest end; null when the file is
        /// missing.</summary>
        public static Sprite Item2(int index)
        {
            if (index < 0) index = 0;
            if (index >= Item2Slugs.Length) index = Item2Slugs.Length - 1;
            return Sprite(Item2Slugs[index]);
        }

        private static Sprite Sprite(string name)
        {
            // 走 ArtLocalized：俱乐部背景/横幅类整幅图可能带文字，
            // 英文模式优先同名 _en 图，缺图回退原图。
            return ArtLocalized.LoadSprite(Root + name);
        }
    }
}
