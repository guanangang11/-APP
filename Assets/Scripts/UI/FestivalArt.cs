using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own festival art, generated procedurally by
    /// hidden_files/gen_festival.py (seed 20261551). No original assets
    /// are used. Loaded at runtime from Resources/Art/Festival so no
    /// scene holds references, matching the project's runtime-built
    /// architecture and the ProfileArt style.
    ///
    /// The pack holds 90 PNGs: eight 2048x2048 festival backgrounds
    /// (Spring Festival / Mid-Autumn / Dragon Boat / Qixi / Double
    /// Ninth / Christmas / New Year / Children's Day) exposed as named
    /// properties, plus transparent 512x512 props grouped by festival.
    /// Pack 2 (gen_festival2.py, seed 20262131) adds Qixi, Double
    /// Ninth, Winter Solstice, Christmas and New Year groups; pack 3
    /// (gen_festival3.py, seed 20262141) adds Children's Day, Mother's
    /// Day, Father's Day, Teacher's Day, Halloween and Thanksgiving
    /// groups. Each group array starts with its background at index 0
    /// when the group has one (Common, Winter Solstice, Mother's Day,
    /// Father's Day, Teacher's Day, Halloween and Thanksgiving have
    /// no background), so a whole group can be cycled by index.
    /// Out-of-range indexes and missing files return null.
    ///
    /// NOTE: the PNGs in Art/Festival are marked Sprite
    /// (TextureImporterType.Sprite, Single) on import by
    /// Assets/Editor/FestivalArtPostprocessor.cs, so
    /// Resources.Load&lt;Sprite&gt; returns them on a fresh import.</summary>
    public static class FestivalArt
    {
        private const string Root = "Art/Festival/";

        public const int SpringCount = 10;
        public const int MidAutumnCount = 6;
        public const int DragonBoatCount = 6;
        public const int CommonCount = 8;
        public const int QixiCount = 6;
        public const int DoubleNinthCount = 6;
        public const int WinterSolsticeCount = 4;
        public const int ChristmasCount = 7;
        public const int NewYearCount = 7;
        public const int ChildrenCount = 6;
        public const int MothersDayCount = 5;
        public const int FathersDayCount = 5;
        public const int TeachersDayCount = 5;
        public const int HalloweenCount = 4;
        public const int ThanksgivingCount = 5;

        // Spring Festival, index order. 0 is the background; 1-9 are
        // props: lantern, couplet, firecracker, red packet, fu plaque,
        // dragon dance, lion dance head, gold ingot, Chinese knot.
        private static readonly string[] SpringNames = new string[]
        {
            "fest_spring_bg", "fest_lantern", "fest_couplet",
            "fest_firecracker", "fest_redpacket", "fest_fu",
            "fest_dragon", "fest_lion", "fest_coin", "fest_knot"
        };

        // Mid-Autumn Festival, index order. 0 is the background; 1-5
        // are props: moon, mooncake, jade rabbit, osmanthus branch,
        // flower lantern.
        private static readonly string[] MidAutumnNames = new string[]
        {
            "fest_mid_bg", "fest_moon", "fest_mooncake",
            "fest_jade_rabbit", "fest_osmanthus", "fest_lantern2"
        };

        // Dragon Boat Festival, index order. 0 is the background; 1-5
        // are props: zongzi, dragon boat, sachet, mugwort bundle,
        // salted egg.
        private static readonly string[] DragonBoatNames = new string[]
        {
            "fest_boat_bg", "fest_zongzi", "fest_dragonboat",
            "fest_sachet", "fest_mugwort", "fest_egg"
        };

        // Common celebration props, index order: balloon, confetti,
        // gift box, cake, firework, banner, bell, star ornament.
        private static readonly string[] CommonNames = new string[]
        {
            "fest_balloon", "fest_confetti", "fest_gift", "fest_cake",
            "fest_firework", "fest_banner", "fest_bell", "fest_star"
        };

        // Qixi Festival, index order. 0 is the background; 1-5 are
        // props: magpie bridge, the lovers, Milky Way band, grape
        // trellis, needlework needle.
        private static readonly string[] QixiNames = new string[]
        {
            "fest_qixi_bg", "fest_magpie_bridge", "fest_lovers",
            "fest_milkyway", "fest_grape_trellis", "fest_needle"
        };

        // Double Ninth Festival, index order. 0 is the background;
        // 1-5 are props: chrysanthemum wine, dogwood, festival cake,
        // climbing mountain, longevity peach.
        private static readonly string[] DoubleNinthNames = new string[]
        {
            "fest_ninth_bg", "fest_chrys_wine", "fest_dogwood",
            "fest_ninth_cake", "fest_mountain", "fest_longevity_peach"
        };

        // Winter Solstice props, index order (no background):
        // dumplings, tangyuan, wintersweet, stove gathering.
        private static readonly string[] WinterSolsticeNames = new string[]
        {
            "fest_dumpling", "fest_tangyuan", "fest_wintersweet2",
            "fest_stove"
        };

        // Christmas, index order. 0 is the background; 1-6 are props:
        // tree, stocking, candy cane, bells, snowman, gift box.
        private static readonly string[] ChristmasNames = new string[]
        {
            "fest_xmas_bg", "fest_xmas_tree", "fest_stocking",
            "fest_candy_cane", "fest_bell2", "fest_snowman2",
            "fest_gift2"
        };

        // New Year's Day, index order. 0 is the background; 1-6 are
        // props: desk calendar, firework, lucky bag, New Year doll,
        // firecracker coil, countdown clock.
        private static readonly string[] NewYearNames = new string[]
        {
            "fest_newyear_bg", "fest_calendar2", "fest_firework2",
            "fest_lucky_bag", "fest_doll", "fest_firecracker2",
            "fest_clock"
        };

        // Children's Day, index order. 0 is the background; 1-5 are
        // props: pinwheel, balloon bunch, bubbles, paper plane,
        // bunting.
        private static readonly string[] ChildrenNames = new string[]
        {
            "fest_children_bg", "fest_pinwheel", "fest_balloon2",
            "fest_bubbles", "fest_paper_plane", "fest_bunting2"
        };

        // Mother's Day props, index order (no background): carnation,
        // carnation bouquet, greeting card, apron, teacup.
        private static readonly string[] MothersDayNames = new string[]
        {
            "fest_carnation", "fest_carnation2", "fest_card",
            "fest_apron", "fest_teacup2"
        };

        // Father's Day props, index order (no background): tie, pipe,
        // watch, razor, belt.
        private static readonly string[] FathersDayNames = new string[]
        {
            "fest_tie", "fest_pipe", "fest_watch", "fest_razor",
            "fest_belt"
        };

        // Teacher's Day props, index order (no background): chalk,
        // board eraser, podium flowers, glasses, lesson plan.
        private static readonly string[] TeachersDayNames = new string[]
        {
            "fest_chalk", "fest_eraser", "fest_podium_flower",
            "fest_glasses2", "fest_lessonplan"
        };

        // Halloween props, index order (no background): jack-o'-
        // lantern, candy, bat, witch hat.
        private static readonly string[] HalloweenNames = new string[]
        {
            "fest_pumpkin2", "fest_candy", "fest_bat", "fest_witch_hat"
        };

        // Thanksgiving props, index order (no background): turkey,
        // pumpkin pie, corn, maple leaves, dinner table.
        private static readonly string[] ThanksgivingNames = new string[]
        {
            "fest_turkey", "fest_pumpkin_pie", "fest_corn",
            "fest_maple2", "fest_dinner_table"
        };

        /// <summary>Spring Festival background (fest_spring_bg),
        /// 2048x2048. Null when the file is missing.</summary>
        public static Sprite SpringBg
        {
            get { return Sprite(SpringNames[0]); }
        }

        /// <summary>Mid-Autumn Festival background (fest_mid_bg),
        /// 2048x2048. Null when the file is missing.</summary>
        public static Sprite MidAutumnBg
        {
            get { return Sprite(MidAutumnNames[0]); }
        }

        /// <summary>Dragon Boat Festival background (fest_boat_bg),
        /// 2048x2048. Null when the file is missing.</summary>
        public static Sprite DragonBoatBg
        {
            get { return Sprite(DragonBoatNames[0]); }
        }

        /// <summary>Qixi Festival background (fest_qixi_bg),
        /// 2048x2048. Null when the file is missing.</summary>
        public static Sprite QixiBg
        {
            get { return Sprite(QixiNames[0]); }
        }

        /// <summary>Double Ninth Festival background (fest_ninth_bg),
        /// 2048x2048. Null when the file is missing.</summary>
        public static Sprite DoubleNinthBg
        {
            get { return Sprite(DoubleNinthNames[0]); }
        }

        /// <summary>Christmas background (fest_xmas_bg), 2048x2048.
        /// Null when the file is missing.</summary>
        public static Sprite ChristmasBg
        {
            get { return Sprite(ChristmasNames[0]); }
        }

        /// <summary>New Year's Day background (fest_newyear_bg),
        /// 2048x2048. Null when the file is missing.</summary>
        public static Sprite NewYearBg
        {
            get { return Sprite(NewYearNames[0]); }
        }

        /// <summary>Children's Day background (fest_children_bg),
        /// 2048x2048. Null when the file is missing.</summary>
        public static Sprite ChildrenBg
        {
            get { return Sprite(ChildrenNames[0]); }
        }

        /// <summary>Spring Festival art by index, 0-9 (0 = background,
        /// 1-9 = props in SpringNames order). Out of range or a missing
        /// file returns null.</summary>
        public static Sprite Spring(int index)
        {
            return ByIndex(SpringNames, index);
        }

        /// <summary>Mid-Autumn Festival art by index, 0-5 (0 =
        /// background, 1-5 = props in MidAutumnNames order). Out of
        /// range or a missing file returns null.</summary>
        public static Sprite MidAutumn(int index)
        {
            return ByIndex(MidAutumnNames, index);
        }

        /// <summary>Dragon Boat Festival art by index, 0-5 (0 =
        /// background, 1-5 = props in DragonBoatNames order). Out of
        /// range or a missing file returns null.</summary>
        public static Sprite DragonBoat(int index)
        {
            return ByIndex(DragonBoatNames, index);
        }

        /// <summary>Common celebration prop by index, 0-7, in
        /// CommonNames order. Out of range or a missing file returns
        /// null.</summary>
        public static Sprite Common(int index)
        {
            return ByIndex(CommonNames, index);
        }

        /// <summary>Qixi Festival art by index, 0-5 (0 = background,
        /// 1-5 = props in QixiNames order). Out of range or a missing
        /// file returns null.</summary>
        public static Sprite Qixi(int index)
        {
            return ByIndex(QixiNames, index);
        }

        /// <summary>Double Ninth Festival art by index, 0-5 (0 =
        /// background, 1-5 = props in DoubleNinthNames order). Out of
        /// range or a missing file returns null.</summary>
        public static Sprite DoubleNinth(int index)
        {
            return ByIndex(DoubleNinthNames, index);
        }

        /// <summary>Winter Solstice prop by index, 0-3, in
        /// WinterSolsticeNames order. Out of range or a missing file
        /// returns null.</summary>
        public static Sprite WinterSolstice(int index)
        {
            return ByIndex(WinterSolsticeNames, index);
        }

        /// <summary>Christmas art by index, 0-6 (0 = background, 1-6 =
        /// props in ChristmasNames order). Out of range or a missing
        /// file returns null.</summary>
        public static Sprite Christmas(int index)
        {
            return ByIndex(ChristmasNames, index);
        }

        /// <summary>New Year's Day art by index, 0-6 (0 = background,
        /// 1-6 = props in NewYearNames order). Out of range or a
        /// missing file returns null.</summary>
        public static Sprite NewYear(int index)
        {
            return ByIndex(NewYearNames, index);
        }

        /// <summary>Children's Day art by index, 0-5 (0 = background,
        /// 1-5 = props in ChildrenNames order). Out of range or a
        /// missing file returns null.</summary>
        public static Sprite Children(int index)
        {
            return ByIndex(ChildrenNames, index);
        }

        /// <summary>Mother's Day prop by index, 0-4, in
        /// MothersDayNames order. Out of range or a missing file
        /// returns null.</summary>
        public static Sprite MothersDay(int index)
        {
            return ByIndex(MothersDayNames, index);
        }

        /// <summary>Father's Day prop by index, 0-4, in
        /// FathersDayNames order. Out of range or a missing file
        /// returns null.</summary>
        public static Sprite FathersDay(int index)
        {
            return ByIndex(FathersDayNames, index);
        }

        /// <summary>Teacher's Day prop by index, 0-4, in
        /// TeachersDayNames order. Out of range or a missing file
        /// returns null.</summary>
        public static Sprite TeachersDay(int index)
        {
            return ByIndex(TeachersDayNames, index);
        }

        /// <summary>Halloween prop by index, 0-3, in HalloweenNames
        /// order. Out of range or a missing file returns null.</summary>
        public static Sprite Halloween(int index)
        {
            return ByIndex(HalloweenNames, index);
        }

        /// <summary>Thanksgiving prop by index, 0-4, in
        /// ThanksgivingNames order. Out of range or a missing file
        /// returns null.</summary>
        public static Sprite Thanksgiving(int index)
        {
            return ByIndex(ThanksgivingNames, index);
        }

        private static Sprite ByIndex(string[] names, int index)
        {
            if (index < 0 || index >= names.Length) return null;
            return Sprite(names[index]);
        }

        private static Sprite Sprite(string name)
        {
            // 走 ArtLocalized：节日整幅背景可能带祝福文字，英文模式
            // 优先同名 _en 图，缺图回退原图；春联/福字等装饰字不做
            // _en 就原样保留。
            return ArtLocalized.LoadSprite(Root + name);
        }
    }
}
