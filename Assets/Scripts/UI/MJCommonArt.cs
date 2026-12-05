using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own MJCommon generic UI art, generated procedurally by
    /// hidden_files/gen_mjcommon.py (batch 1, fixed seed 20261205) and
    /// gen_mjcommon2.py (batch 2, same seed). No original
    /// assets are used. 120 + 60 textures: button backgrounds, popup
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

        private static Sprite Sprite(string name)
        {
            return Resources.Load<Sprite>(Root + name);
        }
    }
}
