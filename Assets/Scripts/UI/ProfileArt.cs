using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own profile / VIP art, generated procedurally by
    /// hidden_files/gen_profile_art.py (batch 1, seed 20261217),
    /// hidden_files/gen_profile_art2.py (batch 2, seed 20261227) and
    /// hidden_files/gen_profile_art3.py (batch 3, seed 20261361),
    /// hidden_files/gen_profile_art4.py (batch 4, seed 20261521) and
    /// hidden_files/gen_profile_art5.py (batch 5, seed 20261681).
    /// No original assets are used. Loaded at runtime from
    /// Resources/Art/Profile so no scene holds references, matching the
    /// project's runtime-built architecture and the HallArt style.
    ///
    /// NOTE: the PNGs in Art/Profile are marked Sprite
    /// (TextureImporterType.Sprite, Single) on import by
    /// Assets/Editor/ProfileArtPostprocessor.cs, so
    /// Resources.Load&lt;Sprite&gt; returns them on a fresh import.</summary>
    public static class ProfileArt
    {
        private const string Root = "Art/Profile/";

        public const int FrameCount = 60;
        public const int VipCount = 50;
        public const int DecoCount = 40;

        /// <summary>Equipped-state keys in PlayerPrefs. Frame / VIP hold an
        /// index (-1 = none equipped); deco holds a name ("" = none).
        /// VIP badge is normally derived from recharge level; the stored
        /// value is only an override / manual pick.</summary>
        public const string PrefFrame = "cy_profile_frame";
        public const string PrefVip = "cy_profile_vip";
        public const string PrefDeco = "cy_profile_deco";

        // Avatar frames, index order. Batch 1 (0-11): gold, silver, jade,
        // dragon, phoenix, flower, star, moon, cloud, bamboo, plum, crown.
        // Batch 2 (12-23): diamond, crystal, emerald, ruby, sapphire,
        // pearl, gold2, silver2, bronze, obsidian, rainbow, sakura.
        // Batch 3 (24-35): bluewhite, cloisonne, enamel, lacquer, bamboo,
        // rattan, nacre, tortoise, amber, turquoise, coral, ivory.
        // Batch 4 (36-47): yuanshan, liushui, yunhai, xinghe, zhulin,
        // fenglin, xueyuan, shamo, haiyang, huoshan, jiguang, tianyuan.
        // Batch 5 (48-59): guqin, pipa, dizi, xiao, erhu, guzheng,
        // bianzhong, sheng, ruan, suona, yangqin, muyu.
        private static readonly string[] FrameSlugs = new string[]
        {
            "frame_gold", "frame_silver", "frame_jade", "frame_dragon",
            "frame_phoenix", "frame_flower", "frame_star", "frame_moon",
            "frame_cloud", "frame_bamboo", "frame_plum", "frame_crown",
            "frame2_diamond", "frame2_crystal", "frame2_emerald", "frame2_ruby",
            "frame2_sapphire", "frame2_pearl", "frame2_gold2", "frame2_silver2",
            "frame2_bronze", "frame2_obsidian", "frame2_rainbow", "frame2_sakura",
            "frame3_bluewhite", "frame3_cloisonne", "frame3_enamel", "frame3_lacquer",
            "frame3_bamboo", "frame3_rattan", "frame3_nacre", "frame3_tortoise",
            "frame3_amber", "frame3_turquoise", "frame3_coral", "frame3_ivory",
            "frame4_yuanshan", "frame4_liushui", "frame4_yunhai", "frame4_xinghe",
            "frame4_zhulin", "frame4_fenglin", "frame4_xueyuan", "frame4_shamo",
            "frame4_haiyang", "frame4_huoshan", "frame4_jiguang", "frame4_tianyuan",
            "frame5_guqin", "frame5_pipa", "frame5_dizi", "frame5_xiao",
            "frame5_erhu", "frame5_guzheng", "frame5_bianzhong", "frame5_sheng",
            "frame5_ruan", "frame5_suona", "frame5_yangqin", "frame5_muyu"
        };

        // VIP badges, index order. Batch 1 (0-9): vip_1 .. vip_10.
        // Batch 2 (10-14): SVIP 1-5; (15-19): crown 1-5.
        // Batch 3 (20-24): VIP 11-15; (25-27): SVIP 6-8; (28-29): crown 6-7.
        // Batch 4 (30-34): VIP 16-20; (35-37): SVIP 9-11;
        // (38-39): crown 8-9.
        // Batch 5 (40-44): VIP 21-25; (45-47): SVIP 12-14;
        // (48-49): crown 10-11.
        private static readonly string[] VipSlugs = new string[]
        {
            "vip_1", "vip_2", "vip_3", "vip_4", "vip_5",
            "vip_6", "vip_7", "vip_8", "vip_9", "vip_10",
            "vip2_svip1", "vip2_svip2", "vip2_svip3", "vip2_svip4", "vip2_svip5",
            "vip2_crown1", "vip2_crown2", "vip2_crown3", "vip2_crown4", "vip2_crown5",
            "vip3_11", "vip3_12", "vip3_13", "vip3_14", "vip3_15",
            "vip3_svip6", "vip3_svip7", "vip3_svip8",
            "vip3_crown6", "vip3_crown7",
            "vip4_16", "vip4_17", "vip4_18", "vip4_19", "vip4_20",
            "vip4_svip9", "vip4_svip10", "vip4_svip11",
            "vip4_crown8", "vip4_crown9",
            "vip5_21", "vip5_22", "vip5_23", "vip5_24", "vip5_25",
            "vip5_svip12", "vip5_svip13", "vip5_svip14",
            "vip5_crown10", "vip5_crown11"
        };

        // Avatar decorations, name order. Batch 1 (0-7): crown, halo,
        // wreath, wings, headphones, sunglasses, mask, headscarf.
        // Batch 2 (8-15): bow, crown2, halo2, earring, necklace, scarf,
        // hat2, glasses. Batch 3 (16-23): tassel, ribbon, halo3, stardust,
        // wreath3, feather, bell, jadependant. The batch 3 halo / wreath
        // are named halo3 / wreath3 because halo / wreath already name the
        // batch 1 pieces. Batch 4 (24-31): hairpin, earring4, necklace4,
        // brooch, fanpendant, hat, veil, epaulette. The batch 4 earring /
        // necklace are named earring4 / necklace4 because earring /
        // necklace already name the batch 2 pieces. Batch 5 (32-39):
        // qizi, dice, chip, cardback, fan, teacup, winecup, lantern.
        // These are the names Deco(string) accepts.
        public static readonly string[] DecoNames = new string[]
        {
            "crown", "halo", "wreath", "wings",
            "headphones", "sunglasses", "mask", "headscarf",
            "bow", "crown2", "halo2", "earring",
            "necklace", "scarf", "hat2", "glasses",
            "tassel", "ribbon", "halo3", "stardust",
            "wreath3", "feather", "bell", "jadependant",
            "hairpin", "earring4", "necklace4", "brooch",
            "fanpendant", "hat", "veil", "epaulette",
            "qizi", "dice", "chip", "cardback",
            "fan", "teacup", "winecup", "lantern"
        };

        // File slug for each DecoNames entry, same order. Batch 1 names
        // load deco_<name>, batch 2 names load deco2_<name>, batch 3
        // names load deco3_<slug>, where the batch 3 slug drops the
        // disambiguating "3" for halo3 / wreath3 (deco3_halo,
        // deco3_wreath). Batch 4 names load deco4_<slug>, where the
        // batch 4 slug likewise drops the disambiguating "4" for
        // earring4 / necklace4 (deco4_earring, deco4_necklace).
        // Batch 5 names load deco5_<name>.
        private static readonly string[] DecoFileSlugs = new string[]
        {
            "deco_crown", "deco_halo", "deco_wreath", "deco_wings",
            "deco_headphones", "deco_sunglasses", "deco_mask", "deco_headscarf",
            "deco2_bow", "deco2_crown2", "deco2_halo2", "deco2_earring",
            "deco2_necklace", "deco2_scarf", "deco2_hat2", "deco2_glasses",
            "deco3_tassel", "deco3_ribbon", "deco3_halo", "deco3_stardust",
            "deco3_wreath", "deco3_feather", "deco3_bell", "deco3_jadependant",
            "deco4_hairpin", "deco4_earring", "deco4_necklace", "deco4_brooch",
            "deco4_fanpendant", "deco4_hat", "deco4_veil", "deco4_epaulette",
            "deco5_qizi", "deco5_dice", "deco5_chip", "deco5_cardback",
            "deco5_fan", "deco5_teacup", "deco5_winecup", "deco5_lantern"
        };

        /// <summary>Avatar frame by index, 0-59. Out of range is clamped
        /// to the nearest end; the file is loaded from Resources and null
        /// is returned when it is missing.</summary>
        public static Sprite Frame(int index)
        {
            if (index < 0) index = 0;
            if (index >= FrameSlugs.Length) index = FrameSlugs.Length - 1;
            return Sprite(FrameSlugs[index]);
        }

        /// <summary>VIP badge by index, 0-49: 0-9 vip_1..vip_10,
        /// 10-14 SVIP 1-5, 15-19 crown 1-5, 20-24 VIP 11-15,
        /// 25-27 SVIP 6-8, 28-29 crown 6-7, 30-34 VIP 16-20,
        /// 35-37 SVIP 9-11, 38-39 crown 8-9, 40-44 VIP 21-25,
        /// 45-47 SVIP 12-14, 48-49 crown 10-11. Out of range is
        /// clamped to the nearest end; null when the file is missing.</summary>
        public static Sprite VipBadge(int index)
        {
            if (index < 0) index = 0;
            if (index >= VipSlugs.Length) index = VipSlugs.Length - 1;
            return Sprite(VipSlugs[index]);
        }

        /// <summary>Avatar decoration by name (see DecoNames). Known
        /// names load their DecoFileSlugs entry (batch 1 deco_&lt;name&gt;,
        /// batch 2 deco2_&lt;name&gt;, batch 3 deco3_&lt;slug&gt;, batch 4
        /// deco4_&lt;slug&gt;, batch 5 deco5_&lt;name&gt;); any other name
        /// falls back to the deco_ / deco2_ / deco3_ / deco4_ / deco5_
        /// prefix tries. Unknown or empty names return null, as does a
        /// missing file.</summary>
        public static Sprite Deco(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            string key = name.Trim().ToLowerInvariant();
            if (key.Length == 0) return null;
            for (int i = 0; i < DecoNames.Length; i++)
            {
                if (DecoNames[i] == key) return Sprite(DecoFileSlugs[i]);
            }
            Sprite s = Sprite("deco_" + key);
            if (s != null) return s;
            s = Sprite("deco2_" + key);
            if (s != null) return s;
            s = Sprite("deco3_" + key);
            if (s != null) return s;
            s = Sprite("deco4_" + key);
            if (s != null) return s;
            return Sprite("deco5_" + key);
        }

        /// <summary>Avatar decoration by index, 0-39, in DecoNames order.
        /// Out of range is clamped to the nearest end.</summary>
        public static Sprite Deco(int index)
        {
            if (index < 0) index = 0;
            if (index >= DecoFileSlugs.Length) index = DecoFileSlugs.Length - 1;
            return Sprite(DecoFileSlugs[index]);
        }

        /// <summary>Equipped frame index in PlayerPrefs (-1 = none).
        /// Default: no frame.</summary>
        public static int EquippedFrame
        {
            get { return PlayerPrefs.GetInt(PrefFrame, -1); }
            set { PlayerPrefs.SetInt(PrefFrame, value); }
        }

        /// <summary>Equipped VIP badge index in PlayerPrefs (-1 = none).
        /// Default: no badge (badge normally follows recharge level).</summary>
        public static int EquippedVip
        {
            get { return PlayerPrefs.GetInt(PrefVip, -1); }
            set { PlayerPrefs.SetInt(PrefVip, value); }
        }

        /// <summary>Equipped decoration name in PlayerPrefs ("" = none).
        /// Default: no decoration.</summary>
        public static string EquippedDeco
        {
            get { return PlayerPrefs.GetString(PrefDeco, ""); }
            set { PlayerPrefs.SetString(PrefDeco, value ?? ""); }
        }

        /// <summary>Sprite of the equipped frame, or null when none is
        /// equipped.</summary>
        public static Sprite EquippedFrameSprite
        {
            get
            {
                int index = EquippedFrame;
                if (index < 0 || index >= FrameSlugs.Length) return null;
                return Frame(index);
            }
        }

        /// <summary>Sprite of the equipped decoration, or null when none
        /// is equipped.</summary>
        public static Sprite EquippedDecoSprite
        {
            get
            {
                string name = EquippedDeco;
                if (string.IsNullOrEmpty(name)) return null;
                return Deco(name);
            }
        }

        private static Sprite Sprite(string name)
        {
            return Resources.Load<Sprite>(Root + name);
        }
    }
}
