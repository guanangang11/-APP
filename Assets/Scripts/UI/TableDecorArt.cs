using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own table decoration art: centre patterns and frame
    /// strips, generated procedurally by hidden_files/gen_table_art2.py
    /// (batch 1, seed 20261216), hidden_files/gen_table_art3.py
    /// (batch 2, seed 20261226), hidden_files/gen_table_art4.py
    /// (batch 3, seed 20261351), hidden_files/gen_table_art5.py
    /// (batch 4, seed 20261511), hidden_files/gen_table_art6.py
    /// (batch 5, seed 20262011), hidden_files/gen_table_art7.py
    /// (batch 6, seed 20262021) and hidden_files/gen_table_art8.py
    /// (batch 7, seed 20262031). No original assets are used. Loaded at
    /// runtime from Resources/Art/Table so no scene holds references,
    /// matching the project's runtime-built architecture.
    ///
    /// NOTE: Assets/Scripts/UI/TableArt.cs already exists as the base
    /// table art class (action buttons, felt, wood frame, seats, used by
    /// TableUI and World); this class is separate so the decoration wiring
    /// does not touch it. The TableArtPostprocessor already imports every
    /// file under Art/Table/ (except felt_*/wood_*) as a Sprite, so
    /// Resources.Load&lt;Sprite&gt; works for all 98 files below.
    ///
    /// 筹码类已于 2026-12-06 整体移除：原版微乐四川麻将的牌桌上没有
    /// 筹码（豆子是头像下方的数字），此前自加的筹码图目录属于克隆
    /// 错误，故删除其全部代码入口；图片文件仍留在仓库中，但已无
    /// 任何代码再加载它们。</summary>
    public static class TableDecorArt
    {
        private const string Root = "Art/Table/";

        public const int CentreCount = 56;
        public const int FrameCount = 42;

        // Batch 1 centre patterns (1024x1024). The files carry their own
        // green felt background: when overlaying on a table cloth, crop to
        // a circle or use the whole image as the central patch; do not lay
        // another felt colour underneath.
        public static Sprite CentreLotus     { get { return Sprite("table_center_lotus"); } }
        public static Sprite CentreTaiji     { get { return Sprite("table_center_taiji"); } }
        public static Sprite CentreDragon    { get { return Sprite("table_center_dragon"); } }
        public static Sprite CentrePhoenix   { get { return Sprite("table_center_phoenix"); } }
        public static Sprite CentreFu        { get { return Sprite("table_center_fu"); } }
        public static Sprite CentreTileback  { get { return Sprite("table_center_tileback"); } }
        public static Sprite CentreLandscape { get { return Sprite("table_center_landscape"); } }
        public static Sprite CentreCloud     { get { return Sprite("table_center_cloud"); } }

        // Batch 2 centre patterns (1024x1024, same green felt backing).
        public static Sprite Centre2Peony        { get { return Sprite("table_center2_peony"); } }
        public static Sprite Centre2Chrysanthemum { get { return Sprite("table_center2_chrysanthemum"); } }
        public static Sprite Centre2Plum         { get { return Sprite("table_center2_plum"); } }
        public static Sprite Centre2Bamboo       { get { return Sprite("table_center2_bamboo"); } }
        public static Sprite Centre2Pine         { get { return Sprite("table_center2_pine"); } }
        public static Sprite Centre2Orchid       { get { return Sprite("table_center2_orchid"); } }
        public static Sprite Centre2Lotus        { get { return Sprite("table_center2_lotus"); } }
        public static Sprite Centre2Peach        { get { return Sprite("table_center2_peach"); } }

        // Batch 3 centre patterns (1024x1024, same green felt backing).
        public static Sprite Centre3Ginkgo       { get { return Sprite("table_center3_ginkgo"); } }
        public static Sprite Centre3Crane        { get { return Sprite("table_center3_crane"); } }
        public static Sprite Centre3Dragon       { get { return Sprite("table_center3_dragon"); } }
        public static Sprite Centre3BambooJoints { get { return Sprite("table_center3_bamboo_joints"); } }
        public static Sprite Centre3Cloud        { get { return Sprite("table_center3_cloud"); } }
        public static Sprite Centre3Wave         { get { return Sprite("table_center3_wave"); } }
        public static Sprite Centre3Ruyi         { get { return Sprite("table_center3_ruyi"); } }
        public static Sprite Centre3Baoxiang     { get { return Sprite("table_center3_baoxiang"); } }

        // Batch 4 centre patterns (1024x1024, same green felt backing).
        public static Sprite Centre4Lotus2       { get { return Sprite("table_center4_lotus2"); } }
        public static Sprite Centre4Peony        { get { return Sprite("table_center4_peony"); } }
        public static Sprite Centre4Chrysanthemum { get { return Sprite("table_center4_chrysanthemum"); } }
        public static Sprite Centre4Orchid       { get { return Sprite("table_center4_orchid"); } }
        public static Sprite Centre4Plum2        { get { return Sprite("table_center4_plum2"); } }
        public static Sprite Centre4Pine         { get { return Sprite("table_center4_pine"); } }
        public static Sprite Centre4Moon         { get { return Sprite("table_center4_moon"); } }
        public static Sprite Centre4Star         { get { return Sprite("table_center4_star"); } }

        // Batch 5 centre patterns (1024x1024, same green felt backing).
        public static Sprite Centre5Koi       { get { return Sprite("table_center5_koi"); } }
        public static Sprite Centre5Ducks     { get { return Sprite("table_center5_ducks"); } }
        public static Sprite Centre5Crane2    { get { return Sprite("table_center5_crane2"); } }
        public static Sprite Centre5Peacock   { get { return Sprite("table_center5_peacock"); } }
        public static Sprite Centre5Butterfly { get { return Sprite("table_center5_butterfly"); } }
        public static Sprite Centre5Dragonfly { get { return Sprite("table_center5_dragonfly"); } }
        public static Sprite Centre5Magpie    { get { return Sprite("table_center5_magpie"); } }
        public static Sprite Centre5Goldfish  { get { return Sprite("table_center5_goldfish"); } }

        // Batch 6 centre patterns (1024x1024, same green felt backing).
        public static Sprite Centre6Spring    { get { return Sprite("table_center6_spring"); } }
        public static Sprite Centre6Summer    { get { return Sprite("table_center6_summer"); } }
        public static Sprite Centre6Autumn    { get { return Sprite("table_center6_autumn"); } }
        public static Sprite Centre6Winter    { get { return Sprite("table_center6_winter"); } }
        public static Sprite Centre6Sunmoon   { get { return Sprite("table_center6_sunmoon"); } }
        public static Sprite Centre6Landscape { get { return Sprite("table_center6_landscape"); } }
        public static Sprite Centre6Cloud     { get { return Sprite("table_center6_cloud"); } }
        public static Sprite Centre6Fret      { get { return Sprite("table_center6_fret"); } }

        // Batch 7 centre patterns (1024x1024, same green felt backing).
        public static Sprite Centre7Bagua   { get { return Sprite("table_center7_bagua"); } }
        public static Sprite Centre7Taiji   { get { return Sprite("table_center7_taiji"); } }
        public static Sprite Centre7Fu      { get { return Sprite("table_center7_fu"); } }
        public static Sprite Centre7Lu      { get { return Sprite("table_center7_lu"); } }
        public static Sprite Centre7Shou    { get { return Sprite("table_center7_shou"); } }
        public static Sprite Centre7Xi      { get { return Sprite("table_center7_xi"); } }
        public static Sprite Centre7Zhaocai { get { return Sprite("table_center7_zhaocai"); } }
        public static Sprite Centre7Jinbao  { get { return Sprite("table_center7_jinbao"); } }

        // Batch 1 frame strips (2048x512, horizontal strips for the table edge).
        public static Sprite FrameGold      { get { return Sprite("table_frame_gold"); } }
        public static Sprite FrameWood      { get { return Sprite("table_frame_wood"); } }
        public static Sprite FrameJade      { get { return Sprite("table_frame_jade"); } }
        public static Sprite FrameSilver    { get { return Sprite("table_frame_silver"); } }
        public static Sprite FramePorcelain { get { return Sprite("table_frame_porcelain"); } }
        public static Sprite FrameBamboo    { get { return Sprite("table_frame_bamboo"); } }

        // Batch 2 frame strips (2048x512).
        public static Sprite Frame2Red   { get { return Sprite("table_frame2_red"); } }
        public static Sprite Frame2Green { get { return Sprite("table_frame2_green"); } }
        public static Sprite Frame2Blue  { get { return Sprite("table_frame2_blue"); } }
        public static Sprite Frame2Purple { get { return Sprite("table_frame2_purple"); } }
        public static Sprite Frame2Gold2 { get { return Sprite("table_frame2_gold2"); } }
        public static Sprite Frame2Wood2 { get { return Sprite("table_frame2_wood2"); } }

        // Batch 3 frame strips (2048x512).
        public static Sprite Frame3Rosewood    { get { return Sprite("table_frame3_rosewood"); } }
        public static Sprite Frame3Ebony       { get { return Sprite("table_frame3_ebony"); } }
        public static Sprite Frame3BambooWeave { get { return Sprite("table_frame3_bamboo_weave"); } }
        public static Sprite Frame3Stone       { get { return Sprite("table_frame3_stone"); } }
        public static Sprite Frame3Lacquer     { get { return Sprite("table_frame3_lacquer"); } }
        public static Sprite Frame3BrassStuds  { get { return Sprite("table_frame3_brass_studs"); } }

        // Batch 4 frame strips (2048x512, all-wood series).
        public static Sprite Frame4Walnut { get { return Sprite("table_frame4_walnut"); } }
        public static Sprite Frame4Cherry { get { return Sprite("table_frame4_cherry"); } }
        public static Sprite Frame4Oak    { get { return Sprite("table_frame4_oak"); } }
        public static Sprite Frame4Teak   { get { return Sprite("table_frame4_teak"); } }
        public static Sprite Frame4Wenge  { get { return Sprite("table_frame4_wenge"); } }
        public static Sprite Frame4Zebra  { get { return Sprite("table_frame4_zebra"); } }

        // Batch 5 frame strips (2048x512, woven/leather/metal series).
        public static Sprite Frame5BambooWeave { get { return Sprite("table_frame5_bamboo_weave"); } }
        public static Sprite Frame5Rattan       { get { return Sprite("table_frame5_rattan"); } }
        public static Sprite Frame5Leather      { get { return Sprite("table_frame5_leather"); } }
        public static Sprite Frame5BrushedMetal { get { return Sprite("table_frame5_brushed_metal"); } }
        public static Sprite Frame5Lacquer      { get { return Sprite("table_frame5_lacquer"); } }
        public static Sprite Frame5Enamel       { get { return Sprite("table_frame5_enamel"); } }

        // Batch 6 frame strips (2048x512, all-wood series, second set).
        public static Sprite Frame6Rosewood2 { get { return Sprite("table_frame6_rosewood2"); } }
        public static Sprite Frame6Suanzhi   { get { return Sprite("table_frame6_suanzhi"); } }
        public static Sprite Frame6Huali2    { get { return Sprite("table_frame6_huali2"); } }
        public static Sprite Frame6Jichi2    { get { return Sprite("table_frame6_jichi2"); } }
        public static Sprite Frame6Nanmu     { get { return Sprite("table_frame6_nanmu"); } }
        public static Sprite Frame6Shanmu    { get { return Sprite("table_frame6_shanmu"); } }

        // Batch 7 frame strips (2048x512, stone/glass/ceramic series).
        public static Sprite Frame7Marble  { get { return Sprite("table_frame7_marble"); } }
        public static Sprite Frame7Jade    { get { return Sprite("table_frame7_jade"); } }
        public static Sprite Frame7Liuli   { get { return Sprite("table_frame7_liuli"); } }
        public static Sprite Frame7Ceramic { get { return Sprite("table_frame7_ceramic"); } }
        public static Sprite Frame7Beimu   { get { return Sprite("table_frame7_beimu"); } }
        public static Sprite Frame7Daimao  { get { return Sprite("table_frame7_daimao"); } }

        /// <summary>Centre pattern by index: 0-7 batch 1 (lotus, taiji,
        /// dragon, phoenix, fu, tileback, landscape, cloud), 8-15 batch 2
        /// (peony, chrysanthemum, plum, bamboo, pine, orchid, lotus,
        /// peach), 16-23 batch 3 (ginkgo, crane, dragon, bamboo joints,
        /// cloud, wave, ruyi, baoxiang), 24-31 batch 4 (lotus2, peony,
        /// chrysanthemum, orchid, plum2, pine, moon, star), 32-39 batch 5
        /// (koi, ducks, crane2, peacock, butterfly, dragonfly, magpie,
        /// goldfish), 40-47 batch 6 (spring, summer, autumn, winter,
        /// sunmoon, landscape, cloud, fret), 48-55 batch 7 (bagua, taiji,
        /// fu, lu, shou, xi, zhaocai, jinbao). Out-of-range indices are
        /// clamped.
        /// Returns null if the file is missing.
        /// Centre images carry their own green felt background: when
        /// overlaying on a table cloth, crop to a circle or use the whole
        /// image as the central patch; do not lay another felt colour
        /// underneath.</summary>
        public static Sprite Centre(int index)
        {
            index = Mathf.Clamp(index, 0, CentreCount - 1);
            switch (index)
            {
                case 0: return CentreLotus;
                case 1: return CentreTaiji;
                case 2: return CentreDragon;
                case 3: return CentrePhoenix;
                case 4: return CentreFu;
                case 5: return CentreTileback;
                case 6: return CentreLandscape;
                case 7: return CentreCloud;
                case 8: return Centre2Peony;
                case 9: return Centre2Chrysanthemum;
                case 10: return Centre2Plum;
                case 11: return Centre2Bamboo;
                case 12: return Centre2Pine;
                case 13: return Centre2Orchid;
                case 14: return Centre2Lotus;
                case 15: return Centre2Peach;
                case 16: return Centre3Ginkgo;
                case 17: return Centre3Crane;
                case 18: return Centre3Dragon;
                case 19: return Centre3BambooJoints;
                case 20: return Centre3Cloud;
                case 21: return Centre3Wave;
                case 22: return Centre3Ruyi;
                case 23: return Centre3Baoxiang;
                case 24: return Centre4Lotus2;
                case 25: return Centre4Peony;
                case 26: return Centre4Chrysanthemum;
                case 27: return Centre4Orchid;
                case 28: return Centre4Plum2;
                case 29: return Centre4Pine;
                case 30: return Centre4Moon;
                case 31: return Centre4Star;
                case 32: return Centre5Koi;
                case 33: return Centre5Ducks;
                case 34: return Centre5Crane2;
                case 35: return Centre5Peacock;
                case 36: return Centre5Butterfly;
                case 37: return Centre5Dragonfly;
                case 38: return Centre5Magpie;
                case 39: return Centre5Goldfish;
                case 40: return Centre6Spring;
                case 41: return Centre6Summer;
                case 42: return Centre6Autumn;
                case 43: return Centre6Winter;
                case 44: return Centre6Sunmoon;
                case 45: return Centre6Landscape;
                case 46: return Centre6Cloud;
                case 47: return Centre6Fret;
                case 48: return Centre7Bagua;
                case 49: return Centre7Taiji;
                case 50: return Centre7Fu;
                case 51: return Centre7Lu;
                case 52: return Centre7Shou;
                case 53: return Centre7Xi;
                case 54: return Centre7Zhaocai;
                case 55: return Centre7Jinbao;
                default: return null;
            }
        }

        /// <summary>Frame strip by index: 0-5 batch 1 (gold, wood, jade,
        /// silver, porcelain, bamboo), 6-11 batch 2 (red, green, blue,
        /// purple, gold2, wood2), 12-17 batch 3 (rosewood, ebony, bamboo
        /// weave, stone, lacquer, brass studs), 18-23 batch 4 (walnut,
        /// cherry, oak, teak, wenge, zebra), 24-29 batch 5 (bamboo weave,
        /// rattan, leather, brushed metal, lacquer, enamel), 30-35 batch
        /// 6 (rosewood2, suanzhi, huali2, jichi2, nanmu, shanmu), 36-41
        /// batch 7 (marble, jade, liuli, ceramic, beimu, daimao).
        /// Out-of-range indices are clamped. Returns null if the file is
        /// missing.</summary>
        public static Sprite Frame(int index)
        {
            index = Mathf.Clamp(index, 0, FrameCount - 1);
            switch (index)
            {
                case 0: return FrameGold;
                case 1: return FrameWood;
                case 2: return FrameJade;
                case 3: return FrameSilver;
                case 4: return FramePorcelain;
                case 5: return FrameBamboo;
                case 6: return Frame2Red;
                case 7: return Frame2Green;
                case 8: return Frame2Blue;
                case 9: return Frame2Purple;
                case 10: return Frame2Gold2;
                case 11: return Frame2Wood2;
                case 12: return Frame3Rosewood;
                case 13: return Frame3Ebony;
                case 14: return Frame3BambooWeave;
                case 15: return Frame3Stone;
                case 16: return Frame3Lacquer;
                case 17: return Frame3BrassStuds;
                case 18: return Frame4Walnut;
                case 19: return Frame4Cherry;
                case 20: return Frame4Oak;
                case 21: return Frame4Teak;
                case 22: return Frame4Wenge;
                case 23: return Frame4Zebra;
                case 24: return Frame5BambooWeave;
                case 25: return Frame5Rattan;
                case 26: return Frame5Leather;
                case 27: return Frame5BrushedMetal;
                case 28: return Frame5Lacquer;
                case 29: return Frame5Enamel;
                case 30: return Frame6Rosewood2;
                case 31: return Frame6Suanzhi;
                case 32: return Frame6Huali2;
                case 33: return Frame6Jichi2;
                case 34: return Frame6Nanmu;
                case 35: return Frame6Shanmu;
                case 36: return Frame7Marble;
                case 37: return Frame7Jade;
                case 38: return Frame7Liuli;
                case 39: return Frame7Ceramic;
                case 40: return Frame7Beimu;
                case 41: return Frame7Daimao;
                default: return null;
            }
        }

        /// <summary>Batch 3 centre pattern by index: 0-7 (ginkgo, crane,
        /// dragon, bamboo joints, cloud, wave, ruyi, baoxiang). Same as
        /// Centre(16 + index). Out-of-range indices are clamped. Returns
        /// null if the file is missing. Centre images carry their own
        /// green felt background: crop to a circle or use the whole image
        /// as the central patch; do not lay another felt colour
        /// underneath.</summary>
        public static Sprite Centre3(int index)
        {
            index = Mathf.Clamp(index, 0, 7);
            switch (index)
            {
                case 0: return Centre3Ginkgo;
                case 1: return Centre3Crane;
                case 2: return Centre3Dragon;
                case 3: return Centre3BambooJoints;
                case 4: return Centre3Cloud;
                case 5: return Centre3Wave;
                case 6: return Centre3Ruyi;
                case 7: return Centre3Baoxiang;
                default: return null;
            }
        }

        /// <summary>Batch 3 frame strip by index: 0-5 (rosewood, ebony,
        /// bamboo weave, stone, lacquer, brass studs). Same as
        /// Frame(12 + index). Out-of-range indices are clamped. Returns
        /// null if the file is missing.</summary>
        public static Sprite Frame3(int index)
        {
            index = Mathf.Clamp(index, 0, 5);
            switch (index)
            {
                case 0: return Frame3Rosewood;
                case 1: return Frame3Ebony;
                case 2: return Frame3BambooWeave;
                case 3: return Frame3Stone;
                case 4: return Frame3Lacquer;
                case 5: return Frame3BrassStuds;
                default: return null;
            }
        }

        /// <summary>Batch 4 centre pattern by index: 0-7 (lotus2, peony,
        /// chrysanthemum, orchid, plum2, pine, moon, star). Same as
        /// Centre(24 + index). Out-of-range indices are clamped. Returns
        /// null if the file is missing. Centre images carry their own
        /// green felt background: crop to a circle or use the whole image
        /// as the central patch; do not lay another felt colour
        /// underneath.</summary>
        public static Sprite Centre4(int index)
        {
            index = Mathf.Clamp(index, 0, 7);
            switch (index)
            {
                case 0: return Centre4Lotus2;
                case 1: return Centre4Peony;
                case 2: return Centre4Chrysanthemum;
                case 3: return Centre4Orchid;
                case 4: return Centre4Plum2;
                case 5: return Centre4Pine;
                case 6: return Centre4Moon;
                case 7: return Centre4Star;
                default: return null;
            }
        }

        /// <summary>Batch 4 frame strip by index: 0-5 (walnut, cherry,
        /// oak, teak, wenge, zebra). Same as Frame(18 + index).
        /// Out-of-range indices are clamped. Returns null if the file is
        /// missing.</summary>
        public static Sprite Frame4(int index)
        {
            index = Mathf.Clamp(index, 0, 5);
            switch (index)
            {
                case 0: return Frame4Walnut;
                case 1: return Frame4Cherry;
                case 2: return Frame4Oak;
                case 3: return Frame4Teak;
                case 4: return Frame4Wenge;
                case 5: return Frame4Zebra;
                default: return null;
            }
        }

        /// <summary>Batch 5 centre pattern by index: 0-7 (koi, ducks,
        /// crane2, peacock, butterfly, dragonfly, magpie, goldfish).
        /// Same as Centre(32 + index). Out-of-range indices are clamped.
        /// Returns null if the file is missing. Centre images carry
        /// their own green felt background: crop to a circle or use the
        /// whole image as the central patch; do not lay another felt
        /// colour underneath.</summary>
        public static Sprite Centre5(int index)
        {
            index = Mathf.Clamp(index, 0, 7);
            switch (index)
            {
                case 0: return Centre5Koi;
                case 1: return Centre5Ducks;
                case 2: return Centre5Crane2;
                case 3: return Centre5Peacock;
                case 4: return Centre5Butterfly;
                case 5: return Centre5Dragonfly;
                case 6: return Centre5Magpie;
                case 7: return Centre5Goldfish;
                default: return null;
            }
        }

        /// <summary>Batch 5 frame strip by index: 0-5 (bamboo weave,
        /// rattan, leather, brushed metal, lacquer, enamel). Same as
        /// Frame(24 + index). Out-of-range indices are clamped. Returns
        /// null if the file is missing.</summary>
        public static Sprite Frame5(int index)
        {
            index = Mathf.Clamp(index, 0, 5);
            switch (index)
            {
                case 0: return Frame5BambooWeave;
                case 1: return Frame5Rattan;
                case 2: return Frame5Leather;
                case 3: return Frame5BrushedMetal;
                case 4: return Frame5Lacquer;
                case 5: return Frame5Enamel;
                default: return null;
            }
        }

        /// <summary>Batch 6 centre pattern by index: 0-7 (spring,
        /// summer, autumn, winter, sunmoon, landscape, cloud, fret).
        /// Same as Centre(40 + index). Out-of-range indices are clamped.
        /// Returns null if the file is missing. Centre images carry
        /// their own green felt background: crop to a circle or use the
        /// whole image as the central patch; do not lay another felt
        /// colour underneath.</summary>
        public static Sprite Centre6(int index)
        {
            index = Mathf.Clamp(index, 0, 7);
            switch (index)
            {
                case 0: return Centre6Spring;
                case 1: return Centre6Summer;
                case 2: return Centre6Autumn;
                case 3: return Centre6Winter;
                case 4: return Centre6Sunmoon;
                case 5: return Centre6Landscape;
                case 6: return Centre6Cloud;
                case 7: return Centre6Fret;
                default: return null;
            }
        }

        /// <summary>Batch 6 frame strip by index: 0-5 (rosewood2,
        /// suanzhi, huali2, jichi2, nanmu, shanmu). Same as
        /// Frame(30 + index). Out-of-range indices are clamped. Returns
        /// null if the file is missing.</summary>
        public static Sprite Frame6(int index)
        {
            index = Mathf.Clamp(index, 0, 5);
            switch (index)
            {
                case 0: return Frame6Rosewood2;
                case 1: return Frame6Suanzhi;
                case 2: return Frame6Huali2;
                case 3: return Frame6Jichi2;
                case 4: return Frame6Nanmu;
                case 5: return Frame6Shanmu;
                default: return null;
            }
        }

        /// <summary>Batch 7 centre pattern by index: 0-7 (bagua, taiji,
        /// fu, lu, shou, xi, zhaocai, jinbao). Same as Centre(48 + index).
        /// Out-of-range indices are clamped. Returns null if the file is
        /// missing. Centre images carry their own green felt background:
        /// crop to a circle or use the whole image as the central patch;
        /// do not lay another felt colour underneath.</summary>
        public static Sprite Centre7(int index)
        {
            index = Mathf.Clamp(index, 0, 7);
            switch (index)
            {
                case 0: return Centre7Bagua;
                case 1: return Centre7Taiji;
                case 2: return Centre7Fu;
                case 3: return Centre7Lu;
                case 4: return Centre7Shou;
                case 5: return Centre7Xi;
                case 6: return Centre7Zhaocai;
                case 7: return Centre7Jinbao;
                default: return null;
            }
        }

        /// <summary>Batch 7 frame strip by index: 0-5 (marble, jade,
        /// liuli, ceramic, beimu, daimao). Same as Frame(36 + index).
        /// Out-of-range indices are clamped. Returns null if the file is
        /// missing. Note the ceramic strip's trim is celadon blue rather
        /// than gold, by design (see TABLE_ART7.md).</summary>
        public static Sprite Frame7(int index)
        {
            index = Mathf.Clamp(index, 0, 5);
            switch (index)
            {
                case 0: return Frame7Marble;
                case 1: return Frame7Jade;
                case 2: return Frame7Liuli;
                case 3: return Frame7Ceramic;
                case 4: return Frame7Beimu;
                case 5: return Frame7Daimao;
                default: return null;
            }
        }

        private static Sprite Sprite(string name)
        {
            return Resources.Load<Sprite>(Root + name);
        }
    }
}
