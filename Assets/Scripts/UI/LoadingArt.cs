using UnityEngine;

namespace ChuanYue.App
{
    /// <summary>Own loading / splash art, generated procedurally by
    /// hidden_files/gen_loading_art.py (seed 20261219),
    /// hidden_files/gen_loading_art2.py (seed 20261229) and
    /// hidden_files/gen_loading_art3.py (seed 20261381),
    /// hidden_files/gen_loading_art4.py (seed 20261541),
    /// hidden_files/gen_loading_art5.py (seed 20261691),
    /// hidden_files/gen_loading_art6.py (seed 20262101),
    /// hidden_files/gen_loading_art7.py (seed 20262111) and
    /// hidden_files/gen_loading_art8.py (seed 20262121).
    /// No original assets are used: every texture is drawn by those scripts in
    /// the confirmed v4 style family (bright blue, gold, ice-blue white, marble).
    /// Loaded at runtime from Resources/Art/Loading so no scene holds references,
    /// matching the project's runtime-built architecture.
    ///
    /// IMPORTANT: every image has a decorative loading bar baked into its
    /// bottom edge (gold fill + "加载中…" text). That bar is NOT real progress:
    /// the real progress bar / percentage must be overlaid by UI on top of the
    /// image, never read from the image itself.</summary>
    public static class LoadingArt
    {
        private const string Root = "Art/Loading/";

        // Startup splash screens (2048x2048).
        public static Sprite SplashMahjongTiles { get { return Sprite("loading_splash_1"); } }
        public static Sprite SplashThreeChars   { get { return Sprite("loading_splash_2"); } }
        public static Sprite SplashFourTable    { get { return Sprite("loading2_splash_3"); } }
        public static Sprite SplashLogo         { get { return Sprite("loading2_splash_4"); } }
        public static Sprite SplashTableCloseup { get { return Sprite("loading3_splash_5"); } }
        public static Sprite SplashSignboard    { get { return Sprite("loading3_splash_6"); } }
        public static Sprite SplashTableOverhead { get { return Sprite("loading4_splash_7"); } }
        public static Sprite SplashFourSeasons   { get { return Sprite("loading4_splash_8"); } }
        public static Sprite SplashLandscapeTable { get { return Sprite("loading5_splash_9"); } }
        public static Sprite SplashCityNight      { get { return Sprite("loading5_splash_10"); } }
        public static Sprite SplashRiver       { get { return Sprite("loading6_splash_11"); } }
        public static Sprite SplashCloudPeaks  { get { return Sprite("loading6_splash_12"); } }
        public static Sprite SplashWaterfall   { get { return Sprite("loading7_splash_13"); } }
        public static Sprite SplashGrassland   { get { return Sprite("loading7_splash_14"); } }
        public static Sprite SplashStarfield   { get { return Sprite("loading8_splash_15"); } }
        public static Sprite SplashAurora      { get { return Sprite("loading8_splash_16"); } }

        // Scene loading backgrounds (2048x2048).
        public static Sprite SceneHall   { get { return Sprite("loading_bg_hall"); } }
        public static Sprite SceneTable  { get { return Sprite("loading_bg_table"); } }
        public static Sprite SceneMatch  { get { return Sprite("loading_bg_match"); } }
        public static Sprite SceneResult { get { return Sprite("loading_bg_result"); } }
        public static Sprite SceneLogin  { get { return Sprite("loading2_bg_login2"); } }
        public static Sprite SceneShop   { get { return Sprite("loading2_bg_shop"); } }
        public static Sprite SceneRank   { get { return Sprite("loading2_bg_rank"); } }
        public static Sprite SceneTask   { get { return Sprite("loading2_bg_task"); } }
        public static Sprite SceneProfile  { get { return Sprite("loading3_bg_profile"); } }
        public static Sprite SceneClub     { get { return Sprite("loading3_bg_club"); } }
        public static Sprite SceneEvent    { get { return Sprite("loading3_bg_event"); } }
        public static Sprite SceneSettings { get { return Sprite("loading3_bg_settings"); } }
        public static Sprite SceneShop2     { get { return Sprite("loading4_bg_shop2"); } }
        public static Sprite SceneHall2     { get { return Sprite("loading4_bg_hall2"); } }
        public static Sprite SceneTable2    { get { return Sprite("loading4_bg_table2"); } }
        public static Sprite SceneResult2   { get { return Sprite("loading4_bg_result"); } }
        public static Sprite SceneClub2     { get { return Sprite("loading5_bg_club2"); } }
        public static Sprite SceneEvent2    { get { return Sprite("loading5_bg_event2"); } }
        public static Sprite SceneProfile2  { get { return Sprite("loading5_bg_profile2"); } }
        public static Sprite SceneSettings2 { get { return Sprite("loading5_bg_settings2"); } }
        public static Sprite SceneShop3     { get { return Sprite("loading6_bg_shop3"); } }
        public static Sprite SceneHall3     { get { return Sprite("loading6_bg_hall3"); } }
        public static Sprite SceneTable3    { get { return Sprite("loading6_bg_table3"); } }
        public static Sprite SceneClub3     { get { return Sprite("loading6_bg_club3"); } }
        public static Sprite SceneEvent3    { get { return Sprite("loading7_bg_event3"); } }
        public static Sprite SceneProfile3  { get { return Sprite("loading7_bg_profile3"); } }
        public static Sprite SceneSettings3 { get { return Sprite("loading7_bg_settings3"); } }
        public static Sprite SceneResult3   { get { return Sprite("loading7_bg_result3"); } }
        public static Sprite SceneShop4     { get { return Sprite("loading8_bg_shop4"); } }
        public static Sprite SceneHall4     { get { return Sprite("loading8_bg_hall4"); } }
        public static Sprite SceneTable4    { get { return Sprite("loading8_bg_table4"); } }
        public static Sprite SceneClub4     { get { return Sprite("loading8_bg_club4"); } }

        // Festival loading backgrounds (2048x2048).
        public static Sprite FestSpringFest { get { return Sprite("loading_bg_springfest"); } }
        public static Sprite FestMidAutumn { get { return Sprite("loading_bg_midautumn"); } }
        public static Sprite FestDragonBoat { get { return Sprite("loading_bg_dragonboat"); } }
        public static Sprite FestLantern    { get { return Sprite("loading_bg_lantern"); } }
        public static Sprite FestNewYear    { get { return Sprite("loading2_bg_newyear"); } }
        public static Sprite FestValentine  { get { return Sprite("loading2_bg_valentine"); } }
        public static Sprite FestHalloween  { get { return Sprite("loading2_bg_halloween"); } }
        public static Sprite FestChristmas  { get { return Sprite("loading2_bg_christmas"); } }
        public static Sprite FestQixi            { get { return Sprite("loading3_bg_qixi"); } }
        public static Sprite FestWinterSolstice  { get { return Sprite("loading3_bg_winter_solstice"); } }
        public static Sprite FestLabour          { get { return Sprite("loading3_bg_labour"); } }
        public static Sprite FestChildren        { get { return Sprite("loading3_bg_children"); } }
        public static Sprite FestNational        { get { return Sprite("loading4_bg_national"); } }
        public static Sprite FestNewYearDay      { get { return Sprite("loading4_bg_newyear_day"); } }
        public static Sprite FestValentine2      { get { return Sprite("loading4_bg_valentine"); } }
        public static Sprite FestHalloween2      { get { return Sprite("loading4_bg_halloween"); } }
        public static Sprite FestThanksgiving    { get { return Sprite("loading5_bg_thanksgiving"); } }
        public static Sprite FestChristmasPine   { get { return Sprite("loading5_bg_christmas"); } }
        public static Sprite FestEaster          { get { return Sprite("loading5_bg_easter"); } }
        public static Sprite FestMother          { get { return Sprite("loading5_bg_mother"); } }
        public static Sprite FestLabour2         { get { return Sprite("loading6_bg_labour"); } }
        public static Sprite FestChildren2       { get { return Sprite("loading6_bg_children"); } }
        public static Sprite FestTeacher         { get { return Sprite("loading6_bg_teacher"); } }
        public static Sprite FestArmy            { get { return Sprite("loading6_bg_army"); } }
        public static Sprite FestQixiBridge        { get { return Sprite("loading7_bg_qixi"); } }
        public static Sprite FestDoubleNinth       { get { return Sprite("loading7_bg_double_ninth"); } }
        public static Sprite FestWinterSolstice2   { get { return Sprite("loading7_bg_winter_solstice"); } }
        public static Sprite FestLantern2          { get { return Sprite("loading7_bg_lantern2"); } }
        public static Sprite FestSpring2     { get { return Sprite("loading8_bg_spring2"); } }
        public static Sprite FestMid2        { get { return Sprite("loading8_bg_mid2"); } }
        public static Sprite FestBoat2       { get { return Sprite("loading8_bg_boat2"); } }
        public static Sprite FestNational2   { get { return Sprite("loading8_bg_national2"); } }

        public const int SplashCount   = 16;
        public const int SceneBgCount  = 32;
        public static int FestivalCount { get { return 32; } }

        /// <summary>Startup splash by index, clamped: 0 mahjong tiles,
        /// 1 three characters, 2 four-player table, 3 ChuanYue logo,
        /// 4 four-player table close-up, 5 ChuanYue gold signboard,
        /// 6 table overhead view, 7 four seasons collage,
        /// 8 landscape table, 9 city night, 10 river valley,
        /// 11 cloud sea peaks, 12 waterfall gorge, 13 grassland,
        /// 14 starfield lake, 15 aurora.
        /// Returns null if the file is missing from Resources.</summary>
        public static Sprite Splash(int index)
        {
            index = Mathf.Clamp(index, 0, SplashCount - 1);
            switch (index)
            {
                case 0: return SplashMahjongTiles;
                case 1: return SplashThreeChars;
                case 2: return SplashFourTable;
                case 3: return SplashLogo;
                case 4: return SplashTableCloseup;
                case 5: return SplashSignboard;
                case 6: return SplashTableOverhead;
                case 7: return SplashFourSeasons;
                case 8: return SplashLandscapeTable;
                case 9: return SplashCityNight;
                case 10: return SplashRiver;
                case 11: return SplashCloudPeaks;
                case 12: return SplashWaterfall;
                case 13: return SplashGrassland;
                case 14: return SplashStarfield;
                default: return SplashAurora;
            }
        }

        /// <summary>Scene loading background by index, clamped: 0 hall,
        /// 1 table, 2 match, 3 result, 4 login, 5 shop, 6 rank, 7 task,
        /// 8 profile, 9 club, 10 event, 11 settings, 12 shop (street
        /// storefront), 13 hall (indoor lobby), 14 table (night game),
        /// 15 result (podium scoreboard), 16 club (teahouse), 17 event
        /// (lucky wheel), 18 profile (starry night), 19 settings (dark panel),
        /// 20 shop (glass showcase boutique), 21 hall (koi pond courtyard),
        /// 22 table (bamboo grove), 23 club (trophy room), 24 event (red
        /// curtain stage), 25 profile (cosy room), 26 settings (music
        /// equalizer), 27 result (scroll scoreboard), 28 shop (gold
        /// boutique), 29 hall (lake-view windows), 30 table (night study),
        /// 31 club (courtyard at dusk).
        /// Returns null if the file is missing from Resources.
        /// NOTE: the baked-in bar at the image bottom is decorative only;
        /// overlay the real progress UI on top.</summary>
        public static Sprite SceneBg(int index)
        {
            index = Mathf.Clamp(index, 0, SceneBgCount - 1);
            switch (index)
            {
                case 0: return SceneHall;
                case 1: return SceneTable;
                case 2: return SceneMatch;
                case 3: return SceneResult;
                case 4: return SceneLogin;
                case 5: return SceneShop;
                case 6: return SceneRank;
                case 7: return SceneTask;
                case 8: return SceneProfile;
                case 9: return SceneClub;
                case 10: return SceneEvent;
                case 11: return SceneSettings;
                case 12: return SceneShop2;
                case 13: return SceneHall2;
                case 14: return SceneTable2;
                case 15: return SceneResult2;
                case 16: return SceneClub2;
                case 17: return SceneEvent2;
                case 18: return SceneProfile2;
                case 19: return SceneSettings2;
                case 20: return SceneShop3;
                case 21: return SceneHall3;
                case 22: return SceneTable3;
                case 23: return SceneClub3;
                case 24: return SceneEvent3;
                case 25: return SceneProfile3;
                case 26: return SceneSettings3;
                case 27: return SceneResult3;
                case 28: return SceneShop4;
                case 29: return SceneHall4;
                case 30: return SceneTable4;
                default: return SceneClub4;
            }
        }

        /// <summary>Festival loading background by index, clamped:
        /// 0 Spring Festival, 1 Mid-Autumn, 2 Dragon Boat, 3 Lantern,
        /// 4 New Year, 5 Valentine's Day, 6 Halloween, 7 Christmas,
        /// 8 Qixi, 9 Winter Solstice, 10 Labour Day, 11 Children's Day,
        /// 12 National Day, 13 New Year's Day, 14 Valentine's Day
        /// (balloon bouquet), 15 Halloween (haunted house),
        /// 16 Thanksgiving, 17 Christmas (pine tree), 18 Easter,
        /// 19 Mother's Day, 20 Labour Day (terraced fields),
        /// 21 Children's Day (playground), 22 Teacher's Day, 23 Army Day,
        /// 24 Qixi (bridge at dusk), 25 Double Ninth, 26 Winter Solstice
        /// (daylight tangyuan), 27 Lantern Festival (jade rabbit lamp),
        /// 28 Spring Festival (snowy old street), 29 Mid-Autumn (rooftop
        /// reunion), 30 Dragon Boat (river bend race), 31 National Day
        /// (dawn flag raising).
        /// Returns null if the file is missing from Resources.
        /// NOTE: the baked-in bar at the image bottom is decorative only;
        /// overlay the real progress UI on top.</summary>
        public static Sprite FestivalBg(int index)
        {
            index = Mathf.Clamp(index, 0, FestivalCount - 1);
            switch (index)
            {
                case 0: return FestSpringFest;
                case 1: return FestMidAutumn;
                case 2: return FestDragonBoat;
                case 3: return FestLantern;
                case 4: return FestNewYear;
                case 5: return FestValentine;
                case 6: return FestHalloween;
                case 7: return FestChristmas;
                case 8: return FestQixi;
                case 9: return FestWinterSolstice;
                case 10: return FestLabour;
                case 11: return FestChildren;
                case 12: return FestNational;
                case 13: return FestNewYearDay;
                case 14: return FestValentine2;
                case 15: return FestHalloween2;
                case 16: return FestThanksgiving;
                case 17: return FestChristmasPine;
                case 18: return FestEaster;
                case 19: return FestMother;
                case 20: return FestLabour2;
                case 21: return FestChildren2;
                case 22: return FestTeacher;
                case 23: return FestArmy;
                case 24: return FestQixiBridge;
                case 25: return FestDoubleNinth;
                case 26: return FestWinterSolstice2;
                case 27: return FestLantern2;
                case 28: return FestSpring2;
                case 29: return FestMid2;
                case 30: return FestBoat2;
                default: return FestNational2;
            }
        }

        private static Sprite Sprite(string name)
        {
            // 走 ArtLocalized：每张图底部画死了「加载中…」装饰条，
            // 英文模式优先同名 _en 图，缺图回退原图。
            return ArtLocalized.LoadSprite(Root + name);
        }
    }
}
