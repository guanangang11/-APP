using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own table decoration art: centre patterns, frame strips
    /// and chips, generated procedurally by hidden_files/gen_table_art2.py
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
    /// Resources.Load&lt;Sprite&gt; works for all 140 files below.</summary>
    public static class TableDecorArt
    {
        private const string Root = "Art/Table/";

        public const int CentreCount = 56;
        public const int FrameCount = 42;
        public const int ChipCount = 42;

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

        // Batch 1 chips (512x512 RGBA, corners fully transparent).
        public static Sprite ChipGold   { get { return Sprite("chip_gold"); } }
        public static Sprite ChipSilver { get { return Sprite("chip_silver"); } }
        public static Sprite ChipRed    { get { return Sprite("chip_red"); } }
        public static Sprite ChipBlue   { get { return Sprite("chip_blue"); } }
        public static Sprite ChipGreen  { get { return Sprite("chip_green"); } }
        public static Sprite ChipPurple { get { return Sprite("chip_purple"); } }

        // Batch 2 chips (512x512 RGBA).
        public static Sprite Chip2Black  { get { return Sprite("chip2_black"); } }
        public static Sprite Chip2White  { get { return Sprite("chip2_white"); } }
        public static Sprite Chip2Pink   { get { return Sprite("chip2_pink"); } }
        public static Sprite Chip2Orange { get { return Sprite("chip2_orange"); } }
        public static Sprite Chip2Cyan   { get { return Sprite("chip2_cyan"); } }
        public static Sprite Chip2Brown  { get { return Sprite("chip2_brown"); } }

        // Batch 3 chips (512x512 RGBA, precious-material series).
        // Suggested denominations (see TABLE_ART3.md): gold 50000,
        // silver 20000, copper 5000, jade 100000, agate 200000,
        // pearl 500000; exposed via Chip3Denomination below.
        public static Sprite Chip3Gold   { get { return Sprite("chip3_gold"); } }
        public static Sprite Chip3Silver { get { return Sprite("chip3_silver"); } }
        public static Sprite Chip3Copper { get { return Sprite("chip3_copper"); } }
        public static Sprite Chip3Jade   { get { return Sprite("chip3_jade"); } }
        public static Sprite Chip3Agate  { get { return Sprite("chip3_agate"); } }
        public static Sprite Chip3Pearl  { get { return Sprite("chip3_pearl"); } }

        // Batch 4 chips (512x512 RGBA, gemstone/metal series).
        // Suggested denominations (see TABLE_ART4.md): bronze 10000,
        // iron 30000, crystal 80000, obsidian 150000, ruby 300000,
        // sapphire 600000; exposed via Chip4Denomination below.
        public static Sprite Chip4Bronze   { get { return Sprite("chip4_bronze"); } }
        public static Sprite Chip4Iron     { get { return Sprite("chip4_iron"); } }
        public static Sprite Chip4Crystal  { get { return Sprite("chip4_crystal"); } }
        public static Sprite Chip4Obsidian { get { return Sprite("chip4_obsidian"); } }
        public static Sprite Chip4Ruby     { get { return Sprite("chip4_ruby"); } }
        public static Sprite Chip4Sapphire { get { return Sprite("chip4_sapphire"); } }

        // Batch 5 chips (512x512 RGBA, high-end gemstone series).
        // Suggested denominations (see TABLE_ART5.md): jade2 800000,
        // crystal2 1000000, amber 1200000, pearl 1500000, diamond
        // 2000000, supreme 5000000; exposed via Chip5Denomination below.
        public static Sprite Chip5Jade2    { get { return Sprite("chip5_jade2"); } }
        public static Sprite Chip5Crystal2 { get { return Sprite("chip5_crystal2"); } }
        public static Sprite Chip5Amber    { get { return Sprite("chip5_amber"); } }
        public static Sprite Chip5Pearl    { get { return Sprite("chip5_pearl"); } }
        public static Sprite Chip5Diamond  { get { return Sprite("chip5_diamond"); } }
        public static Sprite Chip5Supreme  { get { return Sprite("chip5_supreme"); } }

        // Batch 6 chips (512x512 RGBA, traditional coin series).
        // Suggested denominations (see TABLE_ART6.md): coin 5000,
        // silver 20000, ingot 50000, jade2 200000, dragon 800000,
        // phoenix 1000000; exposed via Chip6Denomination below.
        public static Sprite Chip6Coin    { get { return Sprite("chip6_coin"); } }
        public static Sprite Chip6Silver  { get { return Sprite("chip6_silver"); } }
        public static Sprite Chip6Ingot   { get { return Sprite("chip6_ingot"); } }
        public static Sprite Chip6Jade2   { get { return Sprite("chip6_jade2"); } }
        public static Sprite Chip6Dragon  { get { return Sprite("chip6_dragon"); } }
        public static Sprite Chip6Phoenix { get { return Sprite("chip6_phoenix"); } }

        // Batch 7 chips (512x512 RGBA, sky-and-landscape series).
        // Suggested denominations (see TABLE_ART7.md): star 700000,
        // moon 1000000, sun 1500000, mountain 2000000, water 3000000,
        // cloud 5000000; exposed via Chip7Denomination below.
        public static Sprite Chip7Star     { get { return Sprite("chip7_star"); } }
        public static Sprite Chip7Moon     { get { return Sprite("chip7_moon"); } }
        public static Sprite Chip7Sun      { get { return Sprite("chip7_sun"); } }
        public static Sprite Chip7Mountain { get { return Sprite("chip7_mountain"); } }
        public static Sprite Chip7Water    { get { return Sprite("chip7_water"); } }
        public static Sprite Chip7Cloud    { get { return Sprite("chip7_cloud"); } }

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

        /// <summary>Chip by index: 0-5 batch 1 (gold, silver, red, blue,
        /// green, purple), 6-11 batch 2 (black, white, pink, orange, cyan,
        /// brown), 12-17 batch 3 (gold, silver, copper, jade, agate,
        /// pearl), 18-23 batch 4 (bronze, iron, crystal, obsidian, ruby,
        /// sapphire), 24-29 batch 5 (jade2, crystal2, amber, pearl,
        /// diamond, supreme), 30-35 batch 6 (coin, silver, ingot, jade2,
        /// dragon, phoenix), 36-41 batch 7 (star, moon, sun, mountain,
        /// water, cloud). Out-of-range indices are clamped. Returns null
        /// if the file is missing. Denominations are not fixed here
        /// (batches 3-7 have suggested values in Chip3Denomination
        /// through Chip7Denomination); decide them at the settlement /
        /// betting wiring step.</summary>
        public static Sprite Chip(int index)
        {
            index = Mathf.Clamp(index, 0, ChipCount - 1);
            switch (index)
            {
                case 0: return ChipGold;
                case 1: return ChipSilver;
                case 2: return ChipRed;
                case 3: return ChipBlue;
                case 4: return ChipGreen;
                case 5: return ChipPurple;
                case 6: return Chip2Black;
                case 7: return Chip2White;
                case 8: return Chip2Pink;
                case 9: return Chip2Orange;
                case 10: return Chip2Cyan;
                case 11: return Chip2Brown;
                case 12: return Chip3Gold;
                case 13: return Chip3Silver;
                case 14: return Chip3Copper;
                case 15: return Chip3Jade;
                case 16: return Chip3Agate;
                case 17: return Chip3Pearl;
                case 18: return Chip4Bronze;
                case 19: return Chip4Iron;
                case 20: return Chip4Crystal;
                case 21: return Chip4Obsidian;
                case 22: return Chip4Ruby;
                case 23: return Chip4Sapphire;
                case 24: return Chip5Jade2;
                case 25: return Chip5Crystal2;
                case 26: return Chip5Amber;
                case 27: return Chip5Pearl;
                case 28: return Chip5Diamond;
                case 29: return Chip5Supreme;
                case 30: return Chip6Coin;
                case 31: return Chip6Silver;
                case 32: return Chip6Ingot;
                case 33: return Chip6Jade2;
                case 34: return Chip6Dragon;
                case 35: return Chip6Phoenix;
                case 36: return Chip7Star;
                case 37: return Chip7Moon;
                case 38: return Chip7Sun;
                case 39: return Chip7Mountain;
                case 40: return Chip7Water;
                case 41: return Chip7Cloud;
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

        /// <summary>Batch 3 chip by index: 0-5 (gold, silver, copper,
        /// jade, agate, pearl). Same as Chip(12 + index). Out-of-range
        /// indices are clamped. Returns null if the file is missing.</summary>
        public static Sprite Chip3(int index)
        {
            index = Mathf.Clamp(index, 0, 5);
            switch (index)
            {
                case 0: return Chip3Gold;
                case 1: return Chip3Silver;
                case 2: return Chip3Copper;
                case 3: return Chip3Jade;
                case 4: return Chip3Agate;
                case 5: return Chip3Pearl;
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

        /// <summary>Batch 4 chip by index: 0-5 (bronze, iron, crystal,
        /// obsidian, ruby, sapphire). Same as Chip(18 + index).
        /// Out-of-range indices are clamped. Returns null if the file is
        /// missing.</summary>
        public static Sprite Chip4(int index)
        {
            index = Mathf.Clamp(index, 0, 5);
            switch (index)
            {
                case 0: return Chip4Bronze;
                case 1: return Chip4Iron;
                case 2: return Chip4Crystal;
                case 3: return Chip4Obsidian;
                case 4: return Chip4Ruby;
                case 5: return Chip4Sapphire;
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

        /// <summary>Batch 5 chip by index: 0-5 (jade2, crystal2, amber,
        /// pearl, diamond, supreme). Same as Chip(24 + index).
        /// Out-of-range indices are clamped. Returns null if the file is
        /// missing.</summary>
        public static Sprite Chip5(int index)
        {
            index = Mathf.Clamp(index, 0, 5);
            switch (index)
            {
                case 0: return Chip5Jade2;
                case 1: return Chip5Crystal2;
                case 2: return Chip5Amber;
                case 3: return Chip5Pearl;
                case 4: return Chip5Diamond;
                case 5: return Chip5Supreme;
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

        /// <summary>Batch 6 chip by index: 0-5 (coin, silver, ingot,
        /// jade2, dragon, phoenix). Same as Chip(30 + index).
        /// Out-of-range indices are clamped. Returns null if the file is
        /// missing.</summary>
        public static Sprite Chip6(int index)
        {
            index = Mathf.Clamp(index, 0, 5);
            switch (index)
            {
                case 0: return Chip6Coin;
                case 1: return Chip6Silver;
                case 2: return Chip6Ingot;
                case 3: return Chip6Jade2;
                case 4: return Chip6Dragon;
                case 5: return Chip6Phoenix;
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

        /// <summary>Batch 7 chip by index: 0-5 (star, moon, sun,
        /// mountain, water, cloud). Same as Chip(36 + index).
        /// Out-of-range indices are clamped. Returns null if the file is
        /// missing.</summary>
        public static Sprite Chip7(int index)
        {
            index = Mathf.Clamp(index, 0, 5);
            switch (index)
            {
                case 0: return Chip7Star;
                case 1: return Chip7Moon;
                case 2: return Chip7Sun;
                case 3: return Chip7Mountain;
                case 4: return Chip7Water;
                case 5: return Chip7Cloud;
                default: return null;
            }
        }

        /// <summary>Suggested denomination for a batch 3 chip, per
        /// TABLE_ART3.md: 0 gold 50000, 1 silver 20000, 2 copper 5000,
        /// 3 jade 100000, 4 agate 200000, 5 pearl 500000. The precious-
        /// material series sits above batches 1-2, for high-multiplier
        /// rooms and large bet animations. Out-of-range indices are
        /// clamped; returns 0 only if the switch somehow falls through.</summary>
        public static long Chip3Denomination(int index)
        {
            index = Mathf.Clamp(index, 0, 5);
            switch (index)
            {
                case 0: return 50000L;
                case 1: return 20000L;
                case 2: return 5000L;
                case 3: return 100000L;
                case 4: return 200000L;
                case 5: return 500000L;
                default: return 0L;
            }
        }

        /// <summary>Suggested denomination for a batch 4 chip, per
        /// TABLE_ART4.md: 0 bronze 10000, 1 iron 30000, 2 crystal 80000,
        /// 3 obsidian 150000, 4 ruby 300000, 5 sapphire 600000. The
        /// gemstone/metal series is the highest-value set (sapphire is
        /// the largest denomination in the whole chip range), for
        /// high-multiplier rooms and large bet animations. Out-of-range
        /// indices are clamped; returns 0 only if the switch somehow
        /// falls through.</summary>
        public static long Chip4Denomination(int index)
        {
            index = Mathf.Clamp(index, 0, 5);
            switch (index)
            {
                case 0: return 10000L;
                case 1: return 30000L;
                case 2: return 80000L;
                case 3: return 150000L;
                case 4: return 300000L;
                case 5: return 600000L;
                default: return 0L;
            }
        }

        /// <summary>Suggested denomination for a batch 5 chip, per
        /// TABLE_ART5.md: 0 jade2 800000, 1 crystal2 1000000, 2 amber
        /// 1200000, 3 pearl 1500000, 4 diamond 2000000, 5 supreme
        /// 5000000. The high-end gemstone series sits above batch 4
        /// (sapphire 600000), for high-multiplier and supreme rooms;
        /// supreme ties batch 7's cloud as the largest denomination in
        /// the whole chip range. Out-of-range indices are clamped;
        /// returns 0 only if the switch somehow falls through.</summary>
        public static long Chip5Denomination(int index)
        {
            index = Mathf.Clamp(index, 0, 5);
            switch (index)
            {
                case 0: return 800000L;
                case 1: return 1000000L;
                case 2: return 1200000L;
                case 3: return 1500000L;
                case 4: return 2000000L;
                case 5: return 5000000L;
                default: return 0L;
            }
        }

        /// <summary>Suggested denomination for a batch 6 chip, per
        /// TABLE_ART6.md: 0 coin 5000, 1 silver 20000, 2 ingot 50000,
        /// 3 jade2 200000, 4 dragon 800000, 5 phoenix 1000000. The
        /// traditional coin series fills in the low end (coin 5000 is
        /// among the smallest denominations in the range) while dragon
        /// and phoenix reach into high-multiplier territory.
        /// Out-of-range indices are clamped; returns 0 only if the
        /// switch somehow falls through.</summary>
        public static long Chip6Denomination(int index)
        {
            index = Mathf.Clamp(index, 0, 5);
            switch (index)
            {
                case 0: return 5000L;
                case 1: return 20000L;
                case 2: return 50000L;
                case 3: return 200000L;
                case 4: return 800000L;
                case 5: return 1000000L;
                default: return 0L;
            }
        }

        /// <summary>Suggested denomination for a batch 7 chip, per
        /// TABLE_ART7.md: 0 star 700000, 1 moon 1000000, 2 sun 1500000,
        /// 3 mountain 2000000, 4 water 3000000, 5 cloud 5000000. The
        /// sky-and-landscape series is a high-value set throughout, for
        /// high-multiplier rooms and large settlements; cloud ties
        /// batch 5's supreme as the largest denomination in the whole
        /// chip range. Out-of-range indices are clamped; returns 0 only
        /// if the switch somehow falls through.</summary>
        public static long Chip7Denomination(int index)
        {
            index = Mathf.Clamp(index, 0, 5);
            switch (index)
            {
                case 0: return 700000L;
                case 1: return 1000000L;
                case 2: return 1500000L;
                case 3: return 2000000L;
                case 4: return 3000000L;
                case 5: return 5000000L;
                default: return 0L;
            }
        }

        private static Sprite Sprite(string name)
        {
            return Resources.Load<Sprite>(Root + name);
        }
    }
}
