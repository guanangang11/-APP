using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own MJCommon generic UI art, generated procedurally by
    /// hidden_files/gen_mjcommon.py (batch 1, fixed seed 20261205),
    /// gen_mjcommon2.py (batch 2, same seed) and gen_mjcommon3.py
    /// (batch 3, seed 20261206). No original
    /// assets are used. 120 + 60 + 75 textures: button backgrounds, popup
    /// backgrounds, generic icons, decor, avatar frames, loading frames.
    /// Loaded at runtime from Resources/Art/MJCommon; every accessor
    /// returns null when its file is missing, callers fall back to a
    /// solid colour. Indexed accessors keep this file compact.</summary>
    public static class MJCommonArt
    {
        private const string Root = "Art/MJCommon/";

        private static readonly string[] BtnBg =
        {
            "btn_bg_gold",
            "btn_bg_cyan",
            "btn_bg_green",
            "btn_bg_red",
            "btn_bg_purple",
            "btn_bg_blue",
            "btn_bg_orange",
            "btn_bg_pink",
            "btn_bg_jade",
            "btn_bg_silver",
        };

        /// <summary>Button backgrounds 512x256 (gold, cyan, green, red, purple, blue, orange, pink, jade, silver) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite ButtonBg(int index)
        {
            if (index < 0 || index >= BtnBg.Length) return null;
            return Sprite(BtnBg[index]);
        }

        private static readonly string[] BtnSm =
        {
            "btn_sm_gold",
            "btn_sm_cyan",
            "btn_sm_green",
            "btn_sm_red",
            "btn_sm_purple",
            "btn_sm_blue",
            "btn_sm_orange",
            "btn_sm_pink",
            "btn_sm_jade",
            "btn_sm_silver",
        };

        /// <summary>Small button backgrounds 256x128, same 10 palettes (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite ButtonSm(int index)
        {
            if (index < 0 || index >= BtnSm.Length) return null;
            return Sprite(BtnSm[index]);
        }

        private static readonly string[] PopupBgNames =
        {
            "popup_bg_ice",
            "popup_bg_gold",
            "popup_bg_jade",
            "popup_bg_rose",
            "popup_bg_lavender",
            "popup_bg_sky",
            "popup_bg_cream",
            "popup_bg_mint",
            "popup_bg_peach",
            "popup_bg_lilac",
            "popup_bg_sea",
            "popup_bg_ruby",
        };

        /// <summary>Popup backgrounds 1024x1024 with diamond lattice + noise (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite PopupBg(int index)
        {
            if (index < 0 || index >= PopupBgNames.Length) return null;
            return Sprite(PopupBgNames[index]);
        }

        private static readonly string[] IconNames =
        {
            "icon_settings",
            "icon_mail",
            "icon_tasks",
            "icon_rank",
            "icon_shop",
            "icon_bag",
            "icon_friends",
            "icon_record",
            "icon_service",
            "icon_gallery",
            "icon_coin",
            "icon_diamond",
            "icon_bean",
            "icon_gift",
            "icon_chest",
            "icon_redpack",
            "icon_crown",
            "icon_star",
            "icon_heart",
            "icon_bell",
            "icon_calendar",
            "icon_clock",
            "icon_chat",
            "icon_voice",
            "icon_camera",
            "icon_music",
            "icon_help",
            "icon_feedback",
            "icon_share",
            "icon_invite",
            "icon_vip",
            "icon_card",
            "icon_medal",
            "icon_trophy",
            "icon_target",
            "icon_shield",
            "icon_key",
            "icon_lock",
            "icon_search",
            "icon_home",
        };

        /// <summary>Generic icons 256x256 (settings, mail, tasks, rank, shop, ...) (0-39). Null out of range or when the file is missing.</summary>
        public static Sprite Icon(int index)
        {
            if (index < 0 || index >= IconNames.Length) return null;
            return Sprite(IconNames[index]);
        }

        private static readonly string[] DecorNames =
        {
            "decor_frame_gold",
            "decor_frame_jade",
            "decor_frame_silver",
            "decor_frame_red",
            "decor_pattern_diamond",
            "decor_pattern_wave",
            "decor_pattern_dots",
            "decor_pattern_scale",
            "decor_pattern_cloud",
            "decor_pattern_bamboo",
            "decor_divider_gold",
            "decor_divider_jade",
            "decor_divider_silver",
            "decor_divider_red",
            "decor_divider_floral",
            "decor_divider_double",
            "decor_corner_tl",
            "decor_corner_tr",
            "decor_corner_bl",
            "decor_corner_br",
            "decor_ribbon_hot",
            "decor_ribbon_new",
            "decor_ribbon_vip",
            "decor_seal_gold",
        };

        /// <summary>Decor overlays 512x512 (frames, patterns, dividers, corners, ribbons, seal) (0-23). Null out of range or when the file is missing.</summary>
        public static Sprite Decor(int index)
        {
            if (index < 0 || index >= DecorNames.Length) return null;
            return Sprite(DecorNames[index]);
        }

        private static readonly string[] FrameNames =
        {
            "frame_common_double",
            "frame_common_beaded",
            "frame_common_laurel",
            "frame_common_gem",
            "frame_common_flame",
            "frame_common_wave",
            "frame_common_bamboo",
            "frame_common_cloud",
            "frame_common_star",
            "frame_common_chain",
            "frame_common_pearl",
            "frame_common_rainbow",
        };

        /// <summary>Avatar frames 256x256, 12 ring styles (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite Frame(int index)
        {
            if (index < 0 || index >= FrameNames.Length) return null;
            return Sprite(FrameNames[index]);
        }

        private static readonly string[] LoadingNames =
        {
            "loading_00",
            "loading_01",
            "loading_02",
            "loading_03",
            "loading_04",
            "loading_05",
            "loading_06",
            "loading_07",
            "loading_08",
            "loading_09",
            "loading_10",
            "loading_11",
        };

        /// <summary>Loading spinner frames 256x256, 12 steps of 30 degrees (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite Loading(int index)
        {
            if (index < 0 || index >= LoadingNames.Length) return null;
            return Sprite(LoadingNames[index]);
        }

        private static readonly string[] Btn2Names =
        {
            "btn2_gold_sm",
            "btn2_gold_md",
            "btn2_gold_lg",
            "btn2_blue_sm",
            "btn2_blue_md",
            "btn2_blue_lg",
            "btn2_green_sm",
            "btn2_green_md",
            "btn2_green_lg",
            "btn2_red_sm",
            "btn2_red_md",
            "btn2_red_lg",
        };

        /// <summary>Batch-2 button backgrounds: gold/blue/green/red x sm 256x128 / md 384x192 / lg 512x256 (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite Button2(int index)
        {
            if (index < 0 || index >= Btn2Names.Length) return null;
            return Sprite(Btn2Names[index]);
        }

        private static readonly string[] Popup2BgNames =
        {
            "popup2_bg_coral",
            "popup2_bg_indigo",
            "popup2_bg_lime",
            "popup2_bg_magenta",
            "popup2_bg_navy",
            "popup2_bg_olive",
            "popup2_bg_teal",
            "popup2_bg_wine",
        };

        /// <summary>Batch-2 popup backgrounds 1024x1024, 8 new palettes (0-7). Null out of range or when the file is missing.</summary>
        public static Sprite Popup2Bg(int index)
        {
            if (index < 0 || index >= Popup2BgNames.Length) return null;
            return Sprite(Popup2BgNames[index]);
        }

        private static readonly string[] Icon2Names =
        {
            "icon2_coin",
            "icon2_diamond",
            "icon2_phone",
            "icon2_props",
            "icon2_task",
            "icon2_mail",
            "icon2_rank",
            "icon2_settings",
            "icon2_service",
            "icon2_share",
            "icon2_checkin",
            "icon2_event",
            "icon2_mall",
            "icon2_bag",
            "icon2_achieve",
            "icon2_friend",
            "icon2_record",
            "icon2_rules",
            "icon2_sound",
            "icon2_frame",
        };

        /// <summary>Batch-2 generic icons 256x256 (coin, diamond, phone, props, task, mail, rank, settings, service, share, checkin, event, mall, bag, achieve, friend, record, rules, sound, frame) (0-19). Null out of range or when the file is missing.</summary>
        public static Sprite Icon2(int index)
        {
            if (index < 0 || index >= Icon2Names.Length) return null;
            return Sprite(Icon2Names[index]);
        }

        private static readonly string[] Decor2Names =
        {
            "decor2_border_gold",
            "decor2_border_jade",
            "decor2_corner_flower_tl",
            "decor2_corner_flower_tr",
            "decor2_corner_flower_bl",
            "decor2_corner_flower_br",
            "decor2_divider_wave",
            "decor2_divider_gold2",
            "decor2_divider_double2",
            "decor2_halo_gold",
            "decor2_halo_jade",
            "decor2_halo_blue",
        };

        /// <summary>Batch-2 decor overlays (gold/jade borders, corner flowers, dividers, halos) (0-11). Null out of range or when the file is missing.</summary>
        public static Sprite Decor2(int index)
        {
            if (index < 0 || index >= Decor2Names.Length) return null;
            return Sprite(Decor2Names[index]);
        }

        private static readonly string[] Frame2Names =
        {
            "frame2_gold",
            "frame2_jade",
            "frame2_ruby",
            "frame2_sapphire",
            "frame2_pearl",
            "frame2_vip",
            "frame2_crown",
            "frame2_dragon",
        };

        /// <summary>Batch-2 avatar frames 256x256, 8 ring styles (0-7). Null out of range or when the file is missing.</summary>
        public static Sprite Frame2(int index)
        {
            if (index < 0 || index >= Frame2Names.Length) return null;
            return Sprite(Frame2Names[index]);
        }

        private static readonly string[] Btn3Names =
        {
            "btn3_gold_sm",
            "btn3_gold_md",
            "btn3_gold_lg",
            "btn3_blue_sm",
            "btn3_blue_md",
            "btn3_blue_lg",
            "btn3_green_sm",
            "btn3_green_md",
            "btn3_green_lg",
            "btn3_red_sm",
            "btn3_red_md",
            "btn3_red_lg",
            "btn3_purple_sm",
            "btn3_purple_md",
            "btn3_purple_lg",
        };

        /// <summary>Batch-3 button backgrounds: gold/blue/green/red/purple x sm 256x128 / md 384x192 / lg 512x256 (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Button3(int index)
        {
            if (index < 0 || index >= Btn3Names.Length) return null;
            return Sprite(Btn3Names[index]);
        }

        private static readonly string[] Popup3BgNames =
        {
            "popup3_bg_sky",
            "popup3_bg_peach",
            "popup3_bg_mint",
            "popup3_bg_rose",
            "popup3_bg_lavender",
            "popup3_bg_amber",
            "popup3_bg_slate",
            "popup3_bg_emerald",
            "popup3_bg_crimson",
            "popup3_bg_sand",
        };

        /// <summary>Batch-3 popup backgrounds 1024x1024, 10 new palettes (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Popup3Bg(int index)
        {
            if (index < 0 || index >= Popup3BgNames.Length) return null;
            return Sprite(Popup3BgNames[index]);
        }

        private static readonly string[] Icon3Names =
        {
            "icon3_wallet",
            "icon3_bank",
            "icon3_transfer",
            "icon3_lottery",
            "icon3_spin",
            "icon3_dice",
            "icon3_gift",
            "icon3_trophy",
            "icon3_crown",
            "icon3_medal",
            "icon3_star",
            "icon3_heart",
            "icon3_bell",
            "icon3_calendar",
            "icon3_clock",
            "icon3_chat",
            "icon3_voice",
            "icon3_camera",
            "icon3_music",
            "icon3_help",
            "icon3_vip",
            "icon3_card",
            "icon3_shield",
            "icon3_key",
            "icon3_search",
        };

        /// <summary>Batch-3 generic icons 256x256 (wallet, bank, transfer, lottery, spin, dice, gift, trophy, crown, medal, star, heart, bell, calendar, clock, chat, voice, camera, music, help, vip, card, shield, key, search) (0-24). Null out of range or when the file is missing.</summary>
        public static Sprite Icon3(int index)
        {
            if (index < 0 || index >= Icon3Names.Length) return null;
            return Sprite(Icon3Names[index]);
        }

        private static readonly string[] Decor3Names =
        {
            "decor3_border_silver",
            "decor3_border_red",
            "decor3_border_blue",
            "decor3_corner_flower_tl",
            "decor3_corner_flower_tr",
            "decor3_corner_flower_bl",
            "decor3_corner_flower_br",
            "decor3_divider_leaf",
            "decor3_divider_dotted",
            "decor3_divider_zigzag",
            "decor3_divider_double3",
            "decor3_halo_purple",
            "decor3_halo_orange",
            "decor3_halo_pink",
            "decor3_halo_white",
        };

        /// <summary>Batch-3 decor overlays (silver/red/blue borders, teal corner flowers, leaf/dotted/zigzag/double dividers, purple/orange/pink/white halos) (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Decor3(int index)
        {
            if (index < 0 || index >= Decor3Names.Length) return null;
            return Sprite(Decor3Names[index]);
        }

        private static readonly string[] Frame3Names =
        {
            "frame3_emerald",
            "frame3_topaz",
            "frame3_opal",
            "frame3_onyx",
            "frame3_phoenix",
            "frame3_tide",
            "frame3_moon",
            "frame3_crystal",
            "frame3_star",
            "frame3_chain",
        };

        /// <summary>Batch-3 avatar frames 256x256, 10 ring styles incl. new star and chain styles (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Frame3(int index)
        {
            if (index < 0 || index >= Frame3Names.Length) return null;
            return Sprite(Frame3Names[index]);
        }


        private static readonly string[] Btn4Names =
        {
            "btn4_gold_sm",
            "btn4_gold_md",
            "btn4_gold_lg",
            "btn4_blue_sm",
            "btn4_blue_md",
            "btn4_blue_lg",
            "btn4_green_sm",
            "btn4_green_md",
            "btn4_green_lg",
            "btn4_red_sm",
            "btn4_red_md",
            "btn4_red_lg",
            "btn4_orange_sm",
            "btn4_orange_md",
            "btn4_orange_lg"
        };

        /// <summary>Batch-4 button backgrounds: blue/gold/green/orange/red x sm 256x128 / md 384x192 / lg 512x256 (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Button4(int index)
        {
            if (index < 0 || index >= Btn4Names.Length) return null;
            return Sprite(Btn4Names[index]);
        }

        private static readonly string[] Popup4BgNames =
        {
            "popup4_bg_coral",
            "popup4_bg_teal",
            "popup4_bg_plum",
            "popup4_bg_lemon",
            "popup4_bg_jade",
            "popup4_bg_ruby",
            "popup4_bg_sapphire",
            "popup4_bg_pearl",
            "popup4_bg_coffee",
            "popup4_bg_forest"
        };

        /// <summary>Batch-4 popup backgrounds 1024x1024, 10 new palettes (coffee, coral, forest, jade, lemon, pearl, plum, ruby, sapphire, teal) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Popup4Bg(int index)
        {
            if (index < 0 || index >= Popup4BgNames.Length) return null;
            return Sprite(Popup4BgNames[index]);
        }

        private static readonly string[] Icon4Names =
        {
            "icon4_home",
            "icon4_store",
            "icon4_user",
            "icon4_team",
            "icon4_edit",
            "icon4_trash",
            "icon4_refresh",
            "icon4_download",
            "icon4_upload",
            "icon4_lock",
            "icon4_flag",
            "icon4_tag",
            "icon4_sun",
            "icon4_moon",
            "icon4_cloud",
            "icon4_snow",
            "icon4_fire",
            "icon4_bolt",
            "icon4_gem",
            "icon4_book",
            "icon4_map",
            "icon4_compass",
            "icon4_rocket",
            "icon4_anchor",
            "icon4_globe"
        };

        /// <summary>Batch-4 generic icons 256x256 (home, store, user, team, edit, trash, refresh, download, upload, lock, flag, tag, sun, moon, cloud, snow, fire, bolt, gem, book, map, compass, rocket, anchor, globe) (0-24). Null out of range or when the file is missing.</summary>
        public static Sprite Icon4(int index)
        {
            if (index < 0 || index >= Icon4Names.Length) return null;
            return Sprite(Icon4Names[index]);
        }

        private static readonly string[] Decor4Names =
        {
            "decor4_border_gold",
            "decor4_border_teal",
            "decor4_border_black",
            "decor4_corner_flower_tl",
            "decor4_corner_flower_tr",
            "decor4_corner_flower_bl",
            "decor4_corner_flower_br",
            "decor4_divider_leaf",
            "decor4_divider_dotted",
            "decor4_divider_zigzag",
            "decor4_divider_double3",
            "decor4_halo_gold",
            "decor4_halo_teal",
            "decor4_halo_red",
            "decor4_halo_blue"
        };

        /// <summary>Batch-4 decor overlays (border_gold, border_teal, border_black, corner_flower_tl, corner_flower_tr, corner_flower_bl, corner_flower_br, divider_leaf, divider_dotted, divider_zigzag, divider_double3, halo_gold, halo_teal, halo_red, halo_blue) (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Decor4(int index)
        {
            if (index < 0 || index >= Decor4Names.Length) return null;
            return Sprite(Decor4Names[index]);
        }

        private static readonly string[] Frame4Names =
        {
            "frame4_rose",
            "frame4_lotus",
            "frame4_bamboo",
            "frame4_diamond",
            "frame4_bronze",
            "frame4_silver",
            "frame4_sunset",
            "frame4_ocean",
            "frame4_forest",
            "frame4_royal"
        };

        /// <summary>Batch-4 avatar frames 256x256, 10 ring styles (rose, lotus, bamboo, diamond, bronze, silver, sunset, ocean, forest, royal) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Frame4(int index)
        {
            if (index < 0 || index >= Frame4Names.Length) return null;
            return Sprite(Frame4Names[index]);
        }

        private static readonly string[] Btn5Names =
        {
            "btn5_violet_sm",
            "btn5_violet_md",
            "btn5_violet_lg",
            "btn5_cyan_sm",
            "btn5_cyan_md",
            "btn5_cyan_lg",
            "btn5_rose_sm",
            "btn5_rose_md",
            "btn5_rose_lg",
            "btn5_slate_sm",
            "btn5_slate_md",
            "btn5_slate_lg",
            "btn5_amber_sm",
            "btn5_amber_md",
            "btn5_amber_lg"
        };

        /// <summary>Batch-5 button backgrounds: amber/cyan/rose/slate/violet x sm 256x128 / md 384x192 / lg 512x256 (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Button5(int index)
        {
            if (index < 0 || index >= Btn5Names.Length) return null;
            return Sprite(Btn5Names[index]);
        }

        private static readonly string[] Popup5BgNames =
        {
            "popup5_bg_azure",
            "popup5_bg_blush",
            "popup5_bg_pistachio",
            "popup5_bg_lilac",
            "popup5_bg_honey",
            "popup5_bg_charcoal",
            "popup5_bg_turquoise",
            "popup5_bg_wine",
            "popup5_bg_cream",
            "popup5_bg_moss"
        };

        /// <summary>Batch-5 popup backgrounds 1024x1024, 10 new palettes (azure, blush, charcoal, cream, honey, lilac, moss, pistachio, turquoise, wine) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Popup5Bg(int index)
        {
            if (index < 0 || index >= Popup5BgNames.Length) return null;
            return Sprite(Popup5BgNames[index]);
        }

        private static readonly string[] Icon5Names =
        {
            "icon5_umbrella",
            "icon5_flower",
            "icon5_leaf",
            "icon5_fish",
            "icon5_bird",
            "icon5_butterfly",
            "icon5_bee",
            "icon5_shell",
            "icon5_wave",
            "icon5_mountain",
            "icon5_tree",
            "icon5_apple",
            "icon5_orange",
            "icon5_cherry",
            "icon5_grape",
            "icon5_egg",
            "icon5_cup",
            "icon5_bowl",
            "icon5_chopsticks",
            "icon5_fan",
            "icon5_lantern",
            "icon5_drum",
            "icon5_kite",
            "icon5_ball",
            "icon5_chess"
        };

        /// <summary>Batch-5 generic icons 256x256 (umbrella, flower, leaf, fish, bird, butterfly, bee, shell, wave, mountain, tree, apple, orange, cherry, grape, egg, cup, bowl, chopsticks, fan, lantern, drum, kite, ball, chess) (0-24). Null out of range or when the file is missing.</summary>
        public static Sprite Icon5(int index)
        {
            if (index < 0 || index >= Icon5Names.Length) return null;
            return Sprite(Icon5Names[index]);
        }

        private static readonly string[] Decor5Names =
        {
            "decor5_border_silver",
            "decor5_border_rose",
            "decor5_border_emerald",
            "decor5_corner_flower_tl",
            "decor5_corner_flower_tr",
            "decor5_corner_flower_bl",
            "decor5_corner_flower_br",
            "decor5_divider_wave",
            "decor5_divider_cross",
            "decor5_divider_diamond",
            "decor5_divider_arrow",
            "decor5_halo_violet",
            "decor5_halo_pink",
            "decor5_halo_green",
            "decor5_halo_orange"
        };

        /// <summary>Batch-5 decor overlays (border_silver, border_rose, border_emerald, corner_flower_tl, corner_flower_tr, corner_flower_bl, corner_flower_br, divider_wave, divider_cross, divider_diamond, divider_arrow, halo_violet, halo_pink, halo_green, halo_orange) (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Decor5(int index)
        {
            if (index < 0 || index >= Decor5Names.Length) return null;
            return Sprite(Decor5Names[index]);
        }

        private static readonly string[] Frame5Names =
        {
            "frame5_moon",
            "frame5_sun",
            "frame5_snow",
            "frame5_rain",
            "frame5_wind",
            "frame5_thunder",
            "frame5_ice",
            "frame5_jade",
            "frame5_gold2",
            "frame5_rainbow"
        };

        /// <summary>Batch-5 avatar frames 256x256, 10 ring styles (moon, sun, snow, rain, wind, thunder, ice, jade, gold2, rainbow) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Frame5(int index)
        {
            if (index < 0 || index >= Frame5Names.Length) return null;
            return Sprite(Frame5Names[index]);
        }

        private static readonly string[] Btn6Names =
        {
            "btn6_emerald_sm",
            "btn6_emerald_md",
            "btn6_emerald_lg",
            "btn6_ruby_sm",
            "btn6_ruby_md",
            "btn6_ruby_lg",
            "btn6_sapphire_sm",
            "btn6_sapphire_md",
            "btn6_sapphire_lg",
            "btn6_topaz_sm",
            "btn6_topaz_md",
            "btn6_topaz_lg",
            "btn6_onyx_sm",
            "btn6_onyx_md",
            "btn6_onyx_lg"
        };

        /// <summary>Batch-6 button backgrounds: emerald/onyx/ruby/sapphire/topaz x sm 256x128 / md 384x192 / lg 512x256 (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Button6(int index)
        {
            if (index < 0 || index >= Btn6Names.Length) return null;
            return Sprite(Btn6Names[index]);
        }

        private static readonly string[] Popup6BgNames =
        {
            "popup6_bg_crimson",
            "popup6_bg_cobalt",
            "popup6_bg_mint",
            "popup6_bg_peach",
            "popup6_bg_lavender",
            "popup6_bg_sand",
            "popup6_bg_teal",
            "popup6_bg_plum",
            "popup6_bg_ivory",
            "popup6_bg_forest"
        };

        /// <summary>Batch-6 popup backgrounds 1024x1024, 10 new palettes (cobalt, crimson, forest, ivory, lavender, mint, peach, plum, sand, teal) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Popup6Bg(int index)
        {
            if (index < 0 || index >= Popup6BgNames.Length) return null;
            return Sprite(Popup6BgNames[index]);
        }

        private static readonly string[] Icon6Names =
        {
            "icon6_umbrella",
            "icon6_flower",
            "icon6_leaf",
            "icon6_fish",
            "icon6_bird",
            "icon6_butterfly",
            "icon6_bee",
            "icon6_shell",
            "icon6_wave",
            "icon6_mountain",
            "icon6_tree",
            "icon6_apple",
            "icon6_orange",
            "icon6_cherry",
            "icon6_grape",
            "icon6_egg",
            "icon6_cup",
            "icon6_bowl",
            "icon6_chopsticks",
            "icon6_fan",
            "icon6_lantern",
            "icon6_drum",
            "icon6_kite",
            "icon6_ball",
            "icon6_chess"
        };

        /// <summary>Batch-6 generic icons 256x256 (umbrella, flower, leaf, fish, bird, butterfly, bee, shell, wave, mountain, tree, apple, orange, cherry, grape, egg, cup, bowl, chopsticks, fan, lantern, drum, kite, ball, chess) (0-24). Null out of range or when the file is missing.</summary>
        public static Sprite Icon6(int index)
        {
            if (index < 0 || index >= Icon6Names.Length) return null;
            return Sprite(Icon6Names[index]);
        }

        private static readonly string[] Decor6Names =
        {
            "decor6_border_gold",
            "decor6_border_jade",
            "decor6_border_sapphire",
            "decor6_corner_flower_tl",
            "decor6_corner_flower_tr",
            "decor6_corner_flower_bl",
            "decor6_corner_flower_br",
            "decor6_divider_double",
            "decor6_divider_dotted",
            "decor6_divider_zigzag",
            "decor6_divider_leaf",
            "decor6_halo_cyan",
            "decor6_halo_magenta",
            "decor6_halo_yellow",
            "decor6_halo_red"
        };

        /// <summary>Batch-6 decor overlays (border_gold, border_jade, border_sapphire, corner_flower_tl, corner_flower_tr, corner_flower_bl, corner_flower_br, divider_double, divider_dotted, divider_zigzag, divider_leaf, halo_cyan, halo_magenta, halo_yellow, halo_red) (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Decor6(int index)
        {
            if (index < 0 || index >= Decor6Names.Length) return null;
            return Sprite(Decor6Names[index]);
        }

        private static readonly string[] Frame6Names =
        {
            "frame6_pearl",
            "frame6_coral",
            "frame6_sky",
            "frame6_forest",
            "frame6_royal",
            "frame6_silver",
            "frame6_bronze",
            "frame6_crystal",
            "frame6_flame",
            "frame6_ocean"
        };

        /// <summary>Batch-6 avatar frames 256x256, 10 ring styles (pearl, coral, sky, forest, royal, silver, bronze, crystal, flame, ocean) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Frame6(int index)
        {
            if (index < 0 || index >= Frame6Names.Length) return null;
            return Sprite(Frame6Names[index]);
        }
        private static readonly string[] Btn7Names =
        {
            "btn7_citrine_sm",
            "btn7_citrine_md",
            "btn7_citrine_lg",
            "btn7_aquamarine_sm",
            "btn7_aquamarine_md",
            "btn7_aquamarine_lg",
            "btn7_peridot_sm",
            "btn7_peridot_md",
            "btn7_peridot_lg",
            "btn7_tanzanite_sm",
            "btn7_tanzanite_md",
            "btn7_tanzanite_lg",
            "btn7_rose_sm",
            "btn7_rose_md",
            "btn7_rose_lg"
        };

        /// <summary>Batch-7 button backgrounds: aquamarine/citrine/peridot/rose/tanzanite x sm 256x128 / md 384x192 / lg 512x256 (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Button7(int index)
        {
            if (index < 0 || index >= Btn7Names.Length) return null;
            return Sprite(Btn7Names[index]);
        }

        private static readonly string[] Popup7BgNames =
        {
            "popup7_bg_apricot",
            "popup7_bg_glacier",
            "popup7_bg_blush",
            "popup7_bg_sage",
            "popup7_bg_slate",
            "popup7_bg_coral",
            "popup7_bg_lilac",
            "popup7_bg_butter",
            "popup7_bg_aqua",
            "popup7_bg_charcoal"
        };

        /// <summary>Batch-7 popup backgrounds 1024x1024, 10 new palettes (apricot, aqua, blush, butter, charcoal, coral, glacier, lilac, sage, slate) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Popup7Bg(int index)
        {
            if (index < 0 || index >= Popup7BgNames.Length) return null;
            return Sprite(Popup7BgNames[index]);
        }

        private static readonly string[] Icon7Names =
        {
            "icon7_umbrella",
            "icon7_flower",
            "icon7_leaf",
            "icon7_fish",
            "icon7_bird",
            "icon7_butterfly",
            "icon7_bee",
            "icon7_shell",
            "icon7_wave",
            "icon7_mountain",
            "icon7_tree",
            "icon7_apple",
            "icon7_orange",
            "icon7_cherry",
            "icon7_grape",
            "icon7_egg",
            "icon7_cup",
            "icon7_bowl",
            "icon7_chopsticks",
            "icon7_fan",
            "icon7_lantern",
            "icon7_drum",
            "icon7_kite",
            "icon7_ball",
            "icon7_chess"
        };

        /// <summary>Batch-7 generic icons 256x256 (umbrella, flower, leaf, fish, bird, butterfly, bee, shell, wave, mountain, tree, apple, orange, cherry, grape, egg, cup, bowl, chopsticks, fan, lantern, drum, kite, ball, chess) (0-24). Null out of range or when the file is missing.</summary>
        public static Sprite Icon7(int index)
        {
            if (index < 0 || index >= Icon7Names.Length) return null;
            return Sprite(Icon7Names[index]);
        }

        private static readonly string[] Decor7Names =
        {
            "decor7_border_bronze",
            "decor7_border_teal",
            "decor7_border_violet",
            "decor7_corner_flower_tl",
            "decor7_corner_flower_tr",
            "decor7_corner_flower_bl",
            "decor7_corner_flower_br",
            "decor7_divider_wave",
            "decor7_divider_cross",
            "decor7_divider_diamond",
            "decor7_divider_arrow",
            "decor7_halo_green",
            "decor7_halo_orange",
            "decor7_halo_purple",
            "decor7_halo_blue"
        };

        /// <summary>Batch-7 decor overlays (border_bronze, border_teal, border_violet, corner_flower_tl, corner_flower_tr, corner_flower_bl, corner_flower_br, divider_wave, divider_cross, divider_diamond, divider_arrow, halo_green, halo_orange, halo_purple, halo_blue) (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Decor7(int index)
        {
            if (index < 0 || index >= Decor7Names.Length) return null;
            return Sprite(Decor7Names[index]);
        }

        private static readonly string[] Frame7Names =
        {
            "frame7_rose",
            "frame7_mint",
            "frame7_gold",
            "frame7_violet",
            "frame7_teal",
            "frame7_copper",
            "frame7_ivory",
            "frame7_onyx",
            "frame7_sakura",
            "frame7_lagoon"
        };

        /// <summary>Batch-7 avatar frames 256x256, 10 ring styles (rose, mint, gold, violet, teal, copper, ivory, onyx, sakura, lagoon) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Frame7(int index)
        {
            if (index < 0 || index >= Frame7Names.Length) return null;
            return Sprite(Frame7Names[index]);
        }

        private static readonly string[] Btn8Names =
        {
            "btn8_garnet_sm",
            "btn8_garnet_md",
            "btn8_garnet_lg",
            "btn8_topaz_sm",
            "btn8_topaz_md",
            "btn8_topaz_lg",
            "btn8_jadeite_sm",
            "btn8_jadeite_md",
            "btn8_jadeite_lg",
            "btn8_amethyst_sm",
            "btn8_amethyst_md",
            "btn8_amethyst_lg",
            "btn8_moonstone_sm",
            "btn8_moonstone_md",
            "btn8_moonstone_lg"
        };


        /// <summary>Batch-8 button backgrounds: amethyst/garnet/jadeite/moonstone/topaz x sm 256x128 / md 384x192 / lg 512x256 (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Button8(int index)
        {
            if (index < 0 || index >= Btn8Names.Length) return null;
            return Sprite(Btn8Names[index]);
        }

        private static readonly string[] Popup8BgNames =
        {
            "popup8_bg_sunset",
            "popup8_bg_lagoon",
            "popup8_bg_rosewood",
            "popup8_bg_cream",
            "popup8_bg_denim",
            "popup8_bg_peach",
            "popup8_bg_moss",
            "popup8_bg_plum",
            "popup8_bg_sand",
            "popup8_bg_pearl"
        };


        /// <summary>Batch-8 popup backgrounds 1024x1024, 10 new palettes (cream, denim, lagoon, moss, peach, pearl, plum, rosewood, sand, sunset) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Popup8Bg(int index)
        {
            if (index < 0 || index >= Popup8BgNames.Length) return null;
            return Sprite(Popup8BgNames[index]);
        }

        private static readonly string[] Icon8Names =
        {
            "icon8_umbrella",
            "icon8_flower",
            "icon8_leaf",
            "icon8_fish",
            "icon8_bird",
            "icon8_butterfly",
            "icon8_bee",
            "icon8_shell",
            "icon8_wave",
            "icon8_mountain",
            "icon8_tree",
            "icon8_apple",
            "icon8_orange",
            "icon8_cherry",
            "icon8_grape",
            "icon8_egg",
            "icon8_cup",
            "icon8_bowl",
            "icon8_chopsticks",
            "icon8_fan",
            "icon8_lantern",
            "icon8_drum",
            "icon8_kite",
            "icon8_ball",
            "icon8_chess"
        };


        /// <summary>Batch-8 generic icons 256x256 (umbrella, flower, leaf, fish, bird, butterfly, bee, shell, wave, mountain, tree, apple, orange, cherry, grape, egg, cup, bowl, chopsticks, fan, lantern, drum, kite, ball, chess) (0-24). Null out of range or when the file is missing.</summary>
        public static Sprite Icon8(int index)
        {
            if (index < 0 || index >= Icon8Names.Length) return null;
            return Sprite(Icon8Names[index]);
        }

        private static readonly string[] Decor8Names =
        {
            "decor8_border_garnet",
            "decor8_border_lapis",
            "decor8_border_topaz",
            "decor8_corner_flower_tl",
            "decor8_corner_flower_tr",
            "decor8_corner_flower_bl",
            "decor8_corner_flower_br",
            "decor8_divider_wave",
            "decor8_divider_cross",
            "decor8_divider_diamond",
            "decor8_divider_arrow",
            "decor8_halo_garnet",
            "decor8_halo_topaz",
            "decor8_halo_amethyst",
            "decor8_halo_lapis"
        };


        /// <summary>Batch-8 decor overlays (border_garnet, border_lapis, border_topaz, corner_flower_tl, corner_flower_tr, corner_flower_bl, corner_flower_br, divider_wave, divider_cross, divider_diamond, divider_arrow, halo_garnet, halo_topaz, halo_amethyst, halo_lapis) (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Decor8(int index)
        {
            if (index < 0 || index >= Decor8Names.Length) return null;
            return Sprite(Decor8Names[index]);
        }

        private static readonly string[] Frame8Names =
        {
            "frame8_garnet",
            "frame8_topaz",
            "frame8_jade",
            "frame8_lapis",
            "frame8_opal",
            "frame8_ruby",
            "frame8_sapphire",
            "frame8_emerald",
            "frame8_quartz",
            "frame8_moonstone"
        };


        /// <summary>Batch-8 avatar frames 256x256, 10 ring styles (garnet, topaz, jade, lapis, opal, ruby, sapphire, emerald, quartz, moonstone) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Frame8(int index)
        {
            if (index < 0 || index >= Frame8Names.Length) return null;
            return Sprite(Frame8Names[index]);
        }

        private static readonly string[] Btn9Names =
        {
            "btn9_inkgold_sm",
            "btn9_inkgold_md",
            "btn9_inkgold_lg",
            "btn9_silver_sm",
            "btn9_silver_md",
            "btn9_silver_lg",
            "btn9_bronze_sm",
            "btn9_bronze_md",
            "btn9_bronze_lg",
            "btn9_gunmetal_sm",
            "btn9_gunmetal_md",
            "btn9_gunmetal_lg",
            "btn9_rosecopper_sm",
            "btn9_rosecopper_md",
            "btn9_rosecopper_lg"
        };


        /// <summary>Batch-9 button backgrounds: bronze/gunmetal/inkgold/rosecopper/silver x sm 256x128 / md 384x192 / lg 512x256 (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Button9(int index)
        {
            if (index < 0 || index >= Btn9Names.Length) return null;
            return Sprite(Btn9Names[index]);
        }

        private static readonly string[] Popup9BgNames =
        {
            "popup9_bg_ink",
            "popup9_bg_paper",
            "popup9_bg_bronze",
            "popup9_bg_silver",
            "popup9_bg_gold",
            "popup9_bg_ironblue",
            "popup9_bg_patina",
            "popup9_bg_rust",
            "popup9_bg_plum",
            "popup9_bg_charcoal"
        };


        /// <summary>Batch-9 popup backgrounds 1024x1024, 10 new palettes (bronze, charcoal, gold, ink, ironblue, paper, patina, plum, rust, silver) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Popup9Bg(int index)
        {
            if (index < 0 || index >= Popup9BgNames.Length) return null;
            return Sprite(Popup9BgNames[index]);
        }

        private static readonly string[] Icon9Names =
        {
            "icon9_umbrella",
            "icon9_flower",
            "icon9_leaf",
            "icon9_fish",
            "icon9_bird",
            "icon9_butterfly",
            "icon9_bee",
            "icon9_shell",
            "icon9_wave",
            "icon9_mountain",
            "icon9_tree",
            "icon9_apple",
            "icon9_orange",
            "icon9_cherry",
            "icon9_grape",
            "icon9_egg",
            "icon9_cup",
            "icon9_bowl",
            "icon9_chopsticks",
            "icon9_fan",
            "icon9_lantern",
            "icon9_drum",
            "icon9_kite",
            "icon9_ball",
            "icon9_chess"
        };


        /// <summary>Batch-9 generic icons 256x256 (umbrella, flower, leaf, fish, bird, butterfly, bee, shell, wave, mountain, tree, apple, orange, cherry, grape, egg, cup, bowl, chopsticks, fan, lantern, drum, kite, ball, chess) (0-24). Null out of range or when the file is missing.</summary>
        public static Sprite Icon9(int index)
        {
            if (index < 0 || index >= Icon9Names.Length) return null;
            return Sprite(Icon9Names[index]);
        }

        private static readonly string[] Decor9Names =
        {
            "decor9_border_gold",
            "decor9_border_silver",
            "decor9_border_bronze",
            "decor9_corner_ink_tl",
            "decor9_corner_ink_tr",
            "decor9_corner_ink_bl",
            "decor9_corner_ink_br",
            "decor9_divider_wave",
            "decor9_divider_cross",
            "decor9_divider_diamond",
            "decor9_divider_arrow",
            "decor9_halo_gold",
            "decor9_halo_silver",
            "decor9_halo_bronze",
            "decor9_halo_ink"
        };


        /// <summary>Batch-9 decor overlays (border_gold, border_silver, border_bronze, corner_ink_tl, corner_ink_tr, corner_ink_bl, corner_ink_br, divider_wave, divider_cross, divider_diamond, divider_arrow, halo_gold, halo_silver, halo_bronze, halo_ink) (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Decor9(int index)
        {
            if (index < 0 || index >= Decor9Names.Length) return null;
            return Sprite(Decor9Names[index]);
        }

        private static readonly string[] Frame9Names =
        {
            "frame9_gold",
            "frame9_silver",
            "frame9_bronze",
            "frame9_iron",
            "frame9_rosegold",
            "frame9_patina",
            "frame9_ink",
            "frame9_champagne",
            "frame9_gunmetal",
            "frame9_copper"
        };


        /// <summary>Batch-9 avatar frames 256x256, 10 ring styles (gold, silver, bronze, iron, rosegold, patina, ink, champagne, gunmetal, copper) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Frame9(int index)
        {
            if (index < 0 || index >= Frame9Names.Length) return null;
            return Sprite(Frame9Names[index]);
        }

        private static readonly string[] Btn10Names =
        {
            "btn10_amber_sm",
            "btn10_amber_md",
            "btn10_amber_lg",
            "btn10_jade_sm",
            "btn10_jade_md",
            "btn10_jade_lg",
            "btn10_sapphire_sm",
            "btn10_sapphire_md",
            "btn10_sapphire_lg",
            "btn10_ruby_sm",
            "btn10_ruby_md",
            "btn10_ruby_lg",
            "btn10_amethyst_sm",
            "btn10_amethyst_md",
            "btn10_amethyst_lg"
        };


        /// <summary>Batch-10 button backgrounds: amber/amethyst/jade/ruby/sapphire x sm 256x128 / md 384x192 / lg 512x256 (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Button10(int index)
        {
            if (index < 0 || index >= Btn10Names.Length) return null;
            return Sprite(Btn10Names[index]);
        }

        private static readonly string[] Popup10BgNames =
        {
            "popup10_bg_mist",
            "popup10_bg_honey",
            "popup10_bg_lavender",
            "popup10_bg_seafoam",
            "popup10_bg_terracotta",
            "popup10_bg_midnight",
            "popup10_bg_cherry",
            "popup10_bg_matcha",
            "popup10_bg_pearl",
            "popup10_bg_maple"
        };


        /// <summary>Batch-10 popup backgrounds 1024x1024, 10 new palettes (cherry, honey, lavender, maple, matcha, midnight, mist, pearl, seafoam, terracotta) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Popup10Bg(int index)
        {
            if (index < 0 || index >= Popup10BgNames.Length) return null;
            return Sprite(Popup10BgNames[index]);
        }

        private static readonly string[] Icon10Names =
        {
            "icon10_umbrella",
            "icon10_flower",
            "icon10_leaf",
            "icon10_fish",
            "icon10_bird",
            "icon10_butterfly",
            "icon10_bee",
            "icon10_shell",
            "icon10_wave",
            "icon10_mountain",
            "icon10_tree",
            "icon10_apple",
            "icon10_orange",
            "icon10_cherry",
            "icon10_grape",
            "icon10_egg",
            "icon10_cup",
            "icon10_bowl",
            "icon10_chopsticks",
            "icon10_fan",
            "icon10_lantern",
            "icon10_drum",
            "icon10_kite",
            "icon10_ball",
            "icon10_chess"
        };


        /// <summary>Batch-10 generic icons 256x256 (umbrella, flower, leaf, fish, bird, butterfly, bee, shell, wave, mountain, tree, apple, orange, cherry, grape, egg, cup, bowl, chopsticks, fan, lantern, drum, kite, ball, chess) (0-24). Null out of range or when the file is missing.</summary>
        public static Sprite Icon10(int index)
        {
            if (index < 0 || index >= Icon10Names.Length) return null;
            return Sprite(Icon10Names[index]);
        }

        private static readonly string[] Decor10Names =
        {
            "decor10_border_sandstone",
            "decor10_border_indigo",
            "decor10_border_crimson",
            "decor10_corner_flower_tl",
            "decor10_corner_flower_tr",
            "decor10_corner_flower_bl",
            "decor10_corner_flower_br",
            "decor10_divider_double",
            "decor10_divider_dotted",
            "decor10_divider_zigzag",
            "decor10_divider_leaf",
            "decor10_halo_rose",
            "decor10_halo_cyan",
            "decor10_halo_amber",
            "decor10_halo_magenta"
        };


        /// <summary>Batch-10 decor overlays (border_sandstone, border_indigo, border_crimson, corner_flower_tl, corner_flower_tr, corner_flower_bl, corner_flower_br, divider_double, divider_dotted, divider_zigzag, divider_leaf, halo_rose, halo_cyan, halo_amber, halo_magenta) (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Decor10(int index)
        {
            if (index < 0 || index >= Decor10Names.Length) return null;
            return Sprite(Decor10Names[index]);
        }

        private static readonly string[] Frame10Names =
        {
            "frame10_amber",
            "frame10_jade",
            "frame10_sapphire",
            "frame10_ruby",
            "frame10_amethyst",
            "frame10_emerald",
            "frame10_bronze",
            "frame10_pearl",
            "frame10_coral",
            "frame10_indigo"
        };


        /// <summary>Batch-10 avatar frames 256x256, 10 ring styles (amber, jade, sapphire, ruby, amethyst, emerald, bronze, pearl, coral, indigo) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Frame10(int index)
        {
            if (index < 0 || index >= Frame10Names.Length) return null;
            return Sprite(Frame10Names[index]);
        }

        private static readonly string[] Btn11Names =
        {
            "btn11_tianqing_sm",
            "btn11_tianqing_md",
            "btn11_tianqing_lg",
            "btn11_meiziqing_sm",
            "btn11_meiziqing_md",
            "btn11_meiziqing_lg",
            "btn11_fenqing_sm",
            "btn11_fenqing_md",
            "btn11_fenqing_lg",
            "btn11_douqing_sm",
            "btn11_douqing_md",
            "btn11_douqing_lg",
            "btn11_jihong_sm",
            "btn11_jihong_md",
            "btn11_jihong_lg"
        };

        /// <summary>Batch-11 button backgrounds: tianqing/meiziqing/fenqing/douqing/jihong x sm 256x128 / md 384x192 / lg 512x256 (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Button11(int index)
        {
            if (index < 0 || index >= Btn11Names.Length) return null;
            return Sprite(Btn11Names[index]);
        }

        private static readonly string[] Popup11BgNames =
        {
            "popup11_bg_tianqing",
            "popup11_bg_meiziqing",
            "popup11_bg_fenqing",
            "popup11_bg_douqing",
            "popup11_bg_jihong",
            "popup11_bg_jiaohuang",
            "popup11_bg_yuebai",
            "popup11_bg_qinghua",
            "popup11_bg_mise",
            "popup11_bg_tianbai"
        };

        /// <summary>Batch-11 popup backgrounds 1024x1024, 10 new palettes (tianqing, meiziqing, fenqing, douqing, jihong, jiaohuang, yuebai, qinghua, mise, tianbai) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Popup11Bg(int index)
        {
            if (index < 0 || index >= Popup11BgNames.Length) return null;
            return Sprite(Popup11BgNames[index]);
        }

        private static readonly string[] Icon11Names =
        {
            "icon11_teapot",
            "icon11_teacup",
            "icon11_vase",
            "icon11_incense",
            "icon11_scroll",
            "icon11_brush",
            "icon11_seal",
            "icon11_coin",
            "icon11_ingot",
            "icon11_pearl",
            "icon11_jadebi",
            "icon11_ruyi",
            "icon11_gourd",
            "icon11_peach",
            "icon11_plum",
            "icon11_bamboo",
            "icon11_orchid",
            "icon11_lotus",
            "icon11_crane",
            "icon11_deer",
            "icon11_rabbit",
            "icon11_moon",
            "icon11_cloud",
            "icon11_key",
            "icon11_candle"
        };

        /// <summary>Batch-11 generic icons 256x256 (teapot, teacup, vase, incense, scroll, brush, seal, coin, ingot, pearl, jadebi, ruyi, gourd, peach, plum, bamboo, orchid, lotus, crane, deer, rabbit, moon, cloud, key, candle) (0-24). Null out of range or when the file is missing.</summary>
        public static Sprite Icon11(int index)
        {
            if (index < 0 || index >= Icon11Names.Length) return null;
            return Sprite(Icon11Names[index]);
        }

        private static readonly string[] Decor11Names =
        {
            "decor11_border_tianqing",
            "decor11_border_jihong",
            "decor11_border_mise",
            "decor11_corner_flower_tl",
            "decor11_corner_flower_tr",
            "decor11_corner_flower_bl",
            "decor11_corner_flower_br",
            "decor11_divider_wave",
            "decor11_divider_cross",
            "decor11_divider_diamond",
            "decor11_divider_arrow",
            "decor11_halo_tianqing",
            "decor11_halo_jihong",
            "decor11_halo_jiaohuang",
            "decor11_halo_qinghua"
        };

        /// <summary>Batch-11 decor overlays (border_tianqing, border_jihong, border_mise, corner_flower_tl, corner_flower_tr, corner_flower_bl, corner_flower_br, divider_wave, divider_cross, divider_diamond, divider_arrow, halo_tianqing, halo_jihong, halo_jiaohuang, halo_qinghua) (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Decor11(int index)
        {
            if (index < 0 || index >= Decor11Names.Length) return null;
            return Sprite(Decor11Names[index]);
        }

        private static readonly string[] Frame11Names =
        {
            "frame11_tianqing",
            "frame11_meiziqing",
            "frame11_fenqing",
            "frame11_douqing",
            "frame11_jihong",
            "frame11_jiaohuang",
            "frame11_yuebai",
            "frame11_qinghua",
            "frame11_mise",
            "frame11_zijin"
        };

        /// <summary>Batch-11 avatar frames 256x256, 10 ring styles (tianqing, meiziqing, fenqing, douqing, jihong, jiaohuang, yuebai, qinghua, mise, zijin) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Frame11(int index)
        {
            if (index < 0 || index >= Frame11Names.Length) return null;
            return Sprite(Frame11Names[index]);
        }

        private static readonly string[] Btn12Names =
        {
            "btn12_azurite_sm",
            "btn12_azurite_md",
            "btn12_azurite_lg",
            "btn12_malachite_sm",
            "btn12_malachite_md",
            "btn12_malachite_lg",
            "btn12_cinnabar_sm",
            "btn12_cinnabar_md",
            "btn12_cinnabar_lg",
            "btn12_ochre_sm",
            "btn12_ochre_md",
            "btn12_ochre_lg",
            "btn12_gamboge_sm",
            "btn12_gamboge_md",
            "btn12_gamboge_lg"
        };

        /// <summary>Batch-12 button backgrounds: azurite/malachite/cinnabar/ochre/gamboge x sm 256x128 / md 384x192 / lg 512x256 (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Button12(int index)
        {
            if (index < 0 || index >= Btn12Names.Length) return null;
            return Sprite(Btn12Names[index]);
        }

        private static readonly string[] Popup12BgNames =
        {
            "popup12_bg_clam",
            "popup12_bg_mudgold",
            "popup12_bg_indigo",
            "popup12_bg_malachite",
            "popup12_bg_ochre",
            "popup12_bg_azurite",
            "popup12_bg_rouge",
            "popup12_bg_pineink",
            "popup12_bg_titanium",
            "popup12_bg_cinnabar"
        };

        /// <summary>Batch-12 popup backgrounds 1024x1024, 10 new palettes (clam, mudgold, indigo, malachite, ochre, azurite, rouge, pineink, titanium, cinnabar) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Popup12Bg(int index)
        {
            if (index < 0 || index >= Popup12BgNames.Length) return null;
            return Sprite(Popup12BgNames[index]);
        }

        private static readonly string[] Icon12Names =
        {
            "icon12_umbrella",
            "icon12_flower",
            "icon12_leaf",
            "icon12_fish",
            "icon12_bird",
            "icon12_butterfly",
            "icon12_bee",
            "icon12_shell",
            "icon12_wave",
            "icon12_mountain",
            "icon12_tree",
            "icon12_apple",
            "icon12_orange",
            "icon12_cherry",
            "icon12_grape",
            "icon12_egg",
            "icon12_cup",
            "icon12_bowl",
            "icon12_chopsticks",
            "icon12_fan",
            "icon12_lantern",
            "icon12_drum",
            "icon12_kite",
            "icon12_ball",
            "icon12_chess"
        };

        /// <summary>Batch-12 generic icons 256x256 (umbrella, flower, leaf, fish, bird, butterfly, bee, shell, wave, mountain, tree, apple, orange, cherry, grape, egg, cup, bowl, chopsticks, fan, lantern, drum, kite, ball, chess) (0-24). Null out of range or when the file is missing.</summary>
        public static Sprite Icon12(int index)
        {
            if (index < 0 || index >= Icon12Names.Length) return null;
            return Sprite(Icon12Names[index]);
        }

        private static readonly string[] Decor12Names =
        {
            "decor12_border_ochre",
            "decor12_border_azurite",
            "decor12_border_cinnabar",
            "decor12_corner_flower_tl",
            "decor12_corner_flower_tr",
            "decor12_corner_flower_bl",
            "decor12_corner_flower_br",
            "decor12_divider_double",
            "decor12_divider_dotted",
            "decor12_divider_zigzag",
            "decor12_divider_leaf",
            "decor12_halo_rouge",
            "decor12_halo_azurite",
            "decor12_halo_gamboge",
            "decor12_halo_malachite"
        };

        /// <summary>Batch-12 decor overlays (border_ochre, border_azurite, border_cinnabar, corner_flower_tl, corner_flower_tr, corner_flower_bl, corner_flower_br, divider_double, divider_dotted, divider_zigzag, divider_leaf, halo_rouge, halo_azurite, halo_gamboge, halo_malachite) (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Decor12(int index)
        {
            if (index < 0 || index >= Decor12Names.Length) return null;
            return Sprite(Decor12Names[index]);
        }

        private static readonly string[] Frame12Names =
        {
            "frame12_azurite",
            "frame12_malachite",
            "frame12_indigo",
            "frame12_cinnabar",
            "frame12_rouge",
            "frame12_gamboge",
            "frame12_ochre",
            "frame12_clam",
            "frame12_coral",
            "frame12_ink"
        };

        /// <summary>Batch-12 avatar frames 256x256, 10 ring styles (azurite, malachite, indigo, cinnabar, rouge, gamboge, ochre, clam, coral, ink) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Frame12(int index)
        {
            if (index < 0 || index >= Frame12Names.Length) return null;
            return Sprite(Frame12Names[index]);
        }

        private static readonly string[] Btn13Names =
        {
            "btn13_peach_sm",
            "btn13_peach_md",
            "btn13_peach_lg",
            "btn13_apricot_sm",
            "btn13_apricot_md",
            "btn13_apricot_lg",
            "btn13_grape_sm",
            "btn13_grape_md",
            "btn13_grape_lg",
            "btn13_greenplum_sm",
            "btn13_greenplum_md",
            "btn13_greenplum_lg",
            "btn13_persimmon_sm",
            "btn13_persimmon_md",
            "btn13_persimmon_lg"
        };

        /// <summary>Batch-13 button backgrounds: peach/apricot/grape/greenplum/persimmon x sm 256x128 / md 384x192 / lg 512x256 (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Button13(int index)
        {
            if (index < 0 || index >= Btn13Names.Length) return null;
            return Sprite(Btn13Names[index]);
        }

        private static readonly string[] Popup13BgNames =
        {
            "popup13_bg_peach",
            "popup13_bg_apricot",
            "popup13_bg_grape",
            "popup13_bg_greenplum",
            "popup13_bg_persimmon",
            "popup13_bg_jujube",
            "popup13_bg_lemon",
            "popup13_bg_melon",
            "popup13_bg_bayberry",
            "popup13_bg_loquat"
        };

        /// <summary>Batch-13 popup backgrounds 1024x1024, 10 new palettes (peach, apricot, grape, greenplum, persimmon, jujube, lemon, melon, bayberry, loquat) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Popup13Bg(int index)
        {
            if (index < 0 || index >= Popup13BgNames.Length) return null;
            return Sprite(Popup13BgNames[index]);
        }

        private static readonly string[] Icon13Names =
        {
            "icon13_peach",
            "icon13_pear",
            "icon13_banana",
            "icon13_watermelon",
            "icon13_lemon",
            "icon13_strawberry",
            "icon13_pineapple",
            "icon13_mango",
            "icon13_plum",
            "icon13_pomegranate",
            "icon13_kiwi",
            "icon13_melon",
            "icon13_sun",
            "icon13_moon",
            "icon13_star",
            "icon13_cloud",
            "icon13_snow",
            "icon13_rain",
            "icon13_rainbow",
            "icon13_bell",
            "icon13_gift",
            "icon13_crown",
            "icon13_gem",
            "icon13_heart",
            "icon13_teapot"
        };

        /// <summary>Batch-13 generic icons 256x256 (peach, pear, banana, watermelon, lemon, strawberry, pineapple, mango, plum, pomegranate, kiwi, melon, sun, moon, star, cloud, snow, rain, rainbow, bell, gift, crown, gem, heart, teapot) (0-24). Null out of range or when the file is missing.</summary>
        public static Sprite Icon13(int index)
        {
            if (index < 0 || index >= Icon13Names.Length) return null;
            return Sprite(Icon13Names[index]);
        }

        private static readonly string[] Decor13Names =
        {
            "decor13_border_peachwood",
            "decor13_border_grapevine",
            "decor13_border_persimmon",
            "decor13_corner_flower_tl",
            "decor13_corner_flower_tr",
            "decor13_corner_flower_bl",
            "decor13_corner_flower_br",
            "decor13_divider_wave",
            "decor13_divider_cross",
            "decor13_divider_diamond",
            "decor13_divider_arrow",
            "decor13_halo_peach",
            "decor13_halo_apricot",
            "decor13_halo_grape",
            "decor13_halo_greenplum"
        };

        /// <summary>Batch-13 decor overlays (border_peachwood, border_grapevine, border_persimmon, corner_flower_tl, corner_flower_tr, corner_flower_bl, corner_flower_br, divider_wave, divider_cross, divider_diamond, divider_arrow, halo_peach, halo_apricot, halo_grape, halo_greenplum) (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Decor13(int index)
        {
            if (index < 0 || index >= Decor13Names.Length) return null;
            return Sprite(Decor13Names[index]);
        }

        private static readonly string[] Frame13Names =
        {
            "frame13_peach",
            "frame13_apricot",
            "frame13_grape",
            "frame13_greenplum",
            "frame13_persimmon",
            "frame13_jujube",
            "frame13_lemon",
            "frame13_melon",
            "frame13_bayberry",
            "frame13_loquat"
        };

        /// <summary>Batch-13 avatar frames 256x256, 10 ring styles (peach, apricot, grape, greenplum, persimmon, jujube, lemon, melon, bayberry, loquat) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Frame13(int index)
        {
            if (index < 0 || index >= Frame13Names.Length) return null;
            return Sprite(Frame13Names[index]);
        }

        private static readonly string[] Btn14Names =
        {
            "btn14_champagne_sm",
            "btn14_champagne_md",
            "btn14_champagne_lg",
            "btn14_rose_sm",
            "btn14_rose_md",
            "btn14_rose_lg",
            "btn14_platinum_sm",
            "btn14_platinum_md",
            "btn14_platinum_lg",
            "btn14_bronze_sm",
            "btn14_bronze_md",
            "btn14_bronze_lg",
            "btn14_ironblue_sm",
            "btn14_ironblue_md",
            "btn14_ironblue_lg"
        };

        /// <summary>Batch-14 button backgrounds: champagne/rose/platinum/bronze/ironblue x sm 256x128 / md 384x192 / lg 512x256 (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Button14(int index)
        {
            if (index < 0 || index >= Btn14Names.Length) return null;
            return Sprite(Btn14Names[index]);
        }

        private static readonly string[] Popup14BgNames =
        {
            "popup14_bg_champagne",
            "popup14_bg_rose",
            "popup14_bg_platinum",
            "popup14_bg_bronze",
            "popup14_bg_ironblue",
            "popup14_bg_inkgreen",
            "popup14_bg_gilt_rose",
            "popup14_bg_bronze_iron",
            "popup14_bg_plat_gold",
            "popup14_bg_ink_bronze"
        };

        /// <summary>Batch-14 popup backgrounds 1024x1024, 10 new palettes (champagne, rose, platinum, bronze, ironblue, inkgreen, gilt_rose, bronze_iron, plat_gold, ink_bronze) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Popup14Bg(int index)
        {
            if (index < 0 || index >= Popup14BgNames.Length) return null;
            return Sprite(Popup14BgNames[index]);
        }

        private static readonly string[] Icon14Names =
        {
            "icon14_umbrella",
            "icon14_flower",
            "icon14_leaf",
            "icon14_fish",
            "icon14_bird",
            "icon14_butterfly",
            "icon14_bee",
            "icon14_shell",
            "icon14_wave",
            "icon14_mountain",
            "icon14_tree",
            "icon14_apple",
            "icon14_orange",
            "icon14_cherry",
            "icon14_grape",
            "icon14_egg",
            "icon14_cup",
            "icon14_bowl",
            "icon14_chopsticks",
            "icon14_fan",
            "icon14_lantern",
            "icon14_drum",
            "icon14_kite",
            "icon14_ball",
            "icon14_chess"
        };

        /// <summary>Batch-14 generic icons 256x256 (umbrella, flower, leaf, fish, bird, butterfly, bee, shell, wave, mountain, tree, apple, orange, cherry, grape, egg, cup, bowl, chopsticks, fan, lantern, drum, kite, ball, chess) (0-24). Null out of range or when the file is missing.</summary>
        public static Sprite Icon14(int index)
        {
            if (index < 0 || index >= Icon14Names.Length) return null;
            return Sprite(Icon14Names[index]);
        }

        private static readonly string[] Decor14Names =
        {
            "decor14_border_champagne",
            "decor14_border_ironblue",
            "decor14_border_inkgreen",
            "decor14_corner_flower_tl",
            "decor14_corner_flower_tr",
            "decor14_corner_flower_bl",
            "decor14_corner_flower_br",
            "decor14_divider_wave",
            "decor14_divider_cross",
            "decor14_divider_diamond",
            "decor14_divider_arrow",
            "decor14_halo_champagne",
            "decor14_halo_rose",
            "decor14_halo_platinum",
            "decor14_halo_inkgreen"
        };

        /// <summary>Batch-14 decor overlays (border_champagne, border_ironblue, border_inkgreen, corner_flower_tl, corner_flower_tr, corner_flower_bl, corner_flower_br, divider_wave, divider_cross, divider_diamond, divider_arrow, halo_champagne, halo_rose, halo_platinum, halo_inkgreen) (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Decor14(int index)
        {
            if (index < 0 || index >= Decor14Names.Length) return null;
            return Sprite(Decor14Names[index]);
        }

        private static readonly string[] Frame14Names =
        {
            "frame14_champagne",
            "frame14_rose",
            "frame14_platinum",
            "frame14_bronze",
            "frame14_ironblue",
            "frame14_inkgreen",
            "frame14_gilt_rose",
            "frame14_bronze_iron",
            "frame14_plat_gold",
            "frame14_ink_bronze"
        };

        /// <summary>Batch-14 avatar frames 256x256, 10 ring styles (champagne, rose, platinum, bronze, ironblue, inkgreen, gilt_rose, bronze_iron, plat_gold, ink_bronze) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Frame14(int index)
        {
            if (index < 0 || index >= Frame14Names.Length) return null;
            return Sprite(Frame14Names[index]);
        }

        private static readonly string[] Btn15Names =
        {
            "btn15_midnight_sm",
            "btn15_midnight_md",
            "btn15_midnight_lg",
            "btn15_aurora_sm",
            "btn15_aurora_md",
            "btn15_aurora_lg",
            "btn15_nebula_sm",
            "btn15_nebula_md",
            "btn15_nebula_lg",
            "btn15_comet_sm",
            "btn15_comet_md",
            "btn15_comet_lg",
            "btn15_meteor_sm",
            "btn15_meteor_md",
            "btn15_meteor_lg"
        };

        /// <summary>Batch-15 button backgrounds: midnight/aurora/nebula/comet/meteor x sm 256x128 / md 384x192 / lg 512x256 (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Button15(int index)
        {
            if (index < 0 || index >= Btn15Names.Length) return null;
            return Sprite(Btn15Names[index]);
        }

        private static readonly string[] Popup15BgNames =
        {
            "popup15_bg_deepnight",
            "popup15_bg_aurora",
            "popup15_bg_nebula",
            "popup15_bg_moonlight",
            "popup15_bg_stardust",
            "popup15_bg_comet",
            "popup15_bg_meteor",
            "popup15_bg_twilight",
            "popup15_bg_polaris",
            "popup15_bg_eclipse"
        };

        /// <summary>Batch-15 popup backgrounds 1024x1024, 10 new palettes (deepnight, aurora, nebula, moonlight, stardust, comet, meteor, twilight, polaris, eclipse) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Popup15Bg(int index)
        {
            if (index < 0 || index >= Popup15BgNames.Length) return null;
            return Sprite(Popup15BgNames[index]);
        }

        private static readonly string[] Icon15Names =
        {
            "icon15_moon",
            "icon15_star",
            "icon15_comet",
            "icon15_planet",
            "icon15_rocket",
            "icon15_telescope",
            "icon15_constellation",
            "icon15_cloud",
            "icon15_snowflake",
            "icon15_owl",
            "icon15_firefly",
            "icon15_candle",
            "icon15_lighthouse",
            "icon15_dreamcatcher",
            "icon15_key",
            "icon15_compass",
            "icon15_hourglass",
            "icon15_bell",
            "icon15_crystal",
            "icon15_feather",
            "icon15_skylantern",
            "icon15_meteor",
            "icon15_galaxy",
            "icon15_eclipse",
            "icon15_tent"
        };

        /// <summary>Batch-15 generic icons 256x256 (moon, star, comet, planet, rocket, telescope, constellation, cloud, snowflake, owl, firefly, candle, lighthouse, dreamcatcher, key, compass, hourglass, bell, crystal, feather, skylantern, meteor, galaxy, eclipse, tent) (0-24). Null out of range or when the file is missing.</summary>
        public static Sprite Icon15(int index)
        {
            if (index < 0 || index >= Icon15Names.Length) return null;
            return Sprite(Icon15Names[index]);
        }

        private static readonly string[] Decor15Names =
        {
            "decor15_border_midnight",
            "decor15_border_aurora",
            "decor15_border_nebula",
            "decor15_corner_flower_tl",
            "decor15_corner_flower_tr",
            "decor15_corner_flower_bl",
            "decor15_corner_flower_br",
            "decor15_divider_double",
            "decor15_divider_dotted",
            "decor15_divider_zigzag",
            "decor15_divider_wave",
            "decor15_halo_midnight",
            "decor15_halo_aurora",
            "decor15_halo_nebula",
            "decor15_halo_moonlight"
        };

        /// <summary>Batch-15 decor overlays (border_midnight, border_aurora, border_nebula, corner_flower_tl, corner_flower_tr, corner_flower_bl, corner_flower_br, divider_double, divider_dotted, divider_zigzag, divider_wave, halo_midnight, halo_aurora, halo_nebula, halo_moonlight) (0-14). Null out of range or when the file is missing.</summary>
        public static Sprite Decor15(int index)
        {
            if (index < 0 || index >= Decor15Names.Length) return null;
            return Sprite(Decor15Names[index]);
        }

        private static readonly string[] Frame15Names =
        {
            "frame15_midnight",
            "frame15_aurora",
            "frame15_nebula",
            "frame15_comet",
            "frame15_meteor",
            "frame15_moonlight",
            "frame15_polaris",
            "frame15_eclipse",
            "frame15_galaxy",
            "frame15_starlight"
        };

        /// <summary>Batch-15 avatar frames 256x256, 10 ring styles (midnight, aurora, nebula, comet, meteor, moonlight, polaris, eclipse, galaxy, starlight) (0-9). Null out of range or when the file is missing.</summary>
        public static Sprite Frame15(int index)
        {
            if (index < 0 || index >= Frame15Names.Length) return null;
            return Sprite(Frame15Names[index]);
        }

        private static Sprite Sprite(string name)
        {
            return Resources.Load<Sprite>(Root + name);
        }
    }
}
